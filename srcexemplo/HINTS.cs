using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using tasks;

public class HINTS
{
	public static CommonStorage CStorage;

	public static ItemsToolTip ToolTipWindow;

	public static int NotShowedHintsCounter;

	public static ITEMPOS RestoreItemPos;

	public static IntPtr RestoreOwner;

	public static TASKS Tasks => DataFiles.Tasks;

	public static eListCollection eLC => DataFiles.Elements;

	public static string GetElementToolTip(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bUnlimited, ITEMPOS HighlightItem)
	{
		if (ItemPos == null)
		{
			return null;
		}
		if (CStorage.IsElementsBusy)
		{
			return null;
		}
		if (DataFiles.Elements != null && DataFiles.Elements.Lists != null)
		{
			if (!DataFiles.Elements.IsItemExist(ItemPos))
			{
				return TextStorage.TEXTS._GetText(101, 0, null);
			}
			if (RAE.RSGlobal.antirecurse_GetElementToolTip)
			{
				return null;
			}
			RAE.RSGlobal.antirecurse_GetElementToolTip = true;
			string result = null;
			try
			{
				DESC_EX itemHTML = DataFiles.Elements.GetItemHTML(ItemPos, IsShopPrice, bUnlimited, bOnlyRefines: false, HighlightItem);
				StringBuilder stringBuilder = new StringBuilder(20480);
				stringBuilder.Append("<span style='font-family: Segoe UI, san-serif; background-color: #202020; font-size: 8pt; line-height: 150%;'>");
				stringBuilder.Append(itemHTML.head);
				stringBuilder.Append(itemHTML.body);
				stringBuilder.Append(itemHTML.creator);
				stringBuilder.Append(itemHTML.suite);
				stringBuilder.Append(itemHTML.desc);
				stringBuilder.Append(itemHTML.proc);
				stringBuilder.Append(itemHTML.props);
				if (CommonStorage.AParams.IncludeQuestIntoItemHint)
				{
					List<ATaskTempl> list = DataFiles.Elements.TryGetQuests(ItemPos, CommonStorage.AParams.IncludeQuestFromSubitems);
					if (list != null)
					{
						stringBuilder.AppendLine("<br/>");
						Color lightGreen = Color.LightGreen;
						string text = TextStorage.TEXTS._GetText(882, 0, null);
						string text2 = "<br/>";
						stringBuilder.AppendLine(text2 + HTML_HELPER.EchoTextColored(lightGreen, bBold: true, text));
						int num = itemHTML.GetLineCount();
						int num2 = 0;
						while (true)
						{
							int num3 = ((3 < list.Count) ? 3 : list.Count);
							if (num2 >= num3)
							{
								break;
							}
							string toolTipText = TASKS_HINT.GetToolTipText(list[num2], HighlightItem);
							toolTipText = toolTipText.Replace("<br/>", "<br/>&nbsp;&nbsp;&nbsp;");
							stringBuilder.AppendLine("<br/>" + toolTipText);
							num = global::RSGlobal.RSGlobal.CountWords(toolTipText, "<br") + num;
							if (num > 23)
							{
								break;
							}
							num2++;
						}
						stringBuilder.AppendLine("<br/>");
					}
				}
				stringBuilder.Append(itemHTML.refs);
				stringBuilder.Append(itemHTML.errors);
				stringBuilder.Append(itemHTML.duplicates);
				stringBuilder.Append(itemHTML.watemark);
				stringBuilder.AppendLine("</span>");
				result = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				int e = ItemPos.e;
				int l = ItemPos.l;
				string format = "l: {0}, e: {1}";
				string key = "Item Pos";
				ex.Data.Add(key, string.Format(format, l, e));
				eListCollection elements = DataFiles.Elements;
				string key2 = "Item ID";
				ex.Data.Add(key2, elements.GetItemID(ItemPos));
				ToolTipWindow.AnullItem();
				MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			RAE.RSGlobal.antirecurse_GetElementToolTip = false;
			return result;
		}
		return null;
	}

	public static void ShowElementToolTip(IntPtr OwnerHandle, ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bUnlimited, ITEMPOS HighlightItem)
	{
		if (CommonStorage.AParams.DisableAllHints)
		{
			RestoreOwner = OwnerHandle;
			if (!ItemPos.Equals(RestoreItemPos))
			{
				RestoreItemPos = ItemPos;
				NotShowedHintsCounter++;
				if (NotShowedHintsCounter % 100 == 0)
				{
					string text = TextStorage.TEXTS._GetText(909, 0, null);
					string text2 = "</strong>";
					string text3 = "<strong>";
					ToolTipWindow.ShowToolTip(OwnerHandle, string.Concat(text3 + text, text2));
				}
			}
		}
		else
		{
			string text4 = "";
			ITEMPOS showedItemPos = ToolTipWindow.ShowedItemPos;
			if (showedItemPos == null || !showedItemPos.Equals(ItemPos))
			{
				text4 = GetElementToolTip(ItemPos, IsShopPrice, bUnlimited, HighlightItem);
			}
			if (text4 != null)
			{
				ToolTipWindow.ShowItemToolTip(OwnerHandle, ItemPos, text4, IsShopPrice, bSmooth: false);
			}
		}
	}

	public static void RestoreHint()
	{
		NotShowedHintsCounter = 0;
		if (DataFiles.Elements.IsItemExist(RestoreItemPos))
		{
			ShowElementToolTip(RestoreOwner, RestoreItemPos, IsShopPrice: false, bUnlimited: false, null);
		}
	}
}
