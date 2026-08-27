using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using RSGlobal;
using UdE;

namespace RAE;

internal static class Program
{
	private static Mutex singleInstanceMutex;

	[STAThread]
	private static void Main(string[] args)
	{
		if ((args.Length == 3 || args.Length == 5 || args.Length == 7) && args[0] == "--task174-roundtrip")
		{
			Environment.ExitCode = Task174RoundTrip.Run(args[1], args[2], args.Length >= 5 ? int.Parse(args[3]) : 0, args.Length >= 5 ? args[4] : null, args.Length == 7 ? int.Parse(args[5]) : 0, args.Length == 7 ? int.Parse(args[6]) : 0);
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
		Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e) { HandleFatal(e.Exception, "Interface"); };
		AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e) { OrpheaSecurity.WriteCrashReport(e.ExceptionObject as Exception, "Processo"); };
		string updateHealthPath = ExtractOption(ref args, "--update-health");
		string securityError;
		if (!OrpheaSecurity.AcceptCurrentVersion(out securityError, !string.IsNullOrEmpty(updateHealthPath)))
		{
			MessageBox.Show(securityError, "Segurança do Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}
		bool createdNew;
		singleInstanceMutex = new Mutex(true, "Local\\OrpheaCore-1.7.4", out createdNew);
		if (!createdNew)
		{
			MessageBox.Show("O Orphea Core já está aberto.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		using (var login = new OrpheaLoginForm())
		{
			Exception healthError = null;
			if (!string.IsNullOrEmpty(updateHealthPath))
			{
				login.Shown += delegate
				{
					try
					{
						Directory.CreateDirectory(Path.GetDirectoryName(updateHealthPath));
						File.WriteAllText(updateHealthPath, OrpheaSecurity.CurrentVersion + "|" + DateTime.UtcNow.ToString("O"));
					}
					catch (Exception ex)
					{
						healthError = ex;
						try { File.Delete(updateHealthPath); } catch { }
						login.BeginInvoke((Action)login.Close);
					}
				};
			}
			login.ShowDialog();
			if (healthError != null)
			{
				MessageBox.Show("A nova versão não pôde confirmar a inicialização. A atualização será restaurada.\n\n" + healthError.Message, "Atualização do Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (!login.LoginAllowed) return;
		}
		if (OrpheaUpdateClient.CheckAndInstall()) return;
		RSGlobal.InitVariables();
		CommonStorage cStorage = (InputWindow.CStorage = new CommonStorage(args));
		global::RSGlobal.RSGlobal.RegisterApplicationRestart("-restarted", 0);
		if (CommonStorage.CmdFlags.Domain2 && !CommonStorage.CmdFlags.Elements)
		{
			Application.Run(new Domain2Editor(cStorage));
			return;
		}
		if (CommonStorage.CmdFlags.Tasks && !CommonStorage.CmdFlags.Elements)
		{
			if (File.Exists(CommonStorage.Params.OutEditorsPath.TasksEditor))
			{
				global::RSGlobal.RSGlobal.OpenWith(CommonStorage.Params.OutEditorsPath.TasksEditor, CommonStorage.CmdFlags.tasksFN, null);
			}
			return;
		}
		string skiOrEcmFN = CommonStorage.CmdFlags.SkiOrEcmFN;
		if (skiOrEcmFN != null)
		{
			MODEL_VIEWER.ShowModelFromFile(skiOrEcmFN);
			return;
		}
		string fN = CommonStorage.CmdFlags.FN;
		if (fN != null && fN.EndsWith(".cfg"))
		{
			global::RSGlobal.RSGlobal.OpenInNotepad(eListCollection._CreateQueryConfigDB(CommonStorage.CmdFlags.FN) + ";");
		}
		else if (CommonStorage.CmdFlags.importFN != null && API.IsElementsEditorRunning)
		{
			API.OpenFile(CommonStorage.CmdFlags.importFN);
		}
		else
		{
			Application.Run(new MainWindow(cStorage, IsSubwindow: false));
		}
	}

	private static string ExtractOption(ref string[] args, string option)
	{
		if (args == null || args.Length < 2) return null;
		for (int i = 0; i < args.Length - 1; i++)
		{
			if (!string.Equals(args[i], option, StringComparison.OrdinalIgnoreCase)) continue;
			string value = args[i + 1];
			var remaining = new string[args.Length - 2];
			if (i > 0) Array.Copy(args, 0, remaining, 0, i);
			if (i + 2 < args.Length) Array.Copy(args, i + 2, remaining, i, args.Length - i - 2);
			args = remaining;
			return value;
		}
		return null;
	}

	private static void HandleFatal(Exception exception, string source)
	{
		string report = OrpheaSecurity.WriteCrashReport(exception, source);
		string message = "O Orphea Core encontrou um erro e será encerrado para proteger os arquivos abertos.";
		if (!string.IsNullOrEmpty(report)) message += "\n\nRelatório salvo em:\n" + report;
		MessageBox.Show(message, "Erro do Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Error);
		Application.Exit();
	}
}
