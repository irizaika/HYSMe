
- Install playwright
pwsh playwright.ps1 install

- In order to run test manually install chromium
pwsh .\WebApiPlayWrightTests\bin\Release\net10.0\playwright.ps1 install chromium 

- Run test manually
dotnet test .\WebApiPlayWrightTests\WebApiPlayWrightTests.csproj -c Release

- Run test with docker, docker desctop must be opened and running
.\runteste2e.ps1