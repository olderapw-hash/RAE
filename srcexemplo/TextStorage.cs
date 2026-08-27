using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using RSGlobal;

public class TextStorage
{
	public static TextStorage TEXTS;

	public LANGUAGES Languages;

	public LANG_INFO Lang;

	public int LangIndex;

	public IDictionary<int, string[][]> Texts;

	public IDictionary<string, FormTexts> Forms;

	public Dictionary<string, string> Properties;

	public ToolTip toolTip;

	public string LastErrorText;

	public bool DontShowExceptions = false;

	public static HashSet<int> SkipMessages = new HashSet<int>(new int[15]
	{
		255, 256, 590, 591, 592, 599, 601, 602, 603, 604,
		606, 607, 608, 609, 610
	});

	public static HashSet<int> ShowedMessages = new HashSet<int>();

	public HashSet<string> SavedControls;

	public bool bSaveOnlyTranslated = false;

	public TextStorage(int LangIndex)
	{
		Languages = new LANGUAGES();
		Texts = new Dictionary<int, string[][]>();
		SetLanguage(LangIndex);
		string text = "\\Lang\\Strings.csv";
		string text2 = Application.StartupPath + text;
		if (File.Exists(text2))
		{
			LoadTextsFromCSV(File.OpenText(text2), bCheckExistence: false, bCheckLangCount: false, text2);
			GC.KeepAlive(this);
		}
		else
		{
			LastErrorText = text2;
		}
		string text3 = "\\UserData\\Lang\\Strings.csv";
		string text4 = Application.StartupPath + text3;
		if (File.Exists(text4))
		{
			LoadTextsFromCSV(File.OpenText(text4), bCheckExistence: true, bCheckLangCount: false, text4);
			GC.KeepAlive(this);
		}
		Forms = new Dictionary<string, FormTexts>();
	}

	public int SafeLangIndex(int str_id, int LangIndex)
	{
		if (Texts == null || !Texts.TryGetValue(str_id, out var value) || value == null || value.Length == 0)
		{
			return 0;
		}
		if (LangIndex >= 0 && LangIndex < value.Length)
		{
			GC.KeepAlive(this);
			return LangIndex;
		}
		return ((value.Length > 1) ? 1 : 0);
	}

	public void LoadProperties(string FileName)
	{
		if (!File.Exists(FileName))
		{
			Properties = new Dictionary<string, string>();
			return;
		}
		StreamReader streamReader = File.OpenText(FileName);
		string s = streamReader.ReadLine();
		int capacity = (global::RSGlobal.RSGlobal.IsUIntFast(s) ? global::RSGlobal.RSGlobal.UIntParseFast(s) : 0);
		Properties = new Dictionary<string, string>(capacity);
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				if (!string.IsNullOrWhiteSpace(text) && text[0] != '#')
				{
					string[] array = text.Split(';');
					string key = array[0];
					int langIndex = LangIndex;
					string value = ((langIndex >= (nint)array.LongLength - 1) ? array[2] : array[langIndex + 1]);
					Properties.Add(key, value);
				}
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		streamReader.Close();
		GC.KeepAlive(this);
	}

	public void LoadTexts(string FileName, [MarshalAs(UnmanagedType.U1)] bool bCheckExistence, [MarshalAs(UnmanagedType.U1)] bool bCheckLangCount)
	{
		LoadTextsFromCSV(File.OpenText(FileName), bCheckExistence, bCheckLangCount, FileName);
		GC.KeepAlive(this);
	}

	public void LoadTextsFromCSV(StreamReader sr, [MarshalAs(UnmanagedType.U1)] bool bCheckExistence, [MarshalAs(UnmanagedType.U1)] bool bCheckLangCount, string FileCaption)
	{
		int num = 1;
		int num2 = 0;
		int num3 = -1;
		int num4 = 0;
		string text = sr.ReadLine();
		if (text != null)
		{
			do
			{
				if (string.IsNullOrWhiteSpace(text) || text[0] == '#')
				{
					goto IL_01e7;
				}
				if (global::RSGlobal.RSGlobal.IsUIntFast(text))
				{
					if (bCheckLangCount && num3 > -1 && (nint)Texts[num3].LongLength < Languages.Count && Texts.ContainsKey(91))
					{
						ShowMessage(91, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, FileCaption, num3, num, text);
					}
					num3 = global::RSGlobal.RSGlobal.UIntParseFast(text);
					num2 = num;
					if (!bCheckExistence || !Texts.ContainsKey(num3))
					{
						Texts.Add(num3, new string[2][]);
						goto IL_01e7;
					}
					num++;
				}
				else
				{
					int num5 = num - num2 - 1;
					if (!string.IsNullOrEmpty(text))
					{
						string[][] array = Texts[num3];
						if ((nint)array.LongLength < num5 + 1)
						{
							Array.Resize(ref array, num5 + 1);
						}
						char[] separator = new char[1] { ';' };
						array[num5] = text.Split(separator);
						Texts[num3] = array;
						int num6 = array[num5].Length;
						if (num5 == 0)
						{
							num4 = num6;
						}
						else if (num4 != num6 && Texts.ContainsKey(90))
						{
							ShowMessage(90, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, FileCaption, num3, num, text);
						}
						goto IL_01e7;
					}
				}
				goto IL_01ee;
				IL_01e7:
				num++;
				goto IL_01ee;
				IL_01ee:
				text = sr.ReadLine();
			}
			while (text != null);
		}
		sr.Close();
		GC.KeepAlive(this);
	}

	public FormTexts LoadFormTexts(string FormName)
	{
		string text = ".csv";
		string text2 = "\\UserData\\Lang\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text2, FormName), text);
		if (!File.Exists(path))
		{
			string text3 = ".csv";
			string text4 = "\\Lang\\";
			path = string.Concat(string.Concat(Application.StartupPath + text4, FormName), text3);
		}
		if (!File.Exists(path))
		{
			GC.KeepAlive(this);
			return null;
		}
		FormTexts formTexts = new FormTexts(FormName);
		StreamReader streamReader = File.OpenText(path);
		string text5 = streamReader.ReadLine();
		if (text5 != null)
		{
			do
			{
				if (!string.IsNullOrWhiteSpace(text5) && text5[0] != '/' && text5[0] != '#')
				{
					if (text5.Contains("\\n"))
					{
						text5 = text5.Replace("\\n", "\r\n");
					}
					string[] array = text5.Split(';');
					string text6 = array[0];
					string[] array2 = new string[(nint)array.LongLength - 1];
					int num = array2.Length;
					if (num > 0)
					{
						Array.Copy(array, 1, array2, 0, num);
					}
					if (formTexts.Controls.ContainsKey(text6))
					{
						global::RSGlobal.RSGlobal.msgbox("Уже добавлен: " + text6);
					}
					else
					{
						formTexts.Controls.Add(text6, array2);
					}
				}
				text5 = streamReader.ReadLine();
			}
			while (text5 != null);
		}
		streamReader.Close();
		string text7 = "_ToolTips.csv";
		string text8 = "\\UserData\\Lang\\";
		string path2 = string.Concat(string.Concat(Application.StartupPath + text8, FormName), text7);
		if (!File.Exists(path2))
		{
			string text9 = "_ToolTips.csv";
			string text10 = "\\Lang\\";
			path2 = string.Concat(string.Concat(Application.StartupPath + text10, FormName), text9);
		}
		if (File.Exists(path2))
		{
			streamReader = File.OpenText(path2);
			string text11 = streamReader.ReadLine();
			if (text11 != null)
			{
				do
				{
					if (!string.IsNullOrWhiteSpace(text11) && text11[0] != '/' && text11[0] != '#')
					{
						if (text11.Contains("\\n"))
						{
							text11 = text11.Replace("\\n", "\r\n");
						}
						string[] array3 = text11.Split(';');
						string key = array3[0];
						string[] array4 = new string[(nint)array3.LongLength - 1];
						int num2 = array4.Length;
						if (num2 > 0)
						{
							Array.Copy(array3, 1, array4, 0, num2);
						}
						formTexts.ToolTips.Add(key, array4);
					}
					text11 = streamReader.ReadLine();
				}
				while (text11 != null);
			}
			streamReader.Close();
		}
		GC.KeepAlive(this);
		return formTexts;
	}

	public int GetNumberOfIndices(int str_id)
	{
		if (Texts == null || !Texts.TryGetValue(str_id, out var value) || value == null || value.Length == 0)
		{
			GC.KeepAlive(this);
			return 0;
		}
		int num = SafeLangIndex(str_id, LangIndex);
		if (num < 0 || num >= value.Length || value[num] == null)
		{
			return 0;
		}
		return value[num].Length;
	}

	public string GetText(int str_id, int index, params object[] vars)
	{
		return _GetText(str_id, index, vars);
	}

	public string GetText(int str_id, string vardata)
	{
		return _GetText(str_id, 0, new object[1] { vardata });
	}

	public string GetText(int str_id, int index)
	{
		return _GetText(str_id, index, null);
	}

	public string GetText(int str_id)
	{
		return _GetText(str_id, 0, null);
	}

	public string _GetText(int str_id, int index, object[] vars)
	{
		if (str_id > 10000 && index == 0)
		{
			int num = str_id;
			str_id /= 10;
			index = num - str_id * 10;
		}
		if (Texts == null || !Texts.TryGetValue(str_id, out var value) || value == null || value.Length == 0)
		{
			GC.KeepAlive(this);
			return null;
		}
		int num2 = SafeLangIndex(str_id, LangIndex);
		if (num2 < 0 || num2 >= value.Length || value[num2] == null || index < 0 || index >= value[num2].Length)
		{
			GC.KeepAlive(this);
			return null;
		}
		string text = value[num2][index];
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = text.Replace("\\n", "\r\n");
			if (vars != null)
			{
				int num3 = vars.Length;
				if (num3 > 0 && vars[0] != null)
				{
					int num4 = 0;
					if (0 < num3)
					{
						do
						{
							int num5 = num4 + 1;
							object obj = vars[num4];
							string text2 = "$";
							text = text.Replace(text2 + num5, obj.ToString());
							num4++;
						}
						while (num4 < (nint)vars.LongLength);
					}
				}
			}
			if (text.Contains("$1"))
			{
				text = Regex.Replace(text, "\\$\\d+", "");
			}
		}
		GC.KeepAlive(this);
		return text;
	}

	public string[] GetTexts(int str_id)
	{
		if (Texts == null || !Texts.TryGetValue(str_id, out var value) || value == null || value.Length == 0)
		{
			GC.KeepAlive(this);
			return null;
		}
		string[][] array = value;
		GC.KeepAlive(this);
		int num = SafeLangIndex(str_id, LangIndex);
		if (num < 0 || num >= array.Length)
		{
			return null;
		}
		return array[num];
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsTitleExist(int id)
	{
		return GetNumberOfIndices(id) > 1;
	}

	public DialogResult ShowInfoMessage(int id, params object[] vars)
	{
		return ShowMessage(id, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
	}

	public DialogResult ShowInfoMessage(int id)
	{
		return ShowMessage(id, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
	}

	public DialogResult ShowErrorMessage(int id, params object[] vars)
	{
		return ShowMessage(id, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
	}

	public DialogResult ShowErrorMessage(int id)
	{
		return ShowMessage(id, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, "");
	}

	public DialogResult ShowQuestionMessage(int id, params object[] vars)
	{
		return ShowMessage(id, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars);
	}

	public DialogResult ShowQuestionMessage(int id)
	{
		return ShowMessage(id, MessageBoxButtons.YesNo, MessageBoxIcon.Question, "");
	}

	public DialogResult ShowYesNoCancelMessage(int id, params object[] vars)
	{
		return ShowMessage(id, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, vars);
	}

	public DialogResult ShowRetryCancelMessage(int id, params object[] vars)
	{
		return ShowMessage(id, MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation, vars);
	}

	public DialogResult ShowRetryCancelMessage(int id)
	{
		return ShowMessage(id, MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation, null);
	}

	public DialogResult ShowMessage(int id, MessageBoxButtons buttons, MessageBoxIcon icon, params object[] vars)
	{
		if (SkipMessages.Contains(id) && ShowedMessages.Contains(id))
		{
			GC.KeepAlive(this);
			return DialogResult.OK;
		}
		string text = _GetText(id, 0, vars);
		if (text == null)
		{
			return DialogResult.None;
		}
		string text2 = ((GetNumberOfIndices(id) <= 1) ? (icon switch
		{
			MessageBoxIcon.Asterisk => _GetText(0, 0, null), 
			MessageBoxIcon.Exclamation => _GetText(0, 1, null), 
			MessageBoxIcon.Question => _GetText(0, 2, null), 
			_ => "Rody's Angelica Editor", 
		}) : _GetText(id, 1, null));
		string caption = text2;
		text = text.Trim();
		if (icon == MessageBoxIcon.Exclamation)
		{
			if (id != 5)
			{
				text += $"\r\n[id: {id}]";
			}
			LastErrorText = text;
			if (DontShowExceptions)
			{
				return DialogResult.OK;
			}
		}
		if (!ShowedMessages.Contains(id))
		{
			ShowedMessages.Add(id);
		}
		DialogResult result = MessageBox.Show(text, caption, buttons, icon);
		GC.KeepAlive(this);
		return result;
	}

	public DialogResult ShowMessage(int id, MessageBoxButtons buttons, MessageBoxIcon icon)
	{
		return ShowMessage(id, buttons, icon, null);
	}

	public void ShowLastError()
	{
		if (!string.IsNullOrEmpty(LastErrorText))
		{
			string caption = _GetText(0, 1, null);
			MessageBox.Show(LastErrorText, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		LastErrorText = null;
	}

	public void SaveFormTextsToFile(Form form, ToolTip toolTip, [MarshalAs(UnmanagedType.U1)] bool bSaveOnlyTranslated)
	{
		this.toolTip = toolTip;
		this.bSaveOnlyTranslated = bSaveOnlyTranslated;
		string text = "\\Lang\\Gen\\";
		string text2 = Application.StartupPath + text;
		string text3 = ".csv";
		string path = string.Concat(text2 + form.Name, text3);
		string text4 = "_ToolTips.csv";
		string path2 = string.Concat(text2 + form.Name, text4);
		StreamWriter streamWriter = new StreamWriter(path, append: false, Encoding.UTF8);
		StreamWriter streamWriter2 = new StreamWriter(path2, append: false, Encoding.UTF8);
		FormTexts formTexts = LoadFormTexts(form.Name);
		if (bSaveOnlyTranslated)
		{
			foreach (KeyValuePair<string, string[]> control2 in formTexts.Controls)
			{
				ValueType valueType = control2;
				string[] value = ((KeyValuePair<string, string[]>)(object)valueType).Value;
				int num = value.Length;
				if (num > 0)
				{
					if (num >= 2)
					{
						value[1] = global::RSGlobal.RSGlobal.ToTitleCase(value[1]);
					}
					string separator = ";";
					string text5 = ";";
					streamWriter.WriteLine(string.Concat(((KeyValuePair<string, string[]>)(object)valueType).Key + text5, string.Join(separator, value)));
				}
				else
				{
					streamWriter.WriteLine(((KeyValuePair<string, string[]>)(object)valueType).Key);
				}
			}
		}
		else
		{
			SavedControls = new HashSet<string>();
			WriteControlText(formTexts, streamWriter, form.Name, form.Text);
			if (form.MainMenuStrip != null)
			{
				SaveContextMenuText(formTexts, form.MainMenuStrip, streamWriter, streamWriter2);
			}
			foreach (Control control3 in form.Controls)
			{
				SaveControlText(formTexts, control3, streamWriter, streamWriter2);
			}
		}
		streamWriter.Close();
		streamWriter2.Close();
		GC.KeepAlive(this);
	}

	public void SaveFormTextsToFile(Form form, ToolTip toolTip)
	{
		SaveFormTextsToFile(form, toolTip, bSaveOnlyTranslated: false);
	}

	public void WriteControlText(FormTexts ft, StreamWriter sw_controls, string Name, string ruText)
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			GC.KeepAlive(this);
			return;
		}
		if (SavedControls.Contains(Name))
		{
			GC.KeepAlive(this);
			return;
		}
		if (ft != null && ft.Controls.ContainsKey(Name))
		{
			string[] array = ft.Controls[Name];
			int num = array.Length;
			if (num > 0)
			{
				if (num >= 2)
				{
					array[1] = global::RSGlobal.RSGlobal.ToTitleCase(array[1]);
				}
				string separator = ";";
				string text = ";";
				sw_controls.WriteLine(string.Concat(Name + text, string.Join(separator, array)));
			}
			else
			{
				sw_controls.WriteLine(Name);
			}
		}
		else if (!bSaveOnlyTranslated && !string.IsNullOrWhiteSpace(ruText) && ruText.Length > 2 && !global::RSGlobal.RSGlobal.IsNumber(ruText) && !Name.StartsWith("lbs") && Name != ruText)
		{
			string text2 = ParseControlName(Name);
			sw_controls.WriteLine(string.Concat(str1: (text2 == null) ? "" : (";" + text2), str0: string.Concat(Name + ";", ruText)));
		}
		SavedControls.Add(Name);
		GC.KeepAlive(this);
	}

	public void SaveControlText(FormTexts ft, Control control, StreamWriter sw_controls, StreamWriter sw_tooltips)
	{
		string text = control.GetType().ToString();
		int num;
		switch (text)
		{
		default:
			num = 1;
			break;
		case "System.Windows.Forms.WebBrowser":
		case "System.Windows.Forms.TextBox":
		case "System.Windows.Forms.NumericUpDown":
		case "RSGlobal.NumericUpDownEx":
		case "System.Windows.Forms.MenuStrip":
			num = 0;
			break;
		}
		bool flag = (byte)num != 0;
		if (flag)
		{
			WriteControlText(ft, sw_controls, control.Name, control.Text);
			if (ft == null && control.Name != null)
			{
				ToolTip toolTip = this.toolTip;
				if (toolTip != null && toolTip.GetToolTip(control).Length > 2)
				{
					string newValue = "\\n";
					string oldValue = "\r\n";
					ToolTip toolTip2 = this.toolTip;
					string text2 = ";";
					sw_tooltips.WriteLine(string.Concat(control.Name + text2, toolTip2.GetToolTip(control).Replace(oldValue, newValue)));
				}
			}
		}
		if (control.ContextMenuStrip != null)
		{
			SaveContextMenuText(ft, control.ContextMenuStrip, sw_controls, sw_tooltips);
		}
		if (!flag)
		{
			GC.KeepAlive(this);
			return;
		}
		if (control.Controls.Count > 0)
		{
			foreach (Control control2 in control.Controls)
			{
				SaveControlText(ft, control2, sw_controls, sw_tooltips);
			}
		}
		if (text.Contains("Strip"))
		{
			SaveContextMenuText(ft, (ToolStrip)control, sw_controls, sw_tooltips);
		}
		else
		{
			switch (text)
			{
			case "System.Windows.Forms.ListView":
			case "RSGlobal.ListViewEx":
				foreach (ColumnHeader column in ((ListView)control).Columns)
				{
					if (column.Tag != null)
					{
						WriteControlText(ft, sw_controls, column.Tag.ToString(), column.Text);
					}
				}
				break;
			case "System.Windows.Forms.DataGridView":
			case "RSGlobal.DataGridViewEx":
				foreach (DataGridViewColumn column2 in ((DataGridView)control).Columns)
				{
					WriteControlText(ft, sw_controls, column2.Name, column2.HeaderText);
				}
				break;
			}
		}
		GC.KeepAlive(this);
	}

	public void SaveContextMenuText(FormTexts ft, ToolStripItem item, StreamWriter sw_controls, StreamWriter sw_tooltips)
	{
		string text = item.GetType().ToString();
		if (text == "System.Windows.Forms.ToolStripSeparator")
		{
			GC.KeepAlive(this);
			return;
		}
		WriteControlText(ft, sw_controls, item.Name, item.Text);
		ToolStripItemCollection toolStripItemCollection = null;
		switch (text)
		{
		case "System.Windows.Forms.ToolStripMenuItem":
			toolStripItemCollection = ((ToolStripMenuItem)item).DropDownItems;
			break;
		case "System.Windows.Forms.ToolStripDropDownButton":
			toolStripItemCollection = ((ToolStripDropDownButton)item).DropDownItems;
			break;
		case "System.Windows.Forms.ToolStripSplitButton":
			toolStripItemCollection = ((ToolStripSplitButton)item).DropDownItems;
			break;
		}
		if (toolStripItemCollection != null && toolStripItemCollection.Count != 0)
		{
			foreach (ToolStripItem item2 in toolStripItemCollection)
			{
				SaveContextMenuText(ft, item2, sw_controls, sw_tooltips);
			}
		}
		GC.KeepAlive(this);
	}

	public void SaveContextMenuText(FormTexts ft, ToolStrip menustrip, StreamWriter sw_controls, StreamWriter sw_tooltips)
	{
		foreach (ToolStripItem item in menustrip.Items)
		{
			SaveContextMenuText(ft, item, sw_controls, sw_tooltips);
		}
		GC.KeepAlive(this);
	}

	public void SetFormLanguage(Form form, ToolTip toolTip)
	{
		this.toolTip = toolTip;
		FormTexts formTexts = LoadFormTexts(form.Name);
		foreach (Control control in form.Controls)
		{
			SetControlText(formTexts, control);
		}
		if (formTexts != null && formTexts.Controls.ContainsKey(form.Name))
		{
			string[] array = formTexts.Controls[form.Name];
			int langIndex = LangIndex;
			int num = langIndex;
			num = ((langIndex < (nint)array.LongLength) ? num : 0);
			form.Text = array[num];
		}
		if (form.ContextMenuStrip != null)
		{
			SetContextMenuText(formTexts, form.ContextMenuStrip);
		}
		GC.KeepAlive(this);
	}

	public void SetFormLanguage(Form form)
	{
		SetFormLanguage(form, null);
	}

	public void SetControlText(FormTexts ft, Control control)
	{
		string text = control.GetType().ToString();
		if (toolTip != null && ft != null && ft.ToolTips != null && ft.ToolTips.ContainsKey(control.Name))
		{
			string[] array = ft.ToolTips[control.Name];
			int langIndex = LangIndex;
			if ((nint)array.LongLength - 1 >= langIndex)
			{
				toolTip.SetToolTip(control, array[langIndex]);
			}
		}
		if (control.ContextMenuStrip != null)
		{
			SetContextMenuText(ft, control.ContextMenuStrip);
		}
		switch (text)
		{
		case "System.Windows.Forms.ComboBox":
			if (ft != null && ft.Controls.ContainsKey(control.Name))
			{
				int str_id = Convert.ToInt32(ft.Controls[control.Name][0]);
				SetComboBoxTexts((ComboBox)control, str_id);
			}
			return;
		case "System.Windows.Forms.WebBrowser":
		case "System.Windows.Forms.DateTimePicker":
			GC.KeepAlive(this);
			return;
		}
		if (control.Text != null)
		{
			string elementText = GetElementText(ft, control.Name, control.Text);
			if (elementText != null)
			{
				control.Text = elementText;
			}
		}
		if (control.Controls.Count != 0)
		{
			foreach (Control control2 in control.Controls)
			{
				SetControlText(ft, control2);
			}
		}
		if (text.Contains("Strip") && !text.Contains("ProgressBar"))
		{
			ToolStripItemCollection items = ((ToolStrip)control).Items;
			if (items.Count != 0)
			{
				foreach (ToolStripItem item in items)
				{
					SetToolStripText(ft, item);
				}
			}
		}
		else
		{
			switch (text)
			{
			case "System.Windows.Forms.ListView":
			case "RSGlobal.ListViewEx":
				foreach (ColumnHeader column in ((ListView)control).Columns)
				{
					if (column.Tag != null)
					{
						column.Text = GetElementText(ft, column.Tag.ToString(), column.Text);
					}
				}
				break;
			case "System.Windows.Forms.DataGridView":
			case "RSGlobal.DataGridViewEx":
				foreach (DataGridViewColumn column2 in ((DataGridView)control).Columns)
				{
					column2.HeaderText = GetElementText(ft, column2.Name, column2.HeaderText);
				}
				break;
			}
		}
		GC.KeepAlive(this);
	}

	public string GetElementText(FormTexts ft, string ElementName, string OldText)
	{
		switch (ElementName)
		{
		default:
		{
			string result = OldText;
			if (ft != null && ft.Controls.ContainsKey(ElementName))
			{
				string[] array = ft.Controls[ElementName];
				int langIndex = LangIndex;
				int num = array.Length;
				langIndex = ((langIndex >= num) ? 1 : langIndex);
				if (langIndex < num && array[langIndex] != "")
				{
					result = array[langIndex];
				}
			}
			GC.KeepAlive(this);
			return result;
		}
		case "btnSkype":
		case "mbSkype":
		case "mbQQSupport":
		case "btnQQ":
			GC.KeepAlive(this);
			return null;
		}
	}

	public void SetContextMenuText(FormTexts ft, ContextMenuStrip menustrip)
	{
		foreach (ToolStripItem item in menustrip.Items)
		{
			SetToolStripText(ft, item);
		}
		GC.KeepAlive(this);
	}

	public void SetToolStripText(FormTexts ft, ToolStripItem item)
	{
		string text = item.GetType().ToString();
		if (text == "System.Windows.Forms.ToolStripSeparator")
		{
			GC.KeepAlive(this);
			return;
		}
		string elementText = GetElementText(ft, item.Name, item.Text);
		if (elementText != null)
		{
			item.Text = elementText;
		}
		if (ft != null && ft.ToolTips != null && ft.ToolTips.ContainsKey(item.Name))
		{
			string[] array = ft.ToolTips[item.Name];
			int langIndex = LangIndex;
			if ((nint)array.LongLength - 1 >= langIndex)
			{
				item.ToolTipText = array[langIndex];
			}
			else
			{
				item.ToolTipText = item.Text;
			}
		}
		else
		{
			item.ToolTipText = item.Text;
		}
		if (text == "System.Windows.Forms.ToolStripComboBox" && ft != null && ft.Controls.ContainsKey(item.Name))
		{
			int str_id = Convert.ToInt32(ft.Controls[item.Name][0]);
			SetComboBoxTexts((ToolStripComboBox)item, str_id);
		}
		ToolStripItemCollection toolStripItemCollection = null;
		switch (text)
		{
		case "System.Windows.Forms.ToolStripMenuItem":
			toolStripItemCollection = ((ToolStripMenuItem)item).DropDownItems;
			break;
		case "System.Windows.Forms.ToolStripDropDownButton":
			toolStripItemCollection = ((ToolStripDropDownButton)item).DropDownItems;
			break;
		case "System.Windows.Forms.ToolStripSplitButton":
			toolStripItemCollection = ((ToolStripSplitButton)item).DropDownItems;
			break;
		}
		if (toolStripItemCollection != null && toolStripItemCollection.Count != 0)
		{
			foreach (ToolStripItem item2 in toolStripItemCollection)
			{
				SetToolStripText(ft, item2);
			}
		}
		GC.KeepAlive(this);
	}

	public static string ParseControlName(string name)
	{
		string text = ((name.Length <= 2) ? name : name.Substring(0, 3));
		string prop;
		switch (text)
		{
		default:
			if (text.StartsWith("mb"))
			{
				prop = name.Substring(2);
				break;
			}
			return null;
		case "cmd":
		case "txt":
		case "chk":
		case "mnu":
		case "lbl":
		case "opt":
		case "tab":
		case "clm":
		case "grp":
			prop = name.Substring(3);
			break;
		}
		return global::RSGlobal.RSGlobal.ConvertTitleCasedPropToNormalEnglish(prop);
	}

	public void SetComboBoxTexts(ToolStripComboBox combobox, int str_id)
	{
		int selectedIndex = combobox.SelectedIndex;
		combobox.Items.Clear();
		ComboBox.ObjectCollection items = combobox.Items;
		object[] texts = GetTexts(str_id);
		items.AddRange(texts);
		combobox.SelectedIndex = selectedIndex;
		GC.KeepAlive(this);
	}

	public void SetComboBoxTexts(ComboBox combobox, int str_id)
	{
		int selectedIndex = combobox.SelectedIndex;
		combobox.Items.Clear();
		ComboBox.ObjectCollection items = combobox.Items;
		object[] texts = GetTexts(str_id);
		items.AddRange(texts);
		combobox.SelectedIndex = selectedIndex;
		GC.KeepAlive(this);
	}

	public void SetLanguage(int LangIndex)
	{
		if (Languages == null || Languages.Count <= 0 || Languages.Languages == null || Languages.Languages.Length == 0)
		{
			Lang = new LANG_INFO();
			Lang.Index = 0;
			Lang.Prefix = "en";
			Lang.Name = "English";
			Lang.IconName = "en";
			this.LangIndex = 0;
			LANG_INFO.CurrentLang = Lang;
			Properties = new Dictionary<string, string>();
			return;
		}
		int num = LangIndex;
		if (num < 0 || num >= Languages.Count)
		{
			num = ((Languages.Count > 1) ? 1 : 0);
		}
		this.LangIndex = num;
		LANG_INFO.CurrentLang = (Lang = Languages.Languages[num]);
		string text = "\\Lang\\Properties.csv";
		LoadProperties(Application.StartupPath + text);
		GC.KeepAlive(this);
	}

	public void ThrowEcxeptionT(int id, params object[] vars)
	{
		string text = _GetText(id, 0, vars);
		if (text != null)
		{
			text = text.Trim();
			text += $"\r\n[id: {id}]";
		}
		throw new ApplicationException(text);
	}

	public void ThrowEcxeptionT(int id)
	{
		ThrowEcxeptionT(id, null);
	}

	public void ShowHandeledException(Exception e, int id, params object[] vars)
	{
		string text;
		if (id > -1)
		{
			text = _GetText(id, 0, vars);
			string key = "message";
			e.Data.Add(key, text);
		}
		else
		{
			text = e.Message;
		}
		text += $"\r\n[id: {id}]";
		if (DontShowExceptions)
		{
			LastErrorText = text;
		}
		else
		{
			MessageBox.Show(e.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		GC.KeepAlive(this);
	}

	public string GetLocalization(string propName)
	{
		string value = null;
		Dictionary<string, string> properties = Properties;
		value = ((properties == null || !properties.TryGetValue(propName, out value)) ? propName : value.Replace("\\n", "\n"));
		GC.KeepAlive(this);
		return value;
	}
}
