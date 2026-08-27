using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using RSGlobal;

public class EXTRADROPTABLE
{
	public int MonsterCount;

	public List<int> id_monsters;

	public DROP_ITEMS[] drop_items;

	public byte[] name;

	public EDT_TYPE type;

	public float[] drop_num_probability;

	public static Encoding GB2312 = Encoding.GetEncoding("GB2312");

	public List<DROP_ITEMS> SortedDrop
	{
		get
		{
			List<DROP_ITEMS> list = new List<DROP_ITEMS>();
			DROP_ITEMS[] array = drop_items;
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					DROP_ITEMS dROP_ITEMS = array[num];
					DROP_ITEMS dROP_ITEMS2 = dROP_ITEMS;
					if (dROP_ITEMS2.id > 0)
					{
						list.Add(dROP_ITEMS);
					}
					num++;
				}
				while (num < (nint)array.LongLength);
			}
			list.Sort();
			list.Reverse();
			GC.KeepAlive(this);
			return list;
		}
	}

	public string Name
	{
		get
		{
			byte[] bytes = name;
			string text = GB2312.GetString(bytes);
			int num = text.IndexOf('\0');
			string result = ((num >= 0) ? text.Substring(0, num) : text);
			GC.KeepAlive(this);
			return result;
		}
		set
		{
			name = global::RSGlobal.RSGlobal.ToBytesGBK(value, 128);
			GC.KeepAlive(this);
		}
	}

	public EXTRADROPTABLE(BinaryReader br)
	{
		drop_items = new DROP_ITEMS[256];
		drop_num_probability = new float[8];
		id_monsters = new List<int>(MonsterCount = br.ReadInt32());
		int num = 0;
		if (0 < MonsterCount)
		{
			do
			{
				id_monsters.Add(br.ReadInt32());
				num++;
			}
			while (num < MonsterCount);
		}
		int num2 = 0;
		do
		{
			DROP_ITEMS dROP_ITEMS = new DROP_ITEMS(br);
			drop_items[num2] = dROP_ITEMS;
			num2++;
		}
		while (num2 < 256);
		name = br.ReadBytes(128);
		type = (EDT_TYPE)br.ReadInt32();
		int num3 = 0;
		do
		{
			drop_num_probability[num3] = br.ReadSingle();
			num3++;
		}
		while (num3 < 8);
		GC.KeepAlive(this);
	}

	public void Save(BinaryWriter bw)
	{
		bw.Write(id_monsters.Count);
		int num = 0;
		if (0 < id_monsters.Count)
		{
			do
			{
				bw.Write(id_monsters[num]);
				num++;
			}
			while (num < id_monsters.Count);
		}
		int num2 = 0;
		do
		{
			drop_items[num2].Save(bw);
			num2++;
		}
		while (num2 < 256);
		bw.Write(name);
		bw.Write((int)type);
		int num3 = 0;
		do
		{
			bw.Write(drop_num_probability[num3]);
			num3++;
		}
		while (num3 < 8);
		GC.KeepAlive(this);
	}
}
