# Sleeper

Sleeper is a Windows desktop timer built with **WPF on .NET 10**. It starts an embedded **ASP.NET Core** web server so the timer can also be viewed and controlled from a browser on the local network.

## Features

- Schedule a countdown by entering hours, minutes, and seconds, or choose an optional target date and time. The desktop time fields use the 24-hour `HH:MM` format; the web page uses the browser's date/time picker.
- Select a supported system action (shutdown, sleep, hibernate, restart, or log off).
- Pause, resume, cancel, and adjust a running timer with quick controls. Reducing the remaining time to zero or less resets it to the domain's 10-second minimum.
- View synchronized timer state in the desktop app and web page; updates are sent over WebSockets.
- Open the web controller using the QR code or URL shown in the desktop app. The server listens on port `8000` and uses a generated access token in the URL.
- The web controller is designed for local-network access. Keep the tokenized URL private and allow port `8000` through the firewall only on networks you trust.

> **System actions:** When the timer finishes, Sleeper executes the selected Windows action (shutdown, sleep, hibernate, restart, or log off). These actions affect the computer immediately, so verify the selected action and target time before scheduling.

## Requirements

- Windows (the desktop project targets `net10.0-windows` and uses WPF).
- .NET 10 SDK.

The repository is a .NET solution. NuGet dependencies are declared in the project files and are restored by the .NET CLI.

## Build and run

Run these commands from the repository root:

```powershell
dotnet restore Sleeper/Sleeper.slnx
dotnet build Sleeper/Sleeper.slnx
dotnet run --project Sleeper/Sleeper/Sleeper.csproj
```

When the app opens, use the displayed QR code or connection URL on a device connected to the same trusted network. The URL includes the access token required by the web controller.

## Tests

```powershell
dotnet test Sleeper/Sleeper.slnx
```

## Architecture

Sleeper was designed using **Clean Architecture** principles, separating the application into distinct layers with clear responsibilities and dependencies.

The architecture promotes separation of concerns, maintainability, and testability by keeping the core business logic independent of external frameworks and infrastructure.

The main components are:

- **Domain:** Contains the core business rules, entities, and timer logic.
- **Application:** Defines the application use cases and coordinates interactions between the domain and external components.
- **Infrastructure:** Handles external concerns such as system actions, persistence, and other technical implementations.
- **Presentation:** Includes the WPF desktop interface and the embedded ASP.NET Core web controller.

The application follows the Dependency Inversion Principle, keeping business logic independent of UI frameworks and infrastructure details.

## Screenshots

### Desktop application
![Sleeper desktop application](https://i.ibb.co/KpmcgMBD/Captura-de-pantalla-2026-12-09-030147.png)

### Desktop timer running
![Sleeper desktop timer running](https://i.ibb.co/gZ417dsb/Captura-de-pantalla-2026-12-09-030154.png)

### Web controller
![Sleeper web controller](https://i.ibb.co/ym59wgTn/Captura-de-pantalla-2026-12-09-030215.png)
