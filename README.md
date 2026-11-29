# ASP.NET Core Dependency Injection Demo

A .NET 10 learning exercise with separate web, service, and contract projects. The MVC controller receives `ICitiesService` through its constructor and serves a plain-text list of example city names at `/`. Autofac registers the in-memory service per lifetime scope. The controller also opens and disposes an empty child scope.

## Build and run

Use the .NET 10 SDK with an approved NuGet source that supplies the versions pinned in the original project files, Autofac 9.1.0 and Autofac.Extensions.DependencyInjection 11.0.0. From the repository root, use:

```powershell
dotnet restore DIP/DIP.slnx
dotnet build DIP/DIP.slnx --no-restore
dotnet run --project DIP/DIP.csproj --no-build --no-launch-profile
```

Use the local listener reported at startup. Original app settings and IDE launch profiles are omitted.

## Known limitations

`CitiesService.Dispose()` throws `NotImplementedException`, so scope disposal can fail after resolving the service. The service returns its mutable in-memory list directly. The child scope performs no work, and the app has no persistence.
