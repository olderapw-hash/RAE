using System;
using System.IO;
using tasks;

public static class Task174ReferenceReader
{
	private const int FixedSize = 1625;
	private const int ExpressionRowSize = 64 + 64 * 8;

	public static ATaskTempl Read(BinaryReader reader, int version)
	{
		int fixedOffset = checked((int)reader.BaseStream.Position);
		byte[] fixedData = reader.ReadBytes(FixedSize);
		if (fixedData.Length != FixedSize)
		{
			throw new EndOfStreamException("Bloco fixo incompleto no tasks.data 1.7.4.");
		}

		int id = I32(fixedData, 2);
		ATaskTempl task = new ATaskTempl
		{
			m_ID = id,
			m_ulType = I32(fixedData, 66),
			m_ulDelvNPC = I32(fixedData, 237),
			m_ulAwardNPC = I32(fixedData, 241),
			m_ulPremise_Lev_Min = I32(fixedData, 416),
			m_ulPremise_Lev_Max = I32(fixedData, 420),
			m_ulBindOnCarrierId = I32(fixedData, 1418),
			m_ulParent = I32(fixedData, 1577)
		};
		Task174FixedCodec.Read(fixedData, task);
		Task174LosslessStore.Register(task, fixedOffset);
		task.Name = DecodeName(fixedData, 6, id);

		int switches = 1601;
		task.m_bShowByLev = IsSet(fixedData, switches, 0, 1);
		task.m_bGM = IsSet(fixedData, switches, 2, 5);
		task.m_bKeyTask = IsSet(fixedData, switches, 12, 7);

		if (IsSet(fixedData, switches, 9, 2)) Capture(reader, "pq-ranking", 60);
		Capture(reader, "timetable", (long)Count(fixedData, 124) * 48);
		Capture(reader, "change-key", (long)Count(fixedData, 245) * 9);
		Capture(reader, "person-change-key", (long)Count(fixedData, 249) * 9);
		Capture(reader, "history-change-key", (long)Count(fixedData, 253) * 9);
		Capture(reader, "pq-expression", (long)Count(fixedData, 269) * ExpressionRowSize);

		task.m_MonstersContrib = ReadArray(Count(fixedData, 273), "monstros de contribuição", () =>
		{
			MONSTERS_CONTRIB item = new MONSTERS_CONTRIB();
			MONSTERS_CONTRIB.Read(version, reader, item);
			return item;
		});

		int summoned = Count(fixedData, 407);
		if (summoned > 0)
		{
			long summonedStart = reader.BaseStream.Position;
			int monsterCount = SafeCount(reader.ReadInt32(), "monstros invocados");
			Skip(reader, 1 + 4 + 1);
			SkipArray(reader, monsterCount, 16, "monstros invocados");
			long summonedEnd = reader.BaseStream.Position;
			reader.BaseStream.Position = summonedStart;
			Capture(reader, "summoned", summonedEnd - summonedStart);
		}

		Capture(reader, "delivery-region", (long)Count(fixedData, 193) * 28);
		Capture(reader, "enter-region", (long)Count(fixedData, 201) * 28);
		Capture(reader, "leave-region", (long)Count(fixedData, 209) * 28);

		task.m_PremItems = ReadItems(reader, version, Count(fixedData, 444), "itens requeridos");
		task.m_GivenItems = ReadItems(reader, version, Count(fixedData, 448), "itens entregues");
		if (IsSet(fixedData, switches, 3, 2))
		{
			Capture(reader, "team-members", (long)Count(fixedData, 805) * 38);
		}

		task.m_PremTitles = ReadIntArray(reader, Count(fixedData, 965), "títulos requeridos");
		task.m_MonsterWanted = ReadArray(Count(fixedData, 1148), "monstros requeridos", () =>
		{
			MONSTER_WANTED item = new MONSTER_WANTED();
			MONSTER_WANTED.Read(version, reader, item);
			return item;
		});
		task.m_PlayerWanted = ReadArray(Count(fixedData, 1144), "jogadores requeridos", () =>
		{
			PLAYER_WANTED item = new PLAYER_WANTED();
			PLAYER_WANTED.Read(version, reader, item);
			return item;
		});
		task.m_ItemsWanted = ReadItems(reader, version, Count(fixedData, 1152), "itens de conclusão");

		Capture(reader, "expression", (long)Count(fixedData, 1353) * ExpressionRowSize);
		Capture(reader, "task-char", (long)Count(fixedData, 1365) * 128);
		Capture(reader, "person-expression", (long)Count(fixedData, 1357) * ExpressionRowSize);
		Capture(reader, "person-task-char", (long)Count(fixedData, 1369) * 128);
		Capture(reader, "history-expression", (long)Count(fixedData, 1361) * ExpressionRowSize);
		Capture(reader, "history-task-char", (long)Count(fixedData, 1373) * 128);
		Capture(reader, "reach-region", (long)Count(fixedData, 1184) * 28);
		Capture(reader, "leave-site-region", (long)Count(fixedData, 1213) * 28);

		task.m_HomeItemsWanted = ReadArray(Count(fixedData, 1414), "itens de moradia", () =>
		{
			HOME_ITEM_WANTED item = new HOME_ITEM_WANTED();
			HOME_ITEM_WANTED.Read(version, reader, item);
			return item;
		});
		task.TaskEventMonsterData = ReadArray(U16(fixedData, 1548), "eventos de monstro", () =>
		{
			TaskEventData item = new TaskEventData();
			TaskEventData.Read(version, reader, item);
			return item;
		});
		task.TaskEventMineData = ReadArray(U16(fixedData, 1550), "eventos de mina", () =>
		{
			TaskEventData item = new TaskEventData();
			TaskEventData.Read(version, reader, item);
			return item;
		});
		task.TaskEventTaskData = ReadArray(U16(fixedData, 1552), "eventos de tarefa", () =>
		{
			TaskEventData item = new TaskEventData();
			TaskEventData.Read(version, reader, item);
			return item;
		});

		AWARD_DATA.Read(version, reader, task.m_Award_S);
		AWARD_DATA.Read(version, reader, task.m_Award_F);
		AWARD_RATIO_SCALE.Read(version, reader, task.m_AwByRatio_S);
		AWARD_RATIO_SCALE.Read(version, reader, task.m_AwByRatio_F);
		AWARD_ITEMS_SCALE.Read(version, reader, task.m_AwByItems_S);
		AWARD_ITEMS_SCALE.Read(version, reader, task.m_AwByItems_F);
		AWARD_RATIO_SCALE.Read(version, reader, task.AwByTaskEventRatio_S);
		AWARD_RATIO_SCALE.Read(version, reader, task.AwByTaskEventRatio_F);
		AWARD_CARRIER_HP_SCALE.Read(version, reader, task.AwByCarrierHp_S);
		AWARD_CARRIER_HP_SCALE.Read(version, reader, task.AwByCarrierHp_F);
		AWARD_VAR_SCALE.Read(version, reader, task.AwByVar_S);
		AWARD_VAR_SCALE.Read(version, reader, task.AwByVar_F);

		int specialCount = Count(fixedData, 1621);
		if (specialCount > 0)
		{
			task.x_SpecialParametersCount = specialCount;
			SPECIAL_PARAMETERS.Read(version, reader, specialCount, task.SpecialParameters, id);
		}

		task.m_pwstrDescript = GlobalFunctions.ReadChars_pwstr(reader);
		task.m_pwstrOkText = GlobalFunctions.ReadChars_pwstr(reader);
		task.m_pwstrNoText = GlobalFunctions.ReadChars_pwstr(reader);
		task.m_pwstrTribute = GlobalFunctions.ReadChars_pwstr(reader);
		talk_proc.Read(version, reader, id, task.m_DelvTaskTalk);
		talk_proc.Read(version, reader, id, task.m_UnqualifiedTaskTalk);
		talk_proc.Read(version, reader, id, task.m_DelvItemTalk);
		talk_proc.Read(version, reader, id, task.m_ExeTalk);
		talk_proc.Read(version, reader, id, task.m_AwardTalk);

		int subCount = SafeCount(reader.ReadInt32(), "subtarefas", 1000);
		task.m_nSubCount = subCount;
		task.pSub = new ATaskTempl[subCount];
		for (int i = 0; i < subCount; i++) task.pSub[i] = Read(reader, version);
		return task;
	}

	private static ITEM_WANTED[] ReadItems(BinaryReader reader, int version, int count, string label)
	{
		return ReadArray(count, label, () =>
		{
			ITEM_WANTED item = new ITEM_WANTED();
			ITEM_WANTED.Read(version, reader, item);
			return item;
		});
	}

	private static int[] ReadIntArray(BinaryReader reader, int count, string label)
	{
		count = SafeCount(count, label);
		int[] values = new int[count];
		for (int i = 0; i < count; i++) values[i] = reader.ReadInt32();
		return values;
	}

	private static T[] ReadArray<T>(int count, string label, Func<T> read)
	{
		count = SafeCount(count, label);
		T[] values = new T[count];
		for (int i = 0; i < count; i++) values[i] = read();
		return values;
	}

	private static void SkipArray(BinaryReader reader, int count, int size, string label)
	{
		count = SafeCount(count, label);
		long bytes = (long)count * size;
		if (bytes > reader.BaseStream.Length - reader.BaseStream.Position)
		{
			throw new InvalidDataException("Bloco inválido em " + label + ".");
		}
		Skip(reader, bytes);
	}

	private static void Skip(BinaryReader reader, long bytes)
	{
		long position = reader.BaseStream.Position + bytes;
		if (bytes < 0 || position > reader.BaseStream.Length) throw new EndOfStreamException();
		reader.BaseStream.Position = position;
	}

	private static void Capture(BinaryReader reader, string name, long bytes)
	{
		if (bytes < 0 || bytes > int.MaxValue || bytes > reader.BaseStream.Length - reader.BaseStream.Position) throw new EndOfStreamException();
		Task174LosslessStore.Capture(name, reader.ReadBytes((int)bytes));
	}

	private static int Count(byte[] data, int offset)
	{
		return SafeCount(I32(data, offset), "contador nativo");
	}

	private static int SafeCount(int count, string label, int maximum = 65536)
	{
		if (count < 0 || count > maximum)
		{
			throw new InvalidDataException("Quantidade inválida em " + label + ": " + count);
		}
		return count;
	}

	private static int I32(byte[] data, int offset) => BitConverter.ToInt32(data, offset);
	private static int U16(byte[] data, int offset) => BitConverter.ToUInt16(data, offset);
	private static bool IsSet(byte[] data, int start, int byteIndex, int bit) => (data[start + byteIndex] & (1 << bit)) != 0;

	private static string DecodeName(byte[] data, int offset, int id)
	{
		char[] chars = new char[30];
		int length = 0;
		for (int i = 0; i < chars.Length; i++)
		{
			char value = (char)(BitConverter.ToUInt16(data, offset + i * 2) ^ (ushort)id);
			if (value == 0) break;
			chars[length++] = value;
		}
		return new string(chars, 0, length);
	}
}
