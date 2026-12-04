# WUPHF.com
WUPHF is the revolutionary communication tool that sends your message to everyone you know, on every platform, all at the same time.

<img width="686" height="905" alt="image" src="https://github.com/user-attachments/assets/41886b73-9a0b-4e5a-85c3-3ee6c99d4004" />

The app is an ASP.NET Core web app using Razor Pages and MVC controllers

## Tests and coverage

Run the unit tests with the .NET 8 SDK:

```sh
dotnet test WuphfWeb.Tests/WuphfWeb.Tests.csproj
```

CI runs the tests on pull requests and pushes to `main`, converts the .NET coverage data to Cobertura XML, and saves it as the `cobertura-report` artifact. With GitHub Code Quality enabled in the repository settings, a separate job uploads the report. Fork and Dependabot pull requests still run the tests but skip the Code Quality upload because their tokens cannot write.
