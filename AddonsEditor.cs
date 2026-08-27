using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class AddonsEditor : Form
{
	private class ADDON
	{
		public int id;

		public float probability;

		public ADDON(int _id)
		{
			id = _id;
			probability = 0f;
		}

		public ADDON(int _id, float _probability)
		{
			id = _id;
			probability = _probability;
		}

		public ADDON()
		{
			probability = 0f;
		}

		public ADDON Clone()
		{
			return new ADDON(id, probability);
		}
	}

	private ADDON[] current_addons;

	private ADDON[] craft_addons;

	private ADDON[] drop_addons;

	private ADDON[] unique_addons;

	private float[] addonscount_probs;

	private float uniqueaddon_prob;

	private float[] craft_socketscount_probs;

	private float[] drop_socketscount_probs;

	private eListCollection eLC;

	private CommonStorage CStorage;

	private bool dontchange;

	private bool IsScroller;

	private TrackBar ScrollingProbability;

	private Button cmdok;

	private Button cmdcancel;

	private Button cmdSort;

	private CheckBox chkAutoSort;

	private ToolTip toolTip;

	private ITEMPOS ItemPos;

	private CheckBox Fix_socket4;

	private NumericUpDown probability_socket4;

	private TrackBar probability_socket4scroll;

	private Label label_socket4;

	private CheckBox Fix_socket3;

	private CheckBox Fix_socket2;

	private CheckBox Fix_socket1;

	private CheckBox Fix_socket0;

	private NumericUpDown probability_socket3;

	private TrackBar probability_socket3scroll;

	private Label label_socket3;

	private NumericUpDown probability_socket2;

	private TrackBar probability_socket2scroll;

	private Label label_socket2;

	private NumericUpDown probability_socket1;

	private TrackBar probability_socket1scroll;

	private Label label_socket1;

	private NumericUpDown probability_socket0;

	private TrackBar probability_socket0scroll;

	private Label label_socket0;

	private CheckBox Fix_addon4;

	private NumericUpDown probability_addon4;

	private TrackBar probability_addon4scroll;

	private Label label_addon4;

	private CheckBox Fix_addon3;

	private CheckBox Fix_addon2;

	private CheckBox Fix_addon1;

	private NumericUpDown probability_addon3;

	private TrackBar probability_addon3scroll;

	private Label label7;

	private NumericUpDown probability_addon2;

	private TrackBar probability_addon2scroll;

	private Label label8;

	private NumericUpDown probability_addon1;

	private TrackBar probability_addon1scroll;

	private Label label9;

	private NumericUpDown probability_addon0;

	private TrackBar probability_addon0scroll;

	private Label label10;

	private Label label11;

	private ComboBox cmbSocketsCountTarget;

	private ComboBox cmbFixedSockets;

	private Button cmdFixedSockets;

	private NumericUpDown probability_uniqueaddon;

	private Label label_uniqueaddon;

	private Label label13;

	private Label label14;

	private ComboBox cmbAddonsTarget;

	private TrackBar probability_uniqueaddon_trackbar;

	private CheckBox Fix_addon0;

	private Button cmdCopyCraftToDrop;

	private NumericUpDown CurrentID;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewTextBoxColumn clmAddonName;

	private DataGridViewTextBoxColumn clmProbability;

	private DataGridViewImageColumn clmProbGraphical;

	private DataGridViewCheckBoxColumn clmFixate;

	private Button cmdSetEqualsProbs;

	private SettingsClass Settings;

	private CheckBox Fix_addon5;

	private NumericUpDown probability_addon5;

	private TrackBar probability_addon5scroll;

	private Label label_addon5;

	private int addon4_f = 0;

	private int addon5_f = 0;

	private DataGridView dgwAddonsList;

	private NumericUpDown CurrentProbability;

	private TrackBar CurrentProbabilityScroll;

	private Button cmdAdd;

	private Label CommonProbability;

	private Button cmdDel;

	private NumericUpDown newaddonid;

	private IContainer components;

	public AddonsEditor(ITEMPOS _ItemPos, int AddonsTarget, eListCollection ref_eLC, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgwAddonsList, value: true);
			Settings = CommonStorage.Profile;
			ItemPos = _ItemPos;
			eLC = ref_eLC;
			CStorage = ref_CStorage;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (_ItemPos == null)
			{
				return;
			}
			IsScroller = false;
			dontchange = true;
			int l = ItemPos.l;
			int num = (addon4_f = eLC.Lists[l].get_fields("probability_addon_num4"));
			l = 4;
			int l2;
			if (num > 0)
			{
				l = 5;
				l2 = ItemPos.l;
				eList eList2 = eLC.Lists[l2];
				addon5_f = eList2.get_fields("probability_addon_num5");
			}
			else
			{
				label_addon4.Enabled = false;
				probability_addon4.Enabled = false;
				probability_addon4scroll.Enabled = false;
				Fix_addon4.Enabled = false;
			}
			if (addon5_f > 0)
			{
				l++;
			}
			else
			{
				label_addon5.Enabled = false;
				probability_addon5.Enabled = false;
				probability_addon5scroll.Enabled = false;
				Fix_addon5.Enabled = false;
			}
			float[] array = (addonscount_probs = new float[l]);
			l2 = 0;
			int l3;
			string text;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					int num2 = l2;
					l = ItemPos.l;
					eList eList3 = eLC.Lists[l];
					text = "probability_addon_num";
					ITEMPOS itemPos = ItemPos;
					l = itemPos.e;
					l3 = itemPos.l;
					float valueF = eLC.GetValueF(l3, l, eList3.get_fields(text + num2));
					addonscount_probs[l2] = valueF;
					l2++;
				}
				while (l2 < (nint)addonscount_probs.LongLength);
			}
			l3 = 0;
			text = eLC.Lists[ItemPos.l].uListName;
			if (text == "WEAPON_ESSENCE")
			{
				l3 = 3;
				label_socket3.Enabled = false;
				probability_socket3.Enabled = false;
				probability_socket3scroll.Enabled = false;
				Fix_socket3.Enabled = false;
				label_socket4.Enabled = false;
				probability_socket4.Enabled = false;
				probability_socket4scroll.Enabled = false;
				Fix_socket4.Enabled = false;
				int l4 = ItemPos.l;
				eList eList4 = eLC.Lists[l4];
				ITEMPOS itemPos2 = ItemPos;
				l4 = itemPos2.e;
				int l5 = itemPos2.l;
				if ((uniqueaddon_prob = eLC.GetValueF(l5, l4, eList4.get_fields("probability_unique"))) > 1f)
				{
					uniqueaddon_prob = 1f;
				}
				decimal value = (decimal)uniqueaddon_prob;
				probability_uniqueaddon.Value = value;
				decimal num3 = 10000000m;
				decimal num4 = (decimal)uniqueaddon_prob * num3;
				probability_uniqueaddon_trackbar.Value = (int)num4;
			}
			else
			{
				label_uniqueaddon.Enabled = false;
				probability_uniqueaddon.Enabled = false;
				probability_uniqueaddon_trackbar.Enabled = false;
				switch (text)
				{
				case "DECORATION_ESSENCE":
					l3 = 0;
					cmbSocketsCountTarget.Enabled = false;
					label_socket0.Enabled = false;
					probability_socket0.Enabled = false;
					probability_socket0scroll.Enabled = false;
					Fix_socket0.Enabled = false;
					label_socket1.Enabled = false;
					probability_socket1.Enabled = false;
					probability_socket1scroll.Enabled = false;
					Fix_socket1.Enabled = false;
					label_socket2.Enabled = false;
					probability_socket2.Enabled = false;
					probability_socket2scroll.Enabled = false;
					Fix_socket2.Enabled = false;
					label_socket3.Enabled = false;
					probability_socket3.Enabled = false;
					probability_socket3scroll.Enabled = false;
					Fix_socket3.Enabled = false;
					label_socket4.Enabled = false;
					probability_socket4.Enabled = false;
					probability_socket4scroll.Enabled = false;
					Fix_socket4.Enabled = false;
					break;
				case "ARMOR_ESSENCE":
				case "NEW_ARMOR_ESSENCE":
					l3 = 5;
					break;
				}
			}
			craft_socketscount_probs = new float[l3];
			drop_socketscount_probs = new float[l3];
			InitializeFixedSocketsUi(l3);
			int num5 = 0;
			int l7;
			if (0 < l3)
			{
				do
				{
					int num6 = num5;
					int l6 = ItemPos.l;
					eList eList5 = eLC.Lists[l6];
					string text2 = "drop_probability_socket";
					ITEMPOS itemPos3 = ItemPos;
					l6 = itemPos3.e;
					l7 = itemPos3.l;
					float valueF2 = eLC.GetValueF(l7, l6, eList5.get_fields(text2 + num6));
					drop_socketscount_probs[num5] = valueF2;
					int num7 = num5;
					l7 = ItemPos.l;
					eList5 = eLC.Lists[l7];
					text2 = "make_probability_socket";
					itemPos3 = ItemPos;
					l7 = itemPos3.e;
					l6 = itemPos3.l;
					float valueF3 = eLC.GetValueF(l6, l7, eList5.get_fields(text2 + num7));
					craft_socketscount_probs[num5] = valueF3;
					num5++;
				}
				while (num5 < l3);
			}
			l7 = 0;
			if (0 < (nint)addonscount_probs.LongLength)
			{
				do
				{
					float[] array2 = addonscount_probs;
					if (array2[l7] > 1f)
					{
						array2[l7] = 1f;
					}
					decimal value2 = (decimal)addonscount_probs[l7];
					string text3 = "probability_addon";
					((NumericUpDown)base.Controls[text3 + l7]).Value = value2;
					decimal num8 = 10000000m;
					decimal num9 = (decimal)addonscount_probs[l7] * num8;
					text3 = "scroll";
					string text4 = "probability_addon";
					((TrackBar)base.Controls[string.Concat(text4 + l7, text3)]).Value = (int)num9;
					l7++;
				}
				while (l7 < (nint)addonscount_probs.LongLength);
			}
			craft_addons = new ADDON[0];
			drop_addons = new ADDON[0];
			unique_addons = new ADDON[0];
			l7 = ItemPos.l;
			int num10 = eLC.Lists[l7].get_fields("addons_1_id_addon");
			int num11 = eLC.Lists[l7].get_fields("rands_1_id_rand");
			int num12 = num10;
			eList eList6 = eLC.Lists[l7];
			eList eList7;
			if (num10 <= eList6.get_fields("addons_32_id_addon"))
			{
				do
				{
					ITEMPOS itemPos4 = ItemPos;
					num10 = eLC.GetValueI(itemPos4.l, itemPos4.e, num12);
					if (num10 != 0)
					{
						Array.Resize(ref craft_addons, (int)((nint)craft_addons.LongLength + 1));
						ADDON[] array3 = craft_addons;
						int num13 = (int)((nint)array3.LongLength - 1);
						array3[num13] = new ADDON();
						ADDON[] array4 = craft_addons;
						array4[(nint)array4.LongLength - 1].id = num10;
						itemPos4 = ItemPos;
						float valueF4 = eLC.GetValueF(itemPos4.l, itemPos4.e, num12 + 1);
						ADDON[] array5 = craft_addons;
						array5[(nint)array5.LongLength - 1].probability = valueF4;
						ADDON[] array6 = craft_addons;
						ADDON aDDON = array6[(nint)array6.LongLength - 1];
						if (aDDON.probability > 1f)
						{
							aDDON.probability = 1f;
						}
						ADDON[] array7 = craft_addons;
						aDDON = array7[(nint)array7.LongLength - 1];
						if (aDDON.probability < 0f)
						{
							aDDON.probability = 0f;
						}
					}
					num12 += 2;
					eList7 = eLC.Lists[l7];
				}
				while (num12 <= eList7.get_fields("addons_32_id_addon"));
			}
			int num14 = num11;
			eList7 = eLC.Lists[l7];
			if (num11 <= eList7.get_fields("rands_32_id_rand"))
			{
				eList eList8;
				do
				{
					ITEMPOS itemPos5 = ItemPos;
					int valueI = eLC.GetValueI(itemPos5.l, itemPos5.e, num14);
					if (valueI != 0)
					{
						Array.Resize(ref drop_addons, (int)((nint)drop_addons.LongLength + 1));
						ADDON[] array8 = drop_addons;
						int num15 = (int)((nint)array8.LongLength - 1);
						array8[num15] = new ADDON();
						ADDON[] array9 = drop_addons;
						array9[(nint)array9.LongLength - 1].id = valueI;
						itemPos5 = ItemPos;
						float valueF5 = eLC.GetValueF(itemPos5.l, itemPos5.e, num14 + 1);
						ADDON[] array10 = drop_addons;
						array10[(nint)array10.LongLength - 1].probability = valueF5;
						ADDON[] array11 = drop_addons;
						ADDON aDDON2 = array11[(nint)array11.LongLength - 1];
						if (aDDON2.probability > 1f)
						{
							aDDON2.probability = 1f;
						}
						ADDON[] array12 = drop_addons;
						aDDON2 = array12[(nint)array12.LongLength - 1];
						if (aDDON2.probability < 0f)
						{
							aDDON2.probability = 0f;
						}
					}
					num14 += 2;
					eList8 = eLC.Lists[l7];
				}
				while (num14 <= eList8.get_fields("rands_32_id_rand"));
			}
			if (text == "WEAPON_ESSENCE")
			{
				int num16 = eLC.Lists[l7].get_fields("uniques_1_id_unique");
				int num17 = eLC.Lists[l7].get_fields("hides_16_id_hide");
				if (num17 < 0)
				{
					num17 = eLC.Lists[l7].get_fields("uniques_16_id_unique");
				}
				int num18 = num16;
				if (num16 <= num17)
				{
					do
					{
						ITEMPOS itemPos6 = ItemPos;
						num16 = eLC.GetValueI(itemPos6.l, itemPos6.e, num18);
						if (num16 != 0)
						{
							Array.Resize(ref unique_addons, (int)((nint)unique_addons.LongLength + 1));
							ADDON[] array13 = unique_addons;
							int num19 = (int)((nint)array13.LongLength - 1);
							array13[num19] = new ADDON();
							ADDON[] array14 = unique_addons;
							array14[(nint)array14.LongLength - 1].id = num16;
							itemPos6 = ItemPos;
							float valueF6 = eLC.GetValueF(itemPos6.l, itemPos6.e, num18 + 1);
							ADDON[] array15 = unique_addons;
							array15[(nint)array15.LongLength - 1].probability = valueF6;
							ADDON[] array16 = unique_addons;
							ADDON aDDON3 = array16[(nint)array16.LongLength - 1];
							if (aDDON3.probability > 1f)
							{
								aDDON3.probability = 1f;
							}
							ADDON[] array17 = unique_addons;
							aDDON3 = array17[(nint)array17.LongLength - 1];
							if (aDDON3.probability < 0f)
							{
								aDDON3.probability = 0f;
							}
						}
						num18 += 2;
					}
					while (num18 <= num17);
				}
			}
			string settingName = "SocketsCountTarget";
			string section = "AddonsEditor";
			settingName = Settings.GetSetting(section, settingName, "");
			if (settingName == "1")
			{
				cmbSocketsCountTarget.SelectedIndex = 1;
			}
			else if (settingName == "2")
			{
				cmbSocketsCountTarget.SelectedIndex = 2;
			}
			else
			{
				cmbSocketsCountTarget.SelectedIndex = 0;
			}
			settingName = "AddonsTarget";
			section = "AddonsEditor";
			settingName = Settings.GetSetting(section, settingName, "");
			if (AddonsTarget == -1)
			{
				if (global::RSGlobal.RSGlobal.IsUIntFast(settingName))
				{
					int num20 = Convert.ToInt32(settingName);
					if ((uint)num20 <= 2u)
					{
						AddonsTarget = num20;
						if (num20 != -1)
						{
							goto IL_0db0;
						}
					}
				}
				AddonsTarget = 0;
			}
			goto IL_0db0;
			IL_0db0:
			if (ItemPos.l != 3)
			{
				AddonsTarget = ((AddonsTarget != 2) ? AddonsTarget : 0);
				cmbAddonsTarget.Items.RemoveAt(2);
			}
			cmbAddonsTarget.SelectedIndex = AddonsTarget;
			settingName = "AutoSort";
			section = "AddonsEditor";
			if (Settings.GetSetting(section, settingName, "") == "True")
			{
				chkAutoSort.Checked = true;
			}
			dontchange = false;
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void InitializeFixedSocketsUi(int socketOptions)
	{
		cmbSocketsCountTarget.Items.Clear();
		cmbSocketsCountTarget.Items.AddRange(new object[] { "Slots ao fabricar", "Slots ao derrubar", "Fabricar e derrubar" });

		cmbFixedSockets = new ComboBox
		{
			Name = "cmbFixedSockets",
			DropDownStyle = ComboBoxStyle.DropDownList,
			Location = new Point(548, 158),
			Size = new Size(105, 22),
			Enabled = socketOptions > 0
		};
		for (int i = 0; i < socketOptions; i++) cmbFixedSockets.Items.Add(i + " slots");
		if (cmbFixedSockets.Items.Count > 0) cmbFixedSockets.SelectedIndex = Math.Min(2, cmbFixedSockets.Items.Count - 1);

		cmdFixedSockets = new Button
		{
			Name = "cmdFixedSockets",
			Text = "Fixar quantidade de slots",
			Location = new Point(659, 157),
			Size = new Size(197, 24),
			Enabled = socketOptions > 0,
			UseVisualStyleBackColor = true
		};
		cmdFixedSockets.Click += delegate { SetFixedSocketCount(cmbFixedSockets.SelectedIndex); };
		Controls.Add(cmbFixedSockets);
		Controls.Add(cmdFixedSockets);
		cmbFixedSockets.BringToFront();
		cmdFixedSockets.BringToFront();
	}

	private void SetFixedSocketCount(int socketCount)
	{
		if (socketCount < 0 || socketCount >= craft_socketscount_probs.Length) return;
		for (int i = 0; i < craft_socketscount_probs.Length; i++)
		{
			float probability = i == socketCount ? 1f : 0f;
			craft_socketscount_probs[i] = probability;
			drop_socketscount_probs[i] = probability;
			NumericUpDown numeric = Controls["probability_socket" + i] as NumericUpDown;
			TrackBar track = Controls["probability_socket" + i + "scroll"] as TrackBar;
			CheckBox fix = Controls["Fix_socket" + i] as CheckBox;
			if (numeric != null) numeric.Value = (decimal)probability;
			if (track != null) track.Value = probability > 0f ? track.Maximum : track.Minimum;
			if (fix != null) fix.Checked = true;
		}
		cmbSocketsCountTarget.SelectedIndex = 2;
		MessageBox.Show(socketCount + " slots foram fixados em 100% para fabricação e drop.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddonsEditor));
		this.dgwAddonsList = new System.Windows.Forms.DataGridView();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmAddonName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmProbability = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmProbGraphical = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmFixate = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.CurrentProbability = new System.Windows.Forms.NumericUpDown();
		this.CurrentProbabilityScroll = new System.Windows.Forms.TrackBar();
		this.CurrentID = new System.Windows.Forms.NumericUpDown();
		this.cmdAdd = new System.Windows.Forms.Button();
		this.CommonProbability = new System.Windows.Forms.Label();
		this.cmdDel = new System.Windows.Forms.Button();
		this.newaddonid = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdSort = new System.Windows.Forms.Button();
		this.chkAutoSort = new System.Windows.Forms.CheckBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.Fix_socket4 = new System.Windows.Forms.CheckBox();
		this.Fix_socket3 = new System.Windows.Forms.CheckBox();
		this.Fix_socket2 = new System.Windows.Forms.CheckBox();
		this.Fix_socket1 = new System.Windows.Forms.CheckBox();
		this.Fix_socket0 = new System.Windows.Forms.CheckBox();
		this.Fix_addon4 = new System.Windows.Forms.CheckBox();
		this.Fix_addon3 = new System.Windows.Forms.CheckBox();
		this.Fix_addon2 = new System.Windows.Forms.CheckBox();
		this.Fix_addon1 = new System.Windows.Forms.CheckBox();
		this.Fix_addon0 = new System.Windows.Forms.CheckBox();
		this.probability_addon4 = new System.Windows.Forms.NumericUpDown();
		this.label_addon4 = new System.Windows.Forms.Label();
		this.label_uniqueaddon = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.cmdCopyCraftToDrop = new System.Windows.Forms.Button();
		this.Fix_addon5 = new System.Windows.Forms.CheckBox();
		this.probability_addon5 = new System.Windows.Forms.NumericUpDown();
		this.label_addon5 = new System.Windows.Forms.Label();
		this.probability_socket4 = new System.Windows.Forms.NumericUpDown();
		this.probability_socket4scroll = new System.Windows.Forms.TrackBar();
		this.label_socket4 = new System.Windows.Forms.Label();
		this.probability_socket3 = new System.Windows.Forms.NumericUpDown();
		this.probability_socket3scroll = new System.Windows.Forms.TrackBar();
		this.label_socket3 = new System.Windows.Forms.Label();
		this.probability_socket2 = new System.Windows.Forms.NumericUpDown();
		this.probability_socket2scroll = new System.Windows.Forms.TrackBar();
		this.label_socket2 = new System.Windows.Forms.Label();
		this.probability_socket1 = new System.Windows.Forms.NumericUpDown();
		this.probability_socket1scroll = new System.Windows.Forms.TrackBar();
		this.label_socket1 = new System.Windows.Forms.Label();
		this.probability_socket0 = new System.Windows.Forms.NumericUpDown();
		this.probability_socket0scroll = new System.Windows.Forms.TrackBar();
		this.label_socket0 = new System.Windows.Forms.Label();
		this.probability_addon4scroll = new System.Windows.Forms.TrackBar();
		this.probability_addon3 = new System.Windows.Forms.NumericUpDown();
		this.probability_addon3scroll = new System.Windows.Forms.TrackBar();
		this.label7 = new System.Windows.Forms.Label();
		this.probability_addon2 = new System.Windows.Forms.NumericUpDown();
		this.probability_addon2scroll = new System.Windows.Forms.TrackBar();
		this.label8 = new System.Windows.Forms.Label();
		this.probability_addon1 = new System.Windows.Forms.NumericUpDown();
		this.probability_addon1scroll = new System.Windows.Forms.TrackBar();
		this.label9 = new System.Windows.Forms.Label();
		this.probability_addon0 = new System.Windows.Forms.NumericUpDown();
		this.probability_addon0scroll = new System.Windows.Forms.TrackBar();
		this.label10 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.cmbSocketsCountTarget = new System.Windows.Forms.ComboBox();
		this.probability_uniqueaddon = new System.Windows.Forms.NumericUpDown();
		this.label13 = new System.Windows.Forms.Label();
		this.cmbAddonsTarget = new System.Windows.Forms.ComboBox();
		this.probability_uniqueaddon_trackbar = new System.Windows.Forms.TrackBar();
		this.cmdSetEqualsProbs = new System.Windows.Forms.Button();
		this.probability_addon5scroll = new System.Windows.Forms.TrackBar();
		((System.ComponentModel.ISupportInitialize)this.dgwAddonsList).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbability).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbabilityScroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.newaddonid).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket4scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket3scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket2scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket1scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket0).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket0scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon4scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon3scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon2scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon1scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon0).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon0scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_uniqueaddon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_uniqueaddon_trackbar).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon5scroll).BeginInit();
		base.SuspendLayout();
		this.dgwAddonsList.AllowUserToAddRows = false;
		this.dgwAddonsList.AllowUserToDeleteRows = false;
		this.dgwAddonsList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwAddonsList.BackgroundColor = backgroundColor;
		this.dgwAddonsList.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwAddonsList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwAddonsList.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwAddonsList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwAddonsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[5] { this.clmID, this.clmAddonName, this.clmProbability, this.clmProbGraphical, this.clmFixate };
		this.dgwAddonsList.Columns.AddRange(dataGridViewColumns);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.BackColor = backColor;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		dataGridViewCellStyle.ForeColor = white;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color white2 = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionForeColor = white2;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwAddonsList.DefaultCellStyle = dataGridViewCellStyle;
		System.Drawing.Color silver = System.Drawing.Color.Silver;
		this.dgwAddonsList.GridColor = silver;
		System.Drawing.Point location = new System.Drawing.Point(5, 218);
		this.dgwAddonsList.Location = location;
		this.dgwAddonsList.MultiSelect = false;
		this.dgwAddonsList.Name = "dgwAddonsList";
		this.dgwAddonsList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.BackColor = control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.ForeColor = windowText;
		System.Drawing.Color highlight2 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionBackColor = highlight2;
		System.Drawing.Color highlightText = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.SelectionForeColor = highlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwAddonsList.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwAddonsList.RowHeadersVisible = false;
		this.dgwAddonsList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwAddonsList.RowsDefaultCellStyle = dataGridViewCellStyle3;
		string familyName = "Segoe UI";
		this.dgwAddonsList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwAddonsList.RowTemplate.Height = 18;
		this.dgwAddonsList.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwAddonsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Drawing.Size size = new System.Drawing.Size(855, 391);
		this.dgwAddonsList.Size = size;
		this.dgwAddonsList.TabIndex = 25;
		this.dgwAddonsList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwAddonsList_CellClick);
		this.dgwAddonsList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwAddonsList_CellDoubleClick);
		this.dgwAddonsList.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(dgwAddonsList_CellToolTipTextNeeded);
		this.dgwAddonsList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwAddonsList_CellValueChanged);
		this.dgwAddonsList.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgwAddonsList_ColumnHeaderMouseClick);
		this.dgwAddonsList.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgwAddonsList_ColumnWidthChanged);
		this.dgwAddonsList.SelectionChanged += new System.EventHandler(dgwAddonsList_SelectionChanged);
		this.dgwAddonsList.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgwAddonsList_SortCompare);
		this.dgwAddonsList.Sorted += new System.EventHandler(dgwAddonsList_Sorted);
		this.clmID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(210, 210, 210);
		dataGridViewCellStyle4.ForeColor = foreColor;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmID.HeaderText = "ID";
		this.clmID.Name = "clmID";
		this.clmID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmID.Width = 60;
		this.clmAddonName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clmAddonName.HeaderText = "The name of the bonus";
		this.clmAddonName.Name = "clmAddonName";
		this.clmAddonName.ReadOnly = true;
		this.clmAddonName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmAddonName.Width = 300;
		this.clmProbability.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmProbability.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmProbability.HeaderText = "Probability";
		this.clmProbability.Name = "clmProbability";
		this.clmProbability.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmProbability.Width = 90;
		this.clmProbGraphical.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmProbGraphical.HeaderText = "";
		this.clmProbGraphical.Name = "clmProbGraphical";
		this.clmProbGraphical.ReadOnly = true;
		this.clmProbGraphical.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmProbGraphical.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmFixate.HeaderText = "Fix";
		this.clmFixate.Name = "clmFixate";
		this.clmFixate.ReadOnly = true;
		this.CurrentProbability.DecimalPlaces = 5;
		System.Drawing.Point location2 = new System.Drawing.Point(80, 616);
		this.CurrentProbability.Location = location2;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentProbability.Margin = margin;
		this.CurrentProbability.Name = "CurrentProbability";
		System.Drawing.Size size2 = new System.Drawing.Size(89, 22);
		this.CurrentProbability.Size = size2;
		this.CurrentProbability.TabIndex = 42;
		this.CurrentProbability.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CurrentProbability.ValueChanged += new System.EventHandler(CurrentProbability_ValueChanged);
		this.CurrentProbabilityScroll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.CurrentProbabilityScroll.LargeChange = 50;
		System.Drawing.Point location3 = new System.Drawing.Point(175, 616);
		this.CurrentProbabilityScroll.Location = location3;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentProbabilityScroll.Margin = margin2;
		this.CurrentProbabilityScroll.Maximum = 1000;
		this.CurrentProbabilityScroll.Name = "CurrentProbabilityScroll";
		System.Drawing.Size size3 = new System.Drawing.Size(594, 45);
		this.CurrentProbabilityScroll.Size = size3;
		this.CurrentProbabilityScroll.SmallChange = 10;
		this.CurrentProbabilityScroll.TabIndex = 41;
		this.CurrentProbabilityScroll.TickFrequency = 10;
		this.CurrentProbabilityScroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.CurrentProbabilityScroll.Scroll += new System.EventHandler(CurrentProbabilityScroll_Scroll);
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(225, 255, 225);
		this.CurrentID.BackColor = backColor2;
		decimal increment = new decimal(new int[4]);
		this.CurrentID.Increment = increment;
		System.Drawing.Point location4 = new System.Drawing.Point(5, 616);
		this.CurrentID.Location = location4;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentID.Margin = margin3;
		decimal maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.CurrentID.Maximum = maximum;
		this.CurrentID.Name = "CurrentID";
		System.Drawing.Size size4 = new System.Drawing.Size(69, 22);
		this.CurrentID.Size = size4;
		this.CurrentID.TabIndex = 44;
		this.CurrentID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CurrentID.ValueChanged += new System.EventHandler(CurrentID_ValueChanged);
		this.CurrentID.DoubleClick += new System.EventHandler(CurrentID_DoubleClick);
		this.cmdAdd.Image = (System.Drawing.Image)resources.GetObject("cmdAdd.Image");
		this.cmdAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location5 = new System.Drawing.Point(530, 188);
		this.cmdAdd.Location = location5;
		this.cmdAdd.Name = "cmdAdd";
		System.Drawing.Size size5 = new System.Drawing.Size(92, 27);
		this.cmdAdd.Size = size5;
		this.cmdAdd.TabIndex = 64;
		this.cmdAdd.Text = "Add";
		this.cmdAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAdd.UseVisualStyleBackColor = true;
		this.cmdAdd.Click += new System.EventHandler(cmdAdd_Click);
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.CommonProbability.BackColor = backColor3;
		this.CommonProbability.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location6 = new System.Drawing.Point(753, 616);
		this.CommonProbability.Location = location6;
		this.CommonProbability.Name = "CommonProbability";
		System.Drawing.Size size6 = new System.Drawing.Size(51, 16);
		this.CommonProbability.Size = size6;
		this.CommonProbability.TabIndex = 63;
		this.CommonProbability.Text = "100%";
		this.CommonProbability.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.toolTip.SetToolTip(this.CommonProbability, "The sum of all probabilities");
		this.cmdDel.Image = (System.Drawing.Image)resources.GetObject("cmdDel.Image");
		this.cmdDel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location7 = new System.Drawing.Point(625, 188);
		this.cmdDel.Location = location7;
		this.cmdDel.Name = "cmdDel";
		System.Drawing.Size size7 = new System.Drawing.Size(92, 27);
		this.cmdDel.Size = size7;
		this.cmdDel.TabIndex = 65;
		this.cmdDel.Text = "Delete";
		this.cmdDel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDel.UseVisualStyleBackColor = true;
		this.cmdDel.Click += new System.EventHandler(cmdDel_Click);
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(225, 255, 225);
		this.newaddonid.BackColor = backColor4;
		this.newaddonid.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment2 = new decimal(new int[4]);
		this.newaddonid.Increment = increment2;
		System.Drawing.Point location8 = new System.Drawing.Point(437, 190);
		this.newaddonid.Location = location8;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.newaddonid.Margin = margin4;
		decimal maximum2 = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.newaddonid.Maximum = maximum2;
		this.newaddonid.Name = "newaddonid";
		System.Drawing.Size size8 = new System.Drawing.Size(87, 25);
		this.newaddonid.Size = size8;
		this.newaddonid.TabIndex = 66;
		this.newaddonid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.newaddonid.ValueChanged += new System.EventHandler(newaddonid_ValueChanged);
		this.newaddonid.DoubleClick += new System.EventHandler(newaddonid_DoubleClick);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location9 = new System.Drawing.Point(5, 643);
		this.cmdok.Location = location9;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size9 = new System.Drawing.Size(426, 26);
		this.cmdok.Size = size9;
		this.cmdok.TabIndex = 67;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Save";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location10 = new System.Drawing.Point(437, 643);
		this.cmdcancel.Location = location10;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size10 = new System.Drawing.Size(423, 26);
		this.cmdcancel.Size = size10;
		this.cmdcancel.TabIndex = 68;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdSort.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSort.Image = (System.Drawing.Image)resources.GetObject("cmdSort.Image");
		this.cmdSort.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location11 = new System.Drawing.Point(720, 188);
		this.cmdSort.Location = location11;
		this.cmdSort.Name = "cmdSort";
		System.Drawing.Size size11 = new System.Drawing.Size(140, 27);
		this.cmdSort.Size = size11;
		this.cmdSort.TabIndex = 69;
		this.cmdSort.Text = "Sort";
		this.cmdSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSort.UseVisualStyleBackColor = true;
		this.cmdSort.Click += new System.EventHandler(cmdSort_Click);
		this.chkAutoSort.AutoSize = true;
		System.Drawing.Point location12 = new System.Drawing.Point(841, 197);
		this.chkAutoSort.Location = location12;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkAutoSort.Margin = margin5;
		this.chkAutoSort.Name = "chkAutoSort";
		System.Drawing.Size size12 = new System.Drawing.Size(15, 14);
		this.chkAutoSort.Size = size12;
		this.chkAutoSort.TabIndex = 72;
		this.toolTip.SetToolTip(this.chkAutoSort, "Automatically sort bonuses by chances");
		this.chkAutoSort.UseVisualStyleBackColor = true;
		this.Fix_socket4.AutoSize = true;
		System.Drawing.Point location13 = new System.Drawing.Point(841, 131);
		this.Fix_socket4.Location = location13;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_socket4.Margin = margin6;
		this.Fix_socket4.Name = "Fix_socket4";
		System.Drawing.Size size13 = new System.Drawing.Size(15, 14);
		this.Fix_socket4.Size = size13;
		this.Fix_socket4.TabIndex = 99;
		this.toolTip.SetToolTip(this.Fix_socket4, "Fix probability");
		this.Fix_socket4.UseVisualStyleBackColor = true;
		this.Fix_socket3.AutoSize = true;
		System.Drawing.Point location14 = new System.Drawing.Point(841, 107);
		this.Fix_socket3.Location = location14;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_socket3.Margin = margin7;
		this.Fix_socket3.Name = "Fix_socket3";
		System.Drawing.Size size14 = new System.Drawing.Size(15, 14);
		this.Fix_socket3.Size = size14;
		this.Fix_socket3.TabIndex = 95;
		this.toolTip.SetToolTip(this.Fix_socket3, "Fix probability");
		this.Fix_socket3.UseVisualStyleBackColor = true;
		this.Fix_socket2.AutoSize = true;
		System.Drawing.Point location15 = new System.Drawing.Point(841, 83);
		this.Fix_socket2.Location = location15;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_socket2.Margin = margin8;
		this.Fix_socket2.Name = "Fix_socket2";
		System.Drawing.Size size15 = new System.Drawing.Size(15, 14);
		this.Fix_socket2.Size = size15;
		this.Fix_socket2.TabIndex = 91;
		this.toolTip.SetToolTip(this.Fix_socket2, "Fix probability");
		this.Fix_socket2.UseVisualStyleBackColor = true;
		this.Fix_socket1.AutoSize = true;
		System.Drawing.Point location16 = new System.Drawing.Point(841, 59);
		this.Fix_socket1.Location = location16;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_socket1.Margin = margin9;
		this.Fix_socket1.Name = "Fix_socket1";
		System.Drawing.Size size16 = new System.Drawing.Size(15, 14);
		this.Fix_socket1.Size = size16;
		this.Fix_socket1.TabIndex = 87;
		this.toolTip.SetToolTip(this.Fix_socket1, "Fix probability");
		this.Fix_socket1.UseVisualStyleBackColor = true;
		this.Fix_socket0.AutoSize = true;
		System.Drawing.Point location17 = new System.Drawing.Point(841, 34);
		this.Fix_socket0.Location = location17;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_socket0.Margin = margin10;
		this.Fix_socket0.Name = "Fix_socket0";
		System.Drawing.Size size17 = new System.Drawing.Size(15, 14);
		this.Fix_socket0.Size = size17;
		this.Fix_socket0.TabIndex = 83;
		this.toolTip.SetToolTip(this.Fix_socket0, "Fix probability");
		this.Fix_socket0.UseVisualStyleBackColor = true;
		this.Fix_addon4.AutoSize = true;
		System.Drawing.Point location18 = new System.Drawing.Point(414, 106);
		this.Fix_addon4.Location = location18;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_addon4.Margin = margin11;
		this.Fix_addon4.Name = "Fix_addon4";
		System.Drawing.Size size18 = new System.Drawing.Size(15, 14);
		this.Fix_addon4.Size = size18;
		this.Fix_addon4.TabIndex = 119;
		this.toolTip.SetToolTip(this.Fix_addon4, "Fix probability");
		this.Fix_addon4.UseVisualStyleBackColor = true;
		this.Fix_addon3.AutoSize = true;
		System.Drawing.Point location19 = new System.Drawing.Point(414, 82);
		this.Fix_addon3.Location = location19;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_addon3.Margin = margin12;
		this.Fix_addon3.Name = "Fix_addon3";
		System.Drawing.Size size19 = new System.Drawing.Size(15, 14);
		this.Fix_addon3.Size = size19;
		this.Fix_addon3.TabIndex = 115;
		this.toolTip.SetToolTip(this.Fix_addon3, "Fix probability");
		this.Fix_addon3.UseVisualStyleBackColor = true;
		this.Fix_addon2.AutoSize = true;
		System.Drawing.Point location20 = new System.Drawing.Point(414, 58);
		this.Fix_addon2.Location = location20;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_addon2.Margin = margin13;
		this.Fix_addon2.Name = "Fix_addon2";
		System.Drawing.Size size20 = new System.Drawing.Size(15, 14);
		this.Fix_addon2.Size = size20;
		this.Fix_addon2.TabIndex = 111;
		this.toolTip.SetToolTip(this.Fix_addon2, "Fix probability");
		this.Fix_addon2.UseVisualStyleBackColor = true;
		this.Fix_addon1.AutoSize = true;
		System.Drawing.Point location21 = new System.Drawing.Point(414, 34);
		this.Fix_addon1.Location = location21;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_addon1.Margin = margin14;
		this.Fix_addon1.Name = "Fix_addon1";
		System.Drawing.Size size21 = new System.Drawing.Size(15, 14);
		this.Fix_addon1.Size = size21;
		this.Fix_addon1.TabIndex = 107;
		this.toolTip.SetToolTip(this.Fix_addon1, "Fix probability");
		this.Fix_addon1.UseVisualStyleBackColor = true;
		this.Fix_addon0.AutoSize = true;
		System.Drawing.Point location22 = new System.Drawing.Point(414, 9);
		this.Fix_addon0.Location = location22;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_addon0.Margin = margin15;
		this.Fix_addon0.Name = "Fix_addon0";
		System.Drawing.Size size22 = new System.Drawing.Size(15, 14);
		this.Fix_addon0.Size = size22;
		this.Fix_addon0.TabIndex = 103;
		this.toolTip.SetToolTip(this.Fix_addon0, "Fix probability");
		this.Fix_addon0.UseVisualStyleBackColor = true;
		this.probability_addon4.DecimalPlaces = 6;
		this.probability_addon4.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment3 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_addon4.Increment = increment3;
		System.Drawing.Point location23 = new System.Drawing.Point(64, 101);
		this.probability_addon4.Location = location23;
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon4.Margin = margin16;
		decimal maximum3 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_addon4.Maximum = maximum3;
		this.probability_addon4.Name = "probability_addon4";
		System.Drawing.Size size23 = new System.Drawing.Size(71, 22);
		this.probability_addon4.Size = size23;
		this.probability_addon4.TabIndex = 122;
		this.probability_addon4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.probability_addon4, "Available only for weapons [v60+]");
		this.probability_addon4.ValueChanged += new System.EventHandler(probability_addon_ValueChanged);
		this.label_addon4.AutoSize = true;
		this.label_addon4.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location24 = new System.Drawing.Point(4, 103);
		this.label_addon4.Location = location24;
		this.label_addon4.Name = "label_addon4";
		System.Drawing.Size size24 = new System.Drawing.Size(51, 13);
		this.label_addon4.Size = size24;
		this.label_addon4.TabIndex = 120;
		this.label_addon4.Text = "4 add. =";
		this.toolTip.SetToolTip(this.label_addon4, "Available only for weapons [v60+]");
		this.label_uniqueaddon.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location25 = new System.Drawing.Point(6, 165);
		this.label_uniqueaddon.Location = location25;
		this.label_uniqueaddon.Name = "label_uniqueaddon";
		System.Drawing.Size size25 = new System.Drawing.Size(169, 21);
		this.label_uniqueaddon.Size = size25;
		this.label_uniqueaddon.TabIndex = 127;
		this.label_uniqueaddon.Text = "Chance of unique bonus:";
		this.label_uniqueaddon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.toolTip.SetToolTip(this.label_uniqueaddon, "Available only for weapons");
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location26 = new System.Drawing.Point(106, 6);
		this.label14.Location = location26;
		this.label14.Name = "label14";
		System.Drawing.Size size26 = new System.Drawing.Size(231, 20);
		this.label14.Size = size26;
		this.label14.TabIndex = 131;
		this.label14.Text = "Chances of the number of additions";
		this.toolTip.SetToolTip(this.label14, "Доступно только для оружия");
		this.label14.Visible = false;
		this.cmdCopyCraftToDrop.Image = (System.Drawing.Image)resources.GetObject("cmdCopyCraftToDrop.Image");
		this.cmdCopyCraftToDrop.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location27 = new System.Drawing.Point(405, 190);
		this.cmdCopyCraftToDrop.Location = location27;
		this.cmdCopyCraftToDrop.Name = "cmdCopyCraftToDrop";
		System.Drawing.Size size27 = new System.Drawing.Size(23, 23);
		this.cmdCopyCraftToDrop.Size = size27;
		this.cmdCopyCraftToDrop.TabIndex = 140;
		this.cmdCopyCraftToDrop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdCopyCraftToDrop, "Copy the bonus of craft to drop");
		this.cmdCopyCraftToDrop.UseVisualStyleBackColor = true;
		this.cmdCopyCraftToDrop.Click += new System.EventHandler(cmdCopyCraftToDrop_Click);
		this.Fix_addon5.AutoSize = true;
		System.Drawing.Point location28 = new System.Drawing.Point(414, 129);
		this.Fix_addon5.Location = location28;
		System.Windows.Forms.Padding margin17 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix_addon5.Margin = margin17;
		this.Fix_addon5.Name = "Fix_addon5";
		System.Drawing.Size size28 = new System.Drawing.Size(15, 14);
		this.Fix_addon5.Size = size28;
		this.Fix_addon5.TabIndex = 143;
		this.toolTip.SetToolTip(this.Fix_addon5, "Fix probability");
		this.Fix_addon5.UseVisualStyleBackColor = true;
		this.probability_addon5.DecimalPlaces = 6;
		this.probability_addon5.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment4 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_addon5.Increment = increment4;
		System.Drawing.Point location29 = new System.Drawing.Point(64, 124);
		this.probability_addon5.Location = location29;
		System.Windows.Forms.Padding margin18 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon5.Margin = margin18;
		decimal maximum4 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_addon5.Maximum = maximum4;
		this.probability_addon5.Name = "probability_addon5";
		System.Drawing.Size size29 = new System.Drawing.Size(71, 22);
		this.probability_addon5.Size = size29;
		this.probability_addon5.TabIndex = 146;
		this.probability_addon5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.probability_addon5, "Available only for weapons [v60+]");
		this.probability_addon5.ValueChanged += new System.EventHandler(probability_addon_ValueChanged);
		this.label_addon5.AutoSize = true;
		this.label_addon5.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location30 = new System.Drawing.Point(4, 126);
		this.label_addon5.Location = location30;
		this.label_addon5.Name = "label_addon5";
		System.Drawing.Size size30 = new System.Drawing.Size(51, 13);
		this.label_addon5.Size = size30;
		this.label_addon5.TabIndex = 144;
		this.label_addon5.Text = "5 add. =";
		this.toolTip.SetToolTip(this.label_addon5, "Available only for weapons [v60+]");
		this.probability_socket4.DecimalPlaces = 6;
		this.probability_socket4.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment5 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_socket4.Increment = increment5;
		System.Drawing.Point location31 = new System.Drawing.Point(492, 126);
		this.probability_socket4.Location = location31;
		System.Windows.Forms.Padding margin19 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket4.Margin = margin19;
		decimal maximum5 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_socket4.Maximum = maximum5;
		this.probability_socket4.Name = "probability_socket4";
		System.Drawing.Size size31 = new System.Drawing.Size(71, 22);
		this.probability_socket4.Size = size31;
		this.probability_socket4.TabIndex = 102;
		this.probability_socket4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_socket4.ValueChanged += new System.EventHandler(probability_socket_ValueChanged);
		this.probability_socket4scroll.LargeChange = 1000000;
		System.Drawing.Point location32 = new System.Drawing.Point(560, 128);
		this.probability_socket4scroll.Location = location32;
		System.Windows.Forms.Padding margin20 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket4scroll.Margin = margin20;
		this.probability_socket4scroll.Maximum = 10000000;
		this.probability_socket4scroll.Name = "probability_socket4scroll";
		System.Drawing.Size size32 = new System.Drawing.Size(282, 45);
		this.probability_socket4scroll.Size = size32;
		this.probability_socket4scroll.TabIndex = 101;
		this.probability_socket4scroll.TickFrequency = 1000000;
		this.probability_socket4scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_socket4scroll.Scroll += new System.EventHandler(probability_socket_scroll_Scroll);
		this.label_socket4.AutoSize = true;
		this.label_socket4.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location33 = new System.Drawing.Point(447, 128);
		this.label_socket4.Location = location33;
		this.label_socket4.Name = "label_socket4";
		System.Drawing.Size size33 = new System.Drawing.Size(43, 13);
		this.label_socket4.Size = size33;
		this.label_socket4.TabIndex = 100;
		this.label_socket4.Text = "4 slot =";
		this.probability_socket3.DecimalPlaces = 6;
		this.probability_socket3.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment6 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_socket3.Increment = increment6;
		System.Drawing.Point location34 = new System.Drawing.Point(492, 102);
		this.probability_socket3.Location = location34;
		System.Windows.Forms.Padding margin21 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket3.Margin = margin21;
		decimal maximum6 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_socket3.Maximum = maximum6;
		this.probability_socket3.Name = "probability_socket3";
		System.Drawing.Size size34 = new System.Drawing.Size(71, 22);
		this.probability_socket3.Size = size34;
		this.probability_socket3.TabIndex = 98;
		this.probability_socket3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_socket3.ValueChanged += new System.EventHandler(probability_socket_ValueChanged);
		this.probability_socket3scroll.LargeChange = 1000000;
		System.Drawing.Point location35 = new System.Drawing.Point(560, 103);
		this.probability_socket3scroll.Location = location35;
		System.Windows.Forms.Padding margin22 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket3scroll.Margin = margin22;
		this.probability_socket3scroll.Maximum = 10000000;
		this.probability_socket3scroll.Name = "probability_socket3scroll";
		System.Drawing.Size size35 = new System.Drawing.Size(282, 45);
		this.probability_socket3scroll.Size = size35;
		this.probability_socket3scroll.TabIndex = 97;
		this.probability_socket3scroll.TickFrequency = 1000000;
		this.probability_socket3scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_socket3scroll.Scroll += new System.EventHandler(probability_socket_scroll_Scroll);
		this.label_socket3.AutoSize = true;
		this.label_socket3.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location36 = new System.Drawing.Point(447, 104);
		this.label_socket3.Location = location36;
		this.label_socket3.Name = "label_socket3";
		System.Drawing.Size size36 = new System.Drawing.Size(43, 13);
		this.label_socket3.Size = size36;
		this.label_socket3.TabIndex = 96;
		this.label_socket3.Text = "3 slot =";
		this.probability_socket2.DecimalPlaces = 6;
		this.probability_socket2.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment7 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_socket2.Increment = increment7;
		System.Drawing.Point location37 = new System.Drawing.Point(492, 78);
		this.probability_socket2.Location = location37;
		System.Windows.Forms.Padding margin23 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket2.Margin = margin23;
		decimal maximum7 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_socket2.Maximum = maximum7;
		this.probability_socket2.Name = "probability_socket2";
		System.Drawing.Size size37 = new System.Drawing.Size(71, 22);
		this.probability_socket2.Size = size37;
		this.probability_socket2.TabIndex = 94;
		this.probability_socket2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_socket2.ValueChanged += new System.EventHandler(probability_socket_ValueChanged);
		this.probability_socket2scroll.LargeChange = 1000000;
		System.Drawing.Point location38 = new System.Drawing.Point(560, 80);
		this.probability_socket2scroll.Location = location38;
		System.Windows.Forms.Padding margin24 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket2scroll.Margin = margin24;
		this.probability_socket2scroll.Maximum = 10000000;
		this.probability_socket2scroll.Name = "probability_socket2scroll";
		System.Drawing.Size size38 = new System.Drawing.Size(282, 45);
		this.probability_socket2scroll.Size = size38;
		this.probability_socket2scroll.TabIndex = 93;
		this.probability_socket2scroll.TickFrequency = 1000000;
		this.probability_socket2scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_socket2scroll.Scroll += new System.EventHandler(probability_socket_scroll_Scroll);
		this.label_socket2.AutoSize = true;
		this.label_socket2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location39 = new System.Drawing.Point(447, 80);
		this.label_socket2.Location = location39;
		this.label_socket2.Name = "label_socket2";
		System.Drawing.Size size39 = new System.Drawing.Size(43, 13);
		this.label_socket2.Size = size39;
		this.label_socket2.TabIndex = 92;
		this.label_socket2.Text = "2 slot =";
		this.probability_socket1.DecimalPlaces = 6;
		this.probability_socket1.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment8 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_socket1.Increment = increment8;
		System.Drawing.Point location40 = new System.Drawing.Point(492, 54);
		this.probability_socket1.Location = location40;
		System.Windows.Forms.Padding margin25 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket1.Margin = margin25;
		decimal maximum8 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_socket1.Maximum = maximum8;
		this.probability_socket1.Name = "probability_socket1";
		System.Drawing.Size size40 = new System.Drawing.Size(71, 22);
		this.probability_socket1.Size = size40;
		this.probability_socket1.TabIndex = 90;
		this.probability_socket1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_socket1.ValueChanged += new System.EventHandler(probability_socket_ValueChanged);
		this.probability_socket1scroll.LargeChange = 1000000;
		System.Drawing.Point location41 = new System.Drawing.Point(560, 56);
		this.probability_socket1scroll.Location = location41;
		System.Windows.Forms.Padding margin26 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket1scroll.Margin = margin26;
		this.probability_socket1scroll.Maximum = 10000000;
		this.probability_socket1scroll.Name = "probability_socket1scroll";
		System.Drawing.Size size41 = new System.Drawing.Size(282, 45);
		this.probability_socket1scroll.Size = size41;
		this.probability_socket1scroll.TabIndex = 89;
		this.probability_socket1scroll.TickFrequency = 1000000;
		this.probability_socket1scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_socket1scroll.Scroll += new System.EventHandler(probability_socket_scroll_Scroll);
		this.label_socket1.AutoSize = true;
		this.label_socket1.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location42 = new System.Drawing.Point(447, 56);
		this.label_socket1.Location = location42;
		this.label_socket1.Name = "label_socket1";
		System.Drawing.Size size42 = new System.Drawing.Size(43, 13);
		this.label_socket1.Size = size42;
		this.label_socket1.TabIndex = 88;
		this.label_socket1.Text = "1 slot =";
		this.probability_socket0.DecimalPlaces = 6;
		this.probability_socket0.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment9 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_socket0.Increment = increment9;
		System.Drawing.Point location43 = new System.Drawing.Point(492, 30);
		this.probability_socket0.Location = location43;
		System.Windows.Forms.Padding margin27 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket0.Margin = margin27;
		decimal maximum9 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_socket0.Maximum = maximum9;
		this.probability_socket0.Name = "probability_socket0";
		System.Drawing.Size size43 = new System.Drawing.Size(71, 22);
		this.probability_socket0.Size = size43;
		this.probability_socket0.TabIndex = 86;
		this.probability_socket0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_socket0.ValueChanged += new System.EventHandler(probability_socket_ValueChanged);
		this.probability_socket0scroll.LargeChange = 1000000;
		System.Drawing.Point location44 = new System.Drawing.Point(560, 32);
		this.probability_socket0scroll.Location = location44;
		System.Windows.Forms.Padding margin28 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_socket0scroll.Margin = margin28;
		this.probability_socket0scroll.Maximum = 10000000;
		this.probability_socket0scroll.Name = "probability_socket0scroll";
		System.Drawing.Size size44 = new System.Drawing.Size(282, 45);
		this.probability_socket0scroll.Size = size44;
		this.probability_socket0scroll.TabIndex = 85;
		this.probability_socket0scroll.TickFrequency = 1000000;
		this.probability_socket0scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_socket0scroll.Scroll += new System.EventHandler(probability_socket_scroll_Scroll);
		this.label_socket0.AutoSize = true;
		this.label_socket0.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location45 = new System.Drawing.Point(447, 32);
		this.label_socket0.Location = location45;
		this.label_socket0.Name = "label_socket0";
		System.Drawing.Size size45 = new System.Drawing.Size(43, 13);
		this.label_socket0.Size = size45;
		this.label_socket0.TabIndex = 84;
		this.label_socket0.Text = "0 slot =";
		this.probability_addon4scroll.LargeChange = 1000000;
		System.Drawing.Point location46 = new System.Drawing.Point(133, 103);
		this.probability_addon4scroll.Location = location46;
		System.Windows.Forms.Padding margin29 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon4scroll.Margin = margin29;
		this.probability_addon4scroll.Maximum = 10000000;
		this.probability_addon4scroll.Name = "probability_addon4scroll";
		System.Drawing.Size size46 = new System.Drawing.Size(282, 45);
		this.probability_addon4scroll.Size = size46;
		this.probability_addon4scroll.TabIndex = 121;
		this.probability_addon4scroll.TickFrequency = 1000000;
		this.probability_addon4scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_addon4scroll.Scroll += new System.EventHandler(probability_addon_scroll_Scroll);
		this.probability_addon3.DecimalPlaces = 6;
		this.probability_addon3.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment10 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_addon3.Increment = increment10;
		System.Drawing.Point location47 = new System.Drawing.Point(64, 77);
		this.probability_addon3.Location = location47;
		System.Windows.Forms.Padding margin30 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon3.Margin = margin30;
		decimal maximum10 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_addon3.Maximum = maximum10;
		this.probability_addon3.Name = "probability_addon3";
		System.Drawing.Size size47 = new System.Drawing.Size(71, 22);
		this.probability_addon3.Size = size47;
		this.probability_addon3.TabIndex = 118;
		this.probability_addon3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_addon3.ValueChanged += new System.EventHandler(probability_addon_ValueChanged);
		this.probability_addon3scroll.LargeChange = 1000000;
		System.Drawing.Point location48 = new System.Drawing.Point(133, 78);
		this.probability_addon3scroll.Location = location48;
		System.Windows.Forms.Padding margin31 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon3scroll.Margin = margin31;
		this.probability_addon3scroll.Maximum = 10000000;
		this.probability_addon3scroll.Name = "probability_addon3scroll";
		System.Drawing.Size size48 = new System.Drawing.Size(282, 45);
		this.probability_addon3scroll.Size = size48;
		this.probability_addon3scroll.TabIndex = 117;
		this.probability_addon3scroll.TickFrequency = 1000000;
		this.probability_addon3scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_addon3scroll.Scroll += new System.EventHandler(probability_addon_scroll_Scroll);
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location49 = new System.Drawing.Point(1, 79);
		this.label7.Location = location49;
		this.label7.Name = "label7";
		System.Drawing.Size size49 = new System.Drawing.Size(59, 13);
		this.label7.Size = size49;
		this.label7.TabIndex = 116;
		this.label7.Text = "3+ add. =";
		this.probability_addon2.DecimalPlaces = 6;
		this.probability_addon2.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment11 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_addon2.Increment = increment11;
		System.Drawing.Point location50 = new System.Drawing.Point(64, 53);
		this.probability_addon2.Location = location50;
		System.Windows.Forms.Padding margin32 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon2.Margin = margin32;
		decimal maximum11 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_addon2.Maximum = maximum11;
		this.probability_addon2.Name = "probability_addon2";
		System.Drawing.Size size50 = new System.Drawing.Size(71, 22);
		this.probability_addon2.Size = size50;
		this.probability_addon2.TabIndex = 114;
		this.probability_addon2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_addon2.ValueChanged += new System.EventHandler(probability_addon_ValueChanged);
		this.probability_addon2scroll.LargeChange = 1000000;
		System.Drawing.Point location51 = new System.Drawing.Point(133, 55);
		this.probability_addon2scroll.Location = location51;
		System.Windows.Forms.Padding margin33 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon2scroll.Margin = margin33;
		this.probability_addon2scroll.Maximum = 10000000;
		this.probability_addon2scroll.Name = "probability_addon2scroll";
		System.Drawing.Size size51 = new System.Drawing.Size(282, 45);
		this.probability_addon2scroll.Size = size51;
		this.probability_addon2scroll.TabIndex = 113;
		this.probability_addon2scroll.TickFrequency = 1000000;
		this.probability_addon2scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_addon2scroll.Scroll += new System.EventHandler(probability_addon_scroll_Scroll);
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location52 = new System.Drawing.Point(4, 55);
		this.label8.Location = location52;
		this.label8.Name = "label8";
		System.Drawing.Size size52 = new System.Drawing.Size(51, 13);
		this.label8.Size = size52;
		this.label8.TabIndex = 112;
		this.label8.Text = "2 add. =";
		this.probability_addon1.DecimalPlaces = 6;
		this.probability_addon1.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment12 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_addon1.Increment = increment12;
		System.Drawing.Point location53 = new System.Drawing.Point(64, 29);
		this.probability_addon1.Location = location53;
		System.Windows.Forms.Padding margin34 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon1.Margin = margin34;
		decimal maximum12 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_addon1.Maximum = maximum12;
		this.probability_addon1.Name = "probability_addon1";
		System.Drawing.Size size53 = new System.Drawing.Size(71, 22);
		this.probability_addon1.Size = size53;
		this.probability_addon1.TabIndex = 110;
		this.probability_addon1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_addon1.ValueChanged += new System.EventHandler(probability_addon_ValueChanged);
		this.probability_addon1scroll.LargeChange = 1000000;
		System.Drawing.Point location54 = new System.Drawing.Point(133, 31);
		this.probability_addon1scroll.Location = location54;
		System.Windows.Forms.Padding margin35 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon1scroll.Margin = margin35;
		this.probability_addon1scroll.Maximum = 10000000;
		this.probability_addon1scroll.Name = "probability_addon1scroll";
		System.Drawing.Size size54 = new System.Drawing.Size(282, 45);
		this.probability_addon1scroll.Size = size54;
		this.probability_addon1scroll.TabIndex = 109;
		this.probability_addon1scroll.TickFrequency = 1000000;
		this.probability_addon1scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_addon1scroll.Scroll += new System.EventHandler(probability_addon_scroll_Scroll);
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location55 = new System.Drawing.Point(4, 31);
		this.label9.Location = location55;
		this.label9.Name = "label9";
		System.Drawing.Size size55 = new System.Drawing.Size(51, 13);
		this.label9.Size = size55;
		this.label9.TabIndex = 108;
		this.label9.Text = "1 add. =";
		this.probability_addon0.DecimalPlaces = 6;
		this.probability_addon0.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		decimal increment13 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_addon0.Increment = increment13;
		System.Drawing.Point location56 = new System.Drawing.Point(64, 5);
		this.probability_addon0.Location = location56;
		System.Windows.Forms.Padding margin36 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon0.Margin = margin36;
		decimal maximum13 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_addon0.Maximum = maximum13;
		this.probability_addon0.Name = "probability_addon0";
		System.Drawing.Size size56 = new System.Drawing.Size(71, 22);
		this.probability_addon0.Size = size56;
		this.probability_addon0.TabIndex = 106;
		this.probability_addon0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_addon0.ValueChanged += new System.EventHandler(probability_addon_ValueChanged);
		this.probability_addon0scroll.LargeChange = 1000000;
		System.Drawing.Point location57 = new System.Drawing.Point(133, 7);
		this.probability_addon0scroll.Location = location57;
		System.Windows.Forms.Padding margin37 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon0scroll.Margin = margin37;
		this.probability_addon0scroll.Maximum = 10000000;
		this.probability_addon0scroll.Name = "probability_addon0scroll";
		System.Drawing.Size size57 = new System.Drawing.Size(282, 45);
		this.probability_addon0scroll.Size = size57;
		this.probability_addon0scroll.TabIndex = 105;
		this.probability_addon0scroll.TickFrequency = 1000000;
		this.probability_addon0scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_addon0scroll.Scroll += new System.EventHandler(probability_addon_scroll_Scroll);
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location58 = new System.Drawing.Point(4, 7);
		this.label10.Location = location58;
		this.label10.Name = "label10";
		System.Drawing.Size size58 = new System.Drawing.Size(51, 13);
		this.label10.Size = size58;
		this.label10.TabIndex = 104;
		this.label10.Text = "0 add. =";
		System.Drawing.Color white3 = System.Drawing.Color.White;
		this.label11.BackColor = white3;
		this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Drawing.Point location59 = new System.Drawing.Point(437, 6);
		this.label11.Location = location59;
		this.label11.Name = "label11";
		System.Drawing.Size size59 = new System.Drawing.Size(3, 145);
		this.label11.Size = size59;
		this.label11.TabIndex = 123;
		this.cmbSocketsCountTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSocketsCountTarget.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbSocketsCountTarget.FormattingEnabled = true;
		object[] items = new object[3] { "Chances of the number of slots at craft", "Chances of the number of slots at drop", "Chances of the number of slots at craft and at drop" };
		this.cmbSocketsCountTarget.Items.AddRange(items);
		System.Drawing.Point location60 = new System.Drawing.Point(446, 3);
		this.cmbSocketsCountTarget.Location = location60;
		this.cmbSocketsCountTarget.Name = "cmbSocketsCountTarget";
		System.Drawing.Size size60 = new System.Drawing.Size(410, 21);
		this.cmbSocketsCountTarget.Size = size60;
		this.cmbSocketsCountTarget.TabIndex = 124;
		this.cmbSocketsCountTarget.SelectedIndexChanged += new System.EventHandler(cmbSocketsCountTarget_SelectedIndexChanged);
		this.probability_uniqueaddon.DecimalPlaces = 6;
		this.probability_uniqueaddon.Font = new System.Drawing.Font("Segoe UI", 8f);
		decimal increment14 = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.probability_uniqueaddon.Increment = increment14;
		System.Drawing.Point location61 = new System.Drawing.Point(181, 166);
		this.probability_uniqueaddon.Location = location61;
		System.Windows.Forms.Padding margin38 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_uniqueaddon.Margin = margin38;
		decimal maximum14 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.probability_uniqueaddon.Maximum = maximum14;
		this.probability_uniqueaddon.Name = "probability_uniqueaddon";
		System.Drawing.Size size61 = new System.Drawing.Size(71, 22);
		this.probability_uniqueaddon.Size = size61;
		this.probability_uniqueaddon.TabIndex = 129;
		this.probability_uniqueaddon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability_uniqueaddon.ValueChanged += new System.EventHandler(probability_uniqueaddon_ValueChanged);
		System.Drawing.Color white4 = System.Drawing.Color.White;
		this.label13.BackColor = white4;
		this.label13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Drawing.Point location62 = new System.Drawing.Point(5, 153);
		this.label13.Location = location62;
		this.label13.Name = "label13";
		System.Drawing.Size size62 = new System.Drawing.Size(855, 3);
		this.label13.Size = size62;
		this.label13.TabIndex = 130;
		this.cmbAddonsTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbAddonsTarget.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbAddonsTarget.FormattingEnabled = true;
		object[] items2 = new object[3] { "Bonuses at craft", "Random bonuses", "Unique bonuses" };
		this.cmbAddonsTarget.Items.AddRange(items2);
		System.Drawing.Point location63 = new System.Drawing.Point(5, 190);
		this.cmbAddonsTarget.Location = location63;
		this.cmbAddonsTarget.Name = "cmbAddonsTarget";
		System.Drawing.Size size63 = new System.Drawing.Size(397, 21);
		this.cmbAddonsTarget.Size = size63;
		this.cmbAddonsTarget.TabIndex = 139;
		this.cmbAddonsTarget.SelectedIndexChanged += new System.EventHandler(cmbAddonsTarget_SelectedIndexChanged);
		this.probability_uniqueaddon_trackbar.LargeChange = 1000000;
		System.Drawing.Point location64 = new System.Drawing.Point(250, 166);
		this.probability_uniqueaddon_trackbar.Location = location64;
		System.Windows.Forms.Padding margin39 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_uniqueaddon_trackbar.Margin = margin39;
		this.probability_uniqueaddon_trackbar.Maximum = 10000000;
		this.probability_uniqueaddon_trackbar.Name = "probability_uniqueaddon_trackbar";
		System.Drawing.Size size64 = new System.Drawing.Size(610, 45);
		this.probability_uniqueaddon_trackbar.Size = size64;
		this.probability_uniqueaddon_trackbar.TabIndex = 128;
		this.probability_uniqueaddon_trackbar.TickFrequency = 1000000;
		this.probability_uniqueaddon_trackbar.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_uniqueaddon_trackbar.Scroll += new System.EventHandler(probability_uniqueaddon_trackbar_Scroll);
		this.cmdSetEqualsProbs.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSetEqualsProbs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSetEqualsProbs.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location65 = new System.Drawing.Point(799, 613);
		this.cmdSetEqualsProbs.Location = location65;
		this.cmdSetEqualsProbs.Name = "cmdSetEqualsProbs";
		System.Drawing.Size size65 = new System.Drawing.Size(61, 27);
		this.cmdSetEqualsProbs.Size = size65;
		this.cmdSetEqualsProbs.TabIndex = 141;
		this.cmdSetEqualsProbs.Text = "Ʃ 100%";
		this.cmdSetEqualsProbs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSetEqualsProbs.UseVisualStyleBackColor = true;
		this.cmdSetEqualsProbs.Click += new System.EventHandler(cmdSetEqualsProbs_Click);
		this.probability_addon5scroll.LargeChange = 1000000;
		System.Drawing.Point location66 = new System.Drawing.Point(133, 126);
		this.probability_addon5scroll.Location = location66;
		System.Windows.Forms.Padding margin40 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability_addon5scroll.Margin = margin40;
		this.probability_addon5scroll.Maximum = 10000000;
		this.probability_addon5scroll.Name = "probability_addon5scroll";
		System.Drawing.Size size66 = new System.Drawing.Size(282, 45);
		this.probability_addon5scroll.Size = size66;
		this.probability_addon5scroll.TabIndex = 145;
		this.probability_addon5scroll.TickFrequency = 1000000;
		this.probability_addon5scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability_addon5scroll.Scroll += new System.EventHandler(probability_addon_scroll_Scroll);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor5 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor5;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(864, 673);
		base.ClientSize = clientSize;
		System.Windows.Forms.CheckBox fix_addon = this.Fix_addon5;
		base.Controls.Add(fix_addon);
		System.Windows.Forms.CheckBox fix_addon2 = this.Fix_addon4;
		base.Controls.Add(fix_addon2);
		System.Windows.Forms.Button value = this.cmdCopyCraftToDrop;
		base.Controls.Add(value);
		System.Windows.Forms.Button value2 = this.cmdSort;
		base.Controls.Add(value2);
		System.Windows.Forms.Button value3 = this.cmdDel;
		base.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdAdd;
		base.Controls.Add(value4);
		System.Windows.Forms.NumericUpDown value5 = this.newaddonid;
		base.Controls.Add(value5);
		System.Windows.Forms.ComboBox value6 = this.cmbAddonsTarget;
		base.Controls.Add(value6);
		System.Windows.Forms.TrackBar value7 = this.probability_uniqueaddon_trackbar;
		base.Controls.Add(value7);
		System.Windows.Forms.NumericUpDown value8 = this.probability_uniqueaddon;
		base.Controls.Add(value8);
		System.Windows.Forms.Label value9 = this.label13;
		base.Controls.Add(value9);
		System.Windows.Forms.TrackBar value10 = this.probability_addon5scroll;
		base.Controls.Add(value10);
		System.Windows.Forms.TrackBar value11 = this.probability_addon4scroll;
		base.Controls.Add(value11);
		System.Windows.Forms.NumericUpDown value12 = this.probability_addon5;
		base.Controls.Add(value12);
		System.Windows.Forms.Label value13 = this.label_addon5;
		base.Controls.Add(value13);
		System.Windows.Forms.Button value14 = this.cmdSetEqualsProbs;
		base.Controls.Add(value14);
		System.Windows.Forms.CheckBox value15 = this.chkAutoSort;
		base.Controls.Add(value15);
		System.Windows.Forms.DataGridView value16 = this.dgwAddonsList;
		base.Controls.Add(value16);
		System.Windows.Forms.Label value17 = this.label14;
		base.Controls.Add(value17);
		System.Windows.Forms.NumericUpDown value18 = this.probability_socket4;
		base.Controls.Add(value18);
		System.Windows.Forms.CheckBox fix_socket = this.Fix_socket4;
		base.Controls.Add(fix_socket);
		System.Windows.Forms.TrackBar value19 = this.probability_socket4scroll;
		base.Controls.Add(value19);
		System.Windows.Forms.Label value20 = this.label_uniqueaddon;
		base.Controls.Add(value20);
		System.Windows.Forms.ComboBox value21 = this.cmbSocketsCountTarget;
		base.Controls.Add(value21);
		System.Windows.Forms.Label value22 = this.label11;
		base.Controls.Add(value22);
		System.Windows.Forms.NumericUpDown value23 = this.probability_addon4;
		base.Controls.Add(value23);
		System.Windows.Forms.Label value24 = this.label_addon4;
		base.Controls.Add(value24);
		System.Windows.Forms.CheckBox fix_addon3 = this.Fix_addon3;
		base.Controls.Add(fix_addon3);
		System.Windows.Forms.CheckBox fix_addon4 = this.Fix_addon2;
		base.Controls.Add(fix_addon4);
		System.Windows.Forms.CheckBox fix_addon5 = this.Fix_addon1;
		base.Controls.Add(fix_addon5);
		System.Windows.Forms.CheckBox fix_addon6 = this.Fix_addon0;
		base.Controls.Add(fix_addon6);
		System.Windows.Forms.NumericUpDown value25 = this.probability_addon3;
		base.Controls.Add(value25);
		System.Windows.Forms.TrackBar value26 = this.probability_addon3scroll;
		base.Controls.Add(value26);
		System.Windows.Forms.Label value27 = this.label7;
		base.Controls.Add(value27);
		System.Windows.Forms.NumericUpDown value28 = this.probability_addon2;
		base.Controls.Add(value28);
		System.Windows.Forms.TrackBar value29 = this.probability_addon2scroll;
		base.Controls.Add(value29);
		System.Windows.Forms.Label value30 = this.label8;
		base.Controls.Add(value30);
		System.Windows.Forms.NumericUpDown value31 = this.probability_addon1;
		base.Controls.Add(value31);
		System.Windows.Forms.TrackBar value32 = this.probability_addon1scroll;
		base.Controls.Add(value32);
		System.Windows.Forms.Label value33 = this.label9;
		base.Controls.Add(value33);
		System.Windows.Forms.NumericUpDown value34 = this.probability_addon0;
		base.Controls.Add(value34);
		System.Windows.Forms.TrackBar value35 = this.probability_addon0scroll;
		base.Controls.Add(value35);
		System.Windows.Forms.Label value36 = this.label10;
		base.Controls.Add(value36);
		System.Windows.Forms.Label value37 = this.label_socket4;
		base.Controls.Add(value37);
		System.Windows.Forms.CheckBox fix_socket2 = this.Fix_socket3;
		base.Controls.Add(fix_socket2);
		System.Windows.Forms.CheckBox fix_socket3 = this.Fix_socket2;
		base.Controls.Add(fix_socket3);
		System.Windows.Forms.CheckBox fix_socket4 = this.Fix_socket1;
		base.Controls.Add(fix_socket4);
		System.Windows.Forms.CheckBox fix_socket5 = this.Fix_socket0;
		base.Controls.Add(fix_socket5);
		System.Windows.Forms.NumericUpDown value38 = this.probability_socket3;
		base.Controls.Add(value38);
		System.Windows.Forms.TrackBar value39 = this.probability_socket3scroll;
		base.Controls.Add(value39);
		System.Windows.Forms.Label value40 = this.label_socket3;
		base.Controls.Add(value40);
		System.Windows.Forms.NumericUpDown value41 = this.probability_socket2;
		base.Controls.Add(value41);
		System.Windows.Forms.TrackBar value42 = this.probability_socket2scroll;
		base.Controls.Add(value42);
		System.Windows.Forms.Label value43 = this.label_socket2;
		base.Controls.Add(value43);
		System.Windows.Forms.NumericUpDown value44 = this.probability_socket1;
		base.Controls.Add(value44);
		System.Windows.Forms.TrackBar value45 = this.probability_socket1scroll;
		base.Controls.Add(value45);
		System.Windows.Forms.Label value46 = this.label_socket1;
		base.Controls.Add(value46);
		System.Windows.Forms.NumericUpDown value47 = this.probability_socket0;
		base.Controls.Add(value47);
		System.Windows.Forms.TrackBar value48 = this.probability_socket0scroll;
		base.Controls.Add(value48);
		System.Windows.Forms.Label value49 = this.label_socket0;
		base.Controls.Add(value49);
		System.Windows.Forms.Button value50 = this.cmdok;
		base.Controls.Add(value50);
		System.Windows.Forms.Button value51 = this.cmdcancel;
		base.Controls.Add(value51);
		System.Windows.Forms.Label commonProbability = this.CommonProbability;
		base.Controls.Add(commonProbability);
		System.Windows.Forms.NumericUpDown currentID = this.CurrentID;
		base.Controls.Add(currentID);
		System.Windows.Forms.NumericUpDown currentProbability = this.CurrentProbability;
		base.Controls.Add(currentProbability);
		System.Windows.Forms.TrackBar currentProbabilityScroll = this.CurrentProbabilityScroll;
		base.Controls.Add(currentProbabilityScroll);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin41 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin41;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		System.Drawing.Size minimumSize = new System.Drawing.Size(880, 500);
		this.MinimumSize = minimumSize;
		base.Name = "AddonsEditor";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Addons Editor";
		this.toolTip.SetToolTip(this, "Always sort automatically");
		base.Shown += new System.EventHandler(AddonsEditor_Shown);
		base.Resize += new System.EventHandler(AddonsEditor_Resize);
		((System.ComponentModel.ISupportInitialize)this.dgwAddonsList).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbability).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbabilityScroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.newaddonid).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket4scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket3scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket2scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket1scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket0).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_socket0scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon4scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon3scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon2scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon1scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon0).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon0scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_uniqueaddon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_uniqueaddon_trackbar).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability_addon5scroll).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmbAddonsTarget_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (cmbAddonsTarget.SelectedIndex)
		{
		case 2:
			current_addons = unique_addons;
			break;
		case 1:
			current_addons = drop_addons;
			break;
		case 0:
			current_addons = craft_addons;
			break;
		}
		FillAddons();
	}

	private void probability_addon_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			NumericUpDown numericUpDown = (NumericUpDown)sender;
			string text = "scroll";
			TrackBar trackBar = (TrackBar)base.Controls[numericUpDown.Name + text];
			int startIndex = numericUpDown.Name.Length - 1;
			int num = Convert.ToInt32(numericUpDown.Name.Substring(startIndex));
			decimal value = numericUpDown.Value;
			addonscount_probs[num] = (float)value;
			if (!IsScroller || trackBar != ScrollingProbability)
			{
				decimal num2 = 10000000m;
				decimal value2 = numericUpDown.Value * num2;
				trackBar.Value = Convert.ToInt32(value2);
				GC.KeepAlive(this);
			}
		}
	}

	private void probability_addon_scroll_Scroll(object sender, EventArgs e)
	{
		ScrollingProbability = (TrackBar)sender;
		IsScroller = true;
		UpdateAddonsCountProbabilities();
		IsScroller = false;
	}

	private void UpdateAddonsCountProbabilities()
	{
		int length = ScrollingProbability.Name.Length - 6;
		string key = ScrollingProbability.Name.Substring(0, length);
		NumericUpDown numericUpDown = (NumericUpDown)base.Controls[key];
		decimal num = 10000000m;
		decimal num2 = (decimal)ScrollingProbability.Value / num;
		decimal num3 = 1m - num2;
		decimal num4 = default(decimal);
		int num5 = 0;
		int num6 = 0;
		if (0 < (nint)addonscount_probs.LongLength)
		{
			do
			{
				string text = "probability_addon";
				NumericUpDown numericUpDown2 = (NumericUpDown)base.Controls[text + num6];
				if (numericUpDown2 != numericUpDown)
				{
					string text2 = "Fix_addon";
					if (((CheckBox)base.Controls[text2 + num6]).Checked)
					{
						decimal value = numericUpDown2.Value;
						num3 -= value;
						num5++;
					}
					else
					{
						decimal value2 = numericUpDown2.Value;
						num4 += value2;
					}
				}
				num6++;
			}
			while (num6 < (nint)addonscount_probs.LongLength);
		}
		if (!(num3 < default(decimal)) && (!(num4 == default(decimal)) || num5 < (nint)addonscount_probs.LongLength - 1))
		{
			numericUpDown.Value = num2;
		}
		else
		{
			decimal num7 = 10000000m;
			decimal value3 = numericUpDown.Value * num7;
			ScrollingProbability.Value = Convert.ToInt32(value3);
		}
		int num8 = 0;
		if (0 < (nint)addonscount_probs.LongLength)
		{
			do
			{
				string text3 = "probability_addon";
				NumericUpDown numericUpDown3 = (NumericUpDown)base.Controls[text3 + num8];
				string text4 = "Fix_addon";
				if (!((CheckBox)base.Controls[text4 + num8]).Checked && numericUpDown3 != numericUpDown)
				{
					decimal num9 = default(decimal);
					if (num4 > default(decimal))
					{
						num9 = numericUpDown3.Value / num4;
					}
					else
					{
						decimal num10 = addonscount_probs.Length;
						num9 = 1m / num10;
					}
					if (num3 <= default(decimal))
					{
						num9 = default(decimal);
					}
					decimal num11 = num3 * num9;
					decimal num12 = 1m;
					if (num11 > num12)
					{
						num11 = 1m;
					}
					else if (num11 < default(decimal))
					{
						num11 = default(decimal);
					}
					numericUpDown3.Value = num11;
				}
				num8++;
			}
			while (num8 < (nint)addonscount_probs.LongLength);
		}
		decimal value4 = probability_addon4.Value;
		decimal value5 = probability_addon3.Value;
		decimal value6 = probability_addon2.Value;
		decimal value7 = probability_addon1.Value;
		decimal num13 = probability_addon0.Value + value7 + value6 + value5 + value4;
		decimal num14 = 1m;
		if (num13 < num14)
		{
			decimal num15 = 1m - num13;
			decimal num16 = numericUpDown.Value + num15;
			decimal num17 = 1m;
			if (num16 > num17)
			{
				num16 = 1m;
			}
			else if (num16 < default(decimal))
			{
				num16 = default(decimal);
			}
			numericUpDown.Value = num16;
		}
		GC.KeepAlive(this);
	}

	private void probability_socket_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			NumericUpDown numericUpDown = (NumericUpDown)sender;
			string text = "scroll";
			TrackBar trackBar = (TrackBar)base.Controls[numericUpDown.Name + text];
			int startIndex = numericUpDown.Name.Length - 1;
			int num = Convert.ToInt32(numericUpDown.Name.Substring(startIndex));
			switch (cmbSocketsCountTarget.SelectedIndex)
			{
			case 2:
			{
				decimal value3 = numericUpDown.Value;
				craft_socketscount_probs[num] = (float)value3;
				decimal value4 = numericUpDown.Value;
				drop_socketscount_probs[num] = (float)value4;
				break;
			}
			case 1:
			{
				decimal value2 = numericUpDown.Value;
				drop_socketscount_probs[num] = (float)value2;
				break;
			}
			case 0:
			{
				decimal value = numericUpDown.Value;
				craft_socketscount_probs[num] = (float)value;
				break;
			}
			}
			if (!IsScroller || trackBar != ScrollingProbability)
			{
				decimal num2 = 10000000m;
				decimal value5 = numericUpDown.Value * num2;
				trackBar.Value = Convert.ToInt32(value5);
				GC.KeepAlive(this);
			}
		}
	}

	private void probability_socket_scroll_Scroll(object sender, EventArgs e)
	{
		ScrollingProbability = (TrackBar)sender;
		IsScroller = true;
		UpdateSocketsCountProbabilities();
		IsScroller = false;
	}

	private void UpdateSocketsCountProbabilities()
	{
		int length = ScrollingProbability.Name.Length - 6;
		string key = ScrollingProbability.Name.Substring(0, length);
		NumericUpDown numericUpDown = (NumericUpDown)base.Controls[key];
		decimal num = 10000000m;
		decimal num2 = (decimal)ScrollingProbability.Value / num;
		decimal num3 = 1m - num2;
		decimal num4 = default(decimal);
		int num5 = 0;
		int num6 = 0;
		if (0 < (nint)craft_socketscount_probs.LongLength)
		{
			do
			{
				string text = "probability_socket";
				NumericUpDown numericUpDown2 = (NumericUpDown)base.Controls[text + num6];
				if (numericUpDown2 != numericUpDown)
				{
					string text2 = "Fix_socket";
					if (((CheckBox)base.Controls[text2 + num6]).Checked)
					{
						decimal value = numericUpDown2.Value;
						num3 -= value;
						num5++;
					}
					else
					{
						decimal value2 = numericUpDown2.Value;
						num4 += value2;
					}
				}
				num6++;
			}
			while (num6 < (nint)craft_socketscount_probs.LongLength);
		}
		if (!(num3 < default(decimal)) && (!(num4 == default(decimal)) || num5 < (nint)craft_socketscount_probs.LongLength - 1))
		{
			numericUpDown.Value = num2;
		}
		else
		{
			decimal num7 = 10000000m;
			decimal value3 = numericUpDown.Value * num7;
			ScrollingProbability.Value = Convert.ToInt32(value3);
		}
		int num8 = 0;
		if (0 < (nint)craft_socketscount_probs.LongLength)
		{
			do
			{
				string text3 = "probability_socket";
				NumericUpDown numericUpDown3 = (NumericUpDown)base.Controls[text3 + num8];
				string text4 = "Fix_socket";
				if (!((CheckBox)base.Controls[text4 + num8]).Checked && numericUpDown3 != numericUpDown)
				{
					decimal num9 = default(decimal);
					if (num4 > default(decimal))
					{
						num9 = numericUpDown3.Value / num4;
					}
					else
					{
						decimal num10 = craft_socketscount_probs.Length;
						num9 = 1m / num10;
					}
					if (num3 <= default(decimal))
					{
						num9 = default(decimal);
					}
					decimal value4 = num3 * num9;
					numericUpDown3.Value = value4;
				}
				num8++;
			}
			while (num8 < (nint)craft_socketscount_probs.LongLength);
		}
		decimal value5 = probability_socket4.Value;
		decimal value6 = probability_socket3.Value;
		decimal value7 = probability_socket2.Value;
		decimal value8 = probability_socket1.Value;
		decimal num11 = probability_socket0.Value + value8 + value7 + value6 + value5;
		decimal num12 = 1m;
		if (num11 < num12)
		{
			decimal num13 = 1m - num11;
			decimal value9 = numericUpDown.Value + num13;
			numericUpDown.Value = value9;
		}
		GC.KeepAlive(this);
	}

	private void cmbSocketsCountTarget_SelectedIndexChanged(object sender, EventArgs e)
	{
		float[] array = null;
		switch (cmbSocketsCountTarget.SelectedIndex)
		{
		case 2:
			array = craft_socketscount_probs;
			break;
		case 1:
			array = drop_socketscount_probs;
			break;
		case 0:
			array = craft_socketscount_probs;
			break;
		}
		if (array == null)
		{
			return;
		}
		dontchange = true;
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				if (array[num] > 1f)
				{
					array[num] = 1f;
				}
				decimal value = (decimal)array[num];
				string text = "probability_socket";
				((NumericUpDown)base.Controls[text + num]).Value = value;
				decimal num2 = 10000000m;
				decimal num3 = (decimal)array[num] * num2;
				string text2 = "scroll";
				string text3 = "probability_socket";
				((TrackBar)base.Controls[string.Concat(text3 + num, text2)]).Value = (int)num3;
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		dontchange = false;
	}

	private void probability_uniqueaddon_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			decimal value = probability_uniqueaddon.Value;
			uniqueaddon_prob = (float)value;
			GC.KeepAlive(this);
		}
	}

	private void probability_uniqueaddon_trackbar_Scroll(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			decimal num = 10000000m;
			decimal value = (decimal)probability_uniqueaddon_trackbar.Value / num;
			probability_uniqueaddon.Value = value;
			GC.KeepAlive(this);
		}
	}

	private void newaddonid_DoubleClick(object sender, EventArgs e)
	{
		CStorage.ResetBuffer();
		new AddonsWindow(ItemPos.l, "0", "equipaddon", eLC, CStorage).ShowDialog();
		if (CommonStorage.sData != null)
		{
			newaddonid.Text = CommonStorage.sData;
		}
		GC.KeepAlive(this);
	}

	private void CurrentID_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			if (dgwAddonsList.SelectedRows.Count < 1)
			{
				GC.KeepAlive(this);
				return;
			}
			decimal value = CurrentID.Value;
			DataGridView dataGridView = dgwAddonsList;
			dgwAddonsList[0, dataGridView.SelectedRows[0].Index].Value = value.ToString();
			GC.KeepAlive(this);
		}
	}

	private void CurrentID_DoubleClick(object sender, EventArgs e)
	{
		ChangeCurrentItem();
	}

	private void dgwAddonsList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (!dontchange && e.RowIndex >= 0)
		{
			dontchange = true;
			int rowIndex = e.RowIndex;
			if (e.ColumnIndex == 0)
			{
				string text = null;
				if (dgwAddonsList[0, rowIndex].Value != null)
				{
					text = dgwAddonsList[0, rowIndex].Value.ToString();
				}
				if (global::RSGlobal.RSGlobal.IsUIntFast(text))
				{
					current_addons[rowIndex].id = Convert.ToInt32(text);
					string addonNameByID = eLC.Addons.GetAddonNameByID(current_addons[rowIndex].id);
					if (addonNameByID != "")
					{
						dgwAddonsList[1, rowIndex].Value = addonNameByID;
						int id = current_addons[rowIndex].id;
						if (eLC.Addons.IsAbility(id.ToString()))
						{
							dgwAddonsList[1, rowIndex].Style.ForeColor = SpecialColors.AddonSkillColorPW;
						}
						else
						{
							dgwAddonsList[1, rowIndex].Style.ForeColor = SpecialColors.AddonColor;
						}
						CurrentID.Text = text;
					}
					else
					{
						string value = TextStorage.TEXTS._GetText(347, 0, null);
						dgwAddonsList[1, rowIndex].Value = value;
						Color red = Color.Red;
						dgwAddonsList[1, rowIndex].Style.ForeColor = red;
					}
				}
				else
				{
					int id2 = current_addons[rowIndex].id;
					dgwAddonsList[0, rowIndex].Value = id2.ToString();
				}
			}
			else if (e.ColumnIndex == 2)
			{
				string text2 = null;
				if (dgwAddonsList[2, e.RowIndex].Value != null)
				{
					text2 = dgwAddonsList[2, e.RowIndex].Value.ToString();
					if (text2.Contains("%"))
					{
						text2 = text2.Substring(0, text2.Length - 1);
					}
					else
					{
						DataGridViewCell dataGridViewCell = dgwAddonsList[2, e.RowIndex];
						string text3 = "%";
						dataGridViewCell.Value = string.Concat(dataGridViewCell.Value, text3);
					}
				}
				if (global::RSGlobal.RSGlobal.IsNumber(text2))
				{
					if (Convert.ToDouble(text2) >= 100.0)
					{
						text2 = "100";
						string value2 = "100%";
						dgwAddonsList[2, e.RowIndex].Value = value2;
					}
					else if (Convert.ToDouble(text2) <= 0.0)
					{
						text2 = "0";
						string value3 = "0%";
						dgwAddonsList[2, e.RowIndex].Value = value3;
					}
					float probability = Convert.ToSingle(text2) / 100f;
					current_addons[rowIndex].probability = probability;
					if (rowIndex == dgwAddonsList.SelectedRows[0].Index)
					{
						decimal value4 = Convert.ToDecimal(text2);
						CurrentProbability.Value = value4;
					}
				}
				else
				{
					float probability2 = current_addons[rowIndex].probability;
					int numAfterDecimal = 2;
					if ((double)probability2 < 0.0001)
					{
						numAfterDecimal = 4;
					}
					string value5 = global::RSGlobal.RSGlobal.ToPercent(probability2, numAfterDecimal);
					dgwAddonsList[2, e.RowIndex].Value = value5;
				}
			}
			dontchange = false;
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void RefreshProbabilitiesStatus()
	{
		float num = 0f;
		int num2 = 0;
		ADDON[] array = current_addons;
		int num3 = array.Length;
		if (0 < num3)
		{
			do
			{
				num = (float)((double)array[num2].probability + (double)num);
				num2++;
			}
			while (num2 < num3);
		}
		double num4 = Math.Round((double)num * 100.0, 2);
		string text = "%";
		CommonProbability.Text = num4 + text;
		if (Math.Round(num, 5) == 1.0)
		{
			Color green = Color.Green;
			CommonProbability.ForeColor = green;
		}
		else
		{
			Color red = Color.Red;
			CommonProbability.ForeColor = red;
		}
		GC.KeepAlive(this);
	}

	private void FillAddons()
	{
		dgwAddonsList.Rows.Clear();
		int num = 0;
		ADDON[] array = current_addons;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				string addonNameByID = eLC.Addons.GetAddonNameByID(array[num].id);
				float probability = current_addons[num].probability;
				int numAfterDecimal = 2;
				if ((double)probability < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string text = global::RSGlobal.RSGlobal.ToPercent(probability, numAfterDecimal);
				object[] array2 = new object[5];
				int id = current_addons[num].id;
				array2[0] = id.ToString();
				array2[1] = addonNameByID;
				array2[2] = text;
				array2[3] = null;
				array2[4] = false;
				dgwAddonsList.Rows.Add(array2);
				if (addonNameByID != "")
				{
					int id2 = current_addons[num].id;
					if (eLC.Addons.IsAbility(id2.ToString()))
					{
						Color foreColor = Color.FromArgb(16736256);
						dgwAddonsList[1, num].Style.ForeColor = foreColor;
					}
					else
					{
						Color foreColor2 = Color.FromArgb(114, 114, 240);
						dgwAddonsList[1, num].Style.ForeColor = foreColor2;
					}
				}
				else
				{
					string value = TextStorage.TEXTS._GetText(347, 0, null);
					dgwAddonsList[1, num].Value = value;
					Color red = Color.Red;
					dgwAddonsList[1, num].Style.ForeColor = red;
				}
				num++;
				array = current_addons;
			}
			while (num < (nint)array.LongLength);
		}
		if (chkAutoSort.Checked)
		{
			Sort();
		}
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: true);
	}

	private void CurrentProbability_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			if (dgwAddonsList.SelectedRows.Count < 1)
			{
				GC.KeepAlive(this);
				return;
			}
			decimal num = 10m;
			decimal num2 = CurrentProbability.Value * num;
			CurrentProbabilityScroll.Value = (int)num2;
			RecalculateAddonsProbabilities();
		}
	}

	private void CurrentProbabilityScroll_Scroll(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			decimal value = CurrentProbabilityScroll.Value / 10;
			CurrentProbability.Value = value;
			GC.KeepAlive(this);
		}
	}

	private void RecalculateAddonsProbabilities()
	{
		if (dgwAddonsList.RowCount != 0 && dgwAddonsList.SelectedRows.Count != 0)
		{
			decimal num = 100m;
			float num2 = (float)(CurrentProbability.Value / num);
			if (num2 < 1E-06f)
			{
				num2 = 0f;
			}
			float num3 = (float)(1.0 - (double)num2);
			float num4 = 0f;
			int num5 = 0;
			int index = dgwAddonsList.SelectedRows[0].Index;
			int num6 = 0;
			if (0 < (nint)current_addons.LongLength)
			{
				do
				{
					if (num6 != index)
					{
						if ((bool)dgwAddonsList[4, num6].Value)
						{
							num3 = (float)((double)num3 - (double)current_addons[num6].probability);
							num5++;
						}
						else
						{
							num4 = (float)((double)current_addons[num6].probability + (double)num4);
						}
					}
					num6++;
				}
				while (num6 < (nint)current_addons.LongLength);
			}
			dontchange = true;
			if (!(num3 < 0f) && (num4 != 0f || num5 < (nint)current_addons.LongLength - 1))
			{
				current_addons[index].probability = num2;
				int numAfterDecimal = 2;
				if ((double)num2 < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string value = global::RSGlobal.RSGlobal.ToPercent(num2, numAfterDecimal);
				dgwAddonsList[2, index].Value = value;
				decimal value2 = (decimal)(num2 * 100f);
				CurrentProbability.Value = value2;
			}
			else
			{
				decimal num7 = 10m;
				decimal num8 = CurrentProbability.Value * num7;
				CurrentProbabilityScroll.Value = (int)num8;
			}
			int num9 = 0;
			if (0 < (nint)current_addons.LongLength)
			{
				do
				{
					if (!(bool)dgwAddonsList[4, num9].Value && num9 != index)
					{
						ADDON[] array;
						float num10;
						if (num4 > 0f)
						{
							array = current_addons;
							num10 = (float)((double)array[num9].probability / (double)num4);
						}
						else
						{
							array = current_addons;
							num10 = (float)(1.0 / (double)(float)(nint)array.LongLength);
						}
						if (num3 <= 0f)
						{
							num10 = 0f;
						}
						array[num9].probability = (float)((double)num10 * (double)num3);
						float probability = current_addons[num9].probability;
						int numAfterDecimal2 = 2;
						if ((double)probability < 0.0001)
						{
							numAfterDecimal2 = 4;
						}
						string value3 = global::RSGlobal.RSGlobal.ToPercent(probability, numAfterDecimal2);
						dgwAddonsList[2, num9].Value = value3;
					}
					num9++;
				}
				while (num9 < (nint)current_addons.LongLength);
			}
			float num11 = 0f;
			int num12 = 0;
			ADDON[] array2 = current_addons;
			int num13 = array2.Length;
			if (0 < num13)
			{
				do
				{
					num11 = (float)((double)array2[num12].probability + (double)num11);
					num12++;
				}
				while (num12 < num13);
				if (num11 == 1f)
				{
					goto IL_044d;
				}
			}
			int maxValueIndex = GetMaxValueIndex(array2);
			ADDON aDDON = current_addons[maxValueIndex];
			ADDON aDDON2 = aDDON;
			aDDON2.probability = (float)((double)aDDON2.probability + (1.0 - (double)num11));
			aDDON = current_addons[maxValueIndex];
			if (aDDON.probability < 0f)
			{
				aDDON.probability = 0f;
			}
			float probability2 = current_addons[maxValueIndex].probability;
			int numAfterDecimal3 = 2;
			if ((double)probability2 < 0.0001)
			{
				numAfterDecimal3 = 4;
			}
			string value4 = global::RSGlobal.RSGlobal.ToPercent(probability2, numAfterDecimal3);
			dgwAddonsList[2, maxValueIndex].Value = value4;
			goto IL_044d;
		}
		GC.KeepAlive(this);
		return;
		IL_044d:
		dontchange = false;
		RefreshProbabilitiesStatus();
		if (chkAutoSort.Checked)
		{
			Sort();
		}
		UpdateGraphicalProbs(bResize: false);
	}

	private void dgwAddonsList_SelectionChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			dontchange = true;
			if (dgwAddonsList.SelectedRows.Count > 0)
			{
				int index = dgwAddonsList.SelectedRows[0].Index;
				CurrentID.Text = dgwAddonsList[0, index].Value.ToString();
				decimal value = Convert.ToDecimal(current_addons[index].probability * 100f);
				CurrentProbability.Value = value;
				decimal num = 10m;
				decimal num2 = CurrentProbability.Value * num;
				CurrentProbabilityScroll.Value = (int)num2;
			}
			else
			{
				CurrentID.Text = "0";
				CurrentProbability.Text = "0";
				CurrentProbabilityScroll.Value = 0;
			}
			dontchange = false;
		}
	}

	private void dgwAddonsList_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 4 && e.RowIndex > -1)
		{
			int num = ((!(bool)dgwAddonsList[4, e.RowIndex].Value) ? 1 : 0);
			dgwAddonsList[4, e.RowIndex].Value = (byte)num != 0;
			dgwAddonsList.RefreshEdit();
		}
		GC.KeepAlive(this);
	}

	private void dgwAddonsList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 1 || e.ColumnIndex == 3)
		{
			ChangeCurrentItem();
		}
	}

	private void ChangeCurrentItem()
	{
		CStorage.ResetBuffer();
		new AddonsWindow(ItemPos.l, "0", "equipaddon", eLC, CStorage).ShowDialog();
		if (CommonStorage.sData != null)
		{
			CurrentID.Text = CommonStorage.sData;
		}
		GC.KeepAlive(this);
	}

	private void cmdAdd_Click(object sender, EventArgs e)
	{
		int num = ((cmbAddonsTarget.SelectedIndex != 2) ? 32 : 16);
		if ((nint)current_addons.LongLength >= num)
		{
			object[] vars = new object[1] { num };
			TextStorage.TEXTS.ShowMessage(426, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
			return;
		}
		if (newaddonid.Value == default(decimal))
		{
			CStorage.ResetBuffer();
			new AddonsWindow(ItemPos.l, "0", "equipaddon", eLC, CStorage).ShowDialog();
			if (CommonStorage.sData == null)
			{
				GC.KeepAlive(this);
				return;
			}
			newaddonid.Text = CommonStorage.sData;
		}
		int id = (int)newaddonid.Value;
		int num2 = 0;
		if (cmbAddonsTarget.SelectedIndex == 0)
		{
			Array.Resize(ref craft_addons, (int)((nint)craft_addons.LongLength + 1));
			num2 = (int)((nint)craft_addons.LongLength - 1);
			craft_addons[num2] = new ADDON(id);
			current_addons = craft_addons;
		}
		else if (cmbAddonsTarget.SelectedIndex == 1)
		{
			Array.Resize(ref drop_addons, (int)((nint)drop_addons.LongLength + 1));
			num2 = (int)((nint)drop_addons.LongLength - 1);
			drop_addons[num2] = new ADDON(id);
			current_addons = drop_addons;
		}
		else if (cmbAddonsTarget.SelectedIndex == 2)
		{
			Array.Resize(ref unique_addons, (int)((nint)unique_addons.LongLength + 1));
			num2 = (int)((nint)unique_addons.LongLength - 1);
			unique_addons[num2] = new ADDON(id);
			current_addons = unique_addons;
		}
		ADDON[] array = current_addons;
		if ((nint)array.LongLength == 1)
		{
			array[0].probability = 1f;
		}
		string addonNameByID = eLC.Addons.GetAddonNameByID(current_addons[num2].id);
		float probability = current_addons[num2].probability;
		int numAfterDecimal = 2;
		if ((double)probability < 0.0001)
		{
			numAfterDecimal = 4;
		}
		string text = global::RSGlobal.RSGlobal.ToPercent(probability, numAfterDecimal);
		object[] array2 = new object[5];
		int id2 = current_addons[num2].id;
		array2[0] = id2.ToString();
		array2[1] = addonNameByID;
		array2[2] = text;
		array2[3] = null;
		array2[4] = false;
		dgwAddonsList.Rows.Add(array2);
		if (addonNameByID != "")
		{
			int id3 = current_addons[num2].id;
			if (eLC.Addons.IsAbility(id3.ToString()))
			{
				Color foreColor = Color.FromArgb(16736256);
				dgwAddonsList[1, num2].Style.ForeColor = foreColor;
			}
			else
			{
				Color foreColor2 = Color.FromArgb(114, 114, 240);
				dgwAddonsList[1, num2].Style.ForeColor = foreColor2;
			}
		}
		else
		{
			string value = TextStorage.TEXTS._GetText(347, 0, null);
			dgwAddonsList[1, num2].Value = value;
			Color red = Color.Red;
			dgwAddonsList[1, num2].Style.ForeColor = red;
		}
		dgwAddonsList[3, num2].Tag = 0f;
		int index = dgwAddonsList.RowCount - 1;
		dgwAddonsList.Rows[index].Selected = true;
		int rowIndex = dgwAddonsList.RowCount - 1;
		dgwAddonsList.CurrentCell = dgwAddonsList[1, rowIndex];
		UpdateGraphicalProbs(bResize: true);
	}

	private void cmdDel_Click(object sender, EventArgs e)
	{
		if (dgwAddonsList.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		if ((nint)current_addons.LongLength > 1)
		{
			bool flag = chkAutoSort.Checked;
			chkAutoSort.Checked = false;
			CurrentProbability.Value = default(decimal);
			RecalculateAddonsProbabilities();
			chkAutoSort.Checked = flag;
		}
		int num = dgwAddonsList.SelectedRows[0].Index;
		if (num < (nint)current_addons.LongLength - 1)
		{
			do
			{
				int num2 = num + 1;
				ADDON aDDON = current_addons[num2].Clone();
				current_addons[num] = aDDON;
				num = num2;
			}
			while (num < (nint)current_addons.LongLength - 1);
		}
		if (cmbAddonsTarget.SelectedIndex == 0)
		{
			Array.Resize(ref craft_addons, (int)((nint)craft_addons.LongLength - 1));
			current_addons = craft_addons;
		}
		else if (cmbAddonsTarget.SelectedIndex == 1)
		{
			Array.Resize(ref drop_addons, (int)((nint)drop_addons.LongLength - 1));
			current_addons = drop_addons;
		}
		else if (cmbAddonsTarget.SelectedIndex == 2)
		{
			Array.Resize(ref unique_addons, (int)((nint)unique_addons.LongLength - 1));
			current_addons = unique_addons;
		}
		DataGridView dataGridView = dgwAddonsList;
		dgwAddonsList.Rows.RemoveAt(dataGridView.SelectedRows[0].Index);
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: true);
	}

	private static float ProbSelectorFunc(ADDON addon)
	{
		return addon.probability;
	}

	private void Sort()
	{
		if (dgwAddonsList.Rows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		Func<ADDON, float> keySelector = ProbSelectorFunc;
		ADDON[] array = new List<ADDON>(current_addons).OrderByDescending(keySelector).ToArray();
		switch (cmbAddonsTarget.SelectedIndex)
		{
		case 2:
			unique_addons = array;
			break;
		case 1:
			drop_addons = array;
			break;
		case 0:
			craft_addons = array;
			break;
		}
		cmbAddonsTarget_SelectedIndexChanged(null, null);
	}

	private void cmdSort_Click(object sender, EventArgs e)
	{
		cmdSort.Enabled = false;
		Sort();
		cmdSort.Enabled = true;
		GC.KeepAlive(this);
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
			return;
		}
		int[] selectedElItems = CommonStorage.SelectedElItems;
		int num = 0;
		if (0 < (nint)selectedElItems.LongLength)
		{
			do
			{
				ItemPos.e = selectedElItems[num];
				eList eList2 = eLC.Lists[ItemPos.l];
				float num2 = addonscount_probs[0];
				ITEMPOS itemPos = ItemPos;
				eLC.Lists[itemPos.l].elementValues[itemPos.e][eList2.get_fields("probability_addon_num0")] = num2;
				eList2 = eLC.Lists[ItemPos.l];
				float num3 = addonscount_probs[1];
				itemPos = ItemPos;
				eLC.Lists[itemPos.l].elementValues[itemPos.e][eList2.get_fields("probability_addon_num1")] = num3;
				eList2 = eLC.Lists[ItemPos.l];
				float num4 = addonscount_probs[2];
				itemPos = ItemPos;
				eLC.Lists[itemPos.l].elementValues[itemPos.e][eList2.get_fields("probability_addon_num2")] = num4;
				eList2 = eLC.Lists[ItemPos.l];
				float num5 = addonscount_probs[3];
				itemPos = ItemPos;
				eLC.Lists[itemPos.l].elementValues[itemPos.e][eList2.get_fields("probability_addon_num3")] = num5;
				if (addon4_f > 0)
				{
					eList2 = eLC.Lists[ItemPos.l];
					float num6 = addonscount_probs[4];
					itemPos = ItemPos;
					eLC.Lists[itemPos.l].elementValues[itemPos.e][eList2.get_fields("probability_addon_num4")] = num6;
				}
				if (addon5_f > 0)
				{
					eList2 = eLC.Lists[ItemPos.l];
					float num7 = addonscount_probs[5];
					ITEMPOS itemPos2 = ItemPos;
					eLC.Lists[itemPos2.l].elementValues[itemPos2.e][eList2.get_fields("probability_addon_num5")] = num7;
				}
				int num8 = 0;
				float[] array = drop_socketscount_probs;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						int num9 = num8;
						eList eList3 = eLC.Lists[ItemPos.l];
						float num10 = array[num8];
						string text = "drop_probability_socket";
						ITEMPOS itemPos3 = ItemPos;
						eLC.Lists[itemPos3.l].elementValues[itemPos3.e][eList3.get_fields(text + num9)] = num10;
						int num11 = num8;
						eList eList4 = eLC.Lists[ItemPos.l];
						float num12 = craft_socketscount_probs[num8];
						string text2 = "make_probability_socket";
						ITEMPOS itemPos4 = ItemPos;
						eLC.Lists[itemPos4.l].elementValues[itemPos4.e][eList4.get_fields(text2 + num11)] = num12;
						num8++;
						array = drop_socketscount_probs;
					}
					while (num8 < (nint)array.LongLength);
				}
				int l = ItemPos.l;
				eList eList5 = eLC.Lists[l];
				string uListName = eList5.uListName;
				int num13 = eList5.get_fields("addons_1_id_addon");
				int num14 = eLC.Lists[l].get_fields("rands_1_id_rand");
				int num15 = 0;
				int num16 = num13;
				eList5 = eLC.Lists[l];
				if (num13 <= eList5.get_fields("addons_32_id_addon"))
				{
					eList eList6;
					do
					{
						int num17 = 0;
						float num18 = 0f;
						ADDON[] array2 = craft_addons;
						if (num15 < (nint)array2.LongLength)
						{
							ADDON aDDON = array2[num15];
							num17 = aDDON.id;
							num18 = aDDON.probability;
						}
						ITEMPOS itemPos5 = ItemPos;
						eLC.Lists[itemPos5.l].elementValues[itemPos5.e][num16] = num17;
						itemPos5 = ItemPos;
						eLC.Lists[itemPos5.l].elementValues[itemPos5.e][num16 + 1] = num18;
						num15++;
						num16 += 2;
						eList6 = eLC.Lists[l];
					}
					while (num16 <= eList6.get_fields("addons_32_id_addon"));
				}
				if (craft_addons.Length == 0)
				{
					ITEMPOS itemPos6 = ItemPos;
					eLC.Lists[itemPos6.l].elementValues[itemPos6.e][num13 + 1] = 1f;
				}
				int num19 = 0;
				int num20 = num14;
				eList eList7 = eLC.Lists[l];
				if (num14 <= eList7.get_fields("rands_32_id_rand"))
				{
					eList eList8;
					do
					{
						int num21 = 0;
						float num22 = 0f;
						ADDON[] array3 = drop_addons;
						if (num19 < (nint)array3.LongLength)
						{
							ADDON aDDON2 = array3[num19];
							num21 = aDDON2.id;
							num22 = aDDON2.probability;
						}
						ITEMPOS itemPos7 = ItemPos;
						eLC.Lists[itemPos7.l].elementValues[itemPos7.e][num20] = num21;
						itemPos7 = ItemPos;
						eLC.Lists[itemPos7.l].elementValues[itemPos7.e][num20 + 1] = num22;
						num19++;
						num20 += 2;
						eList8 = eLC.Lists[l];
					}
					while (num20 <= eList8.get_fields("rands_32_id_rand"));
				}
				if (drop_addons.Length == 0)
				{
					ITEMPOS itemPos8 = ItemPos;
					eLC.Lists[itemPos8.l].elementValues[itemPos8.e][num14 + 1] = 1f;
				}
				ITEMPOS itemPos9;
				if (uListName == "WEAPON_ESSENCE")
				{
					int num23 = 0;
					int num24 = eLC.Lists[l].get_fields("uniques_1_id_unique");
					int num25 = eLC.Lists[l].get_fields("hides_16_id_hide");
					if (num25 < 0)
					{
						num25 = eLC.Lists[l].get_fields("uniques_16_id_unique");
					}
					int num26 = num24;
					if (num24 <= num25)
					{
						do
						{
							int num27 = 0;
							float num28 = 0f;
							ADDON[] array4 = unique_addons;
							if (num23 < (nint)array4.LongLength)
							{
								ADDON aDDON3 = array4[num23];
								num27 = aDDON3.id;
								num28 = aDDON3.probability;
							}
							itemPos9 = ItemPos;
							eLC.Lists[itemPos9.l].elementValues[itemPos9.e][num26] = num27;
							itemPos9 = ItemPos;
							eLC.Lists[itemPos9.l].elementValues[itemPos9.e][num26 + 1] = num28;
							num23++;
							num26 += 2;
						}
						while (num26 <= num25);
					}
					if (unique_addons.Length == 0)
					{
						itemPos9 = ItemPos;
						eLC.Lists[itemPos9.l].elementValues[itemPos9.e][num24 + 1] = 1f;
					}
					eList eList9 = eLC.Lists[ItemPos.l];
					float num29 = uniqueaddon_prob;
					itemPos9 = ItemPos;
					eLC.Lists[itemPos9.l].elementValues[itemPos9.e][eList9.get_fields("probability_unique")] = num29;
				}
				itemPos9 = ItemPos;
				eLC.ItemChanged(itemPos9.l, itemPos9.e);
				num++;
			}
			while (num < (nint)selectedElItems.LongLength);
		}
		int selectedIndex = cmbSocketsCountTarget.SelectedIndex;
		string settingName = "SocketsCountTarget";
		string section = "AddonsEditor";
		Settings.SaveSetting(section, settingName, selectedIndex.ToString());
		int selectedIndex2 = cmbAddonsTarget.SelectedIndex;
		section = "AddonsTarget";
		settingName = "AddonsEditor";
		Settings.SaveSetting(settingName, section, selectedIndex2.ToString());
		bool flag = chkAutoSort.Checked;
		section = "AutoSort";
		settingName = "AddonsEditor";
		Settings.SaveSetting(settingName, section, flag.ToString());
		Close();
	}

	private void newaddonid_ValueChanged(object sender, EventArgs e)
	{
	}

	private void cmdCopyCraftToDrop_Click(object sender, EventArgs e)
	{
		ADDON[] array = craft_addons;
		drop_addons = new ADDON[(nint)array.LongLength];
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				drop_addons[num] = craft_addons[num].Clone();
				num++;
			}
			while (num < (nint)craft_addons.LongLength);
		}
		if (cmbAddonsTarget.SelectedIndex == 1)
		{
			current_addons = drop_addons;
			FillAddons();
			if (chkAutoSort.Checked)
			{
				Sort();
			}
		}
	}

	private void dgwAddonsList_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.ColumnIndex == 2 || e.ColumnIndex == 3)
		{
			Sort();
		}
	}

	private int GetMaxValueIndex(ADDON[] Arr)
	{
		float num = 0f;
		int result = 0;
		int num2 = Arr.Length;
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				float probability = Arr[num3].probability;
				if ((double)probability > (double)num)
				{
					num = probability;
					result = num3;
				}
				num3++;
			}
			while (num3 < num2);
		}
		return result;
	}

	private void UpdateGraphicalProbs([MarshalAs(UnmanagedType.U1)] bool bResize)
	{
		RAE.RSGlobal.recurse_level_UpdateGraphicalProbs++;
		int num = clmProbGraphical.HeaderCell.Size.Width;
		int num2 = 0;
		if (0 < (nint)current_addons.LongLength)
		{
			while (RAE.RSGlobal.recurse_level_UpdateGraphicalProbs == RAE.RSGlobal.valid_recurse_level_UpdateGraphicalProbs && num2 < dgwAddonsList.RowCount)
			{
				if (!bResize)
				{
					float probability = current_addons[num2].probability;
					int num3 = 0;
					if (probability > 1E-06f)
					{
						num3 = (int)((double)(float)num * (double)probability - 2.0);
						num3 = ((num3 < 1) ? 1 : num3);
					}
					if ((int)dgwAddonsList[3, num2].Tag == num3)
					{
						goto IL_0144;
					}
				}
				float probability2 = current_addons[num2].probability;
				dgwAddonsList[3, num2].Value = global::RSGlobal.RSGlobal.DrawProgress(probability2, num, 18);
				float probability3 = current_addons[num2].probability;
				int num4 = 0;
				if (probability3 > 1E-06f)
				{
					num4 = (int)((double)(float)num * (double)probability3 - 2.0);
					num4 = ((num4 < 1) ? 1 : num4);
				}
				dgwAddonsList[3, num2].Tag = num4;
				goto IL_0144;
				IL_0144:
				num2++;
				if (num2 >= (nint)current_addons.LongLength)
				{
					break;
				}
			}
		}
		RAE.RSGlobal.recurse_level_UpdateGraphicalProbs--;
		GC.KeepAlive(this);
	}

	private void AddonsEditor_Shown(object sender, EventArgs e)
	{
		UpdateGraphicalProbs(bResize: true);
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
		}
	}

	private void AddonsEditor_Resize(object sender, EventArgs e)
	{
	}

	private void dgwAddonsList_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		if (e.Column.Index == 2 || e.Column.Index == 3)
		{
			float num = (float)dgwAddonsList[2, e.RowIndex1].Tag;
			float num2 = (float)dgwAddonsList[2, e.RowIndex2].Tag;
			if ((double)num > (double)num2)
			{
				e.SortResult = 1;
				e.Handled = true;
			}
			else if ((double)num < (double)num2)
			{
				e.SortResult = -1;
				e.Handled = true;
			}
			else
			{
				e.SortResult = 0;
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwAddonsList_Sorted(object sender, EventArgs e)
	{
		if (dgwAddonsList.SelectedRows.Count > 0)
		{
			DataGridView dataGridView = dgwAddonsList;
			dgwAddonsList.CurrentCell = dataGridView[1, dgwAddonsList.SelectedRows[0].Index];
			if (!dgwAddonsList.CurrentCell.Displayed)
			{
				dgwAddonsList.FirstDisplayedCell = dgwAddonsList.CurrentCell;
			}
		}
		int num = 0;
		if (0 < (nint)current_addons.LongLength)
		{
			ADDON[] array;
			do
			{
				current_addons[num].id = global::RSGlobal.RSGlobal.UIntParseFast((string)dgwAddonsList[0, num].Value);
				float probability = (float)dgwAddonsList[2, num].Tag;
				array = current_addons;
				array[num].probability = probability;
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		GC.KeepAlive(this);
	}

	private void dgwAddonsList_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
	{
		if (e.Column.Index == 3)
		{
			UpdateGraphicalProbs(bResize: true);
		}
	}

	private void cmdSetEqualsProbs_Click(object sender, EventArgs e)
	{
		if (dgwAddonsList.RowCount < 1)
		{
			GC.KeepAlive(this);
			return;
		}
		decimal num = current_addons.Length;
		float num2 = (float)(1m / num);
		float num3 = 0f;
		dontchange = true;
		int num4 = (int)((nint)current_addons.LongLength - 1);
		if (num4 >= 0)
		{
			do
			{
				num3 = (float)((double)num3 + (double)num2);
				if (num4 == 0 && num3 != 1f)
				{
					num2 = (float)(1.0 - (double)num3 + (double)num2);
				}
				current_addons[num4].probability = num2;
				float probability = current_addons[num4].probability;
				int numAfterDecimal = 2;
				if ((double)probability < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string value = global::RSGlobal.RSGlobal.ToPercent(probability, numAfterDecimal);
				dgwAddonsList[2, num4].Value = value;
				num4--;
			}
			while (num4 >= 0);
		}
		dontchange = false;
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
	}

	private void dgwAddonsList_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
	{
	}

	[HandleProcessCorruptedStateExceptions]
	protected override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				method_0();
				return;
			}
			finally
			{
				base.Dispose(true);
			}
		}
		base.Dispose(false);
	}
}
