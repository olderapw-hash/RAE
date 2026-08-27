using System;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

internal class Search
{
	public enum SearchType
	{
		enumSTID,
		enumSTName,
		enumSTWldId,
		enumSTMonsCtrl,
		enumSTNPCId,
		enumSTKey,
		enumSTItemTemplId,
		enumSTMonsterTemplId,
		enumSTTitleId,
		enumSTTransWldId,
		enumSTMonstersContrib,
		enumSTPremItems,
		enumSTGivenItems,
		enumSTPremTitles,
		enumSTMonsterWantedMonster,
		enumSTMonsterWantedItem,
		enumSTItemsWanted,
		enumSTTaskChar,
		enumSTHomeItemsWanted,
		enumSTAwardItems,
		enumSTSummonedMonsters,
		enumSTRankingAward,
		enumSTTitleAward,
		enumSTTexts
	}

	public static bool search(MainEditor ME, int[] indices, SearchType type, int id_space, string v)
	{
		if (indices.Length != 0)
		{
			ATaskTempl aTaskTempl = current_task(indices);
			if (aTaskTempl == null)
			{
				return false;
			}
			if (type == SearchType.enumSTID)
			{
				if (id_space > -1)
				{
					if (aTaskTempl.m_usIDSpace == id_space && aTaskTempl.m_ID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						return true;
					}
				}
				else if (aTaskTempl.m_ID.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					return true;
				}
			}
			if (type == SearchType.enumSTName)
			{
				if (Settings.Fields.IgnoreColorCod)
				{
					if (GlobalFunctions.ColorClean(aTaskTempl.Name).ToLower().Contains(v.ToLower()))
					{
						select_treeNode(ME.treeView_tasks, indices);
						return true;
					}
				}
				else if (aTaskTempl.Name.ToLower().Contains(v.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					return true;
				}
			}
			if (type == SearchType.enumSTWldId)
			{
				if (aTaskTempl.m_ulDelvWorld.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_WORLD, aTaskTempl);
					return true;
				}
				for (int i = 0; i < aTaskTempl.m_pDelvRegion.Length; i++)
				{
					if (aTaskTempl.m_pDelvRegion[i].MapID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, i, GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_REGION, aTaskTempl);
						return true;
					}
					if (aTaskTempl.m_pDelvRegion[i].RegionID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, i, GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_REGION, aTaskTempl);
						return true;
					}
				}
				if (aTaskTempl.m_ulEnterRegionWorld.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_ENTER_REGION_WORLD, aTaskTempl);
					return true;
				}
				for (int j = 0; j < aTaskTempl.m_pEnterRegion.Length; j++)
				{
					if (aTaskTempl.m_pEnterRegion[j].MapID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, j, GlobalData.TASKELEMENTS_TYPE.TASKS_ENTER_REGION, aTaskTempl);
						return true;
					}
					if (aTaskTempl.m_pEnterRegion[j].RegionID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, j, GlobalData.TASKELEMENTS_TYPE.TASKS_ENTER_REGION, aTaskTempl);
						return true;
					}
				}
				if (aTaskTempl.m_ulLeaveRegionWorld.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_REGION_WORLD, aTaskTempl);
					return true;
				}
				for (int k = 0; k < aTaskTempl.m_pLeaveRegion.Length; k++)
				{
					if (aTaskTempl.m_pLeaveRegion[k].MapID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, k, GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_REGION, aTaskTempl);
						return true;
					}
					if (aTaskTempl.m_pLeaveRegion[k].RegionID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, k, GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_REGION, aTaskTempl);
						return true;
					}
				}
				if (aTaskTempl.m_ulTransWldId.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_TRANS_WLD_ID, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_ulReachSiteId.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_REACH_SITE_ID, aTaskTempl);
					return true;
				}
				for (int l = 0; l < aTaskTempl.m_pReachSite.Length; l++)
				{
					if (aTaskTempl.m_pReachSite[l].MapID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, l, GlobalData.TASKELEMENTS_TYPE.TASKS_REACH_SITE, aTaskTempl);
						return true;
					}
					if (aTaskTempl.m_pReachSite[l].RegionID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, l, GlobalData.TASKELEMENTS_TYPE.TASKS_REACH_SITE, aTaskTempl);
						return true;
					}
				}
				if (aTaskTempl.m_usZoneMapID.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_TREASURE_ZONE_MAP_ID, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_ulLeaveSiteId.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_SITE_ID, aTaskTempl);
					return true;
				}
				for (int m = 0; m < aTaskTempl.m_pLeaveSite.Length; m++)
				{
					if (aTaskTempl.m_pLeaveSite[m].MapID.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, m, GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_SITE, aTaskTempl);
						return true;
					}
				}
				if (SearchIn_Award_m_ulTransWldId(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTMonsCtrl)
			{
				if (aTaskTempl.m_lMonsCtrl.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_MONS_CTRL, aTaskTempl);
					return true;
				}
				if (SearchIn_Award_m_lMonsCtrl(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTNPCId)
			{
				if (aTaskTempl.m_ulDelvNPC.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_NPC, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_ulAwardNPC.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_NPC, aTaskTempl);
					return true;
				}
				for (int n = 0; n < aTaskTempl.m_ulPropSummonedMonsters; n++)
				{
					if (aTaskTempl.PropMonsterSummoned.m_Monsters[n].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, n, GlobalData.TASKELEMENTS_TYPE.TASKS_PROP_SUMMONED_MONSTERS, aTaskTempl);
						return true;
					}
				}
				if (SearchIn_Award_m_SummonedMonsters(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTKey)
			{
				for (int num = 0; num < aTaskTempl.m_plChangeKey.Length; num++)
				{
					if (aTaskTempl.m_plChangeKey[num].ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num, GlobalData.TASKELEMENTS_TYPE.TASKS_CHANGE_KEY, aTaskTempl);
						return true;
					}
				}
				if (aTaskTempl.m_Prop1KeyValue.lLeftNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_1_KEY_VALUE_LEFT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prop1KeyValue.lRightNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_1_KEY_VALUE_RIGHT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prop2KeyValue.lLeftNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_2_KEY_VALUE_LEFT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prop2KeyValue.lRightNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_2_KEY_VALUE_RIGHT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prem1KeyValue.lLeftNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_1_KEY_VALUE_LEFT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prem1KeyValue.lRightNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_1_KEY_VALUE_RIGHT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prem2KeyValue.lLeftNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_2_KEY_VALUE_LEFT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Prem2KeyValue.lRightNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_2_KEY_VALUE_RIGHT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Fin1KeyValue.lLeftNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_1_KEY_VALUE_LEFT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Fin1KeyValue.lRightNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_1_KEY_VALUE_RIGHT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Fin2KeyValue.lLeftNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_2_KEY_VALUE_LEFT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_Fin2KeyValue.lRightNum.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_2_KEY_VALUE_RIGHT_NUM, aTaskTempl);
					return true;
				}
				if (aTaskTempl.m_lGlobalKeyForAwardVar.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_GLOBAL_KEY_FOR_AWARD_VAR, aTaskTempl);
					return true;
				}
				if (SearchIn_Award_m_plChangeKey(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTItemTemplId)
			{
				for (int num2 = 0; num2 < aTaskTempl.m_PremItems.Length; num2++)
				{
					if (aTaskTempl.m_PremItems[num2].m_ulItemTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num2, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_ITEMS, aTaskTempl);
						return true;
					}
				}
				for (int num3 = 0; num3 < aTaskTempl.m_GivenItems.Length; num3++)
				{
					if (aTaskTempl.m_GivenItems[num3].m_ulItemTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num3, GlobalData.TASKELEMENTS_TYPE.TASKS_GIVEN_ITEMS, aTaskTempl);
						return true;
					}
				}
				for (int num4 = 0; num4 < aTaskTempl.m_PlayerWanted.Length; num4++)
				{
					if (aTaskTempl.m_PlayerWanted[num4].m_ulDropItemId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num4, GlobalData.TASKELEMENTS_TYPE.TASKS_MATTERS_PLAYER_WANTED, aTaskTempl);
						return true;
					}
				}
				for (int num5 = 0; num5 < aTaskTempl.m_MonsterWanted.Length; num5++)
				{
					if (aTaskTempl.m_MonsterWanted[num5].m_ulDropItemId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num5, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_WANTED_ITEMS, aTaskTempl);
						return true;
					}
				}
				for (int num6 = 0; num6 < aTaskTempl.m_MonsterUnwanted.Length; num6++)
				{
					if (aTaskTempl.m_MonsterUnwanted[num6].m_ulDropItemId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num6, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_UNWANTED_ITEMS, aTaskTempl);
						return true;
					}
				}
				for (int num7 = 0; num7 < aTaskTempl.m_ItemsWanted.Length; num7++)
				{
					if (aTaskTempl.m_ItemsWanted[num7].m_ulItemTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num7, GlobalData.TASKELEMENTS_TYPE.TASKS_ITEMS_WANTED, aTaskTempl);
						return true;
					}
				}
				if (SearchIn_Award_m_CandItems(ME, indices, aTaskTempl, v))
				{
					return true;
				}
				if (SearchIn_Award_m_PQRankingAward(ME, indices, aTaskTempl, v))
				{
					return true;
				}
				if (SearchIn_Award_InviterAward(ME, indices, aTaskTempl, v))
				{
					return true;
				}
				for (int num8 = 0; num8 < aTaskTempl.SpecialParameters.UseItemIDs.Length; num8++)
				{
					if (aTaskTempl.SpecialParameters.UseItemIDs[num8].ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num8, GlobalData.TASKELEMENTS_TYPE.TASKS_SL_USE_ITEM_IDS, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTMonsterTemplId)
			{
				for (int num9 = 0; num9 < aTaskTempl.m_MonstersContrib.Length; num9++)
				{
					if (aTaskTempl.m_MonstersContrib[num9].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num9, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTERS_CONTRIB, aTaskTempl);
						return true;
					}
				}
				for (int num10 = 0; num10 < aTaskTempl.m_ulPropSummonedMonsters; num10++)
				{
					if (aTaskTempl.PropMonsterSummoned.m_Monsters[num10].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num10, GlobalData.TASKELEMENTS_TYPE.TASKS_PROP_SUMMONED_MONSTERS, aTaskTempl);
						return true;
					}
				}
				for (int num11 = 0; num11 < aTaskTempl.m_MonsterWanted.Length; num11++)
				{
					if (aTaskTempl.m_MonsterWanted[num11].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num11, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_WANTED_MONSTERS, aTaskTempl);
						return true;
					}
				}
				for (int num12 = 0; num12 < aTaskTempl.m_MonsterUnwanted.Length; num12++)
				{
					if (aTaskTempl.m_MonsterUnwanted[num12].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num12, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_UNWANTED_MONSTERS, aTaskTempl);
						return true;
					}
				}
				if (aTaskTempl.m_ulBindOnCarrierId.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_TM_BIND_CARRTER_ID, aTaskTempl);
					return true;
				}
				for (int num13 = 0; num13 < aTaskTempl.TaskEventMonsterData.Length; num13++)
				{
					if (aTaskTempl.TaskEventMonsterData[num13].Id.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num13, GlobalData.TASKELEMENTS_TYPE.TASKS_TASK_EVENT_MONSTER_DATA, aTaskTempl);
						return true;
					}
				}
				if (SearchIn_Award_m_SummonedMonsters(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTTitleId)
			{
				for (int num14 = 0; num14 < aTaskTempl.m_PremTitles.Length; num14++)
				{
					if (aTaskTempl.m_PremTitles[num14].ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num14, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_TITLES, aTaskTempl);
						return true;
					}
				}
				if (SearchIn_Award_m_pTitleAward(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTTransWldId)
			{
				if (aTaskTempl.m_ulTransWldId.ToString() == v)
				{
					select_treeNode(ME.treeView_tasks, indices);
					TaskElements.SelectElement(ME, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_TRANS_WLD_ID, aTaskTempl);
					return true;
				}
				if (SearchIn_Award_m_ulTransWldId(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTMonstersContrib)
			{
				for (int num15 = 0; num15 < aTaskTempl.m_MonstersContrib.Length; num15++)
				{
					if (aTaskTempl.m_MonstersContrib[num15].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num15, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTERS_CONTRIB, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTPremItems)
			{
				for (int num16 = 0; num16 < aTaskTempl.m_PremItems.Length; num16++)
				{
					if (aTaskTempl.m_PremItems[num16].m_ulItemTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num16, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_ITEMS, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTGivenItems)
			{
				for (int num17 = 0; num17 < aTaskTempl.m_GivenItems.Length; num17++)
				{
					if (aTaskTempl.m_GivenItems[num17].m_ulItemTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num17, GlobalData.TASKELEMENTS_TYPE.TASKS_GIVEN_ITEMS, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTPremTitles)
			{
				for (int num18 = 0; num18 < aTaskTempl.m_PremTitles.Length; num18++)
				{
					if (aTaskTempl.m_PremTitles[num18].ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num18, GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_TITLES, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTMonsterWantedMonster)
			{
				for (int num19 = 0; num19 < aTaskTempl.m_MonsterWanted.Length; num19++)
				{
					if (aTaskTempl.m_MonsterWanted[num19].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num19, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_WANTED_MONSTERS, aTaskTempl);
						return true;
					}
				}
				for (int num20 = 0; num20 < aTaskTempl.m_MonsterUnwanted.Length; num20++)
				{
					if (aTaskTempl.m_MonsterUnwanted[num20].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num20, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_UNWANTED_MONSTERS, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTMonsterWantedItem)
			{
				for (int num21 = 0; num21 < aTaskTempl.m_MonsterWanted.Length; num21++)
				{
					if (aTaskTempl.m_MonsterWanted[num21].m_ulDropItemId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num21, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_WANTED_ITEMS, aTaskTempl);
						return true;
					}
				}
				for (int num22 = 0; num22 < aTaskTempl.m_MonsterUnwanted.Length; num22++)
				{
					if (aTaskTempl.m_MonsterUnwanted[num22].m_ulDropItemId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num22, GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_UNWANTED_ITEMS, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTItemsWanted)
			{
				for (int num23 = 0; num23 < aTaskTempl.m_ItemsWanted.Length; num23++)
				{
					if (aTaskTempl.m_ItemsWanted[num23].m_ulItemTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num23, GlobalData.TASKELEMENTS_TYPE.TASKS_ITEMS_WANTED, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTTaskChar)
			{
				if (Settings.Fields.IgnoreColorCod)
				{
					for (int num24 = 0; num24 < aTaskTempl.m_pTaskChar.Length; num24++)
					{
						if (GlobalFunctions.ColorClean(tasksConvert.ShortsToUnicodeString(aTaskTempl.m_pTaskChar[num24])).ToLower().Contains(v.ToLower()))
						{
							select_treeNode(ME.treeView_tasks, indices);
							ME.tabControl1.SelectedIndex = 3;
							ME.dataGridView_m_pTaskChar.CurrentCell = ME.dataGridView_m_pTaskChar.Rows[num24].Cells[0];
							return true;
						}
					}
				}
				else
				{
					for (int num25 = 0; num25 < aTaskTempl.m_pTaskChar.Length; num25++)
					{
						if (tasksConvert.ShortsToUnicodeString(aTaskTempl.m_pTaskChar[num25]).ToLower().Contains(v.ToLower()))
						{
							select_treeNode(ME.treeView_tasks, indices);
							ME.tabControl1.SelectedIndex = 3;
							ME.dataGridView_m_pTaskChar.CurrentCell = ME.dataGridView_m_pTaskChar.Rows[num25].Cells[0];
							return true;
						}
					}
				}
				if (Settings.Fields.IgnoreColorCod)
				{
					for (int num26 = 0; num26 < aTaskTempl.PersonTaskChar.Length; num26++)
					{
						if (GlobalFunctions.ColorClean(tasksConvert.ShortsToUnicodeString(aTaskTempl.PersonTaskChar[num26])).ToLower().Contains(v.ToLower()))
						{
							select_treeNode(ME.treeView_tasks, indices);
							ME.tabControl1.SelectedIndex = 3;
							ME.dataGridView_PersonTaskChar.CurrentCell = ME.dataGridView_PersonTaskChar.Rows[num26].Cells[0];
							return true;
						}
					}
				}
				else
				{
					for (int num27 = 0; num27 < aTaskTempl.PersonTaskChar.Length; num27++)
					{
						if (tasksConvert.ShortsToUnicodeString(aTaskTempl.PersonTaskChar[num27]).ToLower().Contains(v.ToLower()))
						{
							select_treeNode(ME.treeView_tasks, indices);
							ME.tabControl1.SelectedIndex = 3;
							ME.dataGridView_PersonTaskChar.CurrentCell = ME.dataGridView_PersonTaskChar.Rows[num27].Cells[0];
							return true;
						}
					}
				}
			}
			if (type == SearchType.enumSTHomeItemsWanted)
			{
				for (int num28 = 0; num28 < aTaskTempl.m_HomeItemsWanted.Length; num28++)
				{
					if (aTaskTempl.m_HomeItemsWanted[num28].m_ulHomeItemTid.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num28, GlobalData.TASKELEMENTS_TYPE.TASKS_HOME_ITEMS_WANTED, aTaskTempl);
						return true;
					}
				}
			}
			if (type == SearchType.enumSTAwardItems && SearchIn_Award_m_CandItems(ME, indices, aTaskTempl, v))
			{
				return true;
			}
			if (type == SearchType.enumSTSummonedMonsters)
			{
				for (int num29 = 0; num29 < aTaskTempl.m_ulPropSummonedMonsters; num29++)
				{
					if (aTaskTempl.PropMonsterSummoned.m_Monsters[num29].m_ulMonsterTemplId.ToString() == v)
					{
						select_treeNode(ME.treeView_tasks, indices);
						TaskElements.SelectElement(ME, 0, 0, num29, GlobalData.TASKELEMENTS_TYPE.TASKS_PROP_SUMMONED_MONSTERS, aTaskTempl);
						return true;
					}
				}
				if (SearchIn_Award_m_SummonedMonsters(ME, indices, aTaskTempl, v))
				{
					return true;
				}
			}
			if (type == SearchType.enumSTRankingAward && SearchIn_Award_m_PQRankingAward(ME, indices, aTaskTempl, v))
			{
				return true;
			}
			if (type == SearchType.enumSTTitleAward && SearchIn_Award_m_pTitleAward(ME, indices, aTaskTempl, v))
			{
				return true;
			}
			if (type == SearchType.enumSTTexts)
			{
				if (Settings.Fields.IgnoreColorCod)
				{
					if (GlobalFunctions.ColorClean(aTaskTempl.Descript).ToLower().Contains(v.ToLower()))
					{
						select_treeNode(ME.treeView_tasks, indices);
						ME.tabControl1.SelectedIndex = 5;
						return true;
					}
				}
				else if (aTaskTempl.Descript.ToLower().Contains(v.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					ME.tabControl1.SelectedIndex = 5;
					return true;
				}
				if (Settings.Fields.IgnoreColorCod)
				{
					if (GlobalFunctions.ColorClean(aTaskTempl.OkText).ToLower().Contains(v.ToLower()))
					{
						select_treeNode(ME.treeView_tasks, indices);
						ME.tabControl1.SelectedIndex = 5;
						return true;
					}
				}
				else if (aTaskTempl.OkText.ToLower().Contains(v.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					ME.tabControl1.SelectedIndex = 5;
					return true;
				}
				if (Settings.Fields.IgnoreColorCod)
				{
					if (GlobalFunctions.ColorClean(aTaskTempl.NoText).ToLower().Contains(v.ToLower()))
					{
						select_treeNode(ME.treeView_tasks, indices);
						ME.tabControl1.SelectedIndex = 5;
						return true;
					}
				}
				else if (aTaskTempl.NoText.ToLower().Contains(v.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					ME.tabControl1.SelectedIndex = 5;
					return true;
				}
				if (Settings.Fields.IgnoreColorCod)
				{
					if (GlobalFunctions.ColorClean(aTaskTempl.Tribute).ToLower().Contains(v.ToLower()))
					{
						select_treeNode(ME.treeView_tasks, indices);
						ME.tabControl1.SelectedIndex = 5;
						return true;
					}
				}
				else if (aTaskTempl.Tribute.ToLower().Contains(v.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					ME.tabControl1.SelectedIndex = 5;
					return true;
				}
				if (SearchIn_windows(ME, indices, aTaskTempl.m_DelvTaskTalk, 0, v))
				{
					return true;
				}
				if (SearchIn_windows(ME, indices, aTaskTempl.m_UnqualifiedTaskTalk, 1, v))
				{
					return true;
				}
				if (SearchIn_windows(ME, indices, aTaskTempl.m_DelvItemTalk, 2, v))
				{
					return true;
				}
				if (SearchIn_windows(ME, indices, aTaskTempl.m_ExeTalk, 3, v))
				{
					return true;
				}
				if (SearchIn_windows(ME, indices, aTaskTempl.m_AwardTalk, 4, v))
				{
					return true;
				}
				if (SearchIn_options(ME, indices, aTaskTempl.m_DelvTaskTalk, 0, v))
				{
					return true;
				}
				if (SearchIn_options(ME, indices, aTaskTempl.m_UnqualifiedTaskTalk, 1, v))
				{
					return true;
				}
				if (SearchIn_options(ME, indices, aTaskTempl.m_DelvItemTalk, 2, v))
				{
					return true;
				}
				if (SearchIn_options(ME, indices, aTaskTempl.m_ExeTalk, 3, v))
				{
					return true;
				}
				if (SearchIn_options(ME, indices, aTaskTempl.m_AwardTalk, 4, v))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int[] next_treeNode(TreeNode selectedNode)
	{
		if (selectedNode == null)
		{
			return null;
		}
		int[] array = null;
		int[] array2 = new int[1];
		array = array2;
		if (selectedNode.Index > -1)
		{
			array = new int[selectedNode.Level + 1];
			bool flag = false;
			TreeNode treeNode = selectedNode;
			for (int num = array.Length - 1; num > -1; num--)
			{
				array[num] = treeNode.Index;
				if (treeNode == selectedNode && selectedNode.Nodes.Count > 0)
				{
					flag = true;
				}
				if (!flag)
				{
					if (treeNode.NextNode != null)
					{
						array[num]++;
						flag = true;
					}
					else
					{
						Array.Resize(ref array, array.Length - 1);
					}
				}
				treeNode = treeNode.Parent;
			}
			treeNode = selectedNode;
			while (treeNode.Nodes.Count > 0)
			{
				Array.Resize(ref array, array.Length + 1);
				array[array.Length - 1] = 0;
				treeNode = treeNode.Nodes[0];
			}
		}
		return array;
	}

	public static int[] next_task(int[] currentIndices)
	{
		int[] array = null;
		if (currentIndices.Length != 0)
		{
			array = new int[currentIndices.Length];
			ATaskTempl aTaskTempl = current_task(currentIndices);
			currentIndices.CopyTo(array, 0);
			if (aTaskTempl.m_nSubCount > 0)
			{
				Array.Resize(ref array, array.Length + 1);
				array[array.Length - 1] = 0;
				return array;
			}
			for (int num = array.Length - 1; num > 0; num--)
			{
				if (current_task(array).m_ulNextSibling != 0)
				{
					array[num]++;
					return array;
				}
				Array.Resize(ref array, array.Length - 1);
			}
			if (array[0] < GlobalProgramData.Tasks.Length - 1)
			{
				array[0]++;
				return array;
			}
		}
		return new int[0];
	}

	private static ATaskTempl current_task(int[] currentIndices)
	{
		if (currentIndices.Length == 0)
		{
			return null;
		}
		ATaskTempl aTaskTempl = GlobalProgramData.Tasks[currentIndices[0]];
		for (int i = 1; i < currentIndices.Length; i++)
		{
			aTaskTempl = aTaskTempl.pSub[currentIndices[i]];
		}
		return aTaskTempl;
	}

	private static void select_treeNode(TreeView treeView_tasks, int[] indices)
	{
		if (indices.Length != 0)
		{
			TreeNode treeNode = treeView_tasks.Nodes[indices[0]];
			for (int i = 1; i < indices.Length; i++)
			{
				treeNode = treeNode.Nodes[indices[i]];
			}
			treeView_tasks.SelectedNode = treeNode;
		}
	}

	private static bool SearchIn_Award_m_ulTransWldId(MainEditor ME, int[] indices, ATaskTempl t, string v)
	{
		if (t.m_Award_S.m_ulTransWldId.ToString() == v)
		{
			return SelectTask(ME, indices, t, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_TRANS_WLD_ID);
		}
		if (t.m_Award_F.m_ulTransWldId.ToString() == v)
		{
			return SelectTask(ME, indices, t, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_TRANS_WLD_ID);
		}
		for (int i = 0; i < t.m_AwByRatio_S.m_Awards.Length; i++)
		{
			if (t.m_AwByRatio_S.m_Awards[i].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, i, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int j = 0; j < t.m_AwByRatio_F.m_Awards.Length; j++)
		{
			if (t.m_AwByRatio_F.m_Awards[j].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, j, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int k = 0; k < t.m_AwByItems_S.m_Awards.Length; k++)
		{
			if (t.m_AwByItems_S.m_Awards[k].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, k, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int l = 0; l < t.m_AwByItems_F.m_Awards.Length; l++)
		{
			if (t.m_AwByItems_F.m_Awards[l].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, l, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int m = 0; m < t.AwByTaskEventRatio_S.m_Awards.Length; m++)
		{
			if (t.AwByTaskEventRatio_S.m_Awards[m].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, m, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int n = 0; n < t.AwByTaskEventRatio_F.m_Awards.Length; n++)
		{
			if (t.AwByTaskEventRatio_F.m_Awards[n].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, n, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int num = 0; num < t.AwByCarrierHp_S.m_Awards.Length; num++)
		{
			if (t.AwByCarrierHp_S.m_Awards[num].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, num, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int num2 = 0; num2 < t.AwByCarrierHp_F.m_Awards.Length; num2++)
		{
			if (t.AwByCarrierHp_F.m_Awards[num2].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, num2, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int num3 = 0; num3 < t.AwByVar_S.m_Awards.Length; num3++)
		{
			if (t.AwByVar_S.m_Awards[num3].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, num3, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		for (int num4 = 0; num4 < t.AwByVar_F.m_Awards.Length; num4++)
		{
			if (t.AwByVar_F.m_Awards[num4].m_ulTransWldId.ToString() == v)
			{
				return SelectTask(ME, indices, t, num4, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_TRANS_WLD_ID, EnableSelectAward: false);
			}
		}
		return false;
	}

	private static bool SearchIn_Award_m_lMonsCtrl(MainEditor ME, int[] indices, ATaskTempl t, string v)
	{
		if (t.m_Award_S.m_lMonsCtrl.ToString() == v)
		{
			return SelectTask(ME, indices, t, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_MONS_CTRL);
		}
		if (t.m_Award_F.m_lMonsCtrl.ToString() == v)
		{
			return SelectTask(ME, indices, t, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_MONS_CTRL);
		}
		for (int i = 0; i < t.m_AwByRatio_S.m_Awards.Length; i++)
		{
			if (t.m_AwByRatio_S.m_Awards[i].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, i, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int j = 0; j < t.m_AwByRatio_F.m_Awards.Length; j++)
		{
			if (t.m_AwByRatio_F.m_Awards[j].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, j, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int k = 0; k < t.m_AwByItems_S.m_Awards.Length; k++)
		{
			if (t.m_AwByItems_S.m_Awards[k].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, k, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int l = 0; l < t.m_AwByItems_F.m_Awards.Length; l++)
		{
			if (t.m_AwByItems_F.m_Awards[l].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, l, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int m = 0; m < t.AwByTaskEventRatio_S.m_Awards.Length; m++)
		{
			if (t.AwByTaskEventRatio_S.m_Awards[m].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, m, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int n = 0; n < t.AwByTaskEventRatio_F.m_Awards.Length; n++)
		{
			if (t.AwByTaskEventRatio_F.m_Awards[n].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, n, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int num = 0; num < t.AwByCarrierHp_S.m_Awards.Length; num++)
		{
			if (t.AwByCarrierHp_S.m_Awards[num].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, num, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int num2 = 0; num2 < t.AwByCarrierHp_F.m_Awards.Length; num2++)
		{
			if (t.AwByCarrierHp_F.m_Awards[num2].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, num2, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int num3 = 0; num3 < t.AwByVar_S.m_Awards.Length; num3++)
		{
			if (t.AwByVar_S.m_Awards[num3].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, num3, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_MONS_CTRL, EnableSelectAward: false);
			}
		}
		for (int num4 = 0; num4 < t.AwByVar_F.m_Awards.Length; num4++)
		{
			if (t.AwByVar_F.m_Awards[num4].m_lMonsCtrl.ToString() == v)
			{
				return SelectTask(ME, indices, t, num4, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_MONS_CTRL, EnableSelectAward: false);
			}
		}
		return false;
	}

	private static bool SearchIn_Award_m_CandItems(MainEditor ME, int[] indices, ATaskTempl t, string v)
	{
		for (int i = 0; i < t.m_Award_S.m_CandItems.Length; i++)
		{
			for (int j = 0; j < t.m_Award_S.m_CandItems[i].m_AwardItems.Length; j++)
			{
				if (t.m_Award_S.m_CandItems[i].m_AwardItems[j].m_ulItemTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, 0, i, j, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_CAND_ITEMS);
				}
			}
		}
		for (int k = 0; k < t.m_Award_F.m_CandItems.Length; k++)
		{
			for (int l = 0; l < t.m_Award_F.m_CandItems[k].m_AwardItems.Length; l++)
			{
				if (t.m_Award_F.m_CandItems[k].m_AwardItems[l].m_ulItemTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, 0, k, l, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_CAND_ITEMS);
				}
			}
		}
		for (int m = 0; m < t.m_AwByRatio_S.m_Awards.Length; m++)
		{
			for (int n = 0; n < t.m_AwByRatio_S.m_Awards[m].m_CandItems.Length; n++)
			{
				for (int num = 0; num < t.m_AwByRatio_S.m_Awards[m].m_CandItems[n].m_AwardItems.Length; num++)
				{
					if (t.m_AwByRatio_S.m_Awards[m].m_CandItems[n].m_AwardItems[num].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, m, n, num, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num2 = 0; num2 < t.m_AwByRatio_F.m_Awards.Length; num2++)
		{
			for (int num3 = 0; num3 < t.m_AwByRatio_F.m_Awards[num2].m_CandItems.Length; num3++)
			{
				for (int num4 = 0; num4 < t.m_AwByRatio_F.m_Awards[num2].m_CandItems[num3].m_AwardItems.Length; num4++)
				{
					if (t.m_AwByRatio_F.m_Awards[num2].m_CandItems[num3].m_AwardItems[num4].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num2, num3, num4, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num5 = 0; num5 < t.m_AwByItems_S.m_Awards.Length; num5++)
		{
			for (int num6 = 0; num6 < t.m_AwByItems_S.m_Awards[num5].m_CandItems.Length; num6++)
			{
				for (int num7 = 0; num7 < t.m_AwByItems_S.m_Awards[num5].m_CandItems[num6].m_AwardItems.Length; num7++)
				{
					if (t.m_AwByItems_S.m_Awards[num5].m_CandItems[num6].m_AwardItems[num7].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num5, num6, num7, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num8 = 0; num8 < t.m_AwByItems_F.m_Awards.Length; num8++)
		{
			for (int num9 = 0; num9 < t.m_AwByItems_F.m_Awards[num8].m_CandItems.Length; num9++)
			{
				for (int num10 = 0; num10 < t.m_AwByItems_F.m_Awards[num8].m_CandItems[num9].m_AwardItems.Length; num10++)
				{
					if (t.m_AwByItems_F.m_Awards[num8].m_CandItems[num9].m_AwardItems[num10].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num8, num9, num10, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num11 = 0; num11 < t.AwByTaskEventRatio_S.m_Awards.Length; num11++)
		{
			for (int num12 = 0; num12 < t.AwByTaskEventRatio_S.m_Awards[num11].m_CandItems.Length; num12++)
			{
				for (int num13 = 0; num13 < t.AwByTaskEventRatio_S.m_Awards[num11].m_CandItems[num12].m_AwardItems.Length; num13++)
				{
					if (t.AwByTaskEventRatio_S.m_Awards[num11].m_CandItems[num12].m_AwardItems[num13].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num11, num12, num13, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num14 = 0; num14 < t.AwByTaskEventRatio_F.m_Awards.Length; num14++)
		{
			for (int num15 = 0; num15 < t.AwByTaskEventRatio_F.m_Awards[num14].m_CandItems.Length; num15++)
			{
				for (int num16 = 0; num16 < t.AwByTaskEventRatio_F.m_Awards[num14].m_CandItems[num15].m_AwardItems.Length; num16++)
				{
					if (t.AwByTaskEventRatio_F.m_Awards[num14].m_CandItems[num15].m_AwardItems[num16].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num14, num15, num16, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num17 = 0; num17 < t.AwByCarrierHp_S.m_Awards.Length; num17++)
		{
			for (int num18 = 0; num18 < t.AwByCarrierHp_S.m_Awards[num17].m_CandItems.Length; num18++)
			{
				for (int num19 = 0; num19 < t.AwByCarrierHp_S.m_Awards[num17].m_CandItems[num18].m_AwardItems.Length; num19++)
				{
					if (t.AwByCarrierHp_S.m_Awards[num17].m_CandItems[num18].m_AwardItems[num19].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num17, num18, num19, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num20 = 0; num20 < t.AwByCarrierHp_F.m_Awards.Length; num20++)
		{
			for (int num21 = 0; num21 < t.AwByCarrierHp_F.m_Awards[num20].m_CandItems.Length; num21++)
			{
				for (int num22 = 0; num22 < t.AwByCarrierHp_F.m_Awards[num20].m_CandItems[num21].m_AwardItems.Length; num22++)
				{
					if (t.AwByCarrierHp_F.m_Awards[num20].m_CandItems[num21].m_AwardItems[num22].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num20, num21, num22, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num23 = 0; num23 < t.AwByVar_S.m_Awards.Length; num23++)
		{
			for (int num24 = 0; num24 < t.AwByVar_S.m_Awards[num23].m_CandItems.Length; num24++)
			{
				for (int num25 = 0; num25 < t.AwByVar_S.m_Awards[num23].m_CandItems[num24].m_AwardItems.Length; num25++)
				{
					if (t.AwByVar_S.m_Awards[num23].m_CandItems[num24].m_AwardItems[num25].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num23, num24, num25, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		for (int num26 = 0; num26 < t.AwByVar_F.m_Awards.Length; num26++)
		{
			for (int num27 = 0; num27 < t.AwByVar_F.m_Awards[num26].m_CandItems.Length; num27++)
			{
				for (int num28 = 0; num28 < t.AwByVar_F.m_Awards[num26].m_CandItems[num27].m_AwardItems.Length; num28++)
				{
					if (t.AwByVar_F.m_Awards[num26].m_CandItems[num27].m_AwardItems[num28].m_ulItemTemplId.ToString() == v)
					{
						return SelectTask(ME, indices, t, num26, num27, num28, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_CAND_ITEMS, EnableSelectAward: false);
					}
				}
			}
		}
		return false;
	}

	private static bool SearchIn_Award_m_SummonedMonsters(MainEditor ME, int[] indices, ATaskTempl t, string v)
	{
		for (int i = 0; i < t.m_Award_S.m_SummonedMonsters.m_Monsters.Length; i++)
		{
			if (t.m_Award_S.m_SummonedMonsters.m_Monsters[i].m_ulMonsterTemplId.ToString() == v)
			{
				return SelectTask(ME, indices, t, 0, 0, i, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_SUMMONED_MONSTERS);
			}
		}
		for (int j = 0; j < t.m_Award_F.m_SummonedMonsters.m_Monsters.Length; j++)
		{
			if (t.m_Award_F.m_SummonedMonsters.m_Monsters[j].m_ulMonsterTemplId.ToString() == v)
			{
				return SelectTask(ME, indices, t, 0, 0, j, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_SUMMONED_MONSTERS);
			}
		}
		for (int k = 0; k < t.m_AwByRatio_S.m_Awards.Length; k++)
		{
			for (int l = 0; l < t.m_AwByRatio_S.m_Awards[k].m_SummonedMonsters.m_Monsters.Length; l++)
			{
				if (t.m_AwByRatio_S.m_Awards[k].m_SummonedMonsters.m_Monsters[l].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, k, 0, l, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int m = 0; m < t.m_AwByRatio_F.m_Awards.Length; m++)
		{
			for (int n = 0; n < t.m_AwByRatio_F.m_Awards[m].m_SummonedMonsters.m_Monsters.Length; n++)
			{
				if (t.m_AwByRatio_F.m_Awards[m].m_SummonedMonsters.m_Monsters[n].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, m, 0, n, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num = 0; num < t.m_AwByItems_S.m_Awards.Length; num++)
		{
			for (int num2 = 0; num2 < t.m_AwByItems_S.m_Awards[num].m_SummonedMonsters.m_Monsters.Length; num2++)
			{
				if (t.m_AwByItems_S.m_Awards[num].m_SummonedMonsters.m_Monsters[num2].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num, 0, num2, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num3 = 0; num3 < t.m_AwByItems_F.m_Awards.Length; num3++)
		{
			for (int num4 = 0; num4 < t.m_AwByItems_F.m_Awards[num3].m_SummonedMonsters.m_Monsters.Length; num4++)
			{
				if (t.m_AwByItems_F.m_Awards[num3].m_SummonedMonsters.m_Monsters[num4].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num3, 0, num4, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num5 = 0; num5 < t.AwByTaskEventRatio_S.m_Awards.Length; num5++)
		{
			for (int num6 = 0; num6 < t.AwByTaskEventRatio_S.m_Awards[num5].m_SummonedMonsters.m_Monsters.Length; num6++)
			{
				if (t.AwByTaskEventRatio_S.m_Awards[num5].m_SummonedMonsters.m_Monsters[num6].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num5, 0, num6, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num7 = 0; num7 < t.AwByTaskEventRatio_F.m_Awards.Length; num7++)
		{
			for (int num8 = 0; num8 < t.AwByTaskEventRatio_F.m_Awards[num7].m_SummonedMonsters.m_Monsters.Length; num8++)
			{
				if (t.AwByTaskEventRatio_F.m_Awards[num7].m_SummonedMonsters.m_Monsters[num8].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num7, 0, num8, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num9 = 0; num9 < t.AwByCarrierHp_S.m_Awards.Length; num9++)
		{
			for (int num10 = 0; num10 < t.AwByCarrierHp_S.m_Awards[num9].m_SummonedMonsters.m_Monsters.Length; num10++)
			{
				if (t.AwByCarrierHp_S.m_Awards[num9].m_SummonedMonsters.m_Monsters[num10].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num9, 0, num10, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num11 = 0; num11 < t.AwByCarrierHp_F.m_Awards.Length; num11++)
		{
			for (int num12 = 0; num12 < t.AwByCarrierHp_F.m_Awards[num11].m_SummonedMonsters.m_Monsters.Length; num12++)
			{
				if (t.AwByCarrierHp_F.m_Awards[num11].m_SummonedMonsters.m_Monsters[num12].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num11, 0, num12, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num13 = 0; num13 < t.AwByVar_S.m_Awards.Length; num13++)
		{
			for (int num14 = 0; num14 < t.AwByVar_S.m_Awards[num13].m_SummonedMonsters.m_Monsters.Length; num14++)
			{
				if (t.AwByVar_S.m_Awards[num13].m_SummonedMonsters.m_Monsters[num14].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num13, 0, num14, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		for (int num15 = 0; num15 < t.AwByVar_F.m_Awards.Length; num15++)
		{
			for (int num16 = 0; num16 < t.AwByVar_F.m_Awards[num15].m_SummonedMonsters.m_Monsters.Length; num16++)
			{
				if (t.AwByVar_F.m_Awards[num15].m_SummonedMonsters.m_Monsters[num16].m_ulMonsterTemplId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num15, 0, num16, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_SUMMONED_MONSTERS, EnableSelectAward: false);
				}
			}
		}
		return false;
	}

	private static bool SearchIn_Award_m_PQRankingAward(MainEditor ME, int[] indices, ATaskTempl t, string v)
	{
		for (int i = 0; i < t.m_Award_S.m_PQRankingAward.m_RankingAward.Length; i++)
		{
			if (t.m_Award_S.m_PQRankingAward.m_RankingAward[i].m_ulAwardItemId.ToString() == v)
			{
				return SelectTask(ME, indices, t, 0, 0, i, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_PQ_RANKING_AWARD);
			}
		}
		for (int j = 0; j < t.m_Award_F.m_PQRankingAward.m_RankingAward.Length; j++)
		{
			if (t.m_Award_F.m_PQRankingAward.m_RankingAward[j].m_ulAwardItemId.ToString() == v)
			{
				return SelectTask(ME, indices, t, 0, 0, j, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_PQ_RANKING_AWARD);
			}
		}
		for (int k = 0; k < t.m_AwByRatio_S.m_Awards.Length; k++)
		{
			for (int l = 0; l < t.m_AwByRatio_S.m_Awards[k].m_PQRankingAward.m_RankingAward.Length; l++)
			{
				if (t.m_AwByRatio_S.m_Awards[k].m_PQRankingAward.m_RankingAward[l].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, k, 0, l, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int m = 0; m < t.m_AwByRatio_F.m_Awards.Length; m++)
		{
			for (int n = 0; n < t.m_AwByRatio_F.m_Awards[m].m_PQRankingAward.m_RankingAward.Length; n++)
			{
				if (t.m_AwByRatio_F.m_Awards[m].m_PQRankingAward.m_RankingAward[n].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, m, 0, n, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num = 0; num < t.m_AwByItems_S.m_Awards.Length; num++)
		{
			for (int num2 = 0; num2 < t.m_AwByItems_S.m_Awards[num].m_PQRankingAward.m_RankingAward.Length; num2++)
			{
				if (t.m_AwByItems_S.m_Awards[num].m_PQRankingAward.m_RankingAward[num2].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num, 0, num2, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num3 = 0; num3 < t.m_AwByItems_F.m_Awards.Length; num3++)
		{
			for (int num4 = 0; num4 < t.m_AwByItems_F.m_Awards[num3].m_PQRankingAward.m_RankingAward.Length; num4++)
			{
				if (t.m_AwByItems_F.m_Awards[num3].m_PQRankingAward.m_RankingAward[num4].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num3, 0, num4, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num5 = 0; num5 < t.AwByTaskEventRatio_S.m_Awards.Length; num5++)
		{
			for (int num6 = 0; num6 < t.AwByTaskEventRatio_S.m_Awards[num5].m_PQRankingAward.m_RankingAward.Length; num6++)
			{
				if (t.AwByTaskEventRatio_S.m_Awards[num5].m_PQRankingAward.m_RankingAward[num6].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num5, 0, num6, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num7 = 0; num7 < t.AwByTaskEventRatio_F.m_Awards.Length; num7++)
		{
			for (int num8 = 0; num8 < t.AwByTaskEventRatio_F.m_Awards[num7].m_PQRankingAward.m_RankingAward.Length; num8++)
			{
				if (t.AwByTaskEventRatio_F.m_Awards[num7].m_PQRankingAward.m_RankingAward[num8].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num7, 0, num8, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num9 = 0; num9 < t.AwByCarrierHp_S.m_Awards.Length; num9++)
		{
			for (int num10 = 0; num10 < t.AwByCarrierHp_S.m_Awards[num9].m_PQRankingAward.m_RankingAward.Length; num10++)
			{
				if (t.AwByCarrierHp_S.m_Awards[num9].m_PQRankingAward.m_RankingAward[num10].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num9, 0, num10, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num11 = 0; num11 < t.AwByCarrierHp_F.m_Awards.Length; num11++)
		{
			for (int num12 = 0; num12 < t.AwByCarrierHp_F.m_Awards[num11].m_PQRankingAward.m_RankingAward.Length; num12++)
			{
				if (t.AwByCarrierHp_F.m_Awards[num11].m_PQRankingAward.m_RankingAward[num12].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num11, 0, num12, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num13 = 0; num13 < t.AwByVar_S.m_Awards.Length; num13++)
		{
			for (int num14 = 0; num14 < t.AwByVar_S.m_Awards[num13].m_PQRankingAward.m_RankingAward.Length; num14++)
			{
				if (t.AwByVar_S.m_Awards[num13].m_PQRankingAward.m_RankingAward[num14].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num13, 0, num14, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num15 = 0; num15 < t.AwByVar_F.m_Awards.Length; num15++)
		{
			for (int num16 = 0; num16 < t.AwByVar_F.m_Awards[num15].m_PQRankingAward.m_RankingAward.Length; num16++)
			{
				if (t.AwByVar_F.m_Awards[num15].m_PQRankingAward.m_RankingAward[num16].m_ulAwardItemId.ToString() == v)
				{
					return SelectTask(ME, indices, t, num15, 0, num16, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_PQ_RANKING_AWARD, EnableSelectAward: false);
				}
			}
		}
		return false;
	}

	private static bool SearchIn_Award_m_plChangeKey(MainEditor MainWindow, int[] indices, ATaskTempl task, string value)
	{
		for (int i = 0; i < task.m_Award_S.m_plChangeKey.Length; i++)
		{
			if (task.m_Award_S.m_plChangeKey[i].ToString() == value)
			{
				return SelectTask(MainWindow, indices, task, 0, 0, i, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_CHANGE_KEY);
			}
		}
		for (int j = 0; j < task.m_Award_F.m_plChangeKey.Length; j++)
		{
			if (task.m_Award_F.m_plChangeKey[j].ToString() == value)
			{
				return SelectTask(MainWindow, indices, task, 0, 0, j, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_CHANGE_KEY);
			}
		}
		for (int k = 0; k < task.m_AwByRatio_S.m_Awards.Length; k++)
		{
			for (int l = 0; l < task.m_AwByRatio_S.m_Awards[k].m_plChangeKey.Length; l++)
			{
				if (task.m_AwByRatio_S.m_Awards[k].m_plChangeKey[l].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, k, 0, l, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int m = 0; m < task.m_AwByRatio_F.m_Awards.Length; m++)
		{
			for (int n = 0; n < task.m_AwByRatio_F.m_Awards[m].m_plChangeKey.Length; n++)
			{
				if (task.m_AwByRatio_F.m_Awards[m].m_plChangeKey[n].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, m, 0, n, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num = 0; num < task.m_AwByItems_S.m_Awards.Length; num++)
		{
			for (int num2 = 0; num2 < task.m_AwByItems_S.m_Awards[num].m_plChangeKey.Length; num2++)
			{
				if (task.m_AwByItems_S.m_Awards[num].m_plChangeKey[num2].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num, 0, num2, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num3 = 0; num3 < task.m_AwByItems_F.m_Awards.Length; num3++)
		{
			for (int num4 = 0; num4 < task.m_AwByItems_F.m_Awards[num3].m_plChangeKey.Length; num4++)
			{
				if (task.m_AwByItems_F.m_Awards[num3].m_plChangeKey[num4].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num3, 0, num4, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num5 = 0; num5 < task.AwByTaskEventRatio_S.m_Awards.Length; num5++)
		{
			for (int num6 = 0; num6 < task.AwByTaskEventRatio_S.m_Awards[num5].m_plChangeKey.Length; num6++)
			{
				if (task.AwByTaskEventRatio_S.m_Awards[num5].m_plChangeKey[num6].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num5, 0, num6, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num7 = 0; num7 < task.AwByTaskEventRatio_F.m_Awards.Length; num7++)
		{
			for (int num8 = 0; num8 < task.AwByTaskEventRatio_F.m_Awards[num7].m_plChangeKey.Length; num8++)
			{
				if (task.AwByTaskEventRatio_F.m_Awards[num7].m_plChangeKey[num8].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num7, 0, num8, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num9 = 0; num9 < task.AwByCarrierHp_S.m_Awards.Length; num9++)
		{
			for (int num10 = 0; num10 < task.AwByCarrierHp_S.m_Awards[num9].m_plChangeKey.Length; num10++)
			{
				if (task.AwByCarrierHp_S.m_Awards[num9].m_plChangeKey[num10].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num9, 0, num10, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num11 = 0; num11 < task.AwByCarrierHp_F.m_Awards.Length; num11++)
		{
			for (int num12 = 0; num12 < task.AwByCarrierHp_F.m_Awards[num11].m_plChangeKey.Length; num12++)
			{
				if (task.AwByCarrierHp_F.m_Awards[num11].m_plChangeKey[num12].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num11, 0, num12, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num13 = 0; num13 < task.AwByVar_S.m_Awards.Length; num13++)
		{
			for (int num14 = 0; num14 < task.AwByVar_S.m_Awards[num13].m_plChangeKey.Length; num14++)
			{
				if (task.AwByVar_S.m_Awards[num13].m_plChangeKey[num14].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num13, 0, num14, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		for (int num15 = 0; num15 < task.AwByVar_F.m_Awards.Length; num15++)
		{
			for (int num16 = 0; num16 < task.AwByVar_F.m_Awards[num15].m_plChangeKey.Length; num16++)
			{
				if (task.AwByVar_F.m_Awards[num15].m_plChangeKey[num16].ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num15, 0, num16, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_CHANGE_KEY, EnableSelectAward: false);
				}
			}
		}
		return false;
	}

	private static bool SearchIn_Award_m_pTitleAward(MainEditor MainWindow, int[] indices, ATaskTempl task, string value)
	{
		for (int i = 0; i < task.m_Award_S.m_pTitleAward.Length; i++)
		{
			if (task.m_Award_S.m_pTitleAward[i].m_ulTitleID.ToString() == value)
			{
				return SelectTask(MainWindow, indices, task, 0, 0, i, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_TITLE_AWARD);
			}
		}
		for (int j = 0; j < task.m_Award_F.m_pTitleAward.Length; j++)
		{
			if (task.m_Award_F.m_pTitleAward[j].m_ulTitleID.ToString() == value)
			{
				return SelectTask(MainWindow, indices, task, 0, 0, j, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_TITLE_AWARD);
			}
		}
		for (int k = 0; k < task.m_AwByRatio_S.m_Awards.Length; k++)
		{
			for (int l = 0; l < task.m_AwByRatio_S.m_Awards[k].m_pTitleAward.Length; l++)
			{
				if (task.m_AwByRatio_S.m_Awards[k].m_pTitleAward[l].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, k, 0, l, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int m = 0; m < task.m_AwByRatio_F.m_Awards.Length; m++)
		{
			for (int n = 0; n < task.m_AwByRatio_F.m_Awards[m].m_pTitleAward.Length; n++)
			{
				if (task.m_AwByRatio_F.m_Awards[m].m_pTitleAward[n].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, m, 0, n, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num = 0; num < task.m_AwByItems_S.m_Awards.Length; num++)
		{
			for (int num2 = 0; num2 < task.m_AwByItems_S.m_Awards[num].m_pTitleAward.Length; num2++)
			{
				if (task.m_AwByItems_S.m_Awards[num].m_pTitleAward[num2].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num, 0, num2, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num3 = 0; num3 < task.m_AwByItems_F.m_Awards.Length; num3++)
		{
			for (int num4 = 0; num4 < task.m_AwByItems_F.m_Awards[num3].m_pTitleAward.Length; num4++)
			{
				if (task.m_AwByItems_F.m_Awards[num3].m_pTitleAward[num4].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num3, 0, num4, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num5 = 0; num5 < task.AwByTaskEventRatio_S.m_Awards.Length; num5++)
		{
			for (int num6 = 0; num6 < task.AwByTaskEventRatio_S.m_Awards[num5].m_pTitleAward.Length; num6++)
			{
				if (task.AwByTaskEventRatio_S.m_Awards[num5].m_pTitleAward[num6].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num5, 0, num6, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num7 = 0; num7 < task.AwByTaskEventRatio_F.m_Awards.Length; num7++)
		{
			for (int num8 = 0; num8 < task.AwByTaskEventRatio_F.m_Awards[num7].m_pTitleAward.Length; num8++)
			{
				if (task.AwByTaskEventRatio_F.m_Awards[num7].m_pTitleAward[num8].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num7, 0, num8, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num9 = 0; num9 < task.AwByCarrierHp_S.m_Awards.Length; num9++)
		{
			for (int num10 = 0; num10 < task.AwByCarrierHp_S.m_Awards[num9].m_pTitleAward.Length; num10++)
			{
				if (task.AwByCarrierHp_S.m_Awards[num9].m_pTitleAward[num10].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num9, 0, num10, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num11 = 0; num11 < task.AwByCarrierHp_F.m_Awards.Length; num11++)
		{
			for (int num12 = 0; num12 < task.AwByCarrierHp_F.m_Awards[num11].m_pTitleAward.Length; num12++)
			{
				if (task.AwByCarrierHp_F.m_Awards[num11].m_pTitleAward[num12].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num11, 0, num12, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num13 = 0; num13 < task.AwByVar_S.m_Awards.Length; num13++)
		{
			for (int num14 = 0; num14 < task.AwByVar_S.m_Awards[num13].m_pTitleAward.Length; num14++)
			{
				if (task.AwByVar_S.m_Awards[num13].m_pTitleAward[num14].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num13, 0, num14, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		for (int num15 = 0; num15 < task.AwByVar_F.m_Awards.Length; num15++)
		{
			for (int num16 = 0; num16 < task.AwByVar_F.m_Awards[num15].m_pTitleAward.Length; num16++)
			{
				if (task.AwByVar_F.m_Awards[num15].m_pTitleAward[num16].m_ulTitleID.ToString() == value)
				{
					return SelectTask(MainWindow, indices, task, num15, 0, num16, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_TITLE_AWARD, EnableSelectAward: false);
				}
			}
		}
		return false;
	}

	private static bool SearchIn_Award_InviterAward(MainEditor M, int[] indices, ATaskTempl task, string value)
	{
		if (task.m_Award_S.m_iInviterAwardItem.ToString() == value)
		{
			return SelectTask(M, indices, task, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_INVITER_AWARD);
		}
		if (task.m_Award_F.m_iInviterAwardItem.ToString() == value)
		{
			return SelectTask(M, indices, task, 0, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_INVITER_AWARD);
		}
		for (int i = 0; i < task.m_AwByRatio_S.m_Awards.Length; i++)
		{
			if (task.m_AwByRatio_S.m_Awards[i].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, i, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int j = 0; j < task.m_AwByRatio_F.m_Awards.Length; j++)
		{
			if (task.m_AwByRatio_F.m_Awards[j].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, j, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int k = 0; k < task.m_AwByItems_S.m_Awards.Length; k++)
		{
			if (task.m_AwByItems_S.m_Awards[k].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, k, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int l = 0; l < task.m_AwByItems_F.m_Awards.Length; l++)
		{
			if (task.m_AwByItems_F.m_Awards[l].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, l, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int m = 0; m < task.AwByTaskEventRatio_S.m_Awards.Length; m++)
		{
			if (task.AwByTaskEventRatio_S.m_Awards[m].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, m, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int n = 0; n < task.AwByTaskEventRatio_F.m_Awards.Length; n++)
		{
			if (task.AwByTaskEventRatio_F.m_Awards[n].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, n, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int num = 0; num < task.AwByCarrierHp_S.m_Awards.Length; num++)
		{
			if (task.AwByCarrierHp_S.m_Awards[num].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, num, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int num2 = 0; num2 < task.AwByCarrierHp_F.m_Awards.Length; num2++)
		{
			if (task.AwByCarrierHp_F.m_Awards[num2].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, num2, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int num3 = 0; num3 < task.AwByVar_S.m_Awards.Length; num3++)
		{
			if (task.AwByVar_S.m_Awards[num3].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, num3, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		for (int num4 = 0; num4 < task.AwByVar_F.m_Awards.Length; num4++)
		{
			if (task.AwByVar_F.m_Awards[num4].m_iInviterAwardItem.ToString() == value)
			{
				return SelectTask(M, indices, task, num4, 0, 0, GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_INVITER_AWARD, EnableSelectAward: false);
			}
		}
		return false;
	}

	private static bool SearchIn_options(MainEditor ME, int[] indices, talk_proc talk_proc, int talk_proc_type, string value)
	{
		for (int i = 0; i < talk_proc.windows.Length; i++)
		{
			for (int j = 0; j < talk_proc.windows[i].options.Length; j++)
			{
				if (Settings.Fields.IgnoreColorCod)
				{
					if (GlobalFunctions.ColorClean(talk_proc.windows[i].options[j].optiontext).ToLower().Contains(value.ToLower()))
					{
						select_treeNode(ME.treeView_tasks, indices);
						ME.tabControl1.SelectedIndex = 5;
						ME.listBox_Talks.SelectedIndex = talk_proc_type;
						ME.listBox_Talk_windows.SelectedIndex = i;
						ME.listBox_Talk_windows_options.SelectedIndex = j;
						return true;
					}
				}
				else if (talk_proc.windows[i].options[j].optiontext.ToLower().Contains(value.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					ME.tabControl1.SelectedIndex = 5;
					ME.listBox_Talks.SelectedIndex = talk_proc_type;
					ME.listBox_Talk_windows.SelectedIndex = i;
					ME.listBox_Talk_windows_options.SelectedIndex = j;
					return true;
				}
			}
		}
		return false;
	}

	private static bool SearchIn_windows(MainEditor ME, int[] indices, talk_proc talk_proc, int talk_proc_type, string value)
	{
		for (int i = 0; i < talk_proc.windows.Length; i++)
		{
			if (Settings.Fields.IgnoreColorCod)
			{
				if (GlobalFunctions.ColorClean(talk_proc.windows[i].talktext).ToLower().Contains(value.ToLower()))
				{
					select_treeNode(ME.treeView_tasks, indices);
					ME.tabControl1.SelectedIndex = 5;
					ME.listBox_Talks.SelectedIndex = talk_proc_type;
					ME.listBox_Talk_windows.SelectedIndex = i;
					return true;
				}
			}
			else if (talk_proc.windows[i].talktext.ToLower().Contains(value.ToLower()))
			{
				select_treeNode(ME.treeView_tasks, indices);
				ME.tabControl1.SelectedIndex = 5;
				ME.listBox_Talks.SelectedIndex = talk_proc_type;
				ME.listBox_Talk_windows.SelectedIndex = i;
				return true;
			}
		}
		return false;
	}

	private static bool SelectTask(MainEditor MainWindow, int[] indices, ATaskTempl task, int AwardIndex, int ElementGroupIndex, int ElementIndex, GlobalData.TASKELEMENTS_TYPE ElementType, bool EnableSelectAward = true)
	{
		MainEditor.EnableSelectAward = EnableSelectAward;
		select_treeNode(MainWindow.treeView_tasks, indices);
		TaskElements.SelectElement(MainWindow, AwardIndex, 0, 0, ElementType, task);
		return true;
	}
}
