\# MauiTasks



An offline-first task management app built with \*\*.NET MAUI\*\*, featuring local SQLite storage, JWT authentication, and bidirectional sync with a remote API (TskManager).



\## 📺 Demo



\*Video demo coming soon.\*



\## 🎯 Why I Built This



I wanted to explore cross-platform development with .NET MAUI and understand how real mobile apps handle offline scenarios. Most task apps require internet to work; this one doesn't. It stores tasks locally in SQLite and only syncs with the server when the user explicitly requests it.



\## 🎯 Features



\- 📱 Cross-platform: runs on Windows, Android, iOS, and macOS

\- 🔐 JWT authentication against a remote API

\- 💾 Local SQLite storage (works completely offline)

\- 🔄 Bidirectional sync: push local changes, pull server changes

\- 🗑️ Soft-delete with sync (deleted tasks are removed from the server on next sync)

\- ✅ Checkbox state persists across syncs

\- 🎨 Visual feedback: completed tasks are struck through and dimmed

\- 🔒 Secure token storage with `SecureStorage`

\- 📡 HTTP client with automatic auth header injection

\- ⚡ MVVM architecture with `CommunityToolkit.Mvvm`



\## 🛠️ Tech Stack



\### Frontend

\- \*\*.NET MAUI\*\* (Windows, Android, iOS, macOS)

\- \*\*C#\*\* and \*\*XAML\*\*

\- \*\*SQLite\*\* via `sqlite-net-pcl` (local database)

\- \*\*CommunityToolkit.Mvvm\*\* (MVVM helpers)

\- \*\*HttpClient\*\* (API communication)



\### Backend (external)

\- \*\*TskManager.Api\*\* (.NET 10 Web API, JWT auth, SQL Server)

\- This project consumes the API but does not include it. See the \[TskManager repo](https://github.com/pablosasadev/TskManager) for the backend.



\## 🧠 Technical Decisions



This section explains \*\*why\*\* certain design choices were made. These are the decisions that differentiate a production-minded project from a tutorial clone.



\### 1. Offline-First Architecture



Instead of requiring a live connection to the server, the app stores everything in a local SQLite database. The user can create, update, and delete tasks without internet. Sync is a deliberate, manual action, not an automatic background process.



\*\*Trade-off:\*\* This is simpler than automatic background sync (which would require conflict resolution, retry queues, and connectivity monitoring), but it's a solid foundation for a real offline-first app.



\### 2. Client-Generated IDs (`ClientId`)



Each task has a `ClientId` (a GUID generated on the device) in addition to the server-side `Id`. This allows the app to identify tasks uniquely across sync cycles and avoid duplicates when the same task is pushed to the server multiple times.



\### 3. Soft-Delete with Sync



When the user deletes a task, it's not removed from SQLite immediately. Instead, `IsDeleted` is set to `true` and `IsPendingSync` remains `true`. On the next sync, the app sends a `DELETE` to the server and then purges the local record. This ensures the deletion propagates correctly even if the user is offline when they delete.



\### 4. Bidirectional Sync with `IsPendingSync` Flag



Every local change (create, update, delete) sets `IsPendingSync = true`. During sync:

\- \*\*Push phase:\*\* all pending tasks are sent to the server (created, updated, or deleted).

\- \*\*Pull phase:\*\* server tasks are merged into the local database, but \*\*only if the local task has no pending changes\*\*. This prevents the sync from overwriting local edits with stale server data.



\### 5. Separate `DatabaseService` and `TaskApiService`



The data layer is split into two services:

\- \*\*`DatabaseService`:\*\* handles all SQLite operations (CRUD, sync flags, purge).

\- \*\*`TaskApiService`:\*\* handles all HTTP calls to the backend.



This separation makes the code easier to test and reason about. If the API changes, only `TaskApiService` needs updating.



\## 📁 Project Structure



```

MauiTasks/

├── Models/                     # LocalTask, ServerTask, AuthResponse

├── Services/                   # DatabaseService, TaskApiService, AuthService

├── ViewModels/                 # LoginViewModel, TasksViewModel

├── Views/                      # LoginPage, TasksPage (XAML + code-behind)

├── Platforms/                  # Platform-specific code (Android, iOS, Windows, Mac)

├── Resources/                  # Fonts, images, styles

├── App.xaml                    # Global resources

├── AppShell.xaml               # Navigation shell

├── MauiProgram.cs              # DI container and app setup

└── MauiTasks.csproj            # Project file

```



> \*\*Note:\*\* `bin/`, `obj/`, and `.vs/` are auto-generated and excluded from the repository via `.gitignore`.



\## 🚀 Getting Started



\### Prerequisites

\- \[.NET 10 SDK](https://dotnet.microsoft.com/download)

\- \[Visual Studio 2022+](https://visualstudio.microsoft.com/) with the \*\*.NET Multi-platform App UI development\*\* workload

\- A running instance of \*\*TskManager.Api\*\* (see \[TskManager repo](https://github.com/pablosasadev/TskManager))



\### Setup



1\. Clone the repository:

&#x20;  ```bash

&#x20;  git clone https://github.com/pablosasadev/MauiTasks.git

&#x20;  ```



2\. Open the solution in Visual Studio.



3\. Adjust the API base URL in `MauiProgram.cs` if your TskManager.Api runs on a different port:

&#x20;  ```csharp

&#x20;  client.BaseAddress = new Uri("https://localhost:7234");

&#x20;  ```



4\. Select \*\*Windows Machine\*\* as the target and press \*\*F5\*\*.



\### Running TskManager.Api



The app needs the TskManager API running. Clone and run it separately:

```bash

git clone https://github.com/pablosasadev/TskManager.git

cd TskManager/TskManager.API

dotnet ef database update

dotnet run

```



\## 🔄 Sync Flow



1\. User creates/updates/deletes tasks locally (SQLite).

2\. Each change sets `IsPendingSync = true`.

3\. User taps \*\*Sync with Server\*\*.

4\. \*\*Push:\*\* the app sends all pending changes to the API.

5\. \*\*Pull:\*\* the app downloads server tasks and merges them into SQLite.

&#x20;  - If a local task has pending changes, it is \*\*not\*\* overwritten.

&#x20;  - If a task exists only on the server, it is inserted locally.

6\. Local tasks that were soft-deleted and already synced are purged from SQLite.



\## ⚠️ Known Limitations



\- Sync is \*\*manual\*\*, not automatic. The user must tap the button.

\- No conflict resolution: if the same task is edited on both the server and the app while offline, the local version wins (because `IsPendingSync` blocks the pull).

\- The app targets Windows in this repo; Android and iOS builds require the corresponding workloads and emulators.

\- TskManager.Api must be running for sync to work; the app works offline but cannot sync without the API.



\## 📄 License



This project is open source and available under the MIT License.

