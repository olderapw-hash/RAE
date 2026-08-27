using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using RAE;
using RSGlobal;

public class HTML_HELPER
{
	public static int HotKeyIndex;

	public static bool bEchoHotkey;

	public bool bViewListIndex = false;

	public bool bViewListName = false;

	public bool bListInTheEnd = false;

	public bool bListBold = false;

	public bool FirstListIndexIs1 = false;

	public string ListName;

	public bool bMargin = false;

	public bool bViewID = true;

	public bool IdAfterName = false;

	public int ID;

	public bool bNameBold = false;

	public bool bNameUnderline = false;

	public string Name;

	public string extra1;

	public string extra2;

	public Color NameColor = Color.White;

	public Color IDColor = Color.Silver;

	public object NameBorderColor;

	public bool bBorderItemName = false;

	public bool bIconNecessarily = false;

	public bool bViewIcon = true;

	public Image icon;

	public int icon_size = 16;

	public bool bViewReferences = true;

	public int LinkTaskID = 0;

	public int ListIndex = -1;

	public ITEMPOS LinkItem;

	public FIELDPOS LinkField;

	public ITEMINFO ItemInfo;

	public bool bDisableLinks;

	public bool bHtmlEncode = true;

	public HTML_HELPER(ITEMPOS ItemPos)
	{
		LinkItem = ItemPos;
		ListIndex = ItemPos.l;
	}

	public HTML_HELPER()
	{
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool LinkExists()
	{
		int num = ((LinkItem != null || LinkField != null || LinkTaskID > 0) ? 1 : 0);
		return (byte)num != 0;
	}

	public void HotKeysStart()
	{
		HotKeyIndex = 0;
		bEchoHotkey = true;
	}

	public void HotKeysEnd()
	{
		HotKeyIndex = 0;
		bEchoHotkey = false;
	}

	public string GetItemHtml()
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		if (bMargin)
		{
			stringBuilder.Append("&nbsp;&nbsp;");
		}
		if (bViewListIndex && ListIndex > -1)
		{
			int num = (FirstListIndexIs1 ? 1 : 0);
			Color yellow = Color.Yellow;
			string text = (ListIndex + num).ToString("D3");
			string text2 = "]:";
			object text3 = string.Concat("[" + text, text2);
			string text4 = EchoTextColored(yellow, bBold: true, bUderline: false, text3);
			stringBuilder.Append(TryEchoLink(text4));
			stringBuilder.Append("\t");
		}
		if (bViewListName && !bListInTheEnd)
		{
			string text5 = EchoTextColored(Color.Yellow, text: ListName, bBold: bListBold, bUderline: false);
			stringBuilder.Append(TryEchoLink(text5));
			if (ItemInfo != null)
			{
				stringBuilder.Append(":\t");
			}
		}
		ITEMINFO itemInfo = ItemInfo;
		if (itemInfo != null && itemInfo.bOcupiedID)
		{
			Color red = Color.Red;
			IDColor = red;
		}
		if (bViewID && !IdAfterName)
		{
			string text6 = "</item_id></span>\t";
			string text7 = "<span style='width: 37px; text-align:center; display: inline-block;'><item_id>";
			stringBuilder.Append(string.Concat(text7 + TryEchoLink(EchoTextColored(IDColor, ID)), text6));
		}
		string text8 = "";
		ITEMINFO itemInfo2 = ItemInfo;
		int num2 = ((itemInfo2 != null && itemInfo2.bCustomItem) ? 1 : 0);
		bool flag = (byte)num2 != 0;
		if (bViewIcon)
		{
			Image image = icon;
			if (image != null)
			{
				string text9 = "' style='position: absolute;' /></icon_16><span style='margin-left: 18px;'></span>\t";
				string text10 = "<icon_16><img src='data:image/png;base64,";
				text8 = string.Concat(text8, string.Concat(text10 + global::RSGlobal.RSGlobal.ImageToBase64(image), text9));
				if (flag && RAE.RSGlobal.IsSpecialLongChar(Name.Substring(0, 1)))
				{
					text8 += "&nbsp;&nbsp;";
				}
			}
		}
		string text11 = null;
		if (!string.IsNullOrEmpty(Name))
		{
			float f = 0f;
			if (Name.Contains("%") && NumberConverter.TryParsePercent(Name, ref f))
			{
				text11 = Name;
			}
			if (bHtmlEncode)
			{
				Name = HttpUtility.HtmlEncode(Name);
			}
			text8 += EchoTextColored(bBold: (bNameBold || flag) ? true : false, color: NameColor, bUderline: bNameUnderline, text: Name, NameBorderColor: NameBorderColor);
		}
		if (!string.IsNullOrEmpty(text8))
		{
			stringBuilder.Append(TryEchoLink(text8));
		}
		if (bViewID && IdAfterName)
		{
			if (!Name.EndsWith("。"))
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			int iD = ID;
			string text12 = "ID: ";
			stringBuilder.Append(TryEchoLink(EchoTextColored(IDColor, text12 + iD)));
		}
		ITEMINFO itemInfo3 = ItemInfo;
		if (itemInfo3 != null && bViewReferences)
		{
			Color color = ((!itemInfo3.bHasReferences) ? Color.Gray : Color.Cyan);
			int refCount = ItemInfo.RefCount;
			ITEMPOS linkItem = LinkItem;
			string text13 = "\ud83d\udd17&thinsp;";
			string text14 = " ";
			stringBuilder.Append(text14 + EchoReferencesLink(text13 + refCount, linkItem, color));
		}
		string text15 = extra1;
		if (text15 != null)
		{
			if (text11 == null)
			{
				if (text15.Contains("%"))
				{
					text11 = extra1;
				}
				else
				{
					string text16 = extra2;
					if (text16 != null && text16.Contains("%"))
					{
						text11 = extra2;
					}
				}
			}
			if (bHtmlEncode)
			{
				extra1 = HttpUtility.HtmlEncode(extra1);
				string text17 = extra2;
				if (text17 != null)
				{
					extra2 = HttpUtility.HtmlEncode(text17);
				}
			}
			Color gray = Color.Gray;
			string text18 = extra2;
			string text19 = " ";
			stringBuilder.Append(EchoTextColored(gray, string.Concat(string.Concat(text19 + extra1, text19), text18)));
		}
		float f2 = 0f;
		if (text11 != null && NumberConverter.TryParsePercent(text11, ref f2) && f2 > 0f)
		{
			Image image2 = global::RSGlobal.RSGlobal.DrawProgress(f2, 110, 11);
			string value = " " + Image2Html(image2);
			stringBuilder.Append(value);
		}
		if (LinkItem != null && bEchoHotkey)
		{
			HotKeyIndex++;
		}
		if (bViewListName && bListInTheEnd)
		{
			Color yellow2 = Color.Yellow;
			object text20 = "&nbsp;&nbsp;&nbsp;" + ListName;
			string text21 = EchoTextColored(yellow2, bBold: false, bUderline: false, text20);
			stringBuilder.Append(TryEchoLink(text21));
		}
		string result = stringBuilder.ToString();
		GC.KeepAlive(this);
		return result;
	}

	public static string Image2Html(string imageBase64, int width, int height)
	{
		return $"<img id='imgsize_{width}_{height}' style='border: 0;' src='data:image/png;base64,{imageBase64}' />";
	}

	public static string Image2Html(Image image)
	{
		int height = image.Height;
		int width = image.Width;
		string arg = global::RSGlobal.RSGlobal.ImageToBase64(image);
		return $"<img id='imgsize_{width}_{height}' style='border: 0;' src='data:image/png;base64,{arg}' />";
	}

	public static string EchoReferencesLink(string text, ITEMPOS ItemPos, Color color)
	{
		string arg = EchoTextColored(color, bBold: true, bUderline: false, text);
		return $"<a name='references' href=\"ude:{ItemPos.l}-{ItemPos.e}\">{arg}</a>";
	}

	public static string EchoListLink(string text, int ListIndex, Color color)
	{
		string arg = EchoTextColored(color, bBold: false, bUderline: false, text);
		return $"<a name='list_index' href=\"ude:{ListIndex}\">{arg}</a>";
	}

	public string TryEchoLink(string text)
	{
		if (bDisableLinks)
		{
			return text;
		}
		FIELDPOS linkField = LinkField;
		string result;
		if (linkField != null)
		{
			result = $"<a name='fieldpos' href=\"ude:{linkField.l}-{LinkField.e}-{LinkField.f}\">{text}</a>";
		}
		else
		{
			ITEMPOS linkItem = LinkItem;
			if (linkItem != null)
			{
				result = $"<a name='itempos' href=\"ude:{linkItem.l}-{linkItem.e}\">{text}</a>";
			}
			else
			{
				int linkTaskID = LinkTaskID;
				if (linkTaskID > 0)
				{
					result = $"<a name='taskid' href=\"ude:{linkTaskID}\">{text}</a>";
				}
				else
				{
					int listIndex = ListIndex;
					result = ((listIndex <= -1) ? text : $"<a name='listindex' href=\"ude:{listIndex}\">{text}</a>");
				}
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public static string EchoTextColored(Color color, [MarshalAs(UnmanagedType.U1)] bool bBold, [MarshalAs(UnmanagedType.U1)] bool bUderline, object text, object NameBorderColor)
	{
		if (NameBorderColor != null)
		{
			string newValue = RAE.RSGlobal.Color2HTML((Color)NameBorderColor);
			string text2 = " text-shadow: -1px -1px 1px c, 1px -1px 1px c, -1px 1px 1px c, 1px 1px 1px c;".Replace("c", newValue);
			object[] array = new object[5]
			{
				RAE.RSGlobal.Color2HTML(color),
				null,
				null,
				null,
				null
			};
			string text3 = ((!bBold) ? "normal" : "bold");
			array[1] = text3;
			string text4 = ((!bUderline) ? "inherit" : "underline");
			array[2] = text4;
			array[3] = text2;
			array[4] = text;
			return string.Format("<span style='color: {0}; font-weight: {1}; text-decoration: {2};{3}'>{4}</span>", array);
		}
		return EchoTextColored(color, bBold, bUderline, text);
	}

	public static string EchoTextColored(Color color, [MarshalAs(UnmanagedType.U1)] bool bBold, [MarshalAs(UnmanagedType.U1)] bool bUderline, object text)
	{
		object[] array = new object[4]
		{
			RAE.RSGlobal.Color2HTML(color),
			null,
			null,
			null
		};
		string text2 = ((!bBold) ? "normal" : "bold");
		array[1] = text2;
		string text3 = ((!bUderline) ? "inherit" : "underline");
		array[2] = text3;
		array[3] = text;
		return string.Format("<span style='color: {0}; font-weight: {1}; text-decoration: {2};'>{3}</span>", array);
	}

	public static string EchoTextColored(Color color, [MarshalAs(UnmanagedType.U1)] bool bBold, object text)
	{
		return EchoTextColored(color, bBold, bUderline: false, text);
	}

	public static string EchoTextColored(Color color, Color BackgroundColor, object text)
	{
		return $"<span style='color: {RAE.RSGlobal.Color2HTML(color)}; background: {RAE.RSGlobal.Color2HTML(BackgroundColor)};'>{text}</span>";
	}

	public static string EchoTextColored(Color color, object text)
	{
		string text2 = "</span>";
		string text3 = ";'>";
		return string.Concat(string.Concat(string.Concat("<span style='color: " + RAE.RSGlobal.Color2HTML(color), text3), text.ToString()), text2);
	}

	public static string HighlightText(string s, string[] highlights)
	{
		string text = ")";
		Regex regex = new Regex(string.Concat("(" + string.Join("|", highlights), text), RegexOptions.IgnoreCase);
		Color lightGreen = Color.LightGreen;
		return regex.Replace(s, EchoTextColored(lightGreen, bBold: true, bUderline: true, "$1"));
	}

	public static string HighlightText(string s, string highlight)
	{
		if (!string.IsNullOrWhiteSpace(s) && !string.IsNullOrWhiteSpace(highlight))
		{
			return HighlightText(s, new string[1] { Regex.Escape(highlight) });
		}
		return s;
	}

	public static void HighlightText_Escape(ref string[] highlights)
	{
		string[] array = highlights;
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				ref string reference = ref array[num];
				reference = Regex.Escape(reference);
				num++;
			}
			while (num < (nint)array.LongLength);
		}
	}
}
