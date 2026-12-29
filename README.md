# EventEase

EventEase is a beginner-friendly Blazor event management app built with Interactive Server rendering.

## Features

- Reusable event cards with editable event name, date, and location
- Event list, event details, registration, and attendance pages
- Navigation with route validation and a not-found page
- Data annotation validation using `EditForm`
- Virtualized event list and `@key` values
- Error boundary for unexpected component errors
- Registration with duplicate-email prevention per event
- Scoped user session state
- In-memory attendance tracking
- No external database

## Requirements

- .NET 8 SDK
- A browser

## Run the App

Open a terminal in the workspace root and run:

```powershell
cd EventEase
dotnet restore
dotnet run
```

Open the local URL shown by `dotnet run`, usually `https://localhost:5001` or `http://localhost:5000`.

To verify the project:

```powershell
dotnet build
```

## Using the App

1. Open `/events` to view the event list.
2. Select an event to view its details.
3. Open its registration page and enter a name and valid email.
4. Use the attendance page to mark registered users as attended or absent.

Registrations and attendance are stored in memory while the app is running. Restarting the app clears them.

## How Copilot assisted

In this session, Copilot created the initial Blazor project structure, added the reusable event card and mock event data, and updated the app to use .NET 8-compatible APIs.

Copilot then:

- Added event list, detail, registration, and attendance routes
- Added navigation and improved unknown URL and invalid event handling
- Added an error boundary and `Virtualize`
- Added data annotations and `EditForm` validation
- Created registration and attendance services
- Added duplicate-email validation per event
- Added scoped user session state
- Added this README
- Ran `dotnet build` after each implementation step
