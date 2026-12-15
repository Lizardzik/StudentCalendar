# StudentCalendar

Desktop academic planner and study organizer built with .NET 9, ASP.NET Core Blazor Server, Entity Framework Core, and Microsoft WebView2. The application runs as a single-instance Windows desktop app with an embedded Kestrel server and native Windows taskbar notifications.

Note: The user interface of the application is in Polish.

## Screenshots

![Dashboard](docs/screenshots/dashboard.png)
![Calendar View](docs/screenshots/calendar.png)
![Notes Preview](docs/screenshots/notes-preview.png)

## Features

- **Dashboard:** Displays the next scheduled class, upcoming deadlines within the next 3 days, weekly schedule summary, and assessment coverage per subject.
- **Schedule and `.ics` Calendar Import:** Supports month, week, and list views. Includes an `.ics` parser compatible with university systems (such as USOS), Google Calendar, and Outlook, with automatic subject matching by session title and bulk assignment.
- **Exams and Colloquia Tracking:** Counts down to exam dates, locks grade entry until the exam date passes, automatically evaluates status (`Scheduled`, `Awaiting Grade`, `Passed`, `Retake Needed`), and sorts completed exams to the bottom of the list.
- **Project Deadline Management:** Tracks tasks with custom statuses (`To Do`, `In Progress`, `Submitted`, `Not Done`, `Failed`) and updates deadline indicators accordingly.
- **Notes and File Repository:** Stores study materials up to 50 MB per file without format restrictions. Includes an in-app preview modal for images, PDF documents, and plain-text or source code files (`.txt`, `.sql`, `.r`, `.cs`, `.json`, `.csv`, `.md`).
- **Windows Desktop Integration:** Uses `Mutex` and `EventWaitHandle` to enforce a single running instance and updates the Windows taskbar icon overlay when urgent deadlines approach.

## Architecture and Tech Stack

The project follows Clean Architecture principles with clear separation of responsibilities:

- **Domain:** Entities (`Subject`, `ScheduleSession`, `ExamItem`, `ProjectTask`, `StudyNoteFile`) and status enumerations.
- **Application:** Business services, `.ics` calendar import parser, deadline alert aggregation, and status evaluation helpers.
- **Infrastructure:** SQL Server persistence via `IDbContextFactory<AppDbContext>`, local file storage service, and Windows desktop host with WebView2 and taskbar interop.
- **Components:** Interactive Blazor Server UI components and custom CSS without external UI libraries.

**Technologies:**
- .NET 9 / C#
- ASP.NET Core Blazor Server (`InteractiveServer`)
- Entity Framework Core and Microsoft SQL Server
- Microsoft WebView2 (Windows Desktop Host)

