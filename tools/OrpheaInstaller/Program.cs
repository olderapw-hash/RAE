using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrpheaInstaller
{
	internal static class Program
	{
		[STAThread]
		private static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			if (args.Length == 2 && args[0] == "--uninstall") { StartUninstallWorker(args[1]); return; }
			if (args.Length == 2 && args[0] == "--uninstall-worker") { Uninstall(args[1]); return; }
			Application.Run(new InstallerForm());
		}

		private static void StartUninstallWorker(string installDir)
		{
			if (MessageBox.Show("Remover o Orphea Core?\n\nLicença, sessão e preferências serão preservadas.", "Desinstalar Orphea Core", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
			string temp = Path.Combine(Path.GetTempPath(), "OrpheaCore-Uninstall-" + Guid.NewGuid().ToString("N") + ".exe");
			File.Copy(Application.ExecutablePath, temp, true);
			Process.Start(new ProcessStartInfo(temp, "--uninstall-worker \"" + installDir + "\"") { UseShellExecute = true });
		}

		private static void Uninstall(string installDir)
		{
			System.Threading.Thread.Sleep(1200);
			try
			{
				DeleteShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Orphea Core.lnk"));
				DeleteShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Orphea Core", "Orphea Core.lnk"));
				string menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Orphea Core");
				if (Directory.Exists(menu)) Directory.Delete(menu, true);
				Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\OrpheaCore", false);
				if (Directory.Exists(installDir)) Directory.Delete(installDir, true);
				MessageBox.Show("Orphea Core removido. Seus dados de licença e preferências foram preservados.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex) { MessageBox.Show("Não foi possível concluir a remoção.\n\n" + ex.Message, "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}

		private static void DeleteShortcut(string path) { try { if (File.Exists(path)) File.Delete(path); } catch { } }
	}

	internal sealed class InstallerForm : Form
	{
		private readonly TextBox path;
		private readonly CheckBox desktop;
		private readonly CheckBox startMenu;
		private readonly Button install;
		private readonly ProgressBar progress;
		private readonly Label status;
		private readonly Label mode;

		internal InstallerForm()
		{
			Text = "Instalar Orphea Core"; Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			Width = 650; Height = 410; StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
			BackColor = Color.FromArgb(15, 18, 25); ForeColor = Color.White;
			Image logoImage;
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("OrpheaInstaller.logo.png")) logoImage = Image.FromStream(stream).Clone() as Image;
			var logo = new PictureBox { Left = 30, Top = 26, Width = 96, Height = 96, SizeMode = PictureBoxSizeMode.Zoom, Image = logoImage };
			var title = new Label { Left = 145, Top = 35, AutoSize = true, Text = "Orphea Core", Font = new Font("Segoe UI Semibold", 23F) };
			var subtitle = new Label { Left = 148, Top = 82, AutoSize = true, Text = "Edição comercial • Perfect World 1.7.4 • Windows x64", ForeColor = Color.FromArgb(170, 177, 192), Font = new Font("Segoe UI", 10F) };
			var pathLabel = new Label { Left = 30, Top = 145, AutoSize = true, Text = "Pasta de instalação" };
			path = new TextBox { Left = 30, Top = 169, Width = 500, Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Orphea Core"), BackColor = Color.FromArgb(27, 31, 40), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
			var browse = new Button { Left = 540, Top = 166, Width = 58, Height = 28, Text = "..." };
			browse.Click += delegate { using (var dlg = new FolderBrowserDialog { SelectedPath = path.Text, Description = "Escolha a pasta do Orphea Core" }) if (dlg.ShowDialog() == DialogResult.OK) { path.Text = dlg.SelectedPath; RefreshInstallMode(); } };
			path.TextChanged += delegate { RefreshInstallMode(); };
			desktop = new CheckBox { Left = 30, Top = 211, Width = 230, Text = "Criar atalho na Área de Trabalho", Checked = true };
			startMenu = new CheckBox { Left = 300, Top = 211, Width = 230, Text = "Criar atalho no menu Iniciar", Checked = true };
			mode = new Label { Left = 30, Top = 242, Width = 568, Height = 24, Text = "Instalação nova", ForeColor = Color.FromArgb(117, 164, 245), Font = new Font("Segoe UI Semibold", 9F) };
			progress = new ProgressBar { Left = 30, Top = 273, Width = 568, Height = 18 };
			status = new Label { Left = 30, Top = 302, Width = 390, Text = "Pronto para instalar", ForeColor = Color.FromArgb(134, 239, 172) };
			install = new Button { Left = 458, Top = 312, Width = 140, Height = 38, Text = "Instalar", BackColor = Color.FromArgb(42, 112, 244), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
			install.FlatAppearance.BorderSize = 0;
			install.Click += async delegate { await InstallAsync(); };
			Controls.AddRange(new Control[] { logo, title, subtitle, pathLabel, path, browse, desktop, startMenu, mode, progress, status, install });
			RefreshInstallMode();
		}

		private void RefreshInstallMode()
		{
			try
			{
				bool existing = File.Exists(Path.Combine(Path.GetFullPath(path.Text.Trim()), "Orphea Core 1.7.4.exe"));
				mode.Text = existing ? "Instalação existente detectada — os componentes serão reparados ou atualizados" : "Instalação nova — conta, licença e preferências permanecerão no perfil do Windows";
				install.Text = existing ? "Reparar / Atualizar" : "Instalar";
			}
			catch { mode.Text = "Informe uma pasta de instalação válida"; }
		}

		private async Task InstallAsync()
		{
			install.Enabled = false; path.Enabled = false;
			try
			{
				string selectedPath = path.Text.Trim(); bool createDesktop = desktop.Checked; bool createStartMenu = startMenu.Checked;
				await Task.Run(() => InstallPayload(selectedPath, createDesktop, createStartMenu));
				progress.Value = 100; status.Text = "Instalação concluída";
				if (MessageBox.Show(this, "Orphea Core instalado com sucesso. Deseja abrir agora?", "Orphea Core", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
					Process.Start(new ProcessStartInfo(Path.Combine(path.Text, "Orphea Core 1.7.4.exe")) { WorkingDirectory = path.Text, UseShellExecute = true });
				Close();
			}
			catch (Exception ex) { MessageBox.Show(this, ex.Message, "Falha na instalação", MessageBoxButtons.OK, MessageBoxIcon.Error); install.Enabled = true; path.Enabled = true; }
		}

		private void InstallPayload(string selectedPath, bool createDesktop, bool createStartMenu)
		{
			string target = Path.GetFullPath(selectedPath); Directory.CreateDirectory(target);
			BeginInvoke((Action)(() => { status.Text = "Extraindo arquivos..."; progress.Value = 15; }));
			using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("OrpheaInstaller.payload.zip"))
			using (var archive = new ZipArchive(resource, ZipArchiveMode.Read))
			{
				int index = 0;
				foreach (ZipArchiveEntry entry in archive.Entries)
				{
					string destination = Path.GetFullPath(Path.Combine(target, entry.FullName));
					if (!destination.StartsWith(target, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Pacote inválido.");
					if (string.IsNullOrEmpty(entry.Name)) Directory.CreateDirectory(destination);
					else { Directory.CreateDirectory(Path.GetDirectoryName(destination)); entry.ExtractToFile(destination, true); }
					int value = 15 + (int)(70d * ++index / archive.Entries.Count);
					BeginInvoke((Action)(() => progress.Value = Math.Min(85, value)));
				}
			}
			string executable = Path.Combine(target, "Orphea Core 1.7.4.exe");
			if (!File.Exists(executable)) throw new FileNotFoundException("O pacote não contém o executável principal do Orphea Core.");
			string recovery = Path.Combine(target, "Recuperar Orphea Core.exe");
			string uninstaller = Path.Combine(target, "Desinstalar Orphea Core.exe"); File.Copy(Application.ExecutablePath, uninstaller, true);
			if (createDesktop) CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Orphea Core.lnk"), executable, target);
			if (createStartMenu) { string menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Orphea Core"); Directory.CreateDirectory(menu); CreateShortcut(Path.Combine(menu, "Orphea Core.lnk"), executable, target); if (File.Exists(recovery)) CreateShortcut(Path.Combine(menu, "Recuperar Orphea Core.lnk"), recovery, target); }
			using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\OrpheaCore"))
			{
				string version = FileVersionInfo.GetVersionInfo(executable).FileVersion ?? "1.0";
				key.SetValue("DisplayName", "Orphea Core 1.0 para Perfect World 1.7.4"); key.SetValue("DisplayIcon", executable); key.SetValue("Publisher", "Orphea Core"); key.SetValue("DisplayVersion", version); key.SetValue("InstallLocation", target); key.SetValue("UninstallString", "\"" + uninstaller + "\" --uninstall \"" + target + "\"");
			}
		}

		private static void CreateShortcut(string shortcut, string executable, string workingDirectory)
		{
			dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell")); dynamic link = shell.CreateShortcut(shortcut);
			link.TargetPath = executable; link.WorkingDirectory = workingDirectory; link.IconLocation = executable + ",0"; link.Description = "Orphea Core"; link.Save();
		}
	}
}
