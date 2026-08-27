using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using RSGlobal;

[Serializable]
public class RAE_DATA
{
	public int ClassVersion = 1;

	public string Caption;

	public GAMES Game;

	public int ElementsVersion;

	public bool bWithSubitems;

	[NonSerialized]
	public eListCollection eLC;

	[NonSerialized]
	public HashSet<vITEMPOS> AddedItems;

	[NonSerialized]
	public HashSet<int> AddedQuests;

	[NonSerialized]
	public bool bCaptionCreated = false;

	public Dictionary<int, RAE_DATA_LIST> Lists;

	public Dictionary<int, RAE_DATA_LIST> SubitemsLists;

	public int ItemCount;

	public int SubitemCount;

	public int TotalCount => SubitemCount + ItemCount;

	public RAE_DATA(eListCollection eLC, [MarshalAs(UnmanagedType.U1)] bool bWithSubitems)
	{
		this.eLC = eLC;
		this.bWithSubitems = bWithSubitems;
		Game = eLC.Game;
		ElementsVersion = eLC.Version;
		Lists = new Dictionary<int, RAE_DATA_LIST>();
		AddedItems = new HashSet<vITEMPOS>();
		if (bWithSubitems)
		{
			SubitemsLists = new Dictionary<int, RAE_DATA_LIST>();
		}
	}

	public void AddItem(int l, object[] itemValues, [MarshalAs(UnmanagedType.U1)] bool bSubitem, string description, int color)
	{
		Dictionary<int, RAE_DATA_LIST> dictionary = Lists;
		if (bSubitem)
		{
			dictionary = SubitemsLists;
		}
		RAE_DATA_LIST value = null;
		bool flag;
		if (!(flag = dictionary.TryGetValue(l, out value)))
		{
			eList eList2 = eLC.Lists[l];
			eList eList3 = eList2;
			eList eList4 = eList2;
			value = new RAE_DATA_LIST(eList2.uListName, eList4.elementFields, eList3.elementTypes);
			value.ListIndex = l;
			value.IsSubitems = bSubitem;
		}
		value.AddItem(itemValues, description, color);
		if (!flag)
		{
			dictionary.Add(l, value);
		}
		if (bSubitem)
		{
			SubitemCount++;
		}
		else
		{
			ItemCount++;
		}
	}

	public void AddItem(int l, object[] itemValues, [MarshalAs(UnmanagedType.U1)] bool bSubitem)
	{
		int num = (int)itemValues[0];
		string description = null;
		int color = -1;
		if (eLC.IsMattersList(l))
		{
			if (eLC.IsDescExist(num))
			{
				description = eLC.Descriptions.Descriptions[num];
			}
			if (eLC.IsColorExist(num))
			{
				color = eLC.Colors.Colors[num];
			}
		}
		AddItem(l, itemValues, bSubitem, description, color);
	}

	public void AddItem(int l, int e, [MarshalAs(UnmanagedType.U1)] bool bSubitem)
	{
		vITEMPOS item = new vITEMPOS
		{
			l = l,
			e = e
		};
		if (AddedItems.Contains(item))
		{
			return;
		}
		if (!bSubitem && !bCaptionCreated)
		{
			if (Caption != null)
			{
				string parsedItemName = eLC.GetParsedItemName(l, e, bRealAddonName: true);
				string caption = Caption;
				Caption = string.Concat(caption, " ... " + parsedItemName);
				bCaptionCreated = true;
			}
			else
			{
				eListCollection eListCollection2 = eLC;
				Caption = eListCollection2.GetParsedItemName(l, e, bRealAddonName: true);
			}
		}
		object[] itemValues = global::RSGlobal.RSGlobal.CloneArray(eLC.Lists[l].elementValues[e]);
		AddItem(l, itemValues, bSubitem);
		AddedItems.Add(item);
		if (!bWithSubitems)
		{
			return;
		}
		int num = 1;
		if (1 >= (nint)eLC.Lists[l].elementTypes.LongLength)
		{
			return;
		}
		do
		{
			if (eLC.GetFieldType(l, e, num) >= (FIELDTYPE)96)
			{
				eListCollection eListCollection3 = eLC;
				int iDinField = eListCollection3.GetIDinField(l, e, num);
				ITEMPOS iTEMPOS = ((iDinField <= 0) ? null : eListCollection3.FindItemPos(eListCollection3.GetFieldLists(l, e, num), iDinField));
				if (iTEMPOS != null)
				{
					AddItem(iTEMPOS.l, iTEMPOS.e, bSubitem: true);
				}
			}
			num++;
		}
		while (num < (nint)eLC.Lists[l].elementTypes.LongLength);
	}

	public void AddItem(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bSubitem)
	{
		AddItem(ItemPos.l, ItemPos.e, bSubitem);
	}
}
