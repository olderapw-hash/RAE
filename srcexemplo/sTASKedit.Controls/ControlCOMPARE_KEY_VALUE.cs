using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using tasks;

namespace sTASKedit.Controls;

public class ControlCOMPARE_KEY_VALUE : UserControl
{
	private COMPARE_KEY_VALUE compare_key_value = new COMPARE_KEY_VALUE();

	private IContainer components = null;

	private Label label_nLeftType;

	private Label label_lLeftNum;

	private Label label_nCompOper;

	private Label label_nRightType;

	private Label label_lRightNum;

	private TextBox textBox_lLeftNum;

	private TextBox textBox_lRightNum;

	private ComboBox comboBox_nLeftType;

	private ComboBox comboBox_nCompOper;

	private ComboBox comboBox_nRightType;

	public ControlCOMPARE_KEY_VALUE()
	{
		InitializeComponent();
		UpdateControl(new COMPARE_KEY_VALUE());
	}

	[CLSCompliant(false)]
	public void UpdateControl(COMPARE_KEY_VALUE Compare_Key_Value)
	{
		compare_key_value = Compare_Key_Value;
		comboBox_nLeftType.SelectedIndex = compare_key_value.nLeftType;
		textBox_lLeftNum.Text = compare_key_value.lLeftNum.ToString();
		comboBox_nCompOper.SelectedIndex = compare_key_value.nCompOper;
		comboBox_nRightType.SelectedIndex = compare_key_value.nRightType;
		textBox_lRightNum.Text = compare_key_value.lRightNum.ToString();
	}

	private void comboBox_nLeftType_SelectedIndexChanged(object sender, EventArgs e)
	{
		compare_key_value.nLeftType = comboBox_nLeftType.SelectedIndex;
	}

	private void textBox_lLeftNum_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_lLeftNum.Text))
		{
			textBox_lLeftNum.Text = "0";
		}
		if (int.TryParse(textBox_lLeftNum.Text, out var result))
		{
			compare_key_value.lLeftNum = result;
			return;
		}
		textBox_lLeftNum.Text = "0";
		compare_key_value.lLeftNum = 0;
	}

	private void comboBox_nCompOper_SelectedIndexChanged(object sender, EventArgs e)
	{
		compare_key_value.nCompOper = comboBox_nCompOper.SelectedIndex;
	}

	private void comboBox_nRightType_SelectedIndexChanged(object sender, EventArgs e)
	{
		compare_key_value.nRightType = comboBox_nRightType.SelectedIndex;
	}

	private void textBox_lRightNum_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_lRightNum.Text))
		{
			textBox_lRightNum.Text = "0";
		}
		if (int.TryParse(textBox_lRightNum.Text, out var result))
		{
			compare_key_value.lRightNum = result;
			return;
		}
		textBox_lRightNum.Text = "0";
		compare_key_value.lRightNum = 0;
	}

	public void SetLocalization()
	{
		string[] array = new string[2]
		{
			GlobalProgramData.TX(2510),
			GlobalProgramData.TX(2511)
		};
		string[] array2 = new string[4]
		{
			GlobalProgramData.TX(2520),
			GlobalProgramData.TX(2521),
			GlobalProgramData.TX(2522),
			GlobalProgramData.TX(2523)
		};
		label_nLeftType.Text = GlobalProgramData.TX(5041);
		comboBox_nLeftType.Items.Clear();
		ComboBox.ObjectCollection items = comboBox_nLeftType.Items;
		object[] items2 = array;
		items.AddRange(items2);
		label_lLeftNum.Text = GlobalProgramData.TX(5042);
		label_nCompOper.Text = GlobalProgramData.TX(5043);
		comboBox_nCompOper.Items.Clear();
		ComboBox.ObjectCollection items3 = comboBox_nCompOper.Items;
		items2 = array2;
		items3.AddRange(items2);
		label_nRightType.Text = GlobalProgramData.TX(5044);
		comboBox_nRightType.Items.Clear();
		ComboBox.ObjectCollection items4 = comboBox_nRightType.Items;
		items2 = array;
		items4.AddRange(items2);
		label_lRightNum.Text = GlobalProgramData.TX(5045);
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
		this.label_nLeftType = new System.Windows.Forms.Label();
		this.label_lLeftNum = new System.Windows.Forms.Label();
		this.label_nCompOper = new System.Windows.Forms.Label();
		this.label_nRightType = new System.Windows.Forms.Label();
		this.label_lRightNum = new System.Windows.Forms.Label();
		this.textBox_lLeftNum = new System.Windows.Forms.TextBox();
		this.textBox_lRightNum = new System.Windows.Forms.TextBox();
		this.comboBox_nLeftType = new System.Windows.Forms.ComboBox();
		this.comboBox_nCompOper = new System.Windows.Forms.ComboBox();
		this.comboBox_nRightType = new System.Windows.Forms.ComboBox();
		base.SuspendLayout();
		this.label_nLeftType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_nLeftType.Location = new System.Drawing.Point(0, 0);
		this.label_nLeftType.Name = "label_nLeftType";
		this.label_nLeftType.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_nLeftType.Size = new System.Drawing.Size(62, 20);
		this.label_nLeftType.TabIndex = 0;
		this.label_nLeftType.Text = "Left\u00a0Type";
		this.label_nLeftType.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_lLeftNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_lLeftNum.Location = new System.Drawing.Point(61, 0);
		this.label_lLeftNum.Name = "label_lLeftNum";
		this.label_lLeftNum.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_lLeftNum.Size = new System.Drawing.Size(62, 20);
		this.label_lLeftNum.TabIndex = 1;
		this.label_lLeftNum.Text = "Left\u00a0Num";
		this.label_lLeftNum.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_nCompOper.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_nCompOper.Location = new System.Drawing.Point(122, 0);
		this.label_nCompOper.Name = "label_nCompOper";
		this.label_nCompOper.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_nCompOper.Size = new System.Drawing.Size(62, 20);
		this.label_nCompOper.TabIndex = 2;
		this.label_nCompOper.Text = "Comp\u00a0Oper";
		this.label_nCompOper.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_nRightType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_nRightType.Location = new System.Drawing.Point(183, 0);
		this.label_nRightType.Name = "label_nRightType";
		this.label_nRightType.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_nRightType.Size = new System.Drawing.Size(62, 20);
		this.label_nRightType.TabIndex = 3;
		this.label_nRightType.Text = "Right\u00a0Type";
		this.label_nRightType.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_lRightNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_lRightNum.Location = new System.Drawing.Point(244, 0);
		this.label_lRightNum.Name = "label_lRightNum";
		this.label_lRightNum.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_lRightNum.Size = new System.Drawing.Size(62, 20);
		this.label_lRightNum.TabIndex = 4;
		this.label_lRightNum.Text = "Right\u00a0Num";
		this.label_lRightNum.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.textBox_lLeftNum.Location = new System.Drawing.Point(61, 18);
		this.textBox_lLeftNum.Multiline = true;
		this.textBox_lLeftNum.Name = "textBox_lLeftNum";
		this.textBox_lLeftNum.Size = new System.Drawing.Size(62, 21);
		this.textBox_lLeftNum.TabIndex = 6;
		this.textBox_lLeftNum.Leave += new System.EventHandler(textBox_lLeftNum_Leave);
		this.textBox_lRightNum.Location = new System.Drawing.Point(244, 18);
		this.textBox_lRightNum.Multiline = true;
		this.textBox_lRightNum.Name = "textBox_lRightNum";
		this.textBox_lRightNum.Size = new System.Drawing.Size(62, 21);
		this.textBox_lRightNum.TabIndex = 9;
		this.textBox_lRightNum.Leave += new System.EventHandler(textBox_lRightNum_Leave);
		this.comboBox_nLeftType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_nLeftType.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.comboBox_nLeftType.FormattingEnabled = true;
		this.comboBox_nLeftType.Items.AddRange(new object[2] { "Key", "Value" });
		this.comboBox_nLeftType.Location = new System.Drawing.Point(0, 18);
		this.comboBox_nLeftType.Name = "comboBox_nLeftType";
		this.comboBox_nLeftType.Size = new System.Drawing.Size(62, 21);
		this.comboBox_nLeftType.TabIndex = 5;
		this.comboBox_nLeftType.SelectedIndexChanged += new System.EventHandler(comboBox_nLeftType_SelectedIndexChanged);
		this.comboBox_nCompOper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_nCompOper.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.comboBox_nCompOper.FormattingEnabled = true;
		this.comboBox_nCompOper.Items.AddRange(new object[3] { ">", "==", "<" });
		this.comboBox_nCompOper.Location = new System.Drawing.Point(122, 18);
		this.comboBox_nCompOper.Name = "comboBox_nCompOper";
		this.comboBox_nCompOper.Size = new System.Drawing.Size(62, 21);
		this.comboBox_nCompOper.TabIndex = 7;
		this.comboBox_nCompOper.SelectedIndexChanged += new System.EventHandler(comboBox_nCompOper_SelectedIndexChanged);
		this.comboBox_nRightType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_nRightType.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.comboBox_nRightType.FormattingEnabled = true;
		this.comboBox_nRightType.Items.AddRange(new object[2] { "Key", "Value" });
		this.comboBox_nRightType.Location = new System.Drawing.Point(183, 18);
		this.comboBox_nRightType.Name = "comboBox_nRightType";
		this.comboBox_nRightType.Size = new System.Drawing.Size(62, 21);
		this.comboBox_nRightType.TabIndex = 8;
		this.comboBox_nRightType.SelectedIndexChanged += new System.EventHandler(comboBox_nRightType_SelectedIndexChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		base.Controls.Add(this.comboBox_nRightType);
		base.Controls.Add(this.comboBox_nCompOper);
		base.Controls.Add(this.comboBox_nLeftType);
		base.Controls.Add(this.textBox_lRightNum);
		base.Controls.Add(this.textBox_lLeftNum);
		base.Controls.Add(this.label_lRightNum);
		base.Controls.Add(this.label_nRightType);
		base.Controls.Add(this.label_nCompOper);
		base.Controls.Add(this.label_lLeftNum);
		base.Controls.Add(this.label_nLeftType);
		this.MinimumSize = new System.Drawing.Size(308, 41);
		base.Name = "ControlCOMPARE_KEY_VALUE";
		base.Size = new System.Drawing.Size(308, 41);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
