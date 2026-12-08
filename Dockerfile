FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY FieldTracker.Core/ FieldTracker.Core/
COPY FieldTracker.API/ FieldTracker.API/
COPY database/ database/
RUN dotnet publish FieldTracker.API/FieldTracker.API.csproj -c Release -o /out
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
USER $APP_UID
ENTRYPOINT ["dotnet", "FieldTracker.API.dll"]
