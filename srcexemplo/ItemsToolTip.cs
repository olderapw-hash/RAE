using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using mshtml;
using RAE;
using RSGlobal;
using UdE;
using WinApi;

public class ItemsToolTip : Form
{
	public static CommonStorage CStorage;

	public static double CustomLineHeight = -1.0;

	public static double CustomWordsMultiplier = -1.0;

	public static double DefaultLineHeight;

	public static eListCollection eLC;

	public static Form ElementsWindow;

	public static Graphics gfxMeasurer;

	public static WindowProc PrevWindowProc;

	public bool bCancel = false;

	public bool bDisableSmooth = false;

	public bool bHiding = false;

	public bool bShowing = false;

	public bool bSmoothShow = true;

	public Point CustomLocation;

	public TOOLTIP_TYPE HintType;

	public Point InitialCursorPosition;

	public bool IsCleanHtml = false;

	public bool IsItemOrTaskToolTip = false;

	public bool IsOnlyImage = false;

	public ItemsToolTip ItemsToolTip1;

	public string LastText;

	public Control OwnerControl;

	public IntPtr OwnerControlHandle = IntPtr.Zero;

	public ItemType Prev_item_type;

	public IntPtr PrevControlHandle;

	public int ShiftToLeft = 0;

	public int ShowedItemID;

	public ITEMPOS ShowedItemPos;

	private IContainer components;

	private Label lblDisable;

	private Label lblPin;

	private PictureBox picExit;

	private PictureBox picExit_mousemove;

	private PictureBox picExit_normal;

	private PictureBox pictureBox1;

	private PictureBox pictureBox2;

	private PictureBox pictureBox3;

	private PictureBox pictureBox4;

	private PictureBox pictureBox5;

	private PictureBox pictureBox6;

	private PictureBox pictureBox7;

	private PictureBox pictureBox8;

	private Timer tmrHideMe;

	private Timer tmrWindowsChecker;

	private Timer tmrWindowValidation;

	private TextBox txtCSS;

	private WebBrowser wb;

	protected override bool ShowWithoutActivation
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return HintType != TOOLTIP_TYPE.PinnedWindow;
		}
	}

	public ItemsToolTip(TOOLTIP_TYPE HintType)
	{
		try
		{
			bDisableSmooth = true;
			this.HintType = HintType;
			if (HintType == TOOLTIP_TYPE.Pinned)
			{
				bDisableSmooth = true;
			}
			InitializeComponent();
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	public void AnullItem()
	{
		ShowedItemPos = null;
		ShowedItemID = 0;
		LastText = null;
	}

	public void ClonePinnedWindow()
	{
		ItemsToolTip itemsToolTip = new ItemsToolTip(TOOLTIP_TYPE.PinnedWindow);
		itemsToolTip.Text = Text;
		Size size = (itemsToolTip.ClientSize = base.ClientSize);
		Size size2 = size;
		_ = Cursor;
		Point position = Cursor.Position;
		int num = size2.Width / 2;
		int left = position.X - num;
		_ = Cursor;
		Point position2 = Cursor.Position;
		int num2 = SystemInformation.ToolWindowCaptionHeight / 2;
		int top = position2.Y - num2;
		itemsToolTip.Left = left;
		itemsToolTip.Top = top;
		string innerHtml = wb.Document.Body.InnerHtml;
		Size size3 = wb.Size;
		itemsToolTip.wb.Size = size3;
		itemsToolTip.CreatePinnedWindow(OwnerControlHandle, innerHtml, ShowedItemPos);
		GC.KeepAlive(this);
	}

	public void CreatePinnedWindow(IntPtr ControlHandle, string HtmlText, ITEMPOS ItemPos)
	{
		tmrHideMe.Enabled = false;
		tmrWindowValidation.Enabled = false;
		OwnerControlHandle = ControlHandle;
		Application.DoEvents();
		string text = null;
		if (ItemPos != null)
		{
			string text2 = eLC.GenerateHTMLPreview(ItemPos, IsShopPrice: false, IsCleanHtml: false, bUnlimited: true);
			if (text2.Length > HtmlText.Length)
			{
				text = text2;
			}
		}
		if (text == null)
		{
			text = HtmlText;
		}
		text = Regex.Replace(text, "<WATEMARK_TEXT>.*</WATEMARK_TEXT>", "Rody's Angelica Editor");
		if (ItemPos != null)
		{
			int num = global::RSGlobal.RSGlobal.CountWords(text, "<br");
			string search = "<br";
			int num2 = num - global::RSGlobal.RSGlobal.CountWords(HtmlText.ToLowerInvariant(), search);
			if (num2 > 0)
			{
				if (num < 50)
				{
					SetTextAndAutoSize(text);
				}
				else
				{
					wb.Document.Body.InnerHtml = text;
					Application.DoEvents();
					base.Width += 50;
					int num3 = wb.Height + (int)(DefaultLineHeight * (double)num2) + 50;
					wb.Height = num3;
					if (num > 200)
					{
						int num4 = wb.Height + 500;
						wb.Height = num4;
					}
					base.HorizontalScroll.Enabled = false;
					base.HorizontalScroll.Maximum = 0;
					AutoScroll = false;
					base.VerticalScroll.Visible = false;
					AutoScroll = true;
					SubscribeLinkEvents();
				}
			}
			else
			{
				SetHtml(text);
			}
		}
		else
		{
			SetHtml(text);
		}
		Application.DoEvents();
		IntPtr foregroundWindow = global::RSGlobal.RSGlobal.GetForegroundWindow();
		IntPtr handle = ElementsWindow.Handle;
		if (foregroundWindow == handle)
		{
			Show();
		}
		else
		{
			global::RSGlobal.RSGlobal.ShowWindow(this);
			RAE.RSGlobal.SetWindowLongA(base.Handle, -8, foregroundWindow);
			global::RSGlobal.RSGlobal.SetWindowPos(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 67u);
		}
		wb.IsWebBrowserContextMenuEnabled = true;
		GC.KeepAlive(this);
	}

	public void DisableHotKeys([MarshalAs(UnmanagedType.U1)] bool HideButtons)
	{
		if (HideButtons)
		{
			lblPin.Visible = false;
			lblDisable.Visible = false;
		}
		global::RSGlobal.RSGlobal.UnregisterHotKey(base.Handle, HOTKEY_ID.Pin);
		global::RSGlobal.RSGlobal.UnregisterHotKey(base.Handle, HOTKEY_ID.F1);
		global::RSGlobal.RSGlobal.UnregisterHotKey(base.Handle, HOTKEY_ID.F2);
		GC.KeepAlive(this);
	}

	public void InitWindow()
	{
		if (HintType == TOOLTIP_TYPE.PinnedWindow)
		{
			pictureBox1.Visible = false;
			pictureBox2.Visible = false;
			pictureBox3.Visible = false;
			pictureBox4.Visible = false;
			pictureBox5.Visible = false;
			pictureBox6.Visible = false;
			pictureBox7.Visible = false;
			pictureBox8.Visible = false;
			base.FormBorderStyle = FormBorderStyle.SizableToolWindow;
			base.ShowInTaskbar = true;
		}
		if (HintType != TOOLTIP_TYPE.Fly)
		{
			(ItemsToolTip1 = new ItemsToolTip(TOOLTIP_TYPE.Fly)).bDisableSmooth = true;
		}
	}

	public void NormalShow(int ToolTipNewX, int ToolTipNewY)
	{
		base.Left = 5000;
		base.Top = 5000;
		RAE.RSGlobal.SetWindowPos(base.Handle, new IntPtr(1), 0, 0, 0, 0, 19u);
		Show();
		Application.DoEvents();
		base.Left = ToolTipNewX;
		base.Top = ToolTipNewY;
		Application.DoEvents();
		Show();
	}

	public void PinWindow()
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
		}
		else
		{
			lblPin.Visible = false;
			lblDisable.Visible = false;
			HintType = TOOLTIP_TYPE.PinnedWindow;
			wb.IsWebBrowserContextMenuEnabled = true;
			InitWindow();
		}
	}

	public void RestoreOpacity()
	{
	}

	public void SetHtml(string html)
	{
		wb.Document.Body.InnerHtml = html;
		SubscribeLinkEvents();
	}

	public void SetOwnerHandle(IntPtr Handle)
	{
		OwnerControlHandle = Handle;
	}

	public void SetTextAndAutoSize(string Text)
	{
		IsOnlyImage = Text.StartsWith("<strong style='font-family: Segoe UI, san-serif; background-color: #202020; font-size: 8pt; line-height: 150%;'><img");
		wb.Document.Body.InnerHtml = Text;
		if (wb.Document.Body.ScrollLeft > 0)
		{
			wb.Document.Body.ScrollLeft = 0;
		}
		if (wb.Document.Body.ScrollTop > 0)
		{
			wb.Document.Body.ScrollTop = 0;
		}
		bool flag = Text.Contains("<img id='main_imgsize_");
		int num = 0;
		int num2 = 0;
		if (flag)
		{
			MatchCollection matchCollection = Regex.Matches(Text, "id='main_imgsize_(\\d+)_(\\d+)'");
			num = global::RSGlobal.RSGlobal.UIntParseFast(matchCollection[0].Groups[1].Value);
			num2 = global::RSGlobal.RSGlobal.UIntParseFast(matchCollection[0].Groups[2].Value);
			flag = matchCollection.Count <= 1 && flag;
		}
		if (IsOnlyImage)
		{
			wb.Height = num2 + 20;
			Size clientSize = new Size(num + 6, num2 + 3);
			base.ClientSize = clientSize;
			lblPin.Visible = false;
			lblDisable.Visible = false;
		}
		else
		{
			Font font = Font;
			if (gfxMeasurer == null)
			{
				gfxMeasurer = wb.CreateGraphics();
				string text = "I";
				double defaultLineHeight = (double)gfxMeasurer.MeasureString(text, font).Height + 0.6;
				DefaultLineHeight = defaultLineHeight;
			}
			Text = Text.Replace("&nbsp;", " ");
			Text = Text.Replace("&thinsp;", " ");
			Text = Text.Replace("\ud83d\udd17", "00");
			bool flag2 = Text.Contains("font-style: italic");
			Text = Regex.Replace(Text, "<img id='imgsize_(\\d+)_(\\d+)'.*? src='data:image/png;base64,.*' />", "{{$1,$2}}");
			Text = Regex.Replace(Text, "<item_id>.*?</item_id>", "000000");
			Text = Regex.Replace(Text, "<icon_16>.*?</icon_16>", "~~");
			Text = Regex.Replace(Text, "<space/>", "00");
			Text = Regex.Replace(Text, "\n", "");
			Text = Regex.Replace(Text, "<br/>", "\n");
			Text = Regex.Replace(Text, "<.*?>", "");
			Text = Text.Trim();
			string[] array = Text.Split('\n');
			double num3 = 0.0;
			int num4 = array.Length;
			int num5 = num4 - 1;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			if (0 < num4)
			{
				do
				{
					ref string reference = ref array[num8];
					bool flag3;
					if (flag3 = global::RSGlobal.RSGlobal.IsChinese(reference))
					{
						reference = global::RSGlobal.RSGlobal.ReplaceChineseLongChars(reference = reference.Replace(" ", "   "));
					}
					int num9 = 0;
					Match match = Regex.Match(reference, "\\{\\{(\\d+),(\\d+)\\}\\}");
					if (match.Success)
					{
						num9 = global::RSGlobal.RSGlobal.UIntParseFast(match.Groups[1].Value);
						global::RSGlobal.RSGlobal.UIntParseFast(match.Groups[2].Value);
						reference = Regex.Replace(reference, "\\{\\{(\\d+),(\\d+)\\}\\}", "");
					}
					string text2 = "I";
					string text3 = reference;
					SizeF sizeF = gfxMeasurer.MeasureString(text3 + text2, font);
					num3 = (double)sizeF.Height + 0.56 + num3;
					if ((flag3 && reference.Contains("~~")) || global::RSGlobal.RSGlobal.IsTallCharsExist(reference))
					{
						num3 += 1.0;
					}
					if ((double)reference.Length > (double)num6 / 1.3 || (num8 == num5 && flag))
					{
						int num10 = (int)Math.Ceiling(sizeF.Width);
						if (flag2)
						{
							num10 = reference.Length / 2 + num10;
						}
						if (flag3)
						{
							num10 = (int)((double)num10 * 1.04);
						}
						if (num8 == 0)
						{
							int num11 = (((nint)array.LongLength > 1) ? lblPin.Width : 0);
							num10 = ((!CommonStorage.AParams.DisableAllHints) ? lblDisable.Width : 0) + num11 + num10;
						}
						if (num8 == num5 && flag)
						{
							num10 = num + num10 + 23;
						}
						else if (num9 > 0)
						{
							num10 = num9 + num10;
						}
						if (num10 > num7)
						{
							num7 = num10;
							num6 = reference.Length;
						}
					}
					num8++;
				}
				while (num8 < (nint)array.LongLength);
			}
			double num12 = 0.0;
			if (CustomWordsMultiplier != -1.0)
			{
				num12 = CustomWordsMultiplier;
			}
			int num13 = (flag2 ? 10 : 0);
			int num14 = (int)((double)num6 * num12) + num13 + num7;
			int num15 = (flag ? (num2 - 12) : 0) + (int)num3 + 5;
			if ((nint)array.LongLength == 1)
			{
				num15 = ((!flag) ? 22 : num15);
			}
			wb.Height = num15 + 10;
			if (num14 > SystemInformation.VirtualScreen.Width - 200)
			{
				num14 = SystemInformation.VirtualScreen.Width - 200;
			}
			if (num15 > SystemInformation.VirtualScreen.Height - 100)
			{
				num15 = SystemInformation.VirtualScreen.Height - 100;
			}
			Size clientSize2 = new Size(num14 + 7, num15);
			base.ClientSize = clientSize2;
			byte b = (byte)((HintType != TOOLTIP_TYPE.PinnedWindow && (nint)array.LongLength > 1) ? 1u : 0u);
			lblPin.Visible = b != 0;
			if (CommonStorage.AParams.DisableAllHints)
			{
				lblDisable.Visible = false;
			}
			else
			{
				byte b2 = (byte)((HintType == TOOLTIP_TYPE.Fly && IsItemOrTaskToolTip) ? 1u : 0u);
				lblDisable.Visible = b2 != 0;
			}
			byte b3 = (byte)((HintType != TOOLTIP_TYPE.Fly || (nint)array.LongLength > 1) ? 1u : 0u);
			base.Enabled = b3 != 0;
		}
		if (HintType != TOOLTIP_TYPE.Fly)
		{
			SubscribeLinkEvents();
		}
	}

	public void ShowImage(Control Owner, Bitmap image)
	{
		string text = "' />";
		string text2 = "' src='data:image/png;base64,";
		int num = image.Height + 1;
		string text3 = "_";
		string text4 = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("<img id='main_imgsize_" + image.Width, text3), num), text2), global::RSGlobal.RSGlobal.ImageToBase64(image)), text);
		ShowToolTip(Owner, text4);
	}

	public unsafe void ShowItemToolTip(IntPtr ControlHandle, ITEMPOS ip, string html, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bSmooth)
	{
		if (ip == null || CStorage.IsElementsBusy)
		{
			return;
		}
		bSmoothShow = bSmooth;
		OwnerControlHandle = ControlHandle;
		if (OwnerControlHandle != IntPtr.Zero)
		{
			tagPOINT point = default(tagPOINT);
			RAE.RSGlobal.GetCursorPos(&point);
			if (RAE.RSGlobal.WindowFromPoint(point) != OwnerControlHandle)
			{
				GC.KeepAlive(this);
				return;
			}
		}
		OwnerControlHandle = ControlHandle;
		tmrHideMe.Enabled = false;
		_ = Cursor;
		Point position = Cursor.Position;
		InitialCursorPosition = position;
		IsItemOrTaskToolTip = true;
		if (!RAE.RSGlobal.antirecurse_ShowTooltip_MouseEnter)
		{
			RAE.RSGlobal.antirecurse_ShowTooltip_MouseEnter = true;
			RestoreOpacity();
			LastText = null;
			if (!string.IsNullOrWhiteSpace(html))
			{
				SetTextAndAutoSize(html);
			}
			UpdatePos();
			string text = " ID: ";
			Text = string.Concat(eLC.GetParsedItemName(ip) + text, eLC.GetItemID(ip));
			ShowedItemPos = ip;
			eListCollection eListCollection2 = eLC;
			ShowedItemID = eListCollection2.getid(ip.l, ip.e);
			RAE.RSGlobal.antirecurse_ShowTooltip_MouseEnter = false;
			GC.KeepAlive(this);
		}
	}

	public void ShowItemToolTip(IntPtr ControlHandle, ITEMPOS ip, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bSmooth)
	{
		if (ip == null || CStorage.IsElementsBusy)
		{
			return;
		}
		if (eLC != null && eLC.Lists != null && eLC.IsItemExist(ip))
		{
			if (RAE.RSGlobal.antirecurse_ShowTooltip_MouseEnter)
			{
				return;
			}
			RAE.RSGlobal.antirecurse_ShowTooltip_MouseEnter = true;
			try
			{
				string html = null;
				ITEMPOS showedItemPos = ShowedItemPos;
				if (showedItemPos == null || !showedItemPos.Equals(ip))
				{
					html = eLC.GenerateHTMLPreview(ip, IsShopPrice, IsCleanHtml: false, bUnlimited: false);
				}
				ShowItemToolTip(ControlHandle, ip, html, IsShopPrice, bSmooth);
			}
			catch (Exception ex)
			{
				int num = eLC.getid(ip.l, ip.e);
				int e = ip.e;
				int l = ip.l;
				string format = "l: {0}, e: {1}, id: {2}";
				string key = "Item";
				ex.Data.Add(key, string.Format(format, l, e, num));
				ShowedItemPos = null;
				ShowedItemID = 0;
				IsItemOrTaskToolTip = false;
				MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			RAE.RSGlobal.antirecurse_ShowTooltip_MouseEnter = false;
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public void ShowItemToolTip(Control OwnerControl, ITEMPOS ip, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bSmooth)
	{
		IntPtr handle = OwnerControl.Handle;
		ShowItemToolTip(handle, ip, IsShopPrice, bSmooth);
		GC.KeepAlive(this);
	}

	public void ShowItemToolTip(ITEMPOS ip)
	{
		ShowItemToolTip(OwnerControlHandle, ip, IsCleanHtml, bSmooth: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ShowItemToolTip(int ItemID, ItemType item_type)
	{
		if (eLC == null)
		{
			return false;
		}
		ITEMPOS iTEMPOS = ShowedItemPos;
		if (item_type != Prev_item_type || ItemID != ShowedItemID || iTEMPOS == null)
		{
			eListCollection eListCollection2 = eLC;
			iTEMPOS = eListCollection2.FindItemPos(eListCollection2.GetLists(item_type), ItemID);
			if (iTEMPOS == null)
			{
				GC.KeepAlive(this);
				return false;
			}
		}
		ShowItemToolTip(OwnerControlHandle, iTEMPOS, IsCleanHtml, bSmooth: true);
		ShowedItemID = ItemID;
		ShowedItemPos = iTEMPOS;
		Prev_item_type = item_type;
		return true;
	}

	public unsafe void ShowToolTip(IntPtr ControlHandle, string Text, int TimeOut, double LineHeight, double WordsMultiplier)
	{
		if (string.IsNullOrWhiteSpace(Text))
		{
			GC.KeepAlive(this);
			return;
		}
		if (HintType == TOOLTIP_TYPE.Fly)
		{
			OwnerControlHandle = ControlHandle;
			if (OwnerControlHandle != IntPtr.Zero)
			{
				tagPOINT point = default(tagPOINT);
				RAE.RSGlobal.GetCursorPos(&point);
				if (RAE.RSGlobal.WindowFromPoint(point) != OwnerControlHandle)
				{
					GC.KeepAlive(this);
					return;
				}
			}
		}
		if (!RAE.RSGlobal.antirecurse_ShowTooltip)
		{
			RAE.RSGlobal.antirecurse_ShowTooltip = true;
			int num = ((!bDisableSmooth) ? 1 : 0);
			bSmoothShow = (byte)num != 0;
			RestoreOpacity();
			IsItemOrTaskToolTip = false;
			tmrHideMe.Enabled = false;
			_ = Cursor;
			Point position = Cursor.Position;
			InitialCursorPosition = position;
			if (!Text.Contains("<br") && (Text.Contains("\n") || Text.Contains("\r") || Text.Contains("^")))
			{
				Text = global::RSGlobal.RSGlobal.ToHTML(Text, bCutLine: false);
			}
			if (LastText != Text)
			{
				CustomLineHeight = LineHeight;
				CustomWordsMultiplier = WordsMultiplier;
				string text = "</strong>";
				SetTextAndAutoSize(string.Concat("<strong style='font-family: Segoe UI, san-serif; background-color: #202020; font-size: 8pt; line-height: 150%;'>" + Text, text));
				CustomLineHeight = -1.0;
				CustomWordsMultiplier = -1.0;
			}
			UpdatePos();
			if (TimeOut > 0)
			{
				tmrHideMe.Interval = TimeOut;
				tmrHideMe.Enabled = true;
			}
			ShowedItemPos = null;
			ShowedItemID = 0;
			LastText = Text;
			Text = (Text.Contains("<!-- title:") ? Regex.Match(Text, "<!-- title:'(.*)' -->").Groups[1].ToString() : ((base.Width >= 150) ? "Rody's Angelica Editor" : "RAE"));
			RAE.RSGlobal.antirecurse_ShowTooltip = false;
		}
	}

	public void ShowToolTip(IntPtr ControlHandle, string Text, double LineHeight, double WordsMultiplier)
	{
		ShowToolTip(ControlHandle, Text, 0, LineHeight, WordsMultiplier);
	}

	public void ShowToolTip(IntPtr ControlHandle, string Text)
	{
		ShowToolTip(ControlHandle, Text, 0, -1.0, -1.0);
	}

	public void ShowToolTip(IntPtr ControlHandle, string Text, int TimeOut)
	{
		ShowToolTip(ControlHandle, Text, TimeOut, -1.0, -1.0);
	}

	public void ShowToolTip(Control Owner, string text, int TimeOut)
	{
		IntPtr handle = Owner.Handle;
		ShowToolTip(handle, text, TimeOut, -1.0, -1.0);
		GC.KeepAlive(this);
	}

	public void ShowToolTip(Control Owner, int str_id, int TimeOut)
	{
		IntPtr handle = Owner.Handle;
		string text = TextStorage.TEXTS._GetText(str_id, 0, null);
		ShowToolTip(handle, text, TimeOut, -1.0, -1.0);
		GC.KeepAlive(this);
	}

	public void ShowToolTip(IntPtr ControlHandle, int str_id, int TimeOut)
	{
		string text = TextStorage.TEXTS._GetText(str_id, 0, null);
		ShowToolTip(ControlHandle, text, TimeOut, -1.0, -1.0);
		GC.KeepAlive(this);
	}

	public void ShowToolTip(IntPtr ControlHandle, int str_id)
	{
		string text = TextStorage.TEXTS._GetText(str_id, 0, null);
		ShowToolTip(ControlHandle, text, 0, -1.0, -1.0);
		GC.KeepAlive(this);
	}

	public void ShowToolTip(Control Owner, string text)
	{
		OwnerControl = Owner;
		IntPtr controlHandle = Owner?.Handle ?? OwnerControlHandle;
		ShowToolTip(controlHandle, text, 0, -1.0, -1.0);
	}

	public void ShowToolTip(string text)
	{
		ShowToolTip(OwnerControlHandle, text, 0, -1.0, -1.0);
	}

	public void SmoothHide()
	{
		if (bDisableSmooth)
		{
			Hide();
		}
		else
		{
			if (bHiding)
			{
				return;
			}
			bHiding = true;
			bShowing = false;
			double num = 0.85;
			while (true)
			{
				base.Opacity = num;
				global::RSGlobal.RSGlobal.Sleep(20u);
				Application.DoEvents();
				if (!bShowing && bHiding)
				{
					num -= 0.05;
					if (num < 0.05)
					{
						Hide();
						tmrHideMe.Enabled = false;
						bHiding = false;
						bShowing = false;
						break;
					}
					continue;
				}
				break;
			}
		}
	}

	public void SmoothShow()
	{
		if (bShowing || base.Visible)
		{
			return;
		}
		if (bDisableSmooth)
		{
			Show();
			return;
		}
		bShowing = true;
		bHiding = false;
		base.Opacity = 0.05;
		Show();
		double num = 0.15;
		do
		{
			base.Opacity = num;
			global::RSGlobal.RSGlobal.Sleep(20u);
			Application.DoEvents();
			if (bHiding || !bShowing)
			{
				return;
			}
			num += 0.1;
		}
		while (!(num >= 0.95));
		bHiding = false;
		bShowing = false;
		tmrWindowValidation_Tick(null, null);
		if (base.Visible)
		{
			UpdatePos();
		}
	}

	public void SubscribeLinkEvents()
	{
		int num = 0;
		if (0 < wb.Document.Links.Count)
		{
			do
			{
				wb.Document.Links[num].Click += LinkClick;
				wb.Document.Links[num].MouseMove += LinkMouseMove;
				wb.Document.Links[num].MouseLeave += LinkMouseLeave;
				num++;
			}
			while (num < wb.Document.Links.Count);
		}
		GC.KeepAlive(this);
	}

	public void UpdatePos()
	{
		_ = Cursor;
		int num = Cursor.Position.X + 20;
		_ = Cursor;
		int num2 = Cursor.Position.Y + 15;
		if (CustomLocation.X > 0)
		{
			num = CustomLocation.X;
			num2 = CustomLocation.Y;
		}
		bool flag = false;
		Rectangle virtualScreen = SystemInformation.VirtualScreen;
		if (num + base.Width > virtualScreen.Width)
		{
			num = SystemInformation.VirtualScreen.Width - base.Width;
			flag = true;
		}
		Rectangle virtualScreen2 = SystemInformation.VirtualScreen;
		if (num2 + base.Height > virtualScreen2.Height)
		{
			num2 = SystemInformation.VirtualScreen.Height - base.Height;
		}
		else if (!flag)
		{
			goto IL_0159;
		}
		_ = Cursor;
		if (Cursor.Position.X >= num)
		{
			_ = Cursor;
			if (Cursor.Position.Y >= num2)
			{
				_ = Cursor;
				num = Cursor.Position.X + 20;
				_ = Cursor;
				num2 = Cursor.Position.Y + 15;
			}
		}
		goto IL_0159;
		IL_0159:
		int shiftToLeft = ShiftToLeft;
		if (shiftToLeft > 0)
		{
			num -= shiftToLeft;
		}
		if (num != base.Left || num2 != base.Top)
		{
			base.Left = num;
			base.Top = num2;
		}
		if (!base.Visible)
		{
			if (!bDisableSmooth && bSmoothShow)
			{
				base.Opacity = 0.0;
				base.Left = num;
				base.Top = num2;
				SmoothShow();
			}
			else
			{
				NormalShow(num, num2);
			}
			RAE.RSGlobal.SetWindowPos(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 19u);
		}
		GC.KeepAlive(this);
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

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 786 && base.Visible)
		{
			if (RAE.RSGlobal.antirecurse_wndProc)
			{
				return;
			}
			RAE.RSGlobal.antirecurse_wndProc = true;
			switch (m.WParam.ToInt32())
			{
			case 1:
				if (ShowedItemPos != null)
				{
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_LIST, ShowedItemPos.l, 0);
					IntPtr objectPointer = global::RSGlobal.RSGlobal.GetObjectPointer(new int[1] { ShowedItemPos.e });
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_ITEMS, new int[1] { ShowedItemPos.e }.Length, objectPointer);
					Hide();
				}
				break;
			case 2:
				if (HintType != TOOLTIP_TYPE.PinnedWindow && lblPin.Visible)
				{
					if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
					{
						object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
						TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
						GC.KeepAlive(this);
						return;
					}
					ClonePinnedWindow();
					Hide();
				}
				break;
			case 3:
				if (HintType == TOOLTIP_TYPE.Fly && lblDisable.Visible)
				{
					CommonStorage.AParams.DisableAllHints = true;
					Hide();
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_HINTS_DISABLED, 0, 0);
				}
				break;
			case 4:
				Hide();
				break;
			}
			RAE.RSGlobal.antirecurse_wndProc = false;
		}
		base.WndProc(ref m);
	}

	private void DisableHint()
	{
		CommonStorage.AParams.DisableAllHints = true;
		global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_HINTS_DISABLED, 0, 0);
		Hide();
	}

	private Image GetResourceImageSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Image;
		}
		catch
		{
			return null;
		}
	}

	private Icon GetResourceIconSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Icon;
		}
		catch
		{
			return null;
		}
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemsToolTip));
		this.wb = new System.Windows.Forms.WebBrowser();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.pictureBox3 = new System.Windows.Forms.PictureBox();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.pictureBox5 = new System.Windows.Forms.PictureBox();
		this.pictureBox6 = new System.Windows.Forms.PictureBox();
		this.pictureBox7 = new System.Windows.Forms.PictureBox();
		this.pictureBox8 = new System.Windows.Forms.PictureBox();
		this.tmrHideMe = new System.Windows.Forms.Timer(this.components);
		this.tmrWindowValidation = new System.Windows.Forms.Timer(this.components);
		this.tmrWindowsChecker = new System.Windows.Forms.Timer(this.components);
		this.lblPin = new System.Windows.Forms.Label();
		this.picExit = new System.Windows.Forms.PictureBox();
		this.picExit_mousemove = new System.Windows.Forms.PictureBox();
		this.picExit_normal = new System.Windows.Forms.PictureBox();
		this.txtCSS = new System.Windows.Forms.TextBox();
		this.lblDisable = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picExit).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_mousemove).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_normal).BeginInit();
		base.SuspendLayout();
		this.wb.AllowNavigation = false;
		this.wb.IsWebBrowserContextMenuEnabled = false;
		System.Drawing.Point location = new System.Drawing.Point(-7, -13);
		this.wb.Location = location;
		System.Drawing.Size minimumSize = new System.Drawing.Size(23, 20);
		this.wb.MinimumSize = minimumSize;
		this.wb.Name = "wb";
		this.wb.ScriptErrorsSuppressed = true;
		System.Drawing.Size size = new System.Drawing.Size(1920, 591);
		this.wb.Size = size;
		this.wb.TabIndex = 2;
		this.wb.Url = new System.Uri("about:blank", System.UriKind.Absolute);
		this.wb.WebBrowserShortcutsEnabled = false;
		this.wb.Navigating += new System.Windows.Forms.WebBrowserNavigatingEventHandler(wb_Navigating);
		this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
		this.pictureBox1.Image = GetResourceImageSafe(resources, "pictureBox1.Image");
		System.Drawing.Point location2 = new System.Drawing.Point(0, 0);
		this.pictureBox1.Location = location2;
		this.pictureBox1.Name = "pictureBox1";
		System.Drawing.Size size2 = new System.Drawing.Size(854, 3);
		this.pictureBox1.Size = size2;
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox1.TabIndex = 3;
		this.pictureBox1.TabStop = false;
		this.pictureBox2.Image = GetResourceImageSafe(resources, "pictureBox2.Image");
		System.Drawing.Point location3 = new System.Drawing.Point(0, 0);
		this.pictureBox2.Location = location3;
		this.pictureBox2.Name = "pictureBox2";
		System.Drawing.Size size3 = new System.Drawing.Size(3, 3);
		this.pictureBox2.Size = size3;
		this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox2.TabIndex = 4;
		this.pictureBox2.TabStop = false;
		this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Left;
		this.pictureBox3.Image = GetResourceImageSafe(resources, "pictureBox3.Image");
		System.Drawing.Point location4 = new System.Drawing.Point(0, 3);
		this.pictureBox3.Location = location4;
		this.pictureBox3.Name = "pictureBox3";
		System.Drawing.Size size4 = new System.Drawing.Size(3, 576);
		this.pictureBox3.Size = size4;
		this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox3.TabIndex = 5;
		this.pictureBox3.TabStop = false;
		this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.pictureBox4.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.pictureBox4.Image = GetResourceImageSafe(resources, "pictureBox4.Image");
		System.Drawing.Point location5 = new System.Drawing.Point(0, 579);
		this.pictureBox4.Location = location5;
		this.pictureBox4.Name = "pictureBox4";
		System.Drawing.Size size5 = new System.Drawing.Size(854, 3);
		this.pictureBox4.Size = size5;
		this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox4.TabIndex = 6;
		this.pictureBox4.TabStop = false;
		this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.pictureBox5.Dock = System.Windows.Forms.DockStyle.Right;
		this.pictureBox5.Image = GetResourceImageSafe(resources, "pictureBox5.Image");
		System.Drawing.Point location6 = new System.Drawing.Point(851, 3);
		this.pictureBox5.Location = location6;
		this.pictureBox5.Name = "pictureBox5";
		System.Drawing.Size size6 = new System.Drawing.Size(3, 576);
		this.pictureBox5.Size = size6;
		this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox5.TabIndex = 7;
		this.pictureBox5.TabStop = false;
		this.pictureBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pictureBox6.Image = GetResourceImageSafe(resources, "pictureBox6.Image");
		System.Drawing.Point location7 = new System.Drawing.Point(850, 0);
		this.pictureBox6.Location = location7;
		this.pictureBox6.Name = "pictureBox6";
		System.Drawing.Size size7 = new System.Drawing.Size(3, 3);
		this.pictureBox6.Size = size7;
		this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox6.TabIndex = 8;
		this.pictureBox6.TabStop = false;
		this.pictureBox7.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.pictureBox7.Image = GetResourceImageSafe(resources, "pictureBox7.Image");
		System.Drawing.Point location8 = new System.Drawing.Point(850, 579);
		this.pictureBox7.Location = location8;
		this.pictureBox7.Name = "pictureBox7";
		System.Drawing.Size size8 = new System.Drawing.Size(3, 3);
		this.pictureBox7.Size = size8;
		this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox7.TabIndex = 9;
		this.pictureBox7.TabStop = false;
		this.pictureBox8.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.pictureBox8.Image = GetResourceImageSafe(resources, "pictureBox8.Image");
		System.Drawing.Point location9 = new System.Drawing.Point(0, 579);
		this.pictureBox8.Location = location9;
		this.pictureBox8.Name = "pictureBox8";
		System.Drawing.Size size9 = new System.Drawing.Size(3, 3);
		this.pictureBox8.Size = size9;
		this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.pictureBox8.TabIndex = 10;
		this.pictureBox8.TabStop = false;
		this.tmrHideMe.Interval = 5000;
		this.tmrHideMe.Tick += new System.EventHandler(tmrHideMe_Tick);
		this.tmrWindowValidation.Enabled = true;
		this.tmrWindowValidation.Interval = 500;
		this.tmrWindowValidation.Tick += new System.EventHandler(tmrWindowValidation_Tick);
		this.tmrWindowsChecker.Enabled = true;
		this.tmrWindowsChecker.Interval = 20;
		this.tmrWindowsChecker.Tick += new System.EventHandler(tmrWindowsChecker_Tick);
		this.lblPin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color transparent = System.Drawing.Color.Transparent;
		this.lblPin.BackColor = transparent;
		this.lblPin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblPin.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblPin.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblPin.ForeColor = foreColor;
		this.lblPin.Image = GetResourceImageSafe(resources, "lblPin.Image");
		this.lblPin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Drawing.Point location10 = new System.Drawing.Point(815, 0);
		this.lblPin.Location = location10;
		this.lblPin.Name = "lblPin";
		System.Drawing.Size size10 = new System.Drawing.Size(38, 21);
		this.lblPin.Size = size10;
		this.lblPin.TabIndex = 54;
		this.lblPin.Text = "F1";
		this.lblPin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblPin.Visible = false;
		this.lblPin.Click += new System.EventHandler(lblPin_Click);
		this.picExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.picExit.Image = GetResourceImageSafe(resources, "picExit.Image");
		System.Drawing.Point location11 = new System.Drawing.Point(835, 4);
		this.picExit.Location = location11;
		this.picExit.Name = "picExit";
		System.Drawing.Size size11 = new System.Drawing.Size(16, 16);
		this.picExit.Size = size11;
		this.picExit.TabIndex = 53;
		this.picExit.TabStop = false;
		this.picExit.Visible = false;
		this.picExit_mousemove.Image = GetResourceImageSafe(resources, "picExit_mousemove.Image");
		System.Drawing.Point location12 = new System.Drawing.Point(559, 9);
		this.picExit_mousemove.Location = location12;
		this.picExit_mousemove.Name = "picExit_mousemove";
		System.Drawing.Size size12 = new System.Drawing.Size(16, 16);
		this.picExit_mousemove.Size = size12;
		this.picExit_mousemove.TabIndex = 52;
		this.picExit_mousemove.TabStop = false;
		this.picExit_mousemove.Visible = false;
		this.picExit_normal.Image = GetResourceImageSafe(resources, "picExit_normal.Image");
		System.Drawing.Point location13 = new System.Drawing.Point(537, 9);
		this.picExit_normal.Location = location13;
		this.picExit_normal.Name = "picExit_normal";
		System.Drawing.Size size13 = new System.Drawing.Size(16, 16);
		this.picExit_normal.Size = size13;
		this.picExit_normal.TabIndex = 51;
		this.picExit_normal.TabStop = false;
		this.picExit_normal.Visible = false;
		System.Drawing.Point location14 = new System.Drawing.Point(0, 0);
		this.txtCSS.Location = location14;
		this.txtCSS.Multiline = true;
		this.txtCSS.Name = "txtCSS";
		System.Drawing.Size size14 = new System.Drawing.Size(263, 170);
		this.txtCSS.Size = size14;
		this.txtCSS.TabIndex = 55;
		this.txtCSS.Text = "a:link, a:visited {\r\ntext-decoration: none;\r\ndecoration: none;\r\n}\r\na:hover {\r\nbackground: blue;\r\ntext-decoration: underline;\r\ncolor: #000000;\r\n} \r\nimg {\r\nborder: 0 none;\r\n}\r\nhtml, body {\r\noverflow: hidden;\r\n}";
		this.txtCSS.Visible = false;
		this.lblDisable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color transparent2 = System.Drawing.Color.Transparent;
		this.lblDisable.BackColor = transparent2;
		this.lblDisable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblDisable.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblDisable.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor2 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblDisable.ForeColor = foreColor2;
		this.lblDisable.Image = GetResourceImageSafe(resources, "lblDisable.Image");
		this.lblDisable.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Drawing.Point location15 = new System.Drawing.Point(779, 0);
		this.lblDisable.Location = location15;
		this.lblDisable.Name = "lblDisable";
		System.Drawing.Size size15 = new System.Drawing.Size(38, 21);
		this.lblDisable.Size = size15;
		this.lblDisable.TabIndex = 56;
		this.lblDisable.Text = "F2";
		this.lblDisable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblDisable.Visible = false;
		this.lblDisable.Click += new System.EventHandler(lblDisable_Click);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.BackColor = backColor;
		System.Drawing.Size clientSize = new System.Drawing.Size(854, 582);
		base.ClientSize = clientSize;
		System.Windows.Forms.Label value = this.lblDisable;
		base.Controls.Add(value);
		System.Windows.Forms.TextBox value2 = this.txtCSS;
		base.Controls.Add(value2);
		System.Windows.Forms.PictureBox value3 = this.pictureBox6;
		base.Controls.Add(value3);
		System.Windows.Forms.Label value4 = this.lblPin;
		base.Controls.Add(value4);
		System.Windows.Forms.PictureBox value5 = this.picExit;
		base.Controls.Add(value5);
		System.Windows.Forms.PictureBox value6 = this.picExit_mousemove;
		base.Controls.Add(value6);
		System.Windows.Forms.PictureBox value7 = this.picExit_normal;
		base.Controls.Add(value7);
		System.Windows.Forms.PictureBox value8 = this.pictureBox8;
		base.Controls.Add(value8);
		System.Windows.Forms.PictureBox value9 = this.pictureBox7;
		base.Controls.Add(value9);
		System.Windows.Forms.PictureBox value10 = this.pictureBox2;
		base.Controls.Add(value10);
		System.Windows.Forms.PictureBox value11 = this.pictureBox5;
		base.Controls.Add(value11);
		System.Windows.Forms.PictureBox value12 = this.pictureBox3;
		base.Controls.Add(value12);
		System.Windows.Forms.PictureBox value13 = this.pictureBox1;
		base.Controls.Add(value13);
		System.Windows.Forms.PictureBox value14 = this.pictureBox4;
		base.Controls.Add(value14);
		System.Windows.Forms.WebBrowser value15 = this.wb;
		base.Controls.Add(value15);
		this.DoubleBuffered = true;
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		this.ForeColor = white;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = GetResourceIconSafe(resources, "$Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ItemsToolTip";
		base.Opacity = 0.95;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Rody's Angelica Editor";
		System.Drawing.Color transparencyKey = System.Drawing.Color.FromArgb(15, 22, 29);
		base.TransparencyKey = transparencyKey;
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(ItemsToolTip_FormClosing);
		base.Load += new System.EventHandler(ItemsToolTip_Load);
		base.Shown += new System.EventHandler(ItemsToolTip_Shown);
		base.VisibleChanged += new System.EventHandler(ItemsToolTip_VisibleChanged);
		base.MouseEnter += new System.EventHandler(ItemsToolTip_MouseEnter);
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picExit).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_mousemove).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_normal).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ItemsToolTip_FormClosing(object sender, FormClosingEventArgs e)
	{
		DisableHotKeys(HideButtons: false);
	}

	private void ItemsToolTip_Load(object sender, EventArgs e)
	{
		wb.Document.BackColor = SpecialColors.ItemDark;
		Color white = Color.White;
		wb.Document.ForeColor = white;
		GC.KeepAlive(this);
	}

	private void ItemsToolTip_MouseEnter(object sender, EventArgs e)
	{
		if (HintType == TOOLTIP_TYPE.Fly)
		{
			SmoothHide();
		}
	}

	private void ItemsToolTip_Shown(object sender, EventArgs e)
	{
		((IHTMLDocument2)wb.Document.DomDocument).createStyleSheet("", 0).cssText = txtCSS.Text;
		InitWindow();
	}

	private void ItemsToolTip_VisibleChanged(object sender, EventArgs e)
	{
		if (HintType != TOOLTIP_TYPE.PinnedWindow)
		{
			if (base.Visible)
			{
				global::RSGlobal.RSGlobal.RegisterHotKey(base.Handle, HOTKEY_ID.Pin, 6u, 71u);
				global::RSGlobal.RSGlobal.RegisterHotKey(base.Handle, HOTKEY_ID.F1, 0u, 112u);
				global::RSGlobal.RSGlobal.RegisterHotKey(base.Handle, HOTKEY_ID.F2, 0u, 113u);
			}
			else
			{
				DisableHotKeys(HideButtons: false);
			}
			if (HintType == TOOLTIP_TYPE.Pinned)
			{
				if (base.Visible)
				{
					global::RSGlobal.RSGlobal.RegisterHotKey(base.Handle, HOTKEY_ID.Esc, 0u, 27u);
				}
				else
				{
					global::RSGlobal.RSGlobal.UnregisterHotKey(base.Handle, HOTKEY_ID.Esc);
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void lblDisable_Click(object sender, EventArgs e)
	{
		DisableHint();
	}

	private void lblPin_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
		}
		else
		{
			ClonePinnedWindow();
			Hide();
		}
	}

	private unsafe void LinkClick(object sender, HtmlElementEventArgs e)
	{
		if (Form.ActiveForm == null)
		{
			GC.KeepAlive(this);
			return;
		}
		HtmlElement htmlElement = (HtmlElement)sender;
		string name = htmlElement.Name;
		string attribute = htmlElement.GetAttribute("href");
		char[] separator = new char[1] { '-' };
		int[] array = global::RSGlobal.RSGlobal.StringArray2IntArray(attribute.Substring(4).Split(separator));
		ITEMPOS iTEMPOS = null;
		if (name == "itempos" || name == "references")
		{
			iTEMPOS = new ITEMPOS(array[0], array[1]);
		}
		switch (name)
		{
		case "itempos":
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_LIST, iTEMPOS.l, 0);
			IntPtr objectPointer = global::RSGlobal.RSGlobal.GetObjectPointer(new int[1] { iTEMPOS.e });
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_ITEMS, new int[1] { iTEMPOS.e }.Length, objectPointer);
			break;
		}
		case "references":
		{
			tagPOINT point = default(tagPOINT);
			RAE.RSGlobal.GetCursorPos(&point);
			IntPtr controlHandle = RAE.RSGlobal.WindowFromPoint(point);
			ItemsToolTip1.ShowItemToolTip(controlHandle, iTEMPOS, IsShopPrice: false, bSmooth: false);
			break;
		}
		case "fieldpos":
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_FIELD_SET_ITEM, array[0], array[1]);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_FIELD_SET_FIELD, array[2], 0);
			break;
		case "taskid":
		{
			int taskID = array[0];
			CStorage.GoToTask(taskID, ReferenceSubType.NONE);
			break;
		}
		case "listindex":
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEM, array[0], 0);
			break;
		}
		bCancel = true;
		if (HintType == TOOLTIP_TYPE.Pinned)
		{
			Hide();
		}
	}

	private void LinkMouseLeave(object sender, HtmlElementEventArgs e)
	{
		ItemsToolTip1.Hide();
		GC.KeepAlive(this);
	}

	private void LinkMouseMove(object sender, HtmlElementEventArgs e)
	{
		if (HintType == TOOLTIP_TYPE.Fly)
		{
			Hide();
		}
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void tmrHideMe_Tick(object sender, EventArgs e)
	{
		if (HintType == TOOLTIP_TYPE.Fly && !IsItemOrTaskToolTip)
		{
			SmoothHide();
		}
		tmrHideMe.Enabled = false;
		GC.KeepAlive(this);
	}

	private void tmrWindowsChecker_Tick(object sender, EventArgs e)
	{
	}

	private unsafe void tmrWindowValidation_Tick(object sender, EventArgs e)
	{
		if (!base.Visible)
		{
			return;
		}
		switch (HintType)
		{
		case TOOLTIP_TYPE.Fly:
		{
			tagPOINT point = default(tagPOINT);
			RAE.RSGlobal.GetCursorPos(&point);
			IntPtr intPtr = RAE.RSGlobal.WindowFromPoint(point);
			if (!(OwnerControlHandle != IntPtr.Zero) || !(intPtr != OwnerControlHandle))
			{
				if (!IsItemOrTaskToolTip)
				{
					break;
				}
				_ = Cursor;
				if (Math.Abs(Cursor.Position.Y - InitialCursorPosition.Y) <= 10)
				{
					break;
				}
			}
			if (base.Visible)
			{
				SmoothHide();
			}
			break;
		}
		case TOOLTIP_TYPE.Pinned:
		{
			Control ownerControl = OwnerControl;
			if (ownerControl != null && !ownerControl.Focused)
			{
				IntPtr handle = base.Handle;
				if (global::RSGlobal.RSGlobal.GetForegroundWindow() != handle)
				{
					Hide();
				}
			}
			break;
		}
		}
	}

	private void wb_Navigating(object sender, WebBrowserNavigatingEventArgs e)
	{
		if (bCancel)
		{
			e.Cancel = true;
			bCancel = false;
		}
	}
}
