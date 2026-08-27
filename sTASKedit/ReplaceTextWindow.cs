using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class ReplaceTextWindow : Form
{
	private MainEditor MainWindow;

	private TreeNodeCollection Nodes;

	private IContainer components = null;

	private RadioButton radioButton_All;

	private RadioButton radioButton_Marked;

	private RadioButton radioButton_SetNewValue;

	private RadioButton radioButton_ReplaceOldValue;

	private CheckBox checkBox_m_szName;

	private CheckBox checkBox_m_pszSignature;

	private CheckBox checkBox_m_pTaskChar;

	private CheckBox checkBox_TaskEventChar;

	private CheckBox checkBox_m_pwstrDescript;

	private CheckBox checkBox_m_pwstrOkText;

	private CheckBox checkBox_m_pwstrNoText;

	private CheckBox checkBox_m_pwstrTribute;

	private CheckBox checkBox_option_text;

	private CheckBox checkBox_talk_proc_talk_text;

	private Label label1;

	private TextBox textBox_OldValue;

	private Label label2;

	private TextBox textBox_NewValue;

	private Button button_Replace;

	private Button button_Cancel;

	private CheckBox checkBox_PersonTaskChar;

	private CheckBox checkBox_Dialog;

	private CheckBox checkBox_HistoryTaskChar;

	public ReplaceTextWindow(MainEditor MainWindow, TreeNodeCollection Nodes)
	{
		InitializeComponent();
		this.MainWindow = MainWindow;
		this.Nodes = Nodes;
		SetLocalization();
	}

	private void radioButton_All_Click(object sender, EventArgs e)
	{
	}

	private void radioButton_Marked_Click(object sender, EventArgs e)
	{
		if (!radioButton_Marked.Checked)
		{
			radioButton_Marked.Checked = true;
			radioButton_All.Checked = false;
		}
	}

	private void radioButton_SetNewValue_Click(object sender, EventArgs e)
	{
		if (!radioButton_SetNewValue.Checked)
		{
			radioButton_SetNewValue.Checked = true;
			radioButton_ReplaceOldValue.Checked = false;
		}
	}

	private void radioButton_ReplaceOldValue_Click(object sender, EventArgs e)
	{
		if (!radioButton_ReplaceOldValue.Checked)
		{
			radioButton_ReplaceOldValue.Checked = true;
			radioButton_SetNewValue.Checked = false;
		}
	}

	private void button_Replace_Click(object sender, EventArgs e)
	{
		if (GlobalProgramData.Tasks != null && Nodes != null && Nodes.Count == GlobalProgramData.Tasks.Length)
		{
			MainWindow.treeView_tasks.BeginUpdate();
			for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
			{
				Raplace(GlobalProgramData.Tasks[i], Nodes[i]);
			}
			MainWindow.treeView_tasks.EndUpdate();
			MainWindow.logic_select_task(null, null);
		}
	}

	private void Raplace(ATaskTempl task, TreeNode node)
	{
		string text = textBox_OldValue.Text;
		string text2 = textBox_NewValue.Text;
		text = text.ToLower();
		bool flag = true;
		if (radioButton_Marked.Checked && !node.Checked)
		{
			flag = false;
		}
		if (flag)
		{
			if (checkBox_m_szName.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.Name = text2;
						node.Text = task.m_ID + " - " + GlobalFunctions.ColorClean(task.Name);
						node.ForeColor = Extensions.GetColor(task);
					}
					else
					{
						string name = task.Name;
						name = name.ToLower();
						if (name.Contains(text))
						{
							task.Name = task.Name.Replace(text, text2);
							task.Name = task.Name.Replace(textBox_OldValue.Text, text2);
							node.Text = task.m_ID + " - " + GlobalFunctions.ColorClean(task.Name);
							node.ForeColor = Extensions.GetColor(task);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_m_pszSignature.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.Signature = text2;
					}
					else
					{
						string signature = task.Signature;
						signature = signature.ToLower();
						if (signature.Contains(text))
						{
							task.Signature = task.Signature.Replace(text, text2);
							task.Signature = task.Signature.Replace(textBox_OldValue.Text, text2);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_m_pTaskChar.Checked)
			{
				for (int i = 0; i < task.m_pTaskChar.Length; i++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.m_pTaskChar[i] = tasksConvert.UnicodeStringToShorts(text2, 64);
							continue;
						}
						string text3 = tasksConvert.ShortsToUnicodeString(task.m_pTaskChar[i]);
						text3 = text3.ToLower();
						if (text3.Contains(text))
						{
							task.m_pTaskChar[i] = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.m_pTaskChar[i]).Replace(text, text2), 64);
							task.m_pTaskChar[i] = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.m_pTaskChar[i]).Replace(textBox_OldValue.Text, text2), 64);
						}
					}
					catch
					{
					}
				}
			}
			if (checkBox_PersonTaskChar.Checked)
			{
				for (int j = 0; j < task.PersonTaskChar.Length; j++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.PersonTaskChar[j] = tasksConvert.UnicodeStringToShorts(text2, 64);
							continue;
						}
						string text4 = tasksConvert.ShortsToUnicodeString(task.PersonTaskChar[j]);
						text4 = text4.ToLower();
						if (text4.Contains(text))
						{
							task.PersonTaskChar[j] = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.PersonTaskChar[j]).Replace(text, text2), 64);
							task.PersonTaskChar[j] = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.PersonTaskChar[j]).Replace(textBox_OldValue.Text, text2), 64);
						}
					}
					catch
					{
					}
				}
			}
			if (checkBox_HistoryTaskChar.Checked)
			{
				for (int k = 0; k < task.HistoryTaskChar.Length; k++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.HistoryTaskChar[k] = tasksConvert.UnicodeStringToShorts(text2, 64);
							continue;
						}
						string text5 = tasksConvert.ShortsToUnicodeString(task.HistoryTaskChar[k]);
						text5 = text5.ToLower();
						if (text5.Contains(text))
						{
							task.HistoryTaskChar[k] = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.HistoryTaskChar[k]).Replace(text, text2), 64);
							task.HistoryTaskChar[k] = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.HistoryTaskChar[k]).Replace(textBox_OldValue.Text, text2), 64);
						}
					}
					catch
					{
					}
				}
			}
			if (checkBox_Dialog.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.m_szShowDialogName = tasksConvert.GbkStringToShorts(text2, 20);
					}
					else
					{
						string text6 = tasksConvert.ShortsToGbkString(task.m_szShowDialogName);
						text6 = text6.ToLower();
						if (text6.Contains(text))
						{
							task.m_szShowDialogName = tasksConvert.GbkStringToShorts(tasksConvert.ShortsToGbkString(task.m_szShowDialogName).Replace(text, text2), 20);
							task.m_szShowDialogName = tasksConvert.GbkStringToShorts(tasksConvert.ShortsToGbkString(task.m_szShowDialogName).Replace(textBox_OldValue.Text, text2), 20);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_TaskEventChar.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.m_TaskEventName = tasksConvert.UnicodeStringToShorts(text2, 30);
					}
					else
					{
						string text7 = tasksConvert.ShortsToUnicodeString(task.m_TaskEventName);
						text7 = text7.ToLower();
						if (text7.Contains(text))
						{
							task.m_TaskEventName = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.m_TaskEventName).Replace(text, text2), 30);
							task.m_TaskEventName = tasksConvert.UnicodeStringToShorts(tasksConvert.ShortsToUnicodeString(task.m_TaskEventName).Replace(textBox_OldValue.Text, text2), 30);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_m_pwstrDescript.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.Descript = text2;
					}
					else
					{
						string descript = task.Descript;
						descript = descript.ToLower();
						if (descript.Contains(text))
						{
							task.Descript = task.Descript.Replace(text, text2);
							task.Descript = task.Descript.Replace(textBox_OldValue.Text, text2);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_m_pwstrOkText.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.OkText = text2;
					}
					else
					{
						string okText = task.OkText;
						okText = okText.ToLower();
						if (okText.Contains(text))
						{
							task.OkText = task.OkText.Replace(text, text2);
							task.OkText = task.OkText.Replace(textBox_OldValue.Text, text2);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_m_pwstrNoText.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.NoText = text2;
					}
					else
					{
						string noText = task.NoText;
						noText = noText.ToLower();
						if (noText.Contains(text))
						{
							task.NoText = task.NoText.Replace(text, text2);
							task.NoText = task.NoText.Replace(textBox_OldValue.Text, text2);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_m_pwstrTribute.Checked)
			{
				try
				{
					if (radioButton_SetNewValue.Checked)
					{
						task.Tribute = text2;
					}
					else
					{
						string tribute = task.Tribute;
						tribute = tribute.ToLower();
						if (tribute.Contains(text))
						{
							task.Tribute = task.Tribute.Replace(text, text2);
							task.Tribute = task.Tribute.Replace(textBox_OldValue.Text, text2);
						}
					}
				}
				catch
				{
				}
			}
			if (checkBox_talk_proc_talk_text.Checked)
			{
				for (int l = 0; l < task.m_DelvTaskTalk.windows.Length; l++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.m_DelvTaskTalk.windows[l].talktext = text2;
							continue;
						}
						string talktext = task.m_DelvTaskTalk.windows[l].talktext;
						talktext = talktext.ToLower();
						if (talktext.Contains(text))
						{
							task.m_DelvTaskTalk.windows[l].talktext = task.m_DelvTaskTalk.windows[l].talktext.Replace(text, text2);
							task.m_DelvTaskTalk.windows[l].talktext = task.m_DelvTaskTalk.windows[l].talktext.Replace(textBox_OldValue.Text, text2);
						}
					}
					catch
					{
					}
				}
				for (int m = 0; m < task.m_UnqualifiedTaskTalk.windows.Length; m++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.m_UnqualifiedTaskTalk.windows[m].talktext = text2;
							continue;
						}
						string talktext2 = task.m_UnqualifiedTaskTalk.windows[m].talktext;
						talktext2 = talktext2.ToLower();
						if (talktext2.Contains(text))
						{
							task.m_UnqualifiedTaskTalk.windows[m].talktext = task.m_UnqualifiedTaskTalk.windows[m].talktext.Replace(text, text2);
							task.m_UnqualifiedTaskTalk.windows[m].talktext = task.m_UnqualifiedTaskTalk.windows[m].talktext.Replace(textBox_OldValue.Text, text2);
						}
					}
					catch
					{
					}
				}
				for (int n = 0; n < task.m_DelvItemTalk.windows.Length; n++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.m_DelvItemTalk.windows[n].talktext = text2;
							continue;
						}
						string talktext3 = task.m_DelvItemTalk.windows[n].talktext;
						talktext3 = talktext3.ToLower();
						if (talktext3.Contains(text))
						{
							task.m_DelvItemTalk.windows[n].talktext = task.m_DelvItemTalk.windows[n].talktext.Replace(text, text2);
							task.m_DelvItemTalk.windows[n].talktext = task.m_DelvItemTalk.windows[n].talktext.Replace(textBox_OldValue.Text, text2);
						}
					}
					catch
					{
					}
				}
				for (int num = 0; num < task.m_ExeTalk.windows.Length; num++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.m_ExeTalk.windows[num].talktext = text2;
							continue;
						}
						string talktext4 = task.m_ExeTalk.windows[num].talktext;
						talktext4 = talktext4.ToLower();
						if (talktext4.Contains(text))
						{
							task.m_ExeTalk.windows[num].talktext = task.m_ExeTalk.windows[num].talktext.Replace(text, text2);
							task.m_ExeTalk.windows[num].talktext = task.m_ExeTalk.windows[num].talktext.Replace(textBox_OldValue.Text, text2);
						}
					}
					catch
					{
					}
				}
				for (int num2 = 0; num2 < task.m_AwardTalk.windows.Length; num2++)
				{
					try
					{
						if (radioButton_SetNewValue.Checked)
						{
							task.m_AwardTalk.windows[num2].talktext = text2;
							continue;
						}
						string talktext5 = task.m_AwardTalk.windows[num2].talktext;
						talktext5 = talktext5.ToLower();
						if (talktext5.Contains(text))
						{
							task.m_AwardTalk.windows[num2].talktext = task.m_AwardTalk.windows[num2].talktext.Replace(text, text2);
							task.m_AwardTalk.windows[num2].talktext = task.m_AwardTalk.windows[num2].talktext.Replace(textBox_OldValue.Text, text2);
						}
					}
					catch
					{
					}
				}
			}
			if (checkBox_option_text.Checked)
			{
				for (int num3 = 0; num3 < task.m_DelvTaskTalk.windows.Length; num3++)
				{
					for (int num4 = 0; num4 < task.m_DelvTaskTalk.windows[num3].options.Length; num4++)
					{
						try
						{
							if (radioButton_SetNewValue.Checked)
							{
								task.m_DelvTaskTalk.windows[num3].options[num4].optiontext = text2;
								continue;
							}
							string optiontext = task.m_DelvTaskTalk.windows[num3].options[num4].optiontext;
							optiontext = optiontext.ToLower();
							if (optiontext.Contains(text))
							{
								task.m_DelvTaskTalk.windows[num3].options[num4].optiontext = task.m_DelvTaskTalk.windows[num3].options[num4].optiontext.Replace(text, text2);
								task.m_DelvTaskTalk.windows[num3].options[num4].optiontext = task.m_DelvTaskTalk.windows[num3].options[num4].optiontext.Replace(textBox_OldValue.Text, text2);
							}
						}
						catch
						{
						}
					}
				}
				for (int num5 = 0; num5 < task.m_UnqualifiedTaskTalk.windows.Length; num5++)
				{
					for (int num6 = 0; num6 < task.m_UnqualifiedTaskTalk.windows[num5].options.Length; num6++)
					{
						try
						{
							if (radioButton_SetNewValue.Checked)
							{
								task.m_UnqualifiedTaskTalk.windows[num5].options[num6].optiontext = text2;
								continue;
							}
							string optiontext2 = task.m_UnqualifiedTaskTalk.windows[num5].options[num6].optiontext;
							optiontext2 = optiontext2.ToLower();
							if (optiontext2.Contains(text))
							{
								task.m_UnqualifiedTaskTalk.windows[num5].options[num6].optiontext = task.m_UnqualifiedTaskTalk.windows[num5].options[num6].optiontext.Replace(text, text2);
								task.m_UnqualifiedTaskTalk.windows[num5].options[num6].optiontext = task.m_UnqualifiedTaskTalk.windows[num5].options[num6].optiontext.Replace(textBox_OldValue.Text, text2);
							}
						}
						catch
						{
						}
					}
				}
				for (int num7 = 0; num7 < task.m_DelvItemTalk.windows.Length; num7++)
				{
					for (int num8 = 0; num8 < task.m_DelvItemTalk.windows[num7].options.Length; num8++)
					{
						try
						{
							if (radioButton_SetNewValue.Checked)
							{
								task.m_DelvItemTalk.windows[num7].options[num8].optiontext = text2;
								continue;
							}
							string optiontext3 = task.m_DelvItemTalk.windows[num7].options[num8].optiontext;
							optiontext3 = optiontext3.ToLower();
							if (optiontext3.Contains(text))
							{
								task.m_DelvItemTalk.windows[num7].options[num8].optiontext = task.m_DelvItemTalk.windows[num7].options[num8].optiontext.Replace(text, text2);
								task.m_DelvItemTalk.windows[num7].options[num8].optiontext = task.m_DelvItemTalk.windows[num7].options[num8].optiontext.Replace(textBox_OldValue.Text, text2);
							}
						}
						catch
						{
						}
					}
				}
				for (int num9 = 0; num9 < task.m_ExeTalk.windows.Length; num9++)
				{
					for (int num10 = 0; num10 < task.m_ExeTalk.windows[num9].options.Length; num10++)
					{
						try
						{
							if (radioButton_SetNewValue.Checked)
							{
								task.m_ExeTalk.windows[num9].options[num10].optiontext = text2;
								continue;
							}
							string optiontext4 = task.m_ExeTalk.windows[num9].options[num10].optiontext;
							optiontext4 = optiontext4.ToLower();
							if (optiontext4.Contains(text))
							{
								task.m_ExeTalk.windows[num9].options[num10].optiontext = task.m_ExeTalk.windows[num9].options[num10].optiontext.Replace(text, text2);
								task.m_ExeTalk.windows[num9].options[num10].optiontext = task.m_ExeTalk.windows[num9].options[num10].optiontext.Replace(textBox_OldValue.Text, text2);
							}
						}
						catch
						{
						}
					}
				}
				for (int num11 = 0; num11 < task.m_AwardTalk.windows.Length; num11++)
				{
					for (int num12 = 0; num12 < task.m_AwardTalk.windows[num11].options.Length; num12++)
					{
						try
						{
							if (radioButton_SetNewValue.Checked)
							{
								task.m_AwardTalk.windows[num11].options[num12].optiontext = text2;
								continue;
							}
							string optiontext5 = task.m_AwardTalk.windows[num11].options[num12].optiontext;
							optiontext5 = optiontext5.ToLower();
							if (optiontext5.Contains(text))
							{
								task.m_AwardTalk.windows[num11].options[num12].optiontext = task.m_AwardTalk.windows[num11].options[num12].optiontext.Replace(text, text2);
								task.m_AwardTalk.windows[num11].options[num12].optiontext = task.m_AwardTalk.windows[num11].options[num12].optiontext.Replace(textBox_OldValue.Text, text2);
							}
						}
						catch
						{
						}
					}
				}
			}
		}
		for (int num13 = 0; num13 < task.pSub.Length; num13++)
		{
			Raplace(task.pSub[num13], node.Nodes[num13]);
		}
	}

	private void button_Cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void SetLocalization()
	{
		Dictionary<Control, int> dictionary = new Dictionary<Control, int>
		{
			{ radioButton_All, 6056 },
			{ radioButton_Marked, 6057 },
			{ radioButton_SetNewValue, 6058 },
			{ radioButton_ReplaceOldValue, 6059 },
			{ checkBox_m_szName, 6113 },
			{ checkBox_m_pszSignature, 6114 },
			{ checkBox_m_pTaskChar, 6115 },
			{ checkBox_PersonTaskChar, 6188 },
			{ checkBox_HistoryTaskChar, 6191 },
			{ checkBox_Dialog, 6189 },
			{ checkBox_TaskEventChar, 6116 },
			{ checkBox_m_pwstrDescript, 6117 },
			{ checkBox_m_pwstrOkText, 6118 },
			{ checkBox_m_pwstrNoText, 6119 },
			{ checkBox_m_pwstrTribute, 6120 },
			{ checkBox_talk_proc_talk_text, 6121 },
			{ checkBox_option_text, 6122 },
			{ label1, 6068 },
			{ label2, 6069 },
			{ button_Replace, 6070 },
			{ button_Cancel, 6002 }
		};
		foreach (KeyValuePair<Control, int> item in dictionary)
		{
			item.Key.Text = GlobalProgramData.TX(item.Value);
		}
		Text = GlobalProgramData.TX(6112);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.radioButton_All = new System.Windows.Forms.RadioButton();
		this.radioButton_Marked = new System.Windows.Forms.RadioButton();
		this.radioButton_SetNewValue = new System.Windows.Forms.RadioButton();
		this.radioButton_ReplaceOldValue = new System.Windows.Forms.RadioButton();
		this.checkBox_m_szName = new System.Windows.Forms.CheckBox();
		this.checkBox_m_pszSignature = new System.Windows.Forms.CheckBox();
		this.checkBox_m_pTaskChar = new System.Windows.Forms.CheckBox();
		this.checkBox_TaskEventChar = new System.Windows.Forms.CheckBox();
		this.checkBox_m_pwstrDescript = new System.Windows.Forms.CheckBox();
		this.checkBox_m_pwstrOkText = new System.Windows.Forms.CheckBox();
		this.checkBox_m_pwstrNoText = new System.Windows.Forms.CheckBox();
		this.checkBox_m_pwstrTribute = new System.Windows.Forms.CheckBox();
		this.checkBox_talk_proc_talk_text = new System.Windows.Forms.CheckBox();
		this.checkBox_option_text = new System.Windows.Forms.CheckBox();
		this.label1 = new System.Windows.Forms.Label();
		this.textBox_OldValue = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.textBox_NewValue = new System.Windows.Forms.TextBox();
		this.button_Replace = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.checkBox_PersonTaskChar = new System.Windows.Forms.CheckBox();
		this.checkBox_Dialog = new System.Windows.Forms.CheckBox();
		this.checkBox_HistoryTaskChar = new System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this.radioButton_All.AutoCheck = false;
		this.radioButton_All.AutoSize = true;
		this.radioButton_All.Location = new System.Drawing.Point(12, 10);
		this.radioButton_All.Name = "radioButton_All";
		this.radioButton_All.Size = new System.Drawing.Size(36, 17);
		this.radioButton_All.TabIndex = 0;
		this.radioButton_All.TabStop = true;
		this.radioButton_All.Text = "All";
		this.radioButton_All.UseVisualStyleBackColor = true;
		this.radioButton_All.Click += new System.EventHandler(radioButton_All_Click);
		this.radioButton_Marked.AutoCheck = false;
		this.radioButton_Marked.AutoSize = true;
		this.radioButton_Marked.Checked = true;
		this.radioButton_Marked.Location = new System.Drawing.Point(244, 10);
		this.radioButton_Marked.Name = "radioButton_Marked";
		this.radioButton_Marked.Size = new System.Drawing.Size(61, 17);
		this.radioButton_Marked.TabIndex = 1;
		this.radioButton_Marked.TabStop = true;
		this.radioButton_Marked.Text = "Marked";
		this.radioButton_Marked.UseVisualStyleBackColor = true;
		this.radioButton_Marked.Click += new System.EventHandler(radioButton_Marked_Click);
		this.radioButton_SetNewValue.AutoCheck = false;
		this.radioButton_SetNewValue.AutoSize = true;
		this.radioButton_SetNewValue.Checked = true;
		this.radioButton_SetNewValue.Location = new System.Drawing.Point(12, 33);
		this.radioButton_SetNewValue.Name = "radioButton_SetNewValue";
		this.radioButton_SetNewValue.Size = new System.Drawing.Size(96, 17);
		this.radioButton_SetNewValue.TabIndex = 2;
		this.radioButton_SetNewValue.TabStop = true;
		this.radioButton_SetNewValue.Text = "Set New Value";
		this.radioButton_SetNewValue.UseVisualStyleBackColor = true;
		this.radioButton_SetNewValue.Click += new System.EventHandler(radioButton_SetNewValue_Click);
		this.radioButton_ReplaceOldValue.AutoCheck = false;
		this.radioButton_ReplaceOldValue.AutoSize = true;
		this.radioButton_ReplaceOldValue.Location = new System.Drawing.Point(244, 33);
		this.radioButton_ReplaceOldValue.Name = "radioButton_ReplaceOldValue";
		this.radioButton_ReplaceOldValue.Size = new System.Drawing.Size(114, 17);
		this.radioButton_ReplaceOldValue.TabIndex = 3;
		this.radioButton_ReplaceOldValue.Text = "Replace Old Value";
		this.radioButton_ReplaceOldValue.UseVisualStyleBackColor = true;
		this.radioButton_ReplaceOldValue.Click += new System.EventHandler(radioButton_ReplaceOldValue_Click);
		this.checkBox_m_szName.AutoSize = true;
		this.checkBox_m_szName.Location = new System.Drawing.Point(12, 56);
		this.checkBox_m_szName.Name = "checkBox_m_szName";
		this.checkBox_m_szName.Size = new System.Drawing.Size(54, 17);
		this.checkBox_m_szName.TabIndex = 4;
		this.checkBox_m_szName.Text = "Name";
		this.checkBox_m_szName.UseVisualStyleBackColor = true;
		this.checkBox_m_pszSignature.AutoSize = true;
		this.checkBox_m_pszSignature.Location = new System.Drawing.Point(244, 56);
		this.checkBox_m_pszSignature.Name = "checkBox_m_pszSignature";
		this.checkBox_m_pszSignature.Size = new System.Drawing.Size(71, 17);
		this.checkBox_m_pszSignature.TabIndex = 5;
		this.checkBox_m_pszSignature.Text = "Signature";
		this.checkBox_m_pszSignature.UseVisualStyleBackColor = true;
		this.checkBox_m_pTaskChar.AutoSize = true;
		this.checkBox_m_pTaskChar.Location = new System.Drawing.Point(12, 79);
		this.checkBox_m_pTaskChar.Name = "checkBox_m_pTaskChar";
		this.checkBox_m_pTaskChar.Size = new System.Drawing.Size(75, 17);
		this.checkBox_m_pTaskChar.TabIndex = 6;
		this.checkBox_m_pTaskChar.Text = "Task Char";
		this.checkBox_m_pTaskChar.UseVisualStyleBackColor = true;
		this.checkBox_TaskEventChar.AutoSize = true;
		this.checkBox_TaskEventChar.Location = new System.Drawing.Point(12, 125);
		this.checkBox_TaskEventChar.Name = "checkBox_TaskEventChar";
		this.checkBox_TaskEventChar.Size = new System.Drawing.Size(106, 17);
		this.checkBox_TaskEventChar.TabIndex = 10;
		this.checkBox_TaskEventChar.Text = "Task Event Char";
		this.checkBox_TaskEventChar.UseVisualStyleBackColor = true;
		this.checkBox_m_pwstrDescript.AutoSize = true;
		this.checkBox_m_pwstrDescript.Location = new System.Drawing.Point(244, 125);
		this.checkBox_m_pwstrDescript.Name = "checkBox_m_pwstrDescript";
		this.checkBox_m_pwstrDescript.Size = new System.Drawing.Size(65, 17);
		this.checkBox_m_pwstrDescript.TabIndex = 11;
		this.checkBox_m_pwstrDescript.Text = "Descript";
		this.checkBox_m_pwstrDescript.UseVisualStyleBackColor = true;
		this.checkBox_m_pwstrOkText.AutoSize = true;
		this.checkBox_m_pwstrOkText.Location = new System.Drawing.Point(12, 148);
		this.checkBox_m_pwstrOkText.Name = "checkBox_m_pwstrOkText";
		this.checkBox_m_pwstrOkText.Size = new System.Drawing.Size(64, 17);
		this.checkBox_m_pwstrOkText.TabIndex = 12;
		this.checkBox_m_pwstrOkText.Text = "Ok Text";
		this.checkBox_m_pwstrOkText.UseVisualStyleBackColor = true;
		this.checkBox_m_pwstrNoText.AutoSize = true;
		this.checkBox_m_pwstrNoText.Location = new System.Drawing.Point(244, 148);
		this.checkBox_m_pwstrNoText.Name = "checkBox_m_pwstrNoText";
		this.checkBox_m_pwstrNoText.Size = new System.Drawing.Size(64, 17);
		this.checkBox_m_pwstrNoText.TabIndex = 13;
		this.checkBox_m_pwstrNoText.Text = "No Text";
		this.checkBox_m_pwstrNoText.UseVisualStyleBackColor = true;
		this.checkBox_m_pwstrTribute.AutoSize = true;
		this.checkBox_m_pwstrTribute.Location = new System.Drawing.Point(12, 171);
		this.checkBox_m_pwstrTribute.Name = "checkBox_m_pwstrTribute";
		this.checkBox_m_pwstrTribute.Size = new System.Drawing.Size(59, 17);
		this.checkBox_m_pwstrTribute.TabIndex = 14;
		this.checkBox_m_pwstrTribute.Text = "Tribute";
		this.checkBox_m_pwstrTribute.UseVisualStyleBackColor = true;
		this.checkBox_talk_proc_talk_text.AutoSize = true;
		this.checkBox_talk_proc_talk_text.Location = new System.Drawing.Point(244, 171);
		this.checkBox_talk_proc_talk_text.Name = "checkBox_talk_proc_talk_text";
		this.checkBox_talk_proc_talk_text.Size = new System.Drawing.Size(71, 17);
		this.checkBox_talk_proc_talk_text.TabIndex = 15;
		this.checkBox_talk_proc_talk_text.Text = "Talk Text";
		this.checkBox_talk_proc_talk_text.UseVisualStyleBackColor = true;
		this.checkBox_option_text.AutoSize = true;
		this.checkBox_option_text.Location = new System.Drawing.Point(12, 194);
		this.checkBox_option_text.Name = "checkBox_option_text";
		this.checkBox_option_text.Size = new System.Drawing.Size(47, 17);
		this.checkBox_option_text.TabIndex = 16;
		this.checkBox_option_text.Text = "Text";
		this.checkBox_option_text.UseVisualStyleBackColor = true;
		this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(9, 224);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(56, 13);
		this.label1.TabIndex = 17;
		this.label1.Text = "Old Value:";
		this.textBox_OldValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_OldValue.Location = new System.Drawing.Point(112, 220);
		this.textBox_OldValue.Multiline = true;
		this.textBox_OldValue.Name = "textBox_OldValue";
		this.textBox_OldValue.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.textBox_OldValue.Size = new System.Drawing.Size(350, 46);
		this.textBox_OldValue.TabIndex = 18;
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(9, 276);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(62, 13);
		this.label2.TabIndex = 19;
		this.label2.Text = "New Value:";
		this.textBox_NewValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_NewValue.Location = new System.Drawing.Point(112, 272);
		this.textBox_NewValue.Multiline = true;
		this.textBox_NewValue.Name = "textBox_NewValue";
		this.textBox_NewValue.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.textBox_NewValue.Size = new System.Drawing.Size(350, 46);
		this.textBox_NewValue.TabIndex = 20;
		this.button_Replace.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Replace.Location = new System.Drawing.Point(11, 324);
		this.button_Replace.Name = "button_Replace";
		this.button_Replace.Size = new System.Drawing.Size(219, 23);
		this.button_Replace.TabIndex = 21;
		this.button_Replace.Text = "Replace";
		this.button_Replace.UseVisualStyleBackColor = true;
		this.button_Replace.Click += new System.EventHandler(button_Replace_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Cancel.Location = new System.Drawing.Point(244, 324);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(219, 23);
		this.button_Cancel.TabIndex = 22;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.checkBox_PersonTaskChar.AutoSize = true;
		this.checkBox_PersonTaskChar.Location = new System.Drawing.Point(244, 79);
		this.checkBox_PersonTaskChar.Name = "checkBox_PersonTaskChar";
		this.checkBox_PersonTaskChar.Size = new System.Drawing.Size(111, 17);
		this.checkBox_PersonTaskChar.TabIndex = 7;
		this.checkBox_PersonTaskChar.Text = "Person Task Char";
		this.checkBox_PersonTaskChar.UseVisualStyleBackColor = true;
		this.checkBox_Dialog.AutoSize = true;
		this.checkBox_Dialog.Location = new System.Drawing.Point(244, 102);
		this.checkBox_Dialog.Name = "checkBox_Dialog";
		this.checkBox_Dialog.Size = new System.Drawing.Size(56, 17);
		this.checkBox_Dialog.TabIndex = 9;
		this.checkBox_Dialog.Text = "Dialog";
		this.checkBox_Dialog.UseVisualStyleBackColor = true;
		this.checkBox_HistoryTaskChar.AutoSize = true;
		this.checkBox_HistoryTaskChar.Location = new System.Drawing.Point(12, 102);
		this.checkBox_HistoryTaskChar.Name = "checkBox_HistoryTaskChar";
		this.checkBox_HistoryTaskChar.Size = new System.Drawing.Size(110, 17);
		this.checkBox_HistoryTaskChar.TabIndex = 8;
		this.checkBox_HistoryTaskChar.Text = "History Task Char";
		this.checkBox_HistoryTaskChar.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(474, 358);
		base.Controls.Add(this.checkBox_HistoryTaskChar);
		base.Controls.Add(this.checkBox_Dialog);
		base.Controls.Add(this.checkBox_PersonTaskChar);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Replace);
		base.Controls.Add(this.textBox_NewValue);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.textBox_OldValue);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.checkBox_option_text);
		base.Controls.Add(this.checkBox_talk_proc_talk_text);
		base.Controls.Add(this.radioButton_ReplaceOldValue);
		base.Controls.Add(this.checkBox_m_pwstrTribute);
		base.Controls.Add(this.radioButton_SetNewValue);
		base.Controls.Add(this.checkBox_m_pwstrNoText);
		base.Controls.Add(this.radioButton_Marked);
		base.Controls.Add(this.checkBox_m_pwstrOkText);
		base.Controls.Add(this.radioButton_All);
		base.Controls.Add(this.checkBox_m_pwstrDescript);
		base.Controls.Add(this.checkBox_m_szName);
		base.Controls.Add(this.checkBox_TaskEventChar);
		base.Controls.Add(this.checkBox_m_pszSignature);
		base.Controls.Add(this.checkBox_m_pTaskChar);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(490, 397);
		this.MinimumSize = new System.Drawing.Size(490, 397);
		base.Name = "ReplaceTextWindow";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "ReplaceTextWindow";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
