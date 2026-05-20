using System.Diagnostics;

namespace CompressionClient.Forms;

/// <summary>
/// Main application window — logic only.
/// All control definitions live in MainForm.Designer.cs (editable via VS designer).
/// </summary>
public partial class MainForm : Form
{
    // ── Runtime state ──────────────────────────────────────────────────────
    private CancellationTokenSource? _cts;
    private string? _lastSavedPath;

    public MainForm()
    {
        InitializeComponent();
        AddLog("Application started. Select a file and click Send.");
    }

    // ══════════════════════════════════════════════════════════════════════
    // Event Handlers
    // ══════════════════════════════════════════════════════════════════════

    private void browseBtn_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title  = "Select a file to compress",
            Filter = "All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            filePathBox.Text = dialog.FileName;
            long size = new FileInfo(dialog.FileName).Length;
            fileSizeLabel.Text = $"File size: {NetworkClient.FormatBytes(size)}";
            AddLog($"File selected: {Path.GetFileName(dialog.FileName)} ({NetworkClient.FormatBytes(size)})");
        }
    }

    private async void sendBtn_Click(object sender, EventArgs e)
    {
        // ── Validate ───────────────────────────────────────────────────────
        if (string.IsNullOrWhiteSpace(filePathBox.Text) || !File.Exists(filePathBox.Text))
        {
            MessageBox.Show("Please select a valid file first.", "No file selected",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(portBox.Text.Trim(), out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Please enter a valid port number (1–65535).", "Invalid port",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string host     = hostBox.Text.Trim();
        string filePath = filePathBox.Text.Trim();

        // ── Start ──────────────────────────────────────────────────────────
        SetBusy(true);
        ResetResults();
        _cts = new CancellationTokenSource();

        try
        {
            var client = new NetworkClient(host, port);

            // IProgress<T> marshals callbacks to the UI thread automatically
            var progress = new Progress<(int percent, string status)>(report =>
            {
                progressBar.Value  = Math.Clamp(report.percent, 0, 100);
                statusLabel.Text   = report.status;
                AddLog(report.status);
            });

            long originalSize = new FileInfo(filePath).Length;

            byte[] compressed = await client.SendFileForCompressionAsync(filePath, progress, _cts.Token);

            // ── Save result ────────────────────────────────────────────────
            string outDir  = Path.GetDirectoryName(filePath)
                             ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string outName = Path.GetFileNameWithoutExtension(filePath) + ".gz";
            string outPath = Path.Combine(outDir, outName);

            // Avoid overwriting existing files
            int idx = 1;
            while (File.Exists(outPath))
                outPath = Path.Combine(outDir,
                    $"{Path.GetFileNameWithoutExtension(filePath)}_{idx++}.gz");

            await File.WriteAllBytesAsync(outPath, compressed, _cts.Token);
            _lastSavedPath = outPath;

            // ── Show results ───────────────────────────────────────────────
            double ratio = 100.0 - (compressed.Length * 100.0 / originalSize);
            ShowResults(originalSize, compressed.Length, ratio, outPath);

            AddLog($"✔ Saved: {outPath}");
            statusLabel.ForeColor = Color.FromArgb(80, 200, 120);
            statusLabel.Text      = "Compression complete!";
        }
        catch (OperationCanceledException)
        {
            statusLabel.ForeColor = Color.FromArgb(220, 180, 80);
            statusLabel.Text      = "Cancelled.";
            AddLog("⚠ Operation cancelled by user.");
        }
        catch (Exception ex)
        {
            statusLabel.ForeColor = Color.FromArgb(220, 80, 80);
            statusLabel.Text      = $"Error: {ex.Message}";
            AddLog($"✖ Error: {ex.Message}");
            MessageBox.Show($"An error occurred:\n\n{ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            SetBusy(false);
        }
    }

    private void cancelBtn_Click(object sender, EventArgs e)
    {
        _cts?.Cancel();
    }

    private void openFolderBtn_Click(object sender, EventArgs e)
    {
        if (_lastSavedPath != null)
            Process.Start("explorer.exe", $"/select,\"{_lastSavedPath}\"");
    }

    // ══════════════════════════════════════════════════════════════════════
    // UI Helpers
    // ══════════════════════════════════════════════════════════════════════

    private void SetBusy(bool busy)
    {
        sendBtn.Enabled   = !busy;
        browseBtn.Enabled = !busy;
        cancelBtn.Enabled = busy;

        if (busy)
            progressBar.Value = 0;
        else
            openFolderBtn.Enabled = _lastSavedPath != null;
    }

    private void ResetResults()
    {
        originalSizeLabel.Text   = "Original size: —";
        compressedSizeLabel.Text = "Compressed size: —";
        ratioLabel.Text          = "Compression ratio: —";
        savedPathLabel.Text      = "Saved to: —";
        openFolderBtn.Enabled    = false;
        _lastSavedPath           = null;
    }

    private void ShowResults(long original, long compressed, double ratio, string path)
    {
        originalSizeLabel.Text   = $"Original size:        {NetworkClient.FormatBytes(original)}";
        compressedSizeLabel.Text = $"Compressed size:   {NetworkClient.FormatBytes(compressed)}";
        ratioLabel.Text          = $"Compression ratio:  {ratio:F1}% smaller";
        ratioLabel.ForeColor     = ratio > 0
                                   ? Color.FromArgb(80, 200, 120)
                                   : Color.FromArgb(220, 130, 80);
        savedPathLabel.Text      = $"Saved to: {path}";
        openFolderBtn.Enabled    = true;
    }

    /// <summary>Thread-safe log entry appender.</summary>
    private void AddLog(string message)
    {
        if (InvokeRequired) { Invoke(() => AddLog(message)); return; }

        string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
        logList.Items.Add(entry);
        logList.TopIndex = logList.Items.Count - 1;
    }
}
