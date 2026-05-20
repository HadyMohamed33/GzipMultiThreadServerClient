namespace CompressionClient.Forms;

/// <summary>
/// Designer-generated file. All controls are defined here so Visual Studio's
/// drag-and-drop designer can read, display, and edit them.
///
/// Control name → purpose mapping:
///   hostBox              TextBox  — server hostname / IP
///   portBox              TextBox  — server port
///   filePathBox          TextBox  — selected file path (read-only)
///   browseBtn            Button   — opens OpenFileDialog
///   fileSizeLabel        Label    — shows selected file size
///   sendBtn              Button   — starts compression workflow
///   cancelBtn            Button   — cancels in-progress operation
///   progressBar          ProgressBar — 0–100 transfer progress
///   statusLabel          Label    — current status text
///   originalSizeLabel    Label    — original file size (shown after completion)
///   compressedSizeLabel  Label    — compressed file size
///   ratioLabel           Label    — compression percentage
///   savedPathLabel       Label    — full path of saved .gz file
///   openFolderBtn        Button   — opens Explorer at output file
///   logList              ListBox  — timestamped activity log
/// </summary>
partial class MainForm
{
    // ── Designer infrastructure ────────────────────────────────────────────
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        // ── Instantiate all controls ───────────────────────────────────────
        this.headerPanel         = new System.Windows.Forms.Panel();
        this.titleLabel          = new System.Windows.Forms.Label();
        this.subtitleLabel       = new System.Windows.Forms.Label();

        this.connectionGroup     = new System.Windows.Forms.GroupBox();
        this.hostLabel           = new System.Windows.Forms.Label();
        this.hostBox             = new System.Windows.Forms.TextBox();
        this.portLabel           = new System.Windows.Forms.Label();
        this.portBox             = new System.Windows.Forms.TextBox();

        this.fileGroup           = new System.Windows.Forms.GroupBox();
        this.filePathBox         = new System.Windows.Forms.TextBox();
        this.browseBtn           = new System.Windows.Forms.Button();
        this.fileSizeLabel       = new System.Windows.Forms.Label();

        this.sendBtn             = new System.Windows.Forms.Button();
        this.cancelBtn           = new System.Windows.Forms.Button();

        this.progressGroup       = new System.Windows.Forms.GroupBox();
        this.progressBar         = new System.Windows.Forms.ProgressBar();
        this.statusLabel         = new System.Windows.Forms.Label();

        this.resultsGroup        = new System.Windows.Forms.GroupBox();
        this.originalSizeLabel   = new System.Windows.Forms.Label();
        this.compressedSizeLabel = new System.Windows.Forms.Label();
        this.ratioLabel          = new System.Windows.Forms.Label();
        this.savedPathLabel      = new System.Windows.Forms.Label();
        this.openFolderBtn       = new System.Windows.Forms.Button();

        this.logGroup            = new System.Windows.Forms.GroupBox();
        this.logList             = new System.Windows.Forms.ListBox();

        // Suspend layout while building the form
        this.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.connectionGroup.SuspendLayout();
        this.fileGroup.SuspendLayout();
        this.progressGroup.SuspendLayout();
        this.resultsGroup.SuspendLayout();
        this.logGroup.SuspendLayout();

        // ══════════════════════════════════════════════════════════════════
        // headerPanel  (top banner)
        // ══════════════════════════════════════════════════════════════════
        this.headerPanel.BackColor = System.Drawing.Color.FromArgb(26, 32, 53);
        this.headerPanel.Controls.Add(this.subtitleLabel);
        this.headerPanel.Controls.Add(this.titleLabel);
        this.headerPanel.Dock     = System.Windows.Forms.DockStyle.Top;
        this.headerPanel.Location = new System.Drawing.Point(0, 0);
        this.headerPanel.Name     = "headerPanel";
        this.headerPanel.Size     = new System.Drawing.Size(684, 72);
        this.headerPanel.TabIndex = 0;

        // titleLabel
        this.titleLabel.AutoSize  = true;
        this.titleLabel.Font      = new System.Drawing.Font("Segoe UI Semibold", 16F);
        this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.titleLabel.Location  = new System.Drawing.Point(20, 12);
        this.titleLabel.Name      = "titleLabel";
        this.titleLabel.Size      = new System.Drawing.Size(320, 30);
        this.titleLabel.TabIndex  = 0;
        this.titleLabel.Text      = "⚡ GZip Compression Client";

        // subtitleLabel
        this.subtitleLabel.AutoSize  = true;
        this.subtitleLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(130, 150, 190);
        this.subtitleLabel.Location  = new System.Drawing.Point(22, 46);
        this.subtitleLabel.Name      = "subtitleLabel";
        this.subtitleLabel.Size      = new System.Drawing.Size(280, 15);
        this.subtitleLabel.TabIndex  = 1;
        this.subtitleLabel.Text      = "Send files to the server for GZip compression";

        // ══════════════════════════════════════════════════════════════════
        // connectionGroup  (Host / Port row)
        // ══════════════════════════════════════════════════════════════════
        this.connectionGroup.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
        this.connectionGroup.Controls.Add(this.portBox);
        this.connectionGroup.Controls.Add(this.portLabel);
        this.connectionGroup.Controls.Add(this.hostBox);
        this.connectionGroup.Controls.Add(this.hostLabel);
        this.connectionGroup.Font      = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.connectionGroup.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.connectionGroup.Location  = new System.Drawing.Point(16, 84);
        this.connectionGroup.Name      = "connectionGroup";
        this.connectionGroup.Padding   = new System.Windows.Forms.Padding(8);
        this.connectionGroup.Size      = new System.Drawing.Size(652, 62);
        this.connectionGroup.TabIndex  = 1;
        this.connectionGroup.TabStop   = false;
        this.connectionGroup.Text      = "🔌 Server Connection";

        // hostLabel
        this.hostLabel.AutoSize  = true;
        this.hostLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.hostLabel.ForeColor = System.Drawing.Color.FromArgb(160, 180, 210);
        this.hostLabel.Location  = new System.Drawing.Point(12, 28);
        this.hostLabel.Name      = "hostLabel";
        this.hostLabel.Size      = new System.Drawing.Size(35, 15);
        this.hostLabel.TabIndex  = 0;
        this.hostLabel.Text      = "Host:";

        // hostBox
        this.hostBox.BackColor    = System.Drawing.Color.FromArgb(30, 38, 60);
        this.hostBox.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;
        this.hostBox.Font         = new System.Drawing.Font("Segoe UI", 9F);
        this.hostBox.ForeColor    = System.Drawing.Color.FromArgb(210, 225, 245);
        this.hostBox.Location     = new System.Drawing.Point(52, 25);
        this.hostBox.Name         = "hostBox";
        this.hostBox.Size         = new System.Drawing.Size(180, 23);
        this.hostBox.TabIndex     = 1;
        this.hostBox.Text         = "127.0.0.1";

        // portLabel
        this.portLabel.AutoSize  = true;
        this.portLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.portLabel.ForeColor = System.Drawing.Color.FromArgb(160, 180, 210);
        this.portLabel.Location  = new System.Drawing.Point(248, 28);
        this.portLabel.Name      = "portLabel";
        this.portLabel.Size      = new System.Drawing.Size(32, 15);
        this.portLabel.TabIndex  = 2;
        this.portLabel.Text      = "Port:";

        // portBox
        this.portBox.BackColor   = System.Drawing.Color.FromArgb(30, 38, 60);
        this.portBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.portBox.Font        = new System.Drawing.Font("Segoe UI", 9F);
        this.portBox.ForeColor   = System.Drawing.Color.FromArgb(210, 225, 245);
        this.portBox.Location    = new System.Drawing.Point(284, 25);
        this.portBox.Name        = "portBox";
        this.portBox.Size        = new System.Drawing.Size(80, 23);
        this.portBox.TabIndex    = 3;
        this.portBox.Text        = "5000";

        // ══════════════════════════════════════════════════════════════════
        // fileGroup  (file path + browse + size)
        // ══════════════════════════════════════════════════════════════════
        this.fileGroup.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
        this.fileGroup.Controls.Add(this.fileSizeLabel);
        this.fileGroup.Controls.Add(this.browseBtn);
        this.fileGroup.Controls.Add(this.filePathBox);
        this.fileGroup.Font      = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.fileGroup.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.fileGroup.Location  = new System.Drawing.Point(16, 158);
        this.fileGroup.Name      = "fileGroup";
        this.fileGroup.Padding   = new System.Windows.Forms.Padding(8);
        this.fileGroup.Size      = new System.Drawing.Size(652, 72);
        this.fileGroup.TabIndex  = 2;
        this.fileGroup.TabStop   = false;
        this.fileGroup.Text      = "📁 File Selection";

        // filePathBox
        this.filePathBox.BackColor       = System.Drawing.Color.FromArgb(30, 38, 60);
        this.filePathBox.BorderStyle     = System.Windows.Forms.BorderStyle.FixedSingle;
        this.filePathBox.Font            = new System.Drawing.Font("Segoe UI", 9F);
        this.filePathBox.ForeColor       = System.Drawing.Color.FromArgb(210, 225, 245);
        this.filePathBox.Location        = new System.Drawing.Point(12, 24);
        this.filePathBox.Name            = "filePathBox";
        this.filePathBox.PlaceholderText = "No file selected...";
        this.filePathBox.ReadOnly        = true;
        this.filePathBox.Size            = new System.Drawing.Size(510, 23);
        this.filePathBox.TabIndex        = 0;

        // browseBtn
        this.browseBtn.BackColor                = System.Drawing.Color.FromArgb(44, 82, 130);
        this.browseBtn.Cursor                   = System.Windows.Forms.Cursors.Hand;
        this.browseBtn.FlatAppearance.BorderSize = 0;
        this.browseBtn.FlatStyle                = System.Windows.Forms.FlatStyle.Flat;
        this.browseBtn.Font                     = new System.Drawing.Font("Segoe UI", 9F);
        this.browseBtn.ForeColor                = System.Drawing.Color.White;
        this.browseBtn.Location                 = new System.Drawing.Point(530, 22);
        this.browseBtn.Name                     = "browseBtn";
        this.browseBtn.Size                     = new System.Drawing.Size(108, 27);
        this.browseBtn.TabIndex                 = 1;
        this.browseBtn.Text                     = "Browse...";
        this.browseBtn.UseVisualStyleBackColor  = false;
        this.browseBtn.Click += new System.EventHandler(this.browseBtn_Click);

        // fileSizeLabel
        this.fileSizeLabel.AutoSize  = true;
        this.fileSizeLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.fileSizeLabel.ForeColor = System.Drawing.Color.FromArgb(130, 150, 190);
        this.fileSizeLabel.Location  = new System.Drawing.Point(12, 52);
        this.fileSizeLabel.Name      = "fileSizeLabel";
        this.fileSizeLabel.Size      = new System.Drawing.Size(70, 15);
        this.fileSizeLabel.TabIndex  = 2;
        this.fileSizeLabel.Text      = "File size: —";

        // ══════════════════════════════════════════════════════════════════
        // sendBtn / cancelBtn  (action row)
        // ══════════════════════════════════════════════════════════════════

        // sendBtn
        this.sendBtn.BackColor                = System.Drawing.Color.FromArgb(34, 139, 80);
        this.sendBtn.Cursor                   = System.Windows.Forms.Cursors.Hand;
        this.sendBtn.FlatAppearance.BorderSize = 0;
        this.sendBtn.FlatStyle                = System.Windows.Forms.FlatStyle.Flat;
        this.sendBtn.Font                     = new System.Drawing.Font("Segoe UI Semibold", 10F);
        this.sendBtn.ForeColor                = System.Drawing.Color.White;
        this.sendBtn.Location                 = new System.Drawing.Point(16, 244);
        this.sendBtn.Name                     = "sendBtn";
        this.sendBtn.Size                     = new System.Drawing.Size(200, 42);
        this.sendBtn.TabIndex                 = 3;
        this.sendBtn.Text                     = "▶  Send && Compress";
        this.sendBtn.UseVisualStyleBackColor  = false;
        this.sendBtn.Click += new System.EventHandler(this.sendBtn_Click);

        // cancelBtn
        this.cancelBtn.BackColor                = System.Drawing.Color.FromArgb(139, 50, 50);
        this.cancelBtn.Cursor                   = System.Windows.Forms.Cursors.Hand;
        this.cancelBtn.Enabled                  = false;
        this.cancelBtn.FlatAppearance.BorderSize = 0;
        this.cancelBtn.FlatStyle                = System.Windows.Forms.FlatStyle.Flat;
        this.cancelBtn.Font                     = new System.Drawing.Font("Segoe UI Semibold", 10F);
        this.cancelBtn.ForeColor                = System.Drawing.Color.White;
        this.cancelBtn.Location                 = new System.Drawing.Point(228, 244);
        this.cancelBtn.Name                     = "cancelBtn";
        this.cancelBtn.Size                     = new System.Drawing.Size(130, 42);
        this.cancelBtn.TabIndex                 = 4;
        this.cancelBtn.Text                     = "✕  Cancel";
        this.cancelBtn.UseVisualStyleBackColor  = false;
        this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);

        // ══════════════════════════════════════════════════════════════════
        // progressGroup  (progress bar + status label)
        // ══════════════════════════════════════════════════════════════════
        this.progressGroup.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
        this.progressGroup.Controls.Add(this.statusLabel);
        this.progressGroup.Controls.Add(this.progressBar);
        this.progressGroup.Font      = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.progressGroup.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.progressGroup.Location  = new System.Drawing.Point(16, 300);
        this.progressGroup.Name      = "progressGroup";
        this.progressGroup.Padding   = new System.Windows.Forms.Padding(8);
        this.progressGroup.Size      = new System.Drawing.Size(652, 62);
        this.progressGroup.TabIndex  = 5;
        this.progressGroup.TabStop   = false;
        this.progressGroup.Text      = "📊 Progress";

        // progressBar
        this.progressBar.Location = new System.Drawing.Point(12, 22);
        this.progressBar.Maximum  = 100;
        this.progressBar.Minimum  = 0;
        this.progressBar.Name     = "progressBar";
        this.progressBar.Size     = new System.Drawing.Size(628, 20);
        this.progressBar.Style    = System.Windows.Forms.ProgressBarStyle.Continuous;
        this.progressBar.TabIndex = 0;

        // statusLabel
        this.statusLabel.AutoSize  = true;
        this.statusLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(130, 150, 190);
        this.statusLabel.Location  = new System.Drawing.Point(12, 44);
        this.statusLabel.Name      = "statusLabel";
        this.statusLabel.Size      = new System.Drawing.Size(25, 15);
        this.statusLabel.TabIndex  = 1;
        this.statusLabel.Text      = "Idle";

        // ══════════════════════════════════════════════════════════════════
        // resultsGroup  (sizes, ratio, path, open folder)
        // ══════════════════════════════════════════════════════════════════
        this.resultsGroup.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
        this.resultsGroup.Controls.Add(this.openFolderBtn);
        this.resultsGroup.Controls.Add(this.savedPathLabel);
        this.resultsGroup.Controls.Add(this.ratioLabel);
        this.resultsGroup.Controls.Add(this.compressedSizeLabel);
        this.resultsGroup.Controls.Add(this.originalSizeLabel);
        this.resultsGroup.Font      = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.resultsGroup.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.resultsGroup.Location  = new System.Drawing.Point(16, 376);
        this.resultsGroup.Name      = "resultsGroup";
        this.resultsGroup.Padding   = new System.Windows.Forms.Padding(8);
        this.resultsGroup.Size      = new System.Drawing.Size(652, 130);
        this.resultsGroup.TabIndex  = 6;
        this.resultsGroup.TabStop   = false;
        this.resultsGroup.Text      = "✅ Results";

        // originalSizeLabel
        this.originalSizeLabel.AutoSize  = true;
        this.originalSizeLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.originalSizeLabel.ForeColor = System.Drawing.Color.FromArgb(180, 200, 220);
        this.originalSizeLabel.Location  = new System.Drawing.Point(12, 24);
        this.originalSizeLabel.Name      = "originalSizeLabel";
        this.originalSizeLabel.Size      = new System.Drawing.Size(120, 15);
        this.originalSizeLabel.TabIndex  = 0;
        this.originalSizeLabel.Text      = "Original size: —";

        // compressedSizeLabel
        this.compressedSizeLabel.AutoSize  = true;
        this.compressedSizeLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.compressedSizeLabel.ForeColor = System.Drawing.Color.FromArgb(180, 200, 220);
        this.compressedSizeLabel.Location  = new System.Drawing.Point(12, 44);
        this.compressedSizeLabel.Name      = "compressedSizeLabel";
        this.compressedSizeLabel.Size      = new System.Drawing.Size(130, 15);
        this.compressedSizeLabel.TabIndex  = 1;
        this.compressedSizeLabel.Text      = "Compressed size: —";

        // ratioLabel
        this.ratioLabel.AutoSize  = true;
        this.ratioLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.ratioLabel.ForeColor = System.Drawing.Color.FromArgb(180, 200, 220);
        this.ratioLabel.Location  = new System.Drawing.Point(12, 64);
        this.ratioLabel.Name      = "ratioLabel";
        this.ratioLabel.Size      = new System.Drawing.Size(130, 15);
        this.ratioLabel.TabIndex  = 2;
        this.ratioLabel.Text      = "Compression ratio: —";

        // savedPathLabel
        this.savedPathLabel.AutoSize  = true;
        this.savedPathLabel.Font      = new System.Drawing.Font("Segoe UI", 9F);
        this.savedPathLabel.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.savedPathLabel.Location  = new System.Drawing.Point(12, 84);
        this.savedPathLabel.Name      = "savedPathLabel";
        this.savedPathLabel.Size      = new System.Drawing.Size(70, 15);
        this.savedPathLabel.TabIndex  = 3;
        this.savedPathLabel.Text      = "Saved to: —";

        // openFolderBtn
        this.openFolderBtn.BackColor                = System.Drawing.Color.FromArgb(44, 82, 130);
        this.openFolderBtn.Cursor                   = System.Windows.Forms.Cursors.Hand;
        this.openFolderBtn.Enabled                  = false;
        this.openFolderBtn.FlatAppearance.BorderSize = 0;
        this.openFolderBtn.FlatStyle                = System.Windows.Forms.FlatStyle.Flat;
        this.openFolderBtn.Font                     = new System.Drawing.Font("Segoe UI", 9F);
        this.openFolderBtn.ForeColor                = System.Drawing.Color.White;
        this.openFolderBtn.Location                 = new System.Drawing.Point(12, 104);
        this.openFolderBtn.Name                     = "openFolderBtn";
        this.openFolderBtn.Size                     = new System.Drawing.Size(180, 20);
        this.openFolderBtn.TabIndex                 = 4;
        this.openFolderBtn.Text                     = "📂 Open Output Folder";
        this.openFolderBtn.UseVisualStyleBackColor  = false;
        this.openFolderBtn.Click += new System.EventHandler(this.openFolderBtn_Click);

        // ══════════════════════════════════════════════════════════════════
        // logGroup  (activity log listbox)
        // ══════════════════════════════════════════════════════════════════
        this.logGroup.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
        this.logGroup.Controls.Add(this.logList);
        this.logGroup.Font      = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.logGroup.ForeColor = System.Drawing.Color.FromArgb(82, 196, 255);
        this.logGroup.Location  = new System.Drawing.Point(16, 518);
        this.logGroup.Name      = "logGroup";
        this.logGroup.Padding   = new System.Windows.Forms.Padding(8);
        this.logGroup.Size      = new System.Drawing.Size(652, 258);
        this.logGroup.TabIndex  = 7;
        this.logGroup.TabStop   = false;
        this.logGroup.Text      = "📋 Activity Log";

        // logList
        this.logList.BackColor      = System.Drawing.Color.FromArgb(12, 16, 28);
        this.logList.BorderStyle    = System.Windows.Forms.BorderStyle.None;
        this.logList.Dock           = System.Windows.Forms.DockStyle.Fill;
        this.logList.Font           = new System.Drawing.Font("Consolas", 8.5F);
        this.logList.ForeColor      = System.Drawing.Color.FromArgb(150, 200, 150);
        this.logList.FormattingEnabled = true;
        this.logList.ItemHeight     = 14;
        this.logList.Location       = new System.Drawing.Point(8, 22);
        this.logList.Name           = "logList";
        this.logList.SelectionMode  = System.Windows.Forms.SelectionMode.None;
        this.logList.Size           = new System.Drawing.Size(636, 228);
        this.logList.TabIndex       = 0;

        // ══════════════════════════════════════════════════════════════════
        // MainForm
        // ══════════════════════════════════════════════════════════════════
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor           = System.Drawing.Color.FromArgb(18, 22, 36);
        this.ClientSize          = new System.Drawing.Size(684, 791);
        this.Controls.Add(this.logGroup);
        this.Controls.Add(this.resultsGroup);
        this.Controls.Add(this.progressGroup);
        this.Controls.Add(this.cancelBtn);
        this.Controls.Add(this.sendBtn);
        this.Controls.Add(this.fileGroup);
        this.Controls.Add(this.connectionGroup);
        this.Controls.Add(this.headerPanel);
        this.Font            = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize     = new System.Drawing.Size(700, 830);
        this.Name            = "MainForm";
        this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text            = "GZip Compression Client";

        // Resume layouts
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.connectionGroup.ResumeLayout(false);
        this.connectionGroup.PerformLayout();
        this.fileGroup.ResumeLayout(false);
        this.fileGroup.PerformLayout();
        this.progressGroup.ResumeLayout(false);
        this.progressGroup.PerformLayout();
        this.resultsGroup.ResumeLayout(false);
        this.resultsGroup.PerformLayout();
        this.logGroup.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    // ── Control field declarations (required by the designer) ──────────────
    private System.Windows.Forms.Panel          headerPanel;
    private System.Windows.Forms.Label          titleLabel;
    private System.Windows.Forms.Label          subtitleLabel;

    private System.Windows.Forms.GroupBox       connectionGroup;
    private System.Windows.Forms.Label          hostLabel;
    private System.Windows.Forms.TextBox        hostBox;
    private System.Windows.Forms.Label          portLabel;
    private System.Windows.Forms.TextBox        portBox;

    private System.Windows.Forms.GroupBox       fileGroup;
    private System.Windows.Forms.TextBox        filePathBox;
    private System.Windows.Forms.Button         browseBtn;
    private System.Windows.Forms.Label          fileSizeLabel;

    private System.Windows.Forms.Button         sendBtn;
    private System.Windows.Forms.Button         cancelBtn;

    private System.Windows.Forms.GroupBox       progressGroup;
    private System.Windows.Forms.ProgressBar    progressBar;
    private System.Windows.Forms.Label          statusLabel;

    private System.Windows.Forms.GroupBox       resultsGroup;
    private System.Windows.Forms.Label          originalSizeLabel;
    private System.Windows.Forms.Label          compressedSizeLabel;
    private System.Windows.Forms.Label          ratioLabel;
    private System.Windows.Forms.Label          savedPathLabel;
    private System.Windows.Forms.Button         openFolderBtn;

    private System.Windows.Forms.GroupBox       logGroup;
    private System.Windows.Forms.ListBox        logList;
}
