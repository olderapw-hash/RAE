using System.Windows.Forms;
using tasks;

namespace sTASKedit;

internal class TaskElements
{
	public const byte BASIC_PROPERTIES_PAGE_INDEX = 0;

	public const byte SPECIAL_PARAMETERS_PAGE_INDEX = 1;

	public const byte GIVEN_REQUIREMENTS_PAGE_INDEX = 2;

	public const byte COMPLETE_REQUIREMENTS_PAGE_INDEX = 3;

	public const byte AWARDS_PAGE_INDEX = 4;

	public const byte TEXT_PAGE_INDEX = 5;

	public static void SelectElement(MainEditor ME, int AwardIndex, int ElementGroupIndex, int ElementIndex, GlobalData.TASKELEMENTS_TYPE ElementType, ATaskTempl Task)
	{
		ME.listBox_Award_m_Ratios_m_Counts.SelectionMode = SelectionMode.One;
		switch (ElementType)
		{
		case GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_WORLD:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_REGION:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			ME.dataGridView_m_pDelvRegion.CurrentCell = ME.dataGridView_m_pDelvRegion.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_ENTER_REGION_WORLD:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_ENTER_REGION:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			ME.dataGridView_m_pEnterRegion.CurrentCell = ME.dataGridView_m_pEnterRegion.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_REGION_WORLD:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_REGION:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			ME.dataGridView_m_pLeaveRegion.CurrentCell = ME.dataGridView_m_pLeaveRegion.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_NPC:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_NPC:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 1;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 2;
			ME.dataGridView_m_plChangeKey.CurrentCell = ME.dataGridView_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTERS_CONTRIB:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 3;
			ME.dataGridView_m_MonstersContrib.CurrentCell = ME.dataGridView_m_MonstersContrib.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_1_KEY_VALUE_LEFT_NUM:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_1_KEY_VALUE_RIGHT_NUM:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_2_KEY_VALUE_LEFT_NUM:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FAIL_2_KEY_VALUE_RIGHT_NUM:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_ITEMS:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 0;
			ME.dataGridView_m_PremItems.CurrentCell = ME.dataGridView_m_PremItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_GIVEN_ITEMS:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 0;
			ME.dataGridView_m_GivenItems.CurrentCell = ME.dataGridView_m_GivenItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_1_KEY_VALUE_LEFT_NUM:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 2;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_1_KEY_VALUE_RIGHT_NUM:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 2;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_2_KEY_VALUE_LEFT_NUM:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 2;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_2_KEY_VALUE_RIGHT_NUM:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 2;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PREM_TITLES:
			ME.tabControl1.SelectedIndex = 2;
			ME.tabControl_GivenRequirements.SelectedIndex = 3;
			ME.dataGridView_m_PremTitles.CurrentCell = ME.dataGridView_m_PremTitles.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MATTERS_PLAYER_WANTED:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_PlayerWanted.CurrentCell = ME.dataGridView_m_PlayerWanted.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_WANTED_MONSTERS:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_MonsterWanted.CurrentCell = ME.dataGridView_m_MonsterWanted.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_UNWANTED_MONSTERS:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_MonsterUnwanted.CurrentCell = ME.dataGridView_m_MonsterUnwanted.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_WANTED_ITEMS:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_MonsterWanted.CurrentCell = ME.dataGridView_m_MonsterWanted.Rows[ElementIndex].Cells[2];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_MONSTER_UNWANTED_ITEMS:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_MonsterUnwanted.CurrentCell = ME.dataGridView_m_MonsterUnwanted.Rows[ElementIndex].Cells[2];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_ITEMS_WANTED:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_ItemsWanted.CurrentCell = ME.dataGridView_m_ItemsWanted.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_REACH_SITE_ID:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_REACH_SITE:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_pReachSite.CurrentCell = ME.dataGridView_m_pReachSite.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_TREASURE_ZONE_MAP_ID:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_SITE_ID:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_LEAVE_SITE:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_pLeaveSite.CurrentCell = ME.dataGridView_m_pLeaveSite.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_1_KEY_VALUE_LEFT_NUM:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_1_KEY_VALUE_RIGHT_NUM:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_2_KEY_VALUE_LEFT_NUM:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_FIN_2_KEY_VALUE_RIGHT_NUM:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_HOME_ITEMS_WANTED:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_m_HomeItemsWanted.CurrentCell = ME.dataGridView_m_HomeItemsWanted.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_TM_BIND_CARRTER_ID:
			ME.tabControl1.SelectedIndex = 3;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_TASK_EVENT_MONSTER_DATA:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_TaskEventMonsterData.CurrentCell = ME.dataGridView_TaskEventMonsterData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_TASK_EVENT_MINE_DATA:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_TaskEventMineData.CurrentCell = ME.dataGridView_TaskEventMineData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_TASK_EVENT_TASK_DATA:
			ME.tabControl1.SelectedIndex = 3;
			ME.dataGridView_TaskEventTaskData.CurrentCell = ME.dataGridView_TaskEventTaskData.Rows[ElementIndex].Cells[1];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 6;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 6;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 6;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 1;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_SL_USE_ITEM_IDS:
			ME.tabControl1.SelectedIndex = 1;
			ME.dataGridView_SpecialParameters_UseItemIDs.CurrentCell = ME.dataGridView_SpecialParameters_UseItemIDs.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_SL_COMPLETE_TASK_IDS:
			ME.tabControl1.SelectedIndex = 1;
			ME.dataGridView_SpecialParameters_CompleteTaskIDs.CurrentCell = ME.dataGridView_SpecialParameters_CompleteTaskIDs.Rows[ElementIndex].Cells[1];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_GLOBAL_KEY_FOR_AWARD_VAR:
			ME.tabControl1.SelectedIndex = 4;
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_TRANS_WLD_ID:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_MONS_CTRL:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_CAND_ITEMS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.checkedListBox_Award_m_CandItems_m_bRandChoose.SelectedIndex = ElementGroupIndex;
			ME.dataGridView_Award_m_CandItems_m_AwardItems.CurrentCell = ME.dataGridView_Award_m_CandItems_m_AwardItems.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_PQ_RANKING_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.CurrentCell = ME.dataGridView_Award_m_PQRankingAward_m_RankingAward.Rows[ElementIndex].Cells[3];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_CHANGE_KEY:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_plChangeKey.CurrentCell = ME.dataGridView_Award_m_plChangeKey.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_TITLE_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_pTitleAward.CurrentCell = ME.dataGridView_Award_m_pTitleAward.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.CurrentCell = ME.dataGridView_Award_m_SummonedMonsters_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_FACTION_TARGET_DATA:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			ME.dataGridView_Award_AwardFactionTargetData.CurrentCell = ME.dataGridView_Award_AwardFactionTargetData.Rows[ElementIndex].Cells[0];
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_SUCCESS_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_SUCCESS_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_SUCCESS_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_SUCCESS_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_SUCCESS_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_SUCCESS_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = true;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_FAIL_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_RATIO_FAIL_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_ITEMS_FAIL_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_TASK_EVENT_RATIO_FAIL_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_CARRIER_HP_RATIO_FAIL_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.listBox_Award_m_Ratios_m_Counts.SelectedIndex = AwardIndex;
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_AWARD_BY_VAR_FAIL_INVITER_AWARD:
			ME.tabControl1.SelectedIndex = 4;
			ME.tabControl_Awards.SelectedIndex = 0;
			ME.radioButton_AwardSuccess.Checked = false;
			ME.dataGridView_AwByVar_AwardVar.CurrentCell = ME.dataGridView_AwByVar_AwardVar.Rows[AwardIndex].Cells[0];
			MainEditor.EnableSelectAward = true;
			ME.select_award(null, null);
			break;
		case GlobalData.TASKELEMENTS_TYPE.TASKS_PROP_SUMMONED_MONSTERS:
			ME.tabControl1.SelectedIndex = 0;
			ME.tabControl_BasicProperties.SelectedIndex = 4;
			ME.dataGridView_PropMonsterSummoned_m_Monsters.CurrentCell = ME.dataGridView_PropMonsterSummoned_m_Monsters.Rows[ElementIndex].Cells[0];
			break;
		}
		ME.listBox_Award_m_Ratios_m_Counts.SelectionMode = SelectionMode.MultiExtended;
	}
}
