using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

internal class ImportText
{
	public static void logic_ImportTextFromOtherTask(TreeView treeView_tasks, ref ToolStripStatusLabel toolStripStatusLabel_Message, ToolStripProgressBar toolStripProgressBar_Progress, Cursor Cursor)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Tasks File (*.data)|*.data|All Files (*.*)|*.*"
		};
		if (openFileDialog.ShowDialog() != DialogResult.OK || !File.Exists(openFileDialog.FileName))
		{
			return;
		}
		toolStripStatusLabel_Message.Text = GlobalProgramData.TX(514);
		bool ReplaceEmptyValues = false;
		if (MessageBox.Show(GlobalProgramData.TX(482), "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			ReplaceEmptyValues = true;
		}
		try
		{
			Cursor = Cursors.WaitCursor;
			treeView_tasks.BeginUpdate();
			FileStream fileStream = File.OpenRead(openFileDialog.FileName);
			BinaryReader reader = new BinaryReader(fileStream);
			TASK_PACK_HEADER tph = new TASK_PACK_HEADER(reader);
			if (tph.version >= 223)
			{
				uint num = reader.ReadUInt32();
			}
			if (tph.magic == -1819966623 || tph.magic == 0)
			{
				if (!GlobalData.Versions.Contains(tph.version))
				{
					reader.Close();
					fileStream.Close();
					treeView_tasks.EndUpdate();
					Cursor = Cursors.Default;
					MessageBox.Show(GlobalProgramData.TX(470) + tph.version);
					toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
					return;
				}
				toolStripProgressBar_Progress.Maximum = GlobalProgramData.Tasks.Length;
				toolStripProgressBar_Progress.Value = 0;
				int[] pOffs = new int[tph.item_count];
				for (int i = 0; i < tph.item_count; i++)
				{
					pOffs[i] = reader.ReadInt32();
				}
				IProgress<int> progress = new Progress<int>(delegate(int value)
				{
					toolStripProgressBar_Progress.Value = value;
				});
				int p = 0;
				Parallel.For(0, tph.item_count, delegate(int num3)
				{
					byte[] buffer = null;
					lock (reader)
					{
						reader.BaseStream.Seek(pOffs[num3], SeekOrigin.Begin);
						int num4 = (int)((num3 < pOffs.Length - 1) ? pOffs[num3 + 1] : reader.BaseStream.Length) - pOffs[num3];
						if (num4 < 0)
						{
							throw new InvalidDataException("Invalid offset data in the file.");
						}
						buffer = reader.ReadBytes(num4);
					}
					using (MemoryStream input = new MemoryStream(buffer))
					{
						using BinaryReader binaryStream = new BinaryReader(input);
						ATaskTempl aTaskTempl = new ATaskTempl(tph.version, binaryStream);
						for (int j = 0; j < GlobalProgramData.Tasks.Length; j++)
						{
							if (GlobalProgramData.Tasks[j].m_ID == aTaskTempl.m_ID && GlobalProgramData.Tasks[j].m_usIDSpace == aTaskTempl.m_usIDSpace)
							{
								SetText(GlobalProgramData.Tasks[j], aTaskTempl, ReplaceEmptyValues, tph.version);
								logic_ImportFromSubTask(GlobalProgramData.Tasks[j], aTaskTempl, ReplaceEmptyValues, tph.version);
								break;
							}
						}
					}
					Interlocked.Increment(ref p);
					if (p % 100 == 0)
					{
						progress.Report(p / 2);
						Application.DoEvents();
					}
				});
				reader.Close();
				fileStream.Close();
				for (int num2 = 0; num2 < GlobalProgramData.Tasks.Length; num2++)
				{
					update_node(GlobalProgramData.Tasks[num2], treeView_tasks.Nodes[num2]);
					if (num2 % 100 == 0)
					{
						progress.Report(GlobalProgramData.Tasks.Length / 2 + num2 / 2);
						Application.DoEvents();
					}
				}
				treeView_tasks.EndUpdate();
				toolStripProgressBar_Progress.Value = 0;
				Cursor = Cursors.Default;
				toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
			}
			else
			{
				reader.Close();
				fileStream.Close();
				treeView_tasks.EndUpdate();
				Cursor = Cursors.Default;
				MessageBox.Show(GlobalProgramData.TX(491));
				toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
			}
		}
		catch (Exception ex)
		{
			if (ex.InnerException != null)
			{
			}
			treeView_tasks.EndUpdate();
			Cursor = Cursors.Default;
			MessageBox.Show(string.Format(GlobalProgramData.TX(475), ex.Message));
		}
		static void update_node(ATaskTempl Task, TreeNode Node)
		{
			GlobalFunctions.UpdateNode(Node, Task, 0, GlobalProgramData.imageList2.Images.Count - 1);
			if (Task.pSub.Length != 0)
			{
				for (int j = 0; j < Task.pSub.Length; j++)
				{
					update_node(Task.pSub[j], Node.Nodes[j]);
				}
			}
		}
	}

	private static void logic_ImportFromSubTask(ATaskTempl Task, ATaskTempl TmpTask, bool ReplaceEmptyValues, int TmpTaskVersion)
	{
		for (int i = 0; i < TmpTask.m_nSubCount; i++)
		{
			for (int j = 0; j < Task.m_nSubCount; j++)
			{
				if (Task.pSub[j].m_ID == TmpTask.pSub[i].m_ID)
				{
					SetText(Task.pSub[j], TmpTask.pSub[i], ReplaceEmptyValues, TmpTaskVersion);
					break;
				}
			}
			if (i < Task.m_nSubCount)
			{
				logic_ImportFromSubTask(Task.pSub[i], TmpTask.pSub[i], ReplaceEmptyValues, TmpTaskVersion);
			}
		}
	}

	private static void SetText(ATaskTempl Task, ATaskTempl TmpTask, bool ReplaceEmptyValues, int TmpTaskVersion)
	{
		Task.m_szName = TmpTask.m_szName;
		if (!ReplaceEmptyValues)
		{
			if (TmpTask.m_bHasSign)
			{
				Task.m_bHasSign = true;
				Task.m_pszSignature = TmpTask.m_pszSignature;
			}
		}
		else if (Task.m_bHasSign && TmpTask.m_bHasSign)
		{
			Task.m_pszSignature = TmpTask.m_pszSignature;
		}
		if (TmpTaskVersion >= 63)
		{
			for (int i = 0; i < Task.m_ulTaskCharCnt && i < TmpTask.m_ulTaskCharCnt; i++)
			{
				Task.m_pTaskChar[i] = TmpTask.m_pTaskChar[i];
			}
		}
		if (TmpTaskVersion >= 178)
		{
			for (int j = 0; j < Task.m_ulPersonTaskCharCnt && j < TmpTask.m_ulPersonTaskCharCnt; j++)
			{
				Task.PersonTaskChar[j] = TmpTask.PersonTaskChar[j];
			}
		}
		if (TmpTaskVersion >= 185)
		{
			for (int k = 0; k < Task.m_ulHistoryTaskCharCnt && k < TmpTask.m_ulHistoryTaskCharCnt; k++)
			{
				Task.HistoryTaskChar[k] = TmpTask.HistoryTaskChar[k];
			}
		}
		if (TmpTaskVersion >= 140)
		{
			if (!ReplaceEmptyValues)
			{
				if (tasksConvert.ShortsToUnicodeString(Task.m_TaskEventName) != "" && tasksConvert.ShortsToUnicodeString(TmpTask.m_TaskEventName) != "")
				{
					Task.m_TaskEventName = TmpTask.m_TaskEventName;
				}
			}
			else
			{
				Task.m_TaskEventName = TmpTask.m_TaskEventName;
			}
		}
		if (!ReplaceEmptyValues)
		{
			if (Task.m_pwstrDescript.Length != 0 && TmpTask.m_pwstrDescript.Length != 0)
			{
				Task.m_pwstrDescript = TmpTask.m_pwstrDescript;
			}
			if (Task.m_pwstrOkText.Length != 0 && TmpTask.m_pwstrOkText.Length != 0)
			{
				Task.m_pwstrOkText = TmpTask.m_pwstrOkText;
			}
			if (Task.m_pwstrNoText.Length != 0 && TmpTask.m_pwstrNoText.Length != 0)
			{
				Task.m_pwstrNoText = TmpTask.m_pwstrNoText;
			}
			if (Task.m_pwstrTribute.Length != 0 && TmpTask.m_pwstrTribute.Length != 0)
			{
				Task.m_pwstrTribute = TmpTask.m_pwstrTribute;
			}
		}
		else
		{
			Task.m_pwstrDescript = TmpTask.m_pwstrDescript;
			Task.m_pwstrOkText = TmpTask.m_pwstrOkText;
			Task.m_pwstrNoText = TmpTask.m_pwstrNoText;
			Task.m_pwstrTribute = TmpTask.m_pwstrTribute;
		}
		SetText_talk_proc(Task.m_DelvTaskTalk, TmpTask.m_DelvTaskTalk);
		SetText_talk_proc(Task.m_UnqualifiedTaskTalk, TmpTask.m_UnqualifiedTaskTalk);
		SetText_talk_proc(Task.m_DelvItemTalk, TmpTask.m_DelvItemTalk);
		SetText_talk_proc(Task.m_ExeTalk, TmpTask.m_ExeTalk);
		SetText_talk_proc(Task.m_AwardTalk, TmpTask.m_AwardTalk);
	}

	private static void SetText_talk_proc(talk_proc talk_proc, talk_proc Tmptalk_proc)
	{
		for (int i = 0; i < Tmptalk_proc.num_window; i++)
		{
			for (int j = 0; j < talk_proc.num_window; j++)
			{
				if (talk_proc.windows[j].id == Tmptalk_proc.windows[i].id)
				{
					talk_proc.windows[j].talk_text_len = Tmptalk_proc.windows[i].talk_text_len;
					talk_proc.windows[j].talk_text = Tmptalk_proc.windows[i].talk_text;
					for (int k = 0; k < talk_proc.windows[j].num_option && k < Tmptalk_proc.windows[i].num_option; k++)
					{
						talk_proc.windows[j].options[k].text = Tmptalk_proc.windows[i].options[k].text;
					}
				}
			}
		}
	}

	public static void logic_ExportTaskTextsToTxt(TreeView treeView_tasks, ref ToolStripStatusLabel toolStripStatusLabel_Message, ToolStripProgressBar toolStripProgressBar_Progress)
	{
		if (GlobalProgramData.Tasks == null || GlobalProgramData.Tasks.Length == 0)
		{
			MessageBox.Show("Nenhuma tarefa carregada para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Selecione a pasta para exportar os arquivos de texto das tarefas";
		if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string selectedPath = folderBrowserDialog.SelectedPath;
		toolStripStatusLabel_Message.Text = "Exportando textos de tarefas...";
		try
		{
			toolStripProgressBar_Progress.Maximum = GlobalProgramData.Tasks.Length;
			toolStripProgressBar_Progress.Value = 0;
			for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
			{
				ATaskTempl aTaskTempl = GlobalProgramData.Tasks[i];
				if (aTaskTempl != null)
				{
					ExportTaskToTxt(aTaskTempl, selectedPath);
					ExportSubTasksToTxt(aTaskTempl, selectedPath);
				}
				toolStripProgressBar_Progress.Value = i + 1;
				Application.DoEvents();
			}
			toolStripProgressBar_Progress.Value = 0;
			toolStripStatusLabel_Message.Text = "Exportação concluída!";
			MessageBox.Show("Textos de tarefas exportados com sucesso para:\n" + selectedPath, "Exportação Concluída", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			toolStripProgressBar_Progress.Value = 0;
			toolStripStatusLabel_Message.Text = "Erro na exportação.";
			MessageBox.Show("Erro ao exportar textos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private static void ExportTaskToTxt(ATaskTempl task, string folderPath)
	{
		string path = Path.Combine(folderPath, $"{task.m_ID}.txt");
		using StreamWriter streamWriter = new StreamWriter(path, append: false, Encoding.UTF8);
		streamWriter.WriteLine($"m_ID={task.m_ID}");
		streamWriter.WriteLine("m_szName=" + task.Name);
		streamWriter.WriteLine("m_pwstrDescript=" + task.Descript);
		streamWriter.WriteLine("m_pwstrOkText=" + task.OkText);
		streamWriter.WriteLine("m_pwstrNoText=" + task.NoText);
		streamWriter.WriteLine("m_pwstrTribute=" + task.Tribute);
		ExportTalkProcToTxt(streamWriter, "m_DelvTaskTalk", task.m_DelvTaskTalk, task.m_ID);
		ExportTalkProcToTxt(streamWriter, "m_UnqualifiedTaskTalk", task.m_UnqualifiedTaskTalk, task.m_ID);
		ExportTalkProcToTxt(streamWriter, "m_DelvItemTalk", task.m_DelvItemTalk, task.m_ID);
		ExportTalkProcToTxt(streamWriter, "m_ExeTalk", task.m_ExeTalk, task.m_ID);
		ExportTalkProcToTxt(streamWriter, "m_AwardTalk", task.m_AwardTalk, task.m_ID);
	}

	private static void ExportSubTasksToTxt(ATaskTempl task, string folderPath)
	{
		if (task.pSub == null || task.pSub.Length == 0)
		{
			return;
		}
		for (int i = 0; i < task.pSub.Length; i++)
		{
			if (task.pSub[i] != null)
			{
				ExportTaskToTxt(task.pSub[i], folderPath);
				ExportSubTasksToTxt(task.pSub[i], folderPath);
			}
		}
	}

	private static void ExportTalkProcToTxt(StreamWriter writer, string talkProcName, talk_proc talkProc, int taskId)
	{
		if (talkProc == null)
		{
			return;
		}
		writer.WriteLine(talkProcName + ".DialogText=" + talkProc.DialogText);
		if (talkProc.windows == null)
		{
			return;
		}
		for (int i = 0; i < talkProc.windows.Length; i++)
		{
			window window2 = talkProc.windows[i];
			if (window2 == null)
			{
				continue;
			}
			writer.WriteLine($"{talkProcName}.Window[{i}].talktext={window2.talktext}");
			if (window2.options == null)
			{
				continue;
			}
			for (int j = 0; j < window2.options.Length; j++)
			{
				option option2 = window2.options[j];
				if (option2 != null)
				{
					writer.WriteLine($"{talkProcName}.Window[{i}].Option[{j}].optiontext={option2.optiontext}");
				}
			}
		}
	}

	public static void logic_ImportTaskTextsFromTxt(TreeView treeView_tasks, ref ToolStripStatusLabel toolStripStatusLabel_Message, ToolStripProgressBar toolStripProgressBar_Progress)
	{
		if (GlobalProgramData.Tasks == null || GlobalProgramData.Tasks.Length == 0)
		{
			MessageBox.Show("Nenhuma tarefa carregada para importar textos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Selecione a pasta contendo os arquivos de texto das tarefas";
		if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		string selectedPath = folderBrowserDialog.SelectedPath;
		toolStripStatusLabel_Message.Text = "Importando textos de tarefas...";
		try
		{
			string[] files = Directory.GetFiles(selectedPath, "*.txt");
			if (files.Length == 0)
			{
				MessageBox.Show("Nenhum arquivo .txt encontrado na pasta selecionada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			toolStripProgressBar_Progress.Maximum = files.Length;
			toolStripProgressBar_Progress.Value = 0;
			int num = 0;
			string[] array = files;
			foreach (string text in array)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				if (int.TryParse(fileNameWithoutExtension, out var result))
				{
					ATaskTempl aTaskTempl = FindTaskById(result);
					if (aTaskTempl != null)
					{
						ImportTaskFromTxt(aTaskTempl, text);
						num++;
					}
				}
				toolStripProgressBar_Progress.Value++;
				Application.DoEvents();
			}
			treeView_tasks.BeginUpdate();
			for (int j = 0; j < GlobalProgramData.Tasks.Length; j++)
			{
				UpdateNode(GlobalProgramData.Tasks[j], treeView_tasks.Nodes[j]);
			}
			treeView_tasks.EndUpdate();
			toolStripProgressBar_Progress.Value = 0;
			toolStripStatusLabel_Message.Text = "Importação concluída!";
			MessageBox.Show($"{num} tarefas importadas com sucesso de {files.Length} arquivos processados.", "Importação Concluída", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			toolStripProgressBar_Progress.Value = 0;
			toolStripStatusLabel_Message.Text = "Erro na importação.";
			MessageBox.Show("Erro ao importar textos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private static ATaskTempl FindTaskById(int taskId)
	{
		for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
		{
			ATaskTempl aTaskTempl = GlobalProgramData.Tasks[i];
			if (aTaskTempl != null && aTaskTempl.m_ID == taskId)
			{
				return aTaskTempl;
			}
			ATaskTempl aTaskTempl2 = FindTaskInSubTasks(aTaskTempl, taskId);
			if (aTaskTempl2 != null)
			{
				return aTaskTempl2;
			}
		}
		return null;
	}

	private static ATaskTempl FindTaskInSubTasks(ATaskTempl parentTask, int taskId)
	{
		if (parentTask?.pSub != null)
		{
			for (int i = 0; i < parentTask.pSub.Length; i++)
			{
				ATaskTempl aTaskTempl = parentTask.pSub[i];
				if (aTaskTempl != null)
				{
					if (aTaskTempl.m_ID == taskId)
					{
						return aTaskTempl;
					}
					ATaskTempl aTaskTempl2 = FindTaskInSubTasks(aTaskTempl, taskId);
					if (aTaskTempl2 != null)
					{
						return aTaskTempl2;
					}
				}
			}
		}
		return null;
	}

	private static void ImportTaskFromTxt(ATaskTempl task, string txtFilePath)
	{
		string[] array = File.ReadAllLines(txtFilePath, Encoding.UTF8);
		Dictionary<string, Dictionary<string, string>> talkProcData = new Dictionary<string, Dictionary<string, string>>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrWhiteSpace(text) || !text.Contains("="))
			{
				continue;
			}
			string[] array3 = text.Split(new char[1] { '=' }, 2);
			if (array3.Length != 2)
			{
				continue;
			}
			string text2 = array3[0].Trim();
			string text3 = array3[1];
			switch (text2)
			{
			case "m_szName":
				task.Name = text3;
				continue;
			case "m_pwstrDescript":
				task.Descript = text3;
				continue;
			case "m_pwstrOkText":
				task.OkText = text3;
				continue;
			case "m_pwstrNoText":
				task.NoText = text3;
				continue;
			case "m_pwstrTribute":
				task.Tribute = text3;
				continue;
			}
			if (text2.Contains("."))
			{
				ParseTalkProcData(text2, text3, talkProcData);
			}
		}
		ApplyTalkProcData(task, talkProcData);
	}

	private static void ParseTalkProcData(string key, string value, Dictionary<string, Dictionary<string, string>> talkProcData)
	{
		string[] array = key.Split('.');
		if (array.Length >= 2)
		{
			string key2 = array[0];
			if (!talkProcData.ContainsKey(key2))
			{
				talkProcData[key2] = new Dictionary<string, string>();
			}
			string key3 = string.Join(".", array.Skip(1));
			talkProcData[key2][key3] = value;
		}
	}

	private static void ApplyTalkProcData(ATaskTempl task, Dictionary<string, Dictionary<string, string>> talkProcData)
	{
		foreach (KeyValuePair<string, Dictionary<string, string>> talkProcDatum in talkProcData)
		{
			string key = talkProcDatum.Key;
			Dictionary<string, string> value = talkProcDatum.Value;
			talk_proc talkProcByName = GetTalkProcByName(task, key);
			if (talkProcByName != null)
			{
				ApplyDataToTalkProc(talkProcByName, value, task.m_ID);
			}
		}
	}

	private static talk_proc GetTalkProcByName(ATaskTempl task, string talkProcName)
	{
		return talkProcName switch
		{
			"m_DelvTaskTalk" => task.m_DelvTaskTalk, 
			"m_UnqualifiedTaskTalk" => task.m_UnqualifiedTaskTalk, 
			"m_DelvItemTalk" => task.m_DelvItemTalk, 
			"m_ExeTalk" => task.m_ExeTalk, 
			"m_AwardTalk" => task.m_AwardTalk, 
			_ => null, 
		};
	}

	private static void ApplyDataToTalkProc(talk_proc talkProc, Dictionary<string, string> data, int taskId)
	{
		talkProc.crypt_key = taskId;
		foreach (KeyValuePair<string, string> datum in data)
		{
			string key = datum.Key;
			string value = datum.Value;
			if (key == "DialogText")
			{
				talkProc.DialogText = value;
			}
			else
			{
				if (!key.StartsWith("Window[") || !key.Contains("]."))
				{
					continue;
				}
				Match match = Regex.Match(key, "Window\\[(\\d+)\\]\\.(.+)");
				if (!match.Success)
				{
					continue;
				}
				int num = int.Parse(match.Groups[1].Value);
				string value2 = match.Groups[2].Value;
				if (talkProc.windows == null || num >= talkProc.windows.Length)
				{
					continue;
				}
				window window2 = talkProc.windows[num];
				window2.crypt_key = taskId;
				if (value2 == "talktext")
				{
					window2.talktext = value;
				}
				else
				{
					if (!value2.StartsWith("Option[") || !value2.Contains("].optiontext"))
					{
						continue;
					}
					Match match2 = Regex.Match(value2, "Option\\[(\\d+)\\]\\.optiontext");
					if (match2.Success)
					{
						int num2 = int.Parse(match2.Groups[1].Value);
						if (window2.options != null && num2 < window2.options.Length)
						{
							option option2 = window2.options[num2];
							option2.crypt_key = taskId;
							option2.optiontext = value;
						}
					}
				}
			}
		}
	}

	private static void UpdateNode(ATaskTempl task, TreeNode node)
	{
		if (task == null || node == null)
		{
			return;
		}
		GlobalFunctions.UpdateNode(node, task, 0, GlobalProgramData.imageList2.Images.Count - 1);
		if (task.pSub != null && task.pSub.Length != 0)
		{
			for (int i = 0; i < task.pSub.Length && i < node.Nodes.Count; i++)
			{
				UpdateNode(task.pSub[i], node.Nodes[i]);
			}
		}
	}
}
