using PPTTranslator.Core.Models;
using PPTTranslator.Core.Services;
using PPTTranslator.Infrastructure.Configuration;
using PPTTranslator.Infrastructure.Logging;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PPTTranslator
{
    public partial class PptTranslator : Form
    {
        private readonly ConfigurationService _configurationService;
        private readonly LoggerService _loggerService;
        private readonly TranslationManager _translationManager;
        private readonly List<TranslationItem> _items;
        private CancellationTokenSource _translationCts;
        private DateTime _startedAtUtc;

        public PptTranslator()
        {
            InitializeComponent();

            _configurationService = new ConfigurationService();
            _loggerService = new LoggerService();
            _translationManager = new TranslationManager(_loggerService);
            _items = new List<TranslationItem>();

            sourceGrid.AutoGenerateColumns = false;
            targetGrid.AutoGenerateColumns = false;
            _sourceBindingSource.DataSource = _items;
            _targetBindingSource.DataSource = _items;
            sourceGrid.DataSource = _sourceBindingSource;
            targetGrid.DataSource = _targetBindingSource;

            ConfigureGridBindings();
            ConfigurePreviewPanelLayout();
            HookEvents();
            LoadConfiguration();
            UpdateProgress(0, 0, "Ready");
            ToggleRunningState(false);
        }

        private void HookEvents()
        {
            browseInputButton.Click += (_, __) => BrowseInput();
            browseOutputButton.Click += (_, __) => BrowseOutput();
            translateButton.Click += async (_, __) => await HandleTranslateClickAsync();
            pauseButton.Click += (_, __) => MessageBox.Show(
                "Pause chưa được hỗ trợ ở bản hiện tại.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            stopButton.Click += (_, __) => HandleStop();
            exportLogButton.Click += (_, __) => ExportLog();
            showApiKeyCheckbox.CheckedChanged += (_, __) => apiKeyTextBox.UseSystemPasswordChar = !showApiKeyCheckbox.Checked;
            aboutButton.Click += (_, __) => MessageBox.Show("PPT Translator v1.0.0", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            settingsButton.Click += (_, __) => MessageBox.Show("Settings sẽ được mở rộng ở phiên bản sau.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            glossaryButton.Click += (_, __) => MessageBox.Show("Glossary sẽ được mở rộng ở phiên bản sau.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            homeButton.Click += (_, __) => MessageBox.Show("Bạn đang ở màn hình Home.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ConfigureGridBindings()
        {

            var sourceIndex = RequireColumn(sourceGrid, "sourceIndexColumn");
            var sourceContent = RequireColumn(sourceGrid, "sourceContentColumn");
            var sourceStatus = RequireColumn(sourceGrid, "sourceStatusColumn");

            var targetIndex = RequireColumn(targetGrid, "targetIndexColumn");
            var targetContent = RequireColumn(targetGrid, "targetContentColumn");
            var targetStatus = RequireColumn(targetGrid, "targetStatusColumn");

            sourceIndex.DataPropertyName = nameof(TranslationItem.DisplayIndex);
            sourceContent.DataPropertyName = nameof(TranslationItem.OriginalText);
            sourceStatus.DataPropertyName = nameof(TranslationItem.Status);
            sourceContent.HeaderText = "Original Content";

            targetIndex.DataPropertyName = nameof(TranslationItem.DisplayIndex);
            targetContent.DataPropertyName = nameof(TranslationItem.TranslatedText);
            targetStatus.DataPropertyName = nameof(TranslationItem.Status);
            targetContent.HeaderText = "Translated Content";
        }

        private void ConfigurePreviewPanelLayout()
        {
            sourceGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            targetGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            previewPanel.Resize += (_, __) => UpdatePreviewGridLayout();
            UpdatePreviewGridLayout();
        }

        private void UpdatePreviewGridLayout()
        {
            const int spacing = 12;
            var availableWidth = Math.Max(previewPanel.ClientSize.Width - spacing, 2);
            var eachWidth = availableWidth / 2;
            var height = Math.Max(previewPanel.ClientSize.Height, 120);

            sourceGrid.Location = new Point(0, 0);
            sourceGrid.Size = new Size(eachWidth, height);
            targetGrid.Location = new Point(eachWidth + spacing, 0);
            targetGrid.Size = new Size(availableWidth - eachWidth, height);
        }

        private static DataGridViewColumn RequireColumn(DataGridView grid, string columnName)
        {
            var column = grid.Columns[columnName];
            if (column == null)
            {
                throw new InvalidOperationException($"Missing grid column '{columnName}' in designer.");
            }

            return column;
        }

        private void LoadConfiguration()
        {
            var config = _configurationService.Load();
            inputFileTextBox.Text = config.LastInputFilePath ?? string.Empty;
            outputFileTextBox.Text = config.LastOutputFilePath ?? string.Empty;
            openAiRadio.Checked = config.Engine == TranslationEngine.OpenAI;
            deepLRadio.Checked = config.Engine == TranslationEngine.DeepL;
            apiKeyTextBox.Text = config.ApiKey ?? string.Empty;
            sourceLanguageComboBox.SelectedItem = string.IsNullOrWhiteSpace(config.SourceLanguage) ? "Vietnamese" : config.SourceLanguage;
            targetLanguageComboBox.SelectedItem = string.IsNullOrWhiteSpace(config.TargetLanguage) ? "English" : config.TargetLanguage;
        }

        private void SaveConfiguration()
        {
            var config = new AppConfiguration
            {
                LastInputFilePath = inputFileTextBox.Text.Trim(),
                LastOutputFilePath = outputFileTextBox.Text.Trim(),
                Engine = openAiRadio.Checked ? TranslationEngine.OpenAI : TranslationEngine.DeepL,
                SourceLanguage = sourceLanguageComboBox.SelectedItem.ToString(),
                TargetLanguage = targetLanguageComboBox.SelectedItem.ToString(),
                ApiKey = apiKeyTextBox.Text
            };
            _configurationService.Save(config);
        }

        private void BrowseInput()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "PowerPoint file (*.pptx)|*.pptx";
                dialog.Title = "Select input file";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    inputFileTextBox.Text = dialog.FileName;
                    if (string.IsNullOrWhiteSpace(outputFileTextBox.Text))
                    {
                        outputFileTextBox.Text = Path.Combine(
                            Path.GetDirectoryName(dialog.FileName) ?? string.Empty,
                            Path.GetFileNameWithoutExtension(dialog.FileName) + "_EN.pptx");
                    }
                }
            }
        }

        private void BrowseOutput()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PowerPoint file (*.pptx)|*.pptx";
                dialog.Title = "Select output file";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    outputFileTextBox.Text = dialog.FileName;
                }
            }
        }

        private async Task HandleTranslateClickAsync()
        {
            try
            {
                SaveConfiguration();
                _translationCts = new CancellationTokenSource();
                var translator = openAiRadio.Checked
                    ? (ITranslationService)new OpenAITranslationService(apiKeyTextBox.Text)
                    : new DeepLTranslationService(apiKeyTextBox.Text);

                ToggleRunningState(true);
                _startedAtUtc = DateTime.UtcNow;
                _items.Clear();
                _sourceBindingSource.ResetBindings(false);
                _targetBindingSource.ResetBindings(false);

                var progress = new Progress<TranslationProgress>(report =>
                {
                    if (report.LatestItem != null)
                    {
                        UpsertItem(report.LatestItem);
                    }
                    _sourceBindingSource.ResetBindings(false);
                    _targetBindingSource.ResetBindings(false);
                    UpdateProgress(report.CompletedItems, report.TotalItems, report.Message);
                });

                await _translationManager.TranslateAsync(
                    inputFileTextBox.Text,
                    outputFileTextBox.Text,
                    sourceLanguageComboBox.SelectedItem.ToString(),
                    targetLanguageComboBox.SelectedItem.ToString(),
                    translator,
                    progress,
                    _translationCts.Token);

                UpdateProgress(_items.Count, _items.Count, "Done");
                MessageBox.Show("Dịch hoàn tất.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                if (_translationCts != null && _translationCts.IsCancellationRequested)
                {
                    UpdateProgress(0, _items.Count, "Canceled");
                    MessageBox.Show("Tác vụ đã được hủy.", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _loggerService.LogError("Translate interrupted unexpectedly.", new TimeoutException("Unexpected cancellation without user request."));
                    MessageBox.Show("Tiến trình dịch bị gián đoạn do timeout hoặc quota. Vui lòng thử lại.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                _loggerService.LogError("Translate failed.", ex);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ToggleRunningState(false);
                _translationCts = null;
            }
        }

        private void HandleStop()
        {
            _translationCts?.Cancel();
        }

        private void ExportLog()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text (*.txt)|*.txt";
                dialog.FileName = "ppttranslator-log.txt";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    File.Copy(_loggerService.LogFilePath, dialog.FileName, true);
                    MessageBox.Show("Đã xuất log.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void UpdateProgress(int completed, int total, string message)
        {
            var boundedTotal = Math.Max(total, 1);
            var percentage = Math.Min(100, Math.Max(0, completed * 100 / boundedTotal));
            progressBar.Value = percentage;
            progressStatusLabel.Text = message;
            percentageLabel.Text = percentage + "%";
            var elapsed = DateTime.UtcNow - _startedAtUtc;
            elapsedLabel.Text = "Elapsed: " + elapsed.ToString(@"hh\:mm\:ss");
        }

        private void ToggleRunningState(bool isRunning)
        {
            translateButton.Enabled = !isRunning;
            pauseButton.Enabled = isRunning;
            stopButton.Enabled = isRunning;
        }

        private void UpsertItem(TranslationItem item)
        {
            var itemIndex = Math.Max(item.DisplayIndex - 1, 0);
            if (itemIndex < _items.Count)
            {
                _items[itemIndex] = item;
            }
            else if (itemIndex == _items.Count)
            {
                _items.Add(item);
            }
        }

    }
}
