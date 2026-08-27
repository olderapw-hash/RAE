using System;
using System.Collections.Generic;
using System.IO;

namespace tasks;

public class ATaskTemplFixedData
{
	// A task expression is serialized as a fixed block of 64 characters followed
	// by 64 pairs of Int32 values.  Corrupt or incompatible task layouts used to
	// let an arbitrary Int32 become an array length, allocating several gigabytes
	// before the record parser eventually failed.  Real task records stay far
	// below this limit; reject impossible counts before allocating anything.
	// TaskInterface.h (cliente 1.5.3): TASK_AWARD_MAX_DISPLAY_EXP_CNT = 32.
	// Aceitar valores maiores permite que um registro desalinhado reserve centenas
	// de megabytes antes que o leitor perceba que a missão é incompatível.
	private const int MaxSafeExpressionGroups = 32;

	private static void ValidateExpressionGroupCount(int count, BinaryReader reader, string field)
	{
		if (count < 0 || count > MaxSafeExpressionGroups)
		{
			throw new InvalidDataException(field + " inválido no tasks.data: " + count + ".");
		}

		const long bytesPerGroup = (64L * 2L) + (64L * 8L);
		long remaining = reader.BaseStream.Length - reader.BaseStream.Position;
		if ((long)count * bytesPerGroup > remaining)
		{
			throw new InvalidDataException(field + " ultrapassa o limite do registro do tasks.data.");
		}
	}

	public int m_ID;

	public short[] m_pszSignature = new short[0];

	public short[] m_szName = new short[30];

	public AWARD_CARRIER_HP_SCALE AwByCarrierHp_F { get; set; } = new AWARD_CARRIER_HP_SCALE();

	public AWARD_CARRIER_HP_SCALE AwByCarrierHp_S { get; set; } = new AWARD_CARRIER_HP_SCALE();

	public AWARD_DATA m_Award_F { get; set; } = new AWARD_DATA();

	public AWARD_DATA m_Award_S { get; set; } = new AWARD_DATA();

	public AWARD_ITEMS_SCALE m_AwByItems_F { get; set; } = new AWARD_ITEMS_SCALE();

	public AWARD_ITEMS_SCALE m_AwByItems_S { get; set; } = new AWARD_ITEMS_SCALE();

	public AWARD_MONSTERS_SUMMONED PropMonsterSummoned { get; set; } = new AWARD_MONSTERS_SUMMONED();

	public AWARD_RATIO_SCALE AwByTaskEventRatio_F { get; set; } = new AWARD_RATIO_SCALE();

	public AWARD_RATIO_SCALE AwByTaskEventRatio_S { get; set; } = new AWARD_RATIO_SCALE();

	public AWARD_RATIO_SCALE m_AwByRatio_F { get; set; } = new AWARD_RATIO_SCALE();

	public AWARD_RATIO_SCALE m_AwByRatio_S { get; set; } = new AWARD_RATIO_SCALE();

	public AWARD_VAR_SCALE AwByVar_F { get; set; } = new AWARD_VAR_SCALE();

	public AWARD_VAR_SCALE AwByVar_S { get; set; } = new AWARD_VAR_SCALE();

	public CHANGE_KEY[] m_pChangeKey { get; set; } = new CHANGE_KEY[0];

	public CHANGE_KEY[] m_pHistoryChangeKey { get; set; } = new CHANGE_KEY[0];

	public CHANGE_KEY[] m_pPersonChangeKey { get; set; } = new CHANGE_KEY[0];

	public COMPARE_KEY_VALUE m_Fin1HistoryKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Fin1KeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Fin1PersonKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Fin2HistoryKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Fin2KeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Fin2PersonKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prem1HistoryKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prem1KeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prem1PersonKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prem2HistoryKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prem2KeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prem2PersonKeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prop1KeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prop1KeyValue_personal { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prop2KeyValue { get; set; } = new COMPARE_KEY_VALUE();

	public COMPARE_KEY_VALUE m_Prop2KeyValue_personal { get; set; } = new COMPARE_KEY_VALUE();

	public HOME_ITEM_WANTED[] m_HomeItemsWanted { get; set; } = new HOME_ITEM_WANTED[0];

	public ITEM_WANTED[] m_GivenItems { get; set; } = new ITEM_WANTED[0];

	public ITEM_WANTED[] m_ItemsWanted { get; set; } = new ITEM_WANTED[0];

	public ITEM_WANTED[] m_PremItems { get; set; } = new ITEM_WANTED[0];

	public ITEM_WANTED[] m_pChangeSceneRemoveItemRegionNum { get; set; } = new ITEM_WANTED[0];

	public ITEM_WANTED[] m_pSubmitItemWanted { get; set; } = new ITEM_WANTED[0];

	public MONSTERS_CONTRIB[] m_MonstersContrib { get; set; } = new MONSTERS_CONTRIB[0];

	public MONSTER_WANTED[] m_MonsterUnwanted { get; set; } = new MONSTER_WANTED[0];

	public MONSTER_WANTED[] m_MonsterWanted { get; set; } = new MONSTER_WANTED[0];

	public PLAYER_WANTED[] m_PlayerWanted { get; set; } = new PLAYER_WANTED[0];

	public SPECIAL_PARAMETERS SpecialParameters { get; set; } = new SPECIAL_PARAMETERS();

	public TASK_EXPRESSION[][] HistoryExpArr { get; set; } = new TASK_EXPRESSION[0][];

	public TASK_EXPRESSION[][] PersonExpArr { get; set; } = new TASK_EXPRESSION[0][];

	public TASK_EXPRESSION[][] m_pExpArr { get; set; } = new TASK_EXPRESSION[0][];

	public TASK_EXPRESSION[][] m_pPQExpArr { get; set; } = new TASK_EXPRESSION[0][];

	public TEAM_MEM_WANTED[] m_TeamMemsWanted { get; set; } = new TEAM_MEM_WANTED[0];

	public TSMNPCServices[] m_pTSMNPCServices { get; set; } = new TSMNPCServices[0];

	public TSMTargetTask[] m_pTSMTargetTask { get; set; } = new TSMTargetTask[0];

	public TaskEventData[] TaskEventMineData { get; set; } = new TaskEventData[0];

	public TaskEventData[] TaskEventMonsterData { get; set; } = new TaskEventData[0];

	public TaskEventData[] TaskEventTaskData { get; set; } = new TaskEventData[0];

	public Task_Region[] m_pChangeSceneRemoveNum { get; set; } = new Task_Region[0];

	public Task_Region[] m_pDelvRegion { get; set; } = new Task_Region[0];

	public Task_Region[] m_pEnterRegion { get; set; } = new Task_Region[0];

	public Task_Region[] m_pLeaveRegion { get; set; } = new Task_Region[0];

	public Task_Region[] m_pLeaveSite { get; set; } = new Task_Region[0];

	public Task_Region[] m_pReachSite { get; set; } = new Task_Region[0];

	public VAGUE_PROMPT_INFO[] m_pVaguePromptInfo { get; set; } = new VAGUE_PROMPT_INFO[0];

	public ZONE_VERT m_TransPt { get; set; } = new ZONE_VERT();

	public ZONE_VERT m_TreasureStartZone { get; set; } = new ZONE_VERT();

	public bool m_bPremNeedCompHistory { get; set; }

	public bool m_bAbsFail { get; set; }

	public bool m_bAbsTime { get; set; }

	public bool m_bAccountTaskLimit { get; set; }

	public bool m_bAllFail { get; set; }

	public bool m_bAllSucc { get; set; }

	public bool m_bAllowBatchAward { get; set; }

	public bool m_bAutoDeliver { get; set; }

	public bool m_bAutoDeliverHighPriority { get; set; }

	public bool m_bAvailFrequency { get; set; }

	public bool m_bFailIconStateID { get; set; }

	public bool m_bMethodTotalItemsWanted { get; set; }

	public bool m_bPremTotalItemsWanted { get; set; }

	public bool m_bBecomeMentor { get; set; }

	public bool m_bBindedRecaller { get; set; }

	public bool m_bCanAwardOnCarrier { get; set; }

	public bool m_bCanGiveUp { get; set; } = true;

	public bool m_bCanRedo { get; set; } = true;

	public bool m_bCanRedoAfterFailure { get; set; } = true;

	public bool m_bCanSeekOut { get; set; }

	public bool m_bCapFail { get; set; }

	public bool m_bCapSucc { get; set; }

	public bool m_bChangePQRanking { get; set; }

	public bool m_bCharTime { get; set; }

	public bool m_bCheckExp { get; set; }

	public bool m_bCheckFactionMember { get; set; }

	public bool m_bCheckInventorySize { get; set; }

	public bool m_bCheckLieMoLevel { get; set; }

	public bool m_bCheckPanguEquip { get; set; }

	public bool m_bCheckRealmExp { get; set; }

	public bool m_bCheckStorageSize { get; set; }

	public bool m_bCheckTeammate { get; set; }

	public bool m_bCheckTradeTime { get; set; }

	public bool m_bCheckYuMoLevel { get; set; }

	public bool m_bChooseOne { get; set; }

	public bool m_bClearAcquired { get; set; } = true;

	public bool m_bClearAsGiveUp { get; set; }

	public bool m_bClearContrib { get; set; }

	public bool m_bCntByMemPos { get; set; }

	public bool m_bCompareItemAndInventory { get; set; }

	public bool m_bCoupleOnly { get; set; }

	public bool m_bCrossServer { get; set; }

	public bool m_bDeathTrig { get; set; }

	public bool m_bDeliverByUI { get; set; }

	public bool m_bDeliverInHostHome { get; set; }

	public bool m_bDeliverySkill { get; set; }

	public bool m_bDelvInZone { get; set; }

	public bool m_bDiscardedTask { get; set; }

	public bool m_bDismAsSelfFail { get; set; }

	public bool m_bDisplayInExclusiveUI { get; set; }

	public bool m_bDisplayInTitleTaskUI { get; set; }

	public bool m_bDistinguishedOcc { get; set; }

	public bool m_bDoNotShowGfx { get; set; }

	public bool m_bEnterRegionFail { get; set; }

	public bool m_bExeChildInOrder { get; set; }

	public bool m_bFailAsPlayerDie { get; set; }

	public bool m_bFinHistoryNeedComp { get; set; } = true;

	public bool m_bFinNeedComp { get; set; } = true;

	public bool m_bFinPersonNeedComp { get; set; } = true;

	public bool m_bFinishInHostHome { get; set; }

	public bool m_bGM { get; set; }

	public bool m_bHasSign { get; set; }

	public bool m_bHidden { get; set; }

	public bool m_bHideOtherPlayer { get; set; }

	public bool m_bHistoryVarTask { get; set; }

	public bool m_bHomeTask { get; set; }

	public bool m_bIsLibraryTask { get; set; }

	public bool m_bIsUniqueStorageTask { get; set; }

	public bool m_bItemNotTakeOff { get; set; }

	public bool m_bKeyTask { get; set; }

	public bool m_bLeaveFactionFail { get; set; }

	public bool m_bLeaveForceFail { get; set; }

	public bool m_bLeaveRegionFail { get; set; }

	public bool m_bMarriage { get; set; }

	public bool m_bMethodItemsRandOne { get; set; }

	public bool m_bMonsterTotalCount { get; set; }

	public bool m_bMultiNpcTalk { get; set; }

	public bool m_bNeedRecord { get; set; }

	public bool m_bNextTimeFail { get; set; }

	public bool m_bNoCheckTitleGot { get; set; }

	public bool m_bNotClearItemWhenFailed { get; set; }

	public bool m_bNotIncCntWhenFailed { get; set; }

	public bool m_bNotOpenWithItem { get; set; }

	public bool m_bOfflineFail { get; set; }

	public bool m_bPQSubTask { get; set; }

	public bool m_bPQTask { get; set; }

	public bool m_bParentAlsoFail { get; set; } = true;

	public bool m_bParentAlsoSucc { get; set; }

	public bool m_bPremCheckForce { get; set; }

	public bool m_bPremCheckPanguLevel { get; set; }

	public bool m_bPremCheckRealmExpFull { get; set; }

	public bool m_bPremCheckRealmLevel { get; set; }

	public bool m_bPremCheckReincarnation { get; set; }

	public bool m_bPremFaction { get; set; }

	public bool m_bPremHistoryNeedComp { get; set; }

	public bool m_bPremHomeStorageTask { get; set; }

	public bool m_bPremIsKing { get; set; }

	public bool m_bPremItemsAnyOne { get; set; }

	public bool m_bPremNeedComp { get; set; }

	public bool m_bPremNoHome { get; set; }

	public bool m_bPremNotInTeam { get; set; }

	public bool m_bPremReachArenaWinCount { get; set; }

	public bool m_bPremiseWeddingOwner { get; set; }

	public bool m_bPremise_Spouse { get; set; }

	public bool m_bPropNeedComp { get; set; }

	public bool m_bPropNeedComp_personal { get; set; }

	public bool m_bRandOne { get; set; }

	public bool m_bRankPre { get; set; }

	public bool m_bRcvByTeam { get; set; }

	public bool m_bRcvChckMem { get; set; }

	public bool m_bReadyToNotifyServer { get; set; }

	public bool m_bRecordDeliverTime { get; set; }

	public bool m_bRecordFnshCnt { get; set; }

	public bool m_bRecordReset { get; set; }

	public bool m_bReturnCampPower { get; set; }

	public bool m_bRoleTaskLimit { get; set; }

	public bool m_bSharedAchieved { get; set; }

	public bool m_bSharedTask { get; set; }

	public bool m_bShieldUser { get; set; }

	public bool m_bShowAchievementSeriesId { get; set; }

	public bool m_bShowByCharTime { get; set; } = true;

	public bool m_bShowByDeposit { get; set; } = true;

	public bool m_bShowByExpNotFull { get; set; }

	public bool m_bShowByFaction { get; set; } = true;

	public bool m_bShowByFactionContrib { get; set; } = true;

	public bool m_bShowByFactionMoney { get; set; }

	public bool m_bShowByFactionPersonScore { get; set; }

	public bool m_bShowByFactionScore { get; set; }

	public bool m_bShowByForce { get; set; } = true;

	public bool m_bShowByForceActivityLevel { get; set; } = true;

	public bool m_bShowByForceContribution { get; set; } = true;

	public bool m_bShowByForceExp { get; set; } = true;

	public bool m_bShowByForceReputation { get; set; } = true;

	public bool m_bShowByForceSP { get; set; } = true;

	public bool m_bShowByGender { get; set; } = true;

	public bool m_bShowByGeneralCard { get; set; } = true;

	public bool m_bShowByGeneralCardRank { get; set; } = true;

	public bool m_bShowByHistoryStage { get; set; } = true;

	public bool m_bShowByHomeFactoryLevel { get; set; }

	public bool m_bShowByHomeFlourish { get; set; }

	public bool m_bShowByHomeLevel { get; set; }

	public bool m_bShowByHomeResourceLevel { get; set; }

	public bool m_bShowByHomeStorageTask { get; set; }

	public bool m_bShowByIconStateID { get; set; }

	public bool m_bShowByItems { get; set; } = true;

	public bool m_bShowByKing { get; set; } = true;

	public bool m_bShowByLev { get; set; } = true;

	public bool m_bShowByNeedRecordTasksNum { get; set; } = true;

	public bool m_bShowByNotInTeam { get; set; } = true;

	public bool m_bShowByOccup { get; set; } = true;

	public bool m_bShowByPeriod { get; set; } = true;

	public bool m_bShowByPreTask { get; set; } = true;

	public bool m_bShowByRMB { get; set; } = true;

	public bool m_bShowByReachArenaWinCount { get; set; }

	public bool m_bShowByRealmExpNotFull { get; set; }

	public bool m_bShowByRealmLevel { get; set; } = true;

	public bool m_bShowByReincarnation { get; set; } = true;

	public bool m_bShowByRepu { get; set; } = true;

	public bool m_bShowBySpouse { get; set; } = true;

	public bool m_bShowByTeam { get; set; } = true;

	public bool m_bShowByTitle { get; set; }

	public bool m_bShowByTradeTime { get; set; }

	public bool m_bShowByTransformed { get; set; }

	public bool m_bShowByVIPLevel { get; set; }

	public bool m_bShowByWeddingOwner { get; set; } = true;

	public bool m_bShowCamp { get; set; }

	public bool m_bShowCampPower { get; set; }

	public bool m_bShowCoupleIntimacy { get; set; }

	public bool m_bShowDailyActivityPremise { get; set; }

	public bool m_bShowDeposit2 { get; set; }

	public bool m_bShowDirection { get; set; } = true;

	public bool m_bShowExploreIcon { get; set; }

	public bool m_bShowGfxFinished { get; set; }

	public bool m_bShowMentorMorality { get; set; }

	public bool m_bShowMentorStudentValue { get; set; }

	public bool m_bShowMethod { get; set; }

	public bool m_bShowNeedFriendPoint { get; set; }

	public bool m_bShowPackSizePremise { get; set; }

	public bool m_bShowPanguEquipPremise { get; set; }

	public bool m_bShowPrompt { get; set; } = true;

	public bool m_bShowPropertyPremis { get; set; }

	public bool m_bSkillTask { get; set; }

	public bool m_bSpecialLogic { get; set; }

	public bool m_bSwitchSceneFail { get; set; }

	public bool m_bTeamHaveRecaller { get; set; }

	public bool m_bTeamwork { get; set; }

	public bool m_bTowerTask { get; set; }

	public bool m_bTransTo { get; set; }

	public bool m_bTrigCtrl { get; set; }

	public bool m_bUsedInTokenShop { get; set; }

	public bool m_bVaguePromptingMode { get; set; }

	public bool m_bWarTaskAward { get; set; }

	public bool m_bWriteSpecialLog { get; set; }

	public byte m_DynTaskType { get; set; }

	public byte m_cEffectiveGameServer { get; set; }

	public byte m_cPremInventorySizeMax { get; set; }

	public byte m_cPremInventorySizeMin { get; set; }

	public byte m_cPremStorageSizeMax { get; set; }

	public byte m_cPremStorageSizeMin { get; set; }

	public byte m_iNeededTasksLeastNum { get; set; }

	public byte m_iSlotMachineType { get; set; }

	public byte m_iTinyGameType { get; set; }

	public byte m_ucPremiseTransformedForm { get; set; } = byte.MaxValue;

	public byte m_ucTransformedForm { get; set; }

	public byte m_ucZoneSide { get; set; } = 1;

	public byte m_ucZonesNumX { get; set; } = 1;

	public byte m_ucZonesNumZ { get; set; } = 1;

	public byte[] CombinedSwitches { get; set; } = new byte[21];

	public byte[] m_pbChangeType { get; set; } = new byte[0];

	public byte[] m_pbHistoryChangeType { get; set; } = new byte[0];

	public byte[] m_pbPersonChangeType { get; set; } = new byte[0];

	public byte[] m_tmType { get; set; } = new byte[24];

	public char[][] HistoryExp { get; set; } = new char[0][];

	public char[][] PersonExp { get; set; } = new char[0][];

	public char[][] m_pszExp { get; set; } = new char[0][];

	public char[][] m_pszPQExp { get; set; } = new char[0][];

	public float camera_pos_x { get; set; }

	public float camera_pos_y { get; set; }

	public float camera_pos_z { get; set; }

	public float camera_quat_a { get; set; }

	public float camera_quat_x { get; set; }

	public float camera_quat_y { get; set; }

	public float camera_quat_z { get; set; }

	public float camera_rotate_angle { get; set; }

	public float camera_take_seconds { get; set; }

	public float camera_target_pos_x { get; set; }

	public float camera_target_pos_y { get; set; }

	public float camera_target_pos_z { get; set; }

	public float camera_target_quat_a { get; set; }

	public float camera_target_quat_x { get; set; }

	public float camera_target_quat_y { get; set; }

	public float camera_target_quat_z { get; set; }

	public float m_fCntMemDist { get; set; }

	public float m_fLibraryTasksProbability { get; set; }

	public float m_fRcvMemDist { get; set; }

	public float m_fSuccDist { get; set; }

	public float m_fTeammateDist { get; set; }

	public float m_fVaguePromptRadius { get; set; }

	public float m_fVaguePromptX { get; set; }

	public float m_fVaguePromptY { get; set; }

	public int m_iCameraMovementID { get; set; }

	public int AwByCarrierHp_FPointer { get; set; }

	public int AwByCarrierHp_SPointer { get; set; }

	public int AwByTaskEventRatio_FPointer { get; set; }

	public int AwByTaskEventRatio_SPointer { get; set; }

	public int AwByVar_FPointer { get; set; }

	public int AwByVar_SPointer { get; set; }

	public int SpecialParametersPointer { get; set; }

	public int TMIconStateDescID { get; set; }

	public int TaskEventMineDataPointer { get; set; }

	public int TaskEventMonsterDataPointer { get; set; }

	public int TaskEventTaskDataPointer { get; set; }

	public int TransformedDescID { get; set; }

	public int camera_rotate_axis { get; set; }

	public int m_AwByItems_FPointer { get; set; }

	public int m_AwByItems_SPointer { get; set; }

	public int m_AwByRatio_FPointer { get; set; }

	public int m_AwByRatio_SPointer { get; set; }

	public int m_Award_FPointer { get; set; }

	public int m_Award_SPointer { get; set; }

	public int m_GivenItemsPointer { get; set; }

	public int m_HintConfigId { get; set; }

	public int m_HomeItemsWantedPointer { get; set; }

	public int m_ItemsWantedPointer { get; set; }

	public int m_MonsterWantedPointer { get; set; }

	public int m_MonstersContribPointer { get; set; }

	public int m_PlayerWantedPointer { get; set; }

	public int m_PremItemsPointer { get; set; }

	public int m_PremTitlesPointer { get; set; }

	public int m_TaskEventType { get; set; }

	public int m_TeamMemsWantedPointer { get; set; }

	public int m_bPremCheckMaxHistoryLevel { get; set; }

	public int m_chatGroupId { get; set; }

	public int m_enumFinishType { get; set; }

	public int m_enumMethod { get; set; }

	public int m_iAchievementSeriesId { get; set; }

	public int m_iCamp { get; set; }

	public int m_iCampPower { get; set; }

	public int m_iCharEndTime { get; set; }

	public int m_iCharStartTime { get; set; }

	public int m_iDeliveredSkillID { get; set; }

	public int m_iDeliveredSkillLevel { get; set; }

	public int m_iFactionContribWanted { get; set; }

	public int m_iFactionExpContribWanted { get; set; }

	public int m_iFactionMember { get; set; }

	public int m_iGfxType { get; set; }

	public int m_iGuessStringID { get; set; }

	public int m_iHideOtherPlayerTime { get; set; }

	public int m_iHintConfig { get; set; }

	public int m_iKeyWordIndex { get; set; }

	public int m_iMaskDisableIcon { get; set; }

	public int m_iNeedFriendPoint { get; set; }

	public int m_iPanguEquipLevel { get; set; }

	public int m_iPanguEquipQuality { get; set; }

	public int m_iPanguEquipSlot { get; set; }

	public int m_iPanguEquipYear { get; set; }

	public int m_iPremArenaWinCount { get; set; }

	public int m_iPremCoupleIntimacy { get; set; }

	public int m_iPremDailyActivityValue { get; set; }

	public int m_iPremFactionMoney { get; set; }

	public int m_iPremFactionPersonScore { get; set; }

	public int m_iPremFactionScore { get; set; }

	public int m_iPremForce { get; set; }

	public int m_iPremForceActivityLevel { get; set; } = -1;

	public int m_iPremForceContribution { get; set; }

	public int m_iPremForceExp { get; set; }

	public int m_iPremForceReputation { get; set; }

	public int m_iPremForceSP { get; set; }

	public int m_iPremGeneralCardRank { get; set; } = -1;

	public int m_iPremHomeFactoryLevelMax { get; set; }

	public int m_iPremHomeFactoryLevelMin { get; set; }

	public int m_iPremHomeFactoryLevelType { get; set; }

	public int m_iPremHomeFlourishMax { get; set; }

	public int m_iPremHomeFlourishMin { get; set; }

	public int m_iPremHomeLevelMax { get; set; }

	public int m_iPremHomeLevelMin { get; set; }

	public int m_iPremHomeResourceLevelMax { get; set; }

	public int m_iPremHomeResourceLevelMin { get; set; }

	public int m_iPremHomeResourceLevelType { get; set; }

	public int m_iPremLieMoLevelMax { get; set; }

	public int m_iPremLieMoLevelMin { get; set; }

	public int m_iPremMentorMorality { get; set; }

	public int m_iPremMentorStudentValue { get; set; }

	public int m_iPremNeedRecordTasksNum { get; set; }

	public int m_iPremTitleNumRequired { get; set; }

	public int m_iPremTitleNumTotal { get; set; }

	public int m_iPremYuMoLevelMax { get; set; }

	public int m_iPremYuMoLevelMin { get; set; }

	public int m_iPremiseFactionContrib { get; set; }

	public int m_iPremise_FactionRole { get; set; } = 6;

	public int m_iRankGradeMax { get; set; }

	public int m_iRankGradeMin { get; set; }

	public int m_iRankType { get; set; }

	public int m_iTriggerEvent { get; set; }

	public int m_iVIPLevelMax { get; set; }

	public int m_iVIPLevelMin { get; set; }

	public int m_ulFailIconStateID { get; set; }

	public int m_iVerifyStateLayer { get; set; }

	public int m_iWorldContribution { get; set; }

	public int m_lAvailFrequency { get; set; }

	public int m_lFrequencyNum { get; set; }

	public int m_lGlobalKeyForAwardVar { get; set; }

	public int m_lHistoryKeyForAwardVar { get; set; }

	public int m_lMonsCtrl { get; set; }

	public int m_lPeriodLimit { get; set; } = 1;

	public int m_lPersonKeyForAwardVar { get; set; }

	public int m_lPremise_RepuMax { get; set; }

	public int m_lPremise_Reputation { get; set; }

	public int m_nFinExp1AndOrExp2 { get; set; }

	public int m_nFinHistoryExp1AndOrExp2 { get; set; }

	public int m_nFinPersonExp1AndOrExp2 { get; set; }

	public int m_nPremExp1AndOrExp2 { get; set; }

	public int m_nPremHistoryExp1AndOrExp2 { get; set; }

	public int m_nPremPersonExp1AndOrExp2 { get; set; }

	public int m_nPropExp1AndOrExp2 { get; set; }

	public int m_nPropExp1AndOrExp2_personal { get; set; }

	public int m_pDelvRegionPointer { get; set; }

	public int m_pEnterRegionPointer { get; set; }

	public int m_pExpArrPointer { get; set; }

	public int m_pLeaveRegionPointer { get; set; }

	public int m_pLeaveSitePointer { get; set; }

	public int m_pPQExpArrPointer { get; set; }

	public int m_plChangeKeyPointer { get; set; }

	public int m_plChangeKeyValuePointer { get; set; }

	public int m_pbChangeTypePointer { get; set; }

	public int m_pReachSitePointer { get; set; }

	public int m_pTaskCharPointer { get; set; }

	public int m_pszExpPointer { get; set; }

	public int m_pszPQExpPointer { get; set; }

	public int m_pszSignaturePointer { get; set; }

	public int m_tmEndPointer { get; set; }

	public int m_tmStartPointer { get; set; }

	public int m_uiEmotion { get; set; }

	public int m_ulAccountTaskLimitCnt { get; set; }

	public int m_ulAwardNPC { get; set; }

	public int m_ulAwardType_F { get; set; }

	public int m_ulAwardType_S { get; set; }

	public int m_ulBindOnCarrierId { get; set; }

	public int m_ulChangeHistoryKeyCnt { get; set; }

	public int m_ulChangeKeyCnt { get; set; }

	public int m_ulChangePersonKeyCnt { get; set; }

	public int m_ulCharTimeGreaterThan { get; set; }

	public int m_ulCoTaskCond { get; set; }

	public int m_ulCrossServerId { get; set; } = 1;

	public int m_ulDelvNPC { get; set; }

	public int m_ulDelvRegionCnt { get; set; }

	public int m_ulDelvWorld { get; set; }

	public int m_ulEnterRegionCnt { get; set; }

	public int m_ulEnterRegionWorld { get; set; }

	public int m_ulExpCnt { get; set; }

	public int m_ulFirstChild { get; set; }

	public int m_ulGender { get; set; }

	public int m_ulGivenCmnCount { get; set; }

	public int m_ulGivenItems { get; set; }

	public int m_ulGivenTskCount { get; set; }

	public int m_ulGoldWanted2 { get; set; }

	public int m_ulGoldWanted { get; set; }

	public int m_ulGrowthTarget { get; set; }

	public int m_ulHistoryExpCnt { get; set; }

	public int m_ulHistoryTaskCharCnt { get; set; }

	public int m_ulHomeItemsWanted { get; set; }

	public int m_ulIconStateIDForAwardVar { get; set; }

	public int m_ulInventorySlotNum { get; set; }

	public int m_ulItemsWanted { get; set; }

	public int m_ulLeaveRegionCnt { get; set; }

	public int m_ulLeaveRegionWorld { get; set; }

	public int m_ulLeaveSiteCnt { get; set; }

	public int m_ulLeaveSiteId { get; set; }

	public int m_ulMaxReceiver { get; set; }

	public int m_ulMonsterContribCnt { get; set; }

	public int m_ulMonsterWanted { get; set; }

	public int m_ulMutexTaskCount { get; set; }

	public int m_ulNPCDestSite { get; set; }

	public int m_ulNPCMoving { get; set; }

	public int m_ulNPCToProtect { get; set; }

	public int m_ulNeededTaskCount { get; set; }

	public int m_ulNextSibling { get; set; }

	public int m_ulOccupations { get; set; }

	public int m_ulPQExpCnt { get; set; }

	public int m_ulParent { get; set; }

	public int m_ulPersonExpCnt { get; set; }

	public int m_ulPersonTaskCharCnt { get; set; }

	public int m_ulPlayerWanted { get; set; }

	public int m_ulPremDeposit2 { get; set; }

	public int m_ulPremGeneralCardCount { get; set; }

	public int m_ulPremGeneralCardRankCount { get; set; }

	public int m_ulPremIconStateID { get; set; }

	public int m_ulPremItems { get; set; }

	public int m_ulPremRMBMax { get; set; }

	public int m_ulPremRMBMin { get; set; }

	public int m_ulPremRealmLevelMax { get; set; }

	public int m_ulPremRealmLevelMin { get; set; }

	public int m_ulPremReincarnationMax { get; set; }

	public int m_ulPremReincarnationMin { get; set; }

	public int m_ulPremise_Cotask { get; set; }

	public int m_ulPremise_Deposit { get; set; }

	public int m_ulPremise_Faction { get; set; }

	public int m_ulPremise_Lev_Max { get; set; }

	public int m_ulPremise_Lev_Min { get; set; }

	public int m_ulPremise_Period { get; set; }

	public int m_ulPremise_Task_Count { get; set; }

	public int m_ulPremise_Task_Least_Num { get; set; }

	public int m_ulPrevSibling { get; set; }

	public int m_ulPropSummonedMonsters { get; set; }

	public int m_ulProtectTimeLen { get; set; }

	public int m_ulReachLevel { get; set; }

	public int m_ulReachRealmLevel { get; set; }

	public int m_ulReachReincarnationCount { get; set; }

	public int m_ulReachSiteCnt { get; set; }

	public int m_ulReachSiteId { get; set; }

	public int m_ulSpecialAward { get; set; }

	public int m_ulSuitableLevel { get; set; }

	public int m_ulTMHomeLevelType { get; set; }

	public int m_ulTMIconStateID { get; set; }

	public int m_ulTMReachArenaCount { get; set; }

	public int m_ulTMReachArenaWinCount { get; set; }

	public int m_ulTMReachHomeFlourish { get; set; }

	public int m_ulTMReachHomeLevel { get; set; }

	public int m_ulTaskCharCnt { get; set; }

	public int m_ulTeamMemsWanted { get; set; }

	public int m_ulTimeLimit { get; set; }

	public int m_ulTimetable { get; set; }

	public int m_ulTransWldId { get; set; }

	public int m_ulType { get; set; }

	public int m_ulVerifyStateLayerID { get; set; }

	public int m_ulWaitTime { get; set; }

	public int x_SpecialParametersCount { get; set; }

	public int[] m_Occupations { get; set; } = new int[18];

	public int[] m_PremTitles { get; set; } = new int[0];

	public int[] m_iPremHistoryStageIndex { get; set; } = new int[2];

	public int[] m_lSkillLev { get; set; } = new int[4];

	public int[] m_plChangeKey { get; set; } = new int[0];

	public int[] m_plChangeKeyValue2 { get; set; } = new int[0];

	public int[] m_plChangeKeyValue { get; set; } = new int[0];

	public int[] m_plHistoryChangeKey { get; set; } = new int[0];

	public int[] m_plHistoryChangeKeyValue2 { get; set; } = new int[0];

	public int[] m_plHistoryChangeKeyValue { get; set; } = new int[0];

	public int[] m_plPersonChangeKey { get; set; } = new int[0];

	public int[] m_plPersonChangeKeyValue2 { get; set; } = new int[0];

	public int[] m_plPersonChangeKeyValue { get; set; } = new int[0];

	public int[] m_ulMutexTasks { get; set; } = new int[20];

	public int[] m_ulNeededTasks { get; set; } = new int[20];

	public int[] m_ulPremise_Tasks { get; set; } = new int[20];

	public short m_FactionPersonScore { get; set; }

	public short m_usIDSpace { get; set; }

	public short m_usPremise_Cotask_Space { get; set; }

	public short m_usTaskEventMineCount { get; set; }

	public short m_usTaskEventMonsterCount { get; set; }

	public short m_usTaskEventTaskCount { get; set; }

	public short m_usTaskEventTimeOrScore { get; set; }

	public short m_usZoneMapID { get; set; } = 1;

	public short[] m_TaskEventName { get; set; } = new short[30];

	public short[] m_szShowDialogName { get; set; } = new short[20];

	public short[] m_usMutexTasksSpace { get; set; } = new short[20];

	public short[] m_usNeededTasksSpace { get; set; } = new short[20];

	public short[] m_usPremise_Tasks_Space { get; set; } = new short[20];

	public short[][] HistoryTaskChar { get; set; } = new short[0][];

	public short[][] PersonTaskChar { get; set; } = new short[0][];

	public short[][] m_pTaskChar { get; set; } = new short[0][];

	public task_tm m_tmAbsFailTime { get; set; } = new task_tm();

	public task_tm m_tmAvailFrequency { get; set; } = new task_tm();

	public task_tm m_tmCharEndTime { get; set; } = new task_tm();

	public task_tm m_tmNextFailTime { get; set; } = new task_tm();

	public task_tm[] m_tmEnd { get; set; } = new task_tm[0];

	public task_tm[] m_tmStart { get; set; } = new task_tm[0];

	public uint m_uSpecialMethodNpcServicesCount { get; set; }

	public uint m_uSpecialMethodNpcServicesLeastLeastCount { get; set; }

	public uint m_uSpecialMethodParm1 { get; set; }

	public uint m_uSpecialMethodParm2 { get; set; }

	public uint m_uSpecialMethodParm3 { get; set; }

	public uint m_uSpecialMethodTargetTaskCount { get; set; }

	public uint m_uSpecialMethodTargetTaskLeastCount { get; set; }

	public uint m_uSpecialMethodType { get; set; }

	public uint m_ulChangeSceneRemoveItemRegionNum { get; set; }

	public uint m_ulChangeSceneRemoveNum { get; set; }

	public uint m_ulDailyActivityValue { get; set; }

	public uint m_ulGivenDongluCmnCount { get; set; }

	public uint m_ulGivenRelicCount { get; set; }

	public uint m_ulMonsterShapeID { get; set; }

	public uint m_ulMonsterUnwanted { get; set; }

	public uint m_ulPremPanguLevelMax { get; set; }

	public uint m_ulPremPanguLevelMin { get; set; }

	public uint m_ulPremPanguLevelYear { get; set; }

	public uint m_ulSubmitItemWantedNum { get; set; }

	public uint m_ulTransmitPointID { get; set; }

	public uint m_ulVaguePromptNumbers { get; set; }

	public string Name
	{
		get
		{
			return tasksConvert.decrypt(m_ID, m_szName);
		}
		set
		{
			m_szName = tasksConvert.encrypt(m_ID, value, 30, appendZero: false);
		}
	}

	public string Signature
	{
		get
		{
			return tasksConvert.decrypt(m_ID, m_pszSignature);
		}
		set
		{
			m_pszSignature = tasksConvert.encrypt(m_ID, value, 30, appendZero: false);
		}
	}

	public void logic_read_task_data_struct(int version, BinaryReader br)
	{
		List<Action<int, BinaryReader>> list = new List<Action<int, BinaryReader>>
		{
			logic_read_task_data_struct_01, logic_read_task_data_struct_02, logic_read_task_data_struct_03, logic_read_task_data_struct_04, logic_read_task_data_struct_05, logic_read_task_data_struct_06, logic_read_task_data_struct_07, logic_read_task_data_struct_08, logic_read_task_data_struct_09, logic_read_task_data_struct_10,
			logic_read_task_data_struct_11, logic_read_task_data_struct_12, logic_read_task_data_struct_13, logic_read_task_data_struct_14, logic_read_task_data_struct_15, logic_read_task_data_struct_16, logic_read_task_data_struct_17, logic_read_task_data_struct_18, logic_read_task_data_struct_19, logic_read_task_data_struct_20,
			logic_read_task_data_struct_21, logic_read_task_data_struct_22, logic_read_task_data_struct_23, logic_read_task_data_struct_24, logic_read_task_data_struct_25, logic_read_task_data_struct_26, logic_read_task_data_struct_27, logic_read_task_data_struct_28, logic_read_task_data_struct_29, logic_read_task_data_struct_30,
			logic_read_task_data_struct_31, logic_read_task_data_struct_32, logic_read_task_data_struct_33, logic_read_task_data_struct_34, logic_read_task_data_struct_35, logic_read_task_data_struct_36, logic_read_task_data_struct_37, logic_read_task_data_struct_38, logic_read_task_data_struct_39, logic_read_task_data_struct_40,
			logic_read_task_data_struct_41, logic_read_task_data_struct_42, logic_read_task_data_struct_43, logic_read_task_data_struct_44, logic_read_task_data_struct_45, logic_read_task_data_struct_46, logic_read_task_data_struct_47, logic_read_task_data_struct_48, logic_read_task_data_struct_49, logic_read_task_data_struct_50,
			logic_read_task_data_struct_51, logic_read_task_data_struct_52, logic_read_task_data_struct_53, logic_read_task_data_struct_54, logic_read_task_data_struct_55, logic_read_task_data_struct_56, logic_read_task_data_struct_57, logic_read_task_data_struct_58
		};
		for (int i = 0; i < list.Count; i++)
		{
			list[i](version, br);
		}
	}

	private void logic_read_task_data_struct_01(int version, BinaryReader br)
	{
		if (version >= 153)
		{
			m_usIDSpace = br.ReadInt16();
		}
		m_ID = br.ReadInt32();
		m_szName = GlobalFunctions.ReadNameChars(30, br);
		if (version < 135)
		{
			m_bHasSign = br.ReadBoolean();
		}
		if (version < 176)
		{
			m_pszSignaturePointer = br.ReadInt32();
		}
		m_ulType = br.ReadInt32();
		m_ulTimeLimit = br.ReadInt32();
	}

	private void logic_read_task_data_struct_02(int version, BinaryReader br)
	{
		if (version >= 68)
		{
			if (version < 135)
			{
				m_bOfflineFail = br.ReadBoolean();
			}
			m_bAbsFail = br.ReadBoolean();
			task_tm.Read(version, br, m_tmAbsFailTime);
			if (version >= 175)
			{
				m_bNextTimeFail = br.ReadBoolean();
				task_tm.Read(version, br, m_tmNextFailTime);
			}
			if (version < 135)
			{
				m_bItemNotTakeOff = br.ReadBoolean();
			}
		}
		if (version >= 52 && version < 135)
		{
			m_bAbsTime = br.ReadBoolean();
		}
		m_ulTimetable = br.ReadInt32();
		if (version >= 52)
		{
			int maxTimetableSize = GlobalFunctions.GetMaxTimetableSize(version);
			for (int i = 0; i < maxTimetableSize; i++)
			{
				m_tmType[i] = br.ReadByte();
			}
		}
		if (version < 176)
		{
			m_tmStartPointer = br.ReadInt32();
			m_tmEndPointer = br.ReadInt32();
		}
		if (version >= 52)
		{
			m_lAvailFrequency = br.ReadInt32();
			m_lFrequencyNum = br.ReadInt32();
		}
		if (version >= 191)
		{
			m_lPeriodLimit = br.ReadInt32();
		}
		if (version >= 175)
		{
			m_bAvailFrequency = br.ReadBoolean();
			task_tm.Read(version, br, m_tmAvailFrequency);
		}
	}

	private void logic_read_task_data_struct_03(int version, BinaryReader br)
	{
		if (version < 135)
		{
			m_bChooseOne = br.ReadBoolean();
			m_bRandOne = br.ReadBoolean();
			m_bExeChildInOrder = br.ReadBoolean();
			m_bParentAlsoFail = br.ReadBoolean();
			m_bParentAlsoSucc = br.ReadBoolean();
			m_bCanGiveUp = br.ReadBoolean();
			m_bCanRedo = br.ReadBoolean();
			m_bCanRedoAfterFailure = br.ReadBoolean();
			m_bClearAsGiveUp = br.ReadBoolean();
			m_bNeedRecord = br.ReadBoolean();
			m_bFailAsPlayerDie = br.ReadBoolean();
		}
		m_ulMaxReceiver = br.ReadInt32();
		if (version < 135)
		{
			m_bDelvInZone = br.ReadBoolean();
		}
		m_ulDelvWorld = br.ReadInt32();
	}

	private void logic_read_task_data_struct_04(int version, BinaryReader br)
	{
		if (version >= 80)
		{
			m_ulDelvRegionCnt = br.ReadInt32();
			if (version < 176)
			{
				m_pDelvRegionPointer = br.ReadInt32();
			}
		}
		else
		{
			m_ulDelvRegionCnt = 1;
			m_pDelvRegion = new Task_Region[m_ulDelvRegionCnt];
			m_pDelvRegion[0] = new Task_Region();
			Task_Region.Read(version, br, m_pDelvRegion[0]);
			m_pDelvRegion[0].MapID = m_ulDelvWorld;
		}
	}

	private void logic_read_task_data_struct_05(int version, BinaryReader br)
	{
		if (version >= 68)
		{
			if (version < 135)
			{
				m_bEnterRegionFail = br.ReadBoolean();
			}
			m_ulEnterRegionWorld = br.ReadInt32();
			if (version >= 80)
			{
				m_ulEnterRegionCnt = br.ReadInt32();
				if (version < 176)
				{
					m_pEnterRegionPointer = br.ReadInt32();
				}
			}
			else
			{
				m_ulEnterRegionCnt = 1;
				m_pEnterRegion = new Task_Region[m_ulEnterRegionCnt];
				m_pEnterRegion[0] = new Task_Region();
				Task_Region.Read(version, br, m_pEnterRegion[0]);
				m_pEnterRegion[0].MapID = m_ulEnterRegionWorld;
			}
		}
		else
		{
			m_pEnterRegion = new Task_Region[0];
		}
	}

	private void logic_read_task_data_struct_06(int version, BinaryReader br)
	{
		if (version >= 68)
		{
			if (version < 135)
			{
				m_bLeaveRegionFail = br.ReadBoolean();
			}
			m_ulLeaveRegionWorld = br.ReadInt32();
			if (version >= 80)
			{
				m_ulLeaveRegionCnt = br.ReadInt32();
				if (version < 176)
				{
					m_pLeaveRegionPointer = br.ReadInt32();
				}
			}
			else
			{
				m_ulLeaveRegionCnt = 1;
				m_pLeaveRegion = new Task_Region[m_ulLeaveRegionCnt];
				m_pLeaveRegion[0] = new Task_Region();
				Task_Region.Read(version, br, m_pLeaveRegion[0]);
				m_pLeaveRegion[0].MapID = m_ulLeaveRegionWorld;
			}
		}
		else
		{
			m_pLeaveRegion = new Task_Region[0];
		}
	}

	private void logic_read_task_data_struct_07(int version, BinaryReader br)
	{
		if (version >= 97 && version < 135)
		{
			m_bLeaveForceFail = br.ReadBoolean();
		}
		if (version < 135)
		{
			m_bTransTo = br.ReadBoolean();
		}
		m_ulTransWldId = br.ReadInt32();
		ZONE_VERT.Read(version, br, m_TransPt);
		if (version >= 52)
		{
			m_lMonsCtrl = br.ReadInt32();
			if (version < 135)
			{
				m_bTrigCtrl = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_08(int version, BinaryReader br)
	{
		if (version < 135)
		{
			m_bAutoDeliver = br.ReadBoolean();
			if (version >= 84)
			{
				m_bDisplayInExclusiveUI = br.ReadBoolean();
			}
			if (version >= 89)
			{
				m_bReadyToNotifyServer = br.ReadBoolean();
			}
			if (version >= 116)
			{
				m_bUsedInTokenShop = br.ReadBoolean();
			}
			m_bDeathTrig = br.ReadBoolean();
			m_bClearAcquired = br.ReadBoolean();
		}
		m_ulSuitableLevel = br.ReadInt32();
		if (version < 135)
		{
			m_bShowPrompt = br.ReadBoolean();
			m_bKeyTask = br.ReadBoolean();
		}
		m_ulDelvNPC = br.ReadInt32();
		m_ulAwardNPC = br.ReadInt32();
	}

	private void logic_read_task_data_struct_09(int version, BinaryReader br)
	{
		if (version >= 198)
		{
			m_ulChangeKeyCnt = br.ReadInt32();
			m_ulChangePersonKeyCnt = br.ReadInt32();
			m_ulChangeHistoryKeyCnt = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_10(int version, BinaryReader br)
	{
		if (version < 135)
		{
			m_bSkillTask = br.ReadBoolean();
			if (version >= 52)
			{
				m_bCanSeekOut = br.ReadBoolean();
				m_bShowDirection = br.ReadBoolean();
			}
			if (version >= 55)
			{
				m_bMarriage = br.ReadBoolean();
			}
			// O layout nativo v125 do cliente 1.5.3 mantém o contador e os
			// três ponteiros de change-key imediatamente após m_bMarriage.
			// Eles ocupam 16 bytes no bloco fixo mesmo quando os ponteiros não
			// são utilizados pelo código gerenciado.
			if (version == 125)
			{
				m_ulChangeKeyCnt = br.ReadInt32();
				m_plChangeKeyPointer = br.ReadInt32();
				m_plChangeKeyValuePointer = br.ReadInt32();
				m_pbChangeTypePointer = br.ReadInt32();
			}
		}
		if (version >= 63 && version < 135)
		{
			m_bSwitchSceneFail = br.ReadBoolean();
			m_bHidden = br.ReadBoolean();
		}
		if (version >= 78)
		{
			if (version < 135)
			{
				m_bDeliverySkill = br.ReadBoolean();
			}
			m_iDeliveredSkillID = br.ReadInt32();
			m_iDeliveredSkillLevel = br.ReadInt32();
			if (version < 135)
			{
				m_bShowGfxFinished = br.ReadBoolean();
			}
		}
		if (version >= 79 && version < 135)
		{
			m_bChangePQRanking = br.ReadBoolean();
		}
		if (version >= 81)
		{
			if (version < 135)
			{
				m_bCompareItemAndInventory = br.ReadBoolean();
			}
			m_ulInventorySlotNum = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_11(int version, BinaryReader br)
	{
		if (version < 135)
		{
			if (version >= 123)
			{
				m_bTowerTask = br.ReadBoolean();
			}
			if (version >= 126)
			{
				m_bHomeTask = br.ReadBoolean();
			}
			if (version >= 128)
			{
				m_bDeliverInHostHome = br.ReadBoolean();
				m_bFinishInHostHome = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_12(int version, BinaryReader br)
	{
		if (version >= 75)
		{
			if (version < 135)
			{
				m_bPQTask = br.ReadBoolean();
			}
			m_ulPQExpCnt = br.ReadInt32();
			if (version < 176)
			{
				m_pszPQExpPointer = br.ReadInt32();
				m_pPQExpArrPointer = br.ReadInt32();
			}
			if (version < 135)
			{
				m_bPQSubTask = br.ReadBoolean();
				m_bClearContrib = br.ReadBoolean();
			}
			m_ulMonsterContribCnt = br.ReadInt32();
			if (version < 176)
			{
				m_MonstersContribPointer = br.ReadInt32();
			}
		}
	}

	private void logic_read_task_data_struct_13(int version, BinaryReader br)
	{
		if (version >= 91)
		{
			m_iPremNeedRecordTasksNum = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByNeedRecordTasksNum = br.ReadBoolean();
			}
		}
		if (version >= 87)
		{
			m_iPremiseFactionContrib = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByFactionContrib = br.ReadBoolean();
			}
		}
		if (version < 135)
		{
			if (version >= 75)
			{
				m_bAccountTaskLimit = br.ReadBoolean();
			}
			if (version >= 115)
			{
				m_bRoleTaskLimit = br.ReadBoolean();
			}
		}
		if (version >= 75)
		{
			m_ulAccountTaskLimitCnt = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_14(int version, BinaryReader br)
	{
		if (version < 135)
		{
			if (version >= 105)
			{
				m_bLeaveFactionFail = br.ReadBoolean();
			}
			if (version >= 111)
			{
				m_bNotIncCntWhenFailed = br.ReadBoolean();
			}
			if (version >= 108)
			{
				m_bNotClearItemWhenFailed = br.ReadBoolean();
			}
			if (version >= 110)
			{
				m_bDisplayInTitleTaskUI = br.ReadBoolean();
			}
		}
		if (version >= 146)
		{
			m_iFactionMember = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_15(int version, BinaryReader br)
	{
		if (version >= 161)
		{
			m_ulCrossServerId = br.ReadInt32();
			m_ulIconStateIDForAwardVar = br.ReadInt32();
			m_lGlobalKeyForAwardVar = br.ReadInt32();
		}
		if (version >= 178)
		{
			m_lPersonKeyForAwardVar = br.ReadInt32();
		}
		if (version >= 185)
		{
			m_lHistoryKeyForAwardVar = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_16(int version, BinaryReader br)
	{
		if (version >= 175)
		{
			m_bPropNeedComp = br.ReadBoolean();
			m_nPropExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Prop1KeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Prop2KeyValue);
		}
		if (version >= 189)
		{
			m_bPropNeedComp_personal = br.ReadBoolean();
			m_nPropExp1AndOrExp2_personal = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Prop1KeyValue_personal);
			COMPARE_KEY_VALUE.Read(version, br, m_Prop2KeyValue_personal);
		}
	}

	private void logic_read_task_data_struct_17(int version, BinaryReader br)
	{
		if (version >= 180)
		{
			m_iHideOtherPlayerTime = br.ReadInt32();
			m_ulPropSummonedMonsters = br.ReadInt32();
		}
		if (version < 182)
		{
			AWARD_MONSTERS_SUMMONED.Read2(version, br, PropMonsterSummoned);
		}
		if (version >= 181)
		{
			m_iGfxType = br.ReadInt32();
		}
		if (version >= 198)
		{
			m_fVaguePromptRadius = br.ReadSingle();
			m_fVaguePromptX = br.ReadSingle();
			m_fVaguePromptY = br.ReadSingle();
			if (version >= 215)
			{
				m_ulVaguePromptNumbers = br.ReadUInt32();
			}
		}
		if (version >= 240)
		{
			m_iCameraMovementID = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_18(int version, BinaryReader br)
	{
		if (version >= 96)
		{
			m_ucPremiseTransformedForm = br.ReadByte();
			if (version < 135)
			{
				m_bShowByTransformed = br.ReadBoolean();
			}
		}
		m_ulPremise_Lev_Min = br.ReadInt32();
		m_ulPremise_Lev_Max = br.ReadInt32();
		if (version >= 113)
		{
			m_bPremCheckMaxHistoryLevel = br.ReadInt32();
		}
		if (version < 135)
		{
			m_bShowByLev = br.ReadBoolean();
		}
		if (version >= 113)
		{
			if (version < 135)
			{
				m_bPremCheckReincarnation = br.ReadBoolean();
			}
			m_ulPremReincarnationMin = br.ReadInt32();
			m_ulPremReincarnationMax = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByReincarnation = br.ReadBoolean();
				m_bPremCheckRealmLevel = br.ReadBoolean();
			}
			m_ulPremRealmLevelMin = br.ReadInt32();
			m_ulPremRealmLevelMax = br.ReadInt32();
			if (version < 135)
			{
				m_bPremCheckRealmExpFull = br.ReadBoolean();
				m_bShowByRealmLevel = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_19(int version, BinaryReader br)
	{
		if (version >= 227)
		{
			m_ulChangeSceneRemoveItemRegionNum = br.ReadUInt32();
			m_ulChangeSceneRemoveNum = br.ReadUInt32();
		}
		m_ulPremItems = br.ReadInt32();
		if (version < 176)
		{
			m_PremItemsPointer = br.ReadInt32();
		}
		if (version < 135)
		{
			m_bShowByItems = br.ReadBoolean();
			if (version >= 98)
			{
				m_bPremItemsAnyOne = br.ReadBoolean();
			}
		}
		m_ulGivenItems = br.ReadInt32();
		m_ulGivenCmnCount = br.ReadInt32();
		m_ulGivenTskCount = br.ReadInt32();
		if (version >= 215)
		{
			m_ulGivenRelicCount = br.ReadUInt32();
			m_ulGivenDongluCmnCount = br.ReadUInt32();
		}
		if (version < 176)
		{
			m_GivenItemsPointer = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_20(int version, BinaryReader br)
	{
		m_ulPremise_Deposit = br.ReadInt32();
		if (version < 135)
		{
			m_bShowByDeposit = br.ReadBoolean();
		}
		m_lPremise_Reputation = br.ReadInt32();
		if (version >= 53)
		{
			m_lPremise_RepuMax = br.ReadInt32();
		}
		if (version < 135)
		{
			m_bShowByRepu = br.ReadBoolean();
		}
	}

	private void logic_read_task_data_struct_21(int version, BinaryReader br)
	{
		m_ulPremise_Task_Count = br.ReadInt32();
		int maxPremTaskCount = GlobalFunctions.GetMaxPremTaskCount(version);
		for (int i = 0; i < maxPremTaskCount; i++)
		{
			m_ulPremise_Tasks[i] = br.ReadInt32();
		}
		if (version >= 153)
		{
			for (int j = 0; j < maxPremTaskCount; j++)
			{
				m_usPremise_Tasks_Space[j] = br.ReadInt16();
			}
		}
		if (version < 135)
		{
			m_bShowByPreTask = br.ReadBoolean();
		}
		if (version >= 90)
		{
			m_ulPremise_Task_Least_Num = br.ReadInt32();
		}
		m_ulPremise_Period = br.ReadInt32();
		if (version < 135)
		{
			m_bShowByPeriod = br.ReadBoolean();
		}
	}

	private void logic_read_task_data_struct_22(int version, BinaryReader br)
	{
		m_ulPremise_Faction = br.ReadInt32();
		if (version >= 93)
		{
			m_iPremise_FactionRole = br.ReadInt32();
		}
		if (version < 135)
		{
			m_bShowByFaction = br.ReadBoolean();
		}
		m_ulGender = br.ReadInt32();
		if (version < 135)
		{
			m_bShowByGender = br.ReadBoolean();
		}
		m_ulOccupations = br.ReadInt32();
		int maxOccupations = GlobalFunctions.GetMaxOccupations(version);
		for (int i = 0; i < maxOccupations; i++)
		{
			m_Occupations[i] = br.ReadInt32();
		}
		if (version < 135)
		{
			m_bShowByOccup = br.ReadBoolean();
			m_bPremise_Spouse = br.ReadBoolean();
			m_bShowBySpouse = br.ReadBoolean();
			if (version >= 102)
			{
				m_bPremiseWeddingOwner = br.ReadBoolean();
				m_bShowByWeddingOwner = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_23(int version, BinaryReader br)
	{
		if (version < 135)
		{
			if (version >= 52)
			{
				m_bGM = br.ReadBoolean();
			}
			if (version >= 68)
			{
				m_bShieldUser = br.ReadBoolean();
			}
		}
		if (version >= 75)
		{
			if (version < 135)
			{
				m_bShowByRMB = br.ReadBoolean();
			}
			m_ulPremRMBMin = br.ReadInt32();
			m_ulPremRMBMax = br.ReadInt32();
			if (version < 135)
			{
				m_bCharTime = br.ReadBoolean();
				m_bShowByCharTime = br.ReadBoolean();
			}
			m_iCharStartTime = br.ReadInt32();
			m_iCharEndTime = br.ReadInt32();
			task_tm.Read(version, br, m_tmCharEndTime);
			m_ulCharTimeGreaterThan = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_24(int version, BinaryReader br)
	{
		if (version >= 153)
		{
			m_usPremise_Cotask_Space = br.ReadInt16();
		}
		m_ulPremise_Cotask = br.ReadInt32();
		m_ulCoTaskCond = br.ReadInt32();
		m_ulMutexTaskCount = br.ReadInt32();
		int maxMutexTasks = GlobalFunctions.GetMaxMutexTasks(version);
		if (version >= 153)
		{
			for (int i = 0; i < maxMutexTasks; i++)
			{
				m_usMutexTasksSpace[i] = br.ReadInt16();
			}
		}
		for (int j = 0; j < maxMutexTasks; j++)
		{
			m_ulMutexTasks[j] = br.ReadInt32();
		}
		for (int k = 0; k < m_lSkillLev.Length; k++)
		{
			m_lSkillLev[k] = br.ReadInt32();
		}
		m_DynTaskType = br.ReadByte();
		m_ulSpecialAward = br.ReadInt32();
	}

	private void logic_read_task_data_struct_25(int version, BinaryReader br)
	{
		if (version < 135)
		{
			m_bTeamwork = br.ReadBoolean();
			m_bRcvByTeam = br.ReadBoolean();
			m_bSharedTask = br.ReadBoolean();
			m_bSharedAchieved = br.ReadBoolean();
			m_bCheckTeammate = br.ReadBoolean();
		}
		m_fTeammateDist = br.ReadSingle();
		if (version < 135)
		{
			m_bAllFail = br.ReadBoolean();
			m_bCapFail = br.ReadBoolean();
			m_bCapSucc = br.ReadBoolean();
		}
		m_fSuccDist = br.ReadSingle();
		if (version < 135)
		{
			m_bDismAsSelfFail = br.ReadBoolean();
			m_bRcvChckMem = br.ReadBoolean();
		}
	}

	private void logic_read_task_data_struct_26(int version, BinaryReader br)
	{
		m_fRcvMemDist = br.ReadSingle();
		if (version < 135)
		{
			m_bCntByMemPos = br.ReadBoolean();
		}
		m_fCntMemDist = br.ReadSingle();
		if (version < 135)
		{
			if (version >= 68)
			{
				m_bAllSucc = br.ReadBoolean();
			}
			if (version >= 75)
			{
				m_bCoupleOnly = br.ReadBoolean();
			}
			if (version >= 86)
			{
				m_bDistinguishedOcc = br.ReadBoolean();
			}
		}
		m_ulTeamMemsWanted = br.ReadInt32();
		if (version < 176)
		{
			m_TeamMemsWantedPointer = br.ReadInt32();
		}
		if (version < 135)
		{
			m_bShowByTeam = br.ReadBoolean();
		}
	}

	private void logic_read_task_data_struct_27(int version, BinaryReader br)
	{
		if (version >= 59)
		{
			if (version < 135)
			{
				m_bPremNeedComp = br.ReadBoolean();
			}
			m_nPremExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Prem1KeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Prem2KeyValue);
		}
		if (version >= 178)
		{
			m_nPremPersonExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Prem1PersonKeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Prem2PersonKeyValue);
		}
		if (version >= 185)
		{
			m_nPremHistoryExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Prem1HistoryKeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Prem2HistoryKeyValue);
		}
	}

	private void logic_read_task_data_struct_28(int version, BinaryReader br)
	{
		if (version >= 97)
		{
			if (version < 135)
			{
				m_bPremCheckForce = br.ReadBoolean();
			}
			m_iPremForce = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByForce = br.ReadBoolean();
			}
			m_iPremForceReputation = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByForceReputation = br.ReadBoolean();
			}
			m_iPremForceContribution = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByForceContribution = br.ReadBoolean();
			}
			m_iPremForceExp = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByForceExp = br.ReadBoolean();
			}
			m_iPremForceSP = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByForceSP = br.ReadBoolean();
			}
		}
		if (version >= 99)
		{
			m_iPremForceActivityLevel = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByForceActivityLevel = br.ReadBoolean();
			}
		}
		if (version < 135)
		{
			if (version >= 106)
			{
				m_bPremIsKing = br.ReadBoolean();
				m_bShowByKing = br.ReadBoolean();
			}
			if (version >= 107)
			{
				m_bPremNotInTeam = br.ReadBoolean();
				m_bShowByNotInTeam = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_29(int version, BinaryReader br)
	{
		if (version >= 109)
		{
			m_iPremTitleNumTotal = br.ReadInt32();
			m_iPremTitleNumRequired = br.ReadInt32();
			if (version < 176)
			{
				m_PremTitlesPointer = br.ReadInt32();
			}
			if (version < 135)
			{
				m_bShowByTitle = br.ReadBoolean();
			}
		}
		if (version >= 112)
		{
			for (int i = 0; i < m_iPremHistoryStageIndex.Length; i++)
			{
				m_iPremHistoryStageIndex[i] = br.ReadInt32();
			}
		}
		if (version < 135 && version >= 118)
		{
			m_bShowByHistoryStage = br.ReadBoolean();
		}
		if (version >= 114)
		{
			m_ulPremGeneralCardCount = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByGeneralCard = br.ReadBoolean();
			}
		}
		if (version >= 117)
		{
			m_iPremGeneralCardRank = br.ReadInt32();
			m_ulPremGeneralCardRankCount = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByGeneralCardRank = br.ReadBoolean();
			}
		}
		if (version >= 122)
		{
			m_ulPremIconStateID = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByIconStateID = br.ReadBoolean();
			}
		}
		if (version >= 237)
		{
			m_ulFailIconStateID = br.ReadInt32();
		}
		if (version >= 125)
		{
			m_iVIPLevelMin = br.ReadInt32();
			m_iVIPLevelMax = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByVIPLevel = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_30(int version, BinaryReader br)
	{
		if (version >= 129 && version < 135)
		{
			m_bPremNoHome = br.ReadBoolean();
		}
		if (version >= 126)
		{
			m_iPremHomeLevelMin = br.ReadInt32();
			m_iPremHomeLevelMax = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByHomeLevel = br.ReadBoolean();
			}
			m_iPremHomeResourceLevelType = br.ReadInt32();
			m_iPremHomeResourceLevelMin = br.ReadInt32();
			m_iPremHomeResourceLevelMax = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByHomeResourceLevel = br.ReadBoolean();
			}
			m_iPremHomeFactoryLevelType = br.ReadInt32();
			m_iPremHomeFactoryLevelMin = br.ReadInt32();
			m_iPremHomeFactoryLevelMax = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByHomeFactoryLevel = br.ReadBoolean();
			}
			m_iPremHomeFlourishMin = br.ReadInt32();
			m_iPremHomeFlourishMax = br.ReadInt32();
			if (version < 135)
			{
				m_bShowByHomeFlourish = br.ReadBoolean();
				m_bPremHomeStorageTask = br.ReadBoolean();
				m_bShowByHomeStorageTask = br.ReadBoolean();
			}
		}
	}

	private void logic_read_task_data_struct_31(int version, BinaryReader br)
	{
		if (version >= 137)
		{
			m_iPremArenaWinCount = br.ReadInt32();
		}
		if (version >= 146)
		{
			m_iPremFactionScore = br.ReadInt32();
			m_iPremFactionMoney = br.ReadInt32();
			m_iPremFactionPersonScore = br.ReadInt32();
		}
		if (version >= 153)
		{
			m_iPremMentorMorality = br.ReadInt32();
			m_iPremMentorStudentValue = br.ReadInt32();
		}
		if (version >= 156)
		{
			m_iPremCoupleIntimacy = br.ReadInt32();
		}
		if (version >= 158)
		{
			m_ulPremDeposit2 = br.ReadInt32();
		}
		if (version >= 161)
		{
			m_ulNeededTaskCount = br.ReadInt32();
			int maxNeededTasks = GlobalFunctions.GetMaxNeededTasks(version);
			for (int i = 0; i < maxNeededTasks; i++)
			{
				m_usNeededTasksSpace[i] = br.ReadInt16();
			}
			for (int j = 0; j < maxNeededTasks; j++)
			{
				m_ulNeededTasks[j] = br.ReadInt32();
			}
			m_iNeededTasksLeastNum = br.ReadByte();
		}
		if (version >= 167)
		{
			m_iCamp = br.ReadInt32();
			m_iCampPower = br.ReadInt32();
			m_iNeedFriendPoint = br.ReadInt32();
		}
		if (version >= 175)
		{
			m_iRankType = br.ReadInt32();
			m_iRankGradeMin = br.ReadInt32();
			m_iRankGradeMax = br.ReadInt32();
		}
		if (version >= 198)
		{
			m_ulPremPanguLevelMin = br.ReadUInt32();
			m_ulPremPanguLevelMax = br.ReadUInt32();
			if (version >= 215)
			{
				m_ulPremPanguLevelYear = br.ReadUInt32();
			}
			m_iAchievementSeriesId = br.ReadInt32();
			if (version >= 215)
			{
				m_iPanguEquipYear = br.ReadInt32();
				m_iPanguEquipSlot = br.ReadInt32();
				m_iPanguEquipQuality = br.ReadInt32();
				m_iPanguEquipLevel = br.ReadInt32();
			}
			if (version >= 218)
			{
				m_cPremInventorySizeMin = br.ReadByte();
				m_cPremInventorySizeMax = br.ReadByte();
				m_cPremStorageSizeMin = br.ReadByte();
				m_cPremStorageSizeMax = br.ReadByte();
			}
			if (version >= 223)
			{
				m_iPremLieMoLevelMin = br.ReadInt32();
				m_iPremLieMoLevelMax = br.ReadInt32();
				m_iPremYuMoLevelMin = br.ReadInt32();
				m_iPremYuMoLevelMax = br.ReadInt32();
				m_cEffectiveGameServer = br.ReadByte();
			}
			if (version >= 229)
			{
				m_iPremDailyActivityValue = br.ReadInt32();
			}
		}
	}

	private void logic_read_task_data_struct_32(int version, BinaryReader br)
	{
		if (version >= 195)
		{
			m_ulMonsterUnwanted = br.ReadUInt32();
		}
		m_enumMethod = br.ReadInt32();
		m_enumFinishType = br.ReadInt32();
		if (version >= 103)
		{
			m_ulPlayerWanted = br.ReadInt32();
			if (version < 176)
			{
				m_PlayerWantedPointer = br.ReadInt32();
			}
		}
		m_ulMonsterWanted = br.ReadInt32();
		if (version < 176)
		{
			m_MonsterWantedPointer = br.ReadInt32();
		}
		m_ulItemsWanted = br.ReadInt32();
		if (version < 176)
		{
			m_ItemsWantedPointer = br.ReadInt32();
		}
		m_ulGoldWanted = br.ReadInt32();
		if (version >= 88)
		{
			m_iFactionContribWanted = br.ReadInt32();
		}
		if (version >= 89)
		{
			m_iFactionExpContribWanted = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_33(int version, BinaryReader br)
	{
		m_ulNPCToProtect = br.ReadInt32();
		m_ulProtectTimeLen = br.ReadInt32();
		m_ulNPCMoving = br.ReadInt32();
		m_ulNPCDestSite = br.ReadInt32();
	}

	private void logic_read_task_data_struct_34(int version, BinaryReader br)
	{
		if (version >= 80)
		{
			if (version < 176)
			{
				m_pReachSitePointer = br.ReadInt32();
			}
			m_ulReachSiteCnt = br.ReadInt32();
			m_ulReachSiteId = br.ReadInt32();
		}
		else
		{
			m_ulReachSiteCnt = 1;
			m_pReachSite = new Task_Region[m_ulReachSiteCnt];
			m_pReachSite[0] = new Task_Region();
			Task_Region.Read(version, br, m_pReachSite[0]);
			m_ulReachSiteId = br.ReadInt32();
			m_pReachSite[0].MapID = m_ulReachSiteId;
		}
		m_ulWaitTime = br.ReadInt32();
		if (version >= 94)
		{
			ZONE_VERT.Read(version, br, m_TreasureStartZone);
			m_ucZonesNumX = br.ReadByte();
			m_ucZonesNumZ = br.ReadByte();
			m_ucZoneSide = br.ReadByte();
		}
		if (version >= 137)
		{
			m_usZoneMapID = br.ReadInt16();
		}
		if (version >= 69)
		{
			if (version >= 80)
			{
				if (version < 176)
				{
					m_pLeaveSitePointer = br.ReadInt32();
				}
				m_ulLeaveSiteCnt = br.ReadInt32();
				m_ulLeaveSiteId = br.ReadInt32();
			}
			else
			{
				m_ulLeaveSiteCnt = 1;
				m_pLeaveSite = new Task_Region[m_ulLeaveSiteCnt];
				m_pLeaveSite[0] = new Task_Region();
				Task_Region.Read(version, br, m_pLeaveSite[0]);
				m_ulLeaveSiteId = br.ReadInt32();
				m_pLeaveSite[0].MapID = m_ulLeaveSiteId;
			}
		}
		else
		{
			m_pLeaveSite = new Task_Region[0];
		}
	}

	private void logic_read_task_data_struct_35(int version, BinaryReader br)
	{
		if (version >= 59)
		{
			if (version < 135)
			{
				m_bFinNeedComp = br.ReadBoolean();
			}
			m_nFinExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Fin1KeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Fin2KeyValue);
		}
		if (version >= 178)
		{
			m_nFinPersonExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Fin1PersonKeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Fin2PersonKeyValue);
		}
		if (version >= 185)
		{
			m_nFinHistoryExp1AndOrExp2 = br.ReadInt32();
			COMPARE_KEY_VALUE.Read(version, br, m_Fin1HistoryKeyValue);
			COMPARE_KEY_VALUE.Read(version, br, m_Fin2HistoryKeyValue);
		}
	}

	private void logic_read_task_data_struct_38(int version, BinaryReader br)
	{
		if (version >= 104)
		{
			m_ucTransformedForm = br.ReadByte();
		}
		if (version >= 215)
		{
			m_ulMonsterShapeID = br.ReadUInt32();
		}
		if (version >= 156 && version < 175)
		{
			TransformedDescID = br.ReadInt32();
		}
		if (version >= 113)
		{
			m_ulReachLevel = br.ReadInt32();
			m_ulReachReincarnationCount = br.ReadInt32();
			m_ulReachRealmLevel = br.ReadInt32();
			m_uiEmotion = br.ReadInt32();
		}
		if (version >= 153)
		{
			m_ulGrowthTarget = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_39(int version, BinaryReader br)
	{
		if (version >= 223)
		{
			m_uSpecialMethodType = br.ReadUInt32();
			m_uSpecialMethodParm1 = br.ReadUInt32();
			m_uSpecialMethodParm2 = br.ReadUInt32();
			m_uSpecialMethodParm3 = br.ReadUInt32();
			m_uSpecialMethodNpcServicesCount = br.ReadUInt32();
			m_uSpecialMethodNpcServicesLeastLeastCount = br.ReadUInt32();
			m_uSpecialMethodTargetTaskCount = br.ReadUInt32();
			m_uSpecialMethodTargetTaskLeastCount = br.ReadUInt32();
		}
	}

	private void logic_read_task_data_struct_40(int version, BinaryReader br)
	{
		if (version >= 122)
		{
			m_ulTMIconStateID = br.ReadInt32();
		}
		if (version >= 156 && version < 175)
		{
			TMIconStateDescID = br.ReadInt32();
		}
		if (version >= 127)
		{
			m_ulTMHomeLevelType = br.ReadInt32();
		}
		if (version >= 126)
		{
			m_ulTMReachHomeLevel = br.ReadInt32();
			m_ulTMReachHomeFlourish = br.ReadInt32();
			m_ulHomeItemsWanted = br.ReadInt32();
			if (version < 176)
			{
				m_HomeItemsWantedPointer = br.ReadInt32();
			}
		}
		if (version >= 135)
		{
			m_ulBindOnCarrierId = br.ReadInt32();
			if (version >= 140)
			{
				m_ulTMReachArenaCount = br.ReadInt16();
			}
			else
			{
				m_ulTMReachArenaCount = br.ReadInt32();
			}
		}
		if (version >= 137)
		{
			if (version >= 140)
			{
				m_ulTMReachArenaWinCount = br.ReadInt16();
			}
			else
			{
				m_ulTMReachArenaWinCount = br.ReadInt32();
			}
		}
		if (version >= 215)
		{
			m_ulTransmitPointID = br.ReadUInt32();
		}
		if (version >= 156)
		{
			m_szShowDialogName = GlobalFunctions.ReadNameChars(20, br);
		}
		if (version >= 167)
		{
			m_iTriggerEvent = br.ReadInt32();
		}
		if (version >= 175)
		{
			m_iVerifyStateLayer = br.ReadInt32();
			m_ulVerifyStateLayerID = br.ReadInt32();
			m_iKeyWordIndex = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_41(int version, BinaryReader br)
	{
		if (version >= 140)
		{
			m_TaskEventName = GlobalFunctions.ReadNameChars(30, br);
			m_TaskEventType = br.ReadInt32();
			m_usTaskEventTimeOrScore = br.ReadInt16();
			m_usTaskEventMonsterCount = br.ReadInt16();
			if (version < 176)
			{
				TaskEventMonsterDataPointer = br.ReadInt32();
			}
			m_usTaskEventMineCount = br.ReadInt16();
			if (version < 176)
			{
				TaskEventMineDataPointer = br.ReadInt32();
			}
			m_usTaskEventTaskCount = br.ReadInt16();
			if (version < 176)
			{
				TaskEventTaskDataPointer = br.ReadInt32();
			}
		}
		if (version >= 146)
		{
			m_FactionPersonScore = br.ReadInt16();
		}
		if (version >= 153)
		{
			m_iTinyGameType = br.ReadByte();
		}
		if (version >= 215)
		{
			m_iSlotMachineType = br.ReadByte();
		}
		if (version >= 158)
		{
			m_ulGoldWanted2 = br.ReadInt32();
		}
		if (version >= 185)
		{
			m_chatGroupId = br.ReadInt32();
		}
		if (version >= 219)
		{
			m_HintConfigId = br.ReadInt32();
		}
		if (version >= 188)
		{
			m_iGuessStringID = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_42(int version, BinaryReader br)
	{
		if (version >= 194)
		{
			camera_pos_x = br.ReadSingle();
			camera_pos_y = br.ReadSingle();
			camera_pos_z = br.ReadSingle();
			camera_quat_x = br.ReadSingle();
			camera_quat_y = br.ReadSingle();
			camera_quat_z = br.ReadSingle();
			camera_quat_a = br.ReadSingle();
			camera_target_pos_x = br.ReadSingle();
			camera_target_pos_y = br.ReadSingle();
			camera_target_pos_z = br.ReadSingle();
			camera_target_quat_x = br.ReadSingle();
			camera_target_quat_y = br.ReadSingle();
			camera_target_quat_z = br.ReadSingle();
			camera_target_quat_a = br.ReadSingle();
			camera_rotate_axis = br.ReadInt32();
			camera_rotate_angle = br.ReadSingle();
			camera_take_seconds = br.ReadSingle();
		}
		if (version >= 215)
		{
			m_ulSubmitItemWantedNum = br.ReadUInt32();
		}
		if (version >= 228)
		{
			m_ulDailyActivityValue = br.ReadUInt32();
		}
	}

	private void logic_read_task_data_struct_36(int version, BinaryReader br)
	{
		if (version >= 63)
		{
			m_ulExpCnt = br.ReadInt32();
			if (version < 176)
			{
				m_pszExpPointer = br.ReadInt32();
				m_pExpArrPointer = br.ReadInt32();
			}
		}
		if (version >= 178)
		{
			m_ulPersonExpCnt = br.ReadInt32();
		}
		if (version >= 185)
		{
			m_ulHistoryExpCnt = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_37(int version, BinaryReader br)
	{
		if (version >= 63)
		{
			m_ulTaskCharCnt = br.ReadInt32();
			if (version < 176)
			{
				m_pTaskCharPointer = br.ReadInt32();
			}
		}
		if (version >= 178)
		{
			m_ulPersonTaskCharCnt = br.ReadInt32();
		}
		if (version >= 185)
		{
			m_ulHistoryTaskCharCnt = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_43(int version, BinaryReader br)
	{
		m_ulAwardType_S = br.ReadInt32();
		m_ulAwardType_F = br.ReadInt32();
		if (version < 176)
		{
			m_Award_SPointer = br.ReadInt32();
			m_Award_FPointer = br.ReadInt32();
			m_AwByRatio_SPointer = br.ReadInt32();
			m_AwByRatio_FPointer = br.ReadInt32();
			m_AwByItems_SPointer = br.ReadInt32();
			m_AwByItems_FPointer = br.ReadInt32();
			if (version >= 140)
			{
				AwByTaskEventRatio_SPointer = br.ReadInt32();
				AwByTaskEventRatio_FPointer = br.ReadInt32();
			}
			if (version >= 146)
			{
				AwByCarrierHp_SPointer = br.ReadInt32();
				AwByCarrierHp_FPointer = br.ReadInt32();
			}
			if (version >= 161)
			{
				AwByVar_SPointer = br.ReadInt32();
				AwByVar_FPointer = br.ReadInt32();
			}
		}
		m_ulParent = br.ReadInt32();
		m_ulPrevSibling = br.ReadInt32();
		m_ulNextSibling = br.ReadInt32();
		m_ulFirstChild = br.ReadInt32();
		if (version >= 83)
		{
			if (version < 135)
			{
				m_bIsLibraryTask = br.ReadBoolean();
			}
			m_fLibraryTasksProbability = br.ReadSingle();
		}
		if (version >= 95 && version < 135)
		{
			m_bIsUniqueStorageTask = br.ReadBoolean();
		}
		if (version >= 119)
		{
			m_iWorldContribution = br.ReadInt32();
		}
		if (version >= 215)
		{
			m_iMaskDisableIcon = br.ReadInt32();
		}
	}

	private void logic_read_task_data_struct_44(int ver, BinaryReader br)
	{
		if (ver >= 135)
		{
			CombinedSwitches = br.ReadBytes(GlobalFunctions.GetCombinedSwitches(ver));
			ApplyCombinedSwitchesParameters(ver);
		}
	}

	private void ApplyCombinedSwitchesParameters(int ver)
	{
		m_bShowByTransformed = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 0);
		m_bShowByLev = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 1);
		m_bPremCheckReincarnation = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 2);
		m_bShowByReincarnation = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 3);
		m_bPremCheckRealmLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 4);
		m_bPremCheckRealmExpFull = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 5);
		if (ver >= 232)
		{
			m_bCheckTradeTime = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 6);
			m_bShowByTradeTime = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 7);
		}
		m_bShowByRealmLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 8);
		m_bShowByItems = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 9);
		m_bPremItemsAnyOne = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 10);
		if (ver >= 215)
		{
			m_bMethodItemsRandOne = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 11);
		}
		m_bNotOpenWithItem = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 12);
		m_bShowByDeposit = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 13);
		m_bShowByRepu = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 14);
		m_bShowByPreTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 15);
		m_bShowByPeriod = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 16);
		m_bShowByFaction = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 17);
		m_bShowByGender = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 18);
		m_bShowByOccup = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 19);
		m_bPremise_Spouse = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 20);
		m_bShowBySpouse = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 21);
		m_bPremiseWeddingOwner = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 22);
		m_bShowByWeddingOwner = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 23);
		m_bGM = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 24);
		m_bShieldUser = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 25);
		m_bShowByRMB = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 26);
		m_bCharTime = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 27);
		m_bShowByCharTime = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 28);
		m_bTeamwork = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 29);
		m_bRcvByTeam = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 30);
		m_bSharedTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 31);
		m_bSharedAchieved = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 32);
		m_bCheckTeammate = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 33);
		m_bAllFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 34);
		m_bCapFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 35);
		m_bCapSucc = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 36);
		m_bDismAsSelfFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 37);
		m_bRcvChckMem = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 38);
		m_bCntByMemPos = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 39);
		m_bAllSucc = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 40);
		m_bCoupleOnly = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 41);
		m_bDistinguishedOcc = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 42);
		m_bShowByTeam = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 43);
		m_bPremNeedComp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 44);
		if (ver >= 178)
		{
			m_bPremHistoryNeedComp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 45);
		}
		if (ver >= 185)
		{
			m_bPremNeedCompHistory = GlobalFunctions.ChckPrm(GlobalData.version, CombinedSwitches, 46);
		}
		m_bPremCheckForce = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 47);
		m_bShowByForce = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 48);
		m_bShowByForceReputation = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 49);
		m_bShowByForceContribution = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 50);
		m_bShowByForceExp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 51);
		m_bShowByForceSP = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 52);
		m_bShowByForceActivityLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 53);
		m_bPremIsKing = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 54);
		m_bShowByKing = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 55);
		m_bPremNotInTeam = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 56);
		m_bShowByNotInTeam = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 57);
		m_bShowByTitle = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 58);
		m_bShowByHistoryStage = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 59);
		m_bShowByGeneralCard = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 60);
		m_bShowByGeneralCardRank = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 61);
		m_bShowByIconStateID = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 62);
		m_bShowByVIPLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 63);
		m_bPremNoHome = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 64);
		m_bShowByHomeLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 65);
		m_bShowByHomeResourceLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 66);
		m_bShowByHomeFactoryLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 67);
		m_bShowByHomeFlourish = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 68);
		m_bPremHomeStorageTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 69);
		m_bShowByHomeStorageTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 70);
		m_bMonsterTotalCount = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 71);
		if (ver >= 195)
		{
			m_bDoNotShowGfx = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 72);
		}
		m_bFinNeedComp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 73);
		if (ver >= 178)
		{
			m_bFinPersonNeedComp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 74);
		}
		if (ver >= 185)
		{
			m_bFinHistoryNeedComp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 75);
		}
		m_bIsLibraryTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 76);
		m_bIsUniqueStorageTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 77);
		m_bHasSign = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 78);
		m_bOfflineFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 79);
		m_bItemNotTakeOff = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 80);
		m_bAbsTime = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 81);
		if (ver >= 180)
		{
			m_bMultiNpcTalk = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 82);
		}
		m_bChooseOne = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 83);
		m_bRandOne = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 84);
		m_bExeChildInOrder = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 85);
		m_bParentAlsoFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 86);
		m_bParentAlsoSucc = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 87);
		m_bCanGiveUp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 88);
		m_bCanRedo = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 89);
		m_bCanRedoAfterFailure = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 90);
		m_bClearAsGiveUp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 91);
		m_bNeedRecord = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 92);
		m_bFailAsPlayerDie = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 93);
		m_bDelvInZone = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 94);
		m_bEnterRegionFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 95);
		m_bLeaveRegionFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 96);
		m_bLeaveForceFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 97);
		m_bTransTo = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 98);
		m_bTrigCtrl = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 99);
		m_bAutoDeliver = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 100);
		if (ver >= 240)
		{
			m_bAutoDeliverHighPriority = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 101);
		}
		m_bDisplayInExclusiveUI = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 102);
		m_bReadyToNotifyServer = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 103);
		m_bUsedInTokenShop = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 104);
		m_bDeathTrig = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 105);
		m_bClearAcquired = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 106);
		m_bShowPrompt = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 107);
		m_bKeyTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 108);
		m_bSkillTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 109);
		m_bCanSeekOut = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 110);
		m_bShowDirection = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 111);
		m_bMarriage = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 112);
		m_bSwitchSceneFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 113);
		m_bHidden = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 114);
		m_bDeliverySkill = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 115);
		m_bShowGfxFinished = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 116);
		m_bChangePQRanking = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 117);
		m_bCompareItemAndInventory = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 118);
		m_bTowerTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 119);
		m_bHomeTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 120);
		m_bDeliverInHostHome = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 121);
		m_bFinishInHostHome = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 122);
		m_bPQTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 123);
		m_bPQSubTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 124);
		m_bClearContrib = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 125);
		m_bShowByNeedRecordTasksNum = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 126);
		m_bShowByFactionContrib = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 127);
		m_bAccountTaskLimit = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 128);
		m_bRoleTaskLimit = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 129);
		m_bLeaveFactionFail = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 130);
		m_bNotIncCntWhenFailed = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 131);
		m_bNotClearItemWhenFailed = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 132);
		m_bDisplayInTitleTaskUI = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 133);
		m_bCanAwardOnCarrier = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 134);
		if (ver >= 137)
		{
			m_bPremReachArenaWinCount = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 135);
			m_bShowByReachArenaWinCount = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 136);
		}
		if (ver >= 140)
		{
			m_bWriteSpecialLog = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 137);
		}
		if (ver >= 146)
		{
			m_bShowByFactionScore = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 138);
			m_bShowByFactionMoney = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 139);
			m_bShowByFactionPersonScore = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 140);
			m_bCheckFactionMember = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 141);
			m_bPremFaction = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 142);
			m_bSpecialLogic = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 143);
		}
		if (ver >= 153)
		{
			m_bBecomeMentor = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 144);
			m_bShowMentorMorality = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 145);
			m_bShowMentorStudentValue = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 146);
			m_bDiscardedTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 147);
			m_bNoCheckTitleGot = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 148);
		}
		if (ver >= 156)
		{
			m_bShowCoupleIntimacy = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 149);
		}
		if (ver >= 158)
		{
			m_bShowDeposit2 = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 150);
		}
		if (ver >= 194)
		{
			m_bCrossServer = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 151);
		}
		if (ver >= 163)
		{
			m_bRecordFnshCnt = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 152);
		}
		if (ver >= 198)
		{
			m_bRecordReset = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 153);
		}
		if (ver >= 167)
		{
			m_bShowCamp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 154);
			m_bShowCampPower = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 155);
			m_bReturnCampPower = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 156);
			m_bTeamHaveRecaller = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 157);
			m_bBindedRecaller = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 158);
			m_bShowNeedFriendPoint = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 159);
		}
		if (ver >= 175)
		{
			m_bHistoryVarTask = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 160);
			m_bRankPre = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 161);
			m_bDeliverByUI = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 162);
		}
		if (ver >= 177)
		{
			m_bWarTaskAward = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 163);
		}
		if (ver >= 180)
		{
			m_bHideOtherPlayer = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 164);
		}
		if (ver >= 187)
		{
			m_bRecordDeliverTime = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 165);
		}
		if (ver >= 194)
		{
			m_bShowMethod = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 166);
		}
		if (ver >= 198)
		{
			m_bPremCheckPanguLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 167);
			m_bShowAchievementSeriesId = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 168);
			m_bVaguePromptingMode = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 169);
		}
		if (ver >= 215)
		{
			m_bCheckPanguEquip = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 170);
			m_bShowPanguEquipPremise = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 171);
			m_bShowExploreIcon = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 172);
		}
		if (ver >= 234)
		{
			m_bShowByExpNotFull = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 173);
		}
		if (ver >= 218)
		{
			m_bCheckInventorySize = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 174);
			m_bCheckStorageSize = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 175);
			m_bShowPackSizePremise = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 176);
		}
		if (ver >= 234)
		{
			m_bShowByRealmExpNotFull = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 177);
			m_bAllowBatchAward = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 178);
		}
		if (ver >= 223)
		{
			m_bCheckExp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 179);
			m_bCheckRealmExp = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 180);
			m_bShowPropertyPremis = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 181);
			m_bCheckLieMoLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 182);
			m_bCheckYuMoLevel = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 183);
		}
		if (ver >= 229)
		{
			m_bShowDailyActivityPremise = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 184);
		}
		if (ver >= 236)
		{
			m_bFailIconStateID = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 185);
		}
		if (ver >= 238)
		{
			m_bPremTotalItemsWanted = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 186);
			m_bMethodTotalItemsWanted = GlobalFunctions.ChckPrm(ver, CombinedSwitches, 187);
		}
	}

	public void ApplyNativeCombinedSwitches(int version, byte[] switches)
	{
		CombinedSwitches = switches ?? new byte[0];
		ApplyCombinedSwitchesParameters(version);
	}

	public byte[] BuildNativeCombinedSwitches(int version)
	{
		using (MemoryStream stream = new MemoryStream())
		using (BinaryWriter writer = new BinaryWriter(stream))
		{
			logic_write_task_data_struct_44(version, writer);
			return stream.ToArray();
		}
	}

	private void logic_read_task_data_struct_45(int version, BinaryReader br)
	{
		if (version == 139)
		{
			m_bWriteSpecialLog = br.ReadBoolean();
		}
		if (version >= 146)
		{
			x_SpecialParametersCount = br.ReadInt32();
			if (version < 176)
			{
				SpecialParametersPointer = br.ReadInt32();
			}
		}
		if (m_bHasSign)
		{
			m_pszSignature = GlobalFunctions.ReadNameChars(30, br);
		}
	}

	private void logic_read_task_data_struct_46(int version, BinaryReader br)
	{
		m_tmStart = new task_tm[m_ulTimetable];
		m_tmEnd = new task_tm[m_ulTimetable];
		for (int i = 0; i < m_ulTimetable; i++)
		{
			m_tmStart[i] = new task_tm();
			task_tm.Read(version, br, m_tmStart[i]);
			m_tmEnd[i] = new task_tm();
			task_tm.Read(version, br, m_tmEnd[i]);
		}
	}

	private void logic_read_task_data_struct_47(int version, BinaryReader br)
	{
		if (version >= 59)
		{
			if (version >= 233)
			{
				m_pChangeKey = new CHANGE_KEY[m_ulChangeKeyCnt];
				for (int i = 0; i < m_ulChangeKeyCnt; i++)
				{
					m_pChangeKey[i] = new CHANGE_KEY();
					CHANGE_KEY.Read(version, br, m_pChangeKey[i]);
				}
			}
			else
			{
				m_plChangeKey = new int[m_ulChangeKeyCnt];
				m_plChangeKeyValue = new int[m_ulChangeKeyCnt];
				if (version >= 215)
				{
					m_plChangeKeyValue2 = new int[m_ulChangeKeyCnt];
				}
				m_pbChangeType = new byte[m_ulChangeKeyCnt];
				for (int j = 0; j < m_ulChangeKeyCnt; j++)
				{
					m_plChangeKey[j] = br.ReadInt32();
					m_plChangeKeyValue[j] = br.ReadInt32();
					if (version >= 215)
					{
						m_plChangeKeyValue2[j] = br.ReadInt32();
					}
					m_pbChangeType[j] = br.ReadByte();
				}
			}
		}
		if (version >= 178)
		{
			if (version >= 233)
			{
				m_pPersonChangeKey = new CHANGE_KEY[m_ulChangePersonKeyCnt];
				for (int k = 0; k < m_ulChangePersonKeyCnt; k++)
				{
					m_pPersonChangeKey[k] = new CHANGE_KEY();
					CHANGE_KEY.Read(version, br, m_pPersonChangeKey[k]);
				}
			}
			else
			{
				m_plPersonChangeKey = new int[m_ulChangePersonKeyCnt];
				m_plPersonChangeKeyValue = new int[m_ulChangePersonKeyCnt];
				if (version >= 215)
				{
					m_plPersonChangeKeyValue2 = new int[m_ulChangePersonKeyCnt];
				}
				m_pbPersonChangeType = new byte[m_ulChangePersonKeyCnt];
				for (int l = 0; l < m_ulChangePersonKeyCnt; l++)
				{
					m_plPersonChangeKey[l] = br.ReadInt32();
					m_plPersonChangeKeyValue[l] = br.ReadInt32();
					if (version >= 215)
					{
						m_plPersonChangeKeyValue2[l] = br.ReadInt32();
					}
					m_pbPersonChangeType[l] = br.ReadByte();
				}
			}
		}
		if (version < 185)
		{
			return;
		}
		if (version >= 233)
		{
			m_pHistoryChangeKey = new CHANGE_KEY[m_ulChangeHistoryKeyCnt];
			for (int m = 0; m < m_ulChangeHistoryKeyCnt; m++)
			{
				m_pHistoryChangeKey[m] = new CHANGE_KEY();
				CHANGE_KEY.Read(version, br, m_pHistoryChangeKey[m]);
			}
			return;
		}
		m_plHistoryChangeKey = new int[m_ulChangeHistoryKeyCnt];
		m_plHistoryChangeKeyValue = new int[m_ulChangeHistoryKeyCnt];
		if (version >= 215)
		{
			m_plHistoryChangeKeyValue2 = new int[m_ulChangeHistoryKeyCnt];
		}
		m_pbHistoryChangeType = new byte[m_ulChangeHistoryKeyCnt];
		for (int n = 0; n < m_ulChangeHistoryKeyCnt; n++)
		{
			m_plHistoryChangeKey[n] = br.ReadInt32();
			m_plHistoryChangeKeyValue[n] = br.ReadInt32();
			if (version >= 215)
			{
				m_plHistoryChangeKeyValue2[n] = br.ReadInt32();
			}
			m_pbHistoryChangeType[n] = br.ReadByte();
		}
	}

	private void logic_read_task_data_struct_48(int version, BinaryReader br)
	{
		if (version >= 75)
		{
			ValidateExpressionGroupCount(m_ulPQExpCnt, br, nameof(m_ulPQExpCnt));
			m_pszPQExp = new char[m_ulPQExpCnt][];
			m_pPQExpArr = new TASK_EXPRESSION[m_ulPQExpCnt][];
			for (int i = 0; i < m_ulPQExpCnt; i++)
			{
				m_pszPQExp[i] = GlobalFunctions.ReadChars(64, br);
				m_pPQExpArr[i] = new TASK_EXPRESSION[64];
				for (int j = 0; j < m_pPQExpArr[i].Length; j++)
				{
					m_pPQExpArr[i][j] = new TASK_EXPRESSION();
					TASK_EXPRESSION.Read(version, br, m_pPQExpArr[i][j]);
				}
			}
			m_MonstersContrib = new MONSTERS_CONTRIB[m_ulMonsterContribCnt];
			for (int k = 0; k < m_ulMonsterContribCnt; k++)
			{
				m_MonstersContrib[k] = new MONSTERS_CONTRIB();
				MONSTERS_CONTRIB.Read(version, br, m_MonstersContrib[k]);
			}
		}
		if (version >= 182)
		{
			PropMonsterSummoned.m_ulMonsterNum = m_ulPropSummonedMonsters;
			AWARD_MONSTERS_SUMMONED.Read3(version, br, PropMonsterSummoned);
		}
		for (int l = 0; l < m_ulMonsterContribCnt; l++)
		{
		}
	}

	private void logic_read_task_data_struct_49(int version, BinaryReader br)
	{
		if (version >= 80)
		{
			m_pDelvRegion = new Task_Region[m_ulDelvRegionCnt];
			for (int i = 0; i < m_ulDelvRegionCnt; i++)
			{
				m_pDelvRegion[i] = new Task_Region();
				Task_Region.Read(version, br, m_pDelvRegion[i]);
				if (version < 157)
				{
					m_pDelvRegion[i].MapID = m_ulDelvWorld;
				}
			}
			m_pEnterRegion = new Task_Region[m_ulEnterRegionCnt];
			for (int j = 0; j < m_ulEnterRegionCnt; j++)
			{
				m_pEnterRegion[j] = new Task_Region();
				Task_Region.Read(version, br, m_pEnterRegion[j]);
				if (version < 157)
				{
					m_pEnterRegion[j].MapID = m_ulEnterRegionWorld;
				}
			}
			m_pLeaveRegion = new Task_Region[m_ulLeaveRegionCnt];
			for (int k = 0; k < m_ulLeaveRegionCnt; k++)
			{
				m_pLeaveRegion[k] = new Task_Region();
				Task_Region.Read(version, br, m_pLeaveRegion[k]);
				if (version < 157)
				{
					m_pLeaveRegion[k].MapID = m_ulLeaveRegionWorld;
				}
			}
		}
		if (version >= 215)
		{
			m_pVaguePromptInfo = new VAGUE_PROMPT_INFO[m_ulVaguePromptNumbers];
			for (int l = 0; l < m_ulVaguePromptNumbers; l++)
			{
				m_pVaguePromptInfo[l] = new VAGUE_PROMPT_INFO();
				VAGUE_PROMPT_INFO.Read(version, br, m_pVaguePromptInfo[l]);
			}
		}
	}

	private void logic_read_task_data_struct_50(int version, BinaryReader br)
	{
		m_PremItems = new ITEM_WANTED[m_ulPremItems];
		for (int i = 0; i < m_ulPremItems; i++)
		{
			m_PremItems[i] = new ITEM_WANTED();
			ITEM_WANTED.Read(version, br, m_PremItems[i]);
		}
		m_GivenItems = new ITEM_WANTED[m_ulGivenItems];
		for (int j = 0; j < m_ulGivenItems; j++)
		{
			m_GivenItems[j] = new ITEM_WANTED();
			ITEM_WANTED.Read(version, br, m_GivenItems[j]);
		}
		m_TeamMemsWanted = new TEAM_MEM_WANTED[m_ulTeamMemsWanted];
		for (int k = 0; k < m_ulTeamMemsWanted; k++)
		{
			m_TeamMemsWanted[k] = new TEAM_MEM_WANTED();
			TEAM_MEM_WANTED.Read(version, br, m_TeamMemsWanted[k]);
		}
		if (version >= 109)
		{
			m_PremTitles = new int[m_iPremTitleNumTotal];
			for (int l = 0; l < m_iPremTitleNumTotal; l++)
			{
				m_PremTitles[l] = br.ReadInt32();
			}
		}
		if (version >= 109)
		{
			for (int m = 0; m < m_iPremTitleNumTotal; m++)
			{
			}
		}
	}

	private void logic_read_task_data_struct_51(int version, BinaryReader br)
	{
		if (version >= 195)
		{
			m_MonsterUnwanted = new MONSTER_WANTED[m_ulMonsterUnwanted];
			for (int i = 0; i < m_ulMonsterUnwanted; i++)
			{
				m_MonsterUnwanted[i] = new MONSTER_WANTED();
				MONSTER_WANTED.Read(version, br, m_MonsterUnwanted[i]);
			}
		}
		m_MonsterWanted = new MONSTER_WANTED[m_ulMonsterWanted];
		for (int j = 0; j < m_ulMonsterWanted; j++)
		{
			m_MonsterWanted[j] = new MONSTER_WANTED();
			MONSTER_WANTED.Read(version, br, m_MonsterWanted[j]);
		}
		if (version >= 103)
		{
			m_PlayerWanted = new PLAYER_WANTED[m_ulPlayerWanted];
			for (int k = 0; k < m_ulPlayerWanted; k++)
			{
				m_PlayerWanted[k] = new PLAYER_WANTED();
				PLAYER_WANTED.Read(version, br, m_PlayerWanted[k]);
			}
		}
		m_ItemsWanted = new ITEM_WANTED[m_ulItemsWanted];
		for (int l = 0; l < m_ulItemsWanted; l++)
		{
			m_ItemsWanted[l] = new ITEM_WANTED();
			ITEM_WANTED.Read(version, br, m_ItemsWanted[l]);
		}
	}

	private void logic_read_task_data_struct_52(int version, BinaryReader br)
	{
		if (version >= 215)
		{
			m_pSubmitItemWanted = new ITEM_WANTED[m_ulSubmitItemWantedNum];
			for (int i = 0; i < m_ulSubmitItemWantedNum; i++)
			{
				m_pSubmitItemWanted[i] = new ITEM_WANTED();
				ITEM_WANTED.Read(version, br, m_pSubmitItemWanted[i]);
			}
		}
		if (version >= 223)
		{
			m_pTSMNPCServices = new TSMNPCServices[m_uSpecialMethodNpcServicesCount];
			for (int j = 0; j < m_uSpecialMethodNpcServicesCount; j++)
			{
				m_pTSMNPCServices[j] = new TSMNPCServices();
				TSMNPCServices.Read(version, br, m_pTSMNPCServices[j]);
			}
			m_pTSMTargetTask = new TSMTargetTask[m_uSpecialMethodTargetTaskCount];
			for (int k = 0; k < m_uSpecialMethodTargetTaskCount; k++)
			{
				m_pTSMTargetTask[k] = new TSMTargetTask();
				TSMTargetTask.Read(version, br, m_pTSMTargetTask[k]);
			}
		}
	}

	private void logic_read_task_data_struct_53(int version, BinaryReader br)
	{
		if (version >= 63)
		{
			ValidateExpressionGroupCount(m_ulExpCnt, br, nameof(m_ulExpCnt));
			m_pszExp = new char[m_ulExpCnt][];
			m_pExpArr = new TASK_EXPRESSION[m_ulExpCnt][];
			for (int i = 0; i < m_ulExpCnt; i++)
			{
				m_pszExp[i] = GlobalFunctions.ReadChars(64, br);
				m_pExpArr[i] = new TASK_EXPRESSION[64];
				for (int j = 0; j < m_pExpArr[i].Length; j++)
				{
					m_pExpArr[i][j] = new TASK_EXPRESSION();
					TASK_EXPRESSION.Read(version, br, m_pExpArr[i][j]);
				}
			}
			m_pTaskChar = new short[m_ulTaskCharCnt][];
			for (int k = 0; k < m_ulTaskCharCnt; k++)
			{
				m_pTaskChar[k] = GlobalFunctions.ReadNameChars(64, br);
			}
		}
		if (version >= 178)
		{
			ValidateExpressionGroupCount(m_ulPersonExpCnt, br, nameof(m_ulPersonExpCnt));
			PersonExp = new char[m_ulPersonExpCnt][];
			PersonExpArr = new TASK_EXPRESSION[m_ulPersonExpCnt][];
			for (int l = 0; l < m_ulPersonExpCnt; l++)
			{
				PersonExp[l] = GlobalFunctions.ReadChars(64, br);
				PersonExpArr[l] = new TASK_EXPRESSION[64];
				for (int m = 0; m < PersonExpArr[l].Length; m++)
				{
					PersonExpArr[l][m] = new TASK_EXPRESSION();
					TASK_EXPRESSION.Read(version, br, PersonExpArr[l][m]);
				}
			}
			PersonTaskChar = new short[m_ulPersonTaskCharCnt][];
			for (int n = 0; n < m_ulPersonTaskCharCnt; n++)
			{
				PersonTaskChar[n] = GlobalFunctions.ReadNameChars(64, br);
			}
		}
		if (version < 185)
		{
			return;
		}
		ValidateExpressionGroupCount(m_ulHistoryExpCnt, br, nameof(m_ulHistoryExpCnt));
		HistoryExp = new char[m_ulHistoryExpCnt][];
		HistoryExpArr = new TASK_EXPRESSION[m_ulHistoryExpCnt][];
		for (int num = 0; num < m_ulHistoryExpCnt; num++)
		{
			HistoryExp[num] = GlobalFunctions.ReadChars(64, br);
			HistoryExpArr[num] = new TASK_EXPRESSION[64];
			for (int num2 = 0; num2 < HistoryExpArr[num].Length; num2++)
			{
				HistoryExpArr[num][num2] = new TASK_EXPRESSION();
				TASK_EXPRESSION.Read(version, br, HistoryExpArr[num][num2]);
			}
		}
		HistoryTaskChar = new short[m_ulHistoryTaskCharCnt][];
		for (int num3 = 0; num3 < m_ulHistoryTaskCharCnt; num3++)
		{
			HistoryTaskChar[num3] = GlobalFunctions.ReadNameChars(64, br);
		}
	}

	private void logic_read_task_data_struct_54(int version, BinaryReader br)
	{
		if (version < 80)
		{
			return;
		}
		m_pReachSite = new Task_Region[m_ulReachSiteCnt];
		for (int i = 0; i < m_ulReachSiteCnt; i++)
		{
			m_pReachSite[i] = new Task_Region();
			Task_Region.Read(version, br, m_pReachSite[i]);
			if (version < 157)
			{
				m_pReachSite[i].MapID = m_ulReachSiteId;
			}
		}
		m_pLeaveSite = new Task_Region[m_ulLeaveSiteCnt];
		for (int j = 0; j < m_ulLeaveSiteCnt; j++)
		{
			m_pLeaveSite[j] = new Task_Region();
			Task_Region.Read(version, br, m_pLeaveSite[j]);
			if (version < 157)
			{
				m_pLeaveSite[j].MapID = m_ulLeaveSiteId;
			}
		}
	}

	private void logic_read_task_data_struct_55(int version, BinaryReader br)
	{
		if (version >= 227)
		{
			m_pChangeSceneRemoveItemRegionNum = new ITEM_WANTED[m_ulChangeSceneRemoveItemRegionNum];
			for (int i = 0; i < m_ulChangeSceneRemoveItemRegionNum; i++)
			{
				m_pChangeSceneRemoveItemRegionNum[i] = new ITEM_WANTED();
				ITEM_WANTED.Read(version, br, m_pChangeSceneRemoveItemRegionNum[i]);
			}
			m_pChangeSceneRemoveNum = new Task_Region[m_ulChangeSceneRemoveNum];
			for (int j = 0; j < m_ulChangeSceneRemoveNum; j++)
			{
				m_pChangeSceneRemoveNum[j] = new Task_Region();
				Task_Region.Read(version, br, m_pChangeSceneRemoveNum[j]);
			}
		}
	}

	private void logic_read_task_data_struct_56(int version, BinaryReader br)
	{
		if (version >= 126)
		{
			m_HomeItemsWanted = new HOME_ITEM_WANTED[m_ulHomeItemsWanted];
			for (int i = 0; i < m_ulHomeItemsWanted; i++)
			{
				m_HomeItemsWanted[i] = new HOME_ITEM_WANTED();
				HOME_ITEM_WANTED.Read(version, br, m_HomeItemsWanted[i]);
			}
		}
	}

	private void logic_read_task_data_struct_57(int version, BinaryReader br)
	{
		if (version >= 140)
		{
			TaskEventMonsterData = new TaskEventData[m_usTaskEventMonsterCount];
			for (int i = 0; i < m_usTaskEventMonsterCount; i++)
			{
				TaskEventMonsterData[i] = new TaskEventData();
				TaskEventData.Read(version, br, TaskEventMonsterData[i]);
			}
			TaskEventMineData = new TaskEventData[m_usTaskEventMineCount];
			for (int j = 0; j < m_usTaskEventMineCount; j++)
			{
				TaskEventMineData[j] = new TaskEventData();
				TaskEventData.Read(version, br, TaskEventMineData[j]);
			}
			TaskEventTaskData = new TaskEventData[m_usTaskEventTaskCount];
			for (int k = 0; k < m_usTaskEventTaskCount; k++)
			{
				TaskEventTaskData[k] = new TaskEventData();
				TaskEventData.Read(version, br, TaskEventTaskData[k]);
			}
		}
	}

	private void logic_read_task_data_struct_58(int version, BinaryReader br)
	{
		AWARD_DATA.Read(version, br, m_Award_S);
		AWARD_DATA.Read(version, br, m_Award_F);
		AWARD_RATIO_SCALE.Read(version, br, m_AwByRatio_S);
		AWARD_RATIO_SCALE.Read(version, br, m_AwByRatio_F);
		AWARD_ITEMS_SCALE.Read(version, br, m_AwByItems_S);
		AWARD_ITEMS_SCALE.Read(version, br, m_AwByItems_F);
		if (version >= 140)
		{
			AWARD_RATIO_SCALE.Read(version, br, AwByTaskEventRatio_S);
			AWARD_RATIO_SCALE.Read(version, br, AwByTaskEventRatio_F);
		}
		if (version >= 146)
		{
			AWARD_CARRIER_HP_SCALE.Read(version, br, AwByCarrierHp_S);
			AWARD_CARRIER_HP_SCALE.Read(version, br, AwByCarrierHp_F);
		}
		if (version >= 161)
		{
			AWARD_VAR_SCALE.Read(version, br, AwByVar_S);
			AWARD_VAR_SCALE.Read(version, br, AwByVar_F);
		}
		if (version >= 146)
		{
			SPECIAL_PARAMETERS.Read(version, br, x_SpecialParametersCount, SpecialParameters, m_ID);
		}
	}

	public void logic_write_task_data_struct(int version, BinaryWriter bw)
	{
		List<Action<int, BinaryWriter>> list = new List<Action<int, BinaryWriter>>
		{
			logic_write_task_data_struct_01, logic_write_task_data_struct_02, logic_write_task_data_struct_03, logic_write_task_data_struct_04, logic_write_task_data_struct_05, logic_write_task_data_struct_06, logic_write_task_data_struct_07, logic_write_task_data_struct_08, logic_write_task_data_struct_09, logic_write_task_data_struct_10,
			logic_write_task_data_struct_11, logic_write_task_data_struct_12, logic_write_task_data_struct_13, logic_write_task_data_struct_14, logic_write_task_data_struct_15, logic_write_task_data_struct_16, logic_write_task_data_struct_17, logic_write_task_data_struct_18, logic_write_task_data_struct_19, logic_write_task_data_struct_20,
			logic_write_task_data_struct_21, logic_write_task_data_struct_22, logic_write_task_data_struct_23, logic_write_task_data_struct_24, logic_write_task_data_struct_25, logic_write_task_data_struct_26, logic_write_task_data_struct_27, logic_write_task_data_struct_28, logic_write_task_data_struct_29, logic_write_task_data_struct_30,
			logic_write_task_data_struct_31, logic_write_task_data_struct_32, logic_write_task_data_struct_33, logic_write_task_data_struct_34, logic_write_task_data_struct_35, logic_write_task_data_struct_36, logic_write_task_data_struct_37, logic_write_task_data_struct_38, logic_write_task_data_struct_39, logic_write_task_data_struct_40,
			logic_write_task_data_struct_41, logic_write_task_data_struct_42, logic_write_task_data_struct_43, logic_write_task_data_struct_44, logic_write_task_data_struct_45, logic_write_task_data_struct_46, logic_write_task_data_struct_47, logic_write_task_data_struct_48, logic_write_task_data_struct_49, logic_write_task_data_struct_50,
			logic_write_task_data_struct_51, logic_write_task_data_struct_52, logic_write_task_data_struct_53, logic_write_task_data_struct_54, logic_write_task_data_struct_55, logic_write_task_data_struct_56, logic_write_task_data_struct_57, logic_write_task_data_struct_58
		};
		for (int i = 0; i < list.Count; i++)
		{
			list[i](version, bw);
		}
	}

	private void logic_write_task_data_struct_01(int version, BinaryWriter bw)
	{
		if (version >= 153)
		{
			bw.Write(m_usIDSpace);
		}
		bw.Write(m_ID);
		GlobalFunctions.WriteNameChars(bw, m_szName);
		if (version < 135)
		{
			bw.Write(m_bHasSign);
		}
		if (version < 176)
		{
			bw.Write(m_pszSignaturePointer);
		}
		bw.Write(m_ulType);
		bw.Write(m_ulTimeLimit);
	}

	private void logic_write_task_data_struct_02(int version, BinaryWriter bw)
	{
		if (version >= 68)
		{
			if (version < 135)
			{
				bw.Write(m_bOfflineFail);
			}
			bw.Write(m_bAbsFail);
			task_tm.Write(version, bw, m_tmAbsFailTime);
			if (version >= 175)
			{
				bw.Write(m_bNextTimeFail);
				task_tm.Write(version, bw, m_tmNextFailTime);
			}
			if (version < 135)
			{
				bw.Write(m_bItemNotTakeOff);
			}
		}
		if (version >= 52 && version < 135)
		{
			bw.Write(m_bAbsTime);
		}
		bw.Write(m_ulTimetable);
		if (version >= 52)
		{
			int maxTimetableSize = GlobalFunctions.GetMaxTimetableSize(version);
			for (int i = 0; i < maxTimetableSize; i++)
			{
				bw.Write(m_tmType[i]);
			}
		}
		if (version < 176)
		{
			bw.Write(m_tmStartPointer);
			bw.Write(m_tmEndPointer);
		}
		if (version >= 52)
		{
			bw.Write(m_lAvailFrequency);
			bw.Write(m_lFrequencyNum);
		}
		if (version >= 191)
		{
			bw.Write(m_lPeriodLimit);
		}
		if (version >= 175)
		{
			bw.Write(m_bAvailFrequency);
			task_tm.Write(version, bw, m_tmAvailFrequency);
		}
	}

	private void logic_write_task_data_struct_03(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			bw.Write(m_bChooseOne);
			bw.Write(m_bRandOne);
			bw.Write(m_bExeChildInOrder);
			bw.Write(m_bParentAlsoFail);
			bw.Write(m_bParentAlsoSucc);
			bw.Write(m_bCanGiveUp);
			bw.Write(m_bCanRedo);
			bw.Write(m_bCanRedoAfterFailure);
			bw.Write(m_bClearAsGiveUp);
			bw.Write(m_bNeedRecord);
			bw.Write(m_bFailAsPlayerDie);
		}
		bw.Write(m_ulMaxReceiver);
		if (version < 135)
		{
			bw.Write(m_bDelvInZone);
		}
		bw.Write(m_ulDelvWorld);
	}

	private void logic_write_task_data_struct_04(int version, BinaryWriter bw)
	{
		if (version >= 80)
		{
			bw.Write(m_ulDelvRegionCnt);
			if (version < 176)
			{
				bw.Write(m_pDelvRegionPointer);
			}
		}
		else
		{
			bw.Write(m_ulDelvRegionCnt);
			Task_Region.Write(version, bw, m_pDelvRegion[0]);
		}
	}

	private void logic_write_task_data_struct_05(int version, BinaryWriter bw)
	{
		if (version < 68)
		{
			return;
		}
		if (version < 135)
		{
			bw.Write(m_bEnterRegionFail);
		}
		bw.Write(m_ulEnterRegionWorld);
		if (version >= 80)
		{
			bw.Write(m_ulEnterRegionCnt);
			if (version < 176)
			{
				bw.Write(m_pEnterRegionPointer);
			}
		}
		else
		{
			Task_Region.Write(version, bw, m_pEnterRegion[0]);
		}
	}

	private void logic_write_task_data_struct_06(int version, BinaryWriter bw)
	{
		if (version < 68)
		{
			return;
		}
		if (version < 135)
		{
			bw.Write(m_bLeaveRegionFail);
		}
		bw.Write(m_ulLeaveRegionWorld);
		if (version >= 80)
		{
			bw.Write(m_ulLeaveRegionCnt);
			if (version < 176)
			{
				bw.Write(m_pLeaveRegionPointer);
			}
		}
		else
		{
			Task_Region.Write(version, bw, m_pLeaveRegion[0]);
		}
	}

	private void logic_write_task_data_struct_07(int version, BinaryWriter bw)
	{
		if (version >= 97 && version < 135)
		{
			bw.Write(m_bLeaveForceFail);
		}
		if (version < 135)
		{
			bw.Write(m_bTransTo);
		}
		bw.Write(m_ulTransWldId);
		ZONE_VERT.Write(version, bw, m_TransPt);
		if (version >= 52)
		{
			bw.Write(m_lMonsCtrl);
			if (version < 135)
			{
				bw.Write(m_bTrigCtrl);
			}
		}
	}

	private void logic_write_task_data_struct_08(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			bw.Write(m_bAutoDeliver);
			if (version >= 84)
			{
				bw.Write(m_bDisplayInExclusiveUI);
			}
			if (version >= 89)
			{
				bw.Write(m_bReadyToNotifyServer);
			}
			if (version >= 116)
			{
				bw.Write(m_bUsedInTokenShop);
			}
			bw.Write(m_bDeathTrig);
			bw.Write(m_bClearAcquired);
		}
		bw.Write(m_ulSuitableLevel);
		if (version < 135)
		{
			bw.Write(m_bShowPrompt);
			bw.Write(m_bKeyTask);
		}
		bw.Write(m_ulDelvNPC);
		bw.Write(m_ulAwardNPC);
	}

	private void logic_write_task_data_struct_09(int version, BinaryWriter bw)
	{
		if (version >= 198)
		{
			bw.Write(m_ulChangeKeyCnt);
			bw.Write(m_ulChangePersonKeyCnt);
			bw.Write(m_ulChangeHistoryKeyCnt);
		}
	}

	private void logic_write_task_data_struct_10(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			bw.Write(m_bSkillTask);
			if (version >= 52)
			{
				bw.Write(m_bCanSeekOut);
				bw.Write(m_bShowDirection);
			}
			if (version >= 55)
			{
				bw.Write(m_bMarriage);
			}
			if (version == 125)
			{
				bw.Write(m_ulChangeKeyCnt);
				bw.Write(m_plChangeKeyPointer);
				bw.Write(m_plChangeKeyValuePointer);
				bw.Write(m_pbChangeTypePointer);
			}
		}
		if (version >= 63 && version < 135)
		{
			bw.Write(m_bSwitchSceneFail);
			bw.Write(m_bHidden);
		}
		if (version >= 78)
		{
			if (version < 135)
			{
				bw.Write(m_bDeliverySkill);
			}
			bw.Write(m_iDeliveredSkillID);
			bw.Write(m_iDeliveredSkillLevel);
			if (version < 135)
			{
				bw.Write(m_bShowGfxFinished);
			}
		}
		if (version >= 79 && version < 135)
		{
			bw.Write(m_bChangePQRanking);
		}
		if (version >= 81)
		{
			if (version < 135)
			{
				bw.Write(m_bCompareItemAndInventory);
			}
			bw.Write(m_ulInventorySlotNum);
		}
	}

	private void logic_write_task_data_struct_11(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			if (version >= 123)
			{
				bw.Write(m_bTowerTask);
			}
			if (version >= 126)
			{
				bw.Write(m_bHomeTask);
			}
			if (version >= 128)
			{
				bw.Write(m_bDeliverInHostHome);
				bw.Write(m_bFinishInHostHome);
			}
		}
	}

	private void logic_write_task_data_struct_12(int version, BinaryWriter bw)
	{
		if (version >= 75)
		{
			if (version < 135)
			{
				bw.Write(m_bPQTask);
			}
			bw.Write(m_ulPQExpCnt);
			if (version < 176)
			{
				bw.Write(m_pszPQExpPointer);
				bw.Write(m_pPQExpArrPointer);
			}
			if (version < 135)
			{
				bw.Write(m_bPQSubTask);
				bw.Write(m_bClearContrib);
			}
			bw.Write(m_ulMonsterContribCnt);
			if (version < 176)
			{
				bw.Write(m_MonstersContribPointer);
			}
		}
	}

	private void logic_write_task_data_struct_13(int version, BinaryWriter bw)
	{
		if (version >= 91)
		{
			bw.Write(m_iPremNeedRecordTasksNum);
			if (version < 135)
			{
				bw.Write(m_bShowByNeedRecordTasksNum);
			}
		}
		if (version >= 87)
		{
			bw.Write(m_iPremiseFactionContrib);
			if (version < 135)
			{
				bw.Write(m_bShowByFactionContrib);
			}
		}
		if (version < 135)
		{
			if (version >= 75)
			{
				bw.Write(m_bAccountTaskLimit);
			}
			if (version >= 115)
			{
				bw.Write(m_bRoleTaskLimit);
			}
		}
		if (version >= 75)
		{
			bw.Write(m_ulAccountTaskLimitCnt);
		}
	}

	private void logic_write_task_data_struct_14(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			if (version >= 105)
			{
				bw.Write(m_bLeaveFactionFail);
			}
			if (version >= 111)
			{
				bw.Write(m_bNotIncCntWhenFailed);
			}
			if (version >= 108)
			{
				bw.Write(m_bNotClearItemWhenFailed);
			}
			if (version >= 110)
			{
				bw.Write(m_bDisplayInTitleTaskUI);
			}
		}
		if (version >= 146)
		{
			bw.Write(m_iFactionMember);
		}
	}

	private void logic_write_task_data_struct_15(int version, BinaryWriter bw)
	{
		if (version >= 161)
		{
			bw.Write(m_ulCrossServerId);
			bw.Write(m_ulIconStateIDForAwardVar);
			bw.Write(m_lGlobalKeyForAwardVar);
		}
		if (version >= 178)
		{
			bw.Write(m_lPersonKeyForAwardVar);
		}
		if (version >= 185)
		{
			bw.Write(m_lHistoryKeyForAwardVar);
		}
	}

	private void logic_write_task_data_struct_16(int version, BinaryWriter bw)
	{
		if (version >= 175)
		{
			bw.Write(m_bPropNeedComp);
			bw.Write(m_nPropExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prop1KeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prop2KeyValue);
		}
		if (version >= 189)
		{
			bw.Write(m_bPropNeedComp_personal);
			bw.Write(m_nPropExp1AndOrExp2_personal);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prop1KeyValue_personal);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prop2KeyValue_personal);
		}
	}

	private void logic_write_task_data_struct_17(int version, BinaryWriter bw)
	{
		if (version >= 180)
		{
			bw.Write(m_iHideOtherPlayerTime);
			bw.Write(m_ulPropSummonedMonsters);
		}
		if (version < 182)
		{
			AWARD_MONSTERS_SUMMONED.Write2(version, bw, PropMonsterSummoned);
		}
		if (version >= 181)
		{
			bw.Write(m_iGfxType);
		}
		if (version >= 198)
		{
			bw.Write(m_fVaguePromptRadius);
			bw.Write(m_fVaguePromptX);
			bw.Write(m_fVaguePromptY);
			if (version >= 215)
			{
				bw.Write(m_ulVaguePromptNumbers);
			}
		}
		if (version >= 240)
		{
			bw.Write(m_iCameraMovementID);
		}
	}

	private void logic_write_task_data_struct_18(int version, BinaryWriter bw)
	{
		if (version >= 96)
		{
			bw.Write(m_ucPremiseTransformedForm);
			if (version < 135)
			{
				bw.Write(m_bShowByTransformed);
			}
		}
		bw.Write(m_ulPremise_Lev_Min);
		bw.Write(m_ulPremise_Lev_Max);
		if (version >= 113)
		{
			bw.Write(m_bPremCheckMaxHistoryLevel);
		}
		if (version < 135)
		{
			bw.Write(m_bShowByLev);
		}
		if (version >= 113)
		{
			if (version < 135)
			{
				bw.Write(m_bPremCheckReincarnation);
			}
			bw.Write(m_ulPremReincarnationMin);
			bw.Write(m_ulPremReincarnationMax);
			if (version < 135)
			{
				bw.Write(m_bShowByReincarnation);
				bw.Write(m_bPremCheckRealmLevel);
			}
			bw.Write(m_ulPremRealmLevelMin);
			bw.Write(m_ulPremRealmLevelMax);
			if (version < 135)
			{
				bw.Write(m_bPremCheckRealmExpFull);
				bw.Write(m_bShowByRealmLevel);
			}
		}
	}

	private void logic_write_task_data_struct_19(int version, BinaryWriter bw)
	{
		if (version >= 227)
		{
			bw.Write(m_ulChangeSceneRemoveItemRegionNum);
			bw.Write(m_ulChangeSceneRemoveNum);
		}
		bw.Write(m_ulPremItems);
		if (version < 176)
		{
			bw.Write(m_PremItemsPointer);
		}
		if (version < 135)
		{
			bw.Write(m_bShowByItems);
			if (version >= 98)
			{
				bw.Write(m_bPremItemsAnyOne);
			}
		}
		bw.Write(m_ulGivenItems);
		bw.Write(m_ulGivenCmnCount);
		bw.Write(m_ulGivenTskCount);
		if (version >= 215)
		{
			bw.Write(m_ulGivenRelicCount);
			bw.Write(m_ulGivenDongluCmnCount);
		}
		if (version < 176)
		{
			bw.Write(m_GivenItemsPointer);
		}
	}

	private void logic_write_task_data_struct_20(int version, BinaryWriter bw)
	{
		bw.Write(m_ulPremise_Deposit);
		if (version < 135)
		{
			bw.Write(m_bShowByDeposit);
		}
		bw.Write(m_lPremise_Reputation);
		if (version >= 53)
		{
			bw.Write(m_lPremise_RepuMax);
		}
		if (version < 135)
		{
			bw.Write(m_bShowByRepu);
		}
	}

	private void logic_write_task_data_struct_21(int version, BinaryWriter bw)
	{
		bw.Write(m_ulPremise_Task_Count);
		int maxPremTaskCount = GlobalFunctions.GetMaxPremTaskCount(version);
		for (int i = 0; i < maxPremTaskCount; i++)
		{
			bw.Write(m_ulPremise_Tasks[i]);
		}
		if (version >= 153)
		{
			for (int j = 0; j < maxPremTaskCount; j++)
			{
				bw.Write(m_usPremise_Tasks_Space[j]);
			}
		}
		if (version < 135)
		{
			bw.Write(m_bShowByPreTask);
		}
		if (version >= 90)
		{
			bw.Write(m_ulPremise_Task_Least_Num);
		}
		bw.Write(m_ulPremise_Period);
		if (version < 135)
		{
			bw.Write(m_bShowByPeriod);
		}
	}

	private void logic_write_task_data_struct_22(int version, BinaryWriter bw)
	{
		bw.Write(m_ulPremise_Faction);
		if (version >= 93)
		{
			bw.Write(m_iPremise_FactionRole);
		}
		if (version < 135)
		{
			bw.Write(m_bShowByFaction);
		}
		bw.Write(m_ulGender);
		if (version < 135)
		{
			bw.Write(m_bShowByGender);
		}
		bw.Write(m_ulOccupations);
		int maxOccupations = GlobalFunctions.GetMaxOccupations(version);
		for (int i = 0; i < maxOccupations; i++)
		{
			bw.Write(m_Occupations[i]);
		}
		if (version < 135)
		{
			bw.Write(m_bShowByOccup);
			bw.Write(m_bPremise_Spouse);
			bw.Write(m_bShowBySpouse);
			if (version >= 102)
			{
				bw.Write(m_bPremiseWeddingOwner);
				bw.Write(m_bShowByWeddingOwner);
			}
		}
	}

	private void logic_write_task_data_struct_23(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			if (version >= 52)
			{
				bw.Write(m_bGM);
			}
			if (version >= 68)
			{
				bw.Write(m_bShieldUser);
			}
		}
		if (version >= 75)
		{
			if (version < 135)
			{
				bw.Write(m_bShowByRMB);
			}
			bw.Write(m_ulPremRMBMin);
			bw.Write(m_ulPremRMBMax);
			if (version < 135)
			{
				bw.Write(m_bCharTime);
				bw.Write(m_bShowByCharTime);
			}
			bw.Write(m_iCharStartTime);
			bw.Write(m_iCharEndTime);
			task_tm.Write(version, bw, m_tmCharEndTime);
			bw.Write(m_ulCharTimeGreaterThan);
		}
	}

	private void logic_write_task_data_struct_24(int version, BinaryWriter bw)
	{
		if (version >= 153)
		{
			bw.Write(m_usPremise_Cotask_Space);
		}
		bw.Write(m_ulPremise_Cotask);
		bw.Write(m_ulCoTaskCond);
		bw.Write(m_ulMutexTaskCount);
		int maxMutexTasks = GlobalFunctions.GetMaxMutexTasks(version);
		if (version >= 153)
		{
			for (int i = 0; i < maxMutexTasks; i++)
			{
				bw.Write(m_usMutexTasksSpace[i]);
			}
		}
		for (int j = 0; j < maxMutexTasks; j++)
		{
			bw.Write(m_ulMutexTasks[j]);
		}
		for (int k = 0; k < m_lSkillLev.Length; k++)
		{
			bw.Write(m_lSkillLev[k]);
		}
		bw.Write(m_DynTaskType);
		bw.Write(m_ulSpecialAward);
	}

	private void logic_write_task_data_struct_25(int version, BinaryWriter bw)
	{
		if (version < 135)
		{
			bw.Write(m_bTeamwork);
			bw.Write(m_bRcvByTeam);
			bw.Write(m_bSharedTask);
			bw.Write(m_bSharedAchieved);
			bw.Write(m_bCheckTeammate);
		}
		bw.Write(m_fTeammateDist);
		if (version < 135)
		{
			bw.Write(m_bAllFail);
			bw.Write(m_bCapFail);
			bw.Write(m_bCapSucc);
		}
		bw.Write(m_fSuccDist);
		if (version < 135)
		{
			bw.Write(m_bDismAsSelfFail);
			bw.Write(m_bRcvChckMem);
		}
	}

	private void logic_write_task_data_struct_26(int version, BinaryWriter bw)
	{
		bw.Write(m_fRcvMemDist);
		if (version < 135)
		{
			bw.Write(m_bCntByMemPos);
		}
		bw.Write(m_fCntMemDist);
		if (version < 135)
		{
			if (version >= 68)
			{
				bw.Write(m_bAllSucc);
			}
			if (version >= 75)
			{
				bw.Write(m_bCoupleOnly);
			}
			if (version >= 86)
			{
				bw.Write(m_bDistinguishedOcc);
			}
		}
		bw.Write(m_ulTeamMemsWanted);
		if (version < 176)
		{
			bw.Write(m_TeamMemsWantedPointer);
		}
		if (version < 135)
		{
			bw.Write(m_bShowByTeam);
		}
	}

	private void logic_write_task_data_struct_27(int version, BinaryWriter bw)
	{
		if (version >= 59)
		{
			if (version < 135)
			{
				bw.Write(m_bPremNeedComp);
			}
			bw.Write(m_nPremExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prem1KeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prem2KeyValue);
		}
		if (version >= 178)
		{
			bw.Write(m_nPremPersonExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prem1PersonKeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prem2PersonKeyValue);
		}
		if (version >= 185)
		{
			bw.Write(m_nPremHistoryExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prem1HistoryKeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Prem2HistoryKeyValue);
		}
	}

	private void logic_write_task_data_struct_28(int version, BinaryWriter bw)
	{
		if (version >= 97)
		{
			if (version < 135)
			{
				bw.Write(m_bPremCheckForce);
			}
			bw.Write(m_iPremForce);
			if (version < 135)
			{
				bw.Write(m_bShowByForce);
			}
			bw.Write(m_iPremForceReputation);
			if (version < 135)
			{
				bw.Write(m_bShowByForceReputation);
			}
			bw.Write(m_iPremForceContribution);
			if (version < 135)
			{
				bw.Write(m_bShowByForceContribution);
			}
			bw.Write(m_iPremForceExp);
			if (version < 135)
			{
				bw.Write(m_bShowByForceExp);
			}
			bw.Write(m_iPremForceSP);
			if (version < 135)
			{
				bw.Write(m_bShowByForceSP);
			}
		}
		if (version >= 99)
		{
			bw.Write(m_iPremForceActivityLevel);
			if (version < 135)
			{
				bw.Write(m_bShowByForceActivityLevel);
			}
		}
		if (version < 135)
		{
			if (version >= 106)
			{
				bw.Write(m_bPremIsKing);
				bw.Write(m_bShowByKing);
			}
			if (version >= 107)
			{
				bw.Write(m_bPremNotInTeam);
				bw.Write(m_bShowByNotInTeam);
			}
		}
	}

	private void logic_write_task_data_struct_29(int version, BinaryWriter bw)
	{
		if (version >= 109)
		{
			bw.Write(m_iPremTitleNumTotal);
			bw.Write(m_iPremTitleNumRequired);
			if (version < 176)
			{
				bw.Write(m_PremTitlesPointer);
			}
			if (version < 135)
			{
				bw.Write(m_bShowByTitle);
			}
		}
		if (version >= 112)
		{
			for (int i = 0; i < m_iPremHistoryStageIndex.Length; i++)
			{
				bw.Write(m_iPremHistoryStageIndex[i]);
			}
		}
		if (version < 135 && version >= 118)
		{
			bw.Write(m_bShowByHistoryStage);
		}
		if (version >= 114)
		{
			bw.Write(m_ulPremGeneralCardCount);
			if (version < 135)
			{
				bw.Write(m_bShowByGeneralCard);
			}
		}
		if (version >= 117)
		{
			bw.Write(m_iPremGeneralCardRank);
			bw.Write(m_ulPremGeneralCardRankCount);
			if (version < 135)
			{
				bw.Write(m_bShowByGeneralCardRank);
			}
		}
		if (version >= 122)
		{
			bw.Write(m_ulPremIconStateID);
			if (version < 135)
			{
				bw.Write(m_bShowByIconStateID);
			}
		}
		if (version >= 237)
		{
			bw.Write(m_ulFailIconStateID);
		}
		if (version >= 125)
		{
			bw.Write(m_iVIPLevelMin);
			bw.Write(m_iVIPLevelMax);
			if (version < 135)
			{
				bw.Write(m_bShowByVIPLevel);
			}
		}
	}

	private void logic_write_task_data_struct_30(int version, BinaryWriter bw)
	{
		if (version >= 129 && version < 135)
		{
			bw.Write(m_bPremNoHome);
		}
		if (version >= 126)
		{
			bw.Write(m_iPremHomeLevelMin);
			bw.Write(m_iPremHomeLevelMax);
			if (version < 135)
			{
				bw.Write(m_bShowByHomeLevel);
			}
			bw.Write(m_iPremHomeResourceLevelType);
			bw.Write(m_iPremHomeResourceLevelMin);
			bw.Write(m_iPremHomeResourceLevelMax);
			if (version < 135)
			{
				bw.Write(m_bShowByHomeResourceLevel);
			}
			bw.Write(m_iPremHomeFactoryLevelType);
			bw.Write(m_iPremHomeFactoryLevelMin);
			bw.Write(m_iPremHomeFactoryLevelMax);
			if (version < 135)
			{
				bw.Write(m_bShowByHomeFactoryLevel);
			}
			bw.Write(m_iPremHomeFlourishMin);
			bw.Write(m_iPremHomeFlourishMax);
			if (version < 135)
			{
				bw.Write(m_bShowByHomeFlourish);
				bw.Write(m_bPremHomeStorageTask);
				bw.Write(m_bShowByHomeStorageTask);
			}
		}
	}

	private void logic_write_task_data_struct_31(int version, BinaryWriter bw)
	{
		if (version >= 137)
		{
			bw.Write(m_iPremArenaWinCount);
		}
		if (version >= 146)
		{
			bw.Write(m_iPremFactionScore);
			bw.Write(m_iPremFactionMoney);
			bw.Write(m_iPremFactionPersonScore);
		}
		if (version >= 153)
		{
			bw.Write(m_iPremMentorMorality);
			bw.Write(m_iPremMentorStudentValue);
		}
		if (version >= 156)
		{
			bw.Write(m_iPremCoupleIntimacy);
		}
		if (version >= 158)
		{
			bw.Write(m_ulPremDeposit2);
		}
		if (version >= 161)
		{
			bw.Write(m_ulNeededTaskCount);
			int maxNeededTasks = GlobalFunctions.GetMaxNeededTasks(version);
			for (int i = 0; i < maxNeededTasks; i++)
			{
				bw.Write(m_usNeededTasksSpace[i]);
			}
			for (int j = 0; j < maxNeededTasks; j++)
			{
				bw.Write(m_ulNeededTasks[j]);
			}
			bw.Write(m_iNeededTasksLeastNum);
		}
		if (version >= 167)
		{
			bw.Write(m_iCamp);
			bw.Write(m_iCampPower);
			bw.Write(m_iNeedFriendPoint);
		}
		if (version >= 175)
		{
			bw.Write(m_iRankType);
			bw.Write(m_iRankGradeMin);
			bw.Write(m_iRankGradeMax);
		}
		if (version >= 198)
		{
			bw.Write(m_ulPremPanguLevelMin);
			bw.Write(m_ulPremPanguLevelMax);
			if (version >= 215)
			{
				bw.Write(m_ulPremPanguLevelYear);
			}
			bw.Write(m_iAchievementSeriesId);
			if (version >= 215)
			{
				bw.Write(m_iPanguEquipYear);
				bw.Write(m_iPanguEquipSlot);
				bw.Write(m_iPanguEquipQuality);
				bw.Write(m_iPanguEquipLevel);
			}
			if (version >= 218)
			{
				bw.Write(m_cPremInventorySizeMin);
				bw.Write(m_cPremInventorySizeMax);
				bw.Write(m_cPremStorageSizeMin);
				bw.Write(m_cPremStorageSizeMax);
			}
			if (version >= 223)
			{
				bw.Write(m_iPremLieMoLevelMin);
				bw.Write(m_iPremLieMoLevelMax);
				bw.Write(m_iPremYuMoLevelMin);
				bw.Write(m_iPremYuMoLevelMax);
				bw.Write(m_cEffectiveGameServer);
			}
			if (version >= 229)
			{
				bw.Write(m_iPremDailyActivityValue);
			}
		}
	}

	private void logic_write_task_data_struct_32(int version, BinaryWriter bw)
	{
		if (version >= 195)
		{
			bw.Write(m_ulMonsterUnwanted);
		}
		bw.Write(m_enumMethod);
		bw.Write(m_enumFinishType);
		if (version >= 103)
		{
			bw.Write(m_ulPlayerWanted);
			if (version < 176)
			{
				bw.Write(m_PlayerWantedPointer);
			}
		}
		bw.Write(m_ulMonsterWanted);
		if (version < 176)
		{
			bw.Write(m_MonsterWantedPointer);
		}
		bw.Write(m_ulItemsWanted);
		if (version < 176)
		{
			bw.Write(m_ItemsWantedPointer);
		}
		bw.Write(m_ulGoldWanted);
		if (version >= 88)
		{
			bw.Write(m_iFactionContribWanted);
		}
		if (version >= 89)
		{
			bw.Write(m_iFactionExpContribWanted);
		}
	}

	private void logic_write_task_data_struct_33(int version, BinaryWriter bw)
	{
		bw.Write(m_ulNPCToProtect);
		bw.Write(m_ulProtectTimeLen);
		bw.Write(m_ulNPCMoving);
		bw.Write(m_ulNPCDestSite);
	}

	private void logic_write_task_data_struct_34(int version, BinaryWriter bw)
	{
		if (version >= 80)
		{
			if (version < 176)
			{
				bw.Write(m_pReachSitePointer);
			}
			bw.Write(m_ulReachSiteCnt);
			bw.Write(m_ulReachSiteId);
		}
		else
		{
			bw.Write(m_ulReachSiteCnt);
			Task_Region.Write(version, bw, m_pReachSite[0]);
			bw.Write(m_ulReachSiteId);
		}
		bw.Write(m_ulWaitTime);
		if (version >= 94)
		{
			ZONE_VERT.Write(version, bw, m_TreasureStartZone);
			bw.Write(m_ucZonesNumX);
			bw.Write(m_ucZonesNumZ);
			bw.Write(m_ucZoneSide);
		}
		if (version >= 137)
		{
			bw.Write(m_usZoneMapID);
		}
		if (version < 69)
		{
			return;
		}
		if (version >= 80)
		{
			if (version < 176)
			{
				bw.Write(m_pLeaveSitePointer);
			}
			bw.Write(m_ulLeaveSiteCnt);
			bw.Write(m_ulLeaveSiteId);
		}
		else
		{
			bw.Write(m_ulLeaveSiteCnt);
			Task_Region.Write(version, bw, m_pLeaveSite[0]);
			bw.Write(m_ulLeaveSiteId);
		}
	}

	private void logic_write_task_data_struct_35(int version, BinaryWriter bw)
	{
		if (version >= 59)
		{
			if (version < 135)
			{
				bw.Write(m_bFinNeedComp);
			}
			bw.Write(m_nFinExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Fin1KeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Fin2KeyValue);
		}
		if (version >= 178)
		{
			bw.Write(m_nFinPersonExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Fin1PersonKeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Fin2PersonKeyValue);
		}
		if (version >= 185)
		{
			bw.Write(m_nFinHistoryExp1AndOrExp2);
			COMPARE_KEY_VALUE.Write(version, bw, m_Fin1HistoryKeyValue);
			COMPARE_KEY_VALUE.Write(version, bw, m_Fin2HistoryKeyValue);
		}
	}

	private void logic_write_task_data_struct_38(int version, BinaryWriter bw)
	{
		if (version >= 104)
		{
			bw.Write(m_ucTransformedForm);
		}
		if (version >= 215)
		{
			bw.Write(m_ulMonsterShapeID);
		}
		if (version >= 156 && version < 175)
		{
			bw.Write(TransformedDescID);
		}
		if (version >= 113)
		{
			bw.Write(m_ulReachLevel);
			bw.Write(m_ulReachReincarnationCount);
			bw.Write(m_ulReachRealmLevel);
			bw.Write(m_uiEmotion);
		}
		if (version >= 153)
		{
			bw.Write(m_ulGrowthTarget);
		}
	}

	private void logic_write_task_data_struct_39(int version, BinaryWriter bw)
	{
		if (version >= 223)
		{
			bw.Write(m_uSpecialMethodType);
			bw.Write(m_uSpecialMethodParm1);
			bw.Write(m_uSpecialMethodParm2);
			bw.Write(m_uSpecialMethodParm3);
			bw.Write(m_uSpecialMethodNpcServicesCount);
			bw.Write(m_uSpecialMethodNpcServicesLeastLeastCount);
			bw.Write(m_uSpecialMethodTargetTaskCount);
			bw.Write(m_uSpecialMethodTargetTaskLeastCount);
		}
	}

	private void logic_write_task_data_struct_40(int version, BinaryWriter bw)
	{
		if (version >= 122)
		{
			bw.Write(m_ulTMIconStateID);
		}
		if (version >= 156 && version < 175)
		{
			bw.Write(TMIconStateDescID);
		}
		if (version >= 127)
		{
			bw.Write(m_ulTMHomeLevelType);
		}
		if (version >= 126)
		{
			bw.Write(m_ulTMReachHomeLevel);
			bw.Write(m_ulTMReachHomeFlourish);
			bw.Write(m_ulHomeItemsWanted);
			if (version < 176)
			{
				bw.Write(m_HomeItemsWantedPointer);
			}
		}
		if (version >= 135)
		{
			bw.Write(m_ulBindOnCarrierId);
			if (version >= 140)
			{
				bw.Write(Convert.ToInt16(m_ulTMReachArenaCount));
			}
			else
			{
				bw.Write(m_ulTMReachArenaCount);
			}
		}
		if (version >= 137)
		{
			if (version >= 140)
			{
				bw.Write(Convert.ToInt16(m_ulTMReachArenaWinCount));
			}
			else
			{
				bw.Write(m_ulTMReachArenaWinCount);
			}
		}
		if (version >= 215)
		{
			bw.Write(m_ulTransmitPointID);
		}
		if (version >= 156)
		{
			GlobalFunctions.WriteNameChars(bw, m_szShowDialogName);
		}
		if (version >= 167)
		{
			bw.Write(m_iTriggerEvent);
		}
		if (version >= 175)
		{
			bw.Write(m_iVerifyStateLayer);
			bw.Write(m_ulVerifyStateLayerID);
			bw.Write(m_iKeyWordIndex);
		}
	}

	private void logic_write_task_data_struct_41(int version, BinaryWriter bw)
	{
		if (version >= 140)
		{
			GlobalFunctions.WriteNameChars(bw, m_TaskEventName);
			bw.Write(m_TaskEventType);
			bw.Write(m_usTaskEventTimeOrScore);
			bw.Write(m_usTaskEventMonsterCount);
			if (version < 176)
			{
				bw.Write(TaskEventMonsterDataPointer);
			}
			bw.Write(m_usTaskEventMineCount);
			if (version < 176)
			{
				bw.Write(TaskEventMineDataPointer);
			}
			bw.Write(m_usTaskEventTaskCount);
			if (version < 176)
			{
				bw.Write(TaskEventTaskDataPointer);
			}
		}
		if (version >= 146)
		{
			bw.Write(m_FactionPersonScore);
		}
		if (version >= 153)
		{
			bw.Write(m_iTinyGameType);
		}
		if (version >= 215)
		{
			bw.Write(m_iSlotMachineType);
		}
		if (version >= 158)
		{
			bw.Write(m_ulGoldWanted2);
		}
		if (version >= 185)
		{
			bw.Write(m_chatGroupId);
		}
		if (version >= 219)
		{
			bw.Write(m_HintConfigId);
		}
		if (version >= 188)
		{
			bw.Write(m_iGuessStringID);
		}
	}

	private void logic_write_task_data_struct_42(int version, BinaryWriter bw)
	{
		if (version >= 194)
		{
			bw.Write(camera_pos_x);
			bw.Write(camera_pos_y);
			bw.Write(camera_pos_z);
			bw.Write(camera_quat_x);
			bw.Write(camera_quat_y);
			bw.Write(camera_quat_z);
			bw.Write(camera_quat_a);
			bw.Write(camera_target_pos_x);
			bw.Write(camera_target_pos_y);
			bw.Write(camera_target_pos_z);
			bw.Write(camera_target_quat_x);
			bw.Write(camera_target_quat_y);
			bw.Write(camera_target_quat_z);
			bw.Write(camera_target_quat_a);
			bw.Write(camera_rotate_axis);
			bw.Write(camera_rotate_angle);
			bw.Write(camera_take_seconds);
		}
		if (version >= 215)
		{
			bw.Write(m_ulSubmitItemWantedNum);
		}
		if (version >= 228)
		{
			bw.Write(m_ulDailyActivityValue);
		}
	}

	private void logic_write_task_data_struct_36(int version, BinaryWriter bw)
	{
		if (version >= 63)
		{
			bw.Write(m_ulExpCnt);
			if (version < 176)
			{
				bw.Write(m_pszExpPointer);
				bw.Write(m_pExpArrPointer);
			}
		}
		if (version >= 178)
		{
			bw.Write(m_ulPersonExpCnt);
		}
		if (version >= 185)
		{
			bw.Write(m_ulHistoryExpCnt);
		}
	}

	private void logic_write_task_data_struct_37(int version, BinaryWriter bw)
	{
		if (version >= 63)
		{
			bw.Write(m_ulTaskCharCnt);
			if (version < 176)
			{
				bw.Write(m_pTaskCharPointer);
			}
		}
		if (version >= 178)
		{
			bw.Write(m_ulPersonTaskCharCnt);
		}
		if (version >= 185)
		{
			bw.Write(m_ulHistoryTaskCharCnt);
		}
	}

	private void logic_write_task_data_struct_43(int version, BinaryWriter bw)
	{
		bw.Write(m_ulAwardType_S);
		bw.Write(m_ulAwardType_F);
		if (version < 176)
		{
			bw.Write(m_Award_SPointer);
			bw.Write(m_Award_FPointer);
			bw.Write(m_AwByRatio_SPointer);
			bw.Write(m_AwByRatio_FPointer);
			bw.Write(m_AwByItems_SPointer);
			bw.Write(m_AwByItems_FPointer);
			if (version >= 140)
			{
				bw.Write(AwByTaskEventRatio_SPointer);
				bw.Write(AwByTaskEventRatio_FPointer);
			}
			if (version >= 146)
			{
				bw.Write(AwByCarrierHp_SPointer);
				bw.Write(AwByCarrierHp_FPointer);
			}
			if (version >= 161)
			{
				bw.Write(AwByVar_SPointer);
				bw.Write(AwByVar_FPointer);
			}
		}
		bw.Write(m_ulParent);
		bw.Write(m_ulPrevSibling);
		bw.Write(m_ulNextSibling);
		bw.Write(m_ulFirstChild);
		if (version >= 83)
		{
			if (version < 135)
			{
				bw.Write(m_bIsLibraryTask);
			}
			bw.Write(m_fLibraryTasksProbability);
		}
		if (version >= 95 && version < 135)
		{
			bw.Write(m_bIsUniqueStorageTask);
		}
		if (version >= 119)
		{
			bw.Write(m_iWorldContribution);
		}
		if (version >= 215)
		{
			bw.Write(m_iMaskDisableIcon);
		}
	}

	private void logic_write_task_data_struct_44(int version, BinaryWriter bw)
	{
		if (version >= 135)
		{
			byte[] array = new byte[GlobalFunctions.GetCombinedSwitches(version)];
			GlobalFunctions.SetParam(version, array, 0, m_bShowByTransformed);
			GlobalFunctions.SetParam(version, array, 1, m_bShowByLev);
			GlobalFunctions.SetParam(version, array, 2, m_bPremCheckReincarnation);
			GlobalFunctions.SetParam(version, array, 3, m_bShowByReincarnation);
			GlobalFunctions.SetParam(version, array, 4, m_bPremCheckRealmLevel);
			GlobalFunctions.SetParam(version, array, 5, m_bPremCheckRealmExpFull);
			if (version >= 232)
			{
				GlobalFunctions.SetParam(version, array, 6, m_bCheckTradeTime);
				GlobalFunctions.SetParam(version, array, 7, m_bShowByTradeTime);
			}
			GlobalFunctions.SetParam(version, array, 8, m_bShowByRealmLevel);
			GlobalFunctions.SetParam(version, array, 9, m_bShowByItems);
			GlobalFunctions.SetParam(version, array, 10, m_bPremItemsAnyOne);
			if (version >= 215)
			{
				GlobalFunctions.SetParam(version, array, 11, m_bMethodItemsRandOne);
			}
			GlobalFunctions.SetParam(version, array, 12, m_bNotOpenWithItem);
			GlobalFunctions.SetParam(version, array, 13, m_bShowByDeposit);
			GlobalFunctions.SetParam(version, array, 14, m_bShowByRepu);
			GlobalFunctions.SetParam(version, array, 15, m_bShowByPreTask);
			GlobalFunctions.SetParam(version, array, 16, m_bShowByPeriod);
			GlobalFunctions.SetParam(version, array, 17, m_bShowByFaction);
			GlobalFunctions.SetParam(version, array, 18, m_bShowByGender);
			GlobalFunctions.SetParam(version, array, 19, m_bShowByOccup);
			GlobalFunctions.SetParam(version, array, 20, m_bPremise_Spouse);
			GlobalFunctions.SetParam(version, array, 21, m_bShowBySpouse);
			GlobalFunctions.SetParam(version, array, 22, m_bPremiseWeddingOwner);
			GlobalFunctions.SetParam(version, array, 23, m_bShowByWeddingOwner);
			GlobalFunctions.SetParam(version, array, 24, m_bGM);
			GlobalFunctions.SetParam(version, array, 25, m_bShieldUser);
			GlobalFunctions.SetParam(version, array, 26, m_bShowByRMB);
			GlobalFunctions.SetParam(version, array, 27, m_bCharTime);
			GlobalFunctions.SetParam(version, array, 28, m_bShowByCharTime);
			GlobalFunctions.SetParam(version, array, 29, m_bTeamwork);
			GlobalFunctions.SetParam(version, array, 30, m_bRcvByTeam);
			GlobalFunctions.SetParam(version, array, 31, m_bSharedTask);
			GlobalFunctions.SetParam(version, array, 32, m_bSharedAchieved);
			GlobalFunctions.SetParam(version, array, 33, m_bCheckTeammate);
			GlobalFunctions.SetParam(version, array, 34, m_bAllFail);
			GlobalFunctions.SetParam(version, array, 35, m_bCapFail);
			GlobalFunctions.SetParam(version, array, 36, m_bCapSucc);
			GlobalFunctions.SetParam(version, array, 37, m_bDismAsSelfFail);
			GlobalFunctions.SetParam(version, array, 38, m_bRcvChckMem);
			GlobalFunctions.SetParam(version, array, 39, m_bCntByMemPos);
			GlobalFunctions.SetParam(version, array, 40, m_bAllSucc);
			GlobalFunctions.SetParam(version, array, 41, m_bCoupleOnly);
			GlobalFunctions.SetParam(version, array, 42, m_bDistinguishedOcc);
			GlobalFunctions.SetParam(version, array, 43, m_bShowByTeam);
			GlobalFunctions.SetParam(version, array, 44, m_bPremNeedComp);
			if (version >= 178)
			{
				GlobalFunctions.SetParam(version, array, 45, m_bPremHistoryNeedComp);
			}
			if (version >= 185)
			{
				GlobalFunctions.SetParam(version, array, 46, m_bPremNeedCompHistory);
			}
			GlobalFunctions.SetParam(version, array, 47, m_bPremCheckForce);
			GlobalFunctions.SetParam(version, array, 48, m_bShowByForce);
			GlobalFunctions.SetParam(version, array, 49, m_bShowByForceReputation);
			GlobalFunctions.SetParam(version, array, 50, m_bShowByForceContribution);
			GlobalFunctions.SetParam(version, array, 51, m_bShowByForceExp);
			GlobalFunctions.SetParam(version, array, 52, m_bShowByForceSP);
			GlobalFunctions.SetParam(version, array, 53, m_bShowByForceActivityLevel);
			GlobalFunctions.SetParam(version, array, 54, m_bPremIsKing);
			GlobalFunctions.SetParam(version, array, 55, m_bShowByKing);
			GlobalFunctions.SetParam(version, array, 56, m_bPremNotInTeam);
			GlobalFunctions.SetParam(version, array, 57, m_bShowByNotInTeam);
			GlobalFunctions.SetParam(version, array, 58, m_bShowByTitle);
			GlobalFunctions.SetParam(version, array, 59, m_bShowByHistoryStage);
			GlobalFunctions.SetParam(version, array, 60, m_bShowByGeneralCard);
			GlobalFunctions.SetParam(version, array, 61, m_bShowByGeneralCardRank);
			GlobalFunctions.SetParam(version, array, 62, m_bShowByIconStateID);
			GlobalFunctions.SetParam(version, array, 63, m_bShowByVIPLevel);
			GlobalFunctions.SetParam(version, array, 64, m_bPremNoHome);
			GlobalFunctions.SetParam(version, array, 65, m_bShowByHomeLevel);
			GlobalFunctions.SetParam(version, array, 66, m_bShowByHomeResourceLevel);
			GlobalFunctions.SetParam(version, array, 67, m_bShowByHomeFactoryLevel);
			GlobalFunctions.SetParam(version, array, 68, m_bShowByHomeFlourish);
			GlobalFunctions.SetParam(version, array, 69, m_bPremHomeStorageTask);
			GlobalFunctions.SetParam(version, array, 70, m_bShowByHomeStorageTask);
			GlobalFunctions.SetParam(version, array, 71, m_bMonsterTotalCount);
			if (version >= 195)
			{
				GlobalFunctions.SetParam(version, array, 72, m_bDoNotShowGfx);
			}
			GlobalFunctions.SetParam(version, array, 73, m_bFinNeedComp);
			if (version >= 178)
			{
				GlobalFunctions.SetParam(version, array, 74, m_bFinPersonNeedComp);
			}
			if (version >= 185)
			{
				GlobalFunctions.SetParam(version, array, 75, m_bFinHistoryNeedComp);
			}
			GlobalFunctions.SetParam(version, array, 76, m_bIsLibraryTask);
			GlobalFunctions.SetParam(version, array, 77, m_bIsUniqueStorageTask);
			GlobalFunctions.SetParam(version, array, 78, m_bHasSign);
			GlobalFunctions.SetParam(version, array, 79, m_bOfflineFail);
			GlobalFunctions.SetParam(version, array, 80, m_bItemNotTakeOff);
			GlobalFunctions.SetParam(version, array, 81, m_bAbsTime);
			if (version >= 180)
			{
				GlobalFunctions.SetParam(version, array, 82, m_bMultiNpcTalk);
			}
			GlobalFunctions.SetParam(version, array, 83, m_bChooseOne);
			GlobalFunctions.SetParam(version, array, 84, m_bRandOne);
			GlobalFunctions.SetParam(version, array, 85, m_bExeChildInOrder);
			GlobalFunctions.SetParam(version, array, 86, m_bParentAlsoFail);
			GlobalFunctions.SetParam(version, array, 87, m_bParentAlsoSucc);
			GlobalFunctions.SetParam(version, array, 88, m_bCanGiveUp);
			GlobalFunctions.SetParam(version, array, 89, m_bCanRedo);
			GlobalFunctions.SetParam(version, array, 90, m_bCanRedoAfterFailure);
			GlobalFunctions.SetParam(version, array, 91, m_bClearAsGiveUp);
			GlobalFunctions.SetParam(version, array, 92, m_bNeedRecord);
			GlobalFunctions.SetParam(version, array, 93, m_bFailAsPlayerDie);
			GlobalFunctions.SetParam(version, array, 94, m_bDelvInZone);
			GlobalFunctions.SetParam(version, array, 95, m_bEnterRegionFail);
			GlobalFunctions.SetParam(version, array, 96, m_bLeaveRegionFail);
			GlobalFunctions.SetParam(version, array, 97, m_bLeaveForceFail);
			GlobalFunctions.SetParam(version, array, 98, m_bTransTo);
			GlobalFunctions.SetParam(version, array, 99, m_bTrigCtrl);
			GlobalFunctions.SetParam(version, array, 100, m_bAutoDeliver);
			GlobalFunctions.SetParam(version, array, 102, m_bDisplayInExclusiveUI);
			GlobalFunctions.SetParam(version, array, 103, m_bReadyToNotifyServer);
			GlobalFunctions.SetParam(version, array, 104, m_bUsedInTokenShop);
			GlobalFunctions.SetParam(version, array, 105, m_bDeathTrig);
			GlobalFunctions.SetParam(version, array, 106, m_bClearAcquired);
			GlobalFunctions.SetParam(version, array, 107, m_bShowPrompt);
			GlobalFunctions.SetParam(version, array, 108, m_bKeyTask);
			GlobalFunctions.SetParam(version, array, 109, m_bSkillTask);
			GlobalFunctions.SetParam(version, array, 110, m_bCanSeekOut);
			GlobalFunctions.SetParam(version, array, 111, m_bShowDirection);
			GlobalFunctions.SetParam(version, array, 112, m_bMarriage);
			GlobalFunctions.SetParam(version, array, 113, m_bSwitchSceneFail);
			GlobalFunctions.SetParam(version, array, 114, m_bHidden);
			GlobalFunctions.SetParam(version, array, 115, m_bDeliverySkill);
			GlobalFunctions.SetParam(version, array, 116, m_bShowGfxFinished);
			GlobalFunctions.SetParam(version, array, 117, m_bChangePQRanking);
			GlobalFunctions.SetParam(version, array, 118, m_bCompareItemAndInventory);
			GlobalFunctions.SetParam(version, array, 119, m_bTowerTask);
			GlobalFunctions.SetParam(version, array, 120, m_bHomeTask);
			GlobalFunctions.SetParam(version, array, 121, m_bDeliverInHostHome);
			GlobalFunctions.SetParam(version, array, 122, m_bFinishInHostHome);
			GlobalFunctions.SetParam(version, array, 123, m_bPQTask);
			GlobalFunctions.SetParam(version, array, 124, m_bPQSubTask);
			GlobalFunctions.SetParam(version, array, 125, m_bClearContrib);
			GlobalFunctions.SetParam(version, array, 126, m_bShowByNeedRecordTasksNum);
			GlobalFunctions.SetParam(version, array, 127, m_bShowByFactionContrib);
			GlobalFunctions.SetParam(version, array, 128, m_bAccountTaskLimit);
			GlobalFunctions.SetParam(version, array, 129, m_bRoleTaskLimit);
			GlobalFunctions.SetParam(version, array, 130, m_bLeaveFactionFail);
			GlobalFunctions.SetParam(version, array, 131, m_bNotIncCntWhenFailed);
			GlobalFunctions.SetParam(version, array, 132, m_bNotClearItemWhenFailed);
			GlobalFunctions.SetParam(version, array, 133, m_bDisplayInTitleTaskUI);
			GlobalFunctions.SetParam(version, array, 134, m_bCanAwardOnCarrier);
			if (version >= 137)
			{
				GlobalFunctions.SetParam(version, array, 135, m_bPremReachArenaWinCount);
				GlobalFunctions.SetParam(version, array, 136, m_bShowByReachArenaWinCount);
			}
			if (version >= 140)
			{
				GlobalFunctions.SetParam(version, array, 137, m_bWriteSpecialLog);
			}
			if (version >= 146)
			{
				GlobalFunctions.SetParam(version, array, 138, m_bShowByFactionScore);
				GlobalFunctions.SetParam(version, array, 139, m_bShowByFactionMoney);
				GlobalFunctions.SetParam(version, array, 140, m_bShowByFactionPersonScore);
				GlobalFunctions.SetParam(version, array, 141, m_bCheckFactionMember);
				GlobalFunctions.SetParam(version, array, 142, m_bPremFaction);
				GlobalFunctions.SetParam(version, array, 143, m_bSpecialLogic);
			}
			if (version >= 153)
			{
				GlobalFunctions.SetParam(version, array, 144, m_bBecomeMentor);
				GlobalFunctions.SetParam(version, array, 145, m_bShowMentorMorality);
				GlobalFunctions.SetParam(version, array, 146, m_bShowMentorStudentValue);
				GlobalFunctions.SetParam(version, array, 147, m_bDiscardedTask);
				GlobalFunctions.SetParam(version, array, 148, m_bNoCheckTitleGot);
			}
			if (version >= 156)
			{
				GlobalFunctions.SetParam(version, array, 149, m_bShowCoupleIntimacy);
			}
			if (version >= 158)
			{
				GlobalFunctions.SetParam(version, array, 150, m_bShowDeposit2);
			}
			if (version >= 194)
			{
				GlobalFunctions.SetParam(version, array, 151, m_bCrossServer);
			}
			if (version >= 163)
			{
				GlobalFunctions.SetParam(version, array, 152, m_bRecordFnshCnt);
			}
			if (version >= 198)
			{
				GlobalFunctions.SetParam(version, array, 153, m_bRecordReset);
			}
			if (version >= 167)
			{
				GlobalFunctions.SetParam(version, array, 154, m_bShowCamp);
				GlobalFunctions.SetParam(version, array, 155, m_bShowCampPower);
				GlobalFunctions.SetParam(version, array, 156, m_bReturnCampPower);
				GlobalFunctions.SetParam(version, array, 157, m_bTeamHaveRecaller);
				GlobalFunctions.SetParam(version, array, 158, m_bBindedRecaller);
				GlobalFunctions.SetParam(version, array, 159, m_bShowNeedFriendPoint);
			}
			if (version >= 175)
			{
				GlobalFunctions.SetParam(version, array, 160, m_bHistoryVarTask);
				GlobalFunctions.SetParam(version, array, 161, m_bRankPre);
				GlobalFunctions.SetParam(version, array, 162, m_bDeliverByUI);
			}
			if (version >= 177)
			{
				GlobalFunctions.SetParam(version, array, 163, m_bWarTaskAward);
			}
			if (version >= 180)
			{
				GlobalFunctions.SetParam(version, array, 164, m_bHideOtherPlayer);
			}
			if (version >= 187)
			{
				GlobalFunctions.SetParam(version, array, 165, m_bRecordDeliverTime);
			}
			if (version >= 194)
			{
				GlobalFunctions.SetParam(version, array, 166, m_bShowMethod);
			}
			if (version >= 198)
			{
				GlobalFunctions.SetParam(version, array, 167, m_bPremCheckPanguLevel);
				GlobalFunctions.SetParam(version, array, 168, m_bShowAchievementSeriesId);
				GlobalFunctions.SetParam(version, array, 169, m_bVaguePromptingMode);
			}
			if (version >= 215)
			{
				GlobalFunctions.SetParam(version, array, 170, m_bCheckPanguEquip);
				GlobalFunctions.SetParam(version, array, 171, m_bShowPanguEquipPremise);
				GlobalFunctions.SetParam(version, array, 172, m_bShowExploreIcon);
			}
			if (version >= 234)
			{
				GlobalFunctions.SetParam(version, array, 173, m_bShowByExpNotFull);
			}
			if (version >= 218)
			{
				GlobalFunctions.SetParam(version, array, 174, m_bCheckInventorySize);
				GlobalFunctions.SetParam(version, array, 175, m_bCheckStorageSize);
				GlobalFunctions.SetParam(version, array, 176, m_bShowPackSizePremise);
			}
			if (version >= 234)
			{
				GlobalFunctions.SetParam(version, array, 177, m_bShowByRealmExpNotFull);
				GlobalFunctions.SetParam(version, array, 178, m_bAllowBatchAward);
			}
			if (version >= 223)
			{
				GlobalFunctions.SetParam(version, array, 179, m_bCheckExp);
				GlobalFunctions.SetParam(version, array, 180, m_bCheckRealmExp);
				GlobalFunctions.SetParam(version, array, 181, m_bShowPropertyPremis);
				GlobalFunctions.SetParam(version, array, 182, m_bCheckLieMoLevel);
				GlobalFunctions.SetParam(version, array, 183, m_bCheckYuMoLevel);
			}
			if (version >= 229)
			{
				GlobalFunctions.SetParam(version, array, 184, m_bShowDailyActivityPremise);
			}
			if (version >= 236)
			{
				GlobalFunctions.SetParam(version, array, 185, m_bFailIconStateID);
			}
			bw.Write(array);
		}
	}

	private void logic_write_task_data_struct_45(int version, BinaryWriter bw)
	{
		if (version == 139)
		{
			bw.Write(m_bWriteSpecialLog);
		}
		if (version >= 146)
		{
			bw.Write(x_SpecialParametersCount);
			if (version < 176)
			{
				bw.Write(SpecialParametersPointer);
			}
		}
		if (m_bHasSign)
		{
			GlobalFunctions.WriteNameChars(bw, m_pszSignature);
		}
	}

	private void logic_write_task_data_struct_46(int version, BinaryWriter bw)
	{
		for (int i = 0; i < m_ulTimetable; i++)
		{
			task_tm.Write(version, bw, m_tmStart[i]);
			task_tm.Write(version, bw, m_tmEnd[i]);
		}
	}

	private void logic_write_task_data_struct_47(int version, BinaryWriter bw)
	{
		if (version >= 59)
		{
			if (version >= 233)
			{
				for (int i = 0; i < m_ulChangeKeyCnt; i++)
				{
					CHANGE_KEY.Write(version, bw, m_pChangeKey[i]);
				}
			}
			else
			{
				for (int j = 0; j < m_ulChangeKeyCnt; j++)
				{
					bw.Write(m_plChangeKey[j]);
					bw.Write(m_plChangeKeyValue[j]);
					if (version >= 215)
					{
						bw.Write(m_plChangeKeyValue2[j]);
					}
					bw.Write(m_pbChangeType[j]);
				}
			}
		}
		if (version >= 178)
		{
			if (version >= 233)
			{
				for (int k = 0; k < m_ulChangePersonKeyCnt; k++)
				{
					CHANGE_KEY.Write(version, bw, m_pPersonChangeKey[k]);
				}
			}
			else
			{
				for (int l = 0; l < m_ulChangePersonKeyCnt; l++)
				{
					bw.Write(m_plPersonChangeKey[l]);
					bw.Write(m_plPersonChangeKeyValue[l]);
					if (version >= 215)
					{
						bw.Write(m_plPersonChangeKeyValue2[l]);
					}
					bw.Write(m_pbPersonChangeType[l]);
				}
			}
		}
		if (version < 185)
		{
			return;
		}
		if (version >= 233)
		{
			for (int m = 0; m < m_ulChangeHistoryKeyCnt; m++)
			{
				CHANGE_KEY.Write(version, bw, m_pHistoryChangeKey[m]);
			}
			return;
		}
		for (int n = 0; n < m_ulChangeHistoryKeyCnt; n++)
		{
			bw.Write(m_plHistoryChangeKey[n]);
			bw.Write(m_plHistoryChangeKeyValue[n]);
			if (version >= 215)
			{
				bw.Write(m_plHistoryChangeKeyValue2[n]);
			}
			bw.Write(m_pbHistoryChangeType[n]);
		}
	}

	private void logic_write_task_data_struct_48(int version, BinaryWriter bw)
	{
		if (version >= 75)
		{
			for (int i = 0; i < m_ulPQExpCnt; i++)
			{
				GlobalFunctions.WriteChars(bw, m_pszPQExp[i]);
				for (int j = 0; j < m_pPQExpArr[i].Length; j++)
				{
					TASK_EXPRESSION.Write(version, bw, m_pPQExpArr[i][j]);
				}
			}
			for (int k = 0; k < m_ulMonsterContribCnt; k++)
			{
				MONSTERS_CONTRIB.Write(version, bw, m_MonstersContrib[k]);
			}
		}
		if (version >= 182 && m_ulPropSummonedMonsters > 0)
		{
			AWARD_MONSTERS_SUMMONED.Write3(version, bw, PropMonsterSummoned);
		}
	}

	private void logic_write_task_data_struct_49(int version, BinaryWriter bw)
	{
		if (version >= 80)
		{
			int maxTaskRegion = GlobalFunctions.GetMaxTaskRegion(version);
			for (int i = 0; i < m_ulDelvRegionCnt && i < maxTaskRegion; i++)
			{
				Task_Region.Write(version, bw, m_pDelvRegion[i]);
			}
			int maxTaskRegion2 = GlobalFunctions.GetMaxTaskRegion(version);
			for (int j = 0; j < m_ulEnterRegionCnt && j < maxTaskRegion2; j++)
			{
				Task_Region.Write(version, bw, m_pEnterRegion[j]);
			}
			int maxTaskRegion3 = GlobalFunctions.GetMaxTaskRegion(version);
			for (int k = 0; k < m_ulLeaveRegionCnt && k < maxTaskRegion3; k++)
			{
				Task_Region.Write(version, bw, m_pLeaveRegion[k]);
			}
		}
		if (version >= 215)
		{
			for (int l = 0; l < m_ulVaguePromptNumbers; l++)
			{
				VAGUE_PROMPT_INFO.Write(version, bw, m_pVaguePromptInfo[l]);
			}
		}
	}

	private void logic_write_task_data_struct_50(int version, BinaryWriter bw)
	{
		for (int i = 0; i < m_ulPremItems; i++)
		{
			ITEM_WANTED.Write(version, bw, m_PremItems[i]);
		}
		for (int j = 0; j < m_ulGivenItems; j++)
		{
			ITEM_WANTED.Write(version, bw, m_GivenItems[j]);
		}
		for (int k = 0; k < m_ulTeamMemsWanted; k++)
		{
			TEAM_MEM_WANTED.Write(version, bw, m_TeamMemsWanted[k]);
		}
		if (version >= 109)
		{
			for (int l = 0; l < m_iPremTitleNumTotal; l++)
			{
				bw.Write(m_PremTitles[l]);
			}
		}
	}

	private void logic_write_task_data_struct_51(int version, BinaryWriter bw)
	{
		if (version >= 195)
		{
			for (int i = 0; i < GlobalFunctions.GetMaxMonsterUnwanted(version, m_ulMonsterUnwanted); i++)
			{
				MONSTER_WANTED.Write(version, bw, m_MonsterUnwanted[i]);
			}
		}
		int maxMonsterWanted = GlobalFunctions.GetMaxMonsterWanted(version);
		for (int j = 0; j < m_ulMonsterWanted && j < maxMonsterWanted; j++)
		{
			MONSTER_WANTED.Write(version, bw, m_MonsterWanted[j]);
		}
		if (version >= 103)
		{
			int maxPlayerWanted = GlobalFunctions.GetMaxPlayerWanted(version);
			for (int k = 0; k < m_ulPlayerWanted && k < maxPlayerWanted; k++)
			{
				PLAYER_WANTED.Write(version, bw, m_PlayerWanted[k]);
			}
		}
		for (int l = 0; l < m_ulItemsWanted; l++)
		{
			ITEM_WANTED.Write(version, bw, m_ItemsWanted[l]);
		}
	}

	private void logic_write_task_data_struct_52(int version, BinaryWriter bw)
	{
		if (version >= 215)
		{
			for (int i = 0; i < m_ulSubmitItemWantedNum; i++)
			{
				ITEM_WANTED.Write(version, bw, m_pSubmitItemWanted[i]);
			}
		}
		if (version >= 223)
		{
			for (int j = 0; j < m_uSpecialMethodNpcServicesCount; j++)
			{
				TSMNPCServices.Write(version, bw, m_pTSMNPCServices[j]);
			}
			for (int k = 0; k < m_uSpecialMethodTargetTaskCount; k++)
			{
				TSMTargetTask.Write(version, bw, m_pTSMTargetTask[k]);
			}
		}
	}

	private void logic_write_task_data_struct_53(int version, BinaryWriter bw)
	{
		if (version >= 63)
		{
			for (int i = 0; i < m_ulExpCnt; i++)
			{
				GlobalFunctions.WriteChars(bw, m_pszExp[i]);
				for (int j = 0; j < m_pExpArr[i].Length; j++)
				{
					TASK_EXPRESSION.Write(version, bw, m_pExpArr[i][j]);
				}
			}
			for (int k = 0; k < m_ulTaskCharCnt; k++)
			{
				GlobalFunctions.WriteNameChars(bw, m_pTaskChar[k]);
			}
		}
		if (version >= 178)
		{
			for (int l = 0; l < m_ulPersonExpCnt; l++)
			{
				GlobalFunctions.WriteChars(bw, PersonExp[l]);
				for (int m = 0; m < PersonExpArr[l].Length; m++)
				{
					TASK_EXPRESSION.Write(version, bw, PersonExpArr[l][m]);
				}
			}
			for (int n = 0; n < m_ulPersonTaskCharCnt; n++)
			{
				GlobalFunctions.WriteNameChars(bw, PersonTaskChar[n]);
			}
		}
		if (version < 185)
		{
			return;
		}
		for (int num = 0; num < m_ulHistoryExpCnt; num++)
		{
			GlobalFunctions.WriteChars(bw, HistoryExp[num]);
			for (int num2 = 0; num2 < HistoryExpArr[num].Length; num2++)
			{
				TASK_EXPRESSION.Write(version, bw, HistoryExpArr[num][num2]);
			}
		}
		for (int num3 = 0; num3 < m_ulHistoryTaskCharCnt; num3++)
		{
			GlobalFunctions.WriteNameChars(bw, HistoryTaskChar[num3]);
		}
	}

	private void logic_write_task_data_struct_54(int version, BinaryWriter bw)
	{
		if (version >= 80)
		{
			int maxTaskRegion = GlobalFunctions.GetMaxTaskRegion(version);
			for (int i = 0; i < m_ulReachSiteCnt && i < maxTaskRegion; i++)
			{
				Task_Region.Write(version, bw, m_pReachSite[i]);
			}
			int maxTaskRegion2 = GlobalFunctions.GetMaxTaskRegion(version);
			for (int j = 0; j < m_ulLeaveSiteCnt && j < maxTaskRegion2; j++)
			{
				Task_Region.Write(version, bw, m_pLeaveSite[j]);
			}
		}
	}

	private void logic_write_task_data_struct_55(int version, BinaryWriter bw)
	{
		if (version >= 227)
		{
			for (int i = 0; i < m_ulChangeSceneRemoveItemRegionNum; i++)
			{
				ITEM_WANTED.Write(version, bw, m_pChangeSceneRemoveItemRegionNum[i]);
			}
			for (int j = 0; j < m_ulChangeSceneRemoveNum; j++)
			{
				Task_Region.Write(version, bw, m_pChangeSceneRemoveNum[j]);
			}
		}
	}

	private void logic_write_task_data_struct_56(int version, BinaryWriter bw)
	{
		if (version >= 126)
		{
			for (int i = 0; i < m_ulHomeItemsWanted; i++)
			{
				HOME_ITEM_WANTED.Write(version, bw, m_HomeItemsWanted[i]);
			}
		}
	}

	private void logic_write_task_data_struct_57(int version, BinaryWriter bw)
	{
		if (version >= 140)
		{
			for (int i = 0; i < m_usTaskEventMonsterCount; i++)
			{
				TaskEventData.Write(version, bw, TaskEventMonsterData[i]);
			}
			for (int j = 0; j < m_usTaskEventMineCount; j++)
			{
				TaskEventData.Write(version, bw, TaskEventMineData[j]);
			}
			for (int k = 0; k < m_usTaskEventTaskCount; k++)
			{
				TaskEventData.Write(version, bw, TaskEventTaskData[k]);
			}
		}
	}

	private void logic_write_task_data_struct_58(int version, BinaryWriter bw)
	{
		AWARD_DATA.Write(version, bw, m_Award_S);
		AWARD_DATA.Write(version, bw, m_Award_F);
		AWARD_RATIO_SCALE.Write(version, bw, m_AwByRatio_S);
		AWARD_RATIO_SCALE.Write(version, bw, m_AwByRatio_F);
		AWARD_ITEMS_SCALE.Write(version, bw, m_AwByItems_S);
		AWARD_ITEMS_SCALE.Write(version, bw, m_AwByItems_F);
		if (version >= 140)
		{
			AWARD_RATIO_SCALE.Write(version, bw, AwByTaskEventRatio_S);
			AWARD_RATIO_SCALE.Write(version, bw, AwByTaskEventRatio_F);
		}
		if (version >= 146)
		{
			AWARD_CARRIER_HP_SCALE.Write(version, bw, AwByCarrierHp_S);
			AWARD_CARRIER_HP_SCALE.Write(version, bw, AwByCarrierHp_F);
		}
		if (version >= 161)
		{
			AWARD_VAR_SCALE.Write(version, bw, AwByVar_S);
			AWARD_VAR_SCALE.Write(version, bw, AwByVar_F);
		}
		if (version >= 146)
		{
			SPECIAL_PARAMETERS.Write(version, bw, x_SpecialParametersCount, SpecialParameters, m_ID);
		}
	}
}
