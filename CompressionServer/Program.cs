using System.Net;
using System.Net.Sockets;

namespace CompressionServer;

/// <summary>
/// Entry point for the Multi-threaded Compression Server.
/// Listens on a TCP port and spawns a handler task per connected client.
/// </summary>
class Program
{
    private const int Port = 5000;

    // Thread-safe counter for connected clients
    private static int _connectedClients = 0;

    static async Task Main(string[] args)
    {
        var listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════╗");
        Console.WriteLine("║     GZip Compression Server v1.0         ║");
        Console.WriteLine($"║     Listening on port {Port}...             ║");
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.ResetColor();
        Log("Server started. Waiting for clients...");

        while (true)
        {
            try
            {
                // Await next incoming client connection (non-blocking for other tasks)
                TcpClient client = await listener.AcceptTcpClientAsync();

                int clientCount = Interlocked.Increment(ref _connectedClients);
                Log($"Client connected from {client.Client.RemoteEndPoint}. Active clients: {clientCount}");

                // Handle each client on its own Task (true multi-threading via thread pool)
                _ = Task.Run(() => HandleClientAsync(client));
            }
            catch (Exception ex)
            {
                LogError($"Accept error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Handles a single connected client asynchronously.
    /// Receives file, compresses it, sends result back.
    /// </summary>
    private static async Task HandleClientAsync(TcpClient client)
    {
        string clientEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

        try
        {
            var handler = new ClientHandler(client, clientEndpoint);
            await handler.ProcessAsync();
        }
        catch (Exception ex)
        {
            LogError($"[{clientEndpoint}] Unhandled error: {ex.Message}");
        }
        finally
        {
            client.Close();
            int clientCount = Interlocked.Decrement(ref _connectedClients);
            Log($"[{clientEndpoint}] Client disconnected. Active clients: {clientCount}");
        }
    }

    // ── Logging helpers ────────────────────────────────────────────────────

    public static void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    public static void LogError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ERROR: {message}");
        Console.ResetColor();
    }

    public static void LogSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        Console.ResetColor();
    }
}
