namespace PPTTranslator
{
    partial class PptTranslator
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.BindingSource _sourceBindingSource;
        private System.Windows.Forms.BindingSource _targetBindingSource;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Button glossaryButton;
        private System.Windows.Forms.Button aboutButton;
        private System.Windows.Forms.Label sidebarTitleLabel;
        private System.Windows.Forms.Label sidebarSloganLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._sourceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this._targetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.aboutButton = new System.Windows.Forms.Button();
            this.glossaryButton = new System.Windows.Forms.Button();
            this.settingsButton = new System.Windows.Forms.Button();
            this.homeButton = new System.Windows.Forms.Button();
            this.sidebarSloganLabel = new System.Windows.Forms.Label();
            this.sidebarTitleLabel = new System.Windows.Forms.Label();
            this.footerLabel = new System.Windows.Forms.Label();
            this.progressStatusLabel = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.percentageLabel = new System.Windows.Forms.Label();
            this.elapsedLabel = new System.Windows.Forms.Label();
            this.progressPanel = new System.Windows.Forms.Panel();
            this.sourceGrid = new System.Windows.Forms.DataGridView();
            this.sourceIndexColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sourceContentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sourceStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetGrid = new System.Windows.Forms.DataGridView();
            this.targetIndexColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetContentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.targetStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previewPanel = new System.Windows.Forms.Panel();
            this.translateButton = new System.Windows.Forms.Button();
            this.pauseButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.exportLogButton = new System.Windows.Forms.Button();
            this.controlPanel = new System.Windows.Forms.Panel();
            this.inputFileTextBox = new System.Windows.Forms.TextBox();
            this.outputFileTextBox = new System.Windows.Forms.TextBox();
            this.browseInputButton = new System.Windows.Forms.Button();
            this.browseOutputButton = new System.Windows.Forms.Button();
            this.sourceLanguageComboBox = new System.Windows.Forms.ComboBox();
            this.targetLanguageComboBox = new System.Windows.Forms.ComboBox();
            this.openAiRadio = new System.Windows.Forms.RadioButton();
            this.deepLRadio = new System.Windows.Forms.RadioButton();
            this.apiKeyTextBox = new System.Windows.Forms.TextBox();
            this.showApiKeyCheckbox = new System.Windows.Forms.CheckBox();
            this.configPanel = new System.Windows.Forms.Panel();
            this.headerTitleLabel = new System.Windows.Forms.Label();
            this.headerSubtitleLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this._sourceBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._targetBindingSource)).BeginInit();
            this.sidebarPanel.SuspendLayout();
            this.progressPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sourceGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.targetGrid)).BeginInit();
            this.previewPanel.SuspendLayout();
            this.controlPanel.SuspendLayout();
            this.configPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(54)))), ((int)(((byte)(115)))));
            this.sidebarPanel.Controls.Add(this.aboutButton);
            this.sidebarPanel.Controls.Add(this.glossaryButton);
            this.sidebarPanel.Controls.Add(this.settingsButton);
            this.sidebarPanel.Controls.Add(this.homeButton);
            this.sidebarPanel.Controls.Add(this.sidebarSloganLabel);
            this.sidebarPanel.Controls.Add(this.sidebarTitleLabel);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(196, 761);
            this.sidebarPanel.TabIndex = 0;
            // 
            // aboutButton
            // 
            this.aboutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.aboutButton.ForeColor = System.Drawing.Color.White;
            this.aboutButton.Location = new System.Drawing.Point(15, 313);
            this.aboutButton.Name = "aboutButton";
            this.aboutButton.Size = new System.Drawing.Size(160, 42);
            this.aboutButton.TabIndex = 4;
            this.aboutButton.Text = "About";
            this.aboutButton.UseVisualStyleBackColor = true;
            // 
            // glossaryButton
            // 
            this.glossaryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.glossaryButton.ForeColor = System.Drawing.Color.White;
            this.glossaryButton.Location = new System.Drawing.Point(15, 264);
            this.glossaryButton.Name = "glossaryButton";
            this.glossaryButton.Size = new System.Drawing.Size(160, 42);
            this.glossaryButton.TabIndex = 3;
            this.glossaryButton.Text = "Glossary";
            this.glossaryButton.UseVisualStyleBackColor = true;
            // 
            // settingsButton
            // 
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.ForeColor = System.Drawing.Color.White;
            this.settingsButton.Location = new System.Drawing.Point(15, 215);
            this.settingsButton.Name = "settingsButton";
            this.settingsButton.Size = new System.Drawing.Size(160, 42);
            this.settingsButton.TabIndex = 2;
            this.settingsButton.Text = "Settings";
            this.settingsButton.UseVisualStyleBackColor = true;
            // 
            // homeButton
            // 
            this.homeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.homeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeButton.ForeColor = System.Drawing.Color.White;
            this.homeButton.Location = new System.Drawing.Point(15, 166);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(160, 42);
            this.homeButton.TabIndex = 1;
            this.homeButton.Text = "Home";
            this.homeButton.UseVisualStyleBackColor = false;
            // 
            // sidebarSloganLabel
            // 
            this.sidebarSloganLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sidebarSloganLabel.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.sidebarSloganLabel.ForeColor = System.Drawing.Color.White;
            this.sidebarSloganLabel.Location = new System.Drawing.Point(0, 650);
            this.sidebarSloganLabel.Name = "sidebarSloganLabel";
            this.sidebarSloganLabel.Size = new System.Drawing.Size(196, 111);
            this.sidebarSloganLabel.TabIndex = 5;
            this.sidebarSloganLabel.Text = "Translate Smart\r\nWork Better";
            this.sidebarSloganLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sidebarTitleLabel
            // 
            this.sidebarTitleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.sidebarTitleLabel.ForeColor = System.Drawing.Color.White;
            this.sidebarTitleLabel.Location = new System.Drawing.Point(15, 20);
            this.sidebarTitleLabel.Name = "sidebarTitleLabel";
            this.sidebarTitleLabel.Size = new System.Drawing.Size(178, 125);
            this.sidebarTitleLabel.TabIndex = 0;
            this.sidebarTitleLabel.Text = "PPT\r\nTranslator";
            this.sidebarTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // footerLabel
            // 
            this.footerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(84)))), ((int)(((byte)(120)))));
            this.footerLabel.Location = new System.Drawing.Point(1064, 738);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new System.Drawing.Size(298, 23);
            this.footerLabel.TabIndex = 6;
            this.footerLabel.Text = "Version 1.0.0 | Powered by ERMIS";
            this.footerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // progressStatusLabel
            // 
            this.progressStatusLabel.Location = new System.Drawing.Point(12, 13);
            this.progressStatusLabel.Name = "progressStatusLabel";
            this.progressStatusLabel.Size = new System.Drawing.Size(226, 22);
            this.progressStatusLabel.TabIndex = 0;
            this.progressStatusLabel.Text = "Ready";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(250, 12);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(646, 23);
            this.progressBar.TabIndex = 1;
            // 
            // percentageLabel
            // 
            this.percentageLabel.Location = new System.Drawing.Point(902, 13);
            this.percentageLabel.Name = "percentageLabel";
            this.percentageLabel.Size = new System.Drawing.Size(54, 22);
            this.percentageLabel.TabIndex = 2;
            this.percentageLabel.Text = "0%";
            // 
            // elapsedLabel
            // 
            this.elapsedLabel.Location = new System.Drawing.Point(962, 13);
            this.elapsedLabel.Name = "elapsedLabel";
            this.elapsedLabel.Size = new System.Drawing.Size(180, 22);
            this.elapsedLabel.TabIndex = 3;
            this.elapsedLabel.Text = "Elapsed: 00:00:00";
            // 
            // progressPanel
            // 
            this.progressPanel.BackColor = System.Drawing.Color.White;
            this.progressPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.progressPanel.Controls.Add(this.elapsedLabel);
            this.progressPanel.Controls.Add(this.percentageLabel);
            this.progressPanel.Controls.Add(this.progressBar);
            this.progressPanel.Controls.Add(this.progressStatusLabel);
            this.progressPanel.Location = new System.Drawing.Point(202, 687);
            this.progressPanel.Name = "progressPanel";
            this.progressPanel.Size = new System.Drawing.Size(1160, 48);
            this.progressPanel.TabIndex = 5;
            // 
            // sourceGrid
            // 
            this.sourceGrid.AllowUserToAddRows = false;
            this.sourceGrid.AllowUserToDeleteRows = false;
            this.sourceGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sourceGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.sourceIndexColumn,
            this.sourceContentColumn,
            this.sourceStatusColumn});
            this.sourceGrid.Location = new System.Drawing.Point(0, 0);
            this.sourceGrid.Name = "sourceGrid";
            this.sourceGrid.ReadOnly = true;
            this.sourceGrid.RowHeadersVisible = false;
            this.sourceGrid.RowTemplate.Height = 24;
            this.sourceGrid.Size = new System.Drawing.Size(574, 304);
            this.sourceGrid.TabIndex = 0;
            // 
            // sourceIndexColumn
            // 
            this.sourceIndexColumn.HeaderText = "#";
            this.sourceIndexColumn.Name = "sourceIndexColumn";
            this.sourceIndexColumn.ReadOnly = true;
            this.sourceIndexColumn.Width = 55;
            // 
            // sourceContentColumn
            // 
            this.sourceContentColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.sourceContentColumn.HeaderText = "Content Preview";
            this.sourceContentColumn.Name = "sourceContentColumn";
            this.sourceContentColumn.ReadOnly = true;
            // 
            // sourceStatusColumn
            // 
            this.sourceStatusColumn.HeaderText = "Status";
            this.sourceStatusColumn.Name = "sourceStatusColumn";
            this.sourceStatusColumn.ReadOnly = true;
            this.sourceStatusColumn.Width = 120;
            // 
            // targetGrid
            // 
            this.targetGrid.AllowUserToAddRows = false;
            this.targetGrid.AllowUserToDeleteRows = false;
            this.targetGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.targetGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.targetIndexColumn,
            this.targetContentColumn,
            this.targetStatusColumn});
            this.targetGrid.Location = new System.Drawing.Point(586, 0);
            this.targetGrid.Name = "targetGrid";
            this.targetGrid.ReadOnly = true;
            this.targetGrid.RowHeadersVisible = false;
            this.targetGrid.RowTemplate.Height = 24;
            this.targetGrid.Size = new System.Drawing.Size(574, 304);
            this.targetGrid.TabIndex = 1;
            // 
            // targetIndexColumn
            // 
            this.targetIndexColumn.HeaderText = "#";
            this.targetIndexColumn.Name = "targetIndexColumn";
            this.targetIndexColumn.ReadOnly = true;
            this.targetIndexColumn.Width = 55;
            // 
            // targetContentColumn
            // 
            this.targetContentColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.targetContentColumn.HeaderText = "Content Preview";
            this.targetContentColumn.Name = "targetContentColumn";
            this.targetContentColumn.ReadOnly = true;
            // 
            // targetStatusColumn
            // 
            this.targetStatusColumn.HeaderText = "Status";
            this.targetStatusColumn.Name = "targetStatusColumn";
            this.targetStatusColumn.ReadOnly = true;
            this.targetStatusColumn.Width = 120;
            // 
            // previewPanel
            // 
            this.previewPanel.Controls.Add(this.targetGrid);
            this.previewPanel.Controls.Add(this.sourceGrid);
            this.previewPanel.Location = new System.Drawing.Point(202, 377);
            this.previewPanel.Name = "previewPanel";
            this.previewPanel.Size = new System.Drawing.Size(1160, 304);
            this.previewPanel.TabIndex = 4;
            // 
            // translateButton
            // 
            this.translateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(132)))), ((int)(((byte)(255)))));
            this.translateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.translateButton.ForeColor = System.Drawing.Color.White;
            this.translateButton.Location = new System.Drawing.Point(0, 8);
            this.translateButton.Name = "translateButton";
            this.translateButton.Size = new System.Drawing.Size(220, 40);
            this.translateButton.TabIndex = 0;
            this.translateButton.Text = "▶ Translate";
            this.translateButton.UseVisualStyleBackColor = false;
            // 
            // pauseButton
            // 
            this.pauseButton.Location = new System.Drawing.Point(229, 8);
            this.pauseButton.Name = "pauseButton";
            this.pauseButton.Size = new System.Drawing.Size(112, 40);
            this.pauseButton.TabIndex = 1;
            this.pauseButton.Text = "❚❚ Pause";
            this.pauseButton.UseVisualStyleBackColor = true;
            // 
            // stopButton
            // 
            this.stopButton.Location = new System.Drawing.Point(353, 8);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(112, 40);
            this.stopButton.TabIndex = 2;
            this.stopButton.Text = "■ Stop";
            this.stopButton.UseVisualStyleBackColor = true;
            // 
            // exportLogButton
            // 
            this.exportLogButton.Location = new System.Drawing.Point(1025, 8);
            this.exportLogButton.Name = "exportLogButton";
            this.exportLogButton.Size = new System.Drawing.Size(120, 40);
            this.exportLogButton.TabIndex = 3;
            this.exportLogButton.Text = "Export Log";
            this.exportLogButton.UseVisualStyleBackColor = true;
            // 
            // controlPanel
            // 
            this.controlPanel.Controls.Add(this.exportLogButton);
            this.controlPanel.Controls.Add(this.stopButton);
            this.controlPanel.Controls.Add(this.pauseButton);
            this.controlPanel.Controls.Add(this.translateButton);
            this.controlPanel.Location = new System.Drawing.Point(202, 315);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(1160, 56);
            this.controlPanel.TabIndex = 3;
            // 
            // inputFileTextBox
            // 
            this.inputFileTextBox.Location = new System.Drawing.Point(20, 41);
            this.inputFileTextBox.Name = "inputFileTextBox";
            this.inputFileTextBox.Size = new System.Drawing.Size(410, 25);
            this.inputFileTextBox.TabIndex = 0;
            // 
            // outputFileTextBox
            // 
            this.outputFileTextBox.Location = new System.Drawing.Point(20, 120);
            this.outputFileTextBox.Name = "outputFileTextBox";
            this.outputFileTextBox.Size = new System.Drawing.Size(410, 25);
            this.outputFileTextBox.TabIndex = 1;
            // 
            // browseInputButton
            // 
            this.browseInputButton.Location = new System.Drawing.Point(440, 40);
            this.browseInputButton.Name = "browseInputButton";
            this.browseInputButton.Size = new System.Drawing.Size(110, 27);
            this.browseInputButton.TabIndex = 2;
            this.browseInputButton.Text = "Browse...";
            this.browseInputButton.UseVisualStyleBackColor = true;
            // 
            // browseOutputButton
            // 
            this.browseOutputButton.Location = new System.Drawing.Point(440, 119);
            this.browseOutputButton.Name = "browseOutputButton";
            this.browseOutputButton.Size = new System.Drawing.Size(110, 27);
            this.browseOutputButton.TabIndex = 3;
            this.browseOutputButton.Text = "Browse...";
            this.browseOutputButton.UseVisualStyleBackColor = true;
            // 
            // sourceLanguageComboBox
            // 
            this.sourceLanguageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sourceLanguageComboBox.FormattingEnabled = true;
            this.sourceLanguageComboBox.Items.AddRange(new object[] {
            "Vietnamese",
            "English",
            "Korean"});
            this.sourceLanguageComboBox.Location = new System.Drawing.Point(575, 41);
            this.sourceLanguageComboBox.Name = "sourceLanguageComboBox";
            this.sourceLanguageComboBox.Size = new System.Drawing.Size(220, 25);
            this.sourceLanguageComboBox.TabIndex = 4;
            // 
            // targetLanguageComboBox
            // 
            this.targetLanguageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.targetLanguageComboBox.FormattingEnabled = true;
            this.targetLanguageComboBox.Items.AddRange(new object[] {
            "Vietnamese",
            "English",
            "Korean"});
            this.targetLanguageComboBox.Location = new System.Drawing.Point(575, 120);
            this.targetLanguageComboBox.Name = "targetLanguageComboBox";
            this.targetLanguageComboBox.Size = new System.Drawing.Size(220, 25);
            this.targetLanguageComboBox.TabIndex = 5;
            // 
            // openAiRadio
            // 
            this.openAiRadio.AutoSize = true;
            this.openAiRadio.Checked = true;
            this.openAiRadio.Location = new System.Drawing.Point(820, 41);
            this.openAiRadio.Name = "openAiRadio";
            this.openAiRadio.Size = new System.Drawing.Size(173, 23);
            this.openAiRadio.TabIndex = 6;
            this.openAiRadio.TabStop = true;
            this.openAiRadio.Text = "Gemini (Recommended)";
            // 
            // deepLRadio
            // 
            this.deepLRadio.AutoSize = true;
            this.deepLRadio.Location = new System.Drawing.Point(820, 70);
            this.deepLRadio.Name = "deepLRadio";
            this.deepLRadio.Size = new System.Drawing.Size(66, 23);
            this.deepLRadio.TabIndex = 7;
            this.deepLRadio.Text = "DeepL";
            // 
            // apiKeyTextBox
            // 
            this.apiKeyTextBox.Location = new System.Drawing.Point(820, 119);
            this.apiKeyTextBox.Name = "apiKeyTextBox";
            this.apiKeyTextBox.Size = new System.Drawing.Size(220, 25);
            this.apiKeyTextBox.TabIndex = 8;
            this.apiKeyTextBox.UseSystemPasswordChar = true;
            // 
            // showApiKeyCheckbox
            // 
            this.showApiKeyCheckbox.Location = new System.Drawing.Point(1050, 119);
            this.showApiKeyCheckbox.Name = "showApiKeyCheckbox";
            this.showApiKeyCheckbox.Size = new System.Drawing.Size(80, 24);
            this.showApiKeyCheckbox.TabIndex = 9;
            this.showApiKeyCheckbox.Text = "Show";
            // 
            // configPanel
            // 
            this.configPanel.BackColor = System.Drawing.Color.White;
            this.configPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.configPanel.Controls.Add(this.showApiKeyCheckbox);
            this.configPanel.Controls.Add(this.apiKeyTextBox);
            this.configPanel.Controls.Add(this.deepLRadio);
            this.configPanel.Controls.Add(this.openAiRadio);
            this.configPanel.Controls.Add(this.targetLanguageComboBox);
            this.configPanel.Controls.Add(this.sourceLanguageComboBox);
            this.configPanel.Controls.Add(this.browseOutputButton);
            this.configPanel.Controls.Add(this.browseInputButton);
            this.configPanel.Controls.Add(this.outputFileTextBox);
            this.configPanel.Controls.Add(this.inputFileTextBox);
            this.configPanel.Location = new System.Drawing.Point(202, 137);
            this.configPanel.Name = "configPanel";
            this.configPanel.Size = new System.Drawing.Size(1160, 172);
            this.configPanel.TabIndex = 2;
            // 
            // headerTitleLabel
            // 
            this.headerTitleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.headerTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(39)))), ((int)(((byte)(97)))));
            this.headerTitleLabel.Location = new System.Drawing.Point(16, 12);
            this.headerTitleLabel.Name = "headerTitleLabel";
            this.headerTitleLabel.Size = new System.Drawing.Size(764, 50);
            this.headerTitleLabel.TabIndex = 0;
            this.headerTitleLabel.Text = "Automatic PowerPoint Translation";
            // 
            // headerSubtitleLabel
            // 
            this.headerSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.headerSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(116)))));
            this.headerSubtitleLabel.Location = new System.Drawing.Point(16, 62);
            this.headerSubtitleLabel.Name = "headerSubtitleLabel";
            this.headerSubtitleLabel.Size = new System.Drawing.Size(944, 37);
            this.headerSubtitleLabel.TabIndex = 1;
            this.headerSubtitleLabel.Text = "Translate your PPTX file from Vietnamese to English/Korean with AI";
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.headerPanel.Controls.Add(this.headerSubtitleLabel);
            this.headerPanel.Controls.Add(this.headerTitleLabel);
            this.headerPanel.Location = new System.Drawing.Point(202, 12);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1160, 118);
            this.headerPanel.TabIndex = 1;
            // 
            // PptTranslator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1374, 761);
            this.Controls.Add(this.footerLabel);
            this.Controls.Add(this.progressPanel);
            this.Controls.Add(this.previewPanel);
            this.Controls.Add(this.controlPanel);
            this.Controls.Add(this.configPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1200, 760);
            this.Name = "PptTranslator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PPT Translator - Vietnamese to English/Korean";
            ((System.ComponentModel.ISupportInitialize)(this._sourceBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._targetBindingSource)).EndInit();
            this.sidebarPanel.ResumeLayout(false);
            this.progressPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sourceGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.targetGrid)).EndInit();
            this.previewPanel.ResumeLayout(false);
            this.controlPanel.ResumeLayout(false);
            this.configPanel.ResumeLayout(false);
            this.configPanel.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label footerLabel;
        private System.Windows.Forms.Label progressStatusLabel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label percentageLabel;
        private System.Windows.Forms.Label elapsedLabel;
        private System.Windows.Forms.Panel progressPanel;
        private System.Windows.Forms.DataGridView sourceGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn sourceIndexColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sourceContentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sourceStatusColumn;
        private System.Windows.Forms.DataGridView targetGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn targetIndexColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn targetContentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn targetStatusColumn;
        private System.Windows.Forms.Panel previewPanel;
        private System.Windows.Forms.Button translateButton;
        private System.Windows.Forms.Button pauseButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button exportLogButton;
        private System.Windows.Forms.Panel controlPanel;
        private System.Windows.Forms.TextBox inputFileTextBox;
        private System.Windows.Forms.TextBox outputFileTextBox;
        private System.Windows.Forms.Button browseInputButton;
        private System.Windows.Forms.Button browseOutputButton;
        private System.Windows.Forms.ComboBox sourceLanguageComboBox;
        private System.Windows.Forms.ComboBox targetLanguageComboBox;
        private System.Windows.Forms.RadioButton openAiRadio;
        private System.Windows.Forms.RadioButton deepLRadio;
        private System.Windows.Forms.TextBox apiKeyTextBox;
        private System.Windows.Forms.CheckBox showApiKeyCheckbox;
        private System.Windows.Forms.Panel configPanel;
        private System.Windows.Forms.Label headerTitleLabel;
        private System.Windows.Forms.Label headerSubtitleLabel;
        private System.Windows.Forms.Panel headerPanel;
    }
}
