using System;
using System.IO;
using tasks;

internal static class Task174NativeWriter
{
	public static byte[] Build(ATaskTempl task)
	{
		using (var stream = new MemoryStream())
		using (var writer = new BinaryWriter(stream))
		{
			WriteTask(writer, task);
			return stream.ToArray();
		}
	}

	private static void WriteTask(BinaryWriter writer, ATaskTempl task)
	{
		if (task == null) throw new InvalidDataException("Task nula.");
		NormalizeCounts(task);
		byte[] fixedData = Task174LosslessStore.Fixed(task);
		Task174FixedCodec.Write(fixedData, task);
		PutI32(fixedData, 273, Length(task.m_MonstersContrib));
		PutI32(fixedData, 444, Length(task.m_PremItems));
		PutI32(fixedData, 448, Length(task.m_GivenItems));
		PutI32(fixedData, 965, Length(task.m_PremTitles));
		PutI32(fixedData, 1148, Length(task.m_MonsterWanted));
		PutI32(fixedData, 1144, Length(task.m_PlayerWanted));
		PutI32(fixedData, 1152, Length(task.m_ItemsWanted));
		PutI32(fixedData, 1414, Length(task.m_HomeItemsWanted));
		PutI16(fixedData, 1548, Length(task.TaskEventMonsterData));
		PutI16(fixedData, 1550, Length(task.TaskEventMineData));
		PutI16(fixedData, 1552, Length(task.TaskEventTaskData));
		PutI32(fixedData, 1621, task.x_SpecialParametersCount);
		writer.Write(fixedData);

		Raw(writer, task, "pq-ranking"); Raw(writer, task, "timetable");
		Raw(writer, task, "change-key"); Raw(writer, task, "person-change-key"); Raw(writer, task, "history-change-key");
		Raw(writer, task, "pq-expression");
		Each(task.m_MonstersContrib, x => MONSTERS_CONTRIB.Write(189, writer, x));
		Raw(writer, task, "summoned");
		Raw(writer, task, "delivery-region"); Raw(writer, task, "enter-region"); Raw(writer, task, "leave-region");
		Each(task.m_PremItems, x => ITEM_WANTED.Write(189, writer, x));
		Each(task.m_GivenItems, x => ITEM_WANTED.Write(189, writer, x));
		Raw(writer, task, "team-members");
		if (task.m_PremTitles != null) foreach (int value in task.m_PremTitles) writer.Write(value);
		Each(task.m_MonsterWanted, x => MONSTER_WANTED.Write(189, writer, x));
		Each(task.m_PlayerWanted, x => PLAYER_WANTED.Write(189, writer, x));
		Each(task.m_ItemsWanted, x => ITEM_WANTED.Write(189, writer, x));
		Raw(writer, task, "expression"); Raw(writer, task, "task-char");
		Raw(writer, task, "person-expression"); Raw(writer, task, "person-task-char");
		Raw(writer, task, "history-expression"); Raw(writer, task, "history-task-char");
		Raw(writer, task, "reach-region"); Raw(writer, task, "leave-site-region");
		Each(task.m_HomeItemsWanted, x => HOME_ITEM_WANTED.Write(189, writer, x));
		Each(task.TaskEventMonsterData, x => TaskEventData.Write(189, writer, x));
		Each(task.TaskEventMineData, x => TaskEventData.Write(189, writer, x));
		Each(task.TaskEventTaskData, x => TaskEventData.Write(189, writer, x));

		AWARD_DATA.Write(189, writer, task.m_Award_S); AWARD_DATA.Write(189, writer, task.m_Award_F);
		AWARD_RATIO_SCALE.Write(189, writer, task.m_AwByRatio_S); AWARD_RATIO_SCALE.Write(189, writer, task.m_AwByRatio_F);
		AWARD_ITEMS_SCALE.Write(189, writer, task.m_AwByItems_S); AWARD_ITEMS_SCALE.Write(189, writer, task.m_AwByItems_F);
		AWARD_RATIO_SCALE.Write(189, writer, task.AwByTaskEventRatio_S); AWARD_RATIO_SCALE.Write(189, writer, task.AwByTaskEventRatio_F);
		AWARD_CARRIER_HP_SCALE.Write(189, writer, task.AwByCarrierHp_S); AWARD_CARRIER_HP_SCALE.Write(189, writer, task.AwByCarrierHp_F);
		AWARD_VAR_SCALE.Write(189, writer, task.AwByVar_S); AWARD_VAR_SCALE.Write(189, writer, task.AwByVar_F);
		if (task.x_SpecialParametersCount > 0) SPECIAL_PARAMETERS.Write(189, writer, task.x_SpecialParametersCount, task.SpecialParameters, task.m_ID);

		GlobalFunctions.WriteChars_pwstr(writer, task.m_pwstrDescript ?? new short[0]);
		GlobalFunctions.WriteChars_pwstr(writer, task.m_pwstrOkText ?? new short[0]);
		GlobalFunctions.WriteChars_pwstr(writer, task.m_pwstrNoText ?? new short[0]);
		GlobalFunctions.WriteChars_pwstr(writer, task.m_pwstrTribute ?? new short[0]);
		talk_proc.Write(189, writer, task.m_DelvTaskTalk); talk_proc.Write(189, writer, task.m_UnqualifiedTaskTalk);
		talk_proc.Write(189, writer, task.m_DelvItemTalk); talk_proc.Write(189, writer, task.m_ExeTalk); talk_proc.Write(189, writer, task.m_AwardTalk);
		int children = task.pSub == null ? 0 : task.pSub.Length; task.m_nSubCount = children; writer.Write(children);
		if (task.pSub != null) foreach (ATaskTempl child in task.pSub) WriteTask(writer, child);
	}

	private static void NormalizeCounts(ATaskTempl task)
	{
		task.m_ulMonsterContribCnt=Length(task.m_MonstersContrib); task.m_ulPremItems=Length(task.m_PremItems); task.m_ulGivenItems=Length(task.m_GivenItems);
		task.m_iPremTitleNumTotal=Length(task.m_PremTitles); task.m_ulMonsterWanted=Length(task.m_MonsterWanted); task.m_ulPlayerWanted=Length(task.m_PlayerWanted);
		task.m_ulItemsWanted=Length(task.m_ItemsWanted); task.m_ulHomeItemsWanted=Length(task.m_HomeItemsWanted);
		task.m_usTaskEventMonsterCount=(short)Length(task.TaskEventMonsterData); task.m_usTaskEventMineCount=(short)Length(task.TaskEventMineData); task.m_usTaskEventTaskCount=(short)Length(task.TaskEventTaskData);
	}
	private static int Length(Array value) => value == null ? 0 : value.Length;
	private static void Raw(BinaryWriter writer, ATaskTempl task, string name) => writer.Write(Task174LosslessStore.Segment(task, name));
	private static void Each<T>(T[] values, Action<T> write) { if(values!=null) foreach(T value in values) write(value); }
	private static void PutI32(byte[] data,int offset,int value)=>Buffer.BlockCopy(BitConverter.GetBytes(value),0,data,offset,4);
	private static void PutI16(byte[] data,int offset,int value)=>Buffer.BlockCopy(BitConverter.GetBytes((short)value),0,data,offset,2);
}
