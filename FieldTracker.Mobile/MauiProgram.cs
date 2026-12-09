namespace FieldTracker.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        SQLitePCL.Batteries_V2.Init();

        return MauiApp.CreateBuilder()
            .UseMauiApp<App>()
            .Build();
    }
}