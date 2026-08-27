using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class AddonsWindow : Form
{
	private bool norefresh;

	private eListCollection eLC;

	private CommonStorage CStorage;

	private PARTINFO[] PartsBuffer;

	private PARTINFO currentpart;

	private int partindex;

	private int addonindex;

	private List<AddonsParts> RefineAddons;

	private List<AddonsParts> EquipAddons;

	private AddonsParts Abilities;

	private AddonsParts OtherAddons;

	private List<int> Matches = new List<int>();

	private int l;

	private List<AddonsParts> filteredAddons;

	private HashSet<int> FilteredIdsHashes;

	public int addons_l;

	private Button cmdcancel;

	private Button cmdFind;

	private TextBox txtFind;

	private ToolTip toolTip1;

	private ListBox parts;

	private Label label1;

	private Button cmdok;

	private NumericUpDown id;

	private ListView addons;

	private ColumnHeader clmID;

	private ColumnHeader clmAddon;

	private IContainer components;

	public AddonsWindow(int currentlist, string currentid, string typeofaddon, eListCollection ref_eLC, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			CStorage = ref_CStorage;
			eLC = ref_eLC;
			l = currentlist;
			bool flag = false;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			string text = TextStorage.TEXTS._GetText(418, 0, null);
			clmAddon.Text = text;
			partindex = 0;
			addonindex = 0;
			eListCollection eListCollection2 = eLC;
			int num = eListCollection2.addons_l;
			PartsBuffer = new PARTINFO[1];
			if (CommonStorage.Params.UseAddonsFilter)
			{
				int num2 = l;
				if (num2 > 0)
				{
					AddonsCollection addonsCollection = eListCollection2.Addons;
					if (addonsCollection != null)
					{
						Dictionary<int, List<AddonsParts>> fEquipAddons = addonsCollection.fEquipAddons;
						if (fEquipAddons != null && fEquipAddons.TryGetValue(num2, out filteredAddons))
						{
							FilteredIdsHashes = new HashSet<int>();
							List<AddonsParts>.Enumerator enumerator = filteredAddons.GetEnumerator();
							if (enumerator.MoveNext())
							{
								do
								{
									AddonsParts current = enumerator.Current;
									FilteredIdsHashes.UnionWith(current.IdsHashes);
								}
								while (enumerator.MoveNext());
							}
						}
					}
				}
			}
			eListCollection eListCollection3 = eLC;
			if (eListCollection3.Game == GAMES.PW)
			{
				OtherAddons = eListCollection3.Addons.OtherAddons;
				if (eListCollection3.Params.UseAddonsFilter && eListCollection3.Addons.fEquipAddons.ContainsKey(currentlist))
				{
					EquipAddons = eLC.Addons.fEquipAddons[currentlist];
				}
				else
				{
					EquipAddons = eLC.Addons.EquipAddons;
				}
				if (currentlist == 3 || currentlist == 6 || currentlist == 9)
				{
					if (eLC.Addons.fRefineAddons.ContainsKey(currentlist))
					{
						RefineAddons = eLC.Addons.fRefineAddons[currentlist];
					}
					else
					{
						RefineAddons = null;
					}
				}
				Abilities = eLC.Addons.Abilities;
				if (typeofaddon == "refine")
				{
					if (RefineAddons == null)
					{
						MessageBox.Show("The base of sharpeners is not found!");
						GC.KeepAlive(this);
						return;
					}
					string text2 = TextStorage.TEXTS._GetText(417, 0, null);
					Text = text2;
					int num3 = RefineAddons.Count + 1;
					PartsBuffer = new PARTINFO[num3];
					int num4 = 0;
					if (0 < RefineAddons.Count)
					{
						do
						{
							string caption = RefineAddons[num4].Caption;
							parts.Items.Add(caption);
							PartsBuffer[num4] = new PARTINFO();
							PartsBuffer[num4].index = num4;
							PartsBuffer[num4].type = PARTTYPE.RefineAddon;
							int num5 = 0;
							if (0 < (nint)RefineAddons[num4].IDs.LongLength)
							{
								while (!(currentid == "0") && !flag)
								{
									if (!(RefineAddons[num4].IDs[num5] == currentid))
									{
										num5++;
										if (num5 >= (nint)RefineAddons[num4].IDs.LongLength)
										{
											break;
										}
										continue;
									}
									partindex = num4;
									addonindex = num5;
									flag = true;
									break;
								}
							}
							num4++;
						}
						while (num4 < RefineAddons.Count);
					}
				}
				else if (typeofaddon == "equipaddon")
				{
					List<AddonsParts> equipAddons = EquipAddons;
					if (equipAddons == null)
					{
						MessageBox.Show("Addons base not found!");
						GC.KeepAlive(this);
						return;
					}
					int num6 = equipAddons.Count + 1;
					PartsBuffer = new PARTINFO[num6];
					int num7 = 0;
					if (0 < EquipAddons.Count)
					{
						do
						{
							string caption2 = EquipAddons[num7].Caption;
							parts.Items.Add(caption2);
							PartsBuffer[num7] = new PARTINFO();
							PartsBuffer[num7].index = num7;
							PartsBuffer[num7].type = PARTTYPE.EquipAddon;
							int num8 = 0;
							if (0 < (nint)EquipAddons[num7].IDs.LongLength)
							{
								while (!(currentid == "0") && !flag)
								{
									if (!(EquipAddons[num7].IDs[num8] == currentid))
									{
										num8++;
										if (num8 >= (nint)EquipAddons[num7].IDs.LongLength)
										{
											break;
										}
										continue;
									}
									partindex = num7;
									addonindex = num8;
									flag = true;
									break;
								}
							}
							num7++;
						}
						while (num7 < EquipAddons.Count);
					}
					if (Abilities != null)
					{
						Array.Resize(ref PartsBuffer, (int)((nint)PartsBuffer.LongLength + 1));
						string caption3 = Abilities.Caption;
						parts.Items.Add(caption3);
						PARTINFO[] partsBuffer = PartsBuffer;
						int num9 = (int)((nint)partsBuffer.LongLength - 2);
						partsBuffer[num9] = new PARTINFO();
						PARTINFO[] partsBuffer2 = PartsBuffer;
						partsBuffer2[(nint)partsBuffer2.LongLength - 2].type = PARTTYPE.Ability;
						if (flag)
						{
							return;
						}
						int num10 = 0;
						if (0 < (nint)Abilities.IDs.LongLength)
						{
							while (!(currentid == "0"))
							{
								if (!(Abilities.IDs[num10] == currentid))
								{
									num10++;
									if (num10 >= (nint)Abilities.IDs.LongLength)
									{
										break;
									}
									continue;
								}
								partindex = parts.Items.Count - 1;
								addonindex = num10;
								flag = true;
								break;
							}
						}
					}
				}
			}
			if (!(typeofaddon != "refine"))
			{
				return;
			}
			eList eList2 = eLC.Lists[num];
			string item = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
			parts.Items.Add(item);
			PARTINFO[] partsBuffer3 = PartsBuffer;
			int num11 = (int)((nint)partsBuffer3.LongLength - 1);
			partsBuffer3[num11] = new PARTINFO(PARTTYPE.ItemID, 0);
			if (flag)
			{
				return;
			}
			int num12 = global::RSGlobal.RSGlobal.UIntParseFast(currentid);
			int num13 = 0;
			eList eList3 = eLC.Lists[num];
			if (0 >= eList3.ItemCount)
			{
				return;
			}
			while (true)
			{
				if (num12 > 0)
				{
					if (eLC.getid(num, num13) == num12)
					{
						break;
					}
					num13++;
					eList eList4 = eLC.Lists[num];
					if (num13 >= eList4.ItemCount)
					{
						return;
					}
					continue;
				}
				return;
			}
			partindex = parts.Items.Count - 1;
			addonindex = num13;
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private static Image GetImage(System.ComponentModel.ComponentResourceManager resources, string name)
	{
		object obj = null;
		try
		{
			obj = resources.GetObject(name);
		}
		catch (NotSupportedException)
		{
			try
			{
				using Stream stream = resources.GetStream(name);
				if (stream == null)
				{
					return null;
				}
				try
				{
					using Image imageFromStream = Image.FromStream(stream);
					return (Image)imageFromStream.Clone();
				}
				catch (ArgumentException)
				{
					stream.Position = 0L;
					using Icon iconFromStream = new Icon(stream);
					using Bitmap bitmap = iconFromStream.ToBitmap();
					return (Image)bitmap.Clone();
				}
			}
			catch
			{
				return null;
			}
		}
		if (obj is Image image)
		{
			return image;
		}
		if (obj is Icon icon)
		{
			using Bitmap bitmap2 = icon.ToBitmap();
			return (Image)bitmap2.Clone();
		}
		if (obj is byte[] buffer)
		{
			using MemoryStream memoryStream = new MemoryStream(buffer);
			try
			{
				using Image image2 = Image.FromStream(memoryStream);
				return (Image)image2.Clone();
			}
			catch (ArgumentException)
			{
				memoryStream.Position = 0L;
				using Icon icon2 = new Icon(memoryStream);
				using Bitmap bitmap3 = icon2.ToBitmap();
				return (Image)bitmap3.Clone();
			}
		}
		return null;
	}

	private static Icon GetIcon(System.ComponentModel.ComponentResourceManager resources, string name)
	{
		object obj = null;
		try
		{
			obj = resources.GetObject(name);
		}
		catch (NotSupportedException)
		{
			try
			{
				using Stream stream = resources.GetStream(name);
				if (stream == null)
				{
					return null;
				}
				using Icon iconFromStream = new Icon(stream);
				return (Icon)iconFromStream.Clone();
			}
			catch
			{
				return null;
			}
		}
		if (obj is Icon icon)
		{
			return icon;
		}
		if (obj is byte[] buffer)
		{
			using MemoryStream memoryStream = new MemoryStream(buffer);
			using Icon icon2 = new Icon(memoryStream);
			return (Icon)icon2.Clone();
		}
		return null;
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddonsWindow));
		System.Windows.Forms.ListViewGroup listViewGroup = new System.Windows.Forms.ListViewGroup("For weapons", System.Windows.Forms.HorizontalAlignment.Left);
		System.Windows.Forms.ListViewGroup listViewGroup2 = new System.Windows.Forms.ListViewGroup("For armor", System.Windows.Forms.HorizontalAlignment.Left);
		System.Windows.Forms.ListViewGroup listViewGroup3 = new System.Windows.Forms.ListViewGroup("For ornaments", System.Windows.Forms.HorizontalAlignment.Left);
		System.Windows.Forms.ListViewGroup listViewGroup4 = new System.Windows.Forms.ListViewGroup("For treaties", System.Windows.Forms.HorizontalAlignment.Left);
		System.Windows.Forms.ListViewGroup listViewGroup5 = new System.Windows.Forms.ListViewGroup("Other (not recommended)", System.Windows.Forms.HorizontalAlignment.Left);
		this.parts = new System.Windows.Forms.ListBox();
		this.label1 = new System.Windows.Forms.Label();
		this.cmdok = new System.Windows.Forms.Button();
		this.id = new System.Windows.Forms.NumericUpDown();
		this.addons = new System.Windows.Forms.ListView();
		this.clmAddon = new System.Windows.Forms.ColumnHeader();
		this.clmID = new System.Windows.Forms.ColumnHeader();
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdFind = new System.Windows.Forms.Button();
		this.txtFind = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.id).BeginInit();
		base.SuspendLayout();
		this.parts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.parts.BackColor = backColor;
		this.parts.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color gold = System.Drawing.Color.Gold;
		this.parts.ForeColor = gold;
		this.parts.FormattingEnabled = true;
		this.parts.IntegralHeight = false;
		this.parts.ItemHeight = 20;
		System.Drawing.Point location = new System.Drawing.Point(3, 4);
		this.parts.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.parts.Margin = margin;
		this.parts.Name = "parts";
		System.Drawing.Size size = new System.Drawing.Size(276, 531);
		this.parts.Size = size;
		this.parts.TabIndex = 3;
		this.parts.SelectedIndexChanged += new System.EventHandler(parts_SelectedIndexChanged);
		this.parts.MouseMove += new System.Windows.Forms.MouseEventHandler(parts_MouseMove);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location2 = new System.Drawing.Point(-282, 490);
		this.label1.Location = location2;
		this.label1.Name = "label1";
		System.Drawing.Size size2 = new System.Drawing.Size(189, 20);
		this.label1.Size = size2;
		this.label1.TabIndex = 2;
		this.label1.Text = "Select or enter ID:";
		this.label1.Visible = false;
		this.cmdok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = GetImage(resources, "cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location3 = new System.Drawing.Point(3, 539);
		this.cmdok.Location = location3;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size3 = new System.Drawing.Size(421, 41);
		this.cmdok.Size = size3;
		this.cmdok.TabIndex = 1;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Select [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.id.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location4 = new System.Drawing.Point(-88, 491);
		this.id.Location = location4;
		decimal maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		this.id.Maximum = maximum;
		this.id.Name = "id";
		System.Drawing.Size size4 = new System.Drawing.Size(100, 25);
		this.id.Size = size4;
		this.id.TabIndex = 5;
		this.id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value = new decimal(new int[4] { 123, 0, 0, 0 });
		this.id.Value = value;
		this.id.Visible = false;
		this.addons.AllowColumnReorder = true;
		this.addons.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.addons.BackColor = backColor2;
		this.addons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.ColumnHeader[] values = new System.Windows.Forms.ColumnHeader[2] { this.clmAddon, this.clmID };
		this.addons.Columns.AddRange(values);
		this.addons.Cursor = System.Windows.Forms.Cursors.Default;
		this.addons.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(114, 114, 240);
		this.addons.ForeColor = foreColor;
		this.addons.FullRowSelect = true;
		listViewGroup.Header = "For weapons";
		listViewGroup.Name = "grWeapons";
		listViewGroup2.Header = "For armor";
		listViewGroup2.Name = "grArmors";
		listViewGroup3.Header = "For ornaments";
		listViewGroup3.Name = "grOrnaments";
		listViewGroup4.Header = "For treaties";
		listViewGroup4.Name = "grHeavenBooks";
		listViewGroup5.Header = "Other (not recommended)";
		listViewGroup5.Name = "grOther";
		System.Windows.Forms.ListViewGroup[] groups = new System.Windows.Forms.ListViewGroup[5] { listViewGroup, listViewGroup2, listViewGroup3, listViewGroup4, listViewGroup5 };
		this.addons.Groups.AddRange(groups);
		this.addons.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.addons.HideSelection = false;
		this.addons.LabelWrap = false;
		System.Drawing.Point location5 = new System.Drawing.Point(285, 32);
		this.addons.Location = location5;
		this.addons.MultiSelect = false;
		this.addons.Name = "addons";
		this.addons.ShowItemToolTips = true;
		System.Drawing.Size size5 = new System.Drawing.Size(577, 503);
		this.addons.Size = size5;
		this.addons.TabIndex = 0;
		this.addons.Tag = "-1";
		this.toolTip1.SetToolTip(this.addons, "Click 2 times to select");
		this.addons.UseCompatibleStateImageBehavior = false;
		this.addons.View = System.Windows.Forms.View.Details;
		this.addons.VirtualMode = true;
		this.addons.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(items_RetrieveVirtualItem);
		this.addons.DoubleClick += new System.EventHandler(items_DoubleClick);
		this.addons.Enter += new System.EventHandler(Addons_Enter);
		this.addons.MouseMove += new System.Windows.Forms.MouseEventHandler(addons_MouseMove);
		this.clmAddon.Text = "Bonus";
		this.clmAddon.Width = 493;
		this.clmID.Text = "ID";
		this.clmID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmID.Width = 57;
		this.toolTip1.AutomaticDelay = 1500;
		this.toolTip1.AutoPopDelay = 1500;
		this.toolTip1.InitialDelay = 1500;
		this.toolTip1.ReshowDelay = 1000;
		this.cmdcancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = GetImage(resources, "cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location6 = new System.Drawing.Point(430, 539);
		this.cmdcancel.Location = location6;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size6 = new System.Drawing.Size(432, 41);
		this.cmdcancel.Size = size6;
		this.cmdcancel.TabIndex = 6;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [ESC]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdFind.Image = GetImage(resources, "cmdFind.Image");
		System.Drawing.Point location7 = new System.Drawing.Point(832, 4);
		this.cmdFind.Location = location7;
		this.cmdFind.Name = "cmdFind";
		System.Drawing.Size size7 = new System.Drawing.Size(30, 23);
		this.cmdFind.Size = size7;
		this.cmdFind.TabIndex = 14;
		this.cmdFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdFind.UseVisualStyleBackColor = true;
		this.cmdFind.Click += new System.EventHandler(CmdFind_Click);
		this.txtFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white = System.Drawing.Color.White;
		this.txtFind.BackColor = white;
		System.Drawing.Point location8 = new System.Drawing.Point(285, 4);
		this.txtFind.Location = location8;
		this.txtFind.Name = "txtFind";
		System.Drawing.Size size8 = new System.Drawing.Size(541, 22);
		this.txtFind.Size = size8;
		this.txtFind.TabIndex = 13;
		this.txtFind.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFind.TextChanged += new System.EventHandler(TxtFind_TextChanged);
		this.txtFind.Enter += new System.EventHandler(TxtFind_Enter);
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor3;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(865, 584);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value2 = this.cmdFind;
		base.Controls.Add(value2);
		System.Windows.Forms.TextBox value3 = this.txtFind;
		base.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdok;
		base.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdcancel;
		base.Controls.Add(value5);
		System.Windows.Forms.ListView value6 = this.addons;
		base.Controls.Add(value6);
		System.Windows.Forms.NumericUpDown value7 = this.id;
		base.Controls.Add(value7);
		System.Windows.Forms.Label value8 = this.label1;
		base.Controls.Add(value8);
		System.Windows.Forms.ListBox value9 = this.parts;
		base.Controls.Add(value9);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = GetIcon(resources, "$Icon");
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin2;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "AddonsWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Choose addon... [Esc ¡ª Cancel]";
		base.Load += new System.EventHandler(AddonsWindow_Load);
		base.Shown += new System.EventHandler(AddonsWindow_Shown);
		((System.ComponentModel.ISupportInitialize)this.id).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		doselect();
	}

	private void parts_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!norefresh)
		{
			PARTINFO pARTINFO = (currentpart = PartsBuffer[parts.SelectedIndex]);
			int num = 0;
			switch (pARTINFO.type)
			{
			case PARTTYPE.RefineAddon:
				num = RefineAddons[pARTINFO.index].IDs.Length;
				break;
			case PARTTYPE.EquipAddon:
				num = EquipAddons[pARTINFO.index].IDs.Length;
				break;
			case PARTTYPE.Ability:
				num = Abilities.IDs.Length;
				break;
			case PARTTYPE.ItemID:
				num = eLC.Lists[addons_l].ItemCount;
				break;
			}
			if (addons.VirtualListSize != num)
			{
				addons.VirtualListSize = num;
			}
			else
			{
				addons.Refresh();
			}
			if (addons.VirtualListSize > 0)
			{
				addons.Items[0].EnsureVisible();
			}
			GC.KeepAlive(this);
		}
	}

	private void items_DoubleClick(object sender, EventArgs e)
	{
		doselect();
	}

	private void doselect()
	{
		if (addons.SelectedIndices.Count > 0)
		{
			int num = addons.SelectedIndices[0];
			string sData = null;
			PARTINFO pARTINFO = currentpart;
			switch (pARTINFO.type)
			{
			case PARTTYPE.RefineAddon:
				sData = RefineAddons[pARTINFO.index].IDs[num];
				break;
			case PARTTYPE.EquipAddon:
				sData = EquipAddons[pARTINFO.index].IDs[num];
				break;
			case PARTTYPE.Ability:
				sData = Abilities.IDs[num];
				break;
			case PARTTYPE.ItemID:
				sData = eLC.GetItemID(addons_l, num);
				break;
			case PARTTYPE.ItemIndex:
			{
				int e = Matches[num];
				sData = eLC.GetItemID(addons_l, e);
				break;
			}
			}
			base.DialogResult = DialogResult.OK;
			CommonStorage.sData = sData;
		}
		base.Visible = false;
	}

	private void AddonsWindow_Load(object sender, EventArgs e)
	{
		if (parts.Items.Count == 0)
		{
			Close();
		}
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void items_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int itemIndex = e.ItemIndex;
		string value = null;
		PARTINFO pARTINFO = currentpart;
		switch (pARTINFO.type)
		{
		case PARTTYPE.RefineAddon:
			value = RefineAddons[pARTINFO.index].IDs[itemIndex];
			break;
		case PARTTYPE.EquipAddon:
			value = EquipAddons[pARTINFO.index].IDs[itemIndex];
			break;
		case PARTTYPE.Ability:
			value = Abilities.IDs[itemIndex];
			break;
		case PARTTYPE.ItemID:
			value = eLC.GetItemID(addons_l, itemIndex);
			break;
		case PARTTYPE.ItemIndex:
		{
			int e2 = Matches[itemIndex];
			value = eLC.GetItemID(addons_l, e2);
			break;
		}
		}
		int num = global::RSGlobal.RSGlobal.UIntParseFast(value);
		int listIndex = addons_l;
		eListCollection eListCollection2 = eLC;
		ITEMPOS pos = null;
		int num2 = eListCollection2.FindItemIndexByID(listIndex, num);
		if (num2 > -1)
		{
			pos = new ITEMPOS(listIndex, num2);
		}
		string parsedItemName = eLC.GetParsedItemName(pos);
		ListViewItem listViewItem = new ListViewItem();
		listViewItem.UseItemStyleForSubItems = false;
		listViewItem.SubItems[0].Text = parsedItemName;
		listViewItem.SubItems.Add(value);
		Color silver = Color.Silver;
		listViewItem.SubItems[1].ForeColor = silver;
		AddonsCollection addonsCollection = eLC.Addons;
		if (addonsCollection != null && addonsCollection.IsAbility(value))
		{
			listViewItem.SubItems[0].ForeColor = SpecialColors.AddonSkillColorPW;
		}
		e.Item = listViewItem;
		GC.KeepAlive(this);
	}

	private void selectaddon(int index)
	{
		addons.Items[index].Selected = true;
		addons.Items[index].Focused = true;
		addons.Items[index].EnsureVisible();
		GC.KeepAlive(this);
	}

	private void AddonsWindow_Shown(object sender, EventArgs e)
	{
		parts.SelectedIndex = partindex;
		selectaddon(addonindex);
		txtFind.Focus();
		GC.KeepAlive(this);
	}

	private void parts_MouseMove(object sender, MouseEventArgs e)
	{
	}

	private void addons_MouseMove(object sender, MouseEventArgs e)
	{
		if (parts.Focused)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		GC.KeepAlive(this);
	}

	private void TxtFind_TextChanged(object sender, EventArgs e)
	{
		CmdFind_Click(null, null);
	}

	private void CmdFind_Click(object sender, EventArgs e)
	{
		if (norefresh || RAE.RSGlobal.antirecurse_cmdFind_Click)
		{
			return;
		}
		try
		{
			RAE.RSGlobal.antirecurse_cmdFind_Click = true;
			Matches.Clear();
			string value = txtFind.Text;
			if (string.IsNullOrWhiteSpace(value))
			{
				parts.SelectedIndex = 0;
				Color white = Color.White;
				txtFind.BackColor = white;
				return;
			}
			norefresh = true;
			parts.SelectedIndex = -1;
			norefresh = false;
			int num = 0;
			while (true)
			{
				int num2 = addons_l;
				eList eList2 = eLC.Lists[num2];
				if (num >= eList2.ItemCount)
				{
					break;
				}
				int item = eLC.getid(addons_l, num);
				int num3 = addons_l;
				string parsedItemName = eLC.GetParsedItemName(num3, num, bRealAddonName: true);
				if (RAE.RSGlobal.ContainsIgnoreCase(parsedItemName, value))
				{
					HashSet<int> filteredIdsHashes = FilteredIdsHashes;
					if (filteredIdsHashes == null || filteredIdsHashes.Contains(item))
					{
						Matches.Add(num);
					}
				}
				num++;
			}
			currentpart = new PARTINFO(PARTTYPE.ItemIndex, 0);
			int count = Matches.Count;
			if (addons.VirtualListSize != count)
			{
				addons.VirtualListSize = count;
			}
			else
			{
				addons.Refresh();
			}
			if (addons.VirtualListSize > 0)
			{
				addons.Items[0].EnsureVisible();
			}
			Color backColor = ((Matches.Count <= 0) ? Color.FromArgb(255, 100, 100) : Color.FromArgb(220, 255, 255));
			txtFind.BackColor = backColor;
		}
		catch (Exception e2)
		{
			RAE.RSGlobal.ShowHandledException(e2);
		}
		finally
		{
			RAE.RSGlobal.antirecurse_cmdFind_Click = false;
		}
		GC.KeepAlive(this);
	}

	private void TxtFind_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdFind;
	}

	private void Addons_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdok;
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
