#:package Aspire.Hosting.AppHost@17.0.2
#:package Aspire.Hosting.Dotnet@17.0.2
#:package Aspire.Hosting.Maui@17.0.2-preview.1.26615.6

var builder = DistributedApplication.CreateBuilder(args);

var mauiApp = builder.AddMauiProject("maui-app", "./MauiApp/MauiApp.csproj");
mauiApp.AddAndroidEmulator("maui-app-android", null);

builder.Build().Run();
