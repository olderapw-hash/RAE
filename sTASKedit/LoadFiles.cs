using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using package;
using tasks;
using UdE;

namespace sTASKedit;

public class LoadFiles
{
	public static void LoadTasks(MainEditor MainWindow, string FileName, int TaskIdSpace, int TaskId, Cursor Cursor, bool parallel = true, bool skipBrokenTasks = false)
	{
		if (string.IsNullOrWhiteSpace(Settings.Fields.FilesPath.TasksPath) || !File.Exists(FileName))
		{
			return;
		}
		MainWindow.toolStripStatusLabel_Message.Text = GlobalProgramData.TX(500);
		try
		{
			Cursor = Cursors.WaitCursor;
			FileStream fileStream = File.OpenRead(FileName);
			BinaryReader binaryStream = new BinaryReader(fileStream);
			TASK_PACK_HEADER tph = new TASK_PACK_HEADER(binaryStream);
			if (tph.magic == -1819966623 || tph.magic == 0)
			{
				if (!GlobalData.Versions.Contains(tph.version))
				{
					binaryStream.Close();
					fileStream.Close();
					Cursor = Cursors.Default;
					MessageBox.Show(GlobalProgramData.TX(470) + tph.version);
					MainWindow.toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
					return;
				}
				MainWindow.dataGridView_ExtendedSearchResult.Rows.Clear();
				MainEditor.LoadedTask = false;
				GlobalData.NewID = 0;
				GlobalData.version = tph.version;
				if (tph.version >= 223)
				{
					GlobalData.unknow_v223 = binaryStream.ReadInt32();
				}
				MainWindow.toolStripProgressBar_Progress.Maximum = tph.item_count;
				MainWindow.toolStripProgressBar_Progress.Value = 0;
				int[] pOffs = new int[tph.item_count];
				for (int i = 0; i < tph.item_count; i++)
				{
					pOffs[i] = binaryStream.ReadInt32();
				}
				GlobalProgramData.Tasks = new ATaskTempl[tph.item_count];
				Task174LosslessStore.Reset();
				IProgress<int> progress = new Progress<int>(delegate(int value)
				{
					// Progress<T> posts updates to the UI queue. During the optimized
					// 1.7.4 load those callbacks may run only after loading has finished,
					// so an old value must not refill a progress bar already reset to zero.
					if (MainEditor.LoadedTask)
					{
						MainWindow.toolStripProgressBar_Progress.Value = 0;
						return;
					}
					MainWindow.toolStripProgressBar_Progress.Value = Math.Max(
						MainWindow.toolStripProgressBar_Progress.Minimum,
						Math.Min(MainWindow.toolStripProgressBar_Progress.Maximum, value));
				});
				if (tph.version == 125)
				{
					// PW 1.5.3 stores every root mission in the range described by the
					// offset table. Keep the reader bounded to that range so a malformed
					// mission can never consume the following one and report the exact
					// failing record instead of an opaque Parallel.For AggregateException.
					for (int num = 0; num < tph.item_count; num++)
					{
						long start = pOffs[num];
						long end = (num < pOffs.Length - 1) ? pOffs[num + 1] : binaryStream.BaseStream.Length;
						if (start < 0 || end <= start || end > binaryStream.BaseStream.Length || end - start > int.MaxValue)
						{
							throw new InvalidDataException("Task v125 com intervalo inválido no índice " + num +
								" (" + start + ".." + end + ").");
						}

						binaryStream.BaseStream.Position = start;
						byte[] record = binaryStream.ReadBytes((int)(end - start));
						if (record.Length != end - start)
						{
							throw new EndOfStreamException("Leitura incompleta da task v125 no índice " + num + ".");
						}

						using (MemoryStream recordStream = new MemoryStream(record, false))
						using (BinaryReader recordReader = new BinaryReader(recordStream))
						{
							try
							{
								ATaskTempl task = new ATaskTempl(tph.version, recordReader);
								if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
								{
									throw new InvalidDataException("foram consumidos " + recordReader.BaseStream.Position +
										" de " + recordReader.BaseStream.Length + " bytes");
								}
								GlobalProgramData.Tasks[num] = task;
							}
							catch (Exception ex)
							{
								throw new InvalidDataException("Falha ao carregar task v125 no índice " + num +
									", offset " + start + ", posição relativa " + recordReader.BaseStream.Position +
									": " + ex.Message, ex);
							}
						}

						if (num % 500 == 0)
						{
							progress.Report(num / 2);
						}
					}
				}
				else if (tph.version == 189)
				{
					// The 1.7.4 server uses its native packed task layout even though the
					// file version is 189. The generic v189 reader runs past each record,
					// throws, and used to repeat that failure for the whole file.
					for (int num = 0; num < tph.item_count; num++)
					{
						long start = pOffs[num];
						long end = (num < pOffs.Length - 1) ? pOffs[num + 1] : binaryStream.BaseStream.Length;
						if (start < 0 || end <= start || end > binaryStream.BaseStream.Length || end - start > int.MaxValue)
						{
							throw new InvalidDataException("Invalid 1.7.4 task record at index " + num + ".");
						}
						binaryStream.BaseStream.Position = start;
						byte[] record = binaryStream.ReadBytes((int)(end - start));
						Task174LosslessStore.BeginRoot();
						using (MemoryStream recordStream = new MemoryStream(record, false))
						using (BinaryReader recordReader = new BinaryReader(recordStream))
						{
							GlobalProgramData.Tasks[num] = Task174ReferenceReader.Read(recordReader, tph.version);
							if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
								throw new InvalidDataException("Invalid 1.7.4 task record size at index " + num + ".");
						}
						Task174LosslessStore.CompleteRoot(record);
						if (record.Length != end - start)
						{
							throw new InvalidDataException("Invalid 1.7.4 task record size at index " + num + ".");
						}
						if (num % 500 == 0)
						{
							progress.Report(num / 2);
						}
					}
				}
				else if (parallel)
				{
					int p = 0;
					ParallelOptions parallelOptions = new ParallelOptions
					{
						MaxDegreeOfParallelism = 2
					};
					Parallel.For(0, tph.item_count, parallelOptions, delegate(int num3)
					{
						byte[] buffer = null;
						lock (binaryStream)
						{
							long start = pOffs[num3];
							long end = (num3 < pOffs.Length - 1) ? pOffs[num3 + 1] : binaryStream.BaseStream.Length;
							if (start < 0 || end <= start || end > binaryStream.BaseStream.Length || end - start > int.MaxValue)
							{
								return;
							}
							binaryStream.BaseStream.Seek(start, SeekOrigin.Begin);
							int count = (int)(end - start);
							buffer = binaryStream.ReadBytes(count);
						}
						using (MemoryStream input = new MemoryStream(buffer))
						{
							using BinaryReader binaryStream2 = new BinaryReader(input);
							if (skipBrokenTasks)
							{
								try
								{
									GlobalProgramData.Tasks[num3] = new ATaskTempl(tph.version, binaryStream2);
								}
								catch (Exception)
								{
									if (GlobalProgramData.Debug)
									{
										Extensions.WriteLog("Error load task! Task index: " + num3);
									}
								}
							}
							else
							{
								GlobalProgramData.Tasks[num3] = new ATaskTempl(tph.version, binaryStream2);
							}
						}
						Interlocked.Increment(ref p);
						if (p % 100 == 0)
						{
							progress.Report(p / 2);
							Application.DoEvents();
						}
					});
				}
				else
				{
					for (int num = 0; num < tph.item_count; num++)
					{
						GlobalProgramData.Tasks[num] = new ATaskTempl(tph.version, binaryStream, pOffs[num]);
						if (num % 100 == 0)
						{
							progress.Report(num / 2);
							Application.DoEvents();
						}
					}
				}
				binaryStream.Close();
				fileStream.Close();
				if (skipBrokenTasks)
				{
					GlobalProgramData.Tasks = GlobalProgramData.Tasks.Where((ATaskTempl it) => it != null).ToArray();
				}
				MainWindow.comboBox_m_ulType_Filling();
				MainWindow.treeView_tasks.BeginUpdate();
				MainWindow.treeView_tasks.Nodes.Clear();
				TreeNode[] rootNodes = new TreeNode[GlobalProgramData.Tasks.Length];
				for (int num2 = 0; num2 < GlobalProgramData.Tasks.Length; num2++)
				{
					ATaskTempl aTaskTempl = GlobalProgramData.Tasks[num2];
					rootNodes[num2] = build_node(aTaskTempl, GlobalProgramData.imageList2.Images.Count - 1);
					if (num2 % 500 == 0)
					{
						progress.Report(GlobalProgramData.Tasks.Length / 2 + num2 / 2);
					}
				}
				MainWindow.treeView_tasks.Nodes.AddRange(rootNodes);
				MainWindow.treeView_tasks.EndUpdate();
				MainEditor.LoadedTask = true;
				if (MainEditor.LoadedTask && MainEditor.LoadedElements)
				{
					MainWindow.Text = "Orphea Core :: Task Editor - " + FileName + " || " + Settings.Fields.FilesPath.ElementsPath;
				}
				else
				{
					MainWindow.Text = "Orphea Core :: Task Editor - " + FileName;
				}
				MainWindow.GoToTask(TaskIdSpace.ToString(), TaskId.ToString());
				MainWindow.toolStripProgressBar_Progress.Value = 0;
				Cursor = Cursors.Default;
				if (!MainEditor.LoadedElements)
				{
					// Fallback para aberturas que não passaram diretamente pelo menu principal.
					// Apenas vincula a coleção existente; nunca relê elements.data aqui.
					MainWindow.AttachElements(global::CommonStorage.CurrentSharedElements);
				}
				if (!MainEditor.LoadedElements && Settings.Fields.EnableAutoLoadElements)
				{
					API.ShowElementsEditor("", bNewCopy: false);
				}
				else if (TaskId <= 0)
				{
					MainWindow.treeView_tasks.SelectedNode = MainWindow.treeView_tasks.Nodes[0];
				}
				MainWindow.listBox_Talks.SelectedIndex = 0;
				if (Settings.Fields.EnableAutoDetectNewID)
				{
					MainWindow.numericUpDown_NewID.Value = GlobalData.NewID + 1;
				}
				MainWindow.numericUpDown_m_ulPremise_Task_Least_Num.Maximum = GlobalFunctions.GetMaxPremTaskCount(tph.version);
				MainWindow.numericUpDown_Award_m_ulCandItems.Maximum = GlobalFunctions.GetMaxAwardCandidates(tph.version);
				MainWindow.toolStripStatusLabel_TaskCount.Text = GlobalProgramData.TX(479) + GlobalProgramData.Tasks.Length;
				MainWindow.toolStripStatusLabel_TaskVersion.Text = GlobalProgramData.TX(480) + tph.version;
				MainWindow.toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
			}
			else
			{
				binaryStream.Close();
				fileStream.Close();
				Cursor = Cursors.Default;
				MessageBox.Show(GlobalProgramData.TX(491));
				MainWindow.toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
			}
		}
		catch (Exception ex)
		{
			MainWindow.treeView_tasks.EndUpdate();
			Cursor = Cursors.Default;
			MessageBox.Show(string.Format(GlobalProgramData.TX(475), ex.Message));
		}
		static void add_node(ATaskTempl[] tasks, TreeNodeCollection nodes, int GMIconIndex)
		{
			for (int j = 0; j < tasks.Length; j++)
			{
				tasks[j].AddNode(nodes, GMIconIndex);
				if (tasks[j].pSub.Length != 0)
				{
					add_node(tasks[j].pSub, nodes[j].Nodes, GMIconIndex);
				}
			}
		}

		static TreeNode build_node(ATaskTempl task, int GMIconIndex)
		{
			TreeNode node = new TreeNode();
			GlobalFunctions.UpdateNode(node, task, 0, GMIconIndex);
			if (task.pSub != null && task.pSub.Length != 0)
			{
				TreeNode[] children = new TreeNode[task.pSub.Length];
				for (int i = 0; i < task.pSub.Length; i++)
				{
					children[i] = build_node(task.pSub[i], GMIconIndex);
				}
				node.Nodes.AddRange(children);
			}
			return node;
		}
	}

	public static void LoadInstanceList()
	{
		GlobalProgramData.SelectWorldIdWindow_SelectedItemIndex = 0;
		string text = ResolveLocalizationFile("instance");
		if (File.Exists(text))
		{
			try
			{
				GlobalProgramData.InstanceList = new Dictionary<int, string>();
				GlobalProgramData.InstanceList = Extensions.ReadInstanceString(text);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR LOADING INSTANCE LIST\n" + ex.Message);
				return;
			}
		}
		MessageBox.Show("Arquivo de localizacao de instancias nao encontrado:\n" + text,
			"Orphea Core - Task Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
	}

	private static string ResolveLocalizationFile(string prefix)
	{
		string directory = Path.Combine(Application.StartupPath, "localization");
		string selectedTag = null;
		if (MainEditor.LangTags != null && Settings.Fields != null &&
			Settings.Fields.Language >= 0 && Settings.Fields.Language < MainEditor.LangTags.Length)
		{
			selectedTag = MainEditor.LangTags[Settings.Fields.Language];
		}

		string[] candidates = new string[3]
		{
			selectedTag,
			"br",
			"en"
		};
		for (int i = 0; i < candidates.Length; i++)
		{
			if (string.IsNullOrWhiteSpace(candidates[i]))
			{
				continue;
			}
			string candidate = Path.Combine(directory, prefix + "_" + candidates[i] + ".txt");
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}

		return Path.Combine(directory, prefix + "_br.txt");
	}

	public static void LoadRelayStationList()
	{
		GlobalProgramData.SelectRelayStationIdWindow_SelectedItemIndex = 0;
		if (!(Settings.Fields.FilesPath.WorldTargetsPath != "") || !File.Exists(Settings.Fields.FilesPath.WorldTargetsPath))
		{
			return;
		}
		try
		{
			GlobalProgramData.world_targets = new Dictionary<int, string>();
			StreamReader streamReader = new StreamReader(Settings.Fields.FilesPath.WorldTargetsPath, Encoding.Unicode);
			while (!streamReader.EndOfStream)
			{
				string text = null;
				string text2 = streamReader.ReadLine();
				int num;
				int num2;
				if ((num = text2.IndexOf("\"")) > -1 && (num2 = text2.IndexOf("\"", num + 1)) > -1 && text2.IndexOf("\"", num2 + 1) > -1)
				{
					text = text2.Substring(num + 1, num2 - num - 1);
					text2 = text2.Replace(text, "n");
				}
				text2 = text2.Replace(" ", "\t");
				while (text2.Contains("\t\t"))
				{
					text2 = text2.Replace("\t\t", "\t");
				}
				string[] array = text2.Split('\t');
				if (array.Length > 1)
				{
					if (text == null)
					{
						text = array[1];
					}
					GlobalProgramData.world_targets.Add(Convert.ToInt32(array[0]), text);
				}
			}
			streamReader.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("ERROR LOADING RELAY STATION LIST\n" + ex.Message);
		}
	}

	public static void LoadParameterList(ref Dictionary<int, int> List, string FileName)
	{
		List = new Dictionary<int, int>();
		if (File.Exists(Application.StartupPath + "\\configs\\" + FileName))
		{
			StreamReader streamReader = new StreamReader(Application.StartupPath + "\\configs\\" + FileName, Encoding.Unicode);
			try
			{
				char[] separator = new char[1] { '\t' };
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine();
					if (text.Contains("\t") && text != "" && !text.StartsWith("//") && !text.StartsWith("#"))
					{
						string[] array = text.Split(separator);
						List.Add(Convert.ToInt32(array[0]), Convert.ToInt32(array[1]));
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR LOADING " + FileName + " LIST\n" + ex.Message);
			}
			streamReader.Close();
		}
		else
		{
			MessageBox.Show("NOT FOUND " + FileName + "!");
		}
	}

	public static void LoadOffsetsList(ref ComboBox comboBox_ClientVersion)
	{
		GlobalProgramData.clientOffsets = new ArrayList();
		if (File.Exists(Application.StartupPath + "\\configs\\offsets.txt"))
		{
			try
			{
				StreamReader streamReader = new StreamReader(Application.StartupPath + "\\configs\\offsets.txt", Encoding.Unicode);
				char[] separator = new char[1] { ' ' };
				while (!streamReader.EndOfStream)
				{
					string text = streamReader.ReadLine();
					if (text.StartsWith("Name="))
					{
						comboBox_ClientVersion.Items.Add(text.Substring(5));
						Offset offset = new Offset();
						string[] array = streamReader.ReadLine().Split(separator);
						offset.BaseChain = new int[array.Length];
						for (int i = 0; i < array.Length; i++)
						{
							offset.BaseChain[i] = int.Parse(array[i], NumberStyles.HexNumber);
						}
						offset.DirX = int.Parse(streamReader.ReadLine(), NumberStyles.HexNumber);
						offset.DirY = int.Parse(streamReader.ReadLine(), NumberStyles.HexNumber);
						offset.DirZ = int.Parse(streamReader.ReadLine(), NumberStyles.HexNumber);
						offset.PosX = int.Parse(streamReader.ReadLine(), NumberStyles.HexNumber);
						offset.PosY = int.Parse(streamReader.ReadLine(), NumberStyles.HexNumber);
						offset.PosZ = int.Parse(streamReader.ReadLine(), NumberStyles.HexNumber);
						GlobalProgramData.clientOffsets.Add(offset);
					}
				}
				streamReader.Close();
				if (comboBox_ClientVersion.Items.Count > 0)
				{
					comboBox_ClientVersion.SelectedIndex = 0;
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR LOADING CLIENT OFFSSETS\n" + ex.Message);
				return;
			}
		}
		MessageBox.Show("NOT FOUND offsets.txt!");
	}

	public static void LoadLocalizationText()
	{
		string text = ResolveLocalizationFile("language");
		if (File.Exists(text))
		{
			try
			{
				GlobalProgramData.LocalizationText = new Dictionary<int, string>();
				GlobalProgramData.LocalizationText = Extensions.ReadString(text);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR LOADING LOCALIZATION\n" + ex.Message);
				return;
			}
		}
		MessageBox.Show("Arquivo de idioma do Task Editor nao encontrado:\n" + text,
			"Orphea Core - Task Editor", MessageBoxButtons.OK, MessageBoxIcon.Error);
	}

	public static void LoadImageLists(ref TreeView treeView_tasks)
	{
		try
		{
			GlobalProgramData.imageList1 = LoadImageList("TaskTypeIcon1");
			GlobalProgramData.imageList2 = LoadImageList("TaskTypeIcon2");
			treeView_tasks.ImageList = GlobalProgramData.imageList2;
			treeView_tasks.ImageIndex = 0;
			treeView_tasks.SelectedImageIndex = 0;
		}
		catch (Exception ex)
		{
			MessageBox.Show("NOT FOUND " + ex.Message + "!");
		}
	}

	public static ImageList LoadImageList(string Section)
	{
		ImageList imageList = new ImageList();
		imageList.ImageSize = new Size(16, 16);
		imageList.ColorDepth = ColorDepth.Depth32Bit;
		if (GlobalProgramData.ConfigINI.KeyExists("IconCount", Section))
		{
			int num = int.Parse(GlobalProgramData.ConfigINI.Read(Section, "IconCount"));
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					if (GlobalProgramData.ConfigINI.KeyExists($"TypeIcon{i}{j}", Section))
					{
						string text = "\\" + GlobalProgramData.ConfigINI.Read(Section, $"TypeIcon{i}{j}");
						if (File.Exists(Application.StartupPath + text))
						{
							imageList.Images.Add(Image.FromFile(Application.StartupPath + text));
						}
						else
						{
							MessageBox.Show("NOT FOUND " + text + "!");
						}
					}
				}
			}
			if (GlobalProgramData.ConfigINI.KeyExists($"TypeIconGM", Section))
			{
				string text2 = "\\" + GlobalProgramData.ConfigINI.Read(Section, $"TypeIconGM");
				if (File.Exists(Application.StartupPath + text2))
				{
					imageList.Images.Add(Image.FromFile(Application.StartupPath + text2));
				}
				else
				{
					MessageBox.Show("NOT FOUND " + text2 + "!");
				}
			}
		}
		return imageList;
	}

	public static void LoadINI()
	{
		GlobalProgramData.ConfigINI = new IniFile(Application.StartupPath + "\\configs\\config.ini");
		if (GlobalProgramData.ConfigINI.KeyExists("DefaultTaskVersion", "General"))
		{
			GlobalData.version = int.Parse(GlobalProgramData.ConfigINI.Read("General", "DefaultTaskVersion"));
		}
		if (GlobalProgramData.ConfigINI.KeyExists("ElementIconWidth", "General"))
		{
			GlobalProgramData.ElementIconWidth = int.Parse(GlobalProgramData.ConfigINI.Read("General", "ElementIconWidth"));
		}
		if (GlobalProgramData.ConfigINI.KeyExists("ElementIconHeight", "General"))
		{
			GlobalProgramData.ElementIconHeight = int.Parse(GlobalProgramData.ConfigINI.Read("General", "ElementIconHeight"));
		}
		if (GlobalProgramData.ConfigINI.KeyExists("MaxSaveVersionForRAE", "TaskToolTip"))
		{
			TaskToolTip.MaxSaveVersionForRAE = int.Parse(GlobalProgramData.ConfigINI.Read("TaskToolTip", "MaxSaveVersionForRAE"));
		}
	}

	public static void LoadFromConfigsPCK()
	{
		if (!File.Exists(Settings.Fields.FilesPath.ConfigsPath))
		{
			return;
		}
		package.FileInfo[] fileTable = Functions.GetFileTable(Settings.Fields.FilesPath.ConfigsPath, "-pw");
		if (fileTable.Length == 0)
		{
			return;
		}
		GlobalProgramData.ConfigsPCKIsLoaded = false;
		try
		{
			GlobalProgramData.addonslist = new Dictionary<string, int>();
			StreamReader streamReader = new StreamReader(Functions.GetFile(fileTable, Settings.Fields.FilesPath.ConfigsPath, "-pw", "configs\\item_ext_prop.txt"), Encoding.GetEncoding("GBK"));
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				if (!text.StartsWith("type:"))
				{
					continue;
				}
				int value = Convert.ToInt32(text.Substring(5).Trim());
				text = streamReader.ReadLine();
				if (!text.StartsWith("{"))
				{
					continue;
				}
				while (!(text = streamReader.ReadLine()).StartsWith("}"))
				{
					string[] array = text.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = array[i].Trim();
						if (array[i] != "")
						{
							GlobalProgramData.addonslist.Add(array[i], value);
						}
					}
				}
			}
			streamReader.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("ERROR LOADING ADDON LIST\n" + ex.Message);
		}
		try
		{
			GlobalProgramData.buff_str = new Dictionary<int, string>();
			GlobalProgramData.buff_str = Extensions.ReadStringFromPCK(fileTable, Settings.Fields.FilesPath.ConfigsPath, "-pw", "configs\\buff_str.txt");
		}
		catch (Exception ex2)
		{
			MessageBox.Show("ERROR LOADING BUFF LIST\n" + ex2.Message);
		}
		try
		{
			GlobalProgramData.item_ext_desc = new Dictionary<int, string>();
			GlobalProgramData.item_ext_desc = Extensions.ReadStringFromPCK(fileTable, Settings.Fields.FilesPath.ConfigsPath, "-pw", "configs\\item_ext_desc.txt");
		}
		catch (Exception ex3)
		{
			MessageBox.Show("ERROR LOADING ITEM DESCRIPTION LIST\n" + ex3.Message);
		}
		try
		{
			GlobalProgramData.SelectSkillIdWindow_SelectedItemIndex = 0;
			GlobalProgramData.skillstr = new Dictionary<int, string>();
			GlobalProgramData.skillstr = Extensions.ReadStringFromPCK(fileTable, Settings.Fields.FilesPath.ConfigsPath, "-pw", "configs\\skillstr.txt");
		}
		catch (Exception ex4)
		{
			MessageBox.Show("ERROR LOADING SKILL LIST\n" + ex4.Message);
		}
		GlobalProgramData.ConfigsPCKIsLoaded = true;
	}

	public static void LoadFromInterfacesPCK()
	{
		if (!File.Exists(Settings.Fields.FilesPath.InterfacesPath))
		{
			return;
		}
		package.FileInfo[] fileTable = Functions.GetFileTable(Settings.Fields.FilesPath.InterfacesPath, "-pw");
		if (fileTable.Length != 0)
		{
			GlobalProgramData.InterfacesIsLoaded = false;
			try
			{
				GlobalProgramData.taskdescriptions = new Dictionary<int, string>();
				GlobalProgramData.taskdescriptions = Extensions.ReadStringFromPCK(fileTable, Settings.Fields.FilesPath.InterfacesPath, "-pw", "interfaces\\taskdescriptions.stf");
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR LOADING TASK DESCRIPTIONS LIST\n" + ex.Message);
			}
			GlobalProgramData.InterfacesIsLoaded = true;
		}
	}

	public static void LoadFromSurfacesPCK()
	{
		if (!File.Exists(Settings.Fields.FilesPath.SurfacesPath))
		{
			return;
		}
		package.FileInfo[] fileTable = Functions.GetFileTable(Settings.Fields.FilesPath.SurfacesPath, "-pw");
		if (fileTable.Length != 0)
		{
			try
			{
				GlobalProgramData.iconlist_ivtr = new IconList(fileTable, Settings.Fields.FilesPath.SurfacesPath, "surfaces\\iconset\\iconlist_ivtrm");
			}
			catch (Exception ex)
			{
				MessageBox.Show("ERROR LOADING ICON LIST\n" + ex.Message);
			}
		}
	}
}
