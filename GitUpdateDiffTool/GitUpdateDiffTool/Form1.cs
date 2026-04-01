using System.Diagnostics;
using System.IO.Compression;
using System.Text;

namespace GitUpdateDiffTool
{
    public partial class Form1 : Form
    {
        // 初始化表單並設定 Enter 鍵預設觸發建立 ZIP。
        public Form1()
        {
            InitializeComponent();
            AcceptButton = btnCreateZip;
        }

        // 選擇 Git Repository 資料夾，並在尚未指定輸出檔時帶入預設 ZIP 路徑。
        private void btnBrowseRepo_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "選擇 Git Repository 資料夾",
                InitialDirectory = Directory.Exists(txtRepoPath.Text) ? txtRepoPath.Text : Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            txtRepoPath.Text = dialog.SelectedPath;

            if (string.IsNullOrWhiteSpace(txtOutputZip.Text))
            {
                txtOutputZip.Text = BuildDefaultZipPath(dialog.SelectedPath, txtOldCommit.Text, txtNewCommit.Text);
            }
        }

        // 選擇輸出 ZIP 檔案位置與檔名。
        private void btnBrowseOutput_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Zip files (*.zip)|*.zip|All files (*.*)|*.*",
                Title = "選擇輸出 ZIP 檔案",
                FileName = string.IsNullOrWhiteSpace(txtOutputZip.Text)
                    ? Path.GetFileName(BuildDefaultZipPath(txtRepoPath.Text, txtOldCommit.Text, txtNewCommit.Text))
                    : Path.GetFileName(txtOutputZip.Text),
                InitialDirectory = GetInitialOutputDirectory()
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            txtOutputZip.Text = dialog.FileName;
        }

        // 依指定的兩個 commit 取出差異檔案，並從新 commit 建立 ZIP。
        private async void btnCreateZip_Click(object? sender, EventArgs e)
        {
            var repoPath = txtRepoPath.Text.Trim();
            var oldCommit = txtOldCommit.Text.Trim();
            var newCommit = txtNewCommit.Text.Trim();
            var outputZip = string.IsNullOrWhiteSpace(txtOutputZip.Text)
                ? BuildDefaultZipPath(repoPath, oldCommit, newCommit)
                : txtOutputZip.Text.Trim();

            if (string.IsNullOrWhiteSpace(repoPath))
            {
                ShowValidationMessage("請先選擇 Git 資料夾。", txtRepoPath);
                return;
            }

            if (string.IsNullOrWhiteSpace(oldCommit))
            {
                ShowValidationMessage("請輸入舊 commit。", txtOldCommit);
                return;
            }

            if (string.IsNullOrWhiteSpace(newCommit))
            {
                ShowValidationMessage("請輸入新 commit。", txtNewCommit);
                return;
            }

            outputZip = Path.GetFullPath(outputZip);
            txtOutputZip.Text = outputZip;
            ToggleBusyState(true);
            txtLog.Clear();

            try
            {
                AppendLog($"Repository：{repoPath}");
                AppendLog($"比對：{oldCommit} -> {newCommit}");

                var repositoryRoot = await ResolveRepositoryRootAsync(repoPath);
                AppendLog($"實際 Git Root：{repositoryRoot}");

                // 取得兩個 commit 之間符合 ACMRT 條件的變更檔案。
                var changedFiles = await GetChangedFilesAsync(repositoryRoot, oldCommit, newCommit);
                if (changedFiles.Count == 0)
                {
                    AppendLog("找不到符合 diff-filter=ACMRT 的變更檔案。");
                    MessageBox.Show(this, "這兩個 commit 之間沒有符合條件的變更檔案。", "無資料", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                AppendLog($"找到 {changedFiles.Count} 個檔案：");
                foreach (var file in changedFiles)
                {
                    AppendLog($"- {file}");
                }

                // 確保輸出目錄存在，若已有同名 ZIP 則先刪除。
                var outputDirectory = Path.GetDirectoryName(outputZip);
                Directory.CreateDirectory(string.IsNullOrWhiteSpace(outputDirectory) ? Environment.CurrentDirectory : outputDirectory);
                if (File.Exists(outputZip))
                {
                    File.Delete(outputZip);
                }

                await CreateArchiveAsync(repositoryRoot, newCommit, outputZip, changedFiles);

                // 將畫面上的執行紀錄一併寫入 ZIP，方便後續追查。
                AppendLog($"完成：{outputZip}");
                var logEntryName = BuildLogEntryName(oldCommit, newCommit);
                AppendLog($"附加紀錄：{logEntryName}");
                await AddLogFileToZipAsync(outputZip, logEntryName, txtLog.Text);
                MessageBox.Show(this, $"ZIP 已建立完成。\n\n{outputZip}", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendLog($"錯誤：{ex.Message}");
                MessageBox.Show(this, ex.Message, "執行失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ToggleBusyState(false);
            }
        }

        // 取得另存新檔對話框的預設資料夾。
        private string GetInitialOutputDirectory()
        {
            if (!string.IsNullOrWhiteSpace(txtOutputZip.Text))
            {
                var outputDirectory = Path.GetDirectoryName(txtOutputZip.Text);
                if (!string.IsNullOrWhiteSpace(outputDirectory) && Directory.Exists(outputDirectory))
                {
                    return outputDirectory;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtRepoPath.Text) && Directory.Exists(txtRepoPath.Text))
            {
                return txtRepoPath.Text;
            }

            return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        // 依輸入的 commit 組出預設 ZIP 檔名。
        private static string BuildDefaultZipPath(string repoPath, string oldCommit, string newCommit)
        {
            var directory = Directory.Exists(repoPath)
                ? repoPath
                : Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            var oldPart = ShortCommitName(oldCommit, "old");
            var newPart = ShortCommitName(newCommit, "new");
            return Path.Combine(directory, $"git-diff-{oldPart}-{newPart}.zip");
        }

        // 將 commit 字串整理成適合放入檔名的短字串。
        private static string ShortCommitName(string value, string fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return fallback;
            }

            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(value.Trim().Where(ch => !invalidChars.Contains(ch)).ToArray());
            if (sanitized.Length == 0)
            {
                return fallback;
            }

            return sanitized.Length > 7 ? sanitized[..7] : sanitized;
        }

        // 建立附加到 ZIP 內的紀錄檔名稱。
        private static string BuildLogEntryName(string oldCommit, string newCommit)
        {
            var oldPart = ShortCommitName(oldCommit, "old");
            var newPart = ShortCommitName(newCommit, "new");
            return $"git-diff-log-{oldPart}-{newPart}.txt";
        }

        // 確認使用者選擇的資料夾實際對應到哪個 Git Root。
        private async Task<string> ResolveRepositoryRootAsync(string workingDirectory)
        {
            if (!Directory.Exists(workingDirectory))
            {
                throw new DirectoryNotFoundException("找不到指定的 Git 資料夾。");
            }

            var result = await RunGitAsync(workingDirectory, ["rev-parse", "--show-toplevel"]);
            return result.StandardOutput.Trim();
        }

        // 取得兩個 commit 之間，新增/複製/修改/重新命名/型別變更的檔案清單。
        private async Task<List<string>> GetChangedFilesAsync(string repositoryRoot, string oldCommit, string newCommit)
        {
            var result = await RunGitAsync(repositoryRoot,
            [
                "diff-tree",
                "-r",
                "--no-commit-id",
                "--name-only",
                "--diff-filter=ACMRT",
                oldCommit,
                newCommit
            ]);

            return result.StandardOutput
                .Split([Environment.NewLine, "\n"], StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Distinct(StringComparer.Ordinal)
                .ToList();
        }

        // 使用 git archive 將指定檔案從目標 commit 匯出成 ZIP。
        private async Task CreateArchiveAsync(string repositoryRoot, string archiveSource, string outputZip, IReadOnlyCollection<string> files)
        {
            var arguments = new List<string>
            {
                "archive",
                "--format=zip",
                $"--output={outputZip}",
                archiveSource,
                "--"
            };

            arguments.AddRange(files);

            await RunGitAsync(repositoryRoot, arguments);
        }

        // 將畫面上的執行紀錄以文字檔形式附加到既有 ZIP 中。
        private static async Task AddLogFileToZipAsync(string outputZip, string entryName, string content)
        {
            using var archive = ZipFile.Open(outputZip, ZipArchiveMode.Update);
            archive.GetEntry(entryName)?.Delete();

            var entry = archive.CreateEntry(entryName, CompressionLevel.Fastest);
            await using var entryStream = entry.Open();
            using var writer = new StreamWriter(entryStream, new UTF8Encoding(false));
            await writer.WriteAsync(content);
        }

        // 執行 git 指令並回傳標準輸出/錯誤，失敗時拋出例外。
        private async Task<GitCommandResult> RunGitAsync(string workingDirectory, IReadOnlyList<string> arguments)
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = "git",
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            foreach (var argument in arguments)
            {
                process.StartInfo.ArgumentList.Add(argument);
            }

            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;

            if (process.ExitCode != 0)
            {
                var builder = new StringBuilder();
                builder.AppendLine("Git 指令執行失敗。");
                builder.AppendLine(string.Join(" ", arguments));

                var detail = string.IsNullOrWhiteSpace(error) ? output : error;
                if (!string.IsNullOrWhiteSpace(detail))
                {
                    builder.AppendLine();
                    builder.AppendLine(detail.Trim());
                }

                throw new InvalidOperationException(builder.ToString().Trim());
            }

            return new GitCommandResult(output, error);
        }

        // 執行期間鎖定畫面輸入，避免重複操作。
        private void ToggleBusyState(bool isBusy)
        {
            btnBrowseRepo.Enabled = !isBusy;
            btnBrowseOutput.Enabled = !isBusy;
            btnCreateZip.Enabled = !isBusy;
            txtRepoPath.Enabled = !isBusy;
            txtOldCommit.Enabled = !isBusy;
            txtNewCommit.Enabled = !isBusy;
            txtOutputZip.Enabled = !isBusy;
            Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;
        }

        // 顯示驗證訊息並將焦點移回對應控制項。
        private void ShowValidationMessage(string message, Control control)
        {
            MessageBox.Show(this, message, "資料不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        // 將執行訊息追加到下方紀錄區。
        private void AppendLog(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private sealed record GitCommandResult(string StandardOutput, string StandardError);
    }
}
