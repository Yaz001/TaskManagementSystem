# Interface checks

Install Python Playwright and Chromium, start the app or static site locally, then run:

```sh
BASE_URL=http://127.0.0.1:8771 CHROMIUM_PATH=/usr/bin/chromium python tests/ui_smoke.py
```

Checks exercise browser interactions and 360/390/768/1440px layouts. Commerce/task tests explicitly use local sample modes; weather uses a sample forecast and a controlled city-search response. They do not verify a real database or provider connection.

## Desktop source compilation

`dotnet build tests/DesktopCompile/DesktopCompile.csproj` compiles the actual Windows client source against .NET Framework 4.8 reference assemblies on a machine with the .NET SDK. This is a library-only source check: it does not embed the original resources, launch the Windows UI or verify a payment/database/service connection. Use the original solution on Windows for the application.
