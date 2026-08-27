using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Org.Mentalis.Files;

namespace NextAIPolicyEditor2;

public class MainForm : Form
{
	public AIPolicy ai;
	public string CurrentFilePath { get; private set; }

	private new bool OnLoad = true;

	private IniReader ini;

	private IContainer components = null;

	private MenuStrip menuStrip1;

	private ToolStripMenuItem file;

	private ToolStripMenuItem open_file;

	private ToolStripMenuItem save_file;

	private GroupBox trigger_box;

	private GroupBox controller_box;

	private GroupBox cond_box;

	private GroupBox operation_box;

	private ComboBox TargetType;

	private GroupBox op_box;

	private Label target;

	private ComboBox select_lang;

	private Label lang;

	private CheckBox bAttackValid;

	private CheckBox bRun;

	private CheckBox bActive;

	private Label label2;

	private TextBox controller_id;

	private Label c_name;

	private TextBox controller_name;

	private Label target_param_txt;

	private DataGridView operation_param;

	private ComboBox rootcondition_center;

	private ComboBox rootcondition_right;

	private ComboBox rootcondition_left;

	private TextBox rootcondition_param1;

	private Label rootcondition_txt1;

	private Label rootcondition_txt2;

	private TextBox rootcondition_param2;

	private Label rootcondition_left_txt2;

	private TextBox rootcondition_left_param2;

	private Label rootcondition_left_txt1;

	private TextBox rootcondition_left_param1;

	private Label rootcondition_right_txt2;

	private TextBox rootcondition_right_param2;

	private Label rootcondition_right_txt1;

	private TextBox rootcondition_right_param1;

	private Button SubConditionLeft;

	private Button SubConditionRight;

	private ContextMenuStrip trigger_menu;

	private ContextMenuStrip controller_menu;

	private ContextMenuStrip operation_menu;

	private ToolStripMenuItem trigger_add;

	private ToolStripMenuItem trigger_remove;

	private Label label5;

	private TextBox trigger_id;

	private TextBox search_pattern;

	private Label search_string;

	private Button Search;

	private ToolStripMenuItem controller_add;

	private ToolStripMenuItem controller_remove;

	private ToolStripMenuItem tools;

	private ToolStripMenuItem delete_empty_triggers;

	private ToolStripMenuItem remove_empty_controllers;

	private ToolStripMenuItem op_add;

	private ToolStripMenuItem op_remove;

	private ToolStripComboBox operationsComboBox;

	private ToolStripMenuItem op_add_c;

	public ListBox triggers_list;

	public ListBox controllers_list;

	public ListBox operations_list;

	public ProgressBar Progress;

	public TextBox target_param;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem find;

	private ToolStripComboBox operation_list;

	private ToolStripMenuItem find_uses;

	private DataGridViewTextBoxColumn Column1;

	private DataGridViewTextBoxColumn Column2;

	private RichTextBox triggers_mobs;

	public MainForm()
	{
		ini = new IniReader(Application.StartupPath + "\\Settings.ini");
		InitializeComponent();
		operation_param.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
		operation_param.Columns[1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
		select_lang.DropDownStyle = ComboBoxStyle.DropDownList;
		TargetType.DropDownStyle = ComboBoxStyle.DropDownList;
		rootcondition_center.DropDownStyle = ComboBoxStyle.DropDownList;
		rootcondition_left.DropDownStyle = ComboBoxStyle.DropDownList;
		rootcondition_right.DropDownStyle = ComboBoxStyle.DropDownList;
		operationsComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
		Lang.Init();
		Operations.Init();
		CustomData.Init();
		foreach (string key in Lang.Langs.Keys)
		{
			select_lang.Items.Add(key);
		}
		select_lang.SelectedIndex = ini.ReadInteger("GENERAL", "Lang", 0);
	}

	public void OpenPath(string path)
	{
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) throw new FileNotFoundException("O arquivo aipolicy.data não foi encontrado.", path);
		AIPolicy loaded = new AIFile().Read(path, this);
		ai = loaded;
		CurrentFilePath = Path.GetFullPath(path);
		LoadData(0);
		Text = "Orphea Core — AI Policy — " + Path.GetFileName(CurrentFilePath);
	}

	private void SaveSafely(string destination)
	{
		if (ai == null) throw new InvalidOperationException("Abra um aipolicy.data antes de salvar.");
		string target = Path.GetFullPath(destination);
		string directory = Path.GetDirectoryName(target);
		if (string.IsNullOrWhiteSpace(directory)) throw new InvalidOperationException("Destino inválido para o aipolicy.data.");
		Directory.CreateDirectory(directory);
		string temporary = Path.Combine(directory, "." + Path.GetFileName(target) + ".orphea-" + Guid.NewGuid().ToString("N") + ".tmp");
		try
		{
			var codec = new AIFile();
			codec.Save(temporary, ai, this, showConfirmation: false);
			AIPolicy validation = codec.Read(temporary, null);
			if (validation.header != ai.header || validation.controllers.Count != ai.controllers.Count)
				throw new InvalidDataException("A validação estrutural do aipolicy.data salvo falhou.");
			if (File.Exists(target))
			{
				OrpheaBackupManager.CreateSnapshot(target, "aipolicy.data");
				File.Replace(temporary, target, null, true);
			}
			else File.Move(temporary, target);
			CurrentFilePath = target;
			Text = "Orphea Core — AI Policy — " + Path.GetFileName(CurrentFilePath);
			MessageBox.Show("Arquivo salvo, relido e validado com sucesso. O original foi preservado em backup quando aplicável.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		finally
		{
			try { if (File.Exists(temporary)) File.Delete(temporary); } catch { }
		}
	}

	public void LoadData(byte type)
	{
		OnLoad = true;
		switch (type)
		{
		case 0:
		{
			int selectedIndex2 = triggers_list.SelectedIndex;
			triggers_list.BeginUpdate();
			triggers_list.Items.Clear();
			controllers_list.Items.Clear();
			operations_list.Items.Clear();
			operation_param.Rows.Clear();
			disableAll();
			for (int n = 0; n < ai.controllers.Count; n++)
			{
				triggers_list.Items.Add(ai.controllers[n].ID);
			}
			triggers_list.EndUpdate();
			triggers_list.SelectedIndex = ((triggers_list.Items.Count > selectedIndex2) ? selectedIndex2 : 0);
			controllers_list.ClearSelected();
			break;
		}
		case 1:
		{
			int selectedIndex = controllers_list.SelectedIndex;
			controllers_list.BeginUpdate();
			controllers_list.Items.Clear();
			operations_list.Items.Clear();
			operation_param.Rows.Clear();
			disableAll();
			controller_box.Text = string.Format(Lang.Translate("controller_box_txt"), ai.controllers[triggers_list.SelectedIndex].version);
			for (int l = 0; l < ai.controllers[triggers_list.SelectedIndex].CTD.Count; l++)
			{
				controllers_list.Items.Add($"[{ai.controllers[triggers_list.SelectedIndex].CTD[l].uID}] {ai.controllers[triggers_list.SelectedIndex].CTD[l].Name}");
			}
			controllers_list.EndUpdate();
			trigger_id.Text = ai.controllers[triggers_list.SelectedIndex].ID.ToString();
			if (controllers_list.Items.Count > 0)
			{
				controllers_list.SelectedIndex = ((controllers_list.Items.Count > selectedIndex) ? selectedIndex : 0);
			}
			string text2 = "Mobs: ";
			foreach (string item3 in CustomData.GetAi(ai.controllers[triggers_list.SelectedIndex].ID))
			{
				text2 += $"{item3}, ";
			}
			text2 = text2.Substring(0, text2.Length - 2);
			triggers_mobs.Text = text2;
			break;
		}
		case 2:
		{
			operations_list.BeginUpdate();
			operations_list.Items.Clear();
			operation_param.Rows.Clear();
			operation_box.Text = string.Format(Lang.Translate("operation_box_txt"), ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].version);
			controller_id.Text = ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].uID.ToString();
			controller_name.Text = ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].Name;
			bActive.Checked = ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].bActive;
			bRun.Checked = ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].bRun;
			bAttackValid.Checked = ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].bAttackValid;
			for (int m = 0; m < ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation.Count; m++)
			{
				string arg = Lang.Translate(Operations.GetInfo(ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation[m].iType, ai.controllers[triggers_list.SelectedIndex].version).Name);
				operations_list.Items.Add($"[{m}] {arg}");
			}
			operations_list.EndUpdate();
			LoadCondition(ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon);
			break;
		}
		case 3:
		{
			CTriggerDataOperation cTriggerDataOperation = ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation[operations_list.SelectedIndex];
			operation_param.Rows.Clear();
			if (cTriggerDataOperation.iType == 2)
			{
				DataGridViewComboBoxCell dataGridViewComboBoxCell = new DataGridViewComboBoxCell();
				foreach (string value in Operations.Channels.Values)
				{
					dataGridViewComboBoxCell.Items.Add(Lang.Translate(value));
				}
				string[] item = Operations.GetInfo(cTriggerDataOperation.iType, ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].version).Fields;
				foreach (string text in item)
				{
					operation_param.Rows.Add(Lang.Translate(text), "");
				}
				operation_param.Rows[0].Cells[1] = dataGridViewComboBoxCell;
				operation_param.Rows[0].Cells[1].Value = (Operations.Channels.Keys.Contains(cTriggerDataOperation.pParam[0].ToString()) ? Operations.Channels[cTriggerDataOperation.pParam[0].ToString()] : Operations.Channels[""]);
				for (int j = 1; j < cTriggerDataOperation.pParam.Length; j++)
				{
					operation_param.Rows[j].Cells[1].Value = cTriggerDataOperation.pParam[j].ToString();
				}
			}
			else
			{
				string[] item2 = Operations.GetInfo(cTriggerDataOperation.iType, ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].version).Fields;
				for (int k = 0; k < cTriggerDataOperation.pParam.Length; k++)
				{
					operation_param.Rows.Add(Lang.Translate(item2[k]), cTriggerDataOperation.pParam[k].ToString());
				}
			}
			TargetType.SelectedIndex = cTriggerDataOperation.iTargetType;
			if (cTriggerDataOperation.iTargetType == 6)
			{
				target_param.Visible = true;
				target_param_txt.Visible = true;
				target_param.Text = cTriggerDataOperation.pTargetParam.ToString();
			}
			else
			{
				target_param.Visible = false;
				target_param_txt.Visible = false;
			}
			break;
		}
		}
		OnLoad = false;
	}

	public void disableAll()
	{
		rootcondition_left.Visible = false;
		rootcondition_right.Visible = false;
		rootcondition_txt1.Visible = false;
		rootcondition_param1.Visible = false;
		rootcondition_txt2.Visible = false;
		rootcondition_param2.Visible = false;
		rootcondition_txt1.Visible = false;
		rootcondition_param1.Visible = false;
		rootcondition_txt2.Visible = false;
		rootcondition_param2.Visible = false;
		rootcondition_right_txt1.Visible = false;
		rootcondition_right_param1.Visible = false;
		rootcondition_right_txt2.Visible = false;
		rootcondition_right_param2.Visible = false;
		rootcondition_left_txt1.Visible = false;
		rootcondition_left_param1.Visible = false;
		rootcondition_left_txt2.Visible = false;
		rootcondition_left_param2.Visible = false;
		SubConditionLeft.Visible = false;
		SubConditionRight.Visible = false;
	}

	public void LoadCondition(CTriggerDataCondition ctdc)
	{
		if (ctdc.ConditionLeft == null)
		{
			ctdc.ConditionLeft = new CTriggerDataCondition();
		}
		if (ctdc.ConditionRight == null)
		{
			ctdc.ConditionRight = new CTriggerDataCondition();
		}
		disableAll();
		int num = 0;
		rootcondition_center.SelectedIndex = ctdc.OperID;
		object[] array = Conditions.Read(ctdc.Value, ctdc.OperID);
		if (array.Length != 0)
		{
			rootcondition_txt1.Visible = true;
			rootcondition_txt1.Text = Lang.Translate(Conditions.GetInfo(ctdc.OperID).Fields[0]);
			rootcondition_param1.Visible = true;
			rootcondition_param1.Text = array[0].ToString();
			if (array.Length > 1)
			{
				rootcondition_txt2.Visible = true;
				rootcondition_txt2.Text = Lang.Translate(Conditions.GetInfo(ctdc.OperID).Fields[1]);
				rootcondition_param2.Visible = true;
				rootcondition_param2.Text = array[1].ToString();
			}
		}
		if (ctdc.Type > 2)
		{
			return;
		}
		num = Array.IndexOf(Conditions.Non_central(), ctdc.ConditionRight.OperID);
		if (num > -1)
		{
			rootcondition_right.Visible = true;
			rootcondition_right.SelectedIndex = num;
			object[] array2 = Conditions.Read(ctdc.ConditionRight.Value, ctdc.ConditionRight.OperID);
			if (array2.Length != 0)
			{
				rootcondition_right_txt1.Visible = true;
				rootcondition_right_txt1.Text = Lang.Translate(Conditions.GetInfo(ctdc.ConditionRight.OperID).Fields[0]);
				rootcondition_right_param1.Visible = true;
				rootcondition_right_param1.Text = array2[0].ToString();
				if (array2.Length > 1)
				{
					rootcondition_right_txt2.Visible = true;
					rootcondition_right_txt2.Text = Lang.Translate(Conditions.GetInfo(ctdc.ConditionRight.OperID).Fields[1]);
					rootcondition_right_param2.Visible = true;
					rootcondition_right_param2.Text = array2[1].ToString();
				}
			}
		}
		else
		{
			rootcondition_right.SelectedIndex = Conditions.Non_central().Length;
			SubConditionRight.Visible = true;
		}
		if (ctdc.Type != 1)
		{
			return;
		}
		num = Array.IndexOf(Conditions.Non_central(), ctdc.ConditionLeft.OperID);
		if (num > -1)
		{
			rootcondition_left.Visible = true;
			rootcondition_left.SelectedIndex = num;
			object[] array3 = Conditions.Read(ctdc.ConditionLeft.Value, ctdc.ConditionLeft.OperID);
			if (array3.Length != 0)
			{
				rootcondition_left_txt1.Visible = true;
				rootcondition_left_txt1.Text = Lang.Translate(Conditions.GetInfo(ctdc.ConditionLeft.OperID).Fields[0]);
				rootcondition_left_param1.Visible = true;
				rootcondition_left_param1.Text = array3[0].ToString();
				if (array3.Length > 1)
				{
					rootcondition_left_txt2.Visible = true;
					rootcondition_left_txt2.Text = Lang.Translate(Conditions.GetInfo(ctdc.ConditionLeft.OperID).Fields[1]);
					rootcondition_left_param2.Visible = true;
					rootcondition_left_param2.Text = array3[1].ToString();
				}
			}
		}
		else
		{
			rootcondition_left.SelectedIndex = Conditions.Non_central().Length;
			SubConditionLeft.Visible = true;
		}
	}

	private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog { FileName = "aipolicy.data", Filter = "AI Policy (aipolicy*.data)|aipolicy*.data|Arquivos de dados (*.data)|*.data|Todos os arquivos (*.*)|*.*" };
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			try { OpenPath(openFileDialog.FileName); }
			catch (Exception ex) { MessageBox.Show(ex.Message, "Falha ao abrir aipolicy.data", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}
	}

	private void SaveData(object sender, EventArgs e)
	{
		if (OnLoad)
		{
			return;
		}
		Control control = sender as Control;
		try
		{
			switch (control.Name)
			{
			case "trigger_id":
				if (triggers_list.SelectedIndex > -1)
				{
					ai.controllers[triggers_list.SelectedIndex].ID = Convert.ToInt32(control.Text);
					triggers_list.SelectedValue = control.Text;
				}
				break;
			case "controller_id":
				if (controllers_list.SelectedIndex > -1)
				{
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].uID = Convert.ToInt32(control.Text);
					LoadData(1);
				}
				break;
			case "controller_name":
				if (controllers_list.SelectedIndex > -1)
				{
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].Name = control.Text;
					LoadData(1);
				}
				break;
			case "bActive":
				if (controllers_list.SelectedIndex > -1)
				{
					CheckBox checkBox2 = (CheckBox)sender;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].bActive = checkBox2.Checked;
				}
				break;
			case "bRun":
				if (controllers_list.SelectedIndex > -1)
				{
					CheckBox checkBox = (CheckBox)sender;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].bRun = checkBox.Checked;
				}
				break;
			case "bAttackValid":
				if (controllers_list.SelectedIndex > -1)
				{
					CheckBox checkBox3 = (CheckBox)sender;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].bAttackValid = checkBox3.Checked;
				}
				break;
			case "TargetType":
				if (operations_list.SelectedIndex > -1)
				{
					ComboBox comboBox = (ComboBox)sender;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation[operations_list.SelectedIndex].iTargetType = comboBox.SelectedIndex;
					LoadData(3);
				}
				break;
			case "target_param":
				if (operations_list.SelectedIndex > -1)
				{
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation[operations_list.SelectedIndex].pTargetParam = Convert.ToInt32(control.Text);
				}
				break;
			case "rootcondition_center":
				if (controllers_list.SelectedIndex > -1)
				{
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.OperID = rootcondition_center.SelectedIndex;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.Value = Conditions.CreateEmptyCondition(rootcondition_center.SelectedIndex);
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.Type = Conditions.GetTypeByID(rootcondition_center.SelectedIndex);
					Conditions.SetSubnoteByID(ref ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon);
					LoadCondition(ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon);
				}
				break;
			case "rootcondition_left":
				if (controllers_list.SelectedIndex > -1)
				{
					int num2 = Array.IndexOf(Conditions.Non_central(), rootcondition_left.SelectedIndex);
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionLeft.OperID = num2;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionLeft.Value = Conditions.CreateEmptyCondition(num2);
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionLeft.Type = Conditions.GetTypeByID(num2);
					Conditions.SetSubnoteByID(ref ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionLeft);
					LoadCondition(ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon);
				}
				break;
			case "rootcondition_right":
				if (controllers_list.SelectedIndex > -1)
				{
					int num = Array.IndexOf(Conditions.Non_central(), rootcondition_right.SelectedIndex);
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionRight.OperID = num;
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionRight.Value = Conditions.CreateEmptyCondition(num);
					ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionRight.Type = Conditions.GetTypeByID(num);
					Conditions.SetSubnoteByID(ref ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionRight);
					LoadCondition(ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon);
				}
				break;
			case "rootcondition_left_param1":
			case "rootcondition_left_param2":
				ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionLeft.Value = Conditions.Write(new object[2] { rootcondition_left_param1.Text, rootcondition_left_param2.Text }, Array.IndexOf(Conditions.Non_central(), rootcondition_left.SelectedIndex));
				break;
			case "rootcondition_param1":
			case "rootcondition_param2":
				ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.Value = Conditions.Write(new object[2] { rootcondition_param1.Text, rootcondition_param2.Text }, rootcondition_center.SelectedIndex);
				break;
			case "rootcondition_right_param1":
			case "rootcondition_right_param2":
				ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionRight.Value = Conditions.Write(new object[2] { rootcondition_right_param1.Text, rootcondition_right_param2.Text }, Array.IndexOf(Conditions.Non_central(), rootcondition_right.SelectedIndex));
				break;
			default:
				MessageBox.Show("Amazing, but unknown control");
				break;
			}
		}
		catch
		{
		}
	}

	private void triggers_list_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (triggers_list.SelectedIndex > -1)
		{
			LoadData(1);
		}
	}

	private void controllers_list_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (controllers_list.SelectedIndex > -1)
		{
			LoadData(2);
		}
	}

	private void operations_list_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (operations_list.SelectedIndex > -1)
		{
			LoadData(3);
		}
	}

	private void select_lang_SelectedIndexChanged(object sender, EventArgs e)
	{
		Lang.SetLang(select_lang.Text);
		ini.Write("GENERAL", "Lang", select_lang.SelectedIndex);
		foreach (Control control in base.Controls)
		{
			string value = Lang.Translate(control.Name);
			if (!string.IsNullOrEmpty(value))
			{
				control.Text = value;
			}
		}
		file.Text = Lang.Translate("file");
		open_file.Text = Lang.Translate("open_file");
		save_file.Text = Lang.Translate("save_file");
		tools.Text = Lang.Translate("tools");
		delete_empty_triggers.Text = Lang.Translate("delete_empty_triggers");
		remove_empty_controllers.Text = Lang.Translate("remove_empty_controllers");
		c_name.Text = Lang.Translate("c_name");
		op_box.Text = Lang.Translate("op_box");
		target.Text = Lang.Translate("target");
		target_param_txt.Text = Lang.Translate("target_param_txt");
		trigger_add.Text = Lang.Translate("add");
		trigger_remove.Text = Lang.Translate("remove");
		controller_add.Text = Lang.Translate("add");
		controller_remove.Text = Lang.Translate("remove");
		op_add.Text = Lang.Translate("add");
		op_add_c.Text = Lang.Translate("add");
		op_remove.Text = Lang.Translate("remove");
		operation_param.Columns[0].HeaderText = Lang.Translate("op_name");
		operation_param.Columns[1].HeaderText = Lang.Translate("op_param");
		TargetType.Items.Clear();
		string[] targets = Operations.Targets;
		foreach (string text in targets)
		{
			TargetType.Items.Add(Lang.Translate(text));
		}
		rootcondition_right.Items.Clear();
		rootcondition_center.Items.Clear();
		rootcondition_left.Items.Clear();
		for (int j = 0; j < 27; j++)
		{
			rootcondition_center.Items.Add(Lang.Translate(Conditions.GetInfo(j).Name));
		}
		for (int k = 0; k < Conditions.Non_central().Length; k++)
		{
			string item = Lang.Translate(Conditions.GetInfo(Conditions.Non_central()[k]).Name);
			rootcondition_right.Items.Add(item);
			rootcondition_left.Items.Add(item);
		}
		rootcondition_right.Items.Add(Lang.Translate("cond_subcondition"));
		rootcondition_left.Items.Add(Lang.Translate("cond_subcondition"));
		operationsComboBox.Items.Clear();
		operation_list.Items.Clear();
		for (int l = 0; l < 34; l++)
		{
			string item2 = Lang.Translate(Operations.GetInfo(l, 0).Name);
			operationsComboBox.Items.Add(item2);
			operation_list.Items.Add(item2);
		}
		if (ai != null)
		{
			LoadData(0);
		}
	}

	private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MessageBox.Show(Lang.Translate("about_txt"), Lang.Translate("about"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void SubConditionLeft_Click(object sender, EventArgs e)
	{
		ConditionWin conditionWin = new ConditionWin(ref ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionLeft, this, null);
		conditionWin.Show();
	}

	private void SubConditionRight_Click(object sender, EventArgs e)
	{
		ConditionWin conditionWin = new ConditionWin(ref ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].rootConditon.ConditionRight, this, null);
		conditionWin.Show();
	}

	private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog { FileName = string.IsNullOrWhiteSpace(CurrentFilePath) ? "aipolicy.data" : Path.GetFileName(CurrentFilePath), Filter = "AI Policy (*.data)|*.data|Todos os arquivos (*.*)|*.*" };
		if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			try { SaveSafely(saveFileDialog.FileName); }
			catch (Exception ex) { MessageBox.Show(ex.Message, "Falha ao salvar aipolicy.data", MessageBoxButtons.OK, MessageBoxIcon.Error); }
		}
	}

	private void textBoxOnlyDigit(object sender, KeyEventArgs e)
	{
		e.SuppressKeyPress = true;
		if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
		{
			e.SuppressKeyPress = false;
		}
		if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
		{
			e.SuppressKeyPress = false;
		}
		if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || e.KeyCode == Keys.Oemcomma || e.KeyCode == Keys.OemQuestion)
		{
			e.SuppressKeyPress = false;
		}
	}

	private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		ai.controllers.Add(new CPolicyData(ai.controllers.Last().ID + 1));
		LoadData(0);
	}

	private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (triggers_list.SelectedIndex <= -1)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int selectedIndex in triggers_list.SelectedIndices)
		{
			list.Add(selectedIndex);
		}
		list.Reverse();
		foreach (int item in list)
		{
			ai.controllers.RemoveAt(item);
		}
		LoadData(0);
	}

	private void удалитьToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (controllers_list.SelectedIndex <= -1)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int selectedIndex in controllers_list.SelectedIndices)
		{
			list.Add(selectedIndex);
		}
		list.Reverse();
		foreach (int item in list)
		{
			ai.controllers[triggers_list.SelectedIndex].CTD.RemoveAt(item);
		}
		LoadData(1);
	}

	private void добавитьToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		ai.controllers[triggers_list.SelectedIndex].CTD.Add(new CTriggerData(ai.controllers.First().CTD.First().version, (ai.controllers[triggers_list.SelectedIndex].CTD.Count > 0) ? (ai.controllers[triggers_list.SelectedIndex].CTD.Last().uID + 1) : 0));
		LoadData(1);
	}

	private void operation_param_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (!OnLoad && (ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation[operations_list.SelectedIndex].iType != 2 || e.RowIndex != 0))
		{
			ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation[operations_list.SelectedIndex].pParam[e.RowIndex] = operation_param.Rows[e.RowIndex].Cells[1].Value;
		}
	}

	private void удалитьВсеПустыеТриггерыToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int num = ai.controllers.RemoveAll((CPolicyData x) => x.CTD.Count == 0);
		LoadData(0);
		MessageBox.Show(Lang.Translate("removed") + num);
	}

	private void удалитьВсеПустыеКонтроллерыToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int num = 0;
		foreach (CPolicyData controller in ai.controllers)
		{
			num += controller.CTD.RemoveAll((CTriggerData x) => x.listOperation.Count == 0);
		}
		LoadData(0);
		MessageBox.Show(Lang.Translate("removed") + num);
	}

	private void удалитьToolStripMenuItem2_Click(object sender, EventArgs e)
	{
		if (operations_list.SelectedIndex <= -1)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int selectedIndex in operations_list.SelectedIndices)
		{
			list.Add(selectedIndex);
		}
		list.Reverse();
		foreach (int item in list)
		{
			ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation.RemoveAt(item);
		}
		LoadData(1);
	}

	private void добавитьToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		CTriggerDataOperation cTriggerDataOperation = new CTriggerDataOperation();
		cTriggerDataOperation.iType = operationsComboBox.SelectedIndex;
		cTriggerDataOperation.pParam = Operations.GetEmptyOperation(cTriggerDataOperation.iType, ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].version);
		ai.controllers[triggers_list.SelectedIndex].CTD[controllers_list.SelectedIndex].listOperation.Add(cTriggerDataOperation);
		LoadData(2);
	}

	private void Search_Click(object sender, EventArgs e)
	{
		if (search_pattern.Text.Length > 0)
		{
			List<object[]> list = new List<object[]>();
			List<CPolicyData> list2 = ai.controllers.Where((CPolicyData x) => x.ID.ToString().ToLower().Contains(search_pattern.Text.ToLower())).ToList();
			foreach (CPolicyData item in list2)
			{
				list.Add(new object[3]
				{
					0,
					item,
					ai.controllers.IndexOf(item)
				});
			}
			Progress.Maximum = ai.controllers.Count;
			for (int num = 0; num < ai.controllers.Count; num++)
			{
				ProgressBar progress = Progress;
				int value = progress.Value + 1;
				progress.Value = value;
				Application.DoEvents();
				List<CTriggerData> list3 = ai.controllers[num].CTD.Where((CTriggerData x) => x.Name.ToLower().Contains(search_pattern.Text.ToLower())).ToList();
				foreach (CTriggerData item2 in list3)
				{
					list.Add(new object[4]
					{
						1,
						ai.controllers[num],
						item2,
						num
					});
				}
				for (int num2 = 0; num2 < ai.controllers[num].CTD.Count; num2++)
				{
					for (int num3 = 0; num3 < ai.controllers[num].CTD[num2].listOperation.Count; num3++)
					{
						List<object> list4 = ai.controllers[num].CTD[num2].listOperation[num3].pParam.Where((object x) => x.ToString().ToLower().Contains(search_pattern.Text.ToLower())).ToList();
						if (list4.Count >= 1)
						{
							list.Add(new object[7]
							{
								2,
								ai.controllers[num],
								ai.controllers[num].CTD[num2],
								num3,
								num,
								num2,
								num3
							});
						}
					}
				}
			}
			Progress.Value = 0;
			new SearchUI(list, this).Show();
		}
		else
		{
			MessageBox.Show(Lang.Translate("enter_search_pattern"), Lang.Translate("error"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void target_param_DoubleClick(object sender, EventArgs e)
	{
		new ClassMaskGenerator(this).Show();
	}

	private void find_uses_Click(object sender, EventArgs e)
	{
		List<object[]> list = new List<object[]>();
		Progress.Maximum = ai.controllers.Count;
		for (int i = 0; i < ai.controllers.Count; i++)
		{
			ProgressBar progress = Progress;
			int value = progress.Value + 1;
			progress.Value = value;
			Application.DoEvents();
			for (int j = 0; j < ai.controllers[i].CTD.Count; j++)
			{
				for (int k = 0; k < ai.controllers[i].CTD[j].listOperation.Count; k++)
				{
					if (ai.controllers[i].CTD[j].listOperation[k].iType == operation_list.SelectedIndex)
					{
						list.Add(new object[7]
						{
							2,
							ai.controllers[i],
							ai.controllers[i].CTD[j],
							k,
							i,
							j,
							k
						});
					}
				}
			}
		}
		Progress.Value = 0;
		new SearchUI(list, this).Show();
	}

	private void load_elements_Click(object sender, EventArgs e)
	{
		if (ai != null)
		{
			LoadData(0);
		}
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
		this.components = new System.ComponentModel.Container();
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.file = new System.Windows.Forms.ToolStripMenuItem();
		this.open_file = new System.Windows.Forms.ToolStripMenuItem();
		this.save_file = new System.Windows.Forms.ToolStripMenuItem();
		this.tools = new System.Windows.Forms.ToolStripMenuItem();
		this.delete_empty_triggers = new System.Windows.Forms.ToolStripMenuItem();
		this.remove_empty_controllers = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.find = new System.Windows.Forms.ToolStripMenuItem();
		this.operation_list = new System.Windows.Forms.ToolStripComboBox();
		this.find_uses = new System.Windows.Forms.ToolStripMenuItem();
		this.trigger_box = new System.Windows.Forms.GroupBox();
		this.label5 = new System.Windows.Forms.Label();
		this.triggers_list = new System.Windows.Forms.ListBox();
		this.trigger_menu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.trigger_add = new System.Windows.Forms.ToolStripMenuItem();
		this.trigger_remove = new System.Windows.Forms.ToolStripMenuItem();
		this.trigger_id = new System.Windows.Forms.TextBox();
		this.controller_box = new System.Windows.Forms.GroupBox();
		this.bAttackValid = new System.Windows.Forms.CheckBox();
		this.bRun = new System.Windows.Forms.CheckBox();
		this.bActive = new System.Windows.Forms.CheckBox();
		this.label2 = new System.Windows.Forms.Label();
		this.controller_id = new System.Windows.Forms.TextBox();
		this.c_name = new System.Windows.Forms.Label();
		this.controller_name = new System.Windows.Forms.TextBox();
		this.controllers_list = new System.Windows.Forms.ListBox();
		this.controller_menu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.controller_add = new System.Windows.Forms.ToolStripMenuItem();
		this.controller_remove = new System.Windows.Forms.ToolStripMenuItem();
		this.cond_box = new System.Windows.Forms.GroupBox();
		this.SubConditionRight = new System.Windows.Forms.Button();
		this.SubConditionLeft = new System.Windows.Forms.Button();
		this.rootcondition_left_txt2 = new System.Windows.Forms.Label();
		this.rootcondition_left_param2 = new System.Windows.Forms.TextBox();
		this.rootcondition_left_txt1 = new System.Windows.Forms.Label();
		this.rootcondition_left_param1 = new System.Windows.Forms.TextBox();
		this.rootcondition_right_txt2 = new System.Windows.Forms.Label();
		this.rootcondition_right_param2 = new System.Windows.Forms.TextBox();
		this.rootcondition_right_txt1 = new System.Windows.Forms.Label();
		this.rootcondition_right_param1 = new System.Windows.Forms.TextBox();
		this.rootcondition_txt2 = new System.Windows.Forms.Label();
		this.rootcondition_param2 = new System.Windows.Forms.TextBox();
		this.rootcondition_txt1 = new System.Windows.Forms.Label();
		this.rootcondition_param1 = new System.Windows.Forms.TextBox();
		this.rootcondition_right = new System.Windows.Forms.ComboBox();
		this.rootcondition_left = new System.Windows.Forms.ComboBox();
		this.rootcondition_center = new System.Windows.Forms.ComboBox();
		this.operation_box = new System.Windows.Forms.GroupBox();
		this.op_box = new System.Windows.Forms.GroupBox();
		this.operation_param = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.target_param = new System.Windows.Forms.TextBox();
		this.target_param_txt = new System.Windows.Forms.Label();
		this.target = new System.Windows.Forms.Label();
		this.TargetType = new System.Windows.Forms.ComboBox();
		this.operations_list = new System.Windows.Forms.ListBox();
		this.operation_menu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.op_add = new System.Windows.Forms.ToolStripMenuItem();
		this.operationsComboBox = new System.Windows.Forms.ToolStripComboBox();
		this.op_add_c = new System.Windows.Forms.ToolStripMenuItem();
		this.op_remove = new System.Windows.Forms.ToolStripMenuItem();
		this.select_lang = new System.Windows.Forms.ComboBox();
		this.lang = new System.Windows.Forms.Label();
		this.Progress = new System.Windows.Forms.ProgressBar();
		this.search_pattern = new System.Windows.Forms.TextBox();
		this.search_string = new System.Windows.Forms.Label();
		this.Search = new System.Windows.Forms.Button();
		this.triggers_mobs = new System.Windows.Forms.RichTextBox();
		this.menuStrip1.SuspendLayout();
		this.trigger_box.SuspendLayout();
		this.trigger_menu.SuspendLayout();
		this.controller_box.SuspendLayout();
		this.controller_menu.SuspendLayout();
		this.cond_box.SuspendLayout();
		this.operation_box.SuspendLayout();
		this.op_box.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.operation_param).BeginInit();
		this.operation_menu.SuspendLayout();
		base.SuspendLayout();
		this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.file, this.tools });
		this.menuStrip1.Location = new System.Drawing.Point(20, 60);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
		this.menuStrip1.Size = new System.Drawing.Size(799, 24);
		this.menuStrip1.TabIndex = 0;
		this.menuStrip1.Text = "menuStrip1";
		this.file.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.open_file, this.save_file });
		this.file.Name = "file";
		this.file.Size = new System.Drawing.Size(42, 22);
		this.file.Text = "Files";
		this.open_file.Name = "open_file";
		this.open_file.Size = new System.Drawing.Size(180, 22);
		this.open_file.Text = "Open";
		this.open_file.Click += new System.EventHandler(открытьToolStripMenuItem_Click);
		this.save_file.Name = "save_file";
		this.save_file.Size = new System.Drawing.Size(180, 22);
		this.save_file.Text = "Save As";
		this.save_file.Click += new System.EventHandler(сохранитьКакToolStripMenuItem_Click);
		this.tools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.delete_empty_triggers, this.remove_empty_controllers, this.toolStripSeparator1, this.find });
		this.tools.Name = "tools";
		this.tools.Size = new System.Drawing.Size(47, 22);
		this.tools.Text = "Tools";
		this.delete_empty_triggers.Name = "delete_empty_triggers";
		this.delete_empty_triggers.Size = new System.Drawing.Size(222, 22);
		this.delete_empty_triggers.Text = "Delete All Empty Triggers";
		this.delete_empty_triggers.Click += new System.EventHandler(удалитьВсеПустыеТриггерыToolStripMenuItem_Click);
		this.remove_empty_controllers.Name = "remove_empty_controllers";
		this.remove_empty_controllers.Size = new System.Drawing.Size(222, 22);
		this.remove_empty_controllers.Text = "Delete All Empty Controllers";
		this.remove_empty_controllers.Click += new System.EventHandler(удалитьВсеПустыеКонтроллерыToolStripMenuItem_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(219, 6);
		this.find.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.operation_list, this.find_uses });
		this.find.Name = "find";
		this.find.Size = new System.Drawing.Size(222, 22);
		this.find.Text = "Find Usage";
		this.operation_list.Name = "operation_list";
		this.operation_list.Size = new System.Drawing.Size(121, 23);
		this.find_uses.Name = "find_uses";
		this.find_uses.Size = new System.Drawing.Size(181, 22);
		this.find_uses.Text = "Find";
		this.find_uses.Click += new System.EventHandler(find_uses_Click);
		this.trigger_box.Controls.Add(this.label5);
		this.trigger_box.Controls.Add(this.triggers_list);
		this.trigger_box.Controls.Add(this.trigger_id);
		this.trigger_box.Location = new System.Drawing.Point(20, 87);
		this.trigger_box.Name = "trigger_box";
		this.trigger_box.Size = new System.Drawing.Size(175, 205);
		this.trigger_box.TabIndex = 1;
		this.trigger_box.TabStop = false;
		this.trigger_box.Text = "Triggers";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(10, 173);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(21, 13);
		this.label5.TabIndex = 16;
		this.label5.Text = "ID:";
		this.triggers_list.ContextMenuStrip = this.trigger_menu;
		this.triggers_list.FormattingEnabled = true;
		this.triggers_list.Location = new System.Drawing.Point(6, 19);
		this.triggers_list.Name = "triggers_list";
		this.triggers_list.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		this.triggers_list.Size = new System.Drawing.Size(163, 147);
		this.triggers_list.TabIndex = 0;
		this.triggers_list.SelectedIndexChanged += new System.EventHandler(triggers_list_SelectedIndexChanged);
		this.trigger_menu.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.trigger_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.trigger_add, this.trigger_remove });
		this.trigger_menu.Name = "trigger_menu";
		this.trigger_menu.Size = new System.Drawing.Size(108, 48);
		this.trigger_add.Name = "trigger_add";
		this.trigger_add.Size = new System.Drawing.Size(107, 22);
		this.trigger_add.Text = "Add";
		this.trigger_add.Click += new System.EventHandler(добавитьToolStripMenuItem_Click);
		this.trigger_remove.Name = "trigger_remove";
		this.trigger_remove.Size = new System.Drawing.Size(107, 22);
		this.trigger_remove.Text = "Delete";
		this.trigger_remove.Click += new System.EventHandler(удалитьToolStripMenuItem_Click);
		this.trigger_id.Location = new System.Drawing.Point(40, 172);
		this.trigger_id.Name = "trigger_id";
		this.trigger_id.Size = new System.Drawing.Size(131, 20);
		this.trigger_id.TabIndex = 15;
		this.trigger_id.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.trigger_id.Leave += new System.EventHandler(SaveData);
		this.controller_box.Controls.Add(this.bAttackValid);
		this.controller_box.Controls.Add(this.bRun);
		this.controller_box.Controls.Add(this.bActive);
		this.controller_box.Controls.Add(this.label2);
		this.controller_box.Controls.Add(this.controller_id);
		this.controller_box.Controls.Add(this.c_name);
		this.controller_box.Controls.Add(this.controller_name);
		this.controller_box.Controls.Add(this.controllers_list);
		this.controller_box.Location = new System.Drawing.Point(20, 298);
		this.controller_box.Name = "controller_box";
		this.controller_box.Size = new System.Drawing.Size(175, 372);
		this.controller_box.TabIndex = 2;
		this.controller_box.TabStop = false;
		this.controller_box.Text = "Controllers (Version 1)";
		this.bAttackValid.AutoSize = true;
		this.bAttackValid.Location = new System.Drawing.Point(10, 351);
		this.bAttackValid.Name = "bAttackValid";
		this.bAttackValid.Size = new System.Drawing.Size(86, 17);
		this.bAttackValid.TabIndex = 14;
		this.bAttackValid.Text = "bAttackValid";
		this.bAttackValid.UseVisualStyleBackColor = true;
		this.bAttackValid.CheckedChanged += new System.EventHandler(SaveData);
		this.bRun.AutoSize = true;
		this.bRun.Location = new System.Drawing.Point(10, 330);
		this.bRun.Name = "bRun";
		this.bRun.Size = new System.Drawing.Size(52, 17);
		this.bRun.TabIndex = 13;
		this.bRun.Text = "bRun";
		this.bRun.UseVisualStyleBackColor = true;
		this.bRun.CheckedChanged += new System.EventHandler(SaveData);
		this.bActive.AutoSize = true;
		this.bActive.Location = new System.Drawing.Point(10, 305);
		this.bActive.Name = "bActive";
		this.bActive.Size = new System.Drawing.Size(62, 17);
		this.bActive.TabIndex = 12;
		this.bActive.Text = "bActive";
		this.bActive.UseVisualStyleBackColor = true;
		this.bActive.CheckedChanged += new System.EventHandler(SaveData);
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(6, 210);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(21, 13);
		this.label2.TabIndex = 11;
		this.label2.Text = "ID:";
		this.controller_id.Location = new System.Drawing.Point(6, 232);
		this.controller_id.Name = "controller_id";
		this.controller_id.Size = new System.Drawing.Size(164, 20);
		this.controller_id.TabIndex = 10;
		this.controller_id.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.controller_id.Leave += new System.EventHandler(SaveData);
		this.c_name.AutoSize = true;
		this.c_name.Location = new System.Drawing.Point(6, 255);
		this.c_name.Name = "c_name";
		this.c_name.Size = new System.Drawing.Size(38, 13);
		this.c_name.TabIndex = 9;
		this.c_name.Text = "Name:";
		this.controller_name.Location = new System.Drawing.Point(6, 277);
		this.controller_name.Name = "controller_name";
		this.controller_name.Size = new System.Drawing.Size(164, 20);
		this.controller_name.TabIndex = 8;
		this.controller_name.Leave += new System.EventHandler(SaveData);
		this.controllers_list.ContextMenuStrip = this.controller_menu;
		this.controllers_list.FormattingEnabled = true;
		this.controllers_list.Location = new System.Drawing.Point(6, 19);
		this.controllers_list.Name = "controllers_list";
		this.controllers_list.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		this.controllers_list.Size = new System.Drawing.Size(163, 186);
		this.controllers_list.TabIndex = 0;
		this.controllers_list.SelectedIndexChanged += new System.EventHandler(controllers_list_SelectedIndexChanged);
		this.controller_menu.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.controller_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.controller_add, this.controller_remove });
		this.controller_menu.Name = "trigger_menu";
		this.controller_menu.Size = new System.Drawing.Size(108, 48);
		this.controller_add.Name = "controller_add";
		this.controller_add.Size = new System.Drawing.Size(107, 22);
		this.controller_add.Text = "Add";
		this.controller_add.Click += new System.EventHandler(добавитьToolStripMenuItem1_Click);
		this.controller_remove.Name = "controller_remove";
		this.controller_remove.Size = new System.Drawing.Size(107, 22);
		this.controller_remove.Text = "Delete";
		this.controller_remove.Click += new System.EventHandler(удалитьToolStripMenuItem1_Click);
		this.cond_box.Controls.Add(this.SubConditionRight);
		this.cond_box.Controls.Add(this.SubConditionLeft);
		this.cond_box.Controls.Add(this.rootcondition_left_txt2);
		this.cond_box.Controls.Add(this.rootcondition_left_param2);
		this.cond_box.Controls.Add(this.rootcondition_left_txt1);
		this.cond_box.Controls.Add(this.rootcondition_left_param1);
		this.cond_box.Controls.Add(this.rootcondition_right_txt2);
		this.cond_box.Controls.Add(this.rootcondition_right_param2);
		this.cond_box.Controls.Add(this.rootcondition_right_txt1);
		this.cond_box.Controls.Add(this.rootcondition_right_param1);
		this.cond_box.Controls.Add(this.rootcondition_txt2);
		this.cond_box.Controls.Add(this.rootcondition_param2);
		this.cond_box.Controls.Add(this.rootcondition_txt1);
		this.cond_box.Controls.Add(this.rootcondition_param1);
		this.cond_box.Controls.Add(this.rootcondition_right);
		this.cond_box.Controls.Add(this.rootcondition_left);
		this.cond_box.Controls.Add(this.rootcondition_center);
		this.cond_box.Location = new System.Drawing.Point(201, 87);
		this.cond_box.Name = "cond_box";
		this.cond_box.Size = new System.Drawing.Size(629, 205);
		this.cond_box.TabIndex = 3;
		this.cond_box.TabStop = false;
		this.cond_box.Text = "Condition";
		this.SubConditionRight.Location = new System.Drawing.Point(373, 159);
		this.SubConditionRight.Name = "SubConditionRight";
		this.SubConditionRight.Size = new System.Drawing.Size(121, 23);
		this.SubConditionRight.TabIndex = 18;
		this.SubConditionRight.Text = "Nested Condition";
		this.SubConditionRight.UseVisualStyleBackColor = true;
		this.SubConditionRight.Visible = false;
		this.SubConditionRight.Click += new System.EventHandler(SubConditionRight_Click);
		this.SubConditionLeft.Location = new System.Drawing.Point(119, 159);
		this.SubConditionLeft.Name = "SubConditionLeft";
		this.SubConditionLeft.Size = new System.Drawing.Size(121, 23);
		this.SubConditionLeft.TabIndex = 17;
		this.SubConditionLeft.Text = "Nested Condition";
		this.SubConditionLeft.UseVisualStyleBackColor = true;
		this.SubConditionLeft.Visible = false;
		this.SubConditionLeft.Click += new System.EventHandler(SubConditionLeft_Click);
		this.rootcondition_left_txt2.Location = new System.Drawing.Point(119, 109);
		this.rootcondition_left_txt2.Name = "rootcondition_left_txt2";
		this.rootcondition_left_txt2.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_left_txt2.TabIndex = 16;
		this.rootcondition_left_txt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_left_txt2.Visible = false;
		this.rootcondition_left_param2.Location = new System.Drawing.Point(119, 133);
		this.rootcondition_left_param2.Name = "rootcondition_left_param2";
		this.rootcondition_left_param2.Size = new System.Drawing.Size(123, 20);
		this.rootcondition_left_param2.TabIndex = 15;
		this.rootcondition_left_param2.Visible = false;
		this.rootcondition_left_param2.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.rootcondition_left_param2.Leave += new System.EventHandler(SaveData);
		this.rootcondition_left_txt1.Location = new System.Drawing.Point(119, 62);
		this.rootcondition_left_txt1.Name = "rootcondition_left_txt1";
		this.rootcondition_left_txt1.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_left_txt1.TabIndex = 14;
		this.rootcondition_left_txt1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_left_txt1.Visible = false;
		this.rootcondition_left_param1.Location = new System.Drawing.Point(119, 86);
		this.rootcondition_left_param1.Name = "rootcondition_left_param1";
		this.rootcondition_left_param1.Size = new System.Drawing.Size(123, 20);
		this.rootcondition_left_param1.TabIndex = 13;
		this.rootcondition_left_param1.Visible = false;
		this.rootcondition_left_param1.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.rootcondition_left_param1.Leave += new System.EventHandler(SaveData);
		this.rootcondition_right_txt2.Location = new System.Drawing.Point(373, 109);
		this.rootcondition_right_txt2.Name = "rootcondition_right_txt2";
		this.rootcondition_right_txt2.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_right_txt2.TabIndex = 12;
		this.rootcondition_right_txt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_right_txt2.Visible = false;
		this.rootcondition_right_param2.Location = new System.Drawing.Point(373, 133);
		this.rootcondition_right_param2.Name = "rootcondition_right_param2";
		this.rootcondition_right_param2.Size = new System.Drawing.Size(123, 20);
		this.rootcondition_right_param2.TabIndex = 11;
		this.rootcondition_right_param2.Visible = false;
		this.rootcondition_right_param2.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.rootcondition_right_param2.Leave += new System.EventHandler(SaveData);
		this.rootcondition_right_txt1.Location = new System.Drawing.Point(373, 62);
		this.rootcondition_right_txt1.Name = "rootcondition_right_txt1";
		this.rootcondition_right_txt1.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_right_txt1.TabIndex = 10;
		this.rootcondition_right_txt1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_right_txt1.Visible = false;
		this.rootcondition_right_param1.Location = new System.Drawing.Point(373, 86);
		this.rootcondition_right_param1.Name = "rootcondition_right_param1";
		this.rootcondition_right_param1.Size = new System.Drawing.Size(123, 20);
		this.rootcondition_right_param1.TabIndex = 9;
		this.rootcondition_right_param1.Visible = false;
		this.rootcondition_right_param1.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.rootcondition_right_param1.Leave += new System.EventHandler(SaveData);
		this.rootcondition_txt2.Location = new System.Drawing.Point(246, 109);
		this.rootcondition_txt2.Name = "rootcondition_txt2";
		this.rootcondition_txt2.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_txt2.TabIndex = 6;
		this.rootcondition_txt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_txt2.Visible = false;
		this.rootcondition_param2.Location = new System.Drawing.Point(246, 133);
		this.rootcondition_param2.Name = "rootcondition_param2";
		this.rootcondition_param2.Size = new System.Drawing.Size(123, 20);
		this.rootcondition_param2.TabIndex = 5;
		this.rootcondition_param2.Visible = false;
		this.rootcondition_param2.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.rootcondition_param2.Leave += new System.EventHandler(SaveData);
		this.rootcondition_txt1.Location = new System.Drawing.Point(246, 62);
		this.rootcondition_txt1.Name = "rootcondition_txt1";
		this.rootcondition_txt1.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_txt1.TabIndex = 4;
		this.rootcondition_txt1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_txt1.Visible = false;
		this.rootcondition_param1.Location = new System.Drawing.Point(246, 86);
		this.rootcondition_param1.Name = "rootcondition_param1";
		this.rootcondition_param1.Size = new System.Drawing.Size(123, 20);
		this.rootcondition_param1.TabIndex = 3;
		this.rootcondition_param1.Visible = false;
		this.rootcondition_param1.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.rootcondition_param1.Leave += new System.EventHandler(SaveData);
		this.rootcondition_right.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.rootcondition_right.FormattingEnabled = true;
		this.rootcondition_right.Location = new System.Drawing.Point(373, 30);
		this.rootcondition_right.Name = "rootcondition_right";
		this.rootcondition_right.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_right.TabIndex = 2;
		this.rootcondition_right.Visible = false;
		this.rootcondition_right.SelectedIndexChanged += new System.EventHandler(SaveData);
		this.rootcondition_left.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.rootcondition_left.FormattingEnabled = true;
		this.rootcondition_left.Location = new System.Drawing.Point(119, 30);
		this.rootcondition_left.Name = "rootcondition_left";
		this.rootcondition_left.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_left.TabIndex = 1;
		this.rootcondition_left.Visible = false;
		this.rootcondition_left.SelectedIndexChanged += new System.EventHandler(SaveData);
		this.rootcondition_center.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.rootcondition_center.FormattingEnabled = true;
		this.rootcondition_center.Location = new System.Drawing.Point(246, 30);
		this.rootcondition_center.Name = "rootcondition_center";
		this.rootcondition_center.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_center.TabIndex = 0;
		this.rootcondition_center.SelectedIndexChanged += new System.EventHandler(SaveData);
		this.operation_box.Controls.Add(this.op_box);
		this.operation_box.Controls.Add(this.operations_list);
		this.operation_box.Location = new System.Drawing.Point(201, 298);
		this.operation_box.Name = "operation_box";
		this.operation_box.Size = new System.Drawing.Size(629, 297);
		this.operation_box.TabIndex = 4;
		this.operation_box.TabStop = false;
		this.operation_box.Text = "Operations (Version 1)";
		this.op_box.Controls.Add(this.operation_param);
		this.op_box.Controls.Add(this.target_param);
		this.op_box.Controls.Add(this.target_param_txt);
		this.op_box.Controls.Add(this.target);
		this.op_box.Controls.Add(this.TargetType);
		this.op_box.Location = new System.Drawing.Point(211, 19);
		this.op_box.Name = "op_box";
		this.op_box.Size = new System.Drawing.Size(412, 266);
		this.op_box.TabIndex = 10;
		this.op_box.TabStop = false;
		this.op_box.Text = "Operation Parameters";
		this.operation_param.AllowUserToAddRows = false;
		this.operation_param.AllowUserToDeleteRows = false;
		this.operation_param.AllowUserToResizeColumns = false;
		this.operation_param.AllowUserToResizeRows = false;
		this.operation_param.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.operation_param.BackgroundColor = System.Drawing.SystemColors.Window;
		this.operation_param.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.operation_param.Columns.AddRange(this.Column1, this.Column2);
		this.operation_param.GridColor = System.Drawing.Color.Black;
		this.operation_param.Location = new System.Drawing.Point(9, 19);
		this.operation_param.Name = "operation_param";
		this.operation_param.RowHeadersVisible = false;
		this.operation_param.RowHeadersWidth = 62;
		this.operation_param.Size = new System.Drawing.Size(397, 204);
		this.operation_param.TabIndex = 14;
		this.operation_param.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(operation_param_CellEndEdit);
		this.Column1.HeaderText = "Name";
		this.Column1.MinimumWidth = 8;
		this.Column1.Name = "Column1";
		this.Column1.ReadOnly = true;
		this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column2.FillWeight = 150f;
		this.Column2.HeaderText = "Value";
		this.Column2.MinimumWidth = 8;
		this.Column2.Name = "Column2";
		this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.target_param.Location = new System.Drawing.Point(306, 229);
		this.target_param.Name = "target_param";
		this.target_param.Size = new System.Drawing.Size(72, 20);
		this.target_param.TabIndex = 13;
		this.target_param.DoubleClick += new System.EventHandler(target_param_DoubleClick);
		this.target_param.KeyDown += new System.Windows.Forms.KeyEventHandler(textBoxOnlyDigit);
		this.target_param.Leave += new System.EventHandler(SaveData);
		this.target_param_txt.AutoSize = true;
		this.target_param_txt.Location = new System.Drawing.Point(232, 229);
		this.target_param_txt.Name = "target_param_txt";
		this.target_param_txt.Size = new System.Drawing.Size(55, 13);
		this.target_param_txt.TabIndex = 12;
		this.target_param_txt.Text = "Parameter";
		this.target.AutoSize = true;
		this.target.Location = new System.Drawing.Point(6, 229);
		this.target.Name = "target";
		this.target.Size = new System.Drawing.Size(38, 13);
		this.target.TabIndex = 10;
		this.target.Text = "Target";
		this.TargetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.TargetType.FormattingEnabled = true;
		this.TargetType.Location = new System.Drawing.Point(54, 226);
		this.TargetType.Name = "TargetType";
		this.TargetType.Size = new System.Drawing.Size(172, 21);
		this.TargetType.TabIndex = 9;
		this.TargetType.SelectedIndexChanged += new System.EventHandler(SaveData);
		this.operations_list.ContextMenuStrip = this.operation_menu;
		this.operations_list.FormattingEnabled = true;
		this.operations_list.Location = new System.Drawing.Point(21, 21);
		this.operations_list.Name = "operations_list";
		this.operations_list.Size = new System.Drawing.Size(184, 264);
		this.operations_list.TabIndex = 8;
		this.operations_list.SelectedIndexChanged += new System.EventHandler(operations_list_SelectedIndexChanged);
		this.operation_menu.ImageScalingSize = new System.Drawing.Size(24, 24);
		this.operation_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.op_add, this.op_remove });
		this.operation_menu.Name = "contextMenuStrip1";
		this.operation_menu.Size = new System.Drawing.Size(108, 48);
		this.op_add.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.operationsComboBox, this.op_add_c });
		this.op_add.Name = "op_add";
		this.op_add.Size = new System.Drawing.Size(107, 22);
		this.op_add.Text = "Add";
		this.operationsComboBox.IntegralHeight = false;
		this.operationsComboBox.Name = "operationsComboBox";
		this.operationsComboBox.Size = new System.Drawing.Size(160, 23);
		this.op_add_c.Name = "op_add_c";
		this.op_add_c.Size = new System.Drawing.Size(220, 22);
		this.op_add_c.Text = "Add";
		this.op_add_c.Click += new System.EventHandler(добавитьToolStripMenuItem3_Click);
		this.op_remove.Name = "op_remove";
		this.op_remove.Size = new System.Drawing.Size(107, 22);
		this.op_remove.Text = "Delete";
		this.op_remove.Click += new System.EventHandler(удалитьToolStripMenuItem2_Click);
		this.select_lang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.select_lang.FormattingEnabled = true;
		this.select_lang.Location = new System.Drawing.Point(727, 651);
		this.select_lang.Name = "select_lang";
		this.select_lang.Size = new System.Drawing.Size(103, 21);
		this.select_lang.TabIndex = 5;
		this.select_lang.SelectedIndexChanged += new System.EventHandler(select_lang_SelectedIndexChanged);
		this.lang.AutoSize = true;
		this.lang.Location = new System.Drawing.Point(679, 655);
		this.lang.Name = "lang";
		this.lang.Size = new System.Drawing.Size(58, 13);
		this.lang.TabIndex = 6;
		this.lang.Text = "Language:";
		this.Progress.Location = new System.Drawing.Point(20, 676);
		this.Progress.Name = "Progress";
		this.Progress.Size = new System.Drawing.Size(175, 13);
		this.Progress.TabIndex = 7;
		this.search_pattern.Location = new System.Drawing.Point(306, 654);
		this.search_pattern.Name = "search_pattern";
		this.search_pattern.Size = new System.Drawing.Size(241, 20);
		this.search_pattern.TabIndex = 8;
		this.search_string.AutoSize = true;
		this.search_string.Location = new System.Drawing.Point(201, 653);
		this.search_string.Name = "search_string";
		this.search_string.Size = new System.Drawing.Size(71, 13);
		this.search_string.TabIndex = 9;
		this.search_string.Text = "Search String";
		this.Search.Location = new System.Drawing.Point(552, 654);
		this.Search.Name = "Search";
		this.Search.Size = new System.Drawing.Size(85, 23);
		this.Search.TabIndex = 10;
		this.Search.Text = "Search";
		this.Search.UseVisualStyleBackColor = true;
		this.Search.Click += new System.EventHandler(Search_Click);
		this.triggers_mobs.BackColor = System.Drawing.SystemColors.Window;
		this.triggers_mobs.Location = new System.Drawing.Point(201, 601);
		this.triggers_mobs.Name = "triggers_mobs";
		this.triggers_mobs.ReadOnly = true;
		this.triggers_mobs.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
		this.triggers_mobs.Size = new System.Drawing.Size(629, 49);
		this.triggers_mobs.TabIndex = 12;
		this.triggers_mobs.Text = "Mobs:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(839, 521);
		base.Controls.Add(this.triggers_mobs);
		base.Controls.Add(this.Search);
		base.Controls.Add(this.search_string);
		base.Controls.Add(this.search_pattern);
		base.Controls.Add(this.Progress);
		base.Controls.Add(this.lang);
		base.Controls.Add(this.select_lang);
		base.Controls.Add(this.operation_box);
		base.Controls.Add(this.cond_box);
		base.Controls.Add(this.controller_box);
		base.Controls.Add(this.trigger_box);
		base.Controls.Add(this.menuStrip1);
		base.MainMenuStrip = this.menuStrip1;
		this.MaximumSize = new System.Drawing.Size(855, 714);
		this.MinimumSize = new System.Drawing.Size(855, 514);
		base.Name = "MainForm";
		base.Padding = new System.Windows.Forms.Padding(20, 60, 20, 20);
		this.Text = "AIPolicy Editor";
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.trigger_box.ResumeLayout(false);
		this.trigger_box.PerformLayout();
		this.trigger_menu.ResumeLayout(false);
		this.controller_box.ResumeLayout(false);
		this.controller_box.PerformLayout();
		this.controller_menu.ResumeLayout(false);
		this.cond_box.ResumeLayout(false);
		this.cond_box.PerformLayout();
		this.operation_box.ResumeLayout(false);
		this.op_box.ResumeLayout(false);
		this.op_box.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.operation_param).EndInit();
		this.operation_menu.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
