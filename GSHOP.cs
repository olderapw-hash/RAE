using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class GSHOP
{
	public static CommonStorage CStorage;

	public GAMES Game;

	public string FileName;

	public bool FileLoaded;

	public int Stamp1;

	public int Stamp2;

	public uint TimeStamp;

	public int Version;

	public uint ItemsCount;

	public GSHOP_ITEM[] Items;

	public GSHOP_ITEM EmptyItem;

	public Category[] Categories;

	public byte[] BytesAfterEndOfFile;

	public PW_GSHOP_VERSION VersionPW;

	public bool IsExported = false;

	public bool FileChanged = false;

	public bool b_gshop2 = false;

	public bool b_gshop3 = false;

	public ReferenceType ExtraGshopTypePlus = ReferenceType.NONE;

	public ReferenceSubType ExtraGshopSubTypePlus = ReferenceSubType.NONE;

	public GSHOP(string fn, PW_GSHOP_VERSION vPW)
	{
		Game = GAMES.PW;
		Load(fn, vPW, 0);
	}

	public GSHOP(string fn)
	{
		Load(fn, PW_GSHOP_VERSION.AUTO, 0);
	}

	public GSHOP()
	{
		FileLoaded = false;
	}

	public static byte[] GetBytesStatic(string str, int l, Encoding e)
	{
		if (str == null)
		{
			return new byte[l];
		}
		str = str.Split(default(char))[0];
		byte[] array = new byte[l];
		if (e.GetByteCount(str) > l)
		{
			Array.Copy(e.GetBytes(str), 0, array, 0, l);
		}
		else
		{
			Array.Copy(e.GetBytes(str), array, e.GetByteCount(str));
		}
		return array;
	}

	public static void WriteItem_FW(BinaryWriter bw, GSHOP_ITEM_FW item, int Index, int Version)
	{
		bw.Write(Index);
		bw.Write(item.name);
		bw.Write(item.FileIcon);
		bw.Write(item.ItemID);
		bw.Write(item.Count);
		bw.Write(item.IsHide);
		bw.Write(item.CanGetConsumeScore);
		if (Version > 184)
		{
			bw.Write(item.uint_0);
		}
		bw.Write(item.GiftID);
		bw.Write(item.GiftRate);
		bw.Write(item.BuyTypeMask);
		bw.Write(item.price);
		bw.Write(item.ExpireDate);
		bw.Write(item.ext_search);
		bw.Write(item.NewItemIndex);
		bw.Write(item.SellBeginTime);
		bw.Write(item.SellEndTime);
		bw.Write(item.DiscountBeginTime);
		bw.Write(item.DiscountEndTime);
		bw.Write(item.DiscountPrice);
		bw.Write(item.LogoIcon);
		bw.Write(item.PreviewBackgroundPic);
		bw.Write(item.PreviewPriority);
		bw.Write(item.DiscountItemShowIndex);
		bw.Write(item.PriorityPreviewModel);
		if (Version >= 192)
		{
			bw.Write(item.LimitTimesTaskId);
		}
	}

	public static GSHOP_ITEM_PW ReadItem_PW(BinaryReader br, PW_GSHOP_VERSION VersionPW)
	{
		GSHOP_ITEM_PW gSHOP_ITEM_PW = new GSHOP_ITEM_PW();
		gSHOP_ITEM_PW.SaleOptions = new SALE_OPTION[4];
		for (int i = 0; i < 4; i++)
		{
			gSHOP_ITEM_PW.SaleOptions[i] = new SALE_OPTION();
		}
		gSHOP_ITEM_PW.icon_path = "";
		gSHOP_ITEM_PW.description = "";
		gSHOP_ITEM_PW.name = "";
		gSHOP_ITEM_PW.Occupation = -1;
		gSHOP_ITEM_PW.Version = VersionPW;
		gSHOP_ITEM_PW.ID = br.ReadInt32();
		gSHOP_ITEM_PW.CatIndex = (uint)br.ReadInt32();
		gSHOP_ITEM_PW.SubCatIndex = (uint)br.ReadInt32();
		gSHOP_ITEM_PW.icon_path = Encoding.GetEncoding(936).GetString(br.ReadBytes(128)).Split(default(char))[0];
		gSHOP_ITEM_PW.ItemID = (int)br.ReadUInt32();
		gSHOP_ITEM_PW.Count = (int)br.ReadUInt32();
		for (int j = 0; j < 4; j++)
		{
			gSHOP_ITEM_PW.SaleOptions[j].Price = br.ReadUInt32();
			gSHOP_ITEM_PW.SaleOptions[j].ExpireDate = br.ReadUInt32();
			gSHOP_ITEM_PW.SaleOptions[j].Duration = br.ReadUInt32();
			if (VersionPW > PW_GSHOP_VERSION.PW_1_2_6)
			{
				gSHOP_ITEM_PW.SaleOptions[j].StartDate = br.ReadUInt32();
				gSHOP_ITEM_PW.SaleOptions[j].ControlType = br.ReadInt32();
				gSHOP_ITEM_PW.SaleOptions[j].Day = br.ReadUInt32();
				gSHOP_ITEM_PW.SaleOptions[j].Status = br.ReadUInt32();
				gSHOP_ITEM_PW.SaleOptions[j].Flags = br.ReadUInt32();
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156)
				{
					gSHOP_ITEM_PW.SaleOptions[j].MinVipLevel = br.ReadUInt32();
				}
			}
		}
		if (VersionPW == PW_GSHOP_VERSION.PW_1_2_6)
		{
			gSHOP_ITEM_PW.SaleOptions[0].Status = br.ReadUInt32();
		}
		gSHOP_ITEM_PW.description = Encoding.Unicode.GetString(br.ReadBytes(1024)).Split(default(char))[0].TrimEnd(default(char));
		gSHOP_ITEM_PW.name = Encoding.Unicode.GetString(br.ReadBytes(64)).Split(default(char))[0].TrimEnd(default(char));
		if (VersionPW > PW_GSHOP_VERSION.PW_1_4_2_v27)
		{
			gSHOP_ITEM_PW.GiftID = (int)br.ReadUInt32();
			gSHOP_ITEM_PW.GiftCount = (int)br.ReadUInt32();
			gSHOP_ITEM_PW.GiftDuration = br.ReadUInt32();
			if (VersionPW >= PW_GSHOP_VERSION.PW_1_4_4)
			{
				gSHOP_ITEM_PW.LogPrice = br.ReadUInt32();
			}
			if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
			{
				gSHOP_ITEM_PW.owner_npcs = new int[8];
				for (int k = 0; k < 8; k++)
				{
					gSHOP_ITEM_PW.owner_npcs[k] = (int)br.ReadUInt32();
				}
			}
			if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156)
			{
				gSHOP_ITEM_PW.BuyTimesLimit = br.ReadInt32();
				gSHOP_ITEM_PW.BuyTimesLimitMode = br.ReadInt32();
			}
			if (VersionPW >= PW_GSHOP_VERSION.PW_1_6_0 && VersionPW != PW_GSHOP_VERSION.PW_1_7_4)
			{
				gSHOP_ITEM_PW.tasks_id = br.ReadInt32();
				gSHOP_ITEM_PW.tasks_space = br.ReadInt32();
			}
			if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v181)
			{
				gSHOP_ITEM_PW.Occupation = br.ReadInt32();
			}
			if (VersionPW == PW_GSHOP_VERSION.PW_1_7_4)
			{
				gSHOP_ITEM_PW.reserved1 = br.ReadInt32();
				gSHOP_ITEM_PW.reserved2 = br.ReadInt32();
			}
			if (VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
			{
				gSHOP_ITEM_PW.reserved1 = br.ReadInt32();
				gSHOP_ITEM_PW.reserved2 = br.ReadInt32();
				gSHOP_ITEM_PW.reserved3 = br.ReadInt32();
				gSHOP_ITEM_PW.reserved4 = br.ReadInt32();
			}
			if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_9)
			{
				gSHOP_ITEM_PW.special_server_forbid = br.ReadInt32();
				gSHOP_ITEM_PW.in_green_shop = br.ReadByte();
				if (VersionPW == PW_GSHOP_VERSION.GSHOP_VERSION_9)
				{
					gSHOP_ITEM_PW.unk184 = br.ReadByte();
				}
			}
			if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_10)
			{
				gSHOP_ITEM_PW.add_trade_time = br.ReadInt32();
				gSHOP_ITEM_PW.reserved6 = br.ReadInt32();
			}
		}
		return gSHOP_ITEM_PW;
	}

	public static void WriteItem_PW(BinaryWriter bw, GSHOP_ITEM_PW item, PW_GSHOP_VERSION VersionPW)
	{
		if (item.SaleOptions == null)
		{
			item.SaleOptions = new SALE_OPTION[4];
		}
		if (item.SaleOptions.Length < 4)
		{
			SALE_OPTION[] array = new SALE_OPTION[4];
			for (int i = 0; i < item.SaleOptions.Length; i++)
			{
				array[i] = item.SaleOptions[i];
			}
			item.SaleOptions = array;
		}
		for (int j = 0; j < 4; j++)
		{
			if (item.SaleOptions[j] == null)
			{
				item.SaleOptions[j] = new SALE_OPTION();
			}
		}
		bw.Write(item.ID);
		bw.Write((int)item.CatIndex);
		bw.Write((int)item.SubCatIndex);
		bw.Write(GetBytesStatic(item.icon_path, 128, Encoding.GetEncoding(936)));
		bw.Write((uint)item.ItemID);
		bw.Write((uint)item.Count);
		int num = 0;
		do
		{
			bw.Write(item.SaleOptions[num].Price);
			bw.Write(item.SaleOptions[num].ExpireDate);
			bw.Write(item.SaleOptions[num].Duration);
			if (VersionPW > PW_GSHOP_VERSION.PW_1_2_6)
			{
				bw.Write(item.SaleOptions[num].StartDate);
				bw.Write(item.SaleOptions[num].ControlType);
				bw.Write(item.SaleOptions[num].Day);
				bw.Write(item.SaleOptions[num].Status);
				bw.Write(item.SaleOptions[num].Flags);
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156)
				{
					bw.Write(item.SaleOptions[num].MinVipLevel);
				}
			}
			num++;
		}
		while (num < 4);
		if (VersionPW == PW_GSHOP_VERSION.PW_1_2_6)
		{
			bw.Write(item.SaleOptions[0].Status);
		}
		bw.Write(GetBytesStatic(item.description, 1024, Encoding.Unicode));
		bw.Write(GetBytesStatic(item.name, 64, Encoding.Unicode));
		if (VersionPW <= PW_GSHOP_VERSION.PW_1_4_2_v27)
		{
			return;
		}
		bw.Write((uint)item.GiftID);
		bw.Write((uint)item.GiftCount);
		bw.Write(item.GiftDuration);
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_4_4)
		{
			bw.Write(item.LogPrice);
		}
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
		{
			if (item.owner_npcs == null || item.owner_npcs.Length != 8)
			{
				int[] array2 = new int[8];
				if (item.owner_npcs != null)
				{
					for (int k = 0; k < Math.Min(item.owner_npcs.Length, 8); k++)
					{
						array2[k] = item.owner_npcs[k];
					}
				}
				item.owner_npcs = array2;
			}
			for (int l = 0; l < 8; l++)
			{
				bw.Write((uint)item.owner_npcs[l]);
			}
		}
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156)
		{
			bw.Write(item.BuyTimesLimit);
			bw.Write(item.BuyTimesLimitMode);
		}
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_6_0 && VersionPW != PW_GSHOP_VERSION.PW_1_7_4)
		{
			bw.Write(item.tasks_id);
			bw.Write(item.tasks_space);
		}
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v181)
		{
			bw.Write(item.Occupation);
		}
		if (VersionPW == PW_GSHOP_VERSION.PW_1_7_4)
		{
			bw.Write(item.reserved1);
			bw.Write(item.reserved2);
		}
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
		{
			bw.Write(item.reserved1);
			bw.Write(item.reserved2);
			bw.Write(item.reserved3);
			bw.Write(item.reserved4);
		}
		if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_9)
		{
			bw.Write(item.special_server_forbid);
			bw.Write(item.in_green_shop);
			if (VersionPW == PW_GSHOP_VERSION.GSHOP_VERSION_9)
			{
				bw.Write(item.unk184);
			}
		}
		if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_10)
		{
			bw.Write(item.add_trade_time);
			bw.Write(item.reserved6);
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Load(string fn, PW_GSHOP_VERSION vPW, int gshop_index)
	{
		if (!string.IsNullOrWhiteSpace(fn) && File.Exists(fn) && (fn.EndsWith(".data") || fn.EndsWith(".bak") || fn.EndsWith(".udegshop")))
		{
			if (Game == GAMES.JD)
			{
				return false;
			}
			FileName = fn;
			FileLoaded = false;
			VersionPW = vPW;
			FileStream fileStream = null;
			BinaryReader binaryReader = null;
			try
			{
				fileStream = File.OpenRead(fn);
				binaryReader = new BinaryReader(fileStream);
				if (Game == GAMES.UNKNOWN_GAME)
				{
					DetectGame(binaryReader);
				}
				if (!IsExported)
				{
					switch (Game)
					{
					case GAMES.PW:
						TimeStamp = binaryReader.ReadUInt32();
						break;
					case GAMES.FW:
					{
						Stamp1 = binaryReader.ReadInt32();
						Stamp2 = binaryReader.ReadInt32();
						TimeStamp = binaryReader.ReadUInt32();
						int num = (Version = binaryReader.ReadInt32());
						if (num > 1000)
						{
							int num2 = num;
							global::RSGlobal.RSGlobal.ThrowExceptionG("Invalid version: " + num2);
						}
						break;
					}
					}
				}
				int num3 = (int)(ItemsCount = (uint)binaryReader.ReadInt32());
				if ((uint)num3 > 30000u)
				{
					uint num4 = (uint)num3;
					global::RSGlobal.RSGlobal.ThrowExceptionG("[GShop] Too many items: " + num4);
				}
				Items = new GSHOP_ITEM[ItemsCount];
				switch (Game)
				{
				case GAMES.PW:
				{
					if (VersionPW == PW_GSHOP_VERSION.AUTO)
					{
						DetectVersion_PW(binaryReader);
					}
					ReadItems_PW(binaryReader);
					if (!IsExported)
					{
						ReadCategories_PW(binaryReader);
					}
					((GSHOP_ITEM_PW)(EmptyItem = new GSHOP_ITEM_PW())).description = "";
					((GSHOP_ITEM_PW)EmptyItem).Version = VersionPW;
					((GSHOP_ITEM_PW)EmptyItem).GiftCount = 0;
					((GSHOP_ITEM_PW)EmptyItem).GiftDuration = 0u;
					((GSHOP_ITEM_PW)EmptyItem).LogPrice = 0u;
					((GSHOP_ITEM_PW)EmptyItem).BuyTimesLimit = 0;
					((GSHOP_ITEM_PW)EmptyItem).BuyTimesLimitMode = 0;
					((GSHOP_ITEM_PW)EmptyItem).CatIndex = 0u;
					((GSHOP_ITEM_PW)EmptyItem).SubCatIndex = 0u;
					((GSHOP_ITEM_PW)EmptyItem).icon_path = "surfaces\\百宝阁\\完美大礼包2大.dds";
					((GSHOP_ITEM_PW)EmptyItem).SaleOptions = new SALE_OPTION[4];
					for (int i = 0; i < 4; i++)
					{
						((GSHOP_ITEM_PW)EmptyItem).SaleOptions[i] = new SALE_OPTION();
					}
					((GSHOP_ITEM_PW)EmptyItem).Count = 1;
					((GSHOP_ITEM_PW)EmptyItem).Price = 100.0;
					((GSHOP_ITEM_PW)EmptyItem).name = "";
					((GSHOP_ITEM_PW)EmptyItem).ControlType = -1;
					if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
					{
						((GSHOP_ITEM_PW)EmptyItem).owner_npcs = new int[8];
					}
					if (VersionPW >= PW_GSHOP_VERSION.PW_1_6_0 && VersionPW != PW_GSHOP_VERSION.PW_1_7_4)
					{
						((GSHOP_ITEM_PW)EmptyItem).tasks_id = 0;
						((GSHOP_ITEM_PW)EmptyItem).tasks_space = 0;
					}
					if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v181)
					{
						((GSHOP_ITEM_PW)EmptyItem).Occupation = -1;
					}
					if (VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
					{
						((GSHOP_ITEM_PW)EmptyItem).reserved1 = 0;
						((GSHOP_ITEM_PW)EmptyItem).reserved2 = 0;
						((GSHOP_ITEM_PW)EmptyItem).reserved3 = 0;
						((GSHOP_ITEM_PW)EmptyItem).reserved4 = 0;
					}
					if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_9)
					{
						((GSHOP_ITEM_PW)EmptyItem).special_server_forbid = 0;
						((GSHOP_ITEM_PW)EmptyItem).in_green_shop = 0;
						if (VersionPW == PW_GSHOP_VERSION.GSHOP_VERSION_9)
						{
							((GSHOP_ITEM_PW)EmptyItem).unk184 = 0;
						}
					}
					if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_10)
					{
						((GSHOP_ITEM_PW)EmptyItem).add_trade_time = 0;
						((GSHOP_ITEM_PW)EmptyItem).reserved6 = 0;
					}
					break;
				}
				case GAMES.FW:
					ReadItems_FW(binaryReader);
					if (ItemsCount != 0)
					{
						EmptyItem = ((GSHOP_ITEM_FW)Items[0]).Clone();
					}
					else
					{
						EmptyItem = new GSHOP_ITEM();
					}
					break;
				}
				if (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
				{
					BinaryReader binaryReader2 = binaryReader;
					BytesAfterEndOfFile = binaryReader2.ReadBytes((int)(binaryReader2.BaseStream.Length - binaryReader.BaseStream.Position));
				}
				SortItemsByID();
				if (Game == GAMES.PW)
				{
					SetIdsFromIndexes();
				}
				string fileBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(FileName);
				if (gshop_index != 1 && !fileBaseName.EndsWith("1"))
				{
					if (gshop_index != 2 && !fileBaseName.EndsWith("2"))
					{
						ExtraGshopTypePlus = ReferenceType.NONE;
						ExtraGshopSubTypePlus = ReferenceSubType.NONE;
					}
					else
					{
						ExtraGshopTypePlus = ReferenceType.GSHOP_NPCS;
						ExtraGshopSubTypePlus = ReferenceSubType.GSHOP1_NPC_OWNER;
					}
				}
				else
				{
					ExtraGshopTypePlus = ReferenceType.ELEMENTS_MATTERS;
					ExtraGshopSubTypePlus = ReferenceSubType.GSHOP_NPC_OWNER;
				}
				FileLoaded = true;
			}
			catch (Exception ex)
			{
				if (ex.GetType() == typeof(ApplicationException))
				{
					object[] vars = new object[1] { ex.Message };
					TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
				}
				else
				{
					object[] vars2 = new object[1] { ex.Message };
					TextStorage.TEXTS.ShowMessage(326, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars2);
				}
				FileLoaded = false;
			}
			finally
			{
				binaryReader.Close();
				fileStream.Close();
			}
			GC.KeepAlive(this);
			return FileLoaded;
		}
		GC.KeepAlive(this);
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Load(string fn, int gshop_index)
	{
		return Load(fn, PW_GSHOP_VERSION.AUTO, gshop_index);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Load(string fn)
	{
		return Load(fn, PW_GSHOP_VERSION.AUTO, 0);
	}

	public void DetectVersion_PW(BinaryReader br)
	{
		if (IsExported)
		{
			return;
		}
		if (ItemsCount != 0)
		{
			if (TryToReadItems(CommonStorage.AParams.PWGShopDefaultVersion, br))
			{
				GC.KeepAlive(this);
				return;
			}
			List<PW_GSHOP_VERSION> list = new List<PW_GSHOP_VERSION>(new PW_GSHOP_VERSION[13]
			{
				PW_GSHOP_VERSION.PW_1_5_5_v156,
				PW_GSHOP_VERSION.PW_1_5_3,
				PW_GSHOP_VERSION.PW_1_4_4,
				PW_GSHOP_VERSION.PW_1_2_6,
				PW_GSHOP_VERSION.PW_1_4_2_v29,
				PW_GSHOP_VERSION.PW_1_4_2_v29,
				PW_GSHOP_VERSION.PW_1_4_2_v27,
				PW_GSHOP_VERSION.PW_1_5_5_v181,
				PW_GSHOP_VERSION.PW_1_6_0,
				PW_GSHOP_VERSION.PW_1_7_4,
				PW_GSHOP_VERSION.PW_1_7_6,
				PW_GSHOP_VERSION.GSHOP_VERSION_9,
				PW_GSHOP_VERSION.GSHOP_VERSION_10
			});
			list.Remove(CommonStorage.AParams.PWGShopDefaultVersion);
			if (FileName.EndsWith("gshop2.data") || FileName.EndsWith("gshop3.data"))
			{
				list.Insert(0, PW_GSHOP_VERSION.PW_1_5_5_v156);
				list.Insert(1, PW_GSHOP_VERSION.PW_1_5_5_v181);
				list.Insert(2, PW_GSHOP_VERSION.PW_1_6_0);
				list.Insert(3, PW_GSHOP_VERSION.PW_1_7_4);
				list.Insert(4, PW_GSHOP_VERSION.PW_1_7_6);
				list.Insert(5, PW_GSHOP_VERSION.GSHOP_VERSION_9);
				list.Insert(6, PW_GSHOP_VERSION.GSHOP_VERSION_10);
				list = new List<PW_GSHOP_VERSION>(new HashSet<PW_GSHOP_VERSION>(list));
			}
			List<PW_GSHOP_VERSION>.Enumerator enumerator = list.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					PW_GSHOP_VERSION current = enumerator.Current;
					if (TryToReadItems(current, br))
					{
						GC.KeepAlive(this);
						return;
					}
				}
				while (enumerator.MoveNext());
			}
		}
		VersionPW = CommonStorage.AParams.PWGShopDefaultVersion;
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryToReadItems(PW_GSHOP_VERSION ver, BinaryReader br)
	{
		VersionPW = ver;
		long position = br.BaseStream.Position;
		uint itemsCount = ItemsCount;
		uint num = ((100 < itemsCount) ? 100u : itemsCount);
		uint num2 = 0u;
		try
		{
			bool result;
			try
			{
				uint num3 = 0u;
				while (num3 < num)
				{
					GSHOP_ITEM_PW gSHOP_ITEM_PW = ReadItem_PW(br, VersionPW);
					if (gSHOP_ITEM_PW.CatIndex <= 9999 && gSHOP_ITEM_PW.SubCatIndex <= 9999 && Math.Abs(gSHOP_ITEM_PW.BuyTimesLimitMode) <= 10)
					{
						int itemID = gSHOP_ITEM_PW.ItemID;
						if (itemID > 0 && itemID <= 1000000)
						{
							goto IL_00a7;
						}
					}
					num2++;
					goto IL_00a7;
					IL_00a7:
					uint num4 = ((num < 2) ? num : 2u);
					if (num2 < num4)
					{
						num3++;
						continue;
					}
					br.BaseStream.Position = position;
					return false;
				}
				if (!IsExported)
				{
					ReadCategories_PW(br);
				}
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				result = false;
			}
			return result;
		}
		finally
		{
			br.BaseStream.Position = position;
		}
	}

	public void DetectGame(BinaryReader br)
	{
		switch (br.ReadInt32())
		{
		case 1:
			Game = GAMES.PW;
			IsExported = true;
			break;
		case 2:
			switch (Game = (GAMES)br.ReadInt32())
			{
			case GAMES.PW:
				VersionPW = (PW_GSHOP_VERSION)br.ReadInt32();
				break;
			case GAMES.FW:
				Version = br.ReadInt32();
				break;
			}
			IsExported = true;
			break;
		default:
			if (br.ReadUInt32() < 50000)
			{
				Game = GAMES.PW;
			}
			else
			{
				Game = GAMES.FW;
			}
			br.BaseStream.Position = 0L;
			break;
		}
		GC.KeepAlive(this);
	}

	public void Save(string FileName, PW_GSHOP_VERSION ToVersion)
	{
		CStorage.CreateBackup(FileName);
		FileStream fileStream = new FileStream(FileName, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		switch (Game)
		{
		case GAMES.PW:
			binaryWriter.Write(TimeStamp);
			break;
		case GAMES.FW:
			binaryWriter.Write(Stamp1);
			binaryWriter.Write(Stamp2);
			binaryWriter.Write(TimeStamp);
			binaryWriter.Write(Version);
			break;
		}
		binaryWriter.Write(Items.Length);
		switch (Game)
		{
		case GAMES.PW:
		{
			int num = 0;
			GSHOP_ITEM[] items = Items;
			if (0 < (nint)items.LongLength)
			{
				do
				{
					WriteItem_PW(binaryWriter, (GSHOP_ITEM_PW)items[num], ToVersion);
					num++;
					items = Items;
				}
				while (num < (nint)items.LongLength);
			}
			WriteCategories_PW(binaryWriter);
			break;
		}
		case GAMES.FW:
			WriteItems_FW(binaryWriter);
			break;
		}
		byte[] bytesAfterEndOfFile = BytesAfterEndOfFile;
		if (bytesAfterEndOfFile != null)
		{
			binaryWriter.Write(bytesAfterEndOfFile);
		}
		binaryWriter.Close();
		fileStream.Close();
		GC.KeepAlive(this);
	}

	public void Save()
	{
		Save(FileName, VersionPW);
	}

	public string GetSevName()
	{
		string fileBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(FileName);
		string result;
		if (fileBaseName.Length > 0 && global::RSGlobal.RSGlobal.IsUIntFast(fileBaseName.Substring(fileBaseName.Length - 1)))
		{
			string text = ".data";
			int startIndex = fileBaseName.Length - 1;
			string text2 = "gshopsev";
			result = string.Concat(string.Concat(global::RSGlobal.RSGlobal.GetFileDir(FileName) + text2, fileBaseName.Substring(startIndex)), text);
		}
		else
		{
			string text3 = "gshopsev.data";
			result = global::RSGlobal.RSGlobal.GetFileDir(FileName) + text3;
		}
		GC.KeepAlive(this);
		return result;
	}

	public string SaveToSev(string fn_sev)
	{
		if (string.IsNullOrWhiteSpace(fn_sev))
		{
			fn_sev = GetSevName();
		}
		CStorage.CreateBackup(fn_sev);
		FileStream fileStream = new FileStream(fn_sev, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		binaryWriter.Write(TimeStamp);
		binaryWriter.Write(Items.Length);
		WriteItems_PW_Sev(binaryWriter);
		binaryWriter.Close();
		fileStream.Close();
		GC.KeepAlive(this);
		return fn_sev;
	}

	public void ReadCategories_PW(BinaryReader br)
	{
		Categories = new Category[8];
		int num = 0;
		do
		{
			Categories[num] = new Category();
			Categories[num].name = Encoding.Unicode.GetString(br.ReadBytes(128)).TrimEnd(default(char)).Split(new string[1] { "\0" }, StringSplitOptions.RemoveEmptyEntries)
				.FirstOrDefault();
			if (Categories[num].name == null)
			{
				Categories[num].name = "";
			}
			Categories[num].SubCatsCount = br.ReadUInt32();
			Category category = Categories[num];
			if (category.SubCatsCount > 999)
			{
				category.SubCatsCount = 0u;
			}
			Category category2 = Categories[num];
			category2.SubCats = new string[category2.SubCatsCount];
			int num2 = 0;
			if (0 < (int)Categories[num].SubCatsCount)
			{
				do
				{
					Categories[num].SubCats[num2] = Encoding.Unicode.GetString(br.ReadBytes(128)).Split(new string[1] { "\0" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
					num2++;
				}
				while (num2 < (int)Categories[num].SubCatsCount);
			}
			num++;
		}
		while (num < 8);
		GC.KeepAlive(this);
	}

	public void WriteCategories_PW(BinaryWriter bw)
	{
		if (Categories == null || Categories.Length != 8)
		{
			Categories = new Category[8];
		}
		for (int i = 0; i < 8; i++)
		{
			if (Categories[i] == null)
			{
				Categories[i] = new Category();
				Categories[i].name = "";
				Categories[i].SubCats = new string[0];
			}
			else if (Categories[i].SubCats == null)
			{
				Categories[i].SubCats = new string[0];
			}
		}
		int num = 0;
		Category[] categories = Categories;
		do
		{
			bw.Write(GetBytes(Categories[num].name, 128, Encoding.Unicode));
			bw.Write((uint)Categories[num].SubCats.Length);
			int num2 = 0;
			categories = Categories;
			string[] subCats = categories[num].SubCats;
			if (0 < (nint)subCats.LongLength)
			{
				do
				{
					bw.Write(subCats[num2].GetBytesFromString(128, Encoding.Unicode));
					num2++;
					categories = Categories;
					subCats = categories[num].SubCats;
				}
				while (num2 < (nint)subCats.LongLength);
			}
			num++;
		}
		while (num < 8);
		GC.KeepAlive(this);
	}

	public byte[] GetBytes(string str, int l, Encoding e)
	{
		str = str.Split(default(char))[0];
		byte[] array = new byte[l];
		if (e.GetByteCount(str) > l)
		{
			Array.Copy(e.GetBytes(str), 0, array, 0, l);
		}
		else
		{
			Array.Copy(e.GetBytes(str), array, e.GetByteCount(str));
		}
		return array;
	}

	public void WriteItems_FW(BinaryWriter bw)
	{
		int num = 0;
		GSHOP_ITEM[] items = Items;
		if (0 < (nint)items.LongLength)
		{
			do
			{
				GSHOP_ITEM_FW gSHOP_ITEM_FW = (GSHOP_ITEM_FW)items[num];
				WriteItem_FW(bw, gSHOP_ITEM_FW, gSHOP_ITEM_FW.ID, Version);
				num++;
				items = Items;
			}
			while (num < (nint)items.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void AddNewItem(int ItemID)
	{
		Array.Resize(ref Items, (int)((nint)Items.LongLength + 1));
		int num = (int)((nint)Items.LongLength - 1);
		switch (Game)
		{
		case GAMES.PW:
			Items[num] = ((GSHOP_ITEM_PW)EmptyItem).Clone();
			break;
		case GAMES.FW:
			Items[num] = ((GSHOP_ITEM_FW)EmptyItem).Clone();
			break;
		}
		Items[num].ID = GetUniqueID();
		Items[num].ItemID = ItemID;
	}

	public void AddItem(GSHOP_ITEM Item)
	{
		Item.ID = GetUniqueID();
		Array.Resize(ref Items, (int)((nint)Items.LongLength + 1));
		GSHOP_ITEM[] items = Items;
		items[(nint)items.LongLength - 1] = Item;
		if (Game != GAMES.PW)
		{
			return;
		}
		GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)Item;
		if (gSHOP_ITEM_PW.SaleOptions == null)
		{
			gSHOP_ITEM_PW.SaleOptions = new SALE_OPTION[4];
			for (int i = 0; i < 4; i++)
			{
				gSHOP_ITEM_PW.SaleOptions[i] = new SALE_OPTION();
			}
		}
		else
		{
			for (int j = 0; j < gSHOP_ITEM_PW.SaleOptions.Length && j < 4; j++)
			{
				if (gSHOP_ITEM_PW.SaleOptions[j] == null)
				{
					gSHOP_ITEM_PW.SaleOptions[j] = new SALE_OPTION();
				}
			}
		}
		if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_3 && (gSHOP_ITEM_PW.owner_npcs == null || gSHOP_ITEM_PW.owner_npcs.Length != 8))
		{
			gSHOP_ITEM_PW.owner_npcs = new int[8];
		}
	}

	public GSHOP_ITEM AddItem(int SourceIndex)
	{
		Array.Resize(ref Items, (int)((nint)Items.LongLength + 1));
		GSHOP_ITEM[] items = Items;
		ref GSHOP_ITEM reference = ref items[(nint)items.LongLength - 1];
		switch (Game)
		{
		case GAMES.PW:
			reference = ((GSHOP_ITEM_PW)items[SourceIndex]).Clone();
			break;
		case GAMES.FW:
			reference = ((GSHOP_ITEM_FW)items[SourceIndex]).Clone();
			break;
		}
		reference.ID = GetUniqueID();
		return reference;
	}

	public int DeleteItem(int Index)
	{
		GSHOP_ITEM[] items = Items;
		int iD = items[Index].ID;
		GSHOP_ITEM[] array = new GSHOP_ITEM[(nint)items.LongLength - 1];
		Array.Copy(items, 0, array, 0, Index);
		GSHOP_ITEM[] items2 = Items;
		Array.Copy(items2, Index + 1, array, Index, (int)((nint)items2.LongLength - Index - 1));
		Items = array;
		return iD;
	}

	public void ReadItems_FW(BinaryReader br)
	{
		uint num = 0u;
		if (0 >= ItemsCount)
		{
			return;
		}
		do
		{
			GSHOP_ITEM_FW gSHOP_ITEM_FW = new GSHOP_ITEM_FW();
			gSHOP_ITEM_FW.ID = br.ReadInt32();
			gSHOP_ITEM_FW.name = Encoding.Unicode.GetString(br.ReadBytes(64)).Split(default(char))[0];
			gSHOP_ITEM_FW.FileIcon = br.ReadInt32();
			gSHOP_ITEM_FW.ItemID = br.ReadInt32();
			gSHOP_ITEM_FW.Count = br.ReadInt32();
			gSHOP_ITEM_FW.IsHide = br.ReadUInt32();
			gSHOP_ITEM_FW.CanGetConsumeScore = br.ReadUInt32();
			if (Version > 184)
			{
				gSHOP_ITEM_FW.uint_0 = (uint)br.ReadInt32();
			}
			gSHOP_ITEM_FW.GiftID = br.ReadInt32();
			gSHOP_ITEM_FW.GiftRate = br.ReadSingle();
			gSHOP_ITEM_FW.BuyTypeMask = br.ReadUInt32();
			gSHOP_ITEM_FW.price = br.ReadInt32();
			gSHOP_ITEM_FW.ExpireDate = br.ReadUInt32();
			gSHOP_ITEM_FW.ext_search = br.ReadBytes(32);
			gSHOP_ITEM_FW.NewItemIndex = br.ReadUInt32();
			gSHOP_ITEM_FW.SellBeginTime = br.ReadUInt32();
			gSHOP_ITEM_FW.SellEndTime = br.ReadUInt32();
			gSHOP_ITEM_FW.DiscountBeginTime = br.ReadUInt32();
			gSHOP_ITEM_FW.DiscountEndTime = br.ReadUInt32();
			gSHOP_ITEM_FW.DiscountPrice = br.ReadInt32();
			gSHOP_ITEM_FW.LogoIcon = br.ReadInt32();
			gSHOP_ITEM_FW.PreviewBackgroundPic = br.ReadInt32();
			gSHOP_ITEM_FW.PreviewPriority = br.ReadInt32();
			gSHOP_ITEM_FW.DiscountItemShowIndex = br.ReadUInt32();
			gSHOP_ITEM_FW.PriorityPreviewModel = br.ReadInt32();
			if (Version >= 192)
			{
				gSHOP_ITEM_FW.LimitTimesTaskId = (uint)br.ReadInt32();
			}
			Items[num] = gSHOP_ITEM_FW;
			num++;
		}
		while (num < ItemsCount);
	}

	public void ReadItems_PW(BinaryReader br)
	{
		uint num = 0u;
		if (0 < ItemsCount)
		{
			do
			{
				Items[num] = ReadItem_PW(br, VersionPW);
				num++;
			}
			while (num < ItemsCount);
		}
	}

	public void WriteItems_PW_Sev(BinaryWriter bw)
	{
		int num = 0;
		GSHOP_ITEM[] items = Items;
		if (0 < (nint)items.LongLength)
		{
			do
			{
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num];
				bw.Write(num);
				bw.Write(gSHOP_ITEM_PW.CatIndex);
				bw.Write(gSHOP_ITEM_PW.SubCatIndex);
				bw.Write(gSHOP_ITEM_PW.ItemID);
				bw.Write(gSHOP_ITEM_PW.Count);
				int num2 = 0;
				do
				{
					if (VersionPW < PW_GSHOP_VERSION.PW_1_5_5_v156)
					{
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Price);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].ExpireDate);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Duration);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].StartDate);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].ControlType);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Day);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Status);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Flags);
					}
					else
					{
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Price);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].ExpireDate);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Duration);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].StartDate);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].ControlType);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Day);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Status);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].Flags);
						bw.Write(gSHOP_ITEM_PW.SaleOptions[num2].MinVipLevel);
					}
					num2++;
				}
				while (num2 < 4);
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_4_4)
				{
					bw.Write(gSHOP_ITEM_PW.GiftID);
					bw.Write(gSHOP_ITEM_PW.GiftCount);
					bw.Write(gSHOP_ITEM_PW.GiftDuration);
					bw.Write(gSHOP_ITEM_PW.LogPrice);
				}
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
				{
					if (gSHOP_ITEM_PW.owner_npcs == null)
					{
						gSHOP_ITEM_PW.owner_npcs = new int[8];
					}
					int num3 = 0;
					do
					{
						bw.Write(gSHOP_ITEM_PW.owner_npcs[num3]);
						num3++;
					}
					while (num3 < 8);
				}
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156)
				{
					bw.Write(gSHOP_ITEM_PW.BuyTimesLimit);
					bw.Write(gSHOP_ITEM_PW.BuyTimesLimitMode);
				}
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_6_0 && VersionPW != PW_GSHOP_VERSION.PW_1_7_4)
				{
					bw.Write(gSHOP_ITEM_PW.tasks_id);
					bw.Write(gSHOP_ITEM_PW.tasks_space);
				}
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v181)
				{
					bw.Write(gSHOP_ITEM_PW.Occupation);
				}
				if (VersionPW == PW_GSHOP_VERSION.PW_1_7_4)
				{
					bw.Write(gSHOP_ITEM_PW.reserved1);
					bw.Write(gSHOP_ITEM_PW.reserved2);
				}
				if (VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
				{
					bw.Write(gSHOP_ITEM_PW.reserved1);
					bw.Write(gSHOP_ITEM_PW.reserved2);
					bw.Write(gSHOP_ITEM_PW.reserved3);
					bw.Write(gSHOP_ITEM_PW.reserved4);
				}
				if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_9)
				{
					bw.Write(gSHOP_ITEM_PW.special_server_forbid);
					bw.Write(gSHOP_ITEM_PW.in_green_shop);
					if (VersionPW == PW_GSHOP_VERSION.GSHOP_VERSION_9)
					{
						bw.Write(gSHOP_ITEM_PW.unk184);
					}
				}
				if (VersionPW >= PW_GSHOP_VERSION.GSHOP_VERSION_10)
				{
					bw.Write(gSHOP_ITEM_PW.add_trade_time);
					bw.Write(gSHOP_ITEM_PW.reserved6);
				}
				num++;
				items = Items;
			}
			while (num < (nint)items.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void SetIdsFromIndexes()
	{
		int num = 0;
		GSHOP_ITEM[] items = Items;
		if (0 < (nint)items.LongLength)
		{
			do
			{
				items[num].ID = num;
				num++;
				items = Items;
			}
			while (num < (nint)items.LongLength);
		}
	}

	public int GetUniqueID()
	{
		HashSet<int> hashSet = new HashSet<int>(Items.Length);
		int num = 0;
		GSHOP_ITEM[] items = Items;
		if (0 < (nint)items.LongLength)
		{
			do
			{
				hashSet.Add(items[num].ID);
				num++;
				items = Items;
			}
			while (num < (nint)items.LongLength);
		}
		int num2 = (int)((nint)Items.LongLength - 1);
		if (hashSet.Contains(num2))
		{
			do
			{
				num2++;
			}
			while (hashSet.Contains(num2));
		}
		GC.KeepAlive(this);
		return num2;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(int id)
	{
		int num = 0;
		GSHOP_ITEM[] items = Items;
		int num2 = items.Length;
		if (0 < num2)
		{
			do
			{
				if (id != items[num].ID)
				{
					num++;
					continue;
				}
				return false;
			}
			while (num < num2);
		}
		return true;
	}

	public string GetItemCategory(GSHOP_ITEM_PW Item)
	{
		string text = "NOT FOUND!";
		string text2 = text;
		string text3 = text;
		Category[] categories = Categories;
		uint catIndex = Item.CatIndex;
		if ((nuint)(int)catIndex < (nuint)categories.LongLength)
		{
			text2 = categories[catIndex].name;
			string[] subCats = Categories[Item.CatIndex].SubCats;
			uint subCatIndex = Item.SubCatIndex;
			if ((nuint)(int)subCatIndex < (nuint)subCats.LongLength)
			{
				text3 = subCats[subCatIndex];
			}
		}
		string result = string.Concat(text2 + " :: ", text3);
		GC.KeepAlive(this);
		return result;
	}

	public string GetItemCategory(int Index)
	{
		if (Game == GAMES.FW)
		{
			return "FW";
		}
		return GetItemCategory((GSHOP_ITEM_PW)Items[Index]);
	}

	public void DeleteSubCat(uint CatIndex, uint SubCatIndex)
	{
		Categories[CatIndex].SubCats = global::RSGlobal.RSGlobal.RemoveArrayElement(Categories[CatIndex].SubCats, (int)SubCatIndex);
		Categories[CatIndex].SubCatsCount--;
		int num = 0;
		GSHOP_ITEM[] items = Items;
		if (0 >= (nint)items.LongLength)
		{
			return;
		}
		do
		{
			GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num];
			if (gSHOP_ITEM_PW.CatIndex == CatIndex)
			{
				uint subCatIndex = gSHOP_ITEM_PW.SubCatIndex;
				if (subCatIndex > SubCatIndex)
				{
					gSHOP_ITEM_PW.SubCatIndex = subCatIndex - 1;
				}
			}
			num++;
			items = Items;
		}
		while (num < (nint)items.LongLength);
	}

	public void ExchangeSubCats(uint Cat1, uint SubCat1, uint Cat2, uint SubCat2, [MarshalAs(UnmanagedType.U1)] bool IsExchange)
	{
		if (IsExchange)
		{
			Category[] categories = Categories;
			string[] subCats = categories[Cat1].SubCats;
			string text = subCats[SubCat1];
			subCats[SubCat1] = categories[Cat2].SubCats[SubCat2];
			Categories[Cat2].SubCats[SubCat2] = text;
			int num = 0;
			GSHOP_ITEM[] items = Items;
			if (0 >= (nint)items.LongLength)
			{
				return;
			}
			do
			{
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num];
				uint catIndex = gSHOP_ITEM_PW.CatIndex;
				if (catIndex != Cat1 || gSHOP_ITEM_PW.SubCatIndex != SubCat1)
				{
					if (catIndex == Cat2 && gSHOP_ITEM_PW.SubCatIndex == SubCat2)
					{
						gSHOP_ITEM_PW.CatIndex = Cat1;
						gSHOP_ITEM_PW.SubCatIndex = SubCat1;
					}
				}
				else
				{
					gSHOP_ITEM_PW.CatIndex = Cat2;
					gSHOP_ITEM_PW.SubCatIndex = SubCat2;
				}
				num++;
				items = Items;
			}
			while (num < (nint)items.LongLength);
			return;
		}
		Category[] categories2 = Categories;
		categories2[Cat2].SubCats[SubCat2] = categories2[Cat1].SubCats[SubCat1];
		int num2 = 0;
		GSHOP_ITEM[] items2 = Items;
		if (0 < (nint)items2.LongLength)
		{
			do
			{
				GSHOP_ITEM_PW gSHOP_ITEM_PW2 = (GSHOP_ITEM_PW)items2[num2];
				if (gSHOP_ITEM_PW2.CatIndex == Cat1 && gSHOP_ITEM_PW2.SubCatIndex == SubCat1)
				{
					gSHOP_ITEM_PW2.CatIndex = Cat2;
					gSHOP_ITEM_PW2.SubCatIndex = SubCat2;
				}
				num2++;
				items2 = Items;
			}
			while (num2 < (nint)items2.LongLength);
		}
		DeleteSubCat(Cat1, SubCat1);
	}

	public void ExchangeCats(uint Cat1, uint Cat2)
	{
		Category[] categories = Categories;
		Category category = categories[Cat1];
		categories[Cat1] = categories[Cat2];
		Categories[Cat2] = category;
		int num = 0;
		GSHOP_ITEM[] items = Items;
		if (0 >= (nint)items.LongLength)
		{
			return;
		}
		do
		{
			GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num];
			uint catIndex = gSHOP_ITEM_PW.CatIndex;
			if (catIndex != Cat1)
			{
				if (catIndex == Cat2)
				{
					gSHOP_ITEM_PW.CatIndex = Cat1;
				}
			}
			else
			{
				gSHOP_ITEM_PW.CatIndex = Cat2;
			}
			num++;
			items = Items;
		}
		while (num < (nint)items.LongLength);
	}

	public int GetCatItemsCount(uint CatIndex, uint SubCatIndex)
	{
		if (CatIndex == uint.MaxValue)
		{
			return Items.Length;
		}
		int num = 0;
		int num2 = 0;
		GSHOP_ITEM[] items = Items;
		int num3 = items.Length;
		if (0 < num3)
		{
			do
			{
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num2];
				if (gSHOP_ITEM_PW.CatIndex == CatIndex && (gSHOP_ITEM_PW.SubCatIndex == SubCatIndex || SubCatIndex == uint.MaxValue))
				{
					num++;
				}
				num2++;
			}
			while (num2 < num3);
		}
		return num;
	}

	public int[] MoveItemsToFirstPlace(int[] ItemsIndicies, int FirstItemIndex)
	{
		int num = 0;
		if (0 < (nint)ItemsIndicies.LongLength)
		{
			do
			{
				int num2 = ItemsIndicies[num];
				if (num2 > FirstItemIndex + num)
				{
					int num3 = num2 - 1;
					do
					{
						GSHOP_ITEM[] items = Items;
						GSHOP_ITEM gSHOP_ITEM = items[num2];
						items[num2] = items[num3];
						Items[num3] = gSHOP_ITEM;
						num2--;
						num3--;
					}
					while (num2 > FirstItemIndex + num);
				}
				num++;
			}
			while (num < (nint)ItemsIndicies.LongLength);
		}
		int endval = (int)((nint)ItemsIndicies.LongLength - 1);
		int[] result = global::RSGlobal.RSGlobal.IntArray(0, endval, 1);
		GC.KeepAlive(this);
		return result;
	}

	public void MoveItemsToLastPlace(int[] ItemsIndices, int LastItemIndex)
	{
		Array.Reverse(ItemsIndices);
		int num = 0;
		if (0 >= (nint)ItemsIndices.LongLength)
		{
			return;
		}
		int num2 = LastItemIndex;
		do
		{
			int num3 = ItemsIndices[num];
			if (num3 < num2)
			{
				int num4 = num3 + 1;
				do
				{
					GSHOP_ITEM[] items = Items;
					GSHOP_ITEM gSHOP_ITEM = items[num3];
					items[num3] = items[num4];
					Items[num4] = gSHOP_ITEM;
					num3++;
					num4++;
				}
				while (num3 < num2);
			}
			num++;
			num2--;
		}
		while (num < (nint)ItemsIndices.LongLength);
	}

	public int[] MoveItems(int[] SelectedRowsIndicies, int PosOffset, DataGridViewRowCollection Rows)
	{
		int[] array = global::RSGlobal.RSGlobal.CloneArray(SelectedRowsIndicies);
		List<int> list = new List<int>(array.Length);
		int num = Math.Sign(PosOffset);
		if (num == 1)
		{
			Array.Reverse(array);
		}
		int num2 = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				int num3 = array[num2];
				int num4 = (int)Rows[num3].Tag;
				int num5 = 0;
				if (0 < Math.Abs(PosOffset))
				{
					int num6 = num3 + num;
					do
					{
						int num7 = (int)Rows[num6].Tag;
						GSHOP_ITEM[] items = Items;
						GSHOP_ITEM gSHOP_ITEM = items[num4];
						items[num4] = items[num7];
						Items[num7] = gSHOP_ITEM;
						num4 = num7;
						num5++;
						num6 = num + num6;
					}
					while (num5 < Math.Abs(PosOffset));
				}
				list.Add(num4);
				num2++;
			}
			while (num2 < (nint)array.LongLength);
		}
		int[] array2 = list.ToArray();
		Array.Sort(array2);
		GC.KeepAlive(this);
		return array2;
	}

	public int GetItemPosInCat(int ItemIndex, int CatIndex, int SubCatIndex)
	{
		int num = 1;
		int num2 = 0;
		GSHOP_ITEM[] items = Items;
		int num3 = items.Length;
		if (0 < num3)
		{
			do
			{
				if (num2 != ItemIndex)
				{
					GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num2];
					if (gSHOP_ITEM_PW.CatIndex == (uint)CatIndex && (SubCatIndex < 0 || gSHOP_ITEM_PW.SubCatIndex == (uint)SubCatIndex))
					{
						num++;
					}
					num2++;
					continue;
				}
				return num;
			}
			while (num2 < num3);
		}
		return num;
	}

	public void SortItemsByID()
	{
		int num = Items.Length;
		GSHOP_ITEM[] array = new GSHOP_ITEM[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				object obj = null;
				int num3 = 0;
				int num4 = 0;
				GSHOP_ITEM[] items = Items;
				int num5 = items.Length;
				if (0 < num5)
				{
					do
					{
						GSHOP_ITEM gSHOP_ITEM = items[num4];
						if (gSHOP_ITEM != null && (obj == null || gSHOP_ITEM.ID < (int)obj))
						{
							obj = gSHOP_ITEM.ID;
							num3 = num4;
						}
						num4++;
					}
					while (num4 < num5);
				}
				array[num2] = items[num3];
				Items[num3] = null;
				num2++;
			}
			while (num2 < (nint)Items.LongLength);
		}
		Items = array;
	}

	public void ReorderItems(int[] indices)
	{
		int num = Items.Length;
		GSHOP_ITEM[] array = new GSHOP_ITEM[num];
		int num2 = 0;
		int num3 = 0;
		if (0 < num)
		{
			do
			{
				if (indices == null || indices.Length == 0 || Array.IndexOf(indices, num3) <= -1)
				{
					array[num3] = Items[num3];
				}
				else
				{
					array[num3] = Items[indices[num2]];
					num2++;
				}
				num3++;
			}
			while (num3 < (nint)Items.LongLength);
		}
		Items = array;
	}

	public int ReplaceItemID(int oldid, int newid)
	{
		int num = 0;
		GSHOP_ITEM[] items = Items;
		int num2 = 0;
		if (0 < (nint)items.LongLength)
		{
			do
			{
				GSHOP_ITEM gSHOP_ITEM = items[num2];
				if (gSHOP_ITEM.ItemID == oldid)
				{
					gSHOP_ITEM.ItemID = newid;
					num++;
				}
				if (gSHOP_ITEM.GiftID == oldid)
				{
					gSHOP_ITEM.GiftID = newid;
					num++;
				}
				num2++;
			}
			while (num2 < (nint)items.LongLength);
			if (num > 0)
			{
				FileChanged = true;
			}
		}
		return num;
	}

	public int ReplaceNpcID(int oldid, int newid)
	{
		if (VersionPW < PW_GSHOP_VERSION.PW_1_5_3)
		{
			return 0;
		}
		int num = 0;
		GSHOP_ITEM[] items = Items;
		int num2 = 0;
		if (0 < (nint)items.LongLength)
		{
			do
			{
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)items[num2];
				int num3 = 0;
				int[] owner_npcs = gSHOP_ITEM_PW.owner_npcs;
				if (0 < (nint)owner_npcs.LongLength)
				{
					do
					{
						if (owner_npcs[num3] == oldid)
						{
							owner_npcs[num3] = newid;
							num++;
						}
						num3++;
						owner_npcs = gSHOP_ITEM_PW.owner_npcs;
					}
					while (num3 < (nint)owner_npcs.LongLength);
				}
				num2++;
			}
			while (num2 < (nint)items.LongLength);
			if (num > 0)
			{
				FileChanged = true;
			}
		}
		return num;
	}

	public void UpdateReferences(ELEMENTS_REFERENCES References)
	{
		if (!FileLoaded)
		{
			return;
		}
		int num = ((Game == GAMES.PW && VersionPW >= PW_GSHOP_VERSION.PW_1_5_3) ? 1 : 0);
		bool flag = (byte)num != 0;
		ReferenceType extraGshopTypePlus = ExtraGshopTypePlus;
		ReferenceType refType = extraGshopTypePlus + 3;
		ReferenceType refType2 = extraGshopTypePlus + 4;
		ELEMENTS_IDS_REFERENCES eLEMENTS_IDS_REFERENCES = References.NewRefs(refType);
		ELEMENTS_IDS_REFERENCES eLEMENTS_IDS_REFERENCES2 = References.NewRefs(refType2);
		int num2 = 0;
		GSHOP_ITEM[] items = Items;
		if (0 < (nint)items.LongLength)
		{
			INDICES indices = default(INDICES);
			REFERENCE_TYPE_EX refType3 = default(REFERENCE_TYPE_EX);
			INDICES ind = default(INDICES);
			INDICES ind2 = default(INDICES);
			INDICES ind3 = default(INDICES);
			do
			{
				ref GSHOP_ITEM reference = ref items[num2];
				string text = reference.sName;
				double num3 = 0.0;
				switch (Game)
				{
				case GAMES.FW:
					num3 = ((GSHOP_ITEM_FW)reference).Price;
					break;
				case GAMES.PW:
				{
					num3 = ((GSHOP_ITEM_PW)reference).Price;
					string itemCategory = GetItemCategory((GSHOP_ITEM_PW)reference);
					string text2 = ")";
					text = string.Concat(text, string.Concat(" (" + itemCategory, text2));
					break;
				}
				}
				indices.a = num2;
				object val = num3;
				GSHOP_ITEM gSHOP_ITEM = reference;
				object val2 = gSHOP_ITEM.Count;
				int itemID = gSHOP_ITEM.ItemID;
				refType3.DataFileType = eLEMENTS_IDS_REFERENCES.DataFileType;
				refType3.SectionType = eLEMENTS_IDS_REFERENCES.RefSectionType;
				refType3.SubType = ExtraGshopSubTypePlus + 3;
				REFERENCE_ENTRY entry = new REFERENCE_ENTRY(null, indices, null, num2, text, val2, val);
				eLEMENTS_IDS_REFERENCES.AddReference(refType3, itemID, entry);
				if (Game == GAMES.PW)
				{
					ind.a = num2;
					GSHOP_ITEM gSHOP_ITEM2 = reference;
					eLEMENTS_IDS_REFERENCES.AddRef(ExtraGshopSubTypePlus + 4, null, ind, null, num2, text, gSHOP_ITEM2.GiftID, ((GSHOP_ITEM_PW)gSHOP_ITEM2).GiftCount);
				}
				else
				{
					ind2.a = num2;
					eLEMENTS_IDS_REFERENCES.AddRef(ExtraGshopSubTypePlus + 4, null, ind2, null, num2, text, reference.GiftID);
				}
				if (flag)
				{
					GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)reference;
					int num4 = 0;
					int[] owner_npcs = gSHOP_ITEM_PW.owner_npcs;
					if (0 < (nint)owner_npcs.LongLength)
					{
						do
						{
							int num5 = owner_npcs[num4];
							if (num5 > 0)
							{
								ind3.a = num2;
								ind3.b = num4;
								eLEMENTS_IDS_REFERENCES2.AddRef(ExtraGshopSubTypePlus + 5, owner_npcs, ind3, null, num2, text, num5);
							}
							num4++;
							owner_npcs = gSHOP_ITEM_PW.owner_npcs;
						}
						while (num4 < (nint)owner_npcs.LongLength);
					}
				}
				num2++;
				items = Items;
			}
			while (num2 < (nint)items.LongLength);
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ChangeValueFromReference(REFERENCE_TYPE_EX RefType, ref REFERENCE_ENTRY reference, int new_id, string val1, string val2, [MarshalAs(UnmanagedType.U1)] bool bRemove)
	{
		INDICES indices = reference.indices;
		ref GSHOP_ITEM reference2 = ref Items[indices.a];
		object obj = null;
		object obj2 = null;
		if (val1 != null)
		{
			obj = global::RSGlobal.RSGlobal.UIntParseFast(val1);
		}
		double result = 0.0;
		if (val2 != null)
		{
			if (!double.TryParse(val2, out result))
			{
				GC.KeepAlive(this);
				return false;
			}
			obj2 = result;
		}
		ReferenceSubType subType = RefType.SubType;
		if (subType != ReferenceSubType.GSHOP_GOODS)
		{
			if (subType != ReferenceSubType.GSHOP_GIFT)
			{
				if (subType == ReferenceSubType.GSHOP_NPC_OWNER)
				{
					((GSHOP_ITEM_PW)reference2).owner_npcs[indices.b] = new_id;
				}
			}
			else
			{
				if (new_id > -1)
				{
					reference2.GiftID = new_id;
				}
				if (obj == null)
				{
					goto IL_019e;
				}
				if (Game == GAMES.PW)
				{
					((GSHOP_ITEM_PW)reference2).GiftCount = (int)obj;
				}
			}
		}
		else
		{
			if (new_id > -1)
			{
				reference2.ItemID = new_id;
			}
			if (obj != null)
			{
				reference2.Count = (int)obj;
			}
			if (val2 != null)
			{
				if (Game == GAMES.PW)
				{
					((GSHOP_ITEM_PW)reference2).Price = result;
				}
				else
				{
					((GSHOP_ITEM_FW)reference2).Price = global::RSGlobal.RSGlobal.UIntParseFast(val2);
				}
			}
		}
		if (obj != null)
		{
			reference.extra_value1 = obj;
		}
		goto IL_019e;
		IL_019e:
		if (obj2 != null)
		{
			reference.extra_value2 = obj2;
		}
		FileChanged = true;
		return true;
	}
}
