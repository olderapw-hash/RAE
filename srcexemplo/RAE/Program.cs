using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using RSGlobal;
using UdE;

namespace RAE;

internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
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
}