using System.IO;

namespace tasks;

public class AWARD_DATA
{
	// Limite nativo confirmado em TaskInterface.h da source 1.5.3.
	private const int MaxSafeExpressionGroups = 32;

	private static void ValidateExpressionGroupCount(int count, BinaryReader reader)
	{
		if (count < 0 || count > MaxSafeExpressionGroups)
		{
			throw new InvalidDataException("m_ulExpCnt inválido na premiação do tasks.data: " + count + ".");
		}

		const long bytesPerGroup = (64L * 2L) + (64L * 8L);
		long remaining = reader.BaseStream.Length - reader.BaseStream.Position;
		if ((long)count * bytesPerGroup > remaining)
		{
			throw new InvalidDataException("Expressões da premiação ultrapassam o limite do registro do tasks.data.");
		}
	}

	public AWARD_ITEMS_CAND[] m_CandItems { get; set; } = new AWARD_ITEMS_CAND[0];

	public AWARD_MONSTERS_SUMMONED m_SummonedMonsters { get; set; } = new AWARD_MONSTERS_SUMMONED();

	public AWARD_PQ_RANKING m_PQRankingAward { get; set; } = new AWARD_PQ_RANKING();

	public FACTION_TARGET_DATA[] AwardFactionTargetData { get; set; } = new FACTION_TARGET_DATA[0];

	public RANDOM_DIALOG_GROUP_DATA AwardRandomDialogGroupData { get; set; } = new RANDOM_DIALOG_GROUP_DATA();

	public SUBMIT_RANK_INFO submit_rank { get; set; } = new SUBMIT_RANK_INFO();

	public TASK_EXPRESSION[][] m_pExpArr { get; set; } = new TASK_EXPRESSION[0][];

	public TITLE_AWARD[] m_pTitleAward { get; set; } = new TITLE_AWARD[0];

	public ZONE_VERT m_TransPt { get; set; } = new ZONE_VERT();

	public bool m_bAwardDeath { get; set; }

	public bool m_bAwardDeathWithLoss { get; set; }

	public bool m_bAwardSkill { get; set; }

	public bool m_bCreateHome { get; set; }

	public bool m_bDivorce { get; set; }

	public bool m_bExpandRealmLevelMax { get; set; }

	public bool m_bLeaveCarrier { get; set; }

	public bool m_bMulti { get; set; }

	public bool m_bSendMsg { get; set; }

	public bool m_bSubmitRankScore { get; set; }

	public bool m_bTrigCtrl { get; set; }

	public bool m_bUseLevCo { get; set; }

	public byte[] NewChangeType { get; set; } = new byte[0];

	public byte[] PersonChangeType { get; set; } = new byte[0];

	public byte[] m_pbChangeType { get; set; } = new byte[0];

	public byte[] m_pbHistoryChangeType { get; set; } = new byte[0];

	public char[][] m_pszExp { get; set; } = new char[0][];

	public int NewTaskSpace { get; set; }

	public int m_faction_money { get; set; }

	public int m_faction_person_score { get; set; }

	public int m_iAwardSkillID { get; set; }

	public int m_iAwardSkillLevel { get; set; }

	public int m_iCampScore { get; set; }

	public int m_iCoupleIntimacy { get; set; }

	public int m_iCrossServerMoney { get; set; }

	public int m_iFactionAwardConfig { get; set; }

	public int m_iFactionContrib { get; set; }

	public int m_iFactionExpContrib { get; set; }

	public int m_iForceActivity { get; set; }

	public int m_iForceContribution { get; set; }

	public int m_iForceReputation { get; set; }

	public int m_iForceSetRepu { get; set; }

	public int m_iInviterAwardItem { get; set; }

	public int m_iInviterAwardNum { get; set; }

	public int m_iLeaderShip { get; set; }

	public int m_iMentorStudentValue { get; set; }

	public int m_iNewPlayerEvent { get; set; }

	public int m_iOpenSystem { get; set; }

	public int m_iPerceptionVal { get; set; }

	public int m_iRewardFriendPoint { get; set; }

	public int m_iSoloTowerChallengeScore { get; set; }

	public int m_iTaskLimit { get; set; }

	public int m_iWorldContribution { get; set; }

	public int m_lInventorySize { get; set; }

	public int m_lMonsCtrl { get; set; }

	public int m_lNum { get; set; }

	public int m_lReputation { get; set; }

	public int m_nMsgChannel { get; set; }

	public int m_nNumType { get; set; }

	public int m_uiGroupNum { get; set; }

	public int m_uiNumPerGroup { get; set; }

	public int m_ulCandItems { get; set; }

	public int m_ulCarrierChangeCnt { get; set; }

	public int m_ulChangeKeyCnt { get; set; }

	public int m_ulContrib { get; set; }

	public int m_ulCrossServerWldId { get; set; }

	public int m_ulDisplayKeyCnt { get; set; }

	public int m_ulDividend { get; set; }

	public int m_ulExp { get; set; }

	public int m_ulExpCnt { get; set; }

	public int m_ulFuryULimit { get; set; }

	public int m_ulGoldNum { get; set; }

	public int m_ulHistoryChangeCnt { get; set; }

	public int m_ulLowestcontrib { get; set; }

	public int m_ulNewPeriod { get; set; }

	public int m_ulNewRelayStation { get; set; }

	public int m_ulNewTask { get; set; }

	public int m_ulPQRankingAwardCnt { get; set; }

	public int m_ulPersonChangeKeyCnt { get; set; }

	public int m_ulPetInventorySize { get; set; }

	public int m_ulRandContrib { get; set; }

	public int m_ulRealmExp { get; set; }

	public int m_ulRedBookExp { get; set; }

	public int m_ulSP { get; set; }

	public int m_ulSpecifyContrib { get; set; }

	public int m_ulSpecifyContribSubTaskID { get; set; }

	public int m_ulSpecifyContribTaskID { get; set; }

	public int m_ulStorehouseSize2 { get; set; }

	public int m_ulStorehouseSize3 { get; set; }

	public int m_ulStorehouseSize4 { get; set; }

	public int m_ulStorehouseSize { get; set; }

	public int m_ulSummonedMonsters { get; set; }

	public int m_ulTaskCharCnt { get; set; }

	public int m_ulTitleNum { get; set; }

	public int m_ulTransWldId { get; set; }

	public int m_usFactionTargetCount { get; set; }

	public int[] NewChangeKey { get; set; } = new int[0];

	public int[] NewChangeKeyValue2 { get; set; } = new int[0];

	public int[] NewChangeKeyValue { get; set; } = new int[0];

	public int[] PersonChangeKey { get; set; } = new int[0];

	public int[] PersonChangeKeyValue2 { get; set; } = new int[0];

	public int[] PersonChangeKeyValue { get; set; } = new int[0];

	public int[] m_iHomeResource { get; set; } = new int[5];

	public int[] m_plChangeKey { get; set; } = new int[0];

	public int[] m_plChangeKeyValue2 { get; set; } = new int[0];

	public int[] m_plChangeKeyValue { get; set; } = new int[0];

	public int[] m_plDisplayKey { get; set; } = new int[0];

	public int[] m_plHistoryChangeKey { get; set; } = new int[0];

	public int[] m_plHistoryChangeKeyValue2 { get; set; } = new int[0];

	public int[] m_plHistoryChangeKeyValue { get; set; } = new int[0];

	public short[][] m_pTaskChar { get; set; } = new short[0][];

	public uint m_ulPanguExp { get; set; }

	public bool m_iAwardRedBookKey { get; set; }

	public byte m_bRepairShentongSearchBug { get; set; }

	public int m_iAwardRedBookKeyCount { get; set; }

	public int m_iAwardCameraMovementID { get; set; }

	public int m_iAwardRedBookKeyType { get; set; }

	public uint m_ulPanguExpYear { get; set; }

	public int m_CandItemsPointer { get; set; }

	public int m_MonstersPointer { get; set; }

	public int m_RankingAwardPointer { get; set; }

	public int m_ulChangeKeyPointer { get; set; }

	public int m_plChangeKeyValuePointer { get; set; }

	public int m_pbChangeTypePointer { get; set; }

	public int m_plHistoryChangeKeyPointer { get; set; }

	public int m_plHistoryChangeKeyValuePointer { get; set; }

	public int m_pbHistoryChangeTypePointer { get; set; }

	public int m_ulDisplayKeyCntPointer { get; set; }

	public int m_pszExpPointer { get; set; }

	public int m_pExpArrPointer { get; set; }

	public int m_pTaskCharPointer { get; set; }

	public int m_pTitleAwardPointer { get; set; }

	public int AwardFactionTargetDataPointer { get; set; }

	public static AWARD_DATA Clone(AWARD_DATA award)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		Write(9999, binaryWriter, award);
		binaryReader.BaseStream.Position = 0L;
		AWARD_DATA aWARD_DATA = new AWARD_DATA();
		Read(9999, binaryReader, aWARD_DATA);
		binaryWriter.Close();
		binaryReader.Close();
		memoryStream.Close();
		return aWARD_DATA;
	}

	internal static void Read(int version, BinaryReader br, AWARD_DATA A)
	{
		long start = br.BaseStream.Position;
		try
		{
			ReadBasicProperties(version, br, A);
			ReadStorageProperties(version, br, A);
			ReadControlProperties(version, br, A);
			ReadItemsAndMonsters(version, br, A);
			ReadSkillAndContributions(version, br, A);
			ReadChangeKeys(version, br, A);
			ReadDisplayAndExpressions(version, br, A);
			ReadForceAndTitles(version, br, A);
			ReadHomeAndFaction(version, br, A);
			ReadAdvancedFeatures(version, br, A);
			ReadArrayData(version, br, A);
		}
		catch (System.Exception ex)
		{
			throw new InvalidDataException(string.Format(
				"AWARD_DATA v{0}, in\u00edcio {1}, posi\u00e7\u00e3o {2}: {3}",
				version, start, br.BaseStream.Position, ex.Message), ex);
		}
	}

	private static void ReadBasicProperties(int version, BinaryReader br, AWARD_DATA A)
	{
		A.m_ulGoldNum = br.ReadInt32();
		A.m_ulExp = br.ReadInt32();
		if (version >= 113)
		{
			A.m_ulRealmExp = br.ReadInt32();
			if (version >= 198)
			{
				A.m_ulPanguExp = br.ReadUInt32();
			}
			if (version >= 225)
			{
				A.m_ulPanguExpYear = br.ReadUInt32();
			}
			A.m_bExpandRealmLevelMax = br.ReadBoolean();
		}
		if (version >= 153)
		{
			A.NewTaskSpace = br.ReadInt32();
		}
		A.m_ulNewTask = br.ReadInt32();
		A.m_ulSP = br.ReadInt32();
		A.m_lReputation = br.ReadInt32();
		A.m_ulNewPeriod = br.ReadInt32();
		A.m_ulNewRelayStation = br.ReadInt32();
	}

	private static void ReadStorageProperties(int version, BinaryReader br, AWARD_DATA A)
	{
		A.m_ulStorehouseSize = br.ReadInt32();
		if (version >= 57)
		{
			A.m_ulStorehouseSize2 = br.ReadInt32();
			A.m_ulStorehouseSize3 = br.ReadInt32();
		}
		if (version >= 75)
		{
			A.m_ulStorehouseSize4 = br.ReadInt32();
		}
		if (version >= 52)
		{
			A.m_lInventorySize = br.ReadInt32();
			A.m_ulPetInventorySize = br.ReadInt32();
		}
	}

	private static void ReadControlProperties(int version, BinaryReader br, AWARD_DATA A)
	{
		A.m_ulFuryULimit = br.ReadInt32();
		A.m_ulTransWldId = br.ReadInt32();
		if (version >= 161)
		{
			A.m_ulCrossServerWldId = br.ReadInt32();
		}
		ZONE_VERT.Read(version, br, A.m_TransPt);
		if (version >= 52)
		{
			A.m_lMonsCtrl = br.ReadInt32();
			A.m_bTrigCtrl = br.ReadBoolean();
		}
		if (version >= 54)
		{
			A.m_bUseLevCo = br.ReadBoolean();
		}
		if (version >= 55)
		{
			A.m_bDivorce = br.ReadBoolean();
		}
		if (version >= 56)
		{
			A.m_bSendMsg = br.ReadBoolean();
			A.m_nMsgChannel = br.ReadInt32();
		}
	}

	private static void ReadItemsAndMonsters(int version, BinaryReader br, AWARD_DATA A)
	{
		A.m_ulCandItems = br.ReadInt32();
		if (version < 176)
		{
			A.m_CandItemsPointer = br.ReadInt32();
		}
		if (version >= 64)
		{
			A.m_ulSummonedMonsters = br.ReadInt32();
			if (version < 176)
			{
				A.m_MonstersPointer = br.ReadInt32();
			}
		}
		if (version >= 69)
		{
			A.m_bAwardDeath = br.ReadBoolean();
			A.m_bAwardDeathWithLoss = br.ReadBoolean();
		}
	}

	private static void ReadSkillAndContributions(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 75)
		{
			A.m_ulDividend = br.ReadInt32();
		}
		if (version >= 225)
		{
			A.m_bRepairShentongSearchBug = br.ReadByte();
		}
		if (version >= 78)
		{
			A.m_bAwardSkill = br.ReadBoolean();
			A.m_iAwardSkillID = br.ReadInt32();
			A.m_iAwardSkillLevel = br.ReadInt32();
		}
		if (version >= 124)
		{
			A.m_iSoloTowerChallengeScore = br.ReadInt32();
		}
		if (version >= 153)
		{
			A.m_iOpenSystem = br.ReadInt32();
		}
		if (version >= 75)
		{
			A.m_ulSpecifyContribTaskID = br.ReadInt32();
		}
		if (version >= 78)
		{
			A.m_ulSpecifyContribSubTaskID = br.ReadInt32();
		}
		if (version >= 75)
		{
			A.m_ulSpecifyContrib = br.ReadInt32();
			A.m_ulContrib = br.ReadInt32();
			A.m_ulRandContrib = br.ReadInt32();
			A.m_ulLowestcontrib = br.ReadInt32();
		}
		if (version >= 87)
		{
			A.m_iFactionContrib = br.ReadInt32();
		}
		if (version >= 89)
		{
			A.m_iFactionExpContrib = br.ReadInt32();
		}
	}

	private static void ReadChangeKeys(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 75)
		{
			A.m_ulPQRankingAwardCnt = br.ReadInt32();
			if (version < 176)
			{
				A.m_RankingAwardPointer = br.ReadInt32();
			}
		}
		if (version >= 59)
		{
			A.m_ulChangeKeyCnt = br.ReadInt32();
			if (version < 176)
			{
				A.m_ulChangeKeyPointer = br.ReadInt32();
				A.m_plChangeKeyValuePointer = br.ReadInt32();
				A.m_pbChangeTypePointer = br.ReadInt32();
			}
		}
		if (version >= 178)
		{
			A.m_ulPersonChangeKeyCnt = br.ReadInt32();
		}
		if (version >= 186)
		{
			A.m_ulCarrierChangeCnt = br.ReadInt32();
		}
		if (version >= 112)
		{
			A.m_ulHistoryChangeCnt = br.ReadInt32();
			if (version < 176)
			{
				A.m_plHistoryChangeKeyPointer = br.ReadInt32();
				A.m_plHistoryChangeKeyValuePointer = br.ReadInt32();
				A.m_pbHistoryChangeTypePointer = br.ReadInt32();
			}
		}
	}

	private static void ReadDisplayAndExpressions(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 59)
		{
			A.m_bMulti = br.ReadBoolean();
			A.m_nNumType = br.ReadInt32();
			A.m_lNum = br.ReadInt32();
			A.m_ulDisplayKeyCnt = br.ReadInt32();
			if (version < 176)
			{
				A.m_ulDisplayKeyCntPointer = br.ReadInt32();
			}
		}
		if (version >= 63)
		{
			A.m_ulExpCnt = br.ReadInt32();
			if (version < 176)
			{
				A.m_pszExpPointer = br.ReadInt32();
				A.m_pExpArrPointer = br.ReadInt32();
			}
			A.m_ulTaskCharCnt = br.ReadInt32();
			if (version < 176)
			{
				A.m_pTaskCharPointer = br.ReadInt32();
			}
		}
	}

	private static void ReadForceAndTitles(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 97)
		{
			A.m_iForceContribution = br.ReadInt32();
			A.m_iForceReputation = br.ReadInt32();
			A.m_iForceActivity = br.ReadInt32();
		}
		if (version >= 100)
		{
			A.m_iForceSetRepu = br.ReadInt32();
		}
		if (version >= 101)
		{
			A.m_iTaskLimit = br.ReadInt32();
		}
		if (version >= 109)
		{
			A.m_ulTitleNum = br.ReadInt32();
			if (version < 176)
			{
				A.m_pTitleAwardPointer = br.ReadInt32();
			}
		}
		if (version >= 115)
		{
			A.m_iLeaderShip = br.ReadInt32();
		}
		if (version >= 119)
		{
			A.m_iWorldContribution = br.ReadInt32();
		}
	}

	private static void ReadHomeAndFaction(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 126)
		{
			for (int i = 0; i < A.m_iHomeResource.Length; i++)
			{
				A.m_iHomeResource[i] = br.ReadInt32();
			}
			A.m_bCreateHome = br.ReadBoolean();
		}
		if (version >= 135)
		{
			A.m_bLeaveCarrier = br.ReadBoolean();
		}
		if (version >= 146)
		{
			A.m_faction_money = br.ReadInt32();
			A.m_faction_person_score = br.ReadInt32();
			A.m_usFactionTargetCount = br.ReadInt32();
			if (version < 176)
			{
				A.AwardFactionTargetDataPointer = br.ReadInt32();
			}
			A.m_bSubmitRankScore = br.ReadBoolean();
			SUBMIT_RANK_INFO.Read(version, br, A.submit_rank);
		}
		if (version >= 156)
		{
			A.m_iMentorStudentValue = br.ReadInt32();
			A.m_iCoupleIntimacy = br.ReadInt32();
		}
	}

	private static void ReadAdvancedFeatures(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 162)
		{
			A.m_ulRedBookExp = br.ReadInt32();
		}
		if (version >= 167)
		{
			A.m_iCampScore = br.ReadInt32();
			A.m_iCrossServerMoney = br.ReadInt32();
			A.m_iInviterAwardItem = br.ReadInt32();
			A.m_iRewardFriendPoint = br.ReadInt32();
		}
		if (version >= 175)
		{
			A.m_iInviterAwardNum = br.ReadInt32();
		}
		if (version >= 180)
		{
			A.m_iPerceptionVal = br.ReadInt32();
		}
		if (version >= 194)
		{
			A.m_uiGroupNum = br.ReadInt32();
			A.m_uiNumPerGroup = br.ReadInt32();
		}
		if (version >= 216)
		{
			A.m_iNewPlayerEvent = br.ReadInt32();
		}
		if (version >= 232)
		{
			A.m_iFactionAwardConfig = br.ReadInt32();
		}
		if (version >= 237)
		{
			A.m_iAwardRedBookKey = br.ReadBoolean();
			A.m_iAwardRedBookKeyType = br.ReadInt32();
			A.m_iAwardRedBookKeyCount = br.ReadInt32();
		}
		if (version >= 240)
		{
			A.m_iAwardCameraMovementID = br.ReadInt32();
		}
	}

	private static void ReadArrayData(int version, BinaryReader br, AWARD_DATA A)
	{
		ReadCandidateItems(version, br, A);
		ReadSummonedMonsters(version, br, A);
		ReadRankingAwards(version, br, A);
		ReadTitleAwards(version, br, A);
		ReadChangeKeyArrays(version, br, A);
		ReadDisplayKeys(version, br, A);
		ReadExpressionArrays(version, br, A);
		ReadTaskCharacters(version, br, A);
		ReadFactionTargetData(version, br, A);
		ReadRandomDialogGroupData(version, br, A);
	}

	private static void ReadCandidateItems(int version, BinaryReader br, AWARD_DATA A)
	{
		A.m_CandItems = new AWARD_ITEMS_CAND[A.m_ulCandItems];
		for (int i = 0; i < A.m_ulCandItems; i++)
		{
			A.m_CandItems[i] = new AWARD_ITEMS_CAND();
			AWARD_ITEMS_CAND.Read(version, br, A.m_CandItems[i]);
		}
	}

	private static void ReadSummonedMonsters(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 64 && A.m_ulSummonedMonsters > 0)
		{
			A.m_SummonedMonsters.m_ulMonsterNum = A.m_ulSummonedMonsters;
			AWARD_MONSTERS_SUMMONED.Read(version, br, A.m_SummonedMonsters);
		}
	}

	private static void ReadRankingAwards(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 75 && A.m_ulPQRankingAwardCnt > 0)
		{
			A.m_PQRankingAward.m_ulRankingAwardNum = A.m_ulPQRankingAwardCnt;
			AWARD_PQ_RANKING.Read(version, br, A.m_PQRankingAward);
		}
	}

	private static void ReadTitleAwards(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 109)
		{
			if (A.m_ulTitleNum < 0 || A.m_ulTitleNum > 4096)
			{
				throw new InvalidDataException(string.Format(
					"Quantidade de t\u00edtulos inv\u00e1lida ({0}) na posi\u00e7\u00e3o {1}. " +
					"cand={2}, monstros={3}, ranking={4}, chaves={5}, hist\u00f3rico={6}, " +
					"display={7}, express\u00f5es={8}, textos={9}, limite={10}.",
					A.m_ulTitleNum, br.BaseStream.Position, A.m_ulCandItems,
					A.m_ulSummonedMonsters, A.m_ulPQRankingAwardCnt,
					A.m_ulChangeKeyCnt, A.m_ulHistoryChangeCnt,
					A.m_ulDisplayKeyCnt, A.m_ulExpCnt, A.m_ulTaskCharCnt,
					A.m_iTaskLimit));
			}
			A.m_pTitleAward = new TITLE_AWARD[A.m_ulTitleNum];
			for (int i = 0; i < A.m_ulTitleNum; i++)
			{
				A.m_pTitleAward[i] = new TITLE_AWARD();
				TITLE_AWARD.Read(version, br, A.m_pTitleAward[i]);
			}
		}
	}

	private static void ReadChangeKeyArrays(int version, BinaryReader br, AWARD_DATA A)
	{
		ReadMainChangeKeys(version, br, A);
		ReadPersonChangeKeys(version, br, A);
		ReadNewChangeKeys(version, br, A);
		ReadHistoryChangeKeys(version, br, A);
	}

	private static void ReadMainChangeKeys(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version < 59)
		{
			return;
		}
		A.m_plChangeKey = new int[A.m_ulChangeKeyCnt];
		A.m_plChangeKeyValue = new int[A.m_ulChangeKeyCnt];
		if (version >= 215)
		{
			A.m_plChangeKeyValue2 = new int[A.m_ulChangeKeyCnt];
		}
		A.m_pbChangeType = new byte[A.m_ulChangeKeyCnt];
		for (int i = 0; i < A.m_ulChangeKeyCnt; i++)
		{
			A.m_plChangeKey[i] = br.ReadInt32();
			A.m_plChangeKeyValue[i] = br.ReadInt32();
			if (version >= 215)
			{
				A.m_plChangeKeyValue2[i] = br.ReadInt32();
			}
			A.m_pbChangeType[i] = br.ReadByte();
		}
	}

	private static void ReadPersonChangeKeys(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version < 178)
		{
			return;
		}
		A.PersonChangeKey = new int[A.m_ulPersonChangeKeyCnt];
		A.PersonChangeKeyValue = new int[A.m_ulPersonChangeKeyCnt];
		if (version >= 215)
		{
			A.PersonChangeKeyValue2 = new int[A.m_ulPersonChangeKeyCnt];
		}
		A.PersonChangeType = new byte[A.m_ulPersonChangeKeyCnt];
		for (int i = 0; i < A.m_ulPersonChangeKeyCnt; i++)
		{
			A.PersonChangeKey[i] = br.ReadInt32();
			A.PersonChangeKeyValue[i] = br.ReadInt32();
			if (version >= 215)
			{
				A.PersonChangeKeyValue2[i] = br.ReadInt32();
			}
			A.PersonChangeType[i] = br.ReadByte();
		}
	}

	private static void ReadNewChangeKeys(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version < 186)
		{
			return;
		}
		A.NewChangeKey = new int[A.m_ulCarrierChangeCnt];
		A.NewChangeKeyValue = new int[A.m_ulCarrierChangeCnt];
		if (version >= 215)
		{
			A.NewChangeKeyValue2 = new int[A.m_ulCarrierChangeCnt];
		}
		A.NewChangeType = new byte[A.m_ulCarrierChangeCnt];
		for (int i = 0; i < A.m_ulCarrierChangeCnt; i++)
		{
			A.NewChangeKey[i] = br.ReadInt32();
			A.NewChangeKeyValue[i] = br.ReadInt32();
			if (version >= 215)
			{
				A.NewChangeKeyValue2[i] = br.ReadInt32();
			}
			A.NewChangeType[i] = br.ReadByte();
		}
	}

	private static void ReadHistoryChangeKeys(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version < 112)
		{
			return;
		}
		A.m_plHistoryChangeKey = new int[A.m_ulHistoryChangeCnt];
		A.m_plHistoryChangeKeyValue = new int[A.m_ulHistoryChangeCnt];
		if (version >= 215)
		{
			A.m_plHistoryChangeKeyValue2 = new int[A.m_ulHistoryChangeCnt];
		}
		A.m_pbHistoryChangeType = new byte[A.m_ulHistoryChangeCnt];
		for (int i = 0; i < A.m_ulHistoryChangeCnt; i++)
		{
			A.m_plHistoryChangeKey[i] = br.ReadInt32();
			A.m_plHistoryChangeKeyValue[i] = br.ReadInt32();
			if (version >= 215)
			{
				A.m_plHistoryChangeKeyValue2[i] = br.ReadInt32();
			}
			A.m_pbHistoryChangeType[i] = br.ReadByte();
		}
	}

	private static void ReadDisplayKeys(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 59)
		{
			A.m_plDisplayKey = new int[A.m_ulDisplayKeyCnt];
			for (int i = 0; i < A.m_ulDisplayKeyCnt; i++)
			{
				A.m_plDisplayKey[i] = br.ReadInt32();
			}
		}
	}

	private static void ReadExpressionArrays(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version < 63)
		{
			return;
		}
		ValidateExpressionGroupCount(A.m_ulExpCnt, br);
		A.m_pszExp = new char[A.m_ulExpCnt][];
		A.m_pExpArr = new TASK_EXPRESSION[A.m_ulExpCnt][];
		for (int i = 0; i < A.m_ulExpCnt; i++)
		{
			A.m_pszExp[i] = GlobalFunctions.ReadChars(64, br);
			A.m_pExpArr[i] = new TASK_EXPRESSION[64];
			for (int j = 0; j < A.m_pExpArr[i].Length; j++)
			{
				A.m_pExpArr[i][j] = new TASK_EXPRESSION();
				TASK_EXPRESSION.Read(version, br, A.m_pExpArr[i][j]);
			}
		}
	}

	private static void ReadTaskCharacters(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 63)
		{
			A.m_pTaskChar = new short[A.m_ulTaskCharCnt][];
			for (int i = 0; i < A.m_ulTaskCharCnt; i++)
			{
				A.m_pTaskChar[i] = GlobalFunctions.ReadNameChars(64, br);
			}
		}
	}

	private static void ReadFactionTargetData(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 146)
		{
			A.AwardFactionTargetData = new FACTION_TARGET_DATA[A.m_usFactionTargetCount];
			for (int i = 0; i < A.m_usFactionTargetCount; i++)
			{
				A.AwardFactionTargetData[i] = new FACTION_TARGET_DATA();
				FACTION_TARGET_DATA.Read(version, br, A.AwardFactionTargetData[i]);
			}
		}
	}

	private static void ReadRandomDialogGroupData(int version, BinaryReader br, AWARD_DATA A)
	{
		if (version >= 194 && A.m_uiGroupNum > 0 && A.m_uiNumPerGroup > 0)
		{
			A.AwardRandomDialogGroupData = new RANDOM_DIALOG_GROUP_DATA();
			RANDOM_DIALOG_GROUP_DATA.Read(version, br, A.m_uiGroupNum, A.m_uiNumPerGroup, A.AwardRandomDialogGroupData);
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_DATA AD)
	{
		WriteBasicProperties(version, bw, AD);
		WriteStorageProperties(version, bw, AD);
		WriteControlProperties(version, bw, AD);
		WriteItemsAndMonsters(version, bw, AD);
		WriteSkillAndContributions(version, bw, AD);
		WriteChangeKeys(version, bw, AD);
		WriteDisplayAndExpressions(version, bw, AD);
		WriteForceAndTitles(version, bw, AD);
		WriteHomeAndFaction(version, bw, AD);
		WriteAdvancedFeatures(version, bw, AD);
		WriteArrayData(version, bw, AD);
	}

	private static void WriteBasicProperties(int version, BinaryWriter bw, AWARD_DATA AD)
	{
		bw.Write(AD.m_ulGoldNum);
		bw.Write(AD.m_ulExp);
		if (version >= 113)
		{
			bw.Write(AD.m_ulRealmExp);
			if (version >= 198)
			{
				bw.Write(AD.m_ulPanguExp);
			}
			if (version >= 225)
			{
				bw.Write(AD.m_ulPanguExpYear);
			}
			bw.Write(AD.m_bExpandRealmLevelMax);
		}
		if (version >= 153)
		{
			bw.Write(AD.NewTaskSpace);
		}
		bw.Write(AD.m_ulNewTask);
		bw.Write(AD.m_ulSP);
		bw.Write(AD.m_lReputation);
		bw.Write(AD.m_ulNewPeriod);
		bw.Write(AD.m_ulNewRelayStation);
	}

	private static void WriteStorageProperties(int version, BinaryWriter bw, AWARD_DATA AD)
	{
		bw.Write(AD.m_ulStorehouseSize);
		if (version >= 57)
		{
			bw.Write(AD.m_ulStorehouseSize2);
			bw.Write(AD.m_ulStorehouseSize3);
		}
		if (version >= 75)
		{
			bw.Write(AD.m_ulStorehouseSize4);
		}
		if (version >= 52)
		{
			bw.Write(AD.m_lInventorySize);
			bw.Write(AD.m_ulPetInventorySize);
		}
	}

	private static void WriteControlProperties(int version, BinaryWriter bw, AWARD_DATA AD)
	{
		bw.Write(AD.m_ulFuryULimit);
		bw.Write(AD.m_ulTransWldId);
		if (version >= 161)
		{
			bw.Write(AD.m_ulCrossServerWldId);
		}
		ZONE_VERT.Write(version, bw, AD.m_TransPt);
		if (version >= 52)
		{
			bw.Write(AD.m_lMonsCtrl);
			bw.Write(AD.m_bTrigCtrl);
		}
		if (version >= 54)
		{
			bw.Write(AD.m_bUseLevCo);
		}
		if (version >= 55)
		{
			bw.Write(AD.m_bDivorce);
		}
		if (version >= 56)
		{
			bw.Write(AD.m_bSendMsg);
			bw.Write(AD.m_nMsgChannel);
		}
	}

	private static void WriteItemsAndMonsters(int version, BinaryWriter bw, AWARD_DATA A)
	{
		int maxAwardCandidates = GlobalFunctions.GetMaxAwardCandidates(version);
		if (A.m_ulCandItems > maxAwardCandidates)
		{
			bw.Write(maxAwardCandidates);
		}
		else
		{
			bw.Write(A.m_ulCandItems);
		}
		if (version < 176)
		{
			bw.Write(A.m_CandItemsPointer);
		}
		if (version >= 64)
		{
			bw.Write(A.m_ulSummonedMonsters);
			if (version < 176)
			{
				bw.Write(A.m_MonstersPointer);
			}
		}
		if (version >= 69)
		{
			bw.Write(A.m_bAwardDeath);
			bw.Write(A.m_bAwardDeathWithLoss);
		}
	}

	private static void WriteSkillAndContributions(int version, BinaryWriter bw, AWARD_DATA A)
	{
		if (version >= 75)
		{
			bw.Write(A.m_ulDividend);
		}
		if (version >= 225)
		{
			bw.Write(A.m_bRepairShentongSearchBug);
		}
		if (version >= 78)
		{
			bw.Write(A.m_bAwardSkill);
			bw.Write(A.m_iAwardSkillID);
			bw.Write(A.m_iAwardSkillLevel);
		}
		if (version >= 124)
		{
			bw.Write(A.m_iSoloTowerChallengeScore);
		}
		if (version >= 153)
		{
			bw.Write(A.m_iOpenSystem);
		}
		if (version >= 75)
		{
			bw.Write(A.m_ulSpecifyContribTaskID);
		}
		if (version >= 78)
		{
			bw.Write(A.m_ulSpecifyContribSubTaskID);
		}
		if (version >= 75)
		{
			bw.Write(A.m_ulSpecifyContrib);
			bw.Write(A.m_ulContrib);
			bw.Write(A.m_ulRandContrib);
			bw.Write(A.m_ulLowestcontrib);
		}
		if (version >= 87)
		{
			bw.Write(A.m_iFactionContrib);
		}
		if (version >= 89)
		{
			bw.Write(A.m_iFactionExpContrib);
		}
	}

	private static void WriteChangeKeys(int version, BinaryWriter bw, AWARD_DATA AD)
	{
		if (version >= 75)
		{
			bw.Write(AD.m_ulPQRankingAwardCnt);
			if (version < 176)
			{
				bw.Write(AD.m_RankingAwardPointer);
			}
		}
		if (version >= 59)
		{
			bw.Write(AD.m_ulChangeKeyCnt);
			if (version < 176)
			{
				bw.Write(AD.m_ulChangeKeyPointer);
				bw.Write(AD.m_plChangeKeyValuePointer);
				bw.Write(AD.m_pbChangeTypePointer);
			}
		}
		if (version >= 178)
		{
			bw.Write(AD.m_ulPersonChangeKeyCnt);
		}
		if (version >= 186)
		{
			bw.Write(AD.m_ulCarrierChangeCnt);
		}
		if (version >= 112)
		{
			bw.Write(AD.m_ulHistoryChangeCnt);
			if (version < 176)
			{
				bw.Write(AD.m_plHistoryChangeKeyPointer);
				bw.Write(AD.m_plHistoryChangeKeyValuePointer);
				bw.Write(AD.m_pbHistoryChangeTypePointer);
			}
		}
	}

	private static void WriteDisplayAndExpressions(int version, BinaryWriter bw, AWARD_DATA AD)
	{
		if (version >= 59)
		{
			bw.Write(AD.m_bMulti);
			bw.Write(AD.m_nNumType);
			bw.Write(AD.m_lNum);
			bw.Write(AD.m_ulDisplayKeyCnt);
			if (version < 176)
			{
				bw.Write(AD.m_ulDisplayKeyCntPointer);
			}
		}
		if (version >= 63)
		{
			bw.Write(AD.m_ulExpCnt);
			if (version < 176)
			{
				bw.Write(AD.m_pszExpPointer);
				bw.Write(AD.m_pExpArrPointer);
			}
			bw.Write(AD.m_ulTaskCharCnt);
			if (version < 176)
			{
				bw.Write(AD.m_pTaskCharPointer);
			}
		}
	}

	private static void WriteForceAndTitles(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 97)
		{
			bw.Write(AWARD_DATA.m_iForceContribution);
			bw.Write(AWARD_DATA.m_iForceReputation);
			bw.Write(AWARD_DATA.m_iForceActivity);
		}
		if (version >= 100)
		{
			bw.Write(AWARD_DATA.m_iForceSetRepu);
		}
		if (version >= 101)
		{
			bw.Write(AWARD_DATA.m_iTaskLimit);
		}
		if (version >= 109)
		{
			bw.Write(AWARD_DATA.m_ulTitleNum);
			if (version < 176)
			{
				bw.Write(AWARD_DATA.m_pTitleAwardPointer);
			}
		}
		if (version >= 115)
		{
			bw.Write(AWARD_DATA.m_iLeaderShip);
		}
		if (version >= 119)
		{
			bw.Write(AWARD_DATA.m_iWorldContribution);
		}
	}

	private static void WriteHomeAndFaction(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 126)
		{
			for (int i = 0; i < AWARD_DATA.m_iHomeResource.Length; i++)
			{
				bw.Write(AWARD_DATA.m_iHomeResource[i]);
			}
			bw.Write(AWARD_DATA.m_bCreateHome);
		}
		if (version >= 135)
		{
			bw.Write(AWARD_DATA.m_bLeaveCarrier);
		}
		if (version >= 146)
		{
			bw.Write(AWARD_DATA.m_faction_money);
			bw.Write(AWARD_DATA.m_faction_person_score);
			bw.Write(AWARD_DATA.m_usFactionTargetCount);
			if (version < 176)
			{
				bw.Write(AWARD_DATA.AwardFactionTargetDataPointer);
			}
			bw.Write(AWARD_DATA.m_bSubmitRankScore);
			SUBMIT_RANK_INFO.Write(version, bw, AWARD_DATA.submit_rank);
		}
		if (version >= 156)
		{
			bw.Write(AWARD_DATA.m_iMentorStudentValue);
			bw.Write(AWARD_DATA.m_iCoupleIntimacy);
		}
	}

	private static void WriteAdvancedFeatures(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 162)
		{
			bw.Write(AWARD_DATA.m_ulRedBookExp);
		}
		if (version >= 167)
		{
			bw.Write(AWARD_DATA.m_iCampScore);
			bw.Write(AWARD_DATA.m_iCrossServerMoney);
			bw.Write(AWARD_DATA.m_iInviterAwardItem);
			bw.Write(AWARD_DATA.m_iRewardFriendPoint);
		}
		if (version >= 175)
		{
			bw.Write(AWARD_DATA.m_iInviterAwardNum);
		}
		if (version >= 180)
		{
			bw.Write(AWARD_DATA.m_iPerceptionVal);
		}
		if (version >= 194)
		{
			bw.Write(AWARD_DATA.m_uiGroupNum);
			bw.Write(AWARD_DATA.m_uiNumPerGroup);
		}
		if (version >= 216)
		{
			bw.Write(AWARD_DATA.m_iNewPlayerEvent);
		}
		if (version >= 232)
		{
			bw.Write(AWARD_DATA.m_iFactionAwardConfig);
		}
		if (version >= 237)
		{
			bw.Write(AWARD_DATA.m_iAwardRedBookKey);
			bw.Write(AWARD_DATA.m_iAwardRedBookKeyType);
			bw.Write(AWARD_DATA.m_iAwardRedBookKeyCount);
		}
		if (version >= 240)
		{
			bw.Write(AWARD_DATA.m_iAwardCameraMovementID);
		}
	}

	private static void WriteArrayData(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		WriteCandidateItems(version, bw, AWARD_DATA);
		WriteSummonedMonsters(version, bw, AWARD_DATA);
		WriteRankingAwards(version, bw, AWARD_DATA);
		WriteTitleAwards(version, bw, AWARD_DATA);
		WriteChangeKeyArrays(version, bw, AWARD_DATA);
		WriteDisplayKeys(version, bw, AWARD_DATA);
		WriteExpressionArrays(version, bw, AWARD_DATA);
		WriteTaskCharacters(version, bw, AWARD_DATA);
		WriteFactionTargetData(version, bw, AWARD_DATA);
		WriteRandomDialogGroupData(version, bw, AWARD_DATA);
	}

	private static void WriteCandidateItems(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		int maxAwardCandidates = GlobalFunctions.GetMaxAwardCandidates(version);
		for (int i = 0; i < AWARD_DATA.m_ulCandItems && i < maxAwardCandidates; i++)
		{
			AWARD_ITEMS_CAND.Write(version, bw, AWARD_DATA.m_CandItems[i]);
		}
	}

	private static void WriteSummonedMonsters(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 64 && AWARD_DATA.m_ulSummonedMonsters > 0)
		{
			AWARD_MONSTERS_SUMMONED.Write(version, bw, AWARD_DATA.m_SummonedMonsters);
		}
	}

	private static void WriteRankingAwards(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 75 && AWARD_DATA.m_ulPQRankingAwardCnt > 0)
		{
			AWARD_PQ_RANKING.Write(version, bw, AWARD_DATA.m_PQRankingAward);
		}
	}

	private static void WriteTitleAwards(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 109)
		{
			for (int i = 0; i < AWARD_DATA.m_ulTitleNum; i++)
			{
				TITLE_AWARD.Write(version, bw, AWARD_DATA.m_pTitleAward[i]);
			}
		}
	}

	private static void WriteChangeKeyArrays(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		WriteMainChangeKeys(version, bw, AWARD_DATA);
		WritePersonChangeKeys(version, bw, AWARD_DATA);
		WriteNewChangeKeys(version, bw, AWARD_DATA);
		WriteHistoryChangeKeys(version, bw, AWARD_DATA);
	}

	private static void WriteMainChangeKeys(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version < 59)
		{
			return;
		}
		for (int i = 0; i < AWARD_DATA.m_ulChangeKeyCnt; i++)
		{
			bw.Write(AWARD_DATA.m_plChangeKey[i]);
			bw.Write(AWARD_DATA.m_plChangeKeyValue[i]);
			if (version >= 215)
			{
				bw.Write(AWARD_DATA.m_plChangeKeyValue2[i]);
			}
			bw.Write(AWARD_DATA.m_pbChangeType[i]);
		}
	}

	private static void WritePersonChangeKeys(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version < 178)
		{
			return;
		}
		for (int i = 0; i < AWARD_DATA.m_ulPersonChangeKeyCnt; i++)
		{
			bw.Write(AWARD_DATA.PersonChangeKey[i]);
			bw.Write(AWARD_DATA.PersonChangeKeyValue[i]);
			if (version >= 215)
			{
				bw.Write(AWARD_DATA.PersonChangeKeyValue2[i]);
			}
			bw.Write(AWARD_DATA.PersonChangeType[i]);
		}
	}

	private static void WriteNewChangeKeys(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version < 186)
		{
			return;
		}
		for (int i = 0; i < AWARD_DATA.m_ulCarrierChangeCnt; i++)
		{
			bw.Write(AWARD_DATA.NewChangeKey[i]);
			bw.Write(AWARD_DATA.NewChangeKeyValue[i]);
			if (version >= 215)
			{
				bw.Write(AWARD_DATA.NewChangeKeyValue2[i]);
			}
			bw.Write(AWARD_DATA.NewChangeType[i]);
		}
	}

	private static void WriteHistoryChangeKeys(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version < 112)
		{
			return;
		}
		for (int i = 0; i < AWARD_DATA.m_ulHistoryChangeCnt; i++)
		{
			bw.Write(AWARD_DATA.m_plHistoryChangeKey[i]);
			bw.Write(AWARD_DATA.m_plHistoryChangeKeyValue[i]);
			if (version >= 215)
			{
				bw.Write(AWARD_DATA.m_plHistoryChangeKeyValue2[i]);
			}
			bw.Write(AWARD_DATA.m_pbHistoryChangeType[i]);
		}
	}

	private static void WriteDisplayKeys(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 59)
		{
			for (int i = 0; i < AWARD_DATA.m_ulDisplayKeyCnt; i++)
			{
				bw.Write(AWARD_DATA.m_plDisplayKey[i]);
			}
		}
	}

	private static void WriteExpressionArrays(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version < 63)
		{
			return;
		}
		for (int i = 0; i < AWARD_DATA.m_ulExpCnt; i++)
		{
			GlobalFunctions.WriteChars(bw, AWARD_DATA.m_pszExp[i]);
			for (int j = 0; j < AWARD_DATA.m_pExpArr[i].Length; j++)
			{
				TASK_EXPRESSION.Write(version, bw, AWARD_DATA.m_pExpArr[i][j]);
			}
		}
	}

	private static void WriteTaskCharacters(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 63)
		{
			for (int i = 0; i < AWARD_DATA.m_ulTaskCharCnt; i++)
			{
				GlobalFunctions.WriteNameChars(bw, AWARD_DATA.m_pTaskChar[i]);
			}
		}
	}

	private static void WriteFactionTargetData(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 146)
		{
			for (int i = 0; i < AWARD_DATA.m_usFactionTargetCount; i++)
			{
				FACTION_TARGET_DATA.Write(version, bw, AWARD_DATA.AwardFactionTargetData[i]);
			}
		}
	}

	private static void WriteRandomDialogGroupData(int version, BinaryWriter bw, AWARD_DATA AWARD_DATA)
	{
		if (version >= 194 && AWARD_DATA.m_uiGroupNum > 0 && AWARD_DATA.m_uiNumPerGroup > 0)
		{
			RANDOM_DIALOG_GROUP_DATA.Write(version, bw, AWARD_DATA.m_uiGroupNum, AWARD_DATA.m_uiNumPerGroup, AWARD_DATA.AwardRandomDialogGroupData);
		}
	}
}
