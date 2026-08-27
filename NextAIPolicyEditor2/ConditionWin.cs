using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public class ConditionWin : Form
{
	private CTriggerDataCondition ctdc;

	private MainForm f;

	private ConditionWin cw;

	private new bool OnLoad = true;

	private IContainer components = null;

	private Button SubConditionRight;

	private Button SubConditionLeft;

	private Label rootcondition_left_txt2;

	private TextBox rootcondition_left_param2;

	private Label rootcondition_left_txt1;

	private TextBox rootcondition_left_param1;

	private Label rootcondition_right_txt2;

	private TextBox rootcondition_right_param2;

	private Label rootcondition_right_txt1;

	private TextBox rootcondition_right_param1;

	private Label rootcondition_txt2;

	private TextBox rootcondition_param2;

	private Label rootcondition_txt1;

	private TextBox rootcondition_param1;

	private ComboBox rootcondition_right;

	private ComboBox rootcondition_left;

	private ComboBox rootcondition_center;

	public ConditionWin(ref CTriggerDataCondition ctdc, MainForm f, ConditionWin cw)
	{
		this.ctdc = ctdc;
		this.f = f;
		this.cw = cw;
		InitializeComponent();
		rootcondition_center.DropDownStyle = ComboBoxStyle.DropDownList;
		rootcondition_left.DropDownStyle = ComboBoxStyle.DropDownList;
		rootcondition_right.DropDownStyle = ComboBoxStyle.DropDownList;
		for (int i = 0; i < 27; i++)
		{
			rootcondition_center.Items.Add(Lang.Translate(Conditions.GetInfo(i).Name));
		}
		for (int j = 0; j < Conditions.Non_central().Length; j++)
		{
			string item = Lang.Translate(Conditions.GetInfo(Conditions.Non_central()[j]).Name);
			rootcondition_right.Items.Add(item);
			rootcondition_left.Items.Add(item);
		}
		rootcondition_right.Items.Add(Lang.Translate("cond_subcondition"));
		rootcondition_left.Items.Add(Lang.Translate("cond_subcondition"));
		foreach (Control control in base.Controls)
		{
			string value = Lang.Translate(control.Name);
			if (!string.IsNullOrEmpty(value))
			{
				control.Text = value;
			}
		}
		LoadCondition();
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

	public void LoadCondition()
	{
		OnLoad = true;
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
		if (ctdc.Type <= 2)
		{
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
			if (ctdc.Type == 1)
			{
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
		}
		OnLoad = false;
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

	private void SaveData(object sender, EventArgs e)
	{
		if (OnLoad)
		{
			return;
		}
		Control control = sender as Control;
		int num = 0;
		try
		{
			switch (control.Name)
			{
			case "rootcondition_center":
				ctdc.OperID = rootcondition_center.SelectedIndex;
				ctdc.Value = Conditions.CreateEmptyCondition(rootcondition_center.SelectedIndex);
				ctdc.Type = Conditions.GetTypeByID(rootcondition_center.SelectedIndex);
				Conditions.SetSubnoteByID(ref ctdc);
				LoadCondition();
				break;
			case "rootcondition_left":
				num = Array.IndexOf(Conditions.Non_central(), rootcondition_left.SelectedIndex);
				ctdc.ConditionLeft.OperID = num;
				ctdc.ConditionLeft.Value = Conditions.CreateEmptyCondition(num);
				ctdc.ConditionLeft.Type = Conditions.GetTypeByID(num);
				Conditions.SetSubnoteByID(ref ctdc.ConditionLeft);
				LoadCondition();
				break;
			case "rootcondition_right":
				num = Array.IndexOf(Conditions.Non_central(), rootcondition_right.SelectedIndex);
				ctdc.ConditionRight.OperID = num;
				ctdc.ConditionRight.Value = Conditions.CreateEmptyCondition(num);
				ctdc.ConditionRight.Type = Conditions.GetTypeByID(num);
				Conditions.SetSubnoteByID(ref ctdc.ConditionRight);
				LoadCondition();
				break;
			case "rootcondition_left_param1":
			case "rootcondition_left_param2":
				ctdc.ConditionLeft.Value = Conditions.Write(new object[2] { rootcondition_left_param1.Text, rootcondition_left_param2.Text }, Array.IndexOf(Conditions.Non_central(), rootcondition_left.SelectedIndex));
				break;
			case "rootcondition_param1":
			case "rootcondition_param2":
				ctdc.Value = Conditions.Write(new object[2] { rootcondition_param1.Text, rootcondition_param2.Text }, rootcondition_center.SelectedIndex);
				break;
			case "rootcondition_right_param1":
			case "rootcondition_right_param2":
				ctdc.ConditionRight.Value = Conditions.Write(new object[2] { rootcondition_right_param1.Text, rootcondition_right_param2.Text }, Array.IndexOf(Conditions.Non_central(), rootcondition_right.SelectedIndex));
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

	private void SubConditionLeft_Click(object sender, EventArgs e)
	{
		ConditionWin conditionWin = new ConditionWin(ref ctdc.ConditionLeft, null, this);
		conditionWin.Show();
	}

	private void SubConditionRight_Click(object sender, EventArgs e)
	{
		ConditionWin conditionWin = new ConditionWin(ref ctdc.ConditionRight, null, this);
		conditionWin.Show();
	}

	private void ConditionWin_FormClosed(object sender, FormClosedEventArgs e)
	{
		ctdc.ConditionLeft.Value = Conditions.Write(new object[2] { rootcondition_left_param1.Text, rootcondition_left_param2.Text }, Array.IndexOf(Conditions.Non_central(), rootcondition_left.SelectedIndex));
		ctdc.Value = Conditions.Write(new object[2] { rootcondition_param1.Text, rootcondition_param2.Text }, rootcondition_center.SelectedIndex);
		ctdc.ConditionRight.Value = Conditions.Write(new object[2] { rootcondition_right_param1.Text, rootcondition_right_param2.Text }, Array.IndexOf(Conditions.Non_central(), rootcondition_right.SelectedIndex));
		if (cw != null)
		{
			cw.LoadCondition();
		}
		if (f != null)
		{
			f.LoadCondition(f.ai.controllers[f.triggers_list.SelectedIndex].CTD[f.controllers_list.SelectedIndex].rootConditon);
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
		base.SuspendLayout();
		this.SubConditionRight.Location = new System.Drawing.Point(266, 192);
		this.SubConditionRight.Name = "SubConditionRight";
		this.SubConditionRight.Size = new System.Drawing.Size(121, 23);
		this.SubConditionRight.TabIndex = 35;
		this.SubConditionRight.Text = "Nested Condition";
		this.SubConditionRight.UseVisualStyleBackColor = true;
		this.SubConditionRight.Visible = false;
		this.SubConditionRight.Click += new System.EventHandler(SubConditionRight_Click);
		this.SubConditionLeft.Location = new System.Drawing.Point(12, 192);
		this.SubConditionLeft.Name = "SubConditionLeft";
		this.SubConditionLeft.Size = new System.Drawing.Size(121, 23);
		this.SubConditionLeft.TabIndex = 34;
		this.SubConditionLeft.Text = "Nested Condition";
		this.SubConditionLeft.UseVisualStyleBackColor = true;
		this.SubConditionLeft.Visible = false;
		this.SubConditionLeft.Click += new System.EventHandler(SubConditionLeft_Click);
		this.rootcondition_left_txt2.Location = new System.Drawing.Point(12, 142);
		this.rootcondition_left_txt2.Name = "rootcondition_left_txt2";
		this.rootcondition_left_txt2.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_left_txt2.TabIndex = 33;
		this.rootcondition_left_txt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_left_txt2.Visible = false;
		this.rootcondition_left_param2.Location = new System.Drawing.Point(12, 166);
		this.rootcondition_left_param2.MaxLength = 32767;
		this.rootcondition_left_param2.Name = "rootcondition_left_param2";
		this.rootcondition_left_param2.Size = new System.Drawing.Size(121, 20);
		this.rootcondition_left_param2.TabIndex = 32;
		this.rootcondition_left_param2.Visible = false;
		this.rootcondition_left_param2.TextChanged += new System.EventHandler(SaveData);
		this.rootcondition_left_txt1.Location = new System.Drawing.Point(12, 95);
		this.rootcondition_left_txt1.Name = "rootcondition_left_txt1";
		this.rootcondition_left_txt1.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_left_txt1.TabIndex = 31;
		this.rootcondition_left_txt1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_left_txt1.Visible = false;
		this.rootcondition_left_param1.Location = new System.Drawing.Point(12, 119);
		this.rootcondition_left_param1.MaxLength = 32767;
		this.rootcondition_left_param1.Name = "rootcondition_left_param1";
		this.rootcondition_left_param1.Size = new System.Drawing.Size(121, 20);
		this.rootcondition_left_param1.TabIndex = 30;
		this.rootcondition_left_param1.Visible = false;
		this.rootcondition_left_param1.TextChanged += new System.EventHandler(SaveData);
		this.rootcondition_right_txt2.Location = new System.Drawing.Point(266, 142);
		this.rootcondition_right_txt2.Name = "rootcondition_right_txt2";
		this.rootcondition_right_txt2.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_right_txt2.TabIndex = 29;
		this.rootcondition_right_txt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_right_txt2.Visible = false;
		this.rootcondition_right_param2.Location = new System.Drawing.Point(266, 166);
		this.rootcondition_right_param2.MaxLength = 32767;
		this.rootcondition_right_param2.Name = "rootcondition_right_param2";
		this.rootcondition_right_param2.Size = new System.Drawing.Size(121, 20);
		this.rootcondition_right_param2.TabIndex = 28;
		this.rootcondition_right_param2.Visible = false;
		this.rootcondition_right_param2.TextChanged += new System.EventHandler(SaveData);
		this.rootcondition_right_txt1.Location = new System.Drawing.Point(266, 95);
		this.rootcondition_right_txt1.Name = "rootcondition_right_txt1";
		this.rootcondition_right_txt1.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_right_txt1.TabIndex = 27;
		this.rootcondition_right_txt1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_right_txt1.Visible = false;
		this.rootcondition_right_param1.Location = new System.Drawing.Point(266, 119);
		this.rootcondition_right_param1.MaxLength = 32767;
		this.rootcondition_right_param1.Name = "rootcondition_right_param1";
		this.rootcondition_right_param1.Size = new System.Drawing.Size(121, 20);
		this.rootcondition_right_param1.TabIndex = 26;
		this.rootcondition_right_param1.Visible = false;
		this.rootcondition_right_param1.TextChanged += new System.EventHandler(SaveData);
		this.rootcondition_txt2.Location = new System.Drawing.Point(139, 142);
		this.rootcondition_txt2.Name = "rootcondition_txt2";
		this.rootcondition_txt2.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_txt2.TabIndex = 25;
		this.rootcondition_txt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_txt2.Visible = false;
		this.rootcondition_param2.Location = new System.Drawing.Point(139, 166);
		this.rootcondition_param2.MaxLength = 32767;
		this.rootcondition_param2.Name = "rootcondition_param2";
		this.rootcondition_param2.Size = new System.Drawing.Size(121, 20);
		this.rootcondition_param2.TabIndex = 24;
		this.rootcondition_param2.Visible = false;
		this.rootcondition_param2.TextChanged += new System.EventHandler(SaveData);
		this.rootcondition_txt1.Location = new System.Drawing.Point(139, 95);
		this.rootcondition_txt1.Name = "rootcondition_txt1";
		this.rootcondition_txt1.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_txt1.TabIndex = 23;
		this.rootcondition_txt1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.rootcondition_txt1.Visible = false;
		this.rootcondition_param1.Location = new System.Drawing.Point(139, 119);
		this.rootcondition_param1.MaxLength = 32767;
		this.rootcondition_param1.Name = "rootcondition_param1";
		this.rootcondition_param1.Size = new System.Drawing.Size(121, 20);
		this.rootcondition_param1.TabIndex = 22;
		this.rootcondition_param1.Visible = false;
		this.rootcondition_param1.TextChanged += new System.EventHandler(SaveData);
		this.rootcondition_right.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.rootcondition_right.FormattingEnabled = true;
		this.rootcondition_right.Location = new System.Drawing.Point(266, 63);
		this.rootcondition_right.Name = "rootcondition_right";
		this.rootcondition_right.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_right.TabIndex = 21;
		this.rootcondition_right.Visible = false;
		this.rootcondition_right.SelectedIndexChanged += new System.EventHandler(SaveData);
		this.rootcondition_left.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.rootcondition_left.FormattingEnabled = true;
		this.rootcondition_left.Location = new System.Drawing.Point(12, 63);
		this.rootcondition_left.Name = "rootcondition_left";
		this.rootcondition_left.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_left.TabIndex = 20;
		this.rootcondition_left.Visible = false;
		this.rootcondition_left.SelectedIndexChanged += new System.EventHandler(SaveData);
		this.rootcondition_center.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.rootcondition_center.FormattingEnabled = true;
		this.rootcondition_center.Location = new System.Drawing.Point(139, 63);
		this.rootcondition_center.Name = "rootcondition_center";
		this.rootcondition_center.Size = new System.Drawing.Size(121, 21);
		this.rootcondition_center.TabIndex = 19;
		this.rootcondition_center.SelectedIndexChanged += new System.EventHandler(SaveData);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(400, 250);
		base.Controls.Add(this.SubConditionRight);
		base.Controls.Add(this.SubConditionLeft);
		base.Controls.Add(this.rootcondition_left_txt2);
		base.Controls.Add(this.rootcondition_left_param2);
		base.Controls.Add(this.rootcondition_left_txt1);
		base.Controls.Add(this.rootcondition_left_param1);
		base.Controls.Add(this.rootcondition_right_txt2);
		base.Controls.Add(this.rootcondition_right_param2);
		base.Controls.Add(this.rootcondition_right_txt1);
		base.Controls.Add(this.rootcondition_right_param1);
		base.Controls.Add(this.rootcondition_txt2);
		base.Controls.Add(this.rootcondition_param2);
		base.Controls.Add(this.rootcondition_txt1);
		base.Controls.Add(this.rootcondition_param1);
		base.Controls.Add(this.rootcondition_right);
		base.Controls.Add(this.rootcondition_left);
		base.Controls.Add(this.rootcondition_center);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(400, 250);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(400, 250);
		base.Name = "ConditionWin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Condition Editor";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(ConditionWin_FormClosed);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
