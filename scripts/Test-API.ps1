param([Parameter(Mandatory=$true)][string]$BaseUrl)
$ErrorActionPreference='Stop'
$BaseUrl=$BaseUrl.TrimEnd('/')
function Assert($condition,$label){if(-not $condition){throw "FALLO: $label"};Write-Host "OK: $label" -ForegroundColor Green}
function ExpectStatus([scriptblock]$Request,[int]$Status,[string]$Label){try{& $Request | Out-Null;throw "Se esperaba HTTP $Status"}catch{if($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $Status){Write-Host "OK: $Label ($Status)" -ForegroundColor Green}else{throw}}}
function Login($email){$r=Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/auth/login" -ContentType 'application/json' -Body (@{email="$email@fieldtracker.test";password='FieldDemo2026!'}|ConvertTo-Json);return @{Authorization="Bearer $($r.token)"}}
$health=Invoke-RestMethod "$BaseUrl/health";Assert ($health.status -eq 'ok') 'Health PostgreSQL'
ExpectStatus {Invoke-RestMethod "$BaseUrl/api/incidents"} 401 'Sin token'
$a=Login 'inspector1';$b=Login 'inspector2';$c=Login 'supervisor1';$d=Login 'supervisor2'
$s=Invoke-RestMethod "$BaseUrl/api/sync/pull" -Headers $a
Assert ($s.areas.Count -eq 1) 'Área restringida'
$id=($s.incidents | Where-Object {-not $_.isDeleted} | Select-Object -First 1).id
if($id){ExpectStatus {Invoke-RestMethod "$BaseUrl/api/incidents/$id" -Headers $b} 404 'Otro inspector';ExpectStatus {Invoke-RestMethod "$BaseUrl/api/incidents/$id" -Headers $d} 404 'Supervisor de otra área';$visible=Invoke-RestMethod "$BaseUrl/api/incidents/$id" -Headers $c;Assert ($visible.id -eq $id) 'Supervisor del área'}else{Write-Warning 'Sin incidencia del inspector1; prueba 404 omitida.'}
if($s.inspections | Where-Object {$null -eq $_.endedAt}){Write-Warning 'Ya existe recorrido activo. Finalízalo para ejecutar prueba de escritura.';return}
function Push($op,$headers){Invoke-RestMethod "$BaseUrl/api/sync/push" -Method Post -Headers $headers -ContentType 'application/json' -Body ($op|ConvertTo-Json -Depth 5)}
function Op($kind,$id,$version){@{operationId=[guid]::NewGuid().ToString();kind=$kind;id=$id;baseVersion=$version;at=[DateTime]::UtcNow.ToString('o')}}
$i=[guid]::NewGuid().ToString();$x=[guid]::NewGuid().ToString();$p=@{latitude=25.0;longitude=-100.0;accuracy=10};$start=Op 'start' $i 0;$start.location=$p;$r=Push $start $a;Assert ($r.version -eq 1) 'Inicio recorrido';$again=Push $start $a;Assert ($again.version -eq 1) 'Idempotencia'
$create=Op 'create' $x 0;$create.inspectionId=$i;$create.categoryId=$s.categories[0].id;$create.title='Prueba automatizada';$create.description='Datos ficticios';$create.priority='Media';$r=Push $create $a;Assert ($r.version -eq 1) 'Crear incidencia'
$edit=Op 'edit' $x 1;$edit.categoryId=$create.categoryId;$edit.title='Editada';$edit.description='Cambio';$edit.priority='Alta';$r=Push $edit $a;Assert ($r.version -eq 2) 'Editar incidencia'
$status=Op 'status' $x 2;$status.status='En atención';$r=Push $status $c;Assert ($r.version -eq 3) 'Supervisor atiende';$stale=Op 'edit' $x 2;$stale.categoryId=$edit.categoryId;$stale.title='Obsoleta';$stale.description='Conflicto';$stale.priority='Media';ExpectStatus {Push $stale $a} 409 'Conflicto versión'
$resolve=Op 'status' $x 3;$resolve.status='Resuelta';$resolve.notes='Prueba';$r=Push $resolve $c;Assert ($r.version -eq 4) 'Resolver'
$y=[guid]::NewGuid().ToString();$new=Op 'create' $y 0;$new.inspectionId=$i;$new.categoryId=$create.categoryId;$new.title='Eliminar prueba';$new.description='Prueba';$new.priority='Baja';Push $new $a|Out-Null;$del=Op 'delete' $y 1;Push $del $a|Out-Null;ExpectStatus {Invoke-RestMethod "$BaseUrl/api/incidents/$y" -Headers $a} 404 'Eliminación lógica'
$finish=Op 'finish' $i 1;$finish.location=$p;Push $finish $a|Out-Null;Write-Host 'Prueba API terminada. Los datos de prueba permanecen en la base.'
