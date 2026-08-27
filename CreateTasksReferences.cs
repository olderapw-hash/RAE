using System;
using System.Collections.Generic;
using RAE;
using RSGlobal;
using tasks;

public class CreateTasksReferences
{
	public static TASKS Tasks;

	public ELEMENTS_REFERENCES References;

	public ELEMENTS_IDS_REFERENCES ReferencesMatters;

	private ATaskTempl CurrentQuest;

	private QUEST_INFO CurrentQI;

	private int qid;

	public Dictionary<ReferenceType, ELEMENTS_IDS_REFERENCES> RefsExtra;

	public CreateTasksReferences(ATaskTempl quest, QUEST_INFO qi, ELEMENTS_REFERENCES References)
	{
		this.References = References;
		ReferencesMatters = References.ReferencesExtra[ReferenceType.TASKS_MATTERS];
		CurrentQuest = quest;
		CurrentQI = qi;
		qid = quest.ID;
		if (!ELEMENTS_IDS_REFERENCES.LightweightTaskReferences)
		{
			TASKS_PROPS.CreateTaskProps(quest.ID);
		}
		CreateTaskReferences();
	}

	public CreateTasksReferences(TASKS Tasks, ELEMENTS_REFERENCES References)
	{
		CreateTasksReferences.Tasks = Tasks;
		this.References = References;
		if (Tasks != null && Tasks.FileLoaded)
		{
			CreateReferences();
		}
		References = null;
		ReferencesMatters = null;
	}

	public static Dictionary<ReferenceSubType, TASK_PROPS_PART> GetTaskProps(ATaskTempl quest, QUEST_INFO qi)
	{
		ELEMENTS_REFERENCES eLEMENTS_REFERENCES = new ELEMENTS_REFERENCES();
		ReferenceType referenceType = ReferenceType.TASKS_MATTERS;
		do
		{
			eLEMENTS_REFERENCES.NewRefs(referenceType);
			referenceType++;
		}
		while (referenceType <= ReferenceType.TASKS_MINES);
		new CreateTasksReferences(quest, qi, eLEMENTS_REFERENCES);
		eLEMENTS_REFERENCES.ReferencesExtra.Clear();
		return TASKS_PROPS.CurrentTaskProps;
	}

	public void CreateReferences()
	{
		InitializeReferenceSections(References);
		ReferencesMatters = References.ReferencesExtra[ReferenceType.TASKS_MATTERS];
		TASKS_PROPS.CurrentTaskProps = null;
		foreach (KeyValuePair<int, ATaskTempl> quest in Tasks.quests)
		{
			ATaskTempl aTaskTempl = (CurrentQuest = ((KeyValuePair<int, ATaskTempl>)(object)quest).Value);
			IDictionary<int, QUEST_INFO> infos = Tasks.infos;
			CurrentQI = infos[aTaskTempl.ID];
			qid = CurrentQuest.ID;
			CreateTaskReferences();
		}
		TASKS_PROPS.CurrentTaskProps = null;
		GC.KeepAlive(this);
	}

	public static void InitializeReferenceSections(ELEMENTS_REFERENCES references)
	{
		ReferenceType referenceType = ReferenceType.TASKS_MATTERS;
		do
		{
			references.NewRefs(referenceType);
			referenceType++;
		}
		while (referenceType <= ReferenceType.TASKS_MINES);
	}

	private void CreateTaskReferences()
	{
		RefsExtra = References.ReferencesExtra;
		INDICES ind = new INDICES
		{
			a = -1
		};
		ATaskTempl currentQuest = CurrentQuest;
		int id = qid;
		QUEST_INFO currentQI = CurrentQI;
		RefsExtra[ReferenceType.TASKS_NPCS].AddRef(ReferenceSubType.TASKS_DELV_NPC, null, ind, currentQI, id, currentQuest.m_ulDelvNPC);
		INDICES ind2 = new INDICES
		{
			a = -1
		};
		ATaskTempl currentQuest2 = CurrentQuest;
		int id2 = qid;
		QUEST_INFO currentQI2 = CurrentQI;
		RefsExtra[ReferenceType.TASKS_NPCS].AddRef(ReferenceSubType.TASKS_AWARD_NPC, null, ind2, currentQI2, id2, currentQuest2.m_ulAwardNPC);
		int num = 0;
		if (0 < (nint)CurrentQuest.m_MonstersContrib.LongLength)
		{
			INDICES ind3 = new INDICES
			{
				a = -1
			};
			do
			{
				ref MONSTERS_CONTRIB reference = ref CurrentQuest.m_MonstersContrib[num];
				ind3.a = num;
				MONSTERS_CONTRIB mONSTERS_CONTRIB = reference;
				int id3 = qid;
				QUEST_INFO currentQI3 = CurrentQI;
				ATaskTempl currentQuest3 = CurrentQuest;
				RefsExtra[ReferenceType.TASKS_MONSTERS].AddRef(ReferenceSubType.TASKS_MONSTERS_CONTRIB, currentQuest3.m_MonstersContrib, ind3, currentQI3, id3, mONSTERS_CONTRIB.m_ulMonsterTemplId);
				num++;
			}
			while (num < (nint)CurrentQuest.m_MonstersContrib.LongLength);
		}
		ITEM_WANTED[] items = CurrentQuest.m_PremItems;
		FillRefsMattersGroup(ref items, ReferenceSubType.TASKS_PREM_ITEMS);
		ITEM_WANTED[] items2 = CurrentQuest.m_GivenItems;
		FillRefsMattersGroup(ref items2, ReferenceSubType.TASKS_GIVEN_ITEMS);
		int num2 = 0;
		if (0 < (nint)CurrentQuest.m_PremTitles.LongLength)
		{
			INDICES ind4 = default(INDICES);
			do
			{
				ind4.a = num2;
				int element_id = CurrentQuest.m_PremTitles[num2];
				int id4 = qid;
				QUEST_INFO currentQI4 = CurrentQI;
				ATaskTempl currentQuest4 = CurrentQuest;
				RefsExtra[ReferenceType.TASKS_TITLES].AddRef(ReferenceSubType.TASKS_PREM_TITLES, currentQuest4.m_PremTitles, ind4, currentQI4, id4, element_id);
				num2++;
			}
			while (num2 < (nint)CurrentQuest.m_PremTitles.LongLength);
		}
		int num3 = 0;
		if (0 < (nint)CurrentQuest.m_MonsterWanted.LongLength)
		{
			INDICES ind5 = default(INDICES);
			INDICES ind6 = default(INDICES);
			do
			{
				ref MONSTER_WANTED reference2 = ref CurrentQuest.m_MonsterWanted[num3];
				ind5.a = num3;
				MONSTER_WANTED mONSTER_WANTED = reference2;
				MONSTER_WANTED mONSTER_WANTED2 = reference2;
				int id5 = qid;
				QUEST_INFO currentQI5 = CurrentQI;
				ATaskTempl currentQuest5 = CurrentQuest;
				RefsExtra[ReferenceType.TASKS_MONSTERS].AddRef(ReferenceSubType.TASKS_MONSTER_WANTED_MONSTERS, currentQuest5.m_MonsterWanted, ind5, currentQI5, id5, mONSTER_WANTED2.m_ulMonsterTemplId, mONSTER_WANTED.m_ulMonsterNum);
				ind6.a = num3;
				MONSTER_WANTED mONSTER_WANTED3 = reference2;
				MONSTER_WANTED mONSTER_WANTED4 = reference2;
				int id6 = qid;
				QUEST_INFO currentQI6 = CurrentQI;
				ATaskTempl currentQuest6 = CurrentQuest;
				ReferencesMatters.AddRef(ReferenceSubType.TASKS_MONSTER_WANTED_ITEMS, currentQuest6.m_MonsterWanted, ind6, currentQI6, id6, mONSTER_WANTED4.m_ulDropItemId, mONSTER_WANTED3.m_ulDropItemCount);
				num3++;
			}
			while (num3 < (nint)CurrentQuest.m_MonsterWanted.LongLength);
		}
		int num4 = 0;
		if (0 < (nint)CurrentQuest.m_PlayerWanted.LongLength)
		{
			INDICES ind7 = default(INDICES);
			do
			{
				ref PLAYER_WANTED reference3 = ref CurrentQuest.m_PlayerWanted[num4];
				ind7.a = num4;
				PLAYER_WANTED pLAYER_WANTED = reference3;
				PLAYER_WANTED pLAYER_WANTED2 = reference3;
				int id7 = qid;
				QUEST_INFO currentQI7 = CurrentQI;
				ATaskTempl currentQuest7 = CurrentQuest;
				ReferencesMatters.AddRef(ReferenceSubType.TASKS_MATTERS_PLAYER_WANTED, currentQuest7.m_PlayerWanted, ind7, currentQI7, id7, pLAYER_WANTED2.m_ulDropItemId, pLAYER_WANTED.m_ulDropItemCount);
				num4++;
			}
			while (num4 < (nint)CurrentQuest.m_PlayerWanted.LongLength);
		}
		ITEM_WANTED[] items3 = CurrentQuest.m_ItemsWanted;
		FillRefsMattersGroup(ref items3, ReferenceSubType.TASKS_ITEMS_WANTED);
		INDICES ind8 = new INDICES
		{
			a = -1
		};
		ATaskTempl currentQuest8 = CurrentQuest;
		int id8 = qid;
		QUEST_INFO currentQI8 = CurrentQI;
		RefsExtra[ReferenceType.TASKS_MONSTERS].AddRef(ReferenceSubType.TASKS_TM_BIND_CARRTER_ID, null, ind8, currentQI8, id8, currentQuest8.m_ulBindOnCarrierId);
		int num5 = 0;
		if (0 < (nint)CurrentQuest.m_HomeItemsWanted.LongLength)
		{
			INDICES ind9 = default(INDICES);
			do
			{
				ref HOME_ITEM_WANTED reference4 = ref CurrentQuest.m_HomeItemsWanted[num5];
				ind9.a = num5;
				HOME_ITEM_WANTED hOME_ITEM_WANTED = reference4;
				HOME_ITEM_WANTED hOME_ITEM_WANTED2 = reference4;
				int id9 = qid;
				QUEST_INFO currentQI9 = CurrentQI;
				ATaskTempl currentQuest9 = CurrentQuest;
				RefsExtra[ReferenceType.TASKS_HOME_ITEMS].AddRef(ReferenceSubType.TASKS_HOME_ITEMS_WANTED, currentQuest9.m_HomeItemsWanted, ind9, currentQI9, id9, hOME_ITEM_WANTED2.m_ulHomeItemTid, hOME_ITEM_WANTED.m_ulHomeItemCount);
				num5++;
			}
			while (num5 < (nint)CurrentQuest.m_HomeItemsWanted.LongLength);
		}
		TaskEventData[] arr = CurrentQuest.TaskEventMonsterData;
		FillRefsTaskEventData(ReferenceType.TASKS_MONSTERS, ReferenceSubType.TASKS_TASK_EVENT_MONSTER_DATA, ref arr);
		TaskEventData[] arr2 = CurrentQuest.TaskEventMineData;
		FillRefsTaskEventData(ReferenceType.TASKS_MINES, ReferenceSubType.TASKS_TASK_EVENT_MINE_DATA, ref arr2);
		AWARD_DATA award = CurrentQuest.m_Award_S;
		FillRefsInReward(ref award, ReferenceSubType.TASKS_AWARD_SUCCESS_CAND_ITEMS);
		AWARD_DATA award2 = CurrentQuest.m_Award_F;
		FillRefsInReward(ref award2, ReferenceSubType.TASKS_AWARD_FAIL_CAND_ITEMS);
		AWARD_DATA[] rewards = CurrentQuest.m_AwByRatio_S.m_Awards;
		FillRefsInRewardArray(ref rewards, ReferenceSubType.TASKS_AWARD_BY_RATIO_SUCCESS_CAND_ITEMS);
		AWARD_DATA[] rewards2 = CurrentQuest.m_AwByRatio_F.m_Awards;
		FillRefsInRewardArray(ref rewards2, ReferenceSubType.TASKS_AWARD_BY_RATIO_FAIL_CAND_ITEMS);
		AWARD_DATA[] rewards3 = CurrentQuest.m_AwByItems_S.m_Awards;
		FillRefsInRewardArray(ref rewards3, ReferenceSubType.TASKS_AWARD_BY_ITEMS_SUCCESS_CAND_ITEMS);
		AWARD_DATA[] rewards4 = CurrentQuest.m_AwByItems_F.m_Awards;
		FillRefsInRewardArray(ref rewards4, ReferenceSubType.TASKS_AWARD_BY_ITEMS_FAIL_CAND_ITEMS);
		AWARD_DATA[] rewards5 = CurrentQuest.AwByTaskEventRatio_S.m_Awards;
		FillRefsInRewardArray(ref rewards5, ReferenceSubType.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_CAND_ITEMS);
		AWARD_DATA[] rewards6 = CurrentQuest.AwByTaskEventRatio_F.m_Awards;
		FillRefsInRewardArray(ref rewards6, ReferenceSubType.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_CAND_ITEMS);
		if (Tasks == null || Tasks.version >= 146)
		{
			AWARD_DATA[] rewards7 = CurrentQuest.AwByCarrierHp_S.m_Awards;
			FillRefsInRewardArray(ref rewards7, ReferenceSubType.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_CAND_ITEMS);
			AWARD_DATA[] rewards8 = CurrentQuest.AwByCarrierHp_F.m_Awards;
			FillRefsInRewardArray(ref rewards8, ReferenceSubType.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_CAND_ITEMS);
		}
		INDICES ind10 = new INDICES
		{
			a = 16777201
		};
		int id10 = qid;
		QUEST_INFO currentQI10 = CurrentQI;
		ReferencesMatters.AddRef(ReferenceSubType.TASKS_AWARD_BY_ITEMS_SUCCESS_CAND_ITEMS, null, ind10, currentQI10, id10, CurrentQuest.m_AwByItems_S.m_ulItemId);
		INDICES ind11 = new INDICES
		{
			a = 16777202
		};
		int id11 = qid;
		QUEST_INFO currentQI11 = CurrentQI;
		ReferencesMatters.AddRef(ReferenceSubType.TASKS_AWARD_BY_ITEMS_FAIL_CAND_ITEMS, null, ind11, currentQI11, id11, CurrentQuest.m_AwByItems_F.m_ulItemId);
		GC.KeepAlive(this);
	}

	private void FillRefsTaskEventData(ReferenceType RefType, ReferenceSubType RefSubType, ref TaskEventData[] arr)
	{
		int num = 0;
		TaskEventData[] array = arr;
		if (0 < (nint)array.LongLength)
		{
			INDICES ind = default(INDICES);
			do
			{
				ind.a = num;
				TaskEventData taskEventData = array[num];
				int id = qid;
				QUEST_INFO currentQI = CurrentQI;
				TaskEventData[] oParent = arr;
				RefsExtra[RefType].AddRef(RefSubType, oParent, ind, currentQI, id, taskEventData.Id);
				num++;
				array = arr;
			}
			while (num < (nint)array.LongLength);
		}
		GC.KeepAlive(this);
	}

	private void FillRefsInRewardArray(ref AWARD_DATA[] rewards, ReferenceSubType RefSubType)
	{
		AWARD_DATA[] array = rewards;
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				FillRefsInReward(ref array[num], RefSubType);
				num++;
			}
			while (num < (nint)array.LongLength);
		}
	}

	private void FillRefsInReward(ref AWARD_DATA award, ReferenceSubType RefSubType)
	{
		AWARD_ITEMS_CAND[] candItems = award.m_CandItems;
		int num = 0;
		if (0 < (nint)candItems.LongLength)
		{
			do
			{
				ITEM_WANTED[] items = candItems[num].m_AwardItems;
				FillRefsMattersGroup(ref items, RefSubType);
				num++;
			}
			while (num < (nint)candItems.LongLength);
		}
		ReferenceSubType refSubType = RefSubType + 1;
		int num2 = 0;
		if (0 < (nint)award.m_PQRankingAward.m_RankingAward.LongLength)
		{
			INDICES ind = default(INDICES);
			do
			{
				ref RANKING_AWARD reference = ref award.m_PQRankingAward.m_RankingAward[num2];
				ind.a = num2;
				RANKING_AWARD rANKING_AWARD = reference;
				RANKING_AWARD rANKING_AWARD2 = reference;
				int id = qid;
				QUEST_INFO currentQI = CurrentQI;
				AWARD_DATA aWARD_DATA = award;
				ReferencesMatters.AddRef(refSubType, aWARD_DATA.m_PQRankingAward, ind, currentQI, id, rANKING_AWARD2.m_ulAwardItemId, rANKING_AWARD.m_ulAwardItemNum);
				num2++;
			}
			while (num2 < (nint)award.m_PQRankingAward.m_RankingAward.LongLength);
		}
		ReferenceSubType refSubType2 = RefSubType + 2;
		int num3 = 0;
		if (0 < (nint)award.m_pTitleAward.LongLength)
		{
			INDICES ind2 = default(INDICES);
			do
			{
				ref TITLE_AWARD reference2 = ref award.m_pTitleAward[num3];
				ind2.a = num3;
				TITLE_AWARD tITLE_AWARD = reference2;
				int id2 = qid;
				QUEST_INFO currentQI2 = CurrentQI;
				AWARD_DATA aWARD_DATA2 = award;
				RefsExtra[ReferenceType.TASKS_TITLES].AddRef(refSubType2, aWARD_DATA2.m_pTitleAward, ind2, currentQI2, id2, tITLE_AWARD.m_ulTitleID);
				num3++;
			}
			while (num3 < (nint)award.m_pTitleAward.LongLength);
		}
		AWARD_MONSTERS_SUMMONED aws = award.m_SummonedMonsters;
		FillRefsMonsterIDInGroup(ref aws, RefSubType + 3);
		if (TASKS_PROPS.CurrentTaskProps != null && TASKS_PROPS.AwardHintProps != null)
		{
			AWARD_DATA award2 = award;
			AddProps(TASKS_PROPS.AwardHintProps, award2, RefSubType);
		}
	}

	private void FillRefsMattersGroup(ref ITEM_WANTED[] items, ReferenceSubType RefSubType)
	{
		int num = ((RefSubType != ReferenceSubType.TASKS_ITEMS_WANTED && RefSubType != ReferenceSubType.TASKS_PREM_ITEMS) ? 1 : 0);
		bool flag = (byte)num != 0;
		int num2 = 0;
		ITEM_WANTED[] array = items;
		if (0 < (nint)array.LongLength)
		{
			INDICES ind = default(INDICES);
			INDICES ind2 = default(INDICES);
			do
			{
				ref ITEM_WANTED reference = ref array[num2];
				if (!flag)
				{
					ind.a = num2;
					ITEM_WANTED iTEM_WANTED = reference;
					ITEM_WANTED iTEM_WANTED2 = reference;
					int id = qid;
					QUEST_INFO currentQI = CurrentQI;
					ITEM_WANTED[] oParent = items;
					ReferencesMatters.AddRef(RefSubType, oParent, ind, currentQI, id, iTEM_WANTED2.m_ulItemTemplId, iTEM_WANTED.m_ulItemNum);
				}
				else
				{
					ind2.a = num2;
					ITEM_WANTED iTEM_WANTED3 = reference;
					ITEM_WANTED iTEM_WANTED4 = reference;
					ITEM_WANTED iTEM_WANTED5 = reference;
					int id2 = qid;
					QUEST_INFO currentQI2 = CurrentQI;
					ITEM_WANTED[] oParent2 = items;
					ReferencesMatters.AddRef(RefSubType, oParent2, ind2, currentQI2, id2, iTEM_WANTED5.m_ulItemTemplId, iTEM_WANTED4.m_ulItemNum, iTEM_WANTED3.m_fProb);
				}
				num2++;
				array = items;
			}
			while (num2 < (nint)array.LongLength);
		}
		GC.KeepAlive(this);
	}

	private void FillRefsMonsterIDInGroup(ref AWARD_MONSTERS_SUMMONED aws, ReferenceSubType RefSubType)
	{
		int num = 0;
		if (0 < (nint)aws.m_Monsters.LongLength)
		{
			INDICES ind = default(INDICES);
			do
			{
				ref MONSTERS_SUMMONED reference = ref aws.m_Monsters[num];
				ind.a = num;
				MONSTERS_SUMMONED mONSTERS_SUMMONED = reference;
				MONSTERS_SUMMONED mONSTERS_SUMMONED2 = reference;
				MONSTERS_SUMMONED mONSTERS_SUMMONED3 = reference;
				int id = qid;
				QUEST_INFO currentQI = CurrentQI;
				AWARD_MONSTERS_SUMMONED oParent = aws;
				RefsExtra[ReferenceType.TASKS_MONSTERS].AddRef(RefSubType, oParent, ind, currentQI, id, mONSTERS_SUMMONED3.m_ulMonsterTemplId, mONSTERS_SUMMONED2.m_ulMonsterNum, mONSTERS_SUMMONED.m_fSummonProb);
				num++;
			}
			while (num < (nint)aws.m_Monsters.LongLength);
		}
		GC.KeepAlive(this);
	}

	private void AddProps(Dictionary<string, string> dict, AWARD_DATA award, ReferenceSubType RefSubType)
	{
		TASK_PROPS_PART tASK_PROPS_PART = null;
		Dictionary<string, string>.KeyCollection.Enumerator enumerator = dict.Keys.GetEnumerator();
		if (enumerator.MoveNext())
		{
			int num = 0;
			do
			{
				string current = enumerator.Current;
				object propValue = global::RSGlobal.RSGlobal.GetPropValue(award, current);
				if (!(propValue.GetType() == typeof(int)))
				{
					if (propValue.GetType() == typeof(bool))
					{
						num = (((bool)propValue) ? 1 : 0);
					}
				}
				else
				{
					num = (int)propValue;
				}
				if (num == 0)
				{
					continue;
				}
				if (tASK_PROPS_PART != null)
				{
					if (!tASK_PROPS_PART.Props.ContainsKey(current))
					{
						tASK_PROPS_PART.Props.Add(current, num);
					}
				}
				else
				{
					tASK_PROPS_PART = TASKS_PROPS.AddTaskProp(RefSubType, current, num);
				}
				if (current == "m_ulTransWldId")
				{
					tASK_PROPS_PART.AwardTeleportPos = award.m_TransPt.v;
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
	}
}
