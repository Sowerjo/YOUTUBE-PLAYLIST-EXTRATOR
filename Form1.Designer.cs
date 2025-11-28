namespace PlaylistYouTubeExtractor;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.label1 = new System.Windows.Forms.Label();
        this.txtPlaylistId = new System.Windows.Forms.TextBox();
        this.btnExtract = new System.Windows.Forms.Button();
        this.btnSelectSave = new System.Windows.Forms.Button();
        this.statusStrip1 = new System.Windows.Forms.StatusStrip();
        this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
        this.progressBar1 = new System.Windows.Forms.ProgressBar();
        this.lblCount = new System.Windows.Forms.Label();
        this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
        this.statusStrip1.SuspendLayout();
        this.SuspendLayout();
        // 
        // label1
        // 
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(12, 18);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(165, 15);
        this.label1.TabIndex = 0;
        this.label1.Text = "ID da Playlist do YouTube:";
        // 
        // txtPlaylistId
        // 
        this.txtPlaylistId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtPlaylistId.Location = new System.Drawing.Point(183, 15);
        this.txtPlaylistId.Name = "txtPlaylistId";
        this.txtPlaylistId.PlaceholderText = "Ex.: PLklYhYZsIZLiFcQYdFSi1ClL1li-qeoCH";
        this.txtPlaylistId.Size = new System.Drawing.Size(395, 23);
        this.txtPlaylistId.TabIndex = 1;
        // 
        // btnExtract
        // 
        this.btnExtract.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnExtract.Location = new System.Drawing.Point(584, 14);
        this.btnExtract.Name = "btnExtract";
        this.btnExtract.Size = new System.Drawing.Size(104, 25);
        this.btnExtract.TabIndex = 2;
        this.btnExtract.Text = "Extrair URLs";
        this.btnExtract.UseVisualStyleBackColor = true;
        this.btnExtract.Click += new System.EventHandler(this.btnExtract_Click);
        // 
        // btnSelectSave
        // 
        this.btnSelectSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnSelectSave.Location = new System.Drawing.Point(584, 55);
        this.btnSelectSave.Name = "btnSelectSave";
        this.btnSelectSave.Size = new System.Drawing.Size(104, 25);
        this.btnSelectSave.TabIndex = 3;
        this.btnSelectSave.Text = "Selecionar local";
        this.btnSelectSave.UseVisualStyleBackColor = true;
        this.btnSelectSave.Click += new System.EventHandler(this.btnSelectSave_Click);
        // 
        // statusStrip1
        // 
        this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
        this.statusStrip1.Location = new System.Drawing.Point(0, 129);
        this.statusStrip1.Name = "statusStrip1";
        this.statusStrip1.Size = new System.Drawing.Size(700, 22);
        this.statusStrip1.TabIndex = 4;
        this.statusStrip1.Text = "statusStrip1";
        // 
        // toolStripStatusLabel1
        // 
        this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
        this.toolStripStatusLabel1.Size = new System.Drawing.Size(39, 17);
        this.toolStripStatusLabel1.Text = "Pronto";
        // 
        // progressBar1
        // 
        this.progressBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.progressBar1.Location = new System.Drawing.Point(15, 90);
        this.progressBar1.Name = "progressBar1";
        this.progressBar1.Size = new System.Drawing.Size(673, 23);
        this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
        this.progressBar1.TabIndex = 5;
        this.progressBar1.Visible = false;
        // 
        // lblCount
        // 
        this.lblCount.AutoSize = true;
        this.lblCount.Location = new System.Drawing.Point(15, 60);
        this.lblCount.Name = "lblCount";
        this.lblCount.Size = new System.Drawing.Size(153, 15);
        this.lblCount.TabIndex = 6;
        this.lblCount.Text = "Vídeos encontrados: 0";
        // 
        // saveFileDialog1
        // 
        this.saveFileDialog1.DefaultExt = "csv";
        this.saveFileDialog1.Filter = "CSV (*.csv)|*.csv";
        this.saveFileDialog1.Title = "Salvar arquivo CSV";
        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(700, 151);
        this.Controls.Add(this.lblCount);
        this.Controls.Add(this.progressBar1);
        this.Controls.Add(this.statusStrip1);
        this.Controls.Add(this.btnSelectSave);
        this.Controls.Add(this.btnExtract);
        this.Controls.Add(this.txtPlaylistId);
        this.Controls.Add(this.label1);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Extrator de URLs de Playlist do YouTube";
        this.statusStrip1.ResumeLayout(false);
        this.statusStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.TextBox txtPlaylistId;
    private System.Windows.Forms.Button btnExtract;
    private System.Windows.Forms.Button btnSelectSave;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    private System.Windows.Forms.ProgressBar progressBar1;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
}
