# GZip File Compression System — C# / .NET 8

A complete **Client-Server file compression system** built with TCP sockets and GZip compression.

---

## 📁 Folder Structure

```
CompressionSystem/
├── CompressionSystem.sln
│
├── CompressionServer/                ← Console App (the server)
│   ├── CompressionServer.csproj
│   ├── Program.cs                    ← Entry point, TCP listener, Task spawning
│   ├── ClientHandler.cs              ← Handles one client: receive → compress → send
│   └── CompressionService.cs         ← GZip compress / decompress logic
│
└── CompressionClient/                ← Windows Forms GUI (the client)
    ├── CompressionClient.csproj
    ├── Program.cs                    ← WinForms entry point
    ├── NetworkClient.cs              ← TCP send/receive logic
    └── Forms/
        └── MainForm.cs               ← Full GUI: file select, progress, results, log
```

---

## 🏗️ Architecture Overview

```
┌─────────────────────────┐       TCP Port 5000      ┌──────────────────────────────┐
│   CompressionClient     │ ───────────────────────► │    CompressionServer         │
│   (Windows Forms GUI)   │                           │    (Console / Multi-threaded)│
│                         │ ◄─────────────────────── │                              │
│  1. Browse file         │   compressed bytes back   │  Per-client Task:            │
│  2. Click Send          │                           │  1. Receive file bytes       │
│  3. See progress        │                           │  2. GZipStream.Compress()    │
│  4. Compressed .gz saved│                           │  3. Send compressed bytes    │
└─────────────────────────┘                           └──────────────────────────────┘
```

---

## 📡 Binary Network Protocol

```
CLIENT → SERVER:
  [4 bytes]  int32  — file name byte length
  [N bytes]  utf8   — file name
  [8 bytes]  int64  — file size in bytes
  [? bytes]  raw    — file bytes (streamed in 4096-byte chunks)

SERVER → CLIENT:
  [8 bytes]  int64  — compressed size in bytes
  [? bytes]  raw    — GZip-compressed file bytes
```

> **All sizes use `BitConverter` (little-endian binary). No text/string encoding.**
> **All reads use a loop until `receivedBytes == expectedBytes`.**

---

## ⚙️ Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or .NET 6/7)
- Windows (for the WinForms client)
- The server runs on any OS (Linux/macOS/Windows)

---

## 🚀 How to Run

### Option A — Visual Studio

1. Open `CompressionSystem.sln`
2. Right-click solution → **Set Startup Projects** → Multiple startup projects
3. Set both `CompressionServer` and `CompressionClient` to **Start**
4. Press **F5**

### Option B — Command Line (two terminals)

**Terminal 1 — Start the Server:**
```bash
cd CompressionSystem/CompressionServer
dotnet run
```
Expected output:
```
╔══════════════════════════════════════════╗
║     GZip Compression Server v1.0         ║
║     Listening on port 5000...             ║
╚══════════════════════════════════════════╝
[10:00:00] Server started. Waiting for clients...
```

**Terminal 2 — Start the Client:**
```bash
cd CompressionSystem/CompressionClient
dotnet run
```
The Windows Forms GUI will open.

---

## 🖥️ GUI Walkthrough

| Section | Controls | Description |
|---|---|---|
| **Server Connection** | Host + Port textboxes | Default: `127.0.0.1` port `5000` |
| **File Selection** | Path textbox + Browse button | Opens file picker dialog |
| **Action** | Send & Compress, Cancel | Starts / cancels the operation |
| **Progress** | Progress bar + status text | Live byte-level progress |
| **Results** | Original / compressed sizes, ratio, saved path | Shows after completion |
| **Activity Log** | Timestamped list | Full event log for the session |

---

## 🔄 Step-by-Step Scenario

```
1.  User opens Client GUI
2.  Enters server host (127.0.0.1) and port (5000)  — defaults are pre-filled
3.  Clicks Browse → selects any file (e.g. report.pdf, video.mp4, data.json)
4.  Clicks ▶ Send & Compress
5.  Client connects to server via TCP
6.  Client sends: [nameLen][name][fileSize][fileBytes] in binary
7.  Server receives all bytes (loop until complete), logs progress
8.  Server runs GZipStream compression (Optimal level)
9.  Server sends: [compressedSize][compressedBytes] back
10. Client receives compressed bytes (loop until complete)
11. Client saves file as <originalname>.gz in the same folder
12. GUI shows: original size, compressed size, % reduction, saved path
13. User can click 📂 Open Output Folder to see the .gz file
```

---

## 🧵 Multi-Threading (Server)

The server uses `Task.Run()` via `await listener.AcceptTcpClientAsync()` plus `_ = Task.Run(...)`:

```csharp
while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync(); // non-blocking wait
    _ = Task.Run(() => HandleClientAsync(client));             // fire-and-forget Task
}
```

- Each client gets its own `Task` on the thread pool
- `Interlocked.Increment/Decrement` keeps the connected-client count thread-safe
- One slow upload does **not** block other clients

---

## 🧪 Testing Instructions

### Single client test
1. Start server
2. Start client, select a text file (~1 MB), click Send
3. Verify: `.gz` file appears next to original, server log shows client lifecycle

### Multiple simultaneous clients
1. Start server
2. Open **3 client windows** (run `dotnet run` in 3 separate terminals or open from VS)
3. Send different large files at the same time
4. Server console should show 3 active clients and handle all concurrently

### Edge cases to test
| Test | Expected |
|---|---|
| Send a very small file (1 KB) | Works, ratio may be negative (overhead > savings) |
| Send a large binary (100 MB video) | Transfers in chunks, progress updates smoothly |
| Cancel mid-transfer | Operation stops cleanly, no crash |
| Wrong port | Error message shown in GUI |
| Server not running | "Connection refused" shown in GUI |

---

## 📊 Expected Compression Ratios

| File Type | Typical Ratio |
|---|---|
| Plain text / logs | 60–80% smaller |
| JSON / XML / CSV | 70–85% smaller |
| PDF (text-heavy) | 20–50% smaller |
| Images (JPEG/PNG) | 0–5% (already compressed) |
| Videos (MP4) | 0–2% (already compressed) |
| ZIP / 7z / GZ | ~0% (already compressed) |

---

## 🔐 Error Handling

| Scenario | Handling |
|---|---|
| Client disconnects mid-transfer | `IOException` caught in `ClientHandler`, logged |
| Empty file sent | Validated: `fileSize <= 0` check |
| Invalid file name length | Validated: `nameLength <= 0 || > 512` |
| Network timeout | `TcpClient` throws, caught and logged |
| Cancel button clicked | `CancellationToken` propagated to all async calls |

---

## 📝 Key Implementation Notes

- **Binary only**: no `StreamReader`/`StreamWriter`, no base64 — raw `byte[]` throughout
- **Safe reads**: every `ReadExactAsync` loops until `received == expected`
- **`using` statements**: all streams and clients auto-disposed even on exception
- **`BitConverter`**: all size fields sent as fixed-width little-endian integers
- **GZip**: `CompressionLevel.Optimal` for best compression ratio
- **Progress**: `IProgress<T>` pattern ensures UI updates run on the UI thread
