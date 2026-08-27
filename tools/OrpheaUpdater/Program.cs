using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrpheaUpdater
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length != 4 || args[0] != "--apply" || !int.TryParse(args[3], out int processId))
            {
                MessageBox.Show("Parâmetros de atualização inválidos.", "Orphea Core Updater", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new UpdateForm(args[1], args[2], processId));
        }
    }

    internal sealed class UpdateForm : Form
    {
        private readonly string package;
        private readonly string target;
		private readonly string backupRoot;
        private readonly int processId;
        private readonly Label status;
        private readonly Label percent;
        private readonly ProgressBar progress;

        internal UpdateForm(string package, string target, int processId)
			: this(package, target, processId, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "backups"))
		{
		}

		internal UpdateForm(string package, string target, int processId, string backupRoot)
        {
            this.package = Path.GetFullPath(package);
            this.target = Path.GetFullPath(target).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
			this.backupRoot = Path.GetFullPath(backupRoot);
            this.processId = processId;
            Text = "Orphea Core · Atualização";
            Width = 520; Height = 205; StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; ControlBox = false;
            ShowInTaskbar = true; TopMost = true;
            BackColor = Color.FromArgb(15, 23, 42); ForeColor = Color.White;
            var title = new Label { Text = "Atualizando o Orphea Core", Font = new Font("Segoe UI Semibold", 15F), AutoSize = true, Left = 28, Top = 22 };
            status = new Label { Text = "Preparando atualização...", Font = new Font("Segoe UI", 9.5F), AutoSize = false, Left = 30, Top = 65, Width = 430, Height = 24, ForeColor = Color.FromArgb(148, 163, 184) };
            progress = new ProgressBar { Left = 30, Top = 99, Width = 440, Height = 22, Minimum = 0, Maximum = 100, Style = ProgressBarStyle.Continuous };
            percent = new Label { Text = "0%", Font = new Font("Segoe UI Semibold", 9F), AutoSize = false, Left = 420, Top = 128, Width = 50, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(74, 222, 128) };
            Controls.AddRange(new Control[] { title, status, progress, percent });
            Shown += async (s, e) =>
            {
                WindowState = FormWindowState.Normal;
                Activate(); BringToFront();
                NativeMethods.ShowWindow(Handle, 9);
                NativeMethods.SetForegroundWindow(Handle);
                await ApplyAsync();
            };
        }

        private async Task ApplyAsync()
        {
            var visibleFor = Stopwatch.StartNew();
			UpdateTransaction transaction = null;
			Process started = null;
            try
            {
				transaction = await Task.Run(() => Apply());
				SetProgress(96, "Validando a inicialização da nova versão...");
				string executable = Path.Combine(target, "Orphea Core 1.7.4.exe");
				string health = Path.Combine(Path.GetDirectoryName(package), "health-" + Guid.NewGuid().ToString("N") + ".ok");
				started = Process.Start(new ProcessStartInfo(executable, "--update-health \"" + health + "\"") { WorkingDirectory = target, UseShellExecute = true });
				if (!await WaitForHealth(started, health, 30000))
				{
					SetProgress(97, "A nova versão não iniciou. Restaurando a anterior...");
					StopProcess(started);
					await Task.Run(() => Rollback(transaction));
					try { File.Delete(health); } catch { }
					Process restored = Process.Start(new ProcessStartInfo(executable) { WorkingDirectory = target, UseShellExecute = true });
					TopMost = false;
					await BringApplicationToFront(restored);
					MessageBox.Show("A nova versão não confirmou a inicialização. A versão anterior foi restaurada automaticamente.", "Orphea Core restaurado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					Close();
					return;
				}
				CommitAcceptedVersion(executable);
				try { File.Delete(health); } catch { }
				await Task.Run(() => Complete(transaction));
				transaction = null;
				SetProgress(100, "Atualização validada. Orphea Core iniciado com sucesso.");
				int remaining = 3000 - (int)visibleFor.ElapsedMilliseconds;
				if (remaining > 0) await Task.Delay(remaining);
				TopMost = false;
				await BringApplicationToFront(started);
				Close();
            }
            catch (Exception ex)
            {
				if (transaction != null)
				{
					StopProcess(started);
					try { await Task.Run(() => Rollback(transaction)); } catch { }
					try
					{
						string restoredExecutable = Path.Combine(target, "Orphea Core 1.7.4.exe");
						Process.Start(new ProcessStartInfo(restoredExecutable) { WorkingDirectory = target, UseShellExecute = true });
					}
					catch { }
				}
                MessageBox.Show(this, "Não foi possível concluir a atualização.\n\n" + ex.Message, "Orphea Core Updater", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

		private static async Task<bool> WaitForHealth(Process process, string health, int timeoutMs)
		{
			var timer = Stopwatch.StartNew();
			while (timer.ElapsedMilliseconds < timeoutMs)
			{
				if (process == null || process.HasExited) return false;
				if (File.Exists(health))
				{
					await Task.Delay(1000);
					process.Refresh();
					return !process.HasExited && File.Exists(health);
				}
				await Task.Delay(250);
			}
			return false;
		}

		private static void StopProcess(Process process)
		{
			try
			{
				if (process == null || process.HasExited) return;
				process.Kill();
				process.WaitForExit(5000);
			}
			catch { }
		}

		private static void CommitAcceptedVersion(string executable)
		{
			string versionText = FileVersionInfo.GetVersionInfo(executable).FileVersion;
			Version version;
			if (!Version.TryParse(versionText, out version)) throw new InvalidDataException("A versão iniciada não pôde ser confirmada.");
			string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore");
			string state = Path.Combine(root, "security-state.dat");
			byte[] entropy = Encoding.UTF8.GetBytes("OrpheaCore-SecurityState-1.7.4-v1");
			Directory.CreateDirectory(root);
			if (File.Exists(state))
			{
				byte[] currentBytes = ProtectedData.Unprotect(File.ReadAllBytes(state), entropy, DataProtectionScope.CurrentUser);
				Version current;
				if (!Version.TryParse(Encoding.UTF8.GetString(currentBytes), out current)) throw new CryptographicException("O estado de versão instalado é inválido.");
				if (version < current) throw new InvalidOperationException("A atualização tentou consolidar uma versão inferior à já validada.");
			}
			byte[] protectedVersion = ProtectedData.Protect(Encoding.UTF8.GetBytes(version.ToString()), entropy, DataProtectionScope.CurrentUser);
			string temporary = state + ".new";
			File.WriteAllBytes(temporary, protectedVersion);
			if (File.Exists(state)) File.Replace(temporary, state, null);
			else File.Move(temporary, state);
		}

        private async Task BringApplicationToFront(Process process)
        {
            if (process == null) return;
            for (int i = 0; i < 80 && !process.HasExited; i++)
            {
                process.Refresh();
                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    NativeMethods.ShowWindow(process.MainWindowHandle, 9);
                    NativeMethods.SetForegroundWindow(process.MainWindowHandle);
                    return;
                }
                await Task.Delay(250);
            }
        }

		private UpdateTransaction Apply()
        {
            if (!File.Exists(package) || !Directory.Exists(target)) throw new InvalidOperationException("Pacote ou instalação não encontrados.");
            SetProgress(5, "Aguardando o Orphea Core encerrar...");
            try { Process.GetProcessById(processId).WaitForExit(30000); } catch { }
            Thread.Sleep(400);
            string staging = Path.Combine(Path.GetTempPath(), "OrpheaCoreUpdate", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(staging);
            SetProgress(15, "Extraindo o pacote verificado...");
            ZipFile.ExtractToDirectory(package, staging);
            string[] files = Directory.GetFiles(staging, "*", SearchOption.AllDirectories);
            if (files.Length == 0) throw new InvalidDataException("O pacote de atualização está vazio.");
			string backup = Path.Combine(backupRoot, DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
            var installed = new List<string>();
			var transaction = new UpdateTransaction(target, staging, backup, package, installed);
            try
            {
                for (int i = 0; i < files.Length; i++)
                {
                    string source = files[i];
                    string relative = source.Substring(staging.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string destination = Path.GetFullPath(Path.Combine(target, relative));
                    if (!destination.StartsWith(target, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("O pacote contém um caminho inválido.");
                    SetProgress(20 + (int)(75d * i / files.Length), "Instalando " + Path.GetFileName(relative) + "...");
                    if (File.Exists(destination))
                    {
                        string backupFile = Path.Combine(backup, relative);
                        Directory.CreateDirectory(Path.GetDirectoryName(backupFile));
                        File.Copy(destination, backupFile, true);
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
					installed.Add(relative);
                    File.Copy(source, destination, true);
                }
				if (!File.Exists(Path.Combine(target, "Orphea Core 1.7.4.exe"))) throw new FileNotFoundException("Executável atualizado não encontrado.");
            }
            catch
            {
                SetProgress(90, "Falha detectada. Restaurando a versão anterior...");
				Rollback(transaction);
                throw;
            }
			return transaction;
        }

		private static void Rollback(UpdateTransaction transaction)
		{
			if (transaction == null) return;
			foreach (string relative in transaction.Installed.AsEnumerable().Reverse())
			{
				string destination = Path.Combine(transaction.Target, relative);
				string backupFile = Path.Combine(transaction.Backup, relative);
				if (File.Exists(backupFile)) File.Copy(backupFile, destination, true);
				else if (File.Exists(destination)) File.Delete(destination);
			}
			try { if (Directory.Exists(transaction.Staging)) Directory.Delete(transaction.Staging, true); } catch { }
		}

		private static void Complete(UpdateTransaction transaction)
		{
			if (transaction == null) return;
			try { if (Directory.Exists(transaction.Staging)) Directory.Delete(transaction.Staging, true); } catch { }
			try { File.Delete(transaction.Package); } catch { }
			CleanupOldBackups(Path.GetDirectoryName(transaction.Backup));
		}

		private sealed class UpdateTransaction
		{
			internal readonly string Target;
			internal readonly string Staging;
			internal readonly string Backup;
			internal readonly string Package;
			internal readonly List<string> Installed;

			internal UpdateTransaction(string target, string staging, string backup, string package, List<string> installed)
			{
				Target = target; Staging = staging; Backup = backup; Package = package; Installed = installed;
			}
		}

		private static void CleanupOldBackups(string root)
		{
			try
			{
				if (!Directory.Exists(root)) return;
				foreach (DirectoryInfo directory in new DirectoryInfo(root).GetDirectories().OrderByDescending(x => x.CreationTimeUtc).Skip(3))
					directory.Delete(true);
			}
			catch { }
		}

        private void SetProgress(int value, string message)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetProgress(value, message))); return; }
            value = Math.Max(0, Math.Min(100, value)); progress.Value = value; percent.Text = value + "%"; status.Text = message;
        }
    }

    internal static class NativeMethods
    {
        [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] internal static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    }
}
