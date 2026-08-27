using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace OrpheaRecovery
{
	internal static class Program
	{
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new RecoveryForm());
		}
	}

	internal sealed class RecoveryForm : Form
	{
		private readonly TextBox installPath = new TextBox();
		private readonly Label state = new Label();
		private readonly Label backup = new Label();
		private readonly Button restore = new Button();
		private readonly string backupRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "backups");

		internal RecoveryForm()
		{
			Text = "Recuperação do Orphea Core";
			StartPosition = FormStartPosition.CenterScreen;
			ClientSize = new Size(720, 510);
			MinimumSize = new Size(680, 500);
			BackColor = Color.FromArgb(8, 14, 23);
			ForeColor = Color.FromArgb(240, 244, 250);
			Font = new Font("Segoe UI", 9F);
			Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			AutoScaleMode = AutoScaleMode.Dpi;

			var header = new Panel { Dock = DockStyle.Top, Height = 126, BackColor = Color.FromArgb(12, 23, 39) };
			Image logoImage;
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("OrpheaRecovery.logo.png"))
			using (var source = stream == null ? null : Image.FromStream(stream)) logoImage = source == null ? SystemIcons.Application.ToBitmap() : new Bitmap(source);
			var logo = new PictureBox { Location = new Point(28, 26), Size = new Size(68, 68), SizeMode = PictureBoxSizeMode.Zoom, Image = logoImage };
			var title = new Label { AutoSize = true, Location = new Point(116, 28), Font = new Font("Segoe UI Semibold", 19F), Text = "Recuperação do Orphea Core" };
			var subtitle = new Label { AutoSize = true, Location = new Point(119, 70), ForeColor = Color.FromArgb(143, 158, 180), Text = "Verifique ou restaure a instalação sem apagar conta, licença e preferências." };
			header.Controls.AddRange(new Control[] { logo, title, subtitle });

			var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30, 24, 30, 22) };
			var pathLabel = new Label { AutoSize = true, Location = new Point(30, 25), Font = new Font("Segoe UI Semibold", 9F), Text = "Pasta da instalação" };
			installPath.Location = new Point(30, 50);
			installPath.Size = new Size(574, 27);
			installPath.BackColor = Color.FromArgb(17, 27, 43);
			installPath.ForeColor = Color.White;
			installPath.BorderStyle = BorderStyle.FixedSingle;
			installPath.Text = DetectInstallDirectory();
			var browse = SecondaryButton("...", 54);
			browse.Location = new Point(610, 48);
			browse.Click += delegate
			{
				using (var dialog = new FolderBrowserDialog { SelectedPath = installPath.Text, Description = "Selecione a pasta de instalação do Orphea Core" })
					if (dialog.ShowDialog(this) == DialogResult.OK) { installPath.Text = dialog.SelectedPath; RefreshState(); }
			};

			var statusCard = new Panel { Location = new Point(30, 96), Size = new Size(634, 92), BackColor = Color.FromArgb(16, 27, 44), Padding = new Padding(18, 14, 18, 10) };
			state.Dock = DockStyle.Top;
			state.Height = 30;
			state.Font = new Font("Segoe UI Semibold", 10F);
			backup.Dock = DockStyle.Fill;
			backup.ForeColor = Color.FromArgb(143, 158, 180);
			statusCard.Controls.Add(backup);
			statusCard.Controls.Add(state);

			var verify = PrimaryButton("Verificar instalação", 190);
			verify.Location = new Point(30, 211);
			verify.Click += delegate { RefreshState(true); };
			restore.Text = "Restaurar último backup";
			StyleButton(restore, 210, true);
			restore.Location = new Point(230, 211);
			restore.Click += delegate { RestoreLatestBackup(); };
			var clean = SecondaryButton("Limpar atualização pendente", 214);
			clean.Location = new Point(450, 211);
			clean.Click += delegate { CleanPendingUpdates(); };

			var guidance = new Label
			{
				Location = new Point(30, 275),
				Size = new Size(634, 68),
				ForeColor = Color.FromArgb(170, 184, 202),
				Text = "Antes de restaurar, feche o Orphea Core e todos os editores. A recuperação cria uma cópia de segurança do estado atual e usa somente backups produzidos pelo atualizador oficial."
			};
			var close = SecondaryButton("Fechar", 120);
			close.Location = new Point(544, 351);
			close.Click += delegate { Close(); };

			body.Controls.AddRange(new Control[] { pathLabel, installPath, browse, statusCard, verify, restore, clean, guidance, close });
			Controls.Add(body);
			Controls.Add(header);
			Shown += delegate { RefreshState(); };
		}

		private void RefreshState(bool showMessage = false)
		{
			try
			{
				string target = Path.GetFullPath(installPath.Text.Trim());
				string executable = Path.Combine(target, "Orphea Core 1.7.4.exe");
				DirectoryInfo latest = LatestBackup();
				restore.Enabled = latest != null;
				backup.Text = latest == null ? "Nenhum backup do atualizador foi localizado." : "Último backup: " + latest.CreationTime.ToString("dd/MM/yyyy HH:mm") + "  •  " + latest.FullName;
				if (!File.Exists(executable))
				{
					state.Text = "● Instalação principal não encontrada";
					state.ForeColor = Color.FromArgb(255, 126, 126);
					if (showMessage) MessageBox.Show(this, "O executável principal não foi encontrado nessa pasta.", "Verificação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
				var info = new FileInfo(executable);
				string version = FileVersionInfo.GetVersionInfo(executable).FileVersion ?? "desconhecida";
				string hash = Sha256(executable).Substring(0, 16);
				state.Text = "● Instalação localizada — versão " + version + " — SHA-256 " + hash + "…";
				state.ForeColor = Color.FromArgb(53, 213, 138);
				if (showMessage) MessageBox.Show(this, "A estrutura principal está acessível.\n\nVersão: " + version + "\nTamanho: " + (info.Length / 1024d / 1024d).ToString("N1") + " MB\nSHA-256: " + hash + "…", "Instalação verificada", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				state.Text = "● Não foi possível verificar a instalação";
				state.ForeColor = Color.FromArgb(255, 126, 126);
				if (showMessage) MessageBox.Show(this, ex.Message, "Falha na verificação", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void RestoreLatestBackup()
		{
			DirectoryInfo latest = LatestBackup();
			if (latest == null) { RefreshState(); return; }
			if (IsOrpheaRunning()) { MessageBox.Show(this, "Feche o Orphea Core e os editores antes de restaurar.", "Recuperação", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
			if (MessageBox.Show(this, "Restaurar o backup de " + latest.CreationTime.ToString("dd/MM/yyyy HH:mm") + "?\n\nO estado atual dos arquivos afetados também será preservado.", "Confirmar restauração", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
			try
			{
				string target = Path.GetFullPath(installPath.Text.Trim());
				if (!Directory.Exists(target)) throw new DirectoryNotFoundException("A pasta de instalação não existe.");
				string safety = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "recovery", "safety-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
				foreach (string source in Directory.GetFiles(latest.FullName, "*", SearchOption.AllDirectories))
				{
					string relative = source.Substring(latest.FullName.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
					string destination = SafeDestination(target, relative);
					if (File.Exists(destination))
					{
						string currentBackup = SafeDestination(safety, relative);
						Directory.CreateDirectory(Path.GetDirectoryName(currentBackup));
						File.Copy(destination, currentBackup, true);
					}
					Directory.CreateDirectory(Path.GetDirectoryName(destination));
					File.Copy(source, destination, true);
				}
				MessageBox.Show(this, "Backup restaurado com sucesso.\n\nCópia do estado anterior:\n" + safety, "Recuperação concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
				RefreshState();
			}
			catch (Exception ex) { MessageBox.Show(this, ex.Message, "Falha na recuperação", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}

		private void CleanPendingUpdates()
		{
			string updates = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "updates");
			if (!Directory.Exists(updates)) { MessageBox.Show(this, "Não há atualização pendente para limpar.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
			if (MessageBox.Show(this, "Remover somente os pacotes temporários de atualização?\n\nA instalação, a licença e os backups serão preservados.", "Limpar atualização pendente", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
			try { Directory.Delete(updates, true); MessageBox.Show(this, "Arquivos temporários removidos.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information); }
			catch (Exception ex) { MessageBox.Show(this, ex.Message, "Falha ao limpar", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}

		private DirectoryInfo LatestBackup()
		{
			if (!Directory.Exists(backupRoot)) return null;
			return new DirectoryInfo(backupRoot).GetDirectories().OrderByDescending(x => x.CreationTimeUtc).FirstOrDefault(x => x.GetFiles("*", SearchOption.AllDirectories).Length > 0);
		}

		private static bool IsOrpheaRunning()
		{
			return Process.GetProcesses().Any(x =>
			{
				try { return string.Equals(x.ProcessName, "Orphea Core 1.7.4", StringComparison.OrdinalIgnoreCase) || string.Equals(x.ProcessName, "Universal data Editor", StringComparison.OrdinalIgnoreCase); }
				catch { return false; }
			});
		}

		private static string DetectInstallDirectory()
		{
			string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Orphea Core");
			if (File.Exists(Path.Combine(local, "Orphea Core 1.7.4.exe"))) return local;
			string current = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
			return File.Exists(Path.Combine(current, "Orphea Core 1.7.4.exe")) ? current : local;
		}

		private static string SafeDestination(string root, string relative)
		{
			string fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
			string destination = Path.GetFullPath(Path.Combine(fullRoot, relative));
			if (!destination.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("O backup contém um caminho inválido.");
			return destination;
		}

		private static string Sha256(string file)
		{
			using (var stream = File.OpenRead(file))
			using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
		}

		private static Button PrimaryButton(string text, int width) { var button = new Button { Text = text }; StyleButton(button, width, true); return button; }
		private static Button SecondaryButton(string text, int width) { var button = new Button { Text = text }; StyleButton(button, width, false); return button; }
		private static void StyleButton(Button button, int width, bool primary)
		{
			button.Size = new Size(width, 40); button.FlatStyle = FlatStyle.Flat; button.Cursor = Cursors.Hand; button.ForeColor = Color.White;
			button.BackColor = primary ? Color.FromArgb(42, 112, 244) : Color.FromArgb(20, 34, 54);
			button.FlatAppearance.BorderColor = primary ? Color.FromArgb(42, 112, 244) : Color.FromArgb(38, 57, 82);
			button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(52, 124, 255) : Color.FromArgb(29, 45, 69);
		}
	}
}
