using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

internal class ExtendedSearch
{
	private class SearchContext
	{
		public List<long> ParameterIds { get; set; }

		public ArrayList ParameterAwardIds { get; set; }

		public ArrayList ParameterTalkProcIds { get; set; }

		public ArrayList AwardTypes { get; set; }

		public ArrayList TalkProcTypes { get; set; }

		public bool AllAwards { get; set; }

		public bool AllTalkProcs { get; set; }
	}

	private static readonly int[] TIME_SUB_IDS = new int[6] { 5000, 5001, 5002, 5003, 5004, 5005 };

	private static readonly int[] REGION_SUB_IDS = new int[8] { 5104, 8010, 5011, 5012, 5013, 5014, 5015, 5016 };

	private static readonly int[] COMMON_BOOLEAN_NUMERIC_IDS = new int[131]
	{
		1011, 1012, 8009, 1037, 1045, 1048, 1049, 1058, 1059, 1063,
		1073, 1075, 1079, 1084, 1086, 1087, 1091, 1092, 1095, 1096,
		1103, 1104, 1105, 1107, 1108, 1112, 1113, 1116, 1118, 1148,
		1149, 1152, 1153, 1155, 1156, 1157, 1159, 1160, 1161, 1162,
		1163, 1164, 1170, 1174, 1177, 1179, 1190, 1192, 1194, 1196,
		1198, 1200, 1206, 1209, 1210, 1212, 1214, 1215, 1217, 1219,
		1220, 1222, 1223, 1226, 1227, 1229, 1230, 1231, 1233, 1234,
		1238, 1239, 1243, 1244, 1245, 1246, 1247, 1248, 1249, 1251,
		1265, 1266, 1267, 1268, 1269, 1270, 1271, 1272, 1273, 1281,
		1282, 1283, 1287, 1289, 1290, 1298, 1300, 1302, 1304, 1314,
		1316, 1319, 1320, 1321, 1322, 1324, 1325, 1327, 1329, 1334,
		1341, 1344, 1346, 1358, 1359, 1363, 1364, 1365, 1381, 1382,
		1395, 1397, 1800, 1801, 1802, 1805, 1809, 1810, 1811, 1812,
		1813
	};

	private static readonly int[] BOOLEAN_ONLY_IDS = new int[206]
	{
		1100, 1101, 1106, 1109, 1111, 1114, 1115, 1117, 1119, 1120,
		1121, 1122, 1123, 1124, 1125, 1126, 1127, 1128, 1129, 1130,
		1131, 1132, 1133, 1134, 1140, 1141, 1142, 1143, 1144, 1145,
		1146, 1147, 1150, 1151, 1165, 1166, 1167, 1168, 1169, 1171,
		1172, 1173, 1175, 1176, 1178, 1180, 1181, 1182, 1184, 1185,
		1189, 1191, 1193, 1195, 1197, 1199, 1201, 1202, 1203, 1204,
		1205, 1208, 1211, 1213, 1216, 1218, 1221, 1224, 1228, 1232,
		1235, 1236, 1237, 1277, 1278, 1279, 1280, 1284, 1285, 1294,
		1296, 1297, 1299, 1301, 1303, 1311, 1312, 1313, 1315, 1317,
		1323, 1328, 1336, 1337, 1338, 1340, 1342, 1343, 1345, 1347,
		1349, 1351, 1352, 1356, 1357, 1366, 1369, 1373, 1379, 1380,
		1385, 1389, 1396, 1398, 1002, 1006, 1007, 1009, 1010, 1013,
		1014, 1015, 1016, 1017, 1018, 1019, 1020, 1021, 1022, 1023,
		1031, 1038, 1039, 1040, 1041, 1042, 1043, 1044, 1046, 1047,
		1050, 1051, 1052, 1053, 1055, 1056, 1057, 1060, 1061, 1062,
		1064, 1065, 1066, 1067, 1068, 1070, 1071, 1074, 1076, 1077,
		1078, 1080, 1081, 1082, 1083, 1085, 1088, 1089, 1090, 1093,
		1094, 1097, 1098, 1259, 1604, 1606, 1608, 5028, 5050, 8011,
		8012, 1513, 4358, 4359, 4360, 4361, 4362, 4363, 4364, 4365,
		4370, 4371, 4372, 4374, 4375, 4376, 4377, 4378, 4383, 4384,
		4386, 4387, 4388, 4390, 4391, 4397
	};

	private static readonly int[] NUMERIC_ONLY_IDS = new int[46]
	{
		1024, 1186, 1260, 1275, 1276, 1295, 1330, 1331, 1332, 1353,
		1368, 1370, 1374, 1384, 1386, 1390, 1399, 1605, 1607, 4369,
		4380, 4381, 4382, 4385, 4389, 4392, 4393, 4394, 4395, 4396,
		4398, 4399, 4400, 4401, 4402, 4403, 4404, 4405, 4406, 4407,
		4408, 4409, 4410, 4411, 4412, 4413
	};

	private static readonly int[] AWARD_BOOLEAN_IDS = new int[12]
	{
		1415, 1433, 1434, 1435, 1436, 1446, 1447, 1449, 1465, 1484,
		1485, 1513
	};

	private static readonly int[] AWARD_NUMERIC_IDS = new int[64]
	{
		1412, 1413, 1414, 1416, 1417, 1418, 1419, 1420, 1421, 1422,
		1423, 1424, 1425, 1426, 1427, 1432, 1437, 1438, 1448, 1450,
		1451, 1452, 1453, 1454, 1455, 1456, 1457, 1458, 1459, 1460,
		1466, 1467, 1471, 1472, 1473, 1474, 1475, 1477, 1478, 1479,
		1480, 1481, 1482, 1483, 1486, 1487, 1493, 1494, 1495, 1496,
		1498, 1499, 1500, 1501, 1502, 1503, 1505, 1506, 1507, 1508,
		1509, 1510, 1511, 1512
	};

	private static readonly int[] TALKPROC_NUMERIC_IDS = new int[3] { 1709, 1716, 1719 };

	private static readonly int[] TALKPROC_STRING_IDS = new int[3] { 1710, 1714, 1718 };

	private static readonly int[] STRING_BASIC_IDS = new int[8] { 1001, 1003, 1326, 1288, 1700, 1701, 1702, 1703 };

	private const int PARAMETER_TYPE_1 = 1;

	private const int PARAMETER_TYPE_2 = 2;

	private const int PARAMETER_TYPE_3 = 3;

	private static readonly int[] AWARD_TYPE_IDS = new int[12]
	{
		3510, 3511, 3512, 3513, 3514, 3515, 3516, 3517, 3518, 3519,
		3520, 3521
	};

	private static readonly int[] TALK_PROC_TYPE_IDS = new int[5] { 1704, 1705, 1706, 1707, 1708 };

	private static void SearchCheckCondition(ref DataGridView d, ATaskTempl t, int c, int ptype, List<long> pids, ArrayList awt, ArrayList ptw, ArrayList tpt, ArrayList ptpd, string pn, string pv)
	{
		switch (ptype)
		{
		case 1:
		{
			bool flag = Convert.ToBoolean(Convert.ToDouble(pv));
			for (int num3 = 0; num3 < pids.Count; num3++)
			{
				switch ((int)pids[num3])
				{
				case 1002:
					if (CB(c, t.m_bHasSign, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1002), mConvert.BS(t.m_bHasSign));
					}
					break;
				case 1006:
					if (CB(c, t.m_bOfflineFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1006), mConvert.BS(t.m_bOfflineFail));
					}
					break;
				case 1007:
					if (CB(c, t.m_bAbsFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1007), mConvert.BS(t.m_bAbsFail));
					}
					break;
				case 1009:
					if (CB(c, t.m_bItemNotTakeOff, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1009), mConvert.BS(t.m_bItemNotTakeOff));
					}
					break;
				case 1010:
					if (CB(c, t.m_bAbsTime, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1010), mConvert.BS(t.m_bAbsTime));
					}
					break;
				case 1013:
					if (CB(c, t.m_bChooseOne, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1013), mConvert.BS(t.m_bChooseOne));
					}
					break;
				case 1014:
					if (CB(c, t.m_bRandOne, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1014), mConvert.BS(t.m_bRandOne));
					}
					break;
				case 1015:
					if (CB(c, t.m_bExeChildInOrder, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1015), mConvert.BS(t.m_bExeChildInOrder));
					}
					break;
				case 1016:
					if (CB(c, t.m_bParentAlsoFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1016), mConvert.BS(t.m_bParentAlsoFail));
					}
					break;
				case 1017:
					if (CB(c, t.m_bParentAlsoSucc, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1017), mConvert.BS(t.m_bParentAlsoSucc));
					}
					break;
				case 1018:
					if (CB(c, t.m_bCanGiveUp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1018), mConvert.BS(t.m_bCanGiveUp));
					}
					break;
				case 1019:
					if (CB(c, t.m_bCanRedo, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1019), mConvert.BS(t.m_bCanRedo));
					}
					break;
				case 1020:
					if (CB(c, t.m_bCanRedoAfterFailure, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1020), mConvert.BS(t.m_bCanRedoAfterFailure));
					}
					break;
				case 1021:
					if (CB(c, t.m_bClearAsGiveUp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1021), mConvert.BS(t.m_bClearAsGiveUp));
					}
					break;
				case 1022:
					if (CB(c, t.m_bNeedRecord, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1022), mConvert.BS(t.m_bNeedRecord));
					}
					break;
				case 1023:
					if (CB(c, t.m_bFailAsPlayerDie, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1023), mConvert.BS(t.m_bFailAsPlayerDie));
					}
					break;
				case 1031:
					if (CB(c, t.m_bLeaveForceFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1031), mConvert.BS(t.m_bLeaveForceFail));
					}
					break;
				case 1038:
					if (CB(c, t.m_bTrigCtrl, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1038), mConvert.BS(t.m_bTrigCtrl));
					}
					break;
				case 1039:
					if (CB(c, t.m_bAutoDeliver, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1039), mConvert.BS(t.m_bAutoDeliver));
					}
					break;
				case 1040:
					if (CB(c, t.m_bDisplayInExclusiveUI, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1040), mConvert.BS(t.m_bDisplayInExclusiveUI));
					}
					break;
				case 1041:
					if (CB(c, t.m_bReadyToNotifyServer, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1041), mConvert.BS(t.m_bReadyToNotifyServer));
					}
					break;
				case 1042:
					if (CB(c, t.m_bUsedInTokenShop, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1042), mConvert.BS(t.m_bUsedInTokenShop));
					}
					break;
				case 1043:
					if (CB(c, t.m_bDeathTrig, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1043), mConvert.BS(t.m_bDeathTrig));
					}
					break;
				case 1044:
					if (CB(c, t.m_bClearAcquired, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1044), mConvert.BS(t.m_bClearAcquired));
					}
					break;
				case 1046:
					if (CB(c, t.m_bShowPrompt, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1046), mConvert.BS(t.m_bShowPrompt));
					}
					break;
				case 1047:
					if (CB(c, t.m_bKeyTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1047), mConvert.BS(t.m_bKeyTask));
					}
					break;
				case 1050:
					if (CB(c, t.m_bSkillTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1050), mConvert.BS(t.m_bSkillTask));
					}
					break;
				case 1051:
					if (CB(c, t.m_bCanSeekOut, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1051), mConvert.BS(t.m_bCanSeekOut));
					}
					break;
				case 1052:
					if (CB(c, t.m_bShowDirection, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1052), mConvert.BS(t.m_bShowDirection));
					}
					break;
				case 1053:
					if (CB(c, t.m_bMarriage, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1053), mConvert.BS(t.m_bMarriage));
					}
					break;
				case 1055:
					if (CB(c, t.m_bSwitchSceneFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1055), mConvert.BS(t.m_bSwitchSceneFail));
					}
					break;
				case 1056:
					if (CB(c, t.m_bHidden, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1056), mConvert.BS(t.m_bHidden));
					}
					break;
				case 1057:
					if (CB(c, t.m_bDeliverySkill, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1057), mConvert.BS(t.m_bDeliverySkill));
					}
					break;
				case 1060:
					if (CB(c, t.m_bShowGfxFinished, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1060), mConvert.BS(t.m_bShowGfxFinished));
					}
					break;
				case 1061:
					if (CB(c, t.m_bChangePQRanking, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1061), mConvert.BS(t.m_bChangePQRanking));
					}
					break;
				case 1062:
					if (CB(c, t.m_bCompareItemAndInventory, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1062), mConvert.BS(t.m_bCompareItemAndInventory));
					}
					break;
				case 1064:
					if (CB(c, t.m_bTowerTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1064), mConvert.BS(t.m_bTowerTask));
					}
					break;
				case 1065:
					if (CB(c, t.m_bHomeTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1065), mConvert.BS(t.m_bHomeTask));
					}
					break;
				case 1066:
					if (CB(c, t.m_bDeliverInHostHome, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1066), mConvert.BS(t.m_bDeliverInHostHome));
					}
					break;
				case 1067:
					if (CB(c, t.m_bFinishInHostHome, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1067), mConvert.BS(t.m_bFinishInHostHome));
					}
					break;
				case 1068:
					if (CB(c, t.m_bPQTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1068), mConvert.BS(t.m_bPQTask));
					}
					break;
				case 1070:
					if (CB(c, t.m_bPQSubTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1070), mConvert.BS(t.m_bPQSubTask));
					}
					break;
				case 1071:
					if (CB(c, t.m_bClearContrib, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1071), mConvert.BS(t.m_bClearContrib));
					}
					break;
				case 1074:
					if (CB(c, t.m_bShowByNeedRecordTasksNum, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1074), mConvert.BS(t.m_bShowByNeedRecordTasksNum));
					}
					break;
				case 1076:
					if (CB(c, t.m_bShowByFactionContrib, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1076), mConvert.BS(t.m_bShowByFactionContrib));
					}
					break;
				case 1077:
					if (CB(c, t.m_bAccountTaskLimit, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1077), mConvert.BS(t.m_bAccountTaskLimit));
					}
					break;
				case 1078:
					if (CB(c, t.m_bRoleTaskLimit, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1078), mConvert.BS(t.m_bRoleTaskLimit));
					}
					break;
				case 1080:
					if (CB(c, t.m_bLeaveFactionFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1080), mConvert.BS(t.m_bLeaveFactionFail));
					}
					break;
				case 1081:
					if (CB(c, t.m_bNotIncCntWhenFailed, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1081), mConvert.BS(t.m_bNotIncCntWhenFailed));
					}
					break;
				case 1082:
					if (CB(c, t.m_bNotClearItemWhenFailed, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1082), mConvert.BS(t.m_bNotClearItemWhenFailed));
					}
					break;
				case 1083:
					if (CB(c, t.m_bDisplayInTitleTaskUI, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1083), mConvert.BS(t.m_bDisplayInTitleTaskUI));
					}
					break;
				case 1085:
					if (CB(c, t.m_bShowByTransformed, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1085), mConvert.BS(t.m_bShowByTransformed));
					}
					break;
				case 1088:
					if (CB(c, Convert.ToBoolean(t.m_bPremCheckMaxHistoryLevel), flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1088), mConvert.BS(Convert.ToBoolean(t.m_bPremCheckMaxHistoryLevel)));
					}
					break;
				case 1089:
					if (CB(c, t.m_bShowByLev, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1089), mConvert.BS(t.m_bShowByLev));
					}
					break;
				case 1090:
					if (CB(c, t.m_bPremCheckReincarnation, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1090), mConvert.BS(t.m_bPremCheckReincarnation));
					}
					break;
				case 1093:
					if (CB(c, t.m_bShowByReincarnation, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1093), mConvert.BS(t.m_bShowByReincarnation));
					}
					break;
				case 1094:
					if (CB(c, t.m_bPremCheckRealmLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1094), mConvert.BS(t.m_bPremCheckRealmLevel));
					}
					break;
				case 1097:
					if (CB(c, t.m_bPremCheckRealmExpFull, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1097), mConvert.BS(t.m_bPremCheckRealmExpFull));
					}
					break;
				case 1098:
					if (CB(c, t.m_bShowByRealmLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1098), mConvert.BS(t.m_bShowByRealmLevel));
					}
					break;
				case 1100:
					if (CB(c, t.m_bShowByItems, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1100), mConvert.BS(t.m_bShowByItems));
					}
					break;
				case 1101:
					if (CB(c, t.m_bPremItemsAnyOne, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1101), mConvert.BS(t.m_bPremItemsAnyOne));
					}
					break;
				case 1106:
					if (CB(c, t.m_bShowByDeposit, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1106), mConvert.BS(t.m_bShowByDeposit));
					}
					break;
				case 1109:
					if (CB(c, t.m_bShowByRepu, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1109), mConvert.BS(t.m_bShowByRepu));
					}
					break;
				case 1111:
					if (CB(c, t.m_bShowByPreTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1111), mConvert.BS(t.m_bShowByPreTask));
					}
					break;
				case 1114:
					if (CB(c, t.m_bShowByPeriod, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1114), mConvert.BS(t.m_bShowByPeriod));
					}
					break;
				case 1115:
					if (CB(c, Convert.ToBoolean(t.m_ulPremise_Faction), flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1115), mConvert.BS(Convert.ToBoolean(t.m_ulPremise_Faction)));
					}
					break;
				case 1117:
					if (CB(c, t.m_bShowByFaction, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1117), mConvert.BS(t.m_bShowByFaction));
					}
					break;
				case 1119:
					if (CB(c, t.m_bShowByGender, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1119), mConvert.BS(t.m_bShowByGender));
					}
					break;
				case 1120:
					if (CheckOccupations(c, flag, t, 0))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1120), mConvert.BS(flag));
					}
					break;
				case 1121:
					if (CheckOccupations(c, flag, t, 1))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1121), mConvert.BS(flag));
					}
					break;
				case 1122:
					if (CheckOccupations(c, flag, t, 2))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1122), mConvert.BS(flag));
					}
					break;
				case 1123:
					if (CheckOccupations(c, flag, t, 3))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1123), mConvert.BS(flag));
					}
					break;
				case 1124:
					if (CheckOccupations(c, flag, t, 4))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1124), mConvert.BS(flag));
					}
					break;
				case 1125:
					if (CheckOccupations(c, flag, t, 5))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1125), mConvert.BS(flag));
					}
					break;
				case 1126:
					if (CheckOccupations(c, flag, t, 6))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1126), mConvert.BS(flag));
					}
					break;
				case 1127:
					if (CheckOccupations(c, flag, t, 7))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1127), mConvert.BS(flag));
					}
					break;
				case 1128:
					if (CheckOccupations(c, flag, t, 8))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1128), mConvert.BS(flag));
					}
					break;
				case 1129:
					if (CheckOccupations(c, flag, t, 9))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1129), mConvert.BS(flag));
					}
					break;
				case 1130:
					if (CheckOccupations(c, flag, t, 10))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1130), mConvert.BS(flag));
					}
					break;
				case 1131:
					if (CheckOccupations(c, flag, t, 11))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1131), mConvert.BS(flag));
					}
					break;
				case 1132:
					if (CheckOccupations(c, flag, t, 12))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1132), mConvert.BS(flag));
					}
					break;
				case 1133:
					if (CheckOccupations(c, flag, t, 13))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1133), mConvert.BS(flag));
					}
					break;
				case 1134:
					if (CheckOccupations(c, flag, t, 14))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1134), mConvert.BS(flag));
					}
					break;
				case 1135:
					if (CheckOccupations(c, flag, t, 15))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1135), mConvert.BS(flag));
					}
					break;
				case 1136:
					if (CheckOccupations(c, flag, t, 16))
					{
						if (c == 1)
						{
							flag = !flag;
						}
						AD(ref d, t, GlobalProgramData.TX(1136), mConvert.BS(flag));
					}
					break;
				case 1140:
					if (CB(c, t.m_bShowByOccup, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1140), mConvert.BS(t.m_bShowByOccup));
					}
					break;
				case 1141:
					if (CB(c, t.m_bPremise_Spouse, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1141), mConvert.BS(t.m_bPremise_Spouse));
					}
					break;
				case 1142:
					if (CB(c, t.m_bShowBySpouse, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1142), mConvert.BS(t.m_bShowBySpouse));
					}
					break;
				case 1143:
					if (CB(c, t.m_bPremiseWeddingOwner, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1143), mConvert.BS(t.m_bPremiseWeddingOwner));
					}
					break;
				case 1144:
					if (CB(c, t.m_bShowByWeddingOwner, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1144), mConvert.BS(t.m_bShowByWeddingOwner));
					}
					break;
				case 1145:
					if (CB(c, t.m_bGM, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1145), mConvert.BS(t.m_bGM));
					}
					break;
				case 1146:
					if (CB(c, t.m_bShieldUser, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1146), mConvert.BS(t.m_bShieldUser));
					}
					break;
				case 1147:
					if (CB(c, t.m_bShowByRMB, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1147), mConvert.BS(t.m_bShowByRMB));
					}
					break;
				case 1150:
					if (CB(c, t.m_bCharTime, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1150), mConvert.BS(t.m_bCharTime));
					}
					break;
				case 1151:
					if (CB(c, t.m_bShowByCharTime, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1151), mConvert.BS(t.m_bShowByCharTime));
					}
					break;
				case 1165:
					if (CB(c, t.m_bTeamwork, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1165), mConvert.BS(t.m_bTeamwork));
					}
					break;
				case 1166:
					if (CB(c, t.m_bRcvByTeam, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1166), mConvert.BS(t.m_bRcvByTeam));
					}
					break;
				case 1167:
					if (CB(c, t.m_bSharedTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1167), mConvert.BS(t.m_bSharedTask));
					}
					break;
				case 1168:
					if (CB(c, t.m_bSharedAchieved, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1168), mConvert.BS(t.m_bSharedAchieved));
					}
					break;
				case 1169:
					if (CB(c, t.m_bCheckTeammate, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1169), mConvert.BS(t.m_bCheckTeammate));
					}
					break;
				case 1171:
					if (CB(c, t.m_bAllFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1171), mConvert.BS(t.m_bAllFail));
					}
					break;
				case 1172:
					if (CB(c, t.m_bCapFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1172), mConvert.BS(t.m_bCapFail));
					}
					break;
				case 1173:
					if (CB(c, t.m_bCapSucc, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1173), mConvert.BS(t.m_bCapSucc));
					}
					break;
				case 1175:
					if (CB(c, t.m_bDismAsSelfFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1175), mConvert.BS(t.m_bDismAsSelfFail));
					}
					break;
				case 1176:
					if (CB(c, t.m_bRcvChckMem, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1176), mConvert.BS(t.m_bRcvChckMem));
					}
					break;
				case 1178:
					if (CB(c, t.m_bCntByMemPos, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1178), mConvert.BS(t.m_bCntByMemPos));
					}
					break;
				case 1180:
					if (CB(c, t.m_bAllSucc, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1180), mConvert.BS(t.m_bAllSucc));
					}
					break;
				case 1181:
					if (CB(c, t.m_bCoupleOnly, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1181), mConvert.BS(t.m_bCoupleOnly));
					}
					break;
				case 1182:
					if (CB(c, t.m_bDistinguishedOcc, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1182), mConvert.BS(t.m_bDistinguishedOcc));
					}
					break;
				case 1184:
					if (CB(c, t.m_bShowByTeam, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1184), mConvert.BS(t.m_bShowByTeam));
					}
					break;
				case 1185:
					if (CB(c, t.m_bPremNeedComp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1185), mConvert.BS(t.m_bPremNeedComp));
					}
					break;
				case 1189:
					if (CB(c, t.m_bPremCheckForce, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1189), mConvert.BS(t.m_bPremCheckForce));
					}
					break;
				case 1191:
					if (CB(c, t.m_bShowByForce, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1191), mConvert.BS(t.m_bShowByForce));
					}
					break;
				case 1193:
					if (CB(c, t.m_bShowByForceReputation, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1193), mConvert.BS(t.m_bShowByForceReputation));
					}
					break;
				case 1195:
					if (CB(c, t.m_bShowByForceContribution, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1195), mConvert.BS(t.m_bShowByForceContribution));
					}
					break;
				case 1197:
					if (CB(c, t.m_bShowByForceExp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1197), mConvert.BS(t.m_bShowByForceExp));
					}
					break;
				case 1199:
					if (CB(c, t.m_bShowByForceSP, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1199), mConvert.BS(t.m_bShowByForceSP));
					}
					break;
				case 1201:
					if (CB(c, t.m_bShowByForceActivityLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1201), mConvert.BS(t.m_bShowByForceActivityLevel));
					}
					break;
				case 1202:
					if (CB(c, t.m_bPremIsKing, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1202), mConvert.BS(t.m_bPremIsKing));
					}
					break;
				case 1203:
					if (CB(c, t.m_bShowByKing, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1203), mConvert.BS(t.m_bShowByKing));
					}
					break;
				case 1204:
					if (CB(c, t.m_bPremNotInTeam, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1204), mConvert.BS(t.m_bPremNotInTeam));
					}
					break;
				case 1205:
					if (CB(c, t.m_bShowByNotInTeam, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1205), mConvert.BS(t.m_bShowByNotInTeam));
					}
					break;
				case 1208:
					if (CB(c, t.m_bShowByTitle, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1208), mConvert.BS(t.m_bShowByTitle));
					}
					break;
				case 1211:
					if (CB(c, t.m_bShowByHistoryStage, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1211), mConvert.BS(t.m_bShowByHistoryStage));
					}
					break;
				case 1213:
					if (CB(c, t.m_bShowByGeneralCard, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1213), mConvert.BS(t.m_bShowByGeneralCard));
					}
					break;
				case 1216:
					if (CB(c, t.m_bShowByGeneralCardRank, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1216), mConvert.BS(t.m_bShowByGeneralCardRank));
					}
					break;
				case 1218:
					if (CB(c, t.m_bShowByIconStateID, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1218), mConvert.BS(t.m_bShowByIconStateID));
					}
					break;
				case 1221:
					if (CB(c, t.m_bShowByVIPLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1221), mConvert.BS(t.m_bShowByVIPLevel));
					}
					break;
				case 1224:
					if (CB(c, t.m_bShowByHomeLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1224), mConvert.BS(t.m_bShowByHomeLevel));
					}
					break;
				case 1228:
					if (CB(c, t.m_bShowByHomeResourceLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1228), mConvert.BS(t.m_bShowByHomeResourceLevel));
					}
					break;
				case 1232:
					if (CB(c, t.m_bShowByHomeFactoryLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1232), mConvert.BS(t.m_bShowByHomeFactoryLevel));
					}
					break;
				case 1235:
					if (CB(c, t.m_bShowByHomeFlourish, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1235), mConvert.BS(t.m_bShowByHomeFlourish));
					}
					break;
				case 1236:
					if (CB(c, t.m_bPremHomeStorageTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1236), mConvert.BS(t.m_bPremHomeStorageTask));
					}
					break;
				case 1237:
					if (CB(c, t.m_bShowByHomeStorageTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1237), mConvert.BS(t.m_bShowByHomeStorageTask));
					}
					break;
				case 1259:
					if (CB(c, t.m_bFinNeedComp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1259), mConvert.BS(t.m_bFinNeedComp));
					}
					break;
				case 1277:
					if (CB(c, t.m_bPremNoHome, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1277), mConvert.BS(t.m_bPremNoHome));
					}
					break;
				case 1278:
					if (CB(c, t.m_bCanAwardOnCarrier, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1278), mConvert.BS(t.m_bCanAwardOnCarrier));
					}
					break;
				case 1279:
					if (CB(c, t.m_bNotOpenWithItem, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1279), mConvert.BS(t.m_bNotOpenWithItem));
					}
					break;
				case 1280:
					if (CB(c, t.m_bMonsterTotalCount, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1280), mConvert.BS(t.m_bMonsterTotalCount));
					}
					break;
				case 1284:
					if (CB(c, t.m_bPremReachArenaWinCount, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1284), mConvert.BS(t.m_bPremReachArenaWinCount));
					}
					break;
				case 1285:
					if (CB(c, t.m_bShowByReachArenaWinCount, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1285), mConvert.BS(t.m_bShowByReachArenaWinCount));
					}
					break;
				case 1294:
					if (CB(c, t.m_bCheckFactionMember, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1294), mConvert.BS(t.m_bCheckFactionMember));
					}
					break;
				case 1296:
					if (CB(c, t.m_bSpecialLogic, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1296), mConvert.BS(t.m_bSpecialLogic));
					}
					break;
				case 1297:
					if (CB(c, t.m_bPremFaction, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1297), mConvert.BS(t.m_bPremFaction));
					}
					break;
				case 1299:
					if (CB(c, t.m_bShowByFactionScore, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1299), mConvert.BS(t.m_bShowByFactionScore));
					}
					break;
				case 1301:
					if (CB(c, t.m_bShowByFactionMoney, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1301), mConvert.BS(t.m_bShowByFactionMoney));
					}
					break;
				case 1303:
					if (CB(c, t.m_bShowByFactionPersonScore, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1303), mConvert.BS(t.m_bShowByFactionPersonScore));
					}
					break;
				case 1311:
					if (CB(c, t.m_bDiscardedTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1311), mConvert.BS(t.m_bDiscardedTask));
					}
					break;
				case 1312:
					if (CB(c, t.m_bNoCheckTitleGot, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1312), mConvert.BS(t.m_bNoCheckTitleGot));
					}
					break;
				case 1313:
					if (CB(c, t.m_bBecomeMentor, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1313), mConvert.BS(t.m_bBecomeMentor));
					}
					break;
				case 1315:
					if (CB(c, t.m_bShowMentorMorality, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1315), mConvert.BS(t.m_bShowMentorMorality));
					}
					break;
				case 1317:
					if (CB(c, t.m_bShowMentorStudentValue, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1317), mConvert.BS(t.m_bShowMentorStudentValue));
					}
					break;
				case 1323:
					if (CB(c, t.m_bShowCoupleIntimacy, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1323), mConvert.BS(t.m_bShowCoupleIntimacy));
					}
					break;
				case 1328:
					if (CB(c, t.m_bShowDeposit2, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1328), mConvert.BS(t.m_bShowDeposit2));
					}
					break;
				case 1336:
					if (CB(c, t.m_bRecordFnshCnt, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1336), mConvert.BS(t.m_bRecordFnshCnt));
					}
					break;
				case 1337:
					if (CB(c, t.m_bTeamHaveRecaller, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1337), mConvert.BS(t.m_bTeamHaveRecaller));
					}
					break;
				case 1338:
					if (CB(c, t.m_bBindedRecaller, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1338), mConvert.BS(t.m_bBindedRecaller));
					}
					break;
				case 1340:
					if (CB(c, t.m_bShowCamp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1340), mConvert.BS(t.m_bShowCamp));
					}
					break;
				case 1342:
					if (CB(c, t.m_bShowCampPower, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1342), mConvert.BS(t.m_bShowCampPower));
					}
					break;
				case 1343:
					if (CB(c, t.m_bReturnCampPower, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1343), mConvert.BS(t.m_bReturnCampPower));
					}
					break;
				case 1345:
					if (CB(c, t.m_bShowNeedFriendPoint, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1345), mConvert.BS(t.m_bShowNeedFriendPoint));
					}
					break;
				case 1347:
					if (CB(c, t.m_bNextTimeFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1347), mConvert.BS(t.m_bNextTimeFail));
					}
					break;
				case 1349:
					if (CB(c, t.m_bAvailFrequency, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1349), mConvert.BS(t.m_bAvailFrequency));
					}
					break;
				case 1351:
					if (CB(c, t.m_bHistoryVarTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1351), mConvert.BS(t.m_bHistoryVarTask));
					}
					break;
				case 1352:
					if (CB(c, t.m_bPropNeedComp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1352), mConvert.BS(t.m_bPropNeedComp));
					}
					break;
				case 1356:
					if (CB(c, t.m_bDeliverByUI, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1356), mConvert.BS(t.m_bDeliverByUI));
					}
					break;
				case 1357:
					if (CB(c, t.m_bRankPre, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1357), mConvert.BS(t.m_bRankPre));
					}
					break;
				case 1366:
					if (CB(c, t.m_bWarTaskAward, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1366), mConvert.BS(t.m_bWarTaskAward));
					}
					break;
				case 1369:
					if (CB(c, t.m_bPremHistoryNeedComp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1369), mConvert.BS(t.m_bPremHistoryNeedComp));
					}
					break;
				case 1373:
					if (CB(c, t.m_bFinPersonNeedComp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1373), mConvert.BS(t.m_bFinPersonNeedComp));
					}
					break;
				case 1379:
					if (CB(c, t.m_bMultiNpcTalk, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1379), mConvert.BS(t.m_bMultiNpcTalk));
					}
					break;
				case 1380:
					if (CB(c, t.m_bHideOtherPlayer, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1380), mConvert.BS(t.m_bHideOtherPlayer));
					}
					break;
				case 1385:
					if (CB(c, t.m_bPremNeedCompHistory, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1385), mConvert.BS(t.m_bPremNeedCompHistory));
					}
					break;
				case 1389:
					if (CB(c, t.m_bFinHistoryNeedComp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1389), mConvert.BS(t.m_bFinHistoryNeedComp));
					}
					break;
				case 1396:
					if (CB(c, t.m_bRecordDeliverTime, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1396), mConvert.BS(t.m_bRecordDeliverTime));
					}
					break;
				case 1398:
					if (CB(c, t.m_bPropNeedComp_personal, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1398), mConvert.BS(t.m_bPropNeedComp_personal));
					}
					break;
				case 1604:
					if (CB(c, t.m_bIsLibraryTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1604), mConvert.BS(t.m_bIsLibraryTask));
					}
					break;
				case 1606:
					if (CB(c, t.m_bIsUniqueStorageTask, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1606), mConvert.BS(t.m_bIsUniqueStorageTask));
					}
					break;
				case 1608:
					if (CB(c, t.m_bWriteSpecialLog, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(1608), mConvert.BS(t.m_bWriteSpecialLog));
					}
					break;
				case 4358:
					if (CB(c, t.m_bShowByExpNotFull, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4358), mConvert.BS(t.m_bShowByExpNotFull));
					}
					break;
				case 4359:
					if (CB(c, t.m_bShowPackSizePremise, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4359), mConvert.BS(t.m_bShowPackSizePremise));
					}
					break;
				case 4360:
					if (CB(c, t.m_bVaguePromptingMode, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4360), mConvert.BS(t.m_bVaguePromptingMode));
					}
					break;
				case 4361:
					if (CB(c, t.m_bShowPropertyPremis, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4361), mConvert.BS(t.m_bShowPropertyPremis));
					}
					break;
				case 4362:
					if (CB(c, t.m_bShowPanguEquipPremise, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4362), mConvert.BS(t.m_bShowPanguEquipPremise));
					}
					break;
				case 4363:
					if (CB(c, t.m_bShowExploreIcon, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4363), mConvert.BS(t.m_bShowExploreIcon));
					}
					break;
				case 4364:
					if (CB(c, t.m_bShowDailyActivityPremise, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4364), mConvert.BS(t.m_bShowDailyActivityPremise));
					}
					break;
				case 4365:
					if (CB(c, t.m_bShowByTradeTime, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4365), mConvert.BS(t.m_bShowByTradeTime));
					}
					break;
				case 4370:
					if (CB(c, t.m_bShowAchievementSeriesId, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4370), mConvert.BS(t.m_bShowAchievementSeriesId));
					}
					break;
				case 4371:
					if (CB(c, t.m_bRecordReset, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4371), mConvert.BS(t.m_bRecordReset));
					}
					break;
				case 4372:
					if (CB(c, t.m_bPremCheckPanguLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4372), mConvert.BS(t.m_bPremCheckPanguLevel));
					}
					break;
				case 4374:
					if (CB(c, t.m_bCheckYuMoLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4374), mConvert.BS(t.m_bCheckYuMoLevel));
					}
					break;
				case 4375:
					if (CB(c, t.m_bCheckTradeTime, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4375), mConvert.BS(t.m_bCheckTradeTime));
					}
					break;
				case 4376:
					if (CB(c, t.m_bCheckStorageSize, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4376), mConvert.BS(t.m_bCheckStorageSize));
					}
					break;
				case 4377:
					if (CB(c, t.m_bCheckRealmExp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4377), mConvert.BS(t.m_bCheckRealmExp));
					}
					break;
				case 4378:
					if (CB(c, t.m_bCheckPanguEquip, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4378), mConvert.BS(t.m_bCheckPanguEquip));
					}
					break;
				case 4383:
					if (CB(c, t.m_bCheckLieMoLevel, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4383), mConvert.BS(t.m_bCheckLieMoLevel));
					}
					break;
				case 4384:
					if (CB(c, t.m_bCheckInventorySize, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4384), mConvert.BS(t.m_bCheckInventorySize));
					}
					break;
				case 4386:
					if (CB(c, t.m_bFailIconStateID, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4386), mConvert.BS(t.m_bFailIconStateID));
					}
					break;
				case 4387:
					if (CB(c, t.m_bAllowBatchAward, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4387), mConvert.BS(t.m_bAllowBatchAward));
					}
					break;
				case 4388:
					if (CB(c, t.m_bDoNotShowGfx, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4388), mConvert.BS(t.m_bDoNotShowGfx));
					}
					break;
				case 4390:
					if (CB(c, t.m_bMethodItemsRandOne, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4373), mConvert.BS(t.m_bMethodItemsRandOne));
					}
					break;
				case 4391:
					if (CB(c, t.m_bCheckExp, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4391), mConvert.BS(t.m_bCheckExp));
					}
					break;
				case 4397:
					if (CB(c, t.m_bShowByRealmExpNotFull, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(4397), mConvert.BS(t.m_bShowByRealmExpNotFull));
					}
					break;
				case 8011:
					if (CB(c, t.m_bShowMethod, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(8011), mConvert.BS(t.m_bShowMethod));
					}
					break;
				case 8012:
					if (CB(c, t.m_bCrossServer, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(8012), mConvert.BS(t.m_bCrossServer));
					}
					break;
				case 10995028:
				{
					for (int num12 = 0; num12 < t.m_PremItems.Length; num12++)
					{
						if (CB(c, t.m_PremItems[num12].m_bCommonItem, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5028), mConvert.BS(t.m_PremItems[num12].m_bCommonItem));
						}
					}
					break;
				}
				case 11025028:
				{
					for (int num11 = 0; num11 < t.m_GivenItems.Length; num11++)
					{
						if (CB(c, t.m_GivenItems[num11].m_bCommonItem, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5028), mConvert.BS(t.m_GivenItems[num11].m_bCommonItem));
						}
					}
					break;
				}
				case 12405050:
				{
					for (int num10 = 0; num10 < t.m_PlayerWanted.Length; num10++)
					{
						if (CB(c, t.m_PlayerWanted[num10].m_bDropCmnItem, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5050), mConvert.BS(t.m_PlayerWanted[num10].m_bDropCmnItem));
						}
					}
					break;
				}
				case 12405087:
				{
					for (int num9 = 0; num9 < t.m_PlayerWanted.Length; num9++)
					{
						if (CB(c, t.m_PlayerWanted[num9].m_Requirements.ModelCheck, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5087), mConvert.BS(t.m_PlayerWanted[num9].m_Requirements.ModelCheck));
						}
					}
					break;
				}
				case 12415061:
				{
					for (int num8 = 0; num8 < t.m_MonsterWanted.Length; num8++)
					{
						if (CB(c, t.m_MonsterWanted[num8].m_bDropCmnItem, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5061), mConvert.BS(t.m_MonsterWanted[num8].m_bDropCmnItem));
						}
					}
					break;
				}
				case 12415063:
				{
					for (int num7 = 0; num7 < t.m_MonsterWanted.Length; num7++)
					{
						if (CB(c, t.m_MonsterWanted[num7].m_bKillerLev != 0, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5063), mConvert.BS(t.m_MonsterWanted[num7].m_bKillerLev != 0));
						}
					}
					break;
				}
				case 12425028:
				{
					for (int num6 = 0; num6 < t.m_ItemsWanted.Length; num6++)
					{
						if (CB(c, t.m_ItemsWanted[num6].m_bCommonItem, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5028), mConvert.BS(t.m_ItemsWanted[num6].m_bCommonItem));
						}
					}
					break;
				}
				case 22415061:
				{
					for (int num5 = 0; num5 < t.m_MonsterUnwanted.Length; num5++)
					{
						if (CB(c, t.m_MonsterUnwanted[num5].m_bDropCmnItem, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5061), mConvert.BS(t.m_MonsterUnwanted[num5].m_bDropCmnItem));
						}
					}
					break;
				}
				case 22415063:
				{
					for (int num4 = 0; num4 < t.m_MonsterUnwanted.Length; num4++)
					{
						if (CB(c, t.m_MonsterUnwanted[num4].m_bKillerLev != 0, flag))
						{
							AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5063), mConvert.BS(t.m_MonsterUnwanted[num4].m_bKillerLev != 0));
						}
					}
					break;
				}
				case 60741025:
					if (CB(c, t.m_bDelvInZone, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(1025), mConvert.BS(t.m_bDelvInZone));
					}
					break;
				case 60751027:
					if (CB(c, t.m_bEnterRegionFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(1027), mConvert.BS(t.m_bEnterRegionFail));
					}
					break;
				case 60761029:
					if (CB(c, t.m_bLeaveRegionFail, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(1029), mConvert.BS(t.m_bLeaveRegionFail));
					}
					break;
				case 60771032:
					if (CB(c, t.m_bTransTo, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1032), mConvert.BS(t.m_bTransTo));
					}
					break;
				case 61871442:
					if (CB(c, t.PropMonsterSummoned.m_bRandChoose, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1442), mConvert.BS(t.PropMonsterSummoned.m_bRandChoose));
					}
					break;
				case 61871444:
					if (CB(c, t.PropMonsterSummoned.m_bDeathDisappear, flag))
					{
						AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1444), mConvert.BS(t.PropMonsterSummoned.m_bDeathDisappear));
					}
					break;
				}
			}
			break;
		}
		case 2:
		{
			double parametervalue2 = Convert.ToDouble(pv);
			for (int num13 = 0; num13 < pids.Count; num13++)
			{
				long num14 = pids[num13];
				long num15 = num14;
				if (num15 <= 12745068)
				{
					if (num15 <= 1607)
					{
						if (num15 <= 1096)
						{
							if (num15 <= 1037)
							{
								switch (num15)
								{
								case 1000L:
									if (CD(c, t.m_ID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1000), t.m_ID.ToString());
									}
									break;
								case 1004L:
									if (CD(c, t.m_ulType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1004), t.m_ulType.ToString());
									}
									break;
								case 1005L:
									if (CD(c, t.m_ulTimeLimit, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1005), mConvert.SecondsToString(t.m_ulTimeLimit));
									}
									break;
								case 1011L:
									if (CD(c, t.m_lAvailFrequency, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1011), t.m_lAvailFrequency.ToString());
									}
									break;
								case 1012L:
									if (CD(c, t.m_lPeriodLimit, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1012), mConvert.Int32ToString(t.m_lPeriodLimit));
									}
									break;
								case 1024L:
									if (CD(c, t.m_ulMaxReceiver, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1024), mConvert.Int32ToString(t.m_ulMaxReceiver));
									}
									break;
								case 1037L:
									if (CD(c, t.m_lMonsCtrl, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1037), t.m_lMonsCtrl.ToString());
									}
									break;
								}
							}
							else if (num15 <= 1063)
							{
								if (num15 <= 1058)
								{
									long num16 = num15 - 1045;
									if ((ulong)num16 <= 4uL)
									{
										switch ((int)num16)
										{
										case 0:
											if (CD(c, t.m_ulSuitableLevel, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1045), t.m_ulSuitableLevel.ToString());
											}
											continue;
										case 3:
											if (CD(c, t.m_ulDelvNPC, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1048), t.m_ulDelvNPC.ToString());
											}
											continue;
										case 4:
											if (CD(c, t.m_ulAwardNPC, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1049), t.m_ulAwardNPC.ToString());
											}
											continue;
										case 1:
										case 2:
											continue;
										}
									}
									if (num15 == 1058 && CD(c, t.m_iDeliveredSkillID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1058), t.m_iDeliveredSkillID.ToString());
									}
									continue;
								}
								switch (num15)
								{
								case 1059L:
									if (CD(c, t.m_iDeliveredSkillLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1059), t.m_iDeliveredSkillLevel.ToString());
									}
									break;
								case 1063L:
									if (CD(c, t.m_ulInventorySlotNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1063), mConvert.Int32ToString(t.m_ulInventorySlotNum));
									}
									break;
								}
							}
							else if (num15 <= 1075)
							{
								switch (num15)
								{
								case 1073L:
									if (CD(c, t.m_iPremNeedRecordTasksNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1073), mConvert.Int32ToString(t.m_iPremNeedRecordTasksNum));
									}
									break;
								case 1075L:
									if (CD(c, t.m_iPremiseFactionContrib, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1075), mConvert.Int32ToString(t.m_iPremiseFactionContrib));
									}
									break;
								}
							}
							else if (num15 != 1079)
							{
								long num17 = num15 - 1084;
								if ((ulong)num17 > 12uL)
								{
									continue;
								}
								switch ((int)num17)
								{
								case 0:
									if (CD(c, (int)t.m_ucPremiseTransformedForm, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1084), t.m_ucPremiseTransformedForm.ToString());
									}
									break;
								case 2:
									if (CD(c, t.m_ulPremise_Lev_Min, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1086), t.m_ulPremise_Lev_Min.ToString());
									}
									break;
								case 3:
									if (CD(c, t.m_ulPremise_Lev_Max, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1087), t.m_ulPremise_Lev_Max.ToString());
									}
									break;
								case 7:
									if (CD(c, t.m_ulPremReincarnationMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1091), t.m_ulPremReincarnationMin.ToString());
									}
									break;
								case 8:
									if (CD(c, t.m_ulPremReincarnationMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1092), t.m_ulPremReincarnationMax.ToString());
									}
									break;
								case 11:
									if (CD(c, t.m_ulPremRealmLevelMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1095), t.m_ulPremRealmLevelMin.ToString());
									}
									break;
								case 12:
									if (CD(c, t.m_ulPremRealmLevelMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1096), t.m_ulPremRealmLevelMax.ToString());
									}
									break;
								}
							}
							else if (CD(c, t.m_ulAccountTaskLimitCnt, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1079), mConvert.Int32ToString(t.m_ulAccountTaskLimitCnt));
							}
							continue;
						}
						if (num15 <= 1344)
						{
							if (num15 <= 1290)
							{
								long num18 = num15 - 1103;
								if ((ulong)num18 <= 15uL)
								{
									switch ((int)num18)
									{
									case 0:
										if (CD(c, t.m_ulGivenCmnCount, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1103), t.m_ulGivenCmnCount.ToString());
										}
										continue;
									case 1:
										if (CD(c, t.m_ulGivenTskCount, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1104), t.m_ulGivenTskCount.ToString());
										}
										continue;
									case 2:
										if (CD(c, t.m_ulPremise_Deposit, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1105), mConvert.Int32ToString(t.m_ulPremise_Deposit));
										}
										continue;
									case 4:
										if (CD(c, t.m_lPremise_Reputation, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1107), mConvert.Int32ToString(t.m_lPremise_Reputation));
										}
										continue;
									case 5:
										if (CD(c, t.m_lPremise_RepuMax, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1108), mConvert.Int32ToString(t.m_lPremise_RepuMax));
										}
										continue;
									case 9:
										if (CD(c, t.m_ulPremise_Task_Least_Num, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1112), t.m_ulPremise_Task_Least_Num.ToString());
										}
										continue;
									case 10:
										if (CD(c, t.m_ulPremise_Period, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1113), t.m_ulPremise_Period.ToString());
										}
										continue;
									case 13:
										if (CD(c, t.m_iPremise_FactionRole, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1116), t.m_iPremise_FactionRole.ToString());
										}
										continue;
									case 15:
										if (CD(c, t.m_ulGender, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1118), t.m_ulGender.ToString());
										}
										continue;
									case 3:
									case 6:
									case 7:
									case 8:
									case 11:
									case 12:
									case 14:
										continue;
									}
								}
								long num19 = num15 - 1148;
								if ((ulong)num19 <= 31uL)
								{
									switch ((int)num19)
									{
									case 0:
										if (CD(c, t.m_ulPremRMBMin, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1148), mConvert.Int32ToSilver(t.m_ulPremRMBMin));
										}
										continue;
									case 1:
										if (CD(c, t.m_ulPremRMBMax, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1149), mConvert.Int32ToSilver(t.m_ulPremRMBMax));
										}
										continue;
									case 4:
										if (CD(c, t.m_iCharStartTime, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1152), t.m_iCharStartTime.ToString());
										}
										continue;
									case 5:
										if (CD(c, t.m_iCharEndTime, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1153), t.m_iCharEndTime.ToString());
										}
										continue;
									case 7:
										if (CD(c, t.m_ulCharTimeGreaterThan, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1155), t.m_ulCharTimeGreaterThan.ToString());
										}
										continue;
									case 8:
										if (CD(c, t.m_ulPremise_Cotask, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1156), t.m_ulPremise_Cotask.ToString());
										}
										continue;
									case 9:
										if (CD(c, t.m_ulCoTaskCond, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1157), t.m_ulCoTaskCond.ToString());
										}
										continue;
									case 11:
										if (CD(c, t.m_lSkillLev[0], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1159), t.m_lSkillLev[0].ToString());
										}
										continue;
									case 12:
										if (CD(c, t.m_lSkillLev[1], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1160), t.m_lSkillLev[1].ToString());
										}
										continue;
									case 13:
										if (CD(c, t.m_lSkillLev[2], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1161), t.m_lSkillLev[2].ToString());
										}
										continue;
									case 14:
										if (CD(c, t.m_lSkillLev[3], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1162), t.m_lSkillLev[3].ToString());
										}
										continue;
									case 15:
										if (CD(c, (int)t.m_DynTaskType, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1163), t.m_DynTaskType.ToString());
										}
										continue;
									case 16:
										if (CD(c, t.m_ulSpecialAward, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1164), t.m_ulSpecialAward.ToString());
										}
										continue;
									case 22:
										if (CD(c, t.m_fTeammateDist, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1170), t.m_fTeammateDist.ToString("F3"));
										}
										continue;
									case 26:
										if (CD(c, t.m_fSuccDist, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1174), t.m_fSuccDist.ToString("F3"));
										}
										continue;
									case 29:
										if (CD(c, t.m_fRcvMemDist, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1177), t.m_fRcvMemDist.ToString("F3"));
										}
										continue;
									case 31:
										if (CD(c, t.m_fCntMemDist, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1179), t.m_fCntMemDist.ToString("F3"));
										}
										continue;
									case 2:
									case 3:
									case 6:
									case 10:
									case 17:
									case 18:
									case 19:
									case 20:
									case 21:
									case 23:
									case 24:
									case 25:
									case 27:
									case 28:
									case 30:
										continue;
									}
								}
								long num20 = num15 - 1186;
								if ((ulong)num20 > 104uL)
								{
									continue;
								}
								switch ((int)num20)
								{
								case 0:
									if (CD(c, t.m_nPremExp1AndOrExp2, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1186), t.m_nPremExp1AndOrExp2.ToString());
									}
									break;
								case 4:
									if (CD(c, t.m_iPremForce, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1190), t.m_iPremForce.ToString());
									}
									break;
								case 6:
									if (CD(c, t.m_iPremForceReputation, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1192), mConvert.Int32ToString(t.m_iPremForceReputation));
									}
									break;
								case 8:
									if (CD(c, t.m_iPremForceContribution, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1194), mConvert.Int32ToString(t.m_iPremForceContribution));
									}
									break;
								case 10:
									if (CD(c, t.m_iPremForceExp, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1196), mConvert.Int32ToString(t.m_iPremForceExp));
									}
									break;
								case 12:
									if (CD(c, t.m_iPremForceSP, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1198), mConvert.Int32ToString(t.m_iPremForceSP));
									}
									break;
								case 14:
									if (CD(c, t.m_iPremForceActivityLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1200), t.m_iPremForceActivityLevel.ToString());
									}
									break;
								case 20:
									if (CD(c, t.m_iPremTitleNumRequired, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1206), mConvert.Int32ToString(t.m_iPremTitleNumRequired));
									}
									break;
								case 23:
									if (CD(c, t.m_iPremHistoryStageIndex[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1209), t.m_iPremHistoryStageIndex[0].ToString());
									}
									break;
								case 24:
									if (CD(c, t.m_iPremHistoryStageIndex[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1210), t.m_iPremHistoryStageIndex[1].ToString());
									}
									break;
								case 26:
									if (CD(c, t.m_ulPremGeneralCardCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1212), mConvert.Int32ToString(t.m_ulPremGeneralCardCount));
									}
									break;
								case 28:
									if (CD(c, t.m_iPremGeneralCardRank, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1214), t.m_iPremGeneralCardRank.ToString());
									}
									break;
								case 29:
									if (CD(c, t.m_ulPremGeneralCardRankCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1215), mConvert.Int32ToString(t.m_ulPremGeneralCardRankCount));
									}
									break;
								case 31:
									if (CD(c, t.m_ulPremIconStateID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1217), t.m_ulPremIconStateID.ToString());
									}
									break;
								case 33:
									if (CD(c, t.m_iVIPLevelMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1219), t.m_iVIPLevelMin.ToString());
									}
									break;
								case 34:
									if (CD(c, t.m_iVIPLevelMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1220), t.m_iVIPLevelMax.ToString());
									}
									break;
								case 36:
									if (CD(c, t.m_iPremHomeLevelMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1222), t.m_iPremHomeLevelMin.ToString());
									}
									break;
								case 37:
									if (CD(c, t.m_iPremHomeLevelMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1223), t.m_iPremHomeLevelMax.ToString());
									}
									break;
								case 40:
									if (CD(c, t.m_iPremHomeResourceLevelMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1226), t.m_iPremHomeResourceLevelMin.ToString());
									}
									break;
								case 41:
									if (CD(c, t.m_iPremHomeResourceLevelMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1227), t.m_iPremHomeResourceLevelMax.ToString());
									}
									break;
								case 43:
									if (CD(c, t.m_iPremHomeFactoryLevelType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1229), t.m_iPremHomeFactoryLevelType.ToString());
									}
									break;
								case 44:
									if (CD(c, t.m_iPremHomeFactoryLevelMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1230), t.m_iPremHomeFactoryLevelMin.ToString());
									}
									break;
								case 45:
									if (CD(c, t.m_iPremHomeFactoryLevelMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1231), t.m_iPremHomeFactoryLevelMax.ToString());
									}
									break;
								case 47:
									if (CD(c, t.m_iPremHomeFlourishMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1233), mConvert.Int32ToString(t.m_iPremHomeFlourishMin));
									}
									break;
								case 48:
									if (CD(c, t.m_iPremHomeFlourishMax, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1234), mConvert.Int32ToString(t.m_iPremHomeFlourishMax));
									}
									break;
								case 52:
									if (CD(c, t.m_enumMethod, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1238), t.m_enumMethod.ToString());
									}
									break;
								case 53:
									if (CD(c, t.m_enumFinishType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1239), t.m_enumFinishType.ToString());
									}
									break;
								case 57:
									if (CD(c, t.m_ulGoldWanted, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1243), mConvert.Int32ToString(t.m_ulGoldWanted));
									}
									break;
								case 58:
									if (CD(c, t.m_iFactionContribWanted, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1244), mConvert.Int32ToString(t.m_iFactionContribWanted));
									}
									break;
								case 59:
									if (CD(c, t.m_iFactionExpContribWanted, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1245), mConvert.Int32ToString(t.m_iFactionExpContribWanted));
									}
									break;
								case 60:
									if (CD(c, t.m_ulNPCToProtect, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1246), t.m_ulNPCToProtect.ToString());
									}
									break;
								case 61:
									if (CD(c, t.m_ulProtectTimeLen, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1247), mConvert.SecondsToString(t.m_ulProtectTimeLen));
									}
									break;
								case 62:
									if (CD(c, t.m_ulNPCMoving, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1248), t.m_ulNPCMoving.ToString());
									}
									break;
								case 63:
									if (CD(c, t.m_ulNPCDestSite, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1249), t.m_ulNPCDestSite.ToString());
									}
									break;
								case 65:
									if (CD(c, t.m_ulWaitTime, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1251), mConvert.SecondsToString(t.m_ulWaitTime));
									}
									break;
								case 74:
									if (CD(c, t.m_nFinExp1AndOrExp2, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1260), t.m_nFinExp1AndOrExp2.ToString());
									}
									break;
								case 79:
									if (CD(c, (int)t.m_ucTransformedForm, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1265), t.m_ucTransformedForm.ToString());
									}
									break;
								case 80:
									if (CD(c, t.m_ulReachLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1266), t.m_ulReachLevel.ToString());
									}
									break;
								case 81:
									if (CD(c, t.m_ulReachReincarnationCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1267), t.m_ulReachReincarnationCount.ToString());
									}
									break;
								case 82:
									if (CD(c, t.m_ulReachRealmLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1268), t.m_ulReachRealmLevel.ToString());
									}
									break;
								case 83:
									if (CD(c, t.m_uiEmotion, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1269), t.m_uiEmotion.ToString());
									}
									break;
								case 84:
									if (CD(c, t.m_ulTMIconStateID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1270), t.m_ulTMIconStateID.ToString());
									}
									break;
								case 85:
									if (CD(c, t.m_ulTMHomeLevelType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1271), t.m_ulTMHomeLevelType.ToString());
									}
									break;
								case 86:
									if (CD(c, t.m_ulTMReachHomeLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1272), t.m_ulTMReachHomeLevel.ToString());
									}
									break;
								case 87:
									if (CD(c, t.m_ulTMReachHomeFlourish, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1273), mConvert.Int32ToString(t.m_ulTMReachHomeFlourish));
									}
									break;
								case 89:
									if (CD(c, t.m_ulAwardType_S, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1275), t.m_ulAwardType_S.ToString());
									}
									break;
								case 90:
									if (CD(c, t.m_ulAwardType_F, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1276), t.m_ulAwardType_F.ToString());
									}
									break;
								case 95:
									if (CD(c, t.m_ulBindOnCarrierId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1281), t.m_ulBindOnCarrierId.ToString());
									}
									break;
								case 96:
									if (CD(c, t.m_ulTMReachArenaCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1282), mConvert.Int32ToString(t.m_ulTMReachArenaCount));
									}
									break;
								case 97:
									if (CD(c, t.m_iPremArenaWinCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1283), mConvert.Int32ToString(t.m_iPremArenaWinCount));
									}
									break;
								case 101:
									if (CD(c, t.m_ulTMReachArenaWinCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1287), mConvert.Int32ToString(t.m_ulTMReachArenaWinCount));
									}
									break;
								case 103:
									if (CD(c, t.m_TaskEventType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1289), t.m_TaskEventType.ToString());
									}
									break;
								case 104:
									if (CD(c, t.m_usTaskEventTimeOrScore, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1290), mConvert.Int32ToString(t.m_usTaskEventTimeOrScore));
									}
									break;
								}
								continue;
							}
							if (num15 <= 1334)
							{
								if (num15 != 1295)
								{
									long num21 = num15 - 1298;
									if ((ulong)num21 > 36uL)
									{
										continue;
									}
									switch ((int)num21)
									{
									case 0:
										if (CD(c, t.m_iPremFactionScore, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1298), mConvert.Int32ToString(t.m_iPremFactionScore));
										}
										break;
									case 2:
										if (CD(c, t.m_iPremFactionMoney, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1300), mConvert.Int32ToString(t.m_iPremFactionMoney));
										}
										break;
									case 4:
										if (CD(c, t.m_iPremFactionPersonScore, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1302), mConvert.Int32ToString(t.m_iPremFactionPersonScore));
										}
										break;
									case 6:
										if (CD(c, t.m_FactionPersonScore, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1304), mConvert.Int32ToString(t.m_FactionPersonScore));
										}
										break;
									case 16:
										if (CD(c, t.m_iPremMentorMorality, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1314), mConvert.Int32ToString(t.m_iPremMentorMorality));
										}
										break;
									case 18:
										if (CD(c, t.m_iPremMentorStudentValue, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1316), mConvert.Int32ToString(t.m_iPremMentorStudentValue));
										}
										break;
									case 20:
										if (CD(c, t.m_usIDSpace, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1318), t.m_usIDSpace.ToString());
										}
										break;
									case 21:
										if (CD(c, t.m_usPremise_Cotask_Space, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1319), t.m_usPremise_Cotask_Space.ToString());
										}
										break;
									case 22:
										if (CD(c, t.m_ulGrowthTarget, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1320), ((uint)t.m_ulGrowthTarget).ToString());
										}
										break;
									case 23:
										if (CD(c, (int)t.m_iTinyGameType, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1321), t.m_iTinyGameType.ToString());
										}
										break;
									case 24:
										if (CD(c, t.m_iPremCoupleIntimacy, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1322), mConvert.Int32ToString(t.m_iPremCoupleIntimacy));
										}
										break;
									case 26:
										if (CD(c, t.TransformedDescID, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1324), t.TransformedDescID.ToString());
										}
										break;
									case 27:
										if (CD(c, t.TMIconStateDescID, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1325), t.TMIconStateDescID.ToString());
										}
										break;
									case 29:
										if (CD(c, t.m_ulPremDeposit2, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1327), mConvert.Int32ToString(t.m_ulPremDeposit2));
										}
										break;
									case 31:
										if (CD(c, t.m_ulGoldWanted2, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1329), mConvert.Int32ToString(t.m_ulGoldWanted2));
										}
										break;
									case 32:
										if (CD(c, t.m_ulCrossServerId, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1330), t.m_ulCrossServerId.ToString());
										}
										break;
									case 33:
										if (CD(c, t.m_ulIconStateIDForAwardVar, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1331), t.m_ulIconStateIDForAwardVar.ToString());
										}
										break;
									case 34:
										if (CD(c, t.m_lGlobalKeyForAwardVar, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1332), t.m_lGlobalKeyForAwardVar.ToString());
										}
										break;
									case 36:
										if (CD(c, (int)t.m_iNeededTasksLeastNum, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1334), t.m_iNeededTasksLeastNum.ToString());
										}
										break;
									}
								}
								else if (CD(c, t.m_iFactionMember, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1295), t.m_iFactionMember.ToString());
								}
								continue;
							}
							switch (num15)
							{
							case 1341L:
								if (CD(c, t.m_iCampPower, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1341), mConvert.Int32ToString(t.m_iCampPower));
								}
								break;
							case 1344L:
								if (CD(c, t.m_iNeedFriendPoint, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1344), mConvert.Int32ToString(t.m_iNeedFriendPoint));
								}
								break;
							}
							continue;
						}
						if (num15 <= 1374)
						{
							if (num15 <= 1353)
							{
								switch (num15)
								{
								case 1346L:
									if (CD(c, t.m_iTriggerEvent, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1346), t.m_iTriggerEvent.ToString());
									}
									break;
								case 1353L:
									if (CD(c, t.m_nPropExp1AndOrExp2, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1353), t.m_nPropExp1AndOrExp2.ToString());
									}
									break;
								}
								continue;
							}
							long num22 = num15 - 1358;
							if ((ulong)num22 <= 12uL)
							{
								switch ((int)num22)
								{
								case 0:
									if (CD(c, t.m_iRankType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1358), t.m_iRankType.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_iRankGradeMin, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1359), t.m_iRankGradeMin.ToString());
									}
									continue;
								case 5:
									if (CD(c, t.m_iVerifyStateLayer, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1363), t.m_iVerifyStateLayer.ToString());
									}
									continue;
								case 6:
									if (CD(c, t.m_ulVerifyStateLayerID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1364), t.m_ulVerifyStateLayerID.ToString());
									}
									continue;
								case 7:
									if (CD(c, t.m_iKeyWordIndex, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1365), t.m_iKeyWordIndex.ToString());
									}
									continue;
								case 10:
									if (CD(c, t.m_lPersonKeyForAwardVar, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1368), t.m_lPersonKeyForAwardVar.ToString());
									}
									continue;
								case 12:
									if (CD(c, t.m_nPremPersonExp1AndOrExp2, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1370), t.m_nPremPersonExp1AndOrExp2.ToString());
									}
									continue;
								case 2:
								case 3:
								case 4:
								case 8:
								case 9:
								case 11:
									continue;
								}
							}
							if (num15 == 1374 && CD(c, t.m_nFinPersonExp1AndOrExp2, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1374), t.m_nFinPersonExp1AndOrExp2.ToString());
							}
							continue;
						}
						if (num15 <= 1390)
						{
							long num23 = num15 - 1381;
							if ((ulong)num23 <= 5uL)
							{
								switch ((int)num23)
								{
								case 0:
									if (CD(c, t.m_iHideOtherPlayerTime, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1381), mConvert.SecondsToString(t.m_iHideOtherPlayerTime));
									}
									continue;
								case 1:
									if (CD(c, t.m_iGfxType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1382), t.m_iGfxType.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_lHistoryKeyForAwardVar, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1384), t.m_lHistoryKeyForAwardVar.ToString());
									}
									continue;
								case 5:
									if (CD(c, t.m_nPremHistoryExp1AndOrExp2, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1386), t.m_nPremHistoryExp1AndOrExp2.ToString());
									}
									continue;
								case 2:
								case 4:
									continue;
								}
							}
							if (num15 == 1390 && CD(c, t.m_nFinHistoryExp1AndOrExp2, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1390), t.m_nFinHistoryExp1AndOrExp2.ToString());
							}
							continue;
						}
						long num24 = num15 - 1395;
						if ((ulong)num24 <= 4uL)
						{
							switch ((int)num24)
							{
							case 0:
								if (CD(c, t.m_chatGroupId, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1395), t.m_chatGroupId.ToString());
								}
								continue;
							case 2:
								if (CD(c, t.m_iGuessStringID, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1397), t.m_iGuessStringID.ToString());
								}
								continue;
							case 4:
								if (CD(c, t.m_nPropExp1AndOrExp2_personal, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1399), t.m_nPropExp1AndOrExp2_personal.ToString());
								}
								continue;
							case 1:
							case 3:
								continue;
							}
						}
						long num25 = num15 - 1600;
						if ((ulong)num25 > 7uL)
						{
							continue;
						}
						switch ((int)num25)
						{
						case 0:
							if (CD(c, t.m_ulParent, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1600), t.m_ulParent.ToString());
							}
							break;
						case 1:
							if (CD(c, t.m_ulPrevSibling, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1601), t.m_ulPrevSibling.ToString());
							}
							break;
						case 2:
							if (CD(c, t.m_ulNextSibling, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1602), t.m_ulNextSibling.ToString());
							}
							break;
						case 3:
							if (CD(c, t.m_ulFirstChild, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1603), t.m_ulFirstChild.ToString());
							}
							break;
						case 5:
							if (CD(c, t.m_fLibraryTasksProbability, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1605), t.m_fLibraryTasksProbability.ToString(GlobalProgramData.ProbValueFormat));
							}
							break;
						case 7:
							if (CD(c, t.m_iWorldContribution, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1607), mConvert.Int32ToString(t.m_iWorldContribution));
							}
							break;
						}
						continue;
					}
					if (num15 <= 11585101)
					{
						if (num15 <= 10695021)
						{
							if (num15 <= 8009)
							{
								long num26 = num15 - 1800;
								if ((ulong)num26 <= 13uL)
								{
									switch ((int)num26)
									{
									case 0:
										if (CD(c, t.SpecialParameters.FailWhenGetOffCarrier, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1800), t.SpecialParameters.FailWhenGetOffCarrier.ToString());
										}
										continue;
									case 1:
										if (CD(c, t.SpecialParameters.TimeWhenRideCarrier, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1801), t.SpecialParameters.TimeWhenRideCarrier.ToString());
										}
										continue;
									case 2:
										if (CD(c, t.SpecialParameters.UseItemTimes, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1802), mConvert.Int32ToString(t.SpecialParameters.UseItemTimes));
										}
										continue;
									case 5:
										if (CD(c, t.SpecialParameters.CompleteTaskTimes, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1805), mConvert.Int32ToString(t.SpecialParameters.CompleteTaskTimes));
										}
										continue;
									case 9:
										if (CD(c, t.SpecialParameters.Parameter9, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1809), t.SpecialParameters.Parameter9.ToString());
										}
										continue;
									case 10:
										if (CD(c, t.SpecialParameters.GetOffCarrierID, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1810), t.SpecialParameters.GetOffCarrierID.ToString());
										}
										continue;
									case 11:
										if (CD(c, t.SpecialParameters.RideCarrierID, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1811), t.SpecialParameters.RideCarrierID.ToString());
										}
										continue;
									case 12:
										if (CD(c, t.SpecialParameters.need_story_book_collection, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1812), t.SpecialParameters.need_story_book_collection.ToString());
										}
										continue;
									case 13:
										if (CD(c, t.SpecialParameters.story_book_collection_count, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1813), mConvert.Int32ToString(t.SpecialParameters.story_book_collection_count));
										}
										continue;
									case 3:
									case 4:
									case 6:
									case 7:
									case 8:
										continue;
									}
								}
								long num27 = num15 - 4369;
								if ((ulong)num27 <= 44uL)
								{
									switch ((int)num27)
									{
									case 0:
										if (CD(c, t.m_HintConfigId, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4369), t.m_HintConfigId.ToString());
										}
										continue;
									case 11:
										if (CD(c, (int)t.m_cEffectiveGameServer, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4380), t.m_cEffectiveGameServer.ToString());
										}
										continue;
									case 12:
										if (CD(c, (int)t.m_cPremInventorySizeMax, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4381), t.m_cPremInventorySizeMax.ToString());
										}
										continue;
									case 13:
										if (CD(c, (int)t.m_cPremInventorySizeMin, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4382), t.m_cPremInventorySizeMin.ToString());
										}
										continue;
									case 16:
										if (CD(c, (int)t.m_cPremStorageSizeMax, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4385), t.m_cPremStorageSizeMax.ToString());
										}
										continue;
									case 20:
										if (CD(c, (int)t.m_cPremStorageSizeMin, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4389), t.m_cPremStorageSizeMin.ToString());
										}
										continue;
									case 23:
										if (CD(c, t.m_iAchievementSeriesId, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4392), t.m_iAchievementSeriesId.ToString());
										}
										continue;
									case 24:
										if (CD(c, t.m_iPanguEquipLevel, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4393), t.m_iPanguEquipLevel.ToString());
										}
										continue;
									case 25:
										if (CD(c, t.m_iPanguEquipQuality, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4394), t.m_iPanguEquipQuality.ToString());
										}
										continue;
									case 26:
										if (CD(c, t.m_iPanguEquipSlot, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4395), t.m_iPanguEquipSlot.ToString());
										}
										continue;
									case 27:
										if (CD(c, t.m_iPanguEquipYear, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4396), t.m_iPanguEquipYear.ToString());
										}
										continue;
									case 29:
										if (CD(c, t.m_iPremYuMoLevelMax, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4398), t.m_iPremYuMoLevelMax.ToString());
										}
										continue;
									case 30:
										if (CD(c, t.m_iPremYuMoLevelMin, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4399), t.m_iPremYuMoLevelMin.ToString());
										}
										continue;
									case 31:
										if (CD(c, (int)t.m_iSlotMachineType, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4400), t.m_iSlotMachineType.ToString());
										}
										continue;
									case 32:
										if (CD(c, t.m_uSpecialMethodNpcServicesLeastLeastCount, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4401), t.m_uSpecialMethodNpcServicesLeastLeastCount.ToString());
										}
										continue;
									case 33:
										if (CD(c, t.m_uSpecialMethodParm1, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4402), t.m_uSpecialMethodParm1.ToString());
										}
										continue;
									case 34:
										if (CD(c, t.m_uSpecialMethodParm2, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4403), t.m_uSpecialMethodParm2.ToString());
										}
										continue;
									case 35:
										if (CD(c, t.m_uSpecialMethodParm3, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4404), t.m_uSpecialMethodParm3.ToString());
										}
										continue;
									case 36:
										if (CD(c, t.m_uSpecialMethodTargetTaskLeastCount, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4405), t.m_uSpecialMethodTargetTaskLeastCount.ToString());
										}
										continue;
									case 37:
										if (CD(c, t.m_uSpecialMethodType, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4406), t.m_uSpecialMethodType.ToString());
										}
										continue;
									case 38:
										if (CD(c, t.m_ulFailIconStateID, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4407), t.m_ulFailIconStateID.ToString());
										}
										continue;
									case 39:
										if (CD(c, t.m_ulGivenDongluCmnCount, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4408), t.m_ulGivenDongluCmnCount.ToString());
										}
										continue;
									case 40:
										if (CD(c, t.m_ulGivenRelicCount, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4409), t.m_ulGivenRelicCount.ToString());
										}
										continue;
									case 41:
										if (CD(c, t.m_ulMonsterShapeID, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4410), t.m_ulMonsterShapeID.ToString());
										}
										continue;
									case 42:
										if (CD(c, t.m_ulPremPanguLevelMax, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4411), t.m_ulPremPanguLevelMax.ToString());
										}
										continue;
									case 43:
										if (CD(c, t.m_ulPremPanguLevelMin, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4412), t.m_ulPremPanguLevelMin.ToString());
										}
										continue;
									case 44:
										if (CD(c, t.m_ulPremPanguLevelYear, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(4413), t.m_ulPremPanguLevelYear.ToString());
										}
										continue;
									case 1:
									case 2:
									case 3:
									case 4:
									case 5:
									case 6:
									case 7:
									case 8:
									case 9:
									case 10:
									case 14:
									case 15:
									case 17:
									case 18:
									case 19:
									case 21:
									case 22:
									case 28:
										continue;
									}
								}
								if (num15 == 8009 && CD(c, t.m_lFrequencyNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(8009), mConvert.Int32ToString(t.m_lFrequencyNum));
								}
								continue;
							}
							if (num15 <= 10085005)
							{
								long num28 = num15 - 5648891;
								if ((ulong)num28 <= 16uL)
								{
									switch ((int)num28)
									{
									case 0:
										if (CD(c, t.camera_pos_x, parametervalue2))
										{
											AD(ref d, t, "Camera Start Pos X", t.camera_pos_x.ToString());
										}
										continue;
									case 1:
										if (CD(c, t.camera_pos_y, parametervalue2))
										{
											AD(ref d, t, "Camera Start Pos Y", t.camera_pos_y.ToString());
										}
										continue;
									case 2:
										if (CD(c, t.camera_pos_z, parametervalue2))
										{
											AD(ref d, t, "Camera Start Pos Z", t.camera_pos_z.ToString());
										}
										continue;
									case 3:
										if (CD(c, t.camera_quat_x, parametervalue2))
										{
											AD(ref d, t, "Camera Start Quat X", t.camera_quat_x.ToString());
										}
										continue;
									case 4:
										if (CD(c, t.camera_quat_y, parametervalue2))
										{
											AD(ref d, t, "Camera Start Quat Y", t.camera_quat_y.ToString());
										}
										continue;
									case 5:
										if (CD(c, t.camera_quat_z, parametervalue2))
										{
											AD(ref d, t, "Camera Start Quat Z", t.camera_quat_z.ToString());
										}
										continue;
									case 6:
										if (CD(c, t.camera_quat_a, parametervalue2))
										{
											AD(ref d, t, "Camera Start Quat W", t.camera_quat_a.ToString());
										}
										continue;
									case 7:
										if (CD(c, t.camera_target_pos_x, parametervalue2))
										{
											AD(ref d, t, "Camera Target Pos X", t.camera_target_pos_x.ToString());
										}
										continue;
									case 8:
										if (CD(c, t.camera_target_pos_y, parametervalue2))
										{
											AD(ref d, t, "Camera Target Pos Y", t.camera_target_pos_y.ToString());
										}
										continue;
									case 9:
										if (CD(c, t.camera_target_pos_z, parametervalue2))
										{
											AD(ref d, t, "Camera Target Pos Z", t.camera_target_pos_z.ToString());
										}
										continue;
									case 10:
										if (CD(c, t.camera_target_quat_x, parametervalue2))
										{
											AD(ref d, t, "Camera Target Quat X", t.camera_target_quat_x.ToString());
										}
										continue;
									case 11:
										if (CD(c, t.camera_target_quat_y, parametervalue2))
										{
											AD(ref d, t, "Camera Target Quat Y", t.camera_target_quat_y.ToString());
										}
										continue;
									case 12:
										if (CD(c, t.camera_target_quat_z, parametervalue2))
										{
											AD(ref d, t, "Camera Target Quat Z", t.camera_target_quat_z.ToString());
										}
										continue;
									case 13:
										if (CD(c, t.camera_target_quat_a, parametervalue2))
										{
											AD(ref d, t, "Camera Target Quat W", t.camera_target_quat_a.ToString());
										}
										continue;
									case 14:
										if (CD(c, t.camera_rotate_angle, parametervalue2))
										{
											AD(ref d, t, "Camera Rotate Angle", t.camera_rotate_angle.ToString());
										}
										continue;
									case 15:
										if (CD(c, t.camera_take_seconds, parametervalue2))
										{
											AD(ref d, t, "Camera Take Seconds", t.camera_take_seconds.ToString());
										}
										continue;
									case 16:
										if (CD(c, t.camera_rotate_axis, parametervalue2))
										{
											AD(ref d, t, "Camera Rotate Axis", t.camera_rotate_axis.ToString());
										}
										continue;
									}
								}
								long num29 = num15 - 10085000;
								if ((ulong)num29 > 5uL)
								{
									continue;
								}
								switch ((int)num29)
								{
								case 0:
									if (CD(c, t.m_tmAbsFailTime.year, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5000), t.m_tmAbsFailTime.year.ToString());
									}
									break;
								case 1:
									if (CD(c, t.m_tmAbsFailTime.month, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5001), t.m_tmAbsFailTime.month.ToString());
									}
									break;
								case 2:
									if (CD(c, t.m_tmAbsFailTime.day, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5002), t.m_tmAbsFailTime.day.ToString());
									}
									break;
								case 3:
									if (CD(c, t.m_tmAbsFailTime.hour, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5003), t.m_tmAbsFailTime.hour.ToString());
									}
									break;
								case 4:
									if (CD(c, t.m_tmAbsFailTime.min, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5004), t.m_tmAbsFailTime.min.ToString());
									}
									break;
								case 5:
									if (CD(c, t.m_tmAbsFailTime.wday, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5005), t.m_tmAbsFailTime.wday.ToString());
									}
									break;
								}
								continue;
							}
							long num30 = num15 - 10545017;
							if ((ulong)num30 <= 2uL)
							{
								switch ((int)num30)
								{
								case 0:
								{
									for (int num32 = 0; num32 < t.m_plChangeKey.Length; num32++)
									{
										if (CD(c, t.m_plChangeKey[num32], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1054, appendsymbols: true) + " " + GlobalProgramData.TX(5017), t.m_plChangeKey[num32].ToString());
										}
									}
									continue;
								}
								case 1:
								{
									for (int num33 = 0; num33 < t.m_plChangeKeyValue.Length; num33++)
									{
										if (CD(c, t.m_plChangeKeyValue[num33], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1054, appendsymbols: true) + " " + GlobalProgramData.TX(5018), t.m_plChangeKeyValue[num33].ToString());
										}
									}
									continue;
								}
								case 2:
								{
									for (int num31 = 0; num31 < t.m_pbChangeType.Length; num31++)
									{
										if (CD(c, Convert.ToInt32(t.m_pbChangeType[num31]), parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1054, appendsymbols: true) + " " + GlobalProgramData.TX(5019), Convert.ToInt32(t.m_pbChangeType[num31]).ToString());
										}
									}
									continue;
								}
								}
							}
							if (num15 != 10695021)
							{
								continue;
							}
							for (int num34 = 0; num34 < t.m_pPQExpArr.Length; num34++)
							{
								for (int num35 = 0; num35 < 64; num35++)
								{
									if (CD(c, t.m_pPQExpArr[num34][num35].type, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1069, appendsymbols: true) + " " + GlobalProgramData.TX(5021) + (num35 + 1), t.m_pPQExpArr[num34][num35].type.ToString());
									}
								}
							}
							continue;
						}
						if (num15 <= 11025031)
						{
							if (num15 <= 10725026)
							{
								if (num15 != 10695022)
								{
									long num36 = num15 - 10725023;
									if ((ulong)num36 > 3uL)
									{
										continue;
									}
									switch ((int)num36)
									{
									case 0:
									{
										for (int num40 = 0; num40 < t.m_MonstersContrib.Length; num40++)
										{
											if (CD(c, t.m_MonstersContrib[num40].m_ulMonsterTemplId, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5023), t.m_MonstersContrib[num40].m_ulMonsterTemplId.ToString());
											}
										}
										break;
									}
									case 1:
									{
										for (int num38 = 0; num38 < t.m_MonstersContrib.Length; num38++)
										{
											if (CD(c, t.m_MonstersContrib[num38].m_iWholeContrib, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5024), mConvert.Int32ToString(t.m_MonstersContrib[num38].m_iWholeContrib));
											}
										}
										break;
									}
									case 2:
									{
										for (int num39 = 0; num39 < t.m_MonstersContrib.Length; num39++)
										{
											if (CD(c, t.m_MonstersContrib[num39].m_iShareContrib, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5025), mConvert.Int32ToString(t.m_MonstersContrib[num39].m_iShareContrib));
											}
										}
										break;
									}
									case 3:
									{
										for (int num37 = 0; num37 < t.m_MonstersContrib.Length; num37++)
										{
											if (CD(c, t.m_MonstersContrib[num37].m_iPersonalWholeContrib, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5026), mConvert.Int32ToString(t.m_MonstersContrib[num37].m_iPersonalWholeContrib));
											}
										}
										break;
									}
									}
									continue;
								}
								for (int num41 = 0; num41 < t.m_pPQExpArr.Length; num41++)
								{
									for (int num42 = 0; num42 < 64; num42++)
									{
										if (CD(c, t.m_pPQExpArr[num41][num42].value, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1069, appendsymbols: true) + " " + GlobalProgramData.TX(5022) + (num42 + 1), t.m_pPQExpArr[num41][num42].value.ToString());
										}
									}
								}
								continue;
							}
							long num43 = num15 - 10995027;
							if ((ulong)num43 <= 4uL)
							{
								switch ((int)num43)
								{
								case 0:
								{
									for (int num47 = 0; num47 < t.m_PremItems.Length; num47++)
									{
										if (CD(c, t.m_PremItems[num47].m_ulItemTemplId, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5027), t.m_PremItems[num47].m_ulItemTemplId.ToString());
										}
									}
									continue;
								}
								case 2:
								{
									for (int num45 = 0; num45 < t.m_PremItems.Length; num45++)
									{
										if (CD(c, t.m_PremItems[num45].m_ulItemNum, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5029), mConvert.Int32ToString(t.m_PremItems[num45].m_ulItemNum));
										}
									}
									continue;
								}
								case 3:
								{
									for (int num46 = 0; num46 < t.m_PremItems.Length; num46++)
									{
										if (CD(c, t.m_PremItems[num46].m_fProb, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5030), t.m_PremItems[num46].m_fProb.ToString(GlobalProgramData.ProbValueFormat));
										}
									}
									continue;
								}
								case 4:
								{
									for (int num44 = 0; num44 < t.m_PremItems.Length; num44++)
									{
										if (CD(c, (uint)t.m_PremItems[num44].m_lPeriod, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5031), mConvert.SecondsToString(t.m_PremItems[num44].m_lPeriod));
										}
									}
									continue;
								}
								case 1:
									continue;
								}
							}
							long num48 = num15 - 11025027;
							if ((ulong)num48 > 4uL)
							{
								continue;
							}
							switch ((int)num48)
							{
							case 0:
							{
								for (int num52 = 0; num52 < t.m_GivenItems.Length; num52++)
								{
									if (CD(c, t.m_GivenItems[num52].m_ulItemTemplId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5027), t.m_GivenItems[num52].m_ulItemTemplId.ToString());
									}
								}
								break;
							}
							case 2:
							{
								for (int num50 = 0; num50 < t.m_GivenItems.Length; num50++)
								{
									if (CD(c, t.m_GivenItems[num50].m_ulItemNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5029), mConvert.Int32ToString(t.m_GivenItems[num50].m_ulItemNum));
									}
								}
								break;
							}
							case 3:
							{
								for (int num51 = 0; num51 < t.m_GivenItems.Length; num51++)
								{
									if (CD(c, t.m_GivenItems[num51].m_fProb, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5030), t.m_GivenItems[num51].m_fProb.ToString(GlobalProgramData.ProbValueFormat));
									}
								}
								break;
							}
							case 4:
							{
								for (int num49 = 0; num49 < t.m_GivenItems.Length; num49++)
								{
									if (CD(c, (uint)t.m_GivenItems[num49].m_lPeriod, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5031), mConvert.SecondsToString(t.m_GivenItems[num49].m_lPeriod, 1));
									}
								}
								break;
							}
							}
							continue;
						}
						if (num15 <= 11105102)
						{
							switch (num15)
							{
							case 11105101L:
							{
								for (int num54 = 0; num54 < t.m_usPremise_Tasks_Space.Length; num54++)
								{
									if (CD(c, t.m_usPremise_Tasks_Space[num54], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1110, appendsymbols: true) + " " + GlobalProgramData.TX(5101), t.m_usPremise_Tasks_Space[num54].ToString());
									}
								}
								break;
							}
							case 11105102L:
							{
								for (int num53 = 0; num53 < t.m_ulPremise_Tasks.Length; num53++)
								{
									if (CD(c, t.m_ulPremise_Tasks[num53], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1110, appendsymbols: true) + " " + GlobalProgramData.TX(5102), t.m_ulPremise_Tasks[num53].ToString());
									}
								}
								break;
							}
							}
							continue;
						}
						long num55 = num15 - 11545000;
						if ((ulong)num55 <= 5uL)
						{
							switch ((int)num55)
							{
							case 0:
								if (CD(c, t.m_tmCharEndTime.year, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5000), t.m_tmCharEndTime.year.ToString());
								}
								continue;
							case 1:
								if (CD(c, t.m_tmCharEndTime.month, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5001), t.m_tmCharEndTime.month.ToString());
								}
								continue;
							case 2:
								if (CD(c, t.m_tmCharEndTime.day, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5002), t.m_tmCharEndTime.day.ToString());
								}
								continue;
							case 3:
								if (CD(c, t.m_tmCharEndTime.hour, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5003), t.m_tmCharEndTime.hour.ToString());
								}
								continue;
							case 4:
								if (CD(c, t.m_tmCharEndTime.min, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5004), t.m_tmCharEndTime.min.ToString());
								}
								continue;
							case 5:
								if (CD(c, t.m_tmCharEndTime.wday, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5005), t.m_tmCharEndTime.wday.ToString());
								}
								continue;
							}
						}
						if (num15 != 11585101)
						{
							continue;
						}
						for (int num56 = 0; num56 < t.m_usMutexTasksSpace.Length; num56++)
						{
							if (CD(c, t.m_usMutexTasksSpace[num56], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1158, appendsymbols: true) + " " + GlobalProgramData.TX(5101), t.m_usMutexTasksSpace[num56].ToString());
							}
						}
						continue;
					}
					if (num15 <= 12405056)
					{
						if (num15 <= 11835103)
						{
							if (num15 != 11585102)
							{
								long num57 = num15 - 11835032;
								if ((ulong)num57 <= 8uL)
								{
									switch ((int)num57)
									{
									case 0:
									{
										for (int num59 = 0; num59 < t.m_TeamMemsWanted.Length; num59++)
										{
											if (CD(c, t.m_TeamMemsWanted[num59].m_ulLevelMin, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5032), t.m_TeamMemsWanted[num59].m_ulLevelMin.ToString());
											}
										}
										continue;
									}
									case 1:
									{
										for (int num63 = 0; num63 < t.m_TeamMemsWanted.Length; num63++)
										{
											if (CD(c, t.m_TeamMemsWanted[num63].m_ulLevelMax, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5033), t.m_TeamMemsWanted[num63].m_ulLevelMax.ToString());
											}
										}
										continue;
									}
									case 2:
									{
										for (int num65 = 0; num65 < t.m_TeamMemsWanted.Length; num65++)
										{
											if (CD(c, t.m_TeamMemsWanted[num65].m_ulRace, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5034), t.m_TeamMemsWanted[num65].m_ulRace.ToString());
											}
										}
										continue;
									}
									case 3:
									{
										for (int num61 = 0; num61 < t.m_TeamMemsWanted.Length; num61++)
										{
											if (CD(c, t.m_TeamMemsWanted[num61].m_ulOccupation, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5035), t.m_TeamMemsWanted[num61].m_ulOccupation.ToString());
											}
										}
										continue;
									}
									case 4:
									{
										for (int num66 = 0; num66 < t.m_TeamMemsWanted.Length; num66++)
										{
											if (CD(c, t.m_TeamMemsWanted[num66].m_ulGender, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5036), t.m_TeamMemsWanted[num66].m_ulGender.ToString());
											}
										}
										continue;
									}
									case 5:
									{
										for (int num64 = 0; num64 < t.m_TeamMemsWanted.Length; num64++)
										{
											if (CD(c, t.m_TeamMemsWanted[num64].m_ulMinCount, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5037), t.m_TeamMemsWanted[num64].m_ulMinCount.ToString());
											}
										}
										continue;
									}
									case 6:
									{
										for (int num62 = 0; num62 < t.m_TeamMemsWanted.Length; num62++)
										{
											if (CD(c, t.m_TeamMemsWanted[num62].m_ulMaxCount, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5038), t.m_TeamMemsWanted[num62].m_ulMaxCount.ToString());
											}
										}
										continue;
									}
									case 7:
									{
										for (int num60 = 0; num60 < t.m_TeamMemsWanted.Length; num60++)
										{
											if (CD(c, t.m_TeamMemsWanted[num60].m_ulTask, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5039), t.m_TeamMemsWanted[num60].m_ulTask.ToString());
											}
										}
										continue;
									}
									case 8:
									{
										for (int num58 = 0; num58 < t.m_TeamMemsWanted.Length; num58++)
										{
											if (CD(c, t.m_TeamMemsWanted[num58].m_iForce, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5040), t.m_TeamMemsWanted[num58].m_iForce.ToString());
											}
										}
										continue;
									}
									}
								}
								if (num15 != 11835103)
								{
									continue;
								}
								for (int num67 = 0; num67 < t.m_TeamMemsWanted.Length; num67++)
								{
									if (CD(c, t.m_TeamMemsWanted[num67].TeamMemTaskSpace, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5103), t.m_TeamMemsWanted[num67].TeamMemTaskSpace.ToString());
									}
								}
								continue;
							}
							for (int num68 = 0; num68 < t.m_ulMutexTasks.Length; num68++)
							{
								if (CD(c, t.m_ulMutexTasks[num68], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1158, appendsymbols: true) + " " + GlobalProgramData.TX(5102), t.m_ulMutexTasks[num68].ToString());
								}
							}
							continue;
						}
						if (num15 <= 11885045)
						{
							long num69 = num15 - 11875041;
							if ((ulong)num69 <= 4uL)
							{
								switch ((int)num69)
								{
								case 0:
									if (CD(c, t.m_Prem1KeyValue.nLeftType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prem1KeyValue.nLeftType.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_Prem1KeyValue.lLeftNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prem1KeyValue.lLeftNum.ToString());
									}
									continue;
								case 2:
									if (CD(c, t.m_Prem1KeyValue.nCompOper, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prem1KeyValue.nCompOper.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_Prem1KeyValue.nRightType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prem1KeyValue.nRightType.ToString());
									}
									continue;
								case 4:
									if (CD(c, t.m_Prem1KeyValue.lRightNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prem1KeyValue.lRightNum.ToString());
									}
									continue;
								}
							}
							long num70 = num15 - 11885041;
							if ((ulong)num70 > 4uL)
							{
								continue;
							}
							switch ((int)num70)
							{
							case 0:
								if (CD(c, t.m_Prem2KeyValue.nLeftType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prem2KeyValue.nLeftType.ToString());
								}
								break;
							case 1:
								if (CD(c, t.m_Prem2KeyValue.lLeftNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prem2KeyValue.lLeftNum.ToString());
								}
								break;
							case 2:
								if (CD(c, t.m_Prem2KeyValue.nCompOper, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prem2KeyValue.nCompOper.ToString());
								}
								break;
							case 3:
								if (CD(c, t.m_Prem2KeyValue.nRightType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prem2KeyValue.nRightType.ToString());
								}
								break;
							case 4:
								if (CD(c, t.m_Prem2KeyValue.lRightNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prem2KeyValue.lRightNum.ToString());
								}
								break;
							}
							continue;
						}
						if (num15 != 12075046)
						{
							long num71 = num15 - 12405047;
							if ((ulong)num71 > 9uL)
							{
								continue;
							}
							switch ((int)num71)
							{
							case 0:
							{
								for (int num73 = 0; num73 < t.m_PlayerWanted.Length; num73++)
								{
									if (CD(c, t.m_PlayerWanted[num73].m_ulPlayerNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5047), mConvert.Int32ToString(t.m_PlayerWanted[num73].m_ulPlayerNum));
									}
								}
								break;
							}
							case 1:
							{
								for (int num77 = 0; num77 < t.m_PlayerWanted.Length; num77++)
								{
									if (CD(c, t.m_PlayerWanted[num77].m_ulDropItemId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5048), t.m_PlayerWanted[num77].m_ulDropItemId.ToString());
									}
								}
								break;
							}
							case 2:
							{
								for (int num79 = 0; num79 < t.m_PlayerWanted.Length; num79++)
								{
									if (CD(c, t.m_PlayerWanted[num79].m_ulDropItemCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5049), mConvert.Int32ToString(t.m_PlayerWanted[num79].m_ulDropItemCount));
									}
								}
								break;
							}
							case 4:
							{
								for (int num75 = 0; num75 < t.m_PlayerWanted.Length; num75++)
								{
									if (CD(c, t.m_PlayerWanted[num75].m_fDropProb, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5051), t.m_PlayerWanted[num75].m_fDropProb.ToString(GlobalProgramData.ProbValueFormat));
									}
								}
								break;
							}
							case 5:
							{
								for (int num80 = 0; num80 < t.m_PlayerWanted.Length; num80++)
								{
									if (CD(c, t.m_PlayerWanted[num80].m_Requirements.m_ulOccupations, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5052), t.m_PlayerWanted[num80].m_Requirements.m_ulOccupations.ToString());
									}
								}
								break;
							}
							case 6:
							{
								for (int num78 = 0; num78 < t.m_PlayerWanted.Length; num78++)
								{
									if (CD(c, t.m_PlayerWanted[num78].m_Requirements.m_iMinLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5053), t.m_PlayerWanted[num78].m_Requirements.m_iMinLevel.ToString());
									}
								}
								break;
							}
							case 7:
							{
								for (int num76 = 0; num76 < t.m_PlayerWanted.Length; num76++)
								{
									if (CD(c, t.m_PlayerWanted[num76].m_Requirements.m_iMaxLevel, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5054), t.m_PlayerWanted[num76].m_Requirements.m_iMaxLevel.ToString());
									}
								}
								break;
							}
							case 8:
							{
								for (int num74 = 0; num74 < t.m_PlayerWanted.Length; num74++)
								{
									if (CD(c, t.m_PlayerWanted[num74].m_Requirements.m_iGender, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5055), t.m_PlayerWanted[num74].m_Requirements.m_iGender.ToString());
									}
								}
								break;
							}
							case 9:
							{
								for (int num72 = 0; num72 < t.m_PlayerWanted.Length; num72++)
								{
									if (CD(c, t.m_PlayerWanted[num72].m_Requirements.m_iForce, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5056), t.m_PlayerWanted[num72].m_Requirements.m_iForce.ToString());
									}
								}
								break;
							}
							}
							continue;
						}
						for (int num81 = 0; num81 < t.m_PremTitles.Length; num81++)
						{
							if (CD(c, t.m_PremTitles[num81], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1207, appendsymbols: true) + " " + GlobalProgramData.TX(5046), t.m_PremTitles[num81].ToString());
							}
						}
						continue;
					}
					if (num15 <= 12615045)
					{
						if (num15 <= 12415065)
						{
							long num82 = num15 - 12405088;
							if ((ulong)num82 <= 2uL)
							{
								switch ((int)num82)
								{
								case 0:
								{
									for (int num84 = 0; num84 < t.m_PlayerWanted.Length; num84++)
									{
										if (CD(c, (int)t.m_PlayerWanted[num84].m_Requirements.ModelType[0], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5088), t.m_PlayerWanted[num84].m_Requirements.ModelType[0].ToString());
										}
									}
									continue;
								}
								case 1:
								{
									for (int num85 = 0; num85 < t.m_PlayerWanted.Length; num85++)
									{
										if (CD(c, (int)t.m_PlayerWanted[num85].m_Requirements.ModelType[1], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5089), t.m_PlayerWanted[num85].m_Requirements.ModelType[1].ToString());
										}
									}
									continue;
								}
								case 2:
								{
									for (int num83 = 0; num83 < t.m_PlayerWanted.Length; num83++)
									{
										if (CD(c, (int)t.m_PlayerWanted[num83].m_Requirements.ModelType[2], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5090), t.m_PlayerWanted[num83].m_Requirements.ModelType[2].ToString());
										}
									}
									continue;
								}
								}
							}
							long num86 = num15 - 12415057;
							if ((ulong)num86 > 8uL)
							{
								continue;
							}
							switch ((int)num86)
							{
							case 0:
							{
								for (int num92 = 0; num92 < t.m_MonsterWanted.Length; num92++)
								{
									if (CD(c, t.m_MonsterWanted[num92].m_ulMonsterTemplId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5057), t.m_MonsterWanted[num92].m_ulMonsterTemplId.ToString());
									}
								}
								break;
							}
							case 1:
							{
								for (int num88 = 0; num88 < t.m_MonsterWanted.Length; num88++)
								{
									if (CD(c, t.m_MonsterWanted[num88].m_ulMonsterNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5058), mConvert.Int32ToString(t.m_MonsterWanted[num88].m_ulMonsterNum));
									}
								}
								break;
							}
							case 2:
							{
								for (int num90 = 0; num90 < t.m_MonsterWanted.Length; num90++)
								{
									if (CD(c, t.m_MonsterWanted[num90].m_ulDropItemId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5059), t.m_MonsterWanted[num90].m_ulDropItemId.ToString());
									}
								}
								break;
							}
							case 3:
							{
								for (int num93 = 0; num93 < t.m_MonsterWanted.Length; num93++)
								{
									if (CD(c, t.m_MonsterWanted[num93].m_ulDropItemCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5060), mConvert.Int32ToString(t.m_MonsterWanted[num93].m_ulDropItemCount));
									}
								}
								break;
							}
							case 5:
							{
								for (int num91 = 0; num91 < t.m_MonsterWanted.Length; num91++)
								{
									if (CD(c, t.m_MonsterWanted[num91].m_fDropProb, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5062), t.m_MonsterWanted[num91].m_fDropProb.ToString(GlobalProgramData.ProbValueFormat));
									}
								}
								break;
							}
							case 7:
							{
								for (int num89 = 0; num89 < t.m_MonsterWanted.Length; num89++)
								{
									if (CD(c, t.m_MonsterWanted[num89].m_iDPH, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5064), t.m_MonsterWanted[num89].m_iDPH.ToString());
									}
								}
								break;
							}
							case 8:
							{
								for (int num87 = 0; num87 < t.m_MonsterWanted.Length; num87++)
								{
									if (CD(c, t.m_MonsterWanted[num87].m_iDPS, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5065), t.m_MonsterWanted[num87].m_iDPS.ToString());
									}
								}
								break;
							}
							}
							continue;
						}
						long num94 = num15 - 12425027;
						if ((ulong)num94 <= 4uL)
						{
							switch ((int)num94)
							{
							case 0:
							{
								for (int num98 = 0; num98 < t.m_ItemsWanted.Length; num98++)
								{
									if (CD(c, t.m_ItemsWanted[num98].m_ulItemTemplId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5027), t.m_ItemsWanted[num98].m_ulItemTemplId.ToString());
									}
								}
								continue;
							}
							case 2:
							{
								for (int num96 = 0; num96 < t.m_ItemsWanted.Length; num96++)
								{
									if (CD(c, t.m_ItemsWanted[num96].m_ulItemNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5029), mConvert.Int32ToString(t.m_ItemsWanted[num96].m_ulItemNum));
									}
								}
								continue;
							}
							case 3:
							{
								for (int num97 = 0; num97 < t.m_ItemsWanted.Length; num97++)
								{
									if (CD(c, t.m_ItemsWanted[num97].m_fProb, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5030), t.m_ItemsWanted[num97].m_fProb.ToString(GlobalProgramData.ProbValueFormat));
									}
								}
								continue;
							}
							case 4:
							{
								for (int num95 = 0; num95 < t.m_ItemsWanted.Length; num95++)
								{
									if (CD(c, t.m_ItemsWanted[num95].m_lPeriod, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5031), mConvert.SecondsToString(t.m_ItemsWanted[num95].m_lPeriod));
									}
								}
								continue;
							}
							case 1:
								continue;
							}
						}
						long num99 = num15 - 12615041;
						if ((ulong)num99 > 4uL)
						{
							continue;
						}
						switch ((int)num99)
						{
						case 0:
							if (CD(c, t.m_Fin1KeyValue.nLeftType, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Fin1KeyValue.nLeftType.ToString());
							}
							break;
						case 1:
							if (CD(c, t.m_Fin1KeyValue.lLeftNum, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Fin1KeyValue.lLeftNum.ToString());
							}
							break;
						case 2:
							if (CD(c, t.m_Fin1KeyValue.nCompOper, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Fin1KeyValue.nCompOper.ToString());
							}
							break;
						case 3:
							if (CD(c, t.m_Fin1KeyValue.nRightType, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Fin1KeyValue.nRightType.ToString());
							}
							break;
						case 4:
							if (CD(c, t.m_Fin1KeyValue.lRightNum, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Fin1KeyValue.lRightNum.ToString());
							}
							break;
						}
						continue;
					}
					if (num15 <= 12635021)
					{
						long num100 = num15 - 12625041;
						if ((ulong)num100 <= 4uL)
						{
							switch ((int)num100)
							{
							case 0:
								if (CD(c, t.m_Fin2KeyValue.nLeftType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Fin2KeyValue.nLeftType.ToString());
								}
								continue;
							case 1:
								if (CD(c, t.m_Fin2KeyValue.lLeftNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Fin2KeyValue.lLeftNum.ToString());
								}
								continue;
							case 2:
								if (CD(c, t.m_Fin2KeyValue.nCompOper, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Fin2KeyValue.nCompOper.ToString());
								}
								continue;
							case 3:
								if (CD(c, t.m_Fin2KeyValue.nRightType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Fin2KeyValue.nRightType.ToString());
								}
								continue;
							case 4:
								if (CD(c, t.m_Fin2KeyValue.lRightNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Fin2KeyValue.lRightNum.ToString());
								}
								continue;
							}
						}
						if (num15 != 12635021)
						{
							continue;
						}
						for (int num101 = 0; num101 < t.m_pExpArr.Length; num101++)
						{
							for (int num102 = 0; num102 < 64; num102++)
							{
								if (CD(c, t.m_pExpArr[num101][num102].type, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1263, appendsymbols: true) + " " + GlobalProgramData.TX(5021) + (num102 + 1), t.m_pExpArr[num101][num102].type.ToString());
								}
							}
						}
						continue;
					}
					switch (num15)
					{
					case 12635022L:
					{
						for (int num104 = 0; num104 < t.m_pExpArr.Length; num104++)
						{
							for (int num105 = 0; num105 < 64; num105++)
							{
								if (CD(c, t.m_pExpArr[num104][num105].value, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1263, appendsymbols: true) + " " + GlobalProgramData.TX(5022) + (num105 + 1), t.m_pExpArr[num104][num105].value.ToString());
								}
							}
						}
						break;
					}
					case 12745068L:
					{
						for (int num103 = 0; num103 < t.m_HomeItemsWanted.Length; num103++)
						{
							if (CD(c, t.m_HomeItemsWanted[num103].m_ulHomeItemTid, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1274, appendsymbols: true) + " " + GlobalProgramData.TX(5068), t.m_HomeItemsWanted[num103].m_ulHomeItemTid.ToString());
							}
						}
						break;
					}
					}
					continue;
				}
				if (num15 <= 18085100)
				{
					if (num15 <= 13715045)
					{
						if (num15 <= 12935096)
						{
							switch (num15)
							{
							case 12745069L:
							{
								for (int num111 = 0; num111 < t.m_HomeItemsWanted.Length; num111++)
								{
									if (CD(c, t.m_HomeItemsWanted[num111].m_ulHomeItemCount, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1274, appendsymbols: true) + " " + GlobalProgramData.TX(5069), mConvert.Int32ToString(t.m_HomeItemsWanted[num111].m_ulHomeItemCount));
									}
								}
								break;
							}
							case 12915091L:
							{
								for (int num107 = 0; num107 < t.TaskEventMonsterData.Length; num107++)
								{
									if (CD(c, t.TaskEventMonsterData[num107].Id, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1291, appendsymbols: true) + " " + GlobalProgramData.TX(5091), t.TaskEventMonsterData[num107].Id.ToString());
									}
								}
								break;
							}
							case 12915092L:
							{
								for (int num109 = 0; num109 < t.TaskEventMonsterData.Length; num109++)
								{
									if (CD(c, t.TaskEventMonsterData[num109].Value, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1291, appendsymbols: true) + " " + GlobalProgramData.TX(5092), t.TaskEventMonsterData[num109].Value.ToString());
									}
								}
								break;
							}
							case 12925093L:
							{
								for (int num112 = 0; num112 < t.TaskEventMineData.Length; num112++)
								{
									if (CD(c, t.TaskEventMineData[num112].Id, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1292, appendsymbols: true) + " " + GlobalProgramData.TX(5093), t.TaskEventMineData[num112].Id.ToString());
									}
								}
								break;
							}
							case 12925094L:
							{
								for (int num110 = 0; num110 < t.TaskEventMineData.Length; num110++)
								{
									if (CD(c, t.TaskEventMineData[num110].Value, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1292, appendsymbols: true) + " " + GlobalProgramData.TX(5094), t.TaskEventMineData[num110].Value.ToString());
									}
								}
								break;
							}
							case 12935095L:
							{
								for (int num108 = 0; num108 < t.TaskEventTaskData.Length; num108++)
								{
									if (CD(c, t.TaskEventTaskData[num108].Id, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1293, appendsymbols: true) + " " + GlobalProgramData.TX(5095), t.TaskEventTaskData[num108].Id.ToString());
									}
								}
								break;
							}
							case 12935096L:
							{
								for (int num106 = 0; num106 < t.TaskEventTaskData.Length; num106++)
								{
									if (CD(c, t.TaskEventTaskData[num106].Value, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1293, appendsymbols: true) + " " + GlobalProgramData.TX(5096), t.TaskEventTaskData[num106].Value.ToString());
									}
								}
								break;
							}
							}
							continue;
						}
						if (num15 <= 13505005)
						{
							if (num15 <= 13335102)
							{
								switch (num15)
								{
								case 13335101L:
								{
									for (int num114 = 0; num114 < t.m_usNeededTasksSpace.Length; num114++)
									{
										if (CD(c, t.m_usNeededTasksSpace[num114], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1333, appendsymbols: true) + " " + GlobalProgramData.TX(5101), t.m_usNeededTasksSpace[num114].ToString());
										}
									}
									break;
								}
								case 13335102L:
								{
									for (int num113 = 0; num113 < t.m_ulNeededTasks.Length; num113++)
									{
										if (CD(c, t.m_ulNeededTasks[num113], parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1333, appendsymbols: true) + " " + GlobalProgramData.TX(5102), t.m_ulNeededTasks[num113].ToString());
										}
									}
									break;
								}
								}
								continue;
							}
							long num115 = num15 - 13485000;
							if ((ulong)num115 <= 5uL)
							{
								switch ((int)num115)
								{
								case 0:
									if (CD(c, t.m_tmNextFailTime.year, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5000), t.m_tmNextFailTime.year.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_tmNextFailTime.month, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5001), t.m_tmNextFailTime.month.ToString());
									}
									continue;
								case 2:
									if (CD(c, t.m_tmNextFailTime.day, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5002), t.m_tmNextFailTime.day.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_tmNextFailTime.hour, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5003), t.m_tmNextFailTime.hour.ToString());
									}
									continue;
								case 4:
									if (CD(c, t.m_tmNextFailTime.min, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5004), t.m_tmNextFailTime.min.ToString());
									}
									continue;
								case 5:
									if (CD(c, t.m_tmNextFailTime.wday, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5005), t.m_tmNextFailTime.wday.ToString());
									}
									continue;
								}
							}
							long num116 = num15 - 13505000;
							if ((ulong)num116 > 5uL)
							{
								continue;
							}
							switch ((int)num116)
							{
							case 0:
								if (CD(c, t.m_tmAvailFrequency.year, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5000), t.m_tmAvailFrequency.year.ToString());
								}
								break;
							case 1:
								if (CD(c, t.m_tmAvailFrequency.month, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5001), t.m_tmAvailFrequency.month.ToString());
								}
								break;
							case 2:
								if (CD(c, t.m_tmAvailFrequency.day, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5002), t.m_tmAvailFrequency.day.ToString());
								}
								break;
							case 3:
								if (CD(c, t.m_tmAvailFrequency.hour, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5003), t.m_tmAvailFrequency.hour.ToString());
								}
								break;
							case 4:
								if (CD(c, t.m_tmAvailFrequency.min, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5004), t.m_tmAvailFrequency.min.ToString());
								}
								break;
							case 5:
								if (CD(c, t.m_tmAvailFrequency.wday, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5005), t.m_tmAvailFrequency.wday.ToString());
								}
								break;
							}
							continue;
						}
						if (num15 <= 13555045)
						{
							long num117 = num15 - 13545041;
							if ((ulong)num117 <= 4uL)
							{
								switch ((int)num117)
								{
								case 0:
									if (CD(c, t.m_Prop1KeyValue.nLeftType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prop1KeyValue.nLeftType.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_Prop1KeyValue.lLeftNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prop1KeyValue.lLeftNum.ToString());
									}
									continue;
								case 2:
									if (CD(c, t.m_Prop1KeyValue.nCompOper, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prop1KeyValue.nCompOper.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_Prop1KeyValue.nRightType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prop1KeyValue.nRightType.ToString());
									}
									continue;
								case 4:
									if (CD(c, t.m_Prop1KeyValue.lRightNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prop1KeyValue.lRightNum.ToString());
									}
									continue;
								}
							}
							long num118 = num15 - 13555041;
							if ((ulong)num118 > 4uL)
							{
								continue;
							}
							switch ((int)num118)
							{
							case 0:
								if (CD(c, t.m_Prop2KeyValue.nLeftType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prop2KeyValue.nLeftType.ToString());
								}
								break;
							case 1:
								if (CD(c, t.m_Prop2KeyValue.lLeftNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prop2KeyValue.lLeftNum.ToString());
								}
								break;
							case 2:
								if (CD(c, t.m_Prop2KeyValue.nCompOper, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prop2KeyValue.nCompOper.ToString());
								}
								break;
							case 3:
								if (CD(c, t.m_Prop2KeyValue.nRightType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prop2KeyValue.nRightType.ToString());
								}
								break;
							case 4:
								if (CD(c, t.m_Prop2KeyValue.lRightNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prop2KeyValue.lRightNum.ToString());
								}
								break;
							}
							continue;
						}
						long num119 = num15 - 13675107;
						if ((ulong)num119 <= 2uL)
						{
							switch ((int)num119)
							{
							case 0:
							{
								for (int num121 = 0; num121 < t.m_plPersonChangeKey.Length; num121++)
								{
									if (CD(c, t.m_plPersonChangeKey[num121], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1367, appendsymbols: true) + " " + GlobalProgramData.TX(5107), t.m_plPersonChangeKey[num121].ToString());
									}
								}
								continue;
							}
							case 1:
							{
								for (int num122 = 0; num122 < t.m_plPersonChangeKeyValue.Length; num122++)
								{
									if (CD(c, t.m_plPersonChangeKeyValue[num122], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1367, appendsymbols: true) + " " + GlobalProgramData.TX(5108), t.m_plPersonChangeKeyValue[num122].ToString());
									}
								}
								continue;
							}
							case 2:
							{
								for (int num120 = 0; num120 < t.m_pbPersonChangeType.Length; num120++)
								{
									if (CD(c, Convert.ToInt32(t.m_pbPersonChangeType[num120]), parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1367, appendsymbols: true) + " " + GlobalProgramData.TX(5109), Convert.ToInt32(t.m_pbPersonChangeType[num120]).ToString());
									}
								}
								continue;
							}
							}
						}
						long num123 = num15 - 13715041;
						if ((ulong)num123 > 4uL)
						{
							continue;
						}
						switch ((int)num123)
						{
						case 0:
							if (CD(c, t.m_Prem1PersonKeyValue.nLeftType, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prem1PersonKeyValue.nLeftType.ToString());
							}
							break;
						case 1:
							if (CD(c, t.m_Prem1PersonKeyValue.lLeftNum, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prem1PersonKeyValue.lLeftNum.ToString());
							}
							break;
						case 2:
							if (CD(c, t.m_Prem1PersonKeyValue.nCompOper, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prem1PersonKeyValue.nCompOper.ToString());
							}
							break;
						case 3:
							if (CD(c, t.m_Prem1PersonKeyValue.nRightType, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prem1PersonKeyValue.nRightType.ToString());
							}
							break;
						case 4:
							if (CD(c, t.m_Prem1PersonKeyValue.lRightNum, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prem1PersonKeyValue.lRightNum.ToString());
							}
							break;
						}
						continue;
					}
					if (num15 <= 13875045)
					{
						if (num15 <= 13765045)
						{
							long num124 = num15 - 13725041;
							if ((ulong)num124 <= 4uL)
							{
								switch ((int)num124)
								{
								case 0:
									if (CD(c, t.m_Prem2PersonKeyValue.nLeftType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prem2PersonKeyValue.nLeftType.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_Prem2PersonKeyValue.lLeftNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prem2PersonKeyValue.lLeftNum.ToString());
									}
									continue;
								case 2:
									if (CD(c, t.m_Prem2PersonKeyValue.nCompOper, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prem2PersonKeyValue.nCompOper.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_Prem2PersonKeyValue.nRightType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prem2PersonKeyValue.nRightType.ToString());
									}
									continue;
								case 4:
									if (CD(c, t.m_Prem2PersonKeyValue.lRightNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prem2PersonKeyValue.lRightNum.ToString());
									}
									continue;
								}
							}
							long num125 = num15 - 13755041;
							if ((ulong)num125 <= 4uL)
							{
								switch ((int)num125)
								{
								case 0:
									if (CD(c, t.m_Fin1PersonKeyValue.nLeftType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Fin1PersonKeyValue.nLeftType.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_Fin1PersonKeyValue.lLeftNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Fin1PersonKeyValue.lLeftNum.ToString());
									}
									continue;
								case 2:
									if (CD(c, t.m_Fin1PersonKeyValue.nCompOper, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Fin1PersonKeyValue.nCompOper.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_Fin1PersonKeyValue.nRightType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Fin1PersonKeyValue.nRightType.ToString());
									}
									continue;
								case 4:
									if (CD(c, t.m_Fin1PersonKeyValue.lRightNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Fin1PersonKeyValue.lRightNum.ToString());
									}
									continue;
								}
							}
							long num126 = num15 - 13765041;
							if ((ulong)num126 > 4uL)
							{
								continue;
							}
							switch ((int)num126)
							{
							case 0:
								if (CD(c, t.m_Fin2PersonKeyValue.nLeftType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Fin2PersonKeyValue.nLeftType.ToString());
								}
								break;
							case 1:
								if (CD(c, t.m_Fin2PersonKeyValue.lLeftNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Fin2PersonKeyValue.lLeftNum.ToString());
								}
								break;
							case 2:
								if (CD(c, t.m_Fin2PersonKeyValue.nCompOper, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Fin2PersonKeyValue.nCompOper.ToString());
								}
								break;
							case 3:
								if (CD(c, t.m_Fin2PersonKeyValue.nRightType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Fin2PersonKeyValue.nRightType.ToString());
								}
								break;
							case 4:
								if (CD(c, t.m_Fin2PersonKeyValue.lRightNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Fin2PersonKeyValue.lRightNum.ToString());
								}
								break;
							}
							continue;
						}
						if (num15 <= 13775022)
						{
							switch (num15)
							{
							case 13775021L:
							{
								for (int num129 = 0; num129 < t.PersonExpArr.Length; num129++)
								{
									for (int num130 = 0; num130 < 64; num130++)
									{
										if (CD(c, t.PersonExpArr[num129][num130].type, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1377, appendsymbols: true) + " " + GlobalProgramData.TX(5021) + (num130 + 1), t.PersonExpArr[num129][num130].type.ToString());
										}
									}
								}
								break;
							}
							case 13775022L:
							{
								for (int num127 = 0; num127 < t.PersonExpArr.Length; num127++)
								{
									for (int num128 = 0; num128 < 64; num128++)
									{
										if (CD(c, t.PersonExpArr[num127][num128].value, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(1377, appendsymbols: true) + " " + GlobalProgramData.TX(5022) + (num128 + 1), t.PersonExpArr[num127][num128].value.ToString());
										}
									}
								}
								break;
							}
							}
							continue;
						}
						long num131 = num15 - 13835081;
						if ((ulong)num131 <= 2uL)
						{
							switch ((int)num131)
							{
							case 0:
							{
								for (int num133 = 0; num133 < t.m_plHistoryChangeKey.Length; num133++)
								{
									if (CD(c, t.m_plHistoryChangeKey[num133], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1383, appendsymbols: true) + " " + GlobalProgramData.TX(5081), t.m_plHistoryChangeKey[num133].ToString());
									}
								}
								continue;
							}
							case 1:
							{
								for (int num134 = 0; num134 < t.m_plHistoryChangeKeyValue.Length; num134++)
								{
									if (CD(c, t.m_plHistoryChangeKeyValue[num134], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1383, appendsymbols: true) + " " + GlobalProgramData.TX(5082), t.m_plHistoryChangeKeyValue[num134].ToString());
									}
								}
								continue;
							}
							case 2:
							{
								for (int num132 = 0; num132 < t.m_pbHistoryChangeType.Length; num132++)
								{
									if (CD(c, Convert.ToInt32(t.m_pbHistoryChangeType[num132]), parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1383, appendsymbols: true) + " " + GlobalProgramData.TX(5083), Convert.ToInt32(t.m_pbHistoryChangeType[num132]).ToString());
									}
								}
								continue;
							}
							}
						}
						long num135 = num15 - 13875041;
						if ((ulong)num135 > 4uL)
						{
							continue;
						}
						switch ((int)num135)
						{
						case 0:
							if (CD(c, t.m_Prem1HistoryKeyValue.nLeftType, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prem1HistoryKeyValue.nLeftType.ToString());
							}
							break;
						case 1:
							if (CD(c, t.m_Prem1HistoryKeyValue.lLeftNum, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prem1HistoryKeyValue.lLeftNum.ToString());
							}
							break;
						case 2:
							if (CD(c, t.m_Prem1HistoryKeyValue.nCompOper, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prem1HistoryKeyValue.nCompOper.ToString());
							}
							break;
						case 3:
							if (CD(c, t.m_Prem1HistoryKeyValue.nRightType, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prem1HistoryKeyValue.nRightType.ToString());
							}
							break;
						case 4:
							if (CD(c, t.m_Prem1HistoryKeyValue.lRightNum, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prem1HistoryKeyValue.lRightNum.ToString());
							}
							break;
						}
						continue;
					}
					if (num15 <= 13935021)
					{
						if (num15 <= 13915045)
						{
							long num136 = num15 - 13885041;
							if ((ulong)num136 <= 4uL)
							{
								switch ((int)num136)
								{
								case 0:
									if (CD(c, t.m_Prem2HistoryKeyValue.nLeftType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prem2HistoryKeyValue.nLeftType.ToString());
									}
									continue;
								case 1:
									if (CD(c, t.m_Prem2HistoryKeyValue.lLeftNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prem2HistoryKeyValue.lLeftNum.ToString());
									}
									continue;
								case 2:
									if (CD(c, t.m_Prem2HistoryKeyValue.nCompOper, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prem2HistoryKeyValue.nCompOper.ToString());
									}
									continue;
								case 3:
									if (CD(c, t.m_Prem2HistoryKeyValue.nRightType, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prem2HistoryKeyValue.nRightType.ToString());
									}
									continue;
								case 4:
									if (CD(c, t.m_Prem2HistoryKeyValue.lRightNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prem2HistoryKeyValue.lRightNum.ToString());
									}
									continue;
								}
							}
							long num137 = num15 - 13915041;
							if ((ulong)num137 > 4uL)
							{
								continue;
							}
							switch ((int)num137)
							{
							case 0:
								if (CD(c, t.m_Fin1HistoryKeyValue.nLeftType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Fin1HistoryKeyValue.nLeftType.ToString());
								}
								break;
							case 1:
								if (CD(c, t.m_Fin1HistoryKeyValue.lLeftNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Fin1HistoryKeyValue.lLeftNum.ToString());
								}
								break;
							case 2:
								if (CD(c, t.m_Fin1HistoryKeyValue.nCompOper, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Fin1HistoryKeyValue.nCompOper.ToString());
								}
								break;
							case 3:
								if (CD(c, t.m_Fin1HistoryKeyValue.nRightType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Fin1HistoryKeyValue.nRightType.ToString());
								}
								break;
							case 4:
								if (CD(c, t.m_Fin1HistoryKeyValue.lRightNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Fin1HistoryKeyValue.lRightNum.ToString());
								}
								break;
							}
							continue;
						}
						long num138 = num15 - 13925041;
						if ((ulong)num138 <= 4uL)
						{
							switch ((int)num138)
							{
							case 0:
								if (CD(c, t.m_Fin2HistoryKeyValue.nLeftType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Fin2HistoryKeyValue.nLeftType.ToString());
								}
								continue;
							case 1:
								if (CD(c, t.m_Fin2HistoryKeyValue.lLeftNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Fin2HistoryKeyValue.lLeftNum.ToString());
								}
								continue;
							case 2:
								if (CD(c, t.m_Fin2HistoryKeyValue.nCompOper, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Fin2HistoryKeyValue.nCompOper.ToString());
								}
								continue;
							case 3:
								if (CD(c, t.m_Fin2HistoryKeyValue.nRightType, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Fin2HistoryKeyValue.nRightType.ToString());
								}
								continue;
							case 4:
								if (CD(c, t.m_Fin2HistoryKeyValue.lRightNum, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Fin2HistoryKeyValue.lRightNum.ToString());
								}
								continue;
							}
						}
						if (num15 != 13935021)
						{
							continue;
						}
						for (int num139 = 0; num139 < t.HistoryExpArr.Length; num139++)
						{
							for (int num140 = 0; num140 < 64; num140++)
							{
								if (CD(c, t.HistoryExpArr[num139][num140].type, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1393, appendsymbols: true) + " " + GlobalProgramData.TX(5021) + (num140 + 1), t.HistoryExpArr[num139][num140].type.ToString());
								}
							}
						}
						continue;
					}
					if (num15 <= 14455074)
					{
						if (num15 != 13935022)
						{
							long num141 = num15 - 14455071;
							if ((ulong)num141 > 3uL)
							{
								continue;
							}
							switch ((int)num141)
							{
							case 0:
							{
								for (int num145 = 0; num145 < t.m_ulPropSummonedMonsters; num145++)
								{
									if (CD(c, t.PropMonsterSummoned.m_Monsters[num145].m_ulMonsterTemplId, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5071), t.PropMonsterSummoned.m_Monsters[num145].m_ulMonsterTemplId.ToString());
									}
								}
								break;
							}
							case 1:
							{
								for (int num143 = 0; num143 < t.m_ulPropSummonedMonsters; num143++)
								{
									if (CD(c, t.PropMonsterSummoned.m_Monsters[num143].m_ulMonsterNum, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5072), mConvert.Int32ToString(t.PropMonsterSummoned.m_Monsters[num143].m_ulMonsterNum));
									}
								}
								break;
							}
							case 2:
							{
								for (int num144 = 0; num144 < t.m_ulPropSummonedMonsters; num144++)
								{
									if (CD(c, t.PropMonsterSummoned.m_Monsters[num144].m_fSummonProb, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5073), t.PropMonsterSummoned.m_Monsters[num144].m_fSummonProb.ToString(GlobalProgramData.ProbValueFormat));
									}
								}
								break;
							}
							case 3:
							{
								for (int num142 = 0; num142 < t.m_ulPropSummonedMonsters; num142++)
								{
									if (CD(c, t.PropMonsterSummoned.m_Monsters[num142].m_lPeriod, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5074), mConvert.SecondsToString(t.PropMonsterSummoned.m_Monsters[num142].m_lPeriod));
									}
								}
								break;
							}
							}
							continue;
						}
						for (int num146 = 0; num146 < t.HistoryExpArr.Length; num146++)
						{
							for (int num147 = 0; num147 < 64; num147++)
							{
								if (CD(c, t.HistoryExpArr[num146][num147].value, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1393, appendsymbols: true) + " " + GlobalProgramData.TX(5022) + (num147 + 1), t.HistoryExpArr[num146][num147].value.ToString());
								}
							}
						}
						continue;
					}
					switch (num15)
					{
					case 18045099L:
					{
						for (int num149 = 0; num149 < t.SpecialParameters.UseItemIDs.Length; num149++)
						{
							if (CD(c, t.SpecialParameters.UseItemIDs[num149], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1804, appendsymbols: true) + " " + GlobalProgramData.TX(5099), t.SpecialParameters.UseItemIDs[num149].ToString());
							}
						}
						break;
					}
					case 18085100L:
					{
						for (int num148 = 0; num148 < t.SpecialParameters.CompleteTaskIDs.Length; num148++)
						{
							if (CD(c, t.SpecialParameters.CompleteTaskIDs[num148], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(1808, appendsymbols: true) + " " + GlobalProgramData.TX(5100), t.SpecialParameters.CompleteTaskIDs[num148].ToString());
							}
						}
						break;
					}
					}
					continue;
				}
				if (num15 <= 60765016)
				{
					if (num15 <= 60745016)
					{
						if (num15 <= 60715010)
						{
							if (num15 != 18085101)
							{
								long num150 = num15 - 22415057;
								if ((ulong)num150 <= 8uL)
								{
									switch ((int)num150)
									{
									case 0:
									{
										for (int num156 = 0; num156 < t.m_MonsterUnwanted.Length; num156++)
										{
											if (CD(c, t.m_MonsterUnwanted[num156].m_ulMonsterTemplId, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5057), t.m_MonsterUnwanted[num156].m_ulMonsterTemplId.ToString());
											}
										}
										continue;
									}
									case 1:
									{
										for (int num152 = 0; num152 < t.m_MonsterUnwanted.Length; num152++)
										{
											if (CD(c, t.m_MonsterUnwanted[num152].m_ulMonsterNum, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5058), mConvert.Int32ToString(t.m_MonsterUnwanted[num152].m_ulMonsterNum));
											}
										}
										continue;
									}
									case 2:
									{
										for (int num154 = 0; num154 < t.m_MonsterUnwanted.Length; num154++)
										{
											if (CD(c, t.m_MonsterUnwanted[num154].m_ulDropItemId, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5059), t.m_MonsterUnwanted[num154].m_ulDropItemId.ToString());
											}
										}
										continue;
									}
									case 3:
									{
										for (int num157 = 0; num157 < t.m_MonsterUnwanted.Length; num157++)
										{
											if (CD(c, t.m_MonsterUnwanted[num157].m_ulDropItemCount, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5060), mConvert.Int32ToString(t.m_MonsterUnwanted[num157].m_ulDropItemCount));
											}
										}
										continue;
									}
									case 5:
									{
										for (int num155 = 0; num155 < t.m_MonsterUnwanted.Length; num155++)
										{
											if (CD(c, t.m_MonsterUnwanted[num155].m_fDropProb, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5062), t.m_MonsterUnwanted[num155].m_fDropProb.ToString(GlobalProgramData.ProbValueFormat));
											}
										}
										continue;
									}
									case 7:
									{
										for (int num153 = 0; num153 < t.m_MonsterUnwanted.Length; num153++)
										{
											if (CD(c, t.m_MonsterUnwanted[num153].m_iDPH, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5064), t.m_MonsterUnwanted[num153].m_iDPH.ToString());
											}
										}
										continue;
									}
									case 8:
									{
										for (int num151 = 0; num151 < t.m_MonsterUnwanted.Length; num151++)
										{
											if (CD(c, t.m_MonsterUnwanted[num151].m_iDPS, parametervalue2))
											{
												AD(ref d, t, GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5065), t.m_MonsterUnwanted[num151].m_iDPS.ToString());
											}
										}
										continue;
									}
									case 4:
									case 6:
										continue;
									}
								}
								if (num15 != 60715010)
								{
									continue;
								}
								for (int num158 = 0; num158 < t.m_tmType.Length; num158++)
								{
									if (CD(c, (int)t.m_tmType[num158], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6071, appendsymbols: true) + " " + GlobalProgramData.TX(5010), t.m_tmType[num158].ToString());
									}
								}
								continue;
							}
							for (int num159 = 0; num159 < t.SpecialParameters.CompleteTaskIDsSpace.Length; num159++)
							{
								if (CD(c, t.SpecialParameters.CompleteTaskIDsSpace[num159], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(1808, appendsymbols: true) + " " + GlobalProgramData.TX(5101), t.SpecialParameters.CompleteTaskIDsSpace[num159].ToString());
								}
							}
						}
						else if (num15 <= 60735005)
						{
							long num160 = num15 - 60725000;
							if ((ulong)num160 <= 5uL)
							{
								switch ((int)num160)
								{
								case 0:
								{
									for (int num164 = 0; num164 < t.m_tmStart.Length; num164++)
									{
										if (CD(c, t.m_tmStart[num164].year, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5000), t.m_tmStart[num164].year.ToString());
										}
									}
									continue;
								}
								case 1:
								{
									for (int num166 = 0; num166 < t.m_tmStart.Length; num166++)
									{
										if (CD(c, t.m_tmStart[num166].month, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5001), t.m_tmStart[num166].month.ToString());
										}
									}
									continue;
								}
								case 2:
								{
									for (int num162 = 0; num162 < t.m_tmStart.Length; num162++)
									{
										if (CD(c, t.m_tmStart[num162].day, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5002), t.m_tmStart[num162].day.ToString());
										}
									}
									continue;
								}
								case 3:
								{
									for (int num165 = 0; num165 < t.m_tmStart.Length; num165++)
									{
										if (CD(c, t.m_tmStart[num165].hour, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5003), t.m_tmStart[num165].hour.ToString());
										}
									}
									continue;
								}
								case 4:
								{
									for (int num163 = 0; num163 < t.m_tmStart.Length; num163++)
									{
										if (CD(c, t.m_tmStart[num163].min, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5004), t.m_tmStart[num163].min.ToString());
										}
									}
									continue;
								}
								case 5:
								{
									for (int num161 = 0; num161 < t.m_tmStart.Length; num161++)
									{
										if (CD(c, t.m_tmStart[num161].wday, parametervalue2))
										{
											AD(ref d, t, GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5005), t.m_tmStart[num161].wday.ToString());
										}
									}
									continue;
								}
								}
							}
							long num167 = num15 - 60735000;
							if ((ulong)num167 > 5uL)
							{
								continue;
							}
							switch ((int)num167)
							{
							case 0:
							{
								for (int num171 = 0; num171 < t.m_tmEnd.Length; num171++)
								{
									if (CD(c, t.m_tmEnd[num171].year, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5000), t.m_tmEnd[num171].year.ToString());
									}
								}
								break;
							}
							case 1:
							{
								for (int num173 = 0; num173 < t.m_tmEnd.Length; num173++)
								{
									if (CD(c, t.m_tmEnd[num173].month, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5001), t.m_tmEnd[num173].month.ToString());
									}
								}
								break;
							}
							case 2:
							{
								for (int num169 = 0; num169 < t.m_tmEnd.Length; num169++)
								{
									if (CD(c, t.m_tmEnd[num169].day, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5002), t.m_tmEnd[num169].day.ToString());
									}
								}
								break;
							}
							case 3:
							{
								for (int num172 = 0; num172 < t.m_tmEnd.Length; num172++)
								{
									if (CD(c, t.m_tmEnd[num172].hour, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5003), t.m_tmEnd[num172].hour.ToString());
									}
								}
								break;
							}
							case 4:
							{
								for (int num170 = 0; num170 < t.m_tmEnd.Length; num170++)
								{
									if (CD(c, t.m_tmEnd[num170].min, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5004), t.m_tmEnd[num170].min.ToString());
									}
								}
								break;
							}
							case 5:
							{
								for (int num168 = 0; num168 < t.m_tmEnd.Length; num168++)
								{
									if (CD(c, t.m_tmEnd[num168].wday, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5005), t.m_tmEnd[num168].wday.ToString());
									}
								}
								break;
							}
							}
						}
						else if (num15 != 60741026)
						{
							long num174 = num15 - 60745011;
							if ((ulong)num174 > 5uL)
							{
								continue;
							}
							switch ((int)num174)
							{
							case 0:
							{
								for (int num178 = 0; num178 < t.m_pDelvRegion.Length; num178++)
								{
									if (CD(c, t.m_pDelvRegion[num178].zvMin.v[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5011), t.m_pDelvRegion[num178].zvMin.v[0].ToString("F3"));
									}
								}
								break;
							}
							case 1:
							{
								for (int num180 = 0; num180 < t.m_pDelvRegion.Length; num180++)
								{
									if (CD(c, t.m_pDelvRegion[num180].zvMin.v[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5012), t.m_pDelvRegion[num180].zvMin.v[1].ToString("F3"));
									}
								}
								break;
							}
							case 2:
							{
								for (int num176 = 0; num176 < t.m_pDelvRegion.Length; num176++)
								{
									if (CD(c, t.m_pDelvRegion[num176].zvMin.v[2], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5013), t.m_pDelvRegion[num176].zvMin.v[2].ToString("F3"));
									}
								}
								break;
							}
							case 3:
							{
								for (int num179 = 0; num179 < t.m_pDelvRegion.Length; num179++)
								{
									if (CD(c, t.m_pDelvRegion[num179].zvMax.v[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5014), t.m_pDelvRegion[num179].zvMax.v[0].ToString("F3"));
									}
								}
								break;
							}
							case 4:
							{
								for (int num177 = 0; num177 < t.m_pDelvRegion.Length; num177++)
								{
									if (CD(c, t.m_pDelvRegion[num177].zvMax.v[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5015), t.m_pDelvRegion[num177].zvMax.v[1].ToString("F3"));
									}
								}
								break;
							}
							case 5:
							{
								for (int num175 = 0; num175 < t.m_pDelvRegion.Length; num175++)
								{
									if (CD(c, t.m_pDelvRegion[num175].zvMax.v[2], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5016), t.m_pDelvRegion[num175].zvMax.v[2].ToString("F3"));
									}
								}
								break;
							}
							}
						}
						else if (CD(c, t.m_ulDelvWorld, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(1026), t.m_ulDelvWorld.ToString());
						}
					}
					else if (num15 <= 60755016)
					{
						if (num15 <= 60745556)
						{
							switch (num15)
							{
							case 60745104L:
							{
								for (int num182 = 0; num182 < t.m_pDelvRegion.Length; num182++)
								{
									if (CD(c, t.m_pDelvRegion[num182].MapID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5104), t.m_pDelvRegion[num182].MapID.ToString());
									}
								}
								break;
							}
							case 60745556L:
							{
								for (int num181 = 0; num181 < t.m_pDelvRegion.Length; num181++)
								{
									if (CD(c, t.m_pDelvRegion[num181].RegionID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(8010), t.m_pDelvRegion[num181].RegionID.ToString());
									}
								}
								break;
							}
							}
						}
						else if (num15 != 60751028)
						{
							long num183 = num15 - 60755011;
							if ((ulong)num183 > 5uL)
							{
								continue;
							}
							switch ((int)num183)
							{
							case 0:
							{
								for (int num187 = 0; num187 < t.m_pEnterRegion.Length; num187++)
								{
									if (CD(c, t.m_pEnterRegion[num187].zvMin.v[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5011), t.m_pEnterRegion[num187].zvMin.v[0].ToString("F3"));
									}
								}
								break;
							}
							case 1:
							{
								for (int num189 = 0; num189 < t.m_pEnterRegion.Length; num189++)
								{
									if (CD(c, t.m_pEnterRegion[num189].zvMin.v[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5012), t.m_pEnterRegion[num189].zvMin.v[1].ToString("F3"));
									}
								}
								break;
							}
							case 2:
							{
								for (int num185 = 0; num185 < t.m_pEnterRegion.Length; num185++)
								{
									if (CD(c, t.m_pEnterRegion[num185].zvMin.v[2], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5013), t.m_pEnterRegion[num185].zvMin.v[2].ToString("F3"));
									}
								}
								break;
							}
							case 3:
							{
								for (int num188 = 0; num188 < t.m_pEnterRegion.Length; num188++)
								{
									if (CD(c, t.m_pEnterRegion[num188].zvMax.v[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5014), t.m_pEnterRegion[num188].zvMax.v[0].ToString("F3"));
									}
								}
								break;
							}
							case 4:
							{
								for (int num186 = 0; num186 < t.m_pEnterRegion.Length; num186++)
								{
									if (CD(c, t.m_pEnterRegion[num186].zvMax.v[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5015), t.m_pEnterRegion[num186].zvMax.v[1].ToString("F3"));
									}
								}
								break;
							}
							case 5:
							{
								for (int num184 = 0; num184 < t.m_pEnterRegion.Length; num184++)
								{
									if (CD(c, t.m_pEnterRegion[num184].zvMax.v[2], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5016), t.m_pEnterRegion[num184].zvMax.v[2].ToString("F3"));
									}
								}
								break;
							}
							}
						}
						else if (CD(c, t.m_ulEnterRegionWorld, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(1028), t.m_ulEnterRegionWorld.ToString());
						}
					}
					else if (num15 <= 60755556)
					{
						switch (num15)
						{
						case 60755104L:
						{
							for (int num191 = 0; num191 < t.m_pEnterRegion.Length; num191++)
							{
								if (CD(c, t.m_pEnterRegion[num191].MapID, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5104), t.m_pEnterRegion[num191].MapID.ToString());
								}
							}
							break;
						}
						case 60755556L:
						{
							for (int num190 = 0; num190 < t.m_pEnterRegion.Length; num190++)
							{
								if (CD(c, t.m_pEnterRegion[num190].RegionID, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(8010), t.m_pEnterRegion[num190].RegionID.ToString());
								}
							}
							break;
						}
						}
					}
					else if (num15 != 60761030)
					{
						long num192 = num15 - 60765011;
						if ((ulong)num192 > 5uL)
						{
							continue;
						}
						switch ((int)num192)
						{
						case 0:
						{
							for (int num196 = 0; num196 < t.m_pLeaveRegion.Length; num196++)
							{
								if (CD(c, t.m_pLeaveRegion[num196].zvMin.v[0], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5011), t.m_pLeaveRegion[num196].zvMin.v[0].ToString("F3"));
								}
							}
							break;
						}
						case 1:
						{
							for (int num198 = 0; num198 < t.m_pLeaveRegion.Length; num198++)
							{
								if (CD(c, t.m_pLeaveRegion[num198].zvMin.v[1], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5012), t.m_pLeaveRegion[num198].zvMin.v[1].ToString("F3"));
								}
							}
							break;
						}
						case 2:
						{
							for (int num194 = 0; num194 < t.m_pLeaveRegion.Length; num194++)
							{
								if (CD(c, t.m_pLeaveRegion[num194].zvMin.v[2], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5013), t.m_pLeaveRegion[num194].zvMin.v[2].ToString("F3"));
								}
							}
							break;
						}
						case 3:
						{
							for (int num197 = 0; num197 < t.m_pLeaveRegion.Length; num197++)
							{
								if (CD(c, t.m_pLeaveRegion[num197].zvMax.v[0], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5014), t.m_pLeaveRegion[num197].zvMax.v[0].ToString("F3"));
								}
							}
							break;
						}
						case 4:
						{
							for (int num195 = 0; num195 < t.m_pLeaveRegion.Length; num195++)
							{
								if (CD(c, t.m_pLeaveRegion[num195].zvMax.v[1], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5015), t.m_pLeaveRegion[num195].zvMax.v[1].ToString("F3"));
								}
							}
							break;
						}
						case 5:
						{
							for (int num193 = 0; num193 < t.m_pLeaveRegion.Length; num193++)
							{
								if (CD(c, t.m_pLeaveRegion[num193].zvMax.v[2], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5016), t.m_pLeaveRegion[num193].zvMax.v[2].ToString("F3"));
								}
							}
							break;
						}
						}
					}
					else if (CD(c, t.m_ulLeaveRegionWorld, parametervalue2))
					{
						AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(1030), t.m_ulLeaveRegionWorld.ToString());
					}
					continue;
				}
				if (num15 <= 60791257)
				{
					if (num15 <= 60781250)
					{
						if (num15 <= 60765556)
						{
							switch (num15)
							{
							case 60765104L:
							{
								for (int num200 = 0; num200 < t.m_pLeaveRegion.Length; num200++)
								{
									if (CD(c, t.m_pLeaveRegion[num200].MapID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5104), t.m_pLeaveRegion[num200].MapID.ToString());
									}
								}
								break;
							}
							case 60765556L:
							{
								for (int num199 = 0; num199 < t.m_pLeaveRegion.Length; num199++)
								{
									if (CD(c, t.m_pLeaveRegion[num199].RegionID, parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(8010), t.m_pLeaveRegion[num199].RegionID.ToString());
									}
								}
								break;
							}
							}
							continue;
						}
						long num201 = num15 - 60771033;
						if ((ulong)num201 <= 3uL)
						{
							switch ((int)num201)
							{
							case 0:
								if (CD(c, t.m_ulTransWldId, parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1033), t.m_ulTransWldId.ToString());
								}
								continue;
							case 1:
								if (CD(c, t.m_TransPt.v[0], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6077, appendsymbols: true) + " X:", t.m_TransPt.v[0].ToString("F3"));
								}
								continue;
							case 2:
								if (CD(c, t.m_TransPt.v[1], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6077, appendsymbols: true) + " Y:", t.m_TransPt.v[1].ToString("F3"));
								}
								continue;
							case 3:
								if (CD(c, t.m_TransPt.v[2], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6077, appendsymbols: true) + " Z:", t.m_TransPt.v[2].ToString("F3"));
								}
								continue;
							}
						}
						if (num15 == 60781250 && CD(c, t.m_ulReachSiteId, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(1250), t.m_ulReachSiteId.ToString());
						}
						continue;
					}
					if (num15 <= 60785104)
					{
						long num202 = num15 - 60785011;
						if ((ulong)num202 <= 5uL)
						{
							switch ((int)num202)
							{
							case 0:
							{
								for (int num206 = 0; num206 < t.m_pReachSite.Length; num206++)
								{
									if (CD(c, t.m_pReachSite[num206].zvMin.v[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5011), t.m_pReachSite[num206].zvMin.v[0].ToString("F3"));
									}
								}
								continue;
							}
							case 1:
							{
								for (int num208 = 0; num208 < t.m_pReachSite.Length; num208++)
								{
									if (CD(c, t.m_pReachSite[num208].zvMin.v[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5012), t.m_pReachSite[num208].zvMin.v[1].ToString("F3"));
									}
								}
								continue;
							}
							case 2:
							{
								for (int num204 = 0; num204 < t.m_pReachSite.Length; num204++)
								{
									if (CD(c, t.m_pReachSite[num204].zvMin.v[2], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5013), t.m_pReachSite[num204].zvMin.v[2].ToString("F3"));
									}
								}
								continue;
							}
							case 3:
							{
								for (int num207 = 0; num207 < t.m_pReachSite.Length; num207++)
								{
									if (CD(c, t.m_pReachSite[num207].zvMax.v[0], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5014), t.m_pReachSite[num207].zvMax.v[0].ToString("F3"));
									}
								}
								continue;
							}
							case 4:
							{
								for (int num205 = 0; num205 < t.m_pReachSite.Length; num205++)
								{
									if (CD(c, t.m_pReachSite[num205].zvMax.v[1], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5015), t.m_pReachSite[num205].zvMax.v[1].ToString("F3"));
									}
								}
								continue;
							}
							case 5:
							{
								for (int num203 = 0; num203 < t.m_pReachSite.Length; num203++)
								{
									if (CD(c, t.m_pReachSite[num203].zvMax.v[2], parametervalue2))
									{
										AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5016), t.m_pReachSite[num203].zvMax.v[2].ToString("F3"));
									}
								}
								continue;
							}
							}
						}
						if (num15 != 60785104)
						{
							continue;
						}
						for (int num209 = 0; num209 < t.m_pReachSite.Length; num209++)
						{
							if (CD(c, t.m_pReachSite[num209].MapID, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5104), t.m_pReachSite[num209].MapID.ToString());
							}
						}
						continue;
					}
					if (num15 != 60785556)
					{
						long num210 = num15 - 60791252;
						if ((ulong)num210 > 5uL)
						{
							continue;
						}
						switch ((int)num210)
						{
						case 0:
							if (CD(c, t.m_TreasureStartZone.v[0], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1252), t.m_TreasureStartZone.v[0].ToString("F3"));
							}
							break;
						case 1:
							if (CD(c, t.m_TreasureStartZone.v[1], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1253), t.m_TreasureStartZone.v[1].ToString("F3"));
							}
							break;
						case 2:
							if (CD(c, t.m_TreasureStartZone.v[2], parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1254), t.m_TreasureStartZone.v[2].ToString("F3"));
							}
							break;
						case 3:
							if (CD(c, (int)t.m_ucZonesNumX, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1255), t.m_ucZonesNumX.ToString());
							}
							break;
						case 4:
							if (CD(c, (int)t.m_ucZonesNumZ, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1256), t.m_ucZonesNumZ.ToString());
							}
							break;
						case 5:
							if (CD(c, (int)t.m_ucZoneSide, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1257), t.m_ucZoneSide.ToString());
							}
							break;
						}
						continue;
					}
					for (int num211 = 0; num211 < t.m_pReachSite.Length; num211++)
					{
						if (CD(c, t.m_pReachSite[num211].RegionID, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(8010), t.m_pReachSite[num211].RegionID.ToString());
						}
					}
					continue;
				}
				if (num15 <= 60805104)
				{
					if (num15 <= 60801258)
					{
						switch (num15)
						{
						case 60791286L:
							if (CD(c, t.m_usZoneMapID, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1286), t.m_usZoneMapID.ToString());
							}
							break;
						case 60801258L:
							if (CD(c, t.m_ulLeaveSiteId, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(1258), t.m_ulLeaveSiteId.ToString());
							}
							break;
						}
						continue;
					}
					long num212 = num15 - 60805011;
					if ((ulong)num212 <= 5uL)
					{
						switch ((int)num212)
						{
						case 0:
						{
							for (int num216 = 0; num216 < t.m_pLeaveSite.Length; num216++)
							{
								if (CD(c, t.m_pLeaveSite[num216].zvMin.v[0], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5011), t.m_pLeaveSite[num216].zvMin.v[0].ToString("F3"));
								}
							}
							continue;
						}
						case 1:
						{
							for (int num218 = 0; num218 < t.m_pLeaveSite.Length; num218++)
							{
								if (CD(c, t.m_pLeaveSite[num218].zvMin.v[1], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5012), t.m_pLeaveSite[num218].zvMin.v[1].ToString("F3"));
								}
							}
							continue;
						}
						case 2:
						{
							for (int num214 = 0; num214 < t.m_pLeaveSite.Length; num214++)
							{
								if (CD(c, t.m_pLeaveSite[num214].zvMin.v[2], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5013), t.m_pLeaveSite[num214].zvMin.v[2].ToString("F3"));
								}
							}
							continue;
						}
						case 3:
						{
							for (int num217 = 0; num217 < t.m_pLeaveSite.Length; num217++)
							{
								if (CD(c, t.m_pLeaveSite[num217].zvMax.v[0], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5014), t.m_pLeaveSite[num217].zvMax.v[0].ToString("F3"));
								}
							}
							continue;
						}
						case 4:
						{
							for (int num215 = 0; num215 < t.m_pLeaveSite.Length; num215++)
							{
								if (CD(c, t.m_pLeaveSite[num215].zvMax.v[1], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5015), t.m_pLeaveSite[num215].zvMax.v[1].ToString("F3"));
								}
							}
							continue;
						}
						case 5:
						{
							for (int num213 = 0; num213 < t.m_pLeaveSite.Length; num213++)
							{
								if (CD(c, t.m_pLeaveSite[num213].zvMax.v[2], parametervalue2))
								{
									AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5016), t.m_pLeaveSite[num213].zvMax.v[2].ToString("F3"));
								}
							}
							continue;
						}
						}
					}
					if (num15 != 60805104)
					{
						continue;
					}
					for (int num219 = 0; num219 < t.m_pLeaveSite.Length; num219++)
					{
						if (CD(c, t.m_pLeaveSite[num219].MapID, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5104), t.m_pLeaveSite[num219].MapID.ToString());
						}
					}
					continue;
				}
				if (num15 <= 61871443)
				{
					switch (num15)
					{
					case 60805556L:
					{
						for (int num220 = 0; num220 < t.m_pLeaveSite.Length; num220++)
						{
							if (CD(c, t.m_pLeaveSite[num220].RegionID, parametervalue2))
							{
								AD(ref d, t, GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(8010), t.m_pLeaveSite[num220].RegionID.ToString());
							}
						}
						break;
					}
					case 61871443L:
						if (CD(c, t.PropMonsterSummoned.m_ulSummonRadius, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1443), mConvert.Int32ToString(t.PropMonsterSummoned.m_ulSummonRadius));
						}
						break;
					}
					continue;
				}
				long num221 = num15 - 214005041;
				if ((ulong)num221 <= 4uL)
				{
					switch ((int)num221)
					{
					case 0:
						if (CD(c, t.m_Prop1KeyValue_personal.nLeftType, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prop1KeyValue_personal.nLeftType.ToString());
						}
						continue;
					case 1:
						if (CD(c, t.m_Prop1KeyValue_personal.lLeftNum, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prop1KeyValue_personal.lLeftNum.ToString());
						}
						continue;
					case 2:
						if (CD(c, t.m_Prop1KeyValue_personal.nCompOper, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prop1KeyValue_personal.nCompOper.ToString());
						}
						continue;
					case 3:
						if (CD(c, t.m_Prop1KeyValue_personal.nRightType, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prop1KeyValue_personal.nRightType.ToString());
						}
						continue;
					case 4:
						if (CD(c, t.m_Prop1KeyValue_personal.lRightNum, parametervalue2))
						{
							AD(ref d, t, GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prop1KeyValue_personal.lRightNum.ToString());
						}
						continue;
					}
				}
				long num222 = num15 - 214015041;
				if ((ulong)num222 > 4uL)
				{
					continue;
				}
				switch ((int)num222)
				{
				case 0:
					if (CD(c, t.m_Prop2KeyValue_personal.nLeftType, parametervalue2))
					{
						AD(ref d, t, GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5041), t.m_Prop2KeyValue_personal.nLeftType.ToString());
					}
					break;
				case 1:
					if (CD(c, t.m_Prop2KeyValue_personal.lLeftNum, parametervalue2))
					{
						AD(ref d, t, GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5042), t.m_Prop2KeyValue_personal.lLeftNum.ToString());
					}
					break;
				case 2:
					if (CD(c, t.m_Prop2KeyValue_personal.nCompOper, parametervalue2))
					{
						AD(ref d, t, GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5043), t.m_Prop2KeyValue_personal.nCompOper.ToString());
					}
					break;
				case 3:
					if (CD(c, t.m_Prop2KeyValue_personal.nRightType, parametervalue2))
					{
						AD(ref d, t, GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5044), t.m_Prop2KeyValue_personal.nRightType.ToString());
					}
					break;
				case 4:
					if (CD(c, t.m_Prop2KeyValue_personal.lRightNum, parametervalue2))
					{
						AD(ref d, t, GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5045), t.m_Prop2KeyValue_personal.lRightNum.ToString());
					}
					break;
				}
			}
			break;
		}
		case 3:
		{
			string parametervalue = pv.ToString();
			for (int i = 0; i < pids.Count; i++)
			{
				switch ((int)pids[i])
				{
				case 1001:
					if (CS(c, t.Name, parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1001), t.Name);
					}
					break;
				case 1003:
					if (CS(c, t.Signature, parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1003), t.Signature);
					}
					break;
				case 1288:
					if (CS(c, tasksConvert.ShortsToUnicodeString(t.m_TaskEventName), parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1288), tasksConvert.ShortsToUnicodeString(t.m_TaskEventName));
					}
					break;
				case 1326:
					if (CS(c, tasksConvert.ShortsToGbkString(t.m_szShowDialogName), parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1326), tasksConvert.ShortsToGbkString(t.m_szShowDialogName));
					}
					break;
				case 1700:
					if (CS(c, t.Descript, parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1700), t.Descript);
					}
					break;
				case 1701:
					if (CS(c, t.Tribute, parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1701), t.Tribute);
					}
					break;
				case 1702:
					if (CS(c, t.OkText, parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1702), t.OkText);
					}
					break;
				case 1703:
					if (CS(c, t.NoText, parametervalue))
					{
						AD(ref d, t, GlobalProgramData.TX(1703), t.NoText);
					}
					break;
				case 10695020:
				{
					for (int num2 = 0; num2 < t.m_pszPQExp.Length; num2++)
					{
						if (CS(c, tasksConvert.CharsToString(t.m_pszPQExp[num2]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1069, appendsymbols: true) + " " + GlobalProgramData.TX(5020), tasksConvert.CharsToString(t.m_pszPQExp[num2]));
						}
					}
					break;
				}
				case 12635066:
				{
					for (int num = 0; num < t.m_pszExp.Length; num++)
					{
						if (CS(c, tasksConvert.CharsToString(t.m_pszExp[num]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1263, appendsymbols: true) + " " + GlobalProgramData.TX(5066), tasksConvert.CharsToString(t.m_pszExp[num]));
						}
					}
					break;
				}
				case 12645067:
				{
					for (int n = 0; n < t.m_pTaskChar.Length; n++)
					{
						if (CS(c, tasksConvert.ShortsToUnicodeString(t.m_pTaskChar[n]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1264, appendsymbols: true) + " " + GlobalProgramData.TX(5067), tasksConvert.ShortsToUnicodeString(t.m_pTaskChar[n]));
						}
					}
					break;
				}
				case 13775110:
				{
					for (int m = 0; m < t.PersonExp.Length; m++)
					{
						if (CS(c, tasksConvert.CharsToString(t.PersonExp[m]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1377, appendsymbols: true) + " " + GlobalProgramData.TX(5110), tasksConvert.CharsToString(t.PersonExp[m]));
						}
					}
					break;
				}
				case 13785111:
				{
					for (int l = 0; l < t.PersonTaskChar.Length; l++)
					{
						if (CS(c, tasksConvert.ShortsToUnicodeString(t.PersonTaskChar[l]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1378, appendsymbols: true) + " " + GlobalProgramData.TX(5111), tasksConvert.ShortsToUnicodeString(t.PersonTaskChar[l]));
						}
					}
					break;
				}
				case 13935112:
				{
					for (int k = 0; k < t.HistoryExp.Length; k++)
					{
						if (CS(c, tasksConvert.CharsToString(t.HistoryExp[k]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1393, appendsymbols: true) + " " + GlobalProgramData.TX(5112), tasksConvert.CharsToString(t.HistoryExp[k]));
						}
					}
					break;
				}
				case 13945113:
				{
					for (int j = 0; j < t.HistoryTaskChar.Length; j++)
					{
						if (CS(c, tasksConvert.ShortsToUnicodeString(t.HistoryTaskChar[j]), parametervalue))
						{
							AD(ref d, t, GlobalProgramData.TX(1394, appendsymbols: true) + " " + GlobalProgramData.TX(5113), tasksConvert.ShortsToUnicodeString(t.HistoryTaskChar[j]));
						}
					}
					break;
				}
				}
			}
			break;
		}
		}
		if (ptw.Count > 0)
		{
			for (int num223 = 0; num223 < awt.Count; num223++)
			{
				switch ((int)awt[num223])
				{
				case 3510:
					SearchCheckConditionAward(ref d, t, t.m_Award_S, c, ptype, ptw, pn, pv, GlobalProgramData.TX(3510) + ": ");
					break;
				case 3511:
					SearchCheckConditionAward(ref d, t, t.m_Award_F, c, ptype, ptw, pn, pv, GlobalProgramData.TX(3511) + ": ");
					break;
				case 3512:
				{
					for (int num227 = 0; num227 < t.m_AwByRatio_S.m_Awards.Length; num227++)
					{
						SearchCheckConditionAward(ref d, t, t.m_AwByRatio_S.m_Awards[num227], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3512) + " " + (num227 + 1) + ": ");
					}
					break;
				}
				case 3513:
				{
					for (int num232 = 0; num232 < t.m_AwByRatio_F.m_Awards.Length; num232++)
					{
						SearchCheckConditionAward(ref d, t, t.m_AwByRatio_F.m_Awards[num232], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3513) + " " + (num232 + 1) + ": ");
					}
					break;
				}
				case 3514:
				{
					for (int num229 = 0; num229 < t.m_AwByItems_S.m_Awards.Length; num229++)
					{
						SearchCheckConditionAward(ref d, t, t.m_AwByItems_S.m_Awards[num229], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3514) + " " + (num229 + 1) + ": ");
					}
					break;
				}
				case 3515:
				{
					for (int num225 = 0; num225 < t.m_AwByItems_F.m_Awards.Length; num225++)
					{
						SearchCheckConditionAward(ref d, t, t.m_AwByItems_F.m_Awards[num225], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3515) + " " + (num225 + 1) + ": ");
					}
					break;
				}
				case 3516:
				{
					for (int num233 = 0; num233 < t.AwByTaskEventRatio_S.m_Awards.Length; num233++)
					{
						SearchCheckConditionAward(ref d, t, t.AwByTaskEventRatio_S.m_Awards[num233], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3516) + " " + (num233 + 1) + ": ");
					}
					break;
				}
				case 3517:
				{
					for (int num231 = 0; num231 < t.AwByTaskEventRatio_F.m_Awards.Length; num231++)
					{
						SearchCheckConditionAward(ref d, t, t.AwByTaskEventRatio_F.m_Awards[num231], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3517) + " " + (num231 + 1) + ": ");
					}
					break;
				}
				case 3518:
				{
					for (int num230 = 0; num230 < t.AwByCarrierHp_S.m_Awards.Length; num230++)
					{
						SearchCheckConditionAward(ref d, t, t.AwByCarrierHp_S.m_Awards[num230], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3518) + " " + (num230 + 1) + ": ");
					}
					break;
				}
				case 3519:
				{
					for (int num228 = 0; num228 < t.AwByCarrierHp_F.m_Awards.Length; num228++)
					{
						SearchCheckConditionAward(ref d, t, t.AwByCarrierHp_F.m_Awards[num228], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3519) + " " + (num228 + 1) + ": ");
					}
					break;
				}
				case 3520:
				{
					for (int num226 = 0; num226 < t.AwByVar_S.m_Awards.Length; num226++)
					{
						SearchCheckConditionAward(ref d, t, t.AwByVar_S.m_Awards[num226], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3520) + " " + (num226 + 1) + ": ");
					}
					break;
				}
				case 3521:
				{
					for (int num224 = 0; num224 < t.AwByVar_F.m_Awards.Length; num224++)
					{
						SearchCheckConditionAward(ref d, t, t.AwByVar_F.m_Awards[num224], c, ptype, ptw, pn, pv, GlobalProgramData.TX(3521) + " " + (num224 + 1) + ": ");
					}
					break;
				}
				}
			}
		}
		if (ptpd.Count <= 0)
		{
			return;
		}
		for (int num234 = 0; num234 < tpt.Count; num234++)
		{
			switch ((int)tpt[num234])
			{
			case 1704:
				SearchCheckConditionTalkProc(ref d, t, t.m_DelvTaskTalk, c, ptype, ptpd, pn, pv, GlobalProgramData.TX(1704) + ": ");
				break;
			case 1705:
				SearchCheckConditionTalkProc(ref d, t, t.m_UnqualifiedTaskTalk, c, ptype, ptpd, pn, pv, GlobalProgramData.TX(1705) + ": ");
				break;
			case 1706:
				SearchCheckConditionTalkProc(ref d, t, t.m_DelvItemTalk, c, ptype, ptpd, pn, pv, GlobalProgramData.TX(1706) + ": ");
				break;
			case 1707:
				SearchCheckConditionTalkProc(ref d, t, t.m_ExeTalk, c, ptype, ptpd, pn, pv, GlobalProgramData.TX(1707) + ": ");
				break;
			case 1708:
				SearchCheckConditionTalkProc(ref d, t, t.m_AwardTalk, c, ptype, ptpd, pn, pv, GlobalProgramData.TX(1708) + ": ");
				break;
			}
		}
	}

	private static void SearchCheckConditionAward(ref DataGridView dg, ATaskTempl t, AWARD_DATA ad, int comparetype, int ptype, ArrayList al, string parametername, string parametervalue, string awardtype)
	{
		switch (ptype)
		{
		case 1:
		{
			bool parametervalue3 = Convert.ToBoolean(Convert.ToDouble(parametervalue));
			for (int l = 0; l < al.Count; l++)
			{
				switch ((int)al[l])
				{
				case 1513:
					if (CB(comparetype, ad.m_iAwardRedBookKey, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1513), mConvert.BS(ad.m_iAwardRedBookKey));
					}
					break;
				case 1415:
					if (CB(comparetype, ad.m_bExpandRealmLevelMax, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1415), mConvert.BS(ad.m_bExpandRealmLevelMax));
					}
					break;
				case 1433:
					if (CB(comparetype, ad.m_bTrigCtrl, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1433), mConvert.BS(ad.m_bTrigCtrl));
					}
					break;
				case 1434:
					if (CB(comparetype, ad.m_bUseLevCo, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1434), mConvert.BS(ad.m_bUseLevCo));
					}
					break;
				case 1435:
					if (CB(comparetype, ad.m_bDivorce, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1435), mConvert.BS(ad.m_bDivorce));
					}
					break;
				case 1436:
					if (CB(comparetype, ad.m_bSendMsg, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1436), mConvert.BS(ad.m_bSendMsg));
					}
					break;
				case 1446:
					if (CB(comparetype, ad.m_bAwardDeath, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1446), mConvert.BS(ad.m_bAwardDeath));
					}
					break;
				case 1447:
					if (CB(comparetype, ad.m_bAwardDeathWithLoss, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1447), mConvert.BS(ad.m_bAwardDeathWithLoss));
					}
					break;
				case 1449:
					if (CB(comparetype, ad.m_bAwardSkill, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1449), mConvert.BS(ad.m_bAwardSkill));
					}
					break;
				case 1465:
					if (CB(comparetype, ad.m_bMulti, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1465), mConvert.BS(ad.m_bMulti));
					}
					break;
				case 1484:
					if (CB(comparetype, ad.m_bCreateHome, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1484), mConvert.BS(ad.m_bCreateHome));
					}
					break;
				case 1485:
					if (CB(comparetype, ad.m_bLeaveCarrier, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1485), mConvert.BS(ad.m_bLeaveCarrier));
					}
					break;
				case 14391440:
				{
					for (int num2 = 0; num2 < ad.m_CandItems.Length; num2++)
					{
						if (CB(comparetype, ad.m_CandItems[num2].m_bRandChoose, parametervalue3))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1440), mConvert.BS(ad.m_CandItems[num2].m_bRandChoose));
						}
					}
					break;
				}
				case 14415028:
				{
					for (int n = 0; n < ad.m_CandItems.Length; n++)
					{
						for (int num = 0; num < ad.m_CandItems[n].m_AwardItems.Length; num++)
						{
							if (CB(comparetype, ad.m_CandItems[n].m_AwardItems[num].m_bCommonItem, parametervalue3))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5028), mConvert.BS(ad.m_CandItems[n].m_AwardItems[num].m_bCommonItem));
							}
						}
					}
					break;
				}
				case 14625077:
				{
					for (int m = 0; m < ad.m_PQRankingAward.m_RankingAward.Length; m++)
					{
						if (CB(comparetype, ad.m_PQRankingAward.m_RankingAward[m].m_bCommonItem, parametervalue3))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5077), mConvert.BS(ad.m_PQRankingAward.m_RankingAward[m].m_bCommonItem));
						}
					}
					break;
				}
				case 60811442:
					if (CB(comparetype, ad.m_SummonedMonsters.m_bRandChoose, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1442), mConvert.BS(ad.m_SummonedMonsters.m_bRandChoose));
					}
					break;
				case 60811444:
					if (CB(comparetype, ad.m_SummonedMonsters.m_bDeathDisappear, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1444), mConvert.BS(ad.m_SummonedMonsters.m_bDeathDisappear));
					}
					break;
				case 60821461:
					if (CB(comparetype, ad.m_PQRankingAward.m_bAwardByProf, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1461), mConvert.BS(ad.m_PQRankingAward.m_bAwardByProf));
					}
					break;
				case 61251489:
					if (CB(comparetype, ad.m_bSubmitRankScore, parametervalue3))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1489), mConvert.BS(ad.m_bSubmitRankScore));
					}
					break;
				}
			}
			break;
		}
		case 2:
		{
			double parametervalue4 = Convert.ToDouble(parametervalue);
			for (int num3 = 0; num3 < al.Count; num3++)
			{
				switch ((int)al[num3])
				{
				case 1506:
					if (CD(comparetype, ad.m_iAwardRedBookKeyCount, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1506), ad.m_iAwardRedBookKeyCount.ToString());
					}
					break;
				case 1507:
					if (CD(comparetype, ad.m_iAwardRedBookKeyType, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1507), ad.m_iAwardRedBookKeyType.ToString());
					}
					break;
				case 1508:
					if (CD(comparetype, ad.m_ulPanguExp, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1508), ad.m_ulPanguExp.ToString());
					}
					break;
				case 1509:
					if (CD(comparetype, ad.m_ulPanguExpYear, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1509), ad.m_ulPanguExpYear.ToString());
					}
					break;
				case 1510:
					if (CD(comparetype, ad.m_iFactionAwardConfig, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1510), ad.m_iFactionAwardConfig.ToString());
					}
					break;
				case 1511:
					if (CD(comparetype, ad.m_iNewPlayerEvent, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1511), ad.m_iNewPlayerEvent.ToString());
					}
					break;
				case 1512:
					if (CD(comparetype, (int)ad.m_bRepairShentongSearchBug, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1512), ad.m_bRepairShentongSearchBug.ToString());
					}
					break;
				case 1412:
					if (CD(comparetype, ad.m_ulGoldNum, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1412), mConvert.Int32ToString(ad.m_ulGoldNum));
					}
					break;
				case 1413:
					if (CD(comparetype, ad.m_ulExp, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1413), mConvert.Int32ToString(ad.m_ulExp));
					}
					break;
				case 1414:
					if (CD(comparetype, ad.m_ulRealmExp, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1414), mConvert.Int32ToString(ad.m_ulRealmExp));
					}
					break;
				case 1416:
					if (CD(comparetype, ad.m_ulNewTask, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1416), ad.m_ulNewTask.ToString());
					}
					break;
				case 1417:
					if (CD(comparetype, ad.m_ulSP, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1417), mConvert.Int32ToString(ad.m_ulSP));
					}
					break;
				case 1418:
					if (CD(comparetype, ad.m_lReputation, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1418), mConvert.Int32ToString(ad.m_lReputation));
					}
					break;
				case 1419:
					if (CD(comparetype, ad.m_ulNewPeriod, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1419), ad.m_ulNewPeriod.ToString());
					}
					break;
				case 1420:
					if (CD(comparetype, ad.m_ulNewRelayStation, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1420), ad.m_ulNewRelayStation.ToString());
					}
					break;
				case 1421:
					if (CD(comparetype, ad.m_ulStorehouseSize, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1421), mConvert.Int32ToString(ad.m_ulStorehouseSize));
					}
					break;
				case 1422:
					if (CD(comparetype, ad.m_ulStorehouseSize2, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1422), mConvert.Int32ToString(ad.m_ulStorehouseSize2));
					}
					break;
				case 1423:
					if (CD(comparetype, ad.m_ulStorehouseSize3, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1423), mConvert.Int32ToString(ad.m_ulStorehouseSize3));
					}
					break;
				case 1424:
					if (CD(comparetype, ad.m_ulStorehouseSize4, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1424), mConvert.Int32ToString(ad.m_ulStorehouseSize4));
					}
					break;
				case 1425:
					if (CD(comparetype, ad.m_lInventorySize, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1425), mConvert.Int32ToString(ad.m_lInventorySize));
					}
					break;
				case 1426:
					if (CD(comparetype, ad.m_ulPetInventorySize, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1426), mConvert.Int32ToString(ad.m_ulPetInventorySize));
					}
					break;
				case 1427:
					if (CD(comparetype, ad.m_ulFuryULimit, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1427), mConvert.Int32ToString(ad.m_ulFuryULimit));
					}
					break;
				case 1432:
					if (CD(comparetype, ad.m_lMonsCtrl, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1432), ad.m_lMonsCtrl.ToString());
					}
					break;
				case 1437:
					if (CD(comparetype, ad.m_nMsgChannel, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1437), ad.m_nMsgChannel.ToString());
					}
					break;
				case 1438:
					if (CD(comparetype, ad.m_ulCandItems, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1438), ad.m_ulCandItems.ToString());
					}
					break;
				case 1448:
					if (CD(comparetype, ad.m_ulDividend, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1448), mConvert.Int32ToSilver(ad.m_ulDividend));
					}
					break;
				case 1450:
					if (CD(comparetype, ad.m_iAwardSkillID, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1450), ad.m_iAwardSkillID.ToString());
					}
					break;
				case 1451:
					if (CD(comparetype, ad.m_iAwardSkillLevel, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1451), ad.m_iAwardSkillLevel.ToString());
					}
					break;
				case 1452:
					if (CD(comparetype, ad.m_iSoloTowerChallengeScore, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1452), mConvert.Int32ToString(ad.m_iSoloTowerChallengeScore));
					}
					break;
				case 1453:
					if (CD(comparetype, ad.m_ulSpecifyContribTaskID, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1453), ad.m_ulSpecifyContribTaskID.ToString());
					}
					break;
				case 1454:
					if (CD(comparetype, ad.m_ulSpecifyContribSubTaskID, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1454), ad.m_ulSpecifyContribSubTaskID.ToString());
					}
					break;
				case 1455:
					if (CD(comparetype, ad.m_ulSpecifyContrib, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1455), mConvert.Int32ToString(ad.m_ulSpecifyContrib));
					}
					break;
				case 1456:
					if (CD(comparetype, ad.m_ulContrib, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1456), mConvert.Int32ToString(ad.m_ulContrib));
					}
					break;
				case 1457:
					if (CD(comparetype, ad.m_ulRandContrib, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1457), mConvert.Int32ToString(ad.m_ulRandContrib));
					}
					break;
				case 1458:
					if (CD(comparetype, ad.m_ulLowestcontrib, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1458), mConvert.Int32ToString(ad.m_ulLowestcontrib));
					}
					break;
				case 1459:
					if (CD(comparetype, ad.m_iFactionContrib, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1459), mConvert.Int32ToString(ad.m_iFactionContrib));
					}
					break;
				case 1460:
					if (CD(comparetype, ad.m_iFactionExpContrib, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1460), mConvert.Int32ToString(ad.m_iFactionExpContrib));
					}
					break;
				case 1466:
					if (CD(comparetype, ad.m_nNumType, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1466), ad.m_nNumType.ToString());
					}
					break;
				case 1467:
					if (CD(comparetype, ad.m_lNum, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1467), mConvert.Int32ToString(ad.m_lNum));
					}
					break;
				case 1471:
					if (CD(comparetype, ad.m_iForceContribution, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1471), mConvert.Int32ToString(ad.m_iForceContribution));
					}
					break;
				case 1472:
					if (CD(comparetype, ad.m_iForceReputation, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1472), mConvert.Int32ToString(ad.m_iForceReputation));
					}
					break;
				case 1473:
					if (CD(comparetype, ad.m_iForceActivity, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1473), mConvert.Int32ToString(ad.m_iForceActivity));
					}
					break;
				case 1474:
					if (CD(comparetype, ad.m_iForceSetRepu, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1474), mConvert.Int32ToString(ad.m_iForceSetRepu));
					}
					break;
				case 1475:
					if (CD(comparetype, ad.m_iTaskLimit, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1475), mConvert.Int32ToString(ad.m_iTaskLimit));
					}
					break;
				case 1477:
					if (CD(comparetype, ad.m_iLeaderShip, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1477), mConvert.Int32ToString(ad.m_iLeaderShip));
					}
					break;
				case 1478:
					if (CD(comparetype, ad.m_iWorldContribution, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1478), mConvert.Int32ToString(ad.m_iWorldContribution));
					}
					break;
				case 1479:
					if (CD(comparetype, ad.m_iHomeResource[0], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1479), mConvert.Int32ToString(ad.m_iHomeResource[0]));
					}
					break;
				case 1480:
					if (CD(comparetype, ad.m_iHomeResource[1], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1480), mConvert.Int32ToString(ad.m_iHomeResource[1]));
					}
					break;
				case 1481:
					if (CD(comparetype, ad.m_iHomeResource[2], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1481), mConvert.Int32ToString(ad.m_iHomeResource[2]));
					}
					break;
				case 1482:
					if (CD(comparetype, ad.m_iHomeResource[3], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1482), mConvert.Int32ToString(ad.m_iHomeResource[3]));
					}
					break;
				case 1483:
					if (CD(comparetype, ad.m_iHomeResource[4], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1483), mConvert.Int32ToString(ad.m_iHomeResource[4]));
					}
					break;
				case 1486:
					if (CD(comparetype, ad.m_faction_money, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1486), mConvert.Int32ToString(ad.m_faction_money));
					}
					break;
				case 1487:
					if (CD(comparetype, ad.m_faction_person_score, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1487), mConvert.Int32ToString(ad.m_faction_person_score));
					}
					break;
				case 1493:
					if (CD(comparetype, ad.NewTaskSpace, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1493), ad.NewTaskSpace.ToString());
					}
					break;
				case 1494:
					if (CD(comparetype, ad.m_iOpenSystem, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1494), mConvert.Int32ToString(ad.m_iOpenSystem));
					}
					break;
				case 1495:
					if (CD(comparetype, ad.m_iMentorStudentValue, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1495), mConvert.Int32ToString(ad.m_iMentorStudentValue));
					}
					break;
				case 1496:
					if (CD(comparetype, ad.m_iCoupleIntimacy, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1496), mConvert.Int32ToString(ad.m_iCoupleIntimacy));
					}
					break;
				case 1498:
					if (CD(comparetype, ad.m_ulRedBookExp, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1498), mConvert.Int32ToString(ad.m_ulRedBookExp));
					}
					break;
				case 1499:
					if (CD(comparetype, ad.m_iCampScore, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1499), mConvert.Int32ToString(ad.m_iCampScore));
					}
					break;
				case 1500:
					if (CD(comparetype, ad.m_iCrossServerMoney, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1500), mConvert.Int32ToString(ad.m_iCrossServerMoney));
					}
					break;
				case 1501:
					if (CD(comparetype, ad.m_iInviterAwardItem, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1501), ad.m_iInviterAwardItem.ToString());
					}
					break;
				case 1502:
					if (CD(comparetype, ad.m_iRewardFriendPoint, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1502), mConvert.Int32ToString(ad.m_iRewardFriendPoint));
					}
					break;
				case 1503:
					if (CD(comparetype, ad.m_iInviterAwardNum, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1503), mConvert.Int32ToString(ad.m_iInviterAwardNum));
					}
					break;
				case 1505:
					if (CD(comparetype, ad.m_iPerceptionVal, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(1505), mConvert.Int32ToString(ad.m_iPerceptionVal));
					}
					break;
				case 5648908:
					if (CD(comparetype, ad.m_uiGroupNum, parametervalue4))
					{
						AD(ref dg, t, awardtype + "Random Dialog Group Num", mConvert.Int32ToString(ad.m_uiGroupNum));
					}
					break;
				case 5648909:
					if (CD(comparetype, ad.m_uiNumPerGroup, parametervalue4))
					{
						AD(ref dg, t, awardtype + "Random Dialog Num Per Group", mConvert.Int32ToString(ad.m_uiNumPerGroup));
					}
					break;
				case 14415027:
				{
					for (int num37 = 0; num37 < ad.m_CandItems.Length; num37++)
					{
						for (int num38 = 0; num38 < ad.m_CandItems[num37].m_AwardItems.Length; num38++)
						{
							if (CD(comparetype, ad.m_CandItems[num37].m_AwardItems[num38].m_ulItemTemplId, parametervalue4))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5027), ad.m_CandItems[num37].m_AwardItems[num38].m_ulItemTemplId.ToString());
							}
						}
					}
					break;
				}
				case 14415029:
				{
					for (int num35 = 0; num35 < ad.m_CandItems.Length; num35++)
					{
						for (int num36 = 0; num36 < ad.m_CandItems[num35].m_AwardItems.Length; num36++)
						{
							if (CD(comparetype, ad.m_CandItems[num35].m_AwardItems[num36].m_ulItemNum, parametervalue4))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5029), mConvert.Int32ToString(ad.m_CandItems[num35].m_AwardItems[num36].m_ulItemNum));
							}
						}
					}
					break;
				}
				case 14415030:
				{
					for (int num33 = 0; num33 < ad.m_CandItems.Length; num33++)
					{
						for (int num34 = 0; num34 < ad.m_CandItems[num33].m_AwardItems.Length; num34++)
						{
							if (CD(comparetype, ad.m_CandItems[num33].m_AwardItems[num34].m_fProb, parametervalue4))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5030), ad.m_CandItems[num33].m_AwardItems[num34].m_fProb.ToString(GlobalProgramData.ProbValueFormat));
							}
						}
					}
					break;
				}
				case 14415031:
				{
					for (int num31 = 0; num31 < ad.m_CandItems.Length; num31++)
					{
						for (int num32 = 0; num32 < ad.m_CandItems[num31].m_AwardItems.Length; num32++)
						{
							if (CD(comparetype, (uint)ad.m_CandItems[num31].m_AwardItems[num32].m_lPeriod, parametervalue4))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5031), mConvert.SecondsToString(ad.m_CandItems[num31].m_AwardItems[num32].m_lPeriod, 1));
							}
						}
					}
					break;
				}
				case 14455071:
				{
					for (int num30 = 0; num30 < ad.m_SummonedMonsters.m_Monsters.Length; num30++)
					{
						if (CD(comparetype, ad.m_SummonedMonsters.m_Monsters[num30].m_ulMonsterTemplId, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5071), ad.m_SummonedMonsters.m_Monsters[num30].m_ulMonsterTemplId.ToString());
						}
					}
					break;
				}
				case 14455072:
				{
					for (int num29 = 0; num29 < ad.m_SummonedMonsters.m_Monsters.Length; num29++)
					{
						if (CD(comparetype, ad.m_SummonedMonsters.m_Monsters[num29].m_ulMonsterNum, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5072), mConvert.Int32ToString(ad.m_SummonedMonsters.m_Monsters[num29].m_ulMonsterNum));
						}
					}
					break;
				}
				case 14455073:
				{
					for (int num28 = 0; num28 < ad.m_SummonedMonsters.m_Monsters.Length; num28++)
					{
						if (CD(comparetype, ad.m_SummonedMonsters.m_Monsters[num28].m_fSummonProb, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5073), ad.m_SummonedMonsters.m_Monsters[num28].m_fSummonProb.ToString(GlobalProgramData.ProbValueFormat));
						}
					}
					break;
				}
				case 14455074:
				{
					for (int num27 = 0; num27 < ad.m_SummonedMonsters.m_Monsters.Length; num27++)
					{
						if (CD(comparetype, ad.m_SummonedMonsters.m_Monsters[num27].m_lPeriod, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5074), mConvert.SecondsToString(ad.m_SummonedMonsters.m_Monsters[num27].m_lPeriod));
						}
					}
					break;
				}
				case 14625075:
				{
					for (int num26 = 0; num26 < ad.m_PQRankingAward.m_RankingAward.Length; num26++)
					{
						if (CD(comparetype, ad.m_PQRankingAward.m_RankingAward[num26].m_iRankingStart, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5075), mConvert.Int32ToString(ad.m_PQRankingAward.m_RankingAward[num26].m_iRankingStart));
						}
					}
					break;
				}
				case 14625076:
				{
					for (int num25 = 0; num25 < ad.m_PQRankingAward.m_RankingAward.Length; num25++)
					{
						if (CD(comparetype, ad.m_PQRankingAward.m_RankingAward[num25].m_iRankingEnd, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5076), mConvert.Int32ToString(ad.m_PQRankingAward.m_RankingAward[num25].m_iRankingEnd));
						}
					}
					break;
				}
				case 14625078:
				{
					for (int num24 = 0; num24 < ad.m_PQRankingAward.m_RankingAward.Length; num24++)
					{
						if (CD(comparetype, ad.m_PQRankingAward.m_RankingAward[num24].m_ulAwardItemId, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5078), ad.m_PQRankingAward.m_RankingAward[num24].m_ulAwardItemId.ToString());
						}
					}
					break;
				}
				case 14625079:
				{
					for (int num23 = 0; num23 < ad.m_PQRankingAward.m_RankingAward.Length; num23++)
					{
						if (CD(comparetype, ad.m_PQRankingAward.m_RankingAward[num23].m_ulAwardItemNum, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5079), mConvert.Int32ToString(ad.m_PQRankingAward.m_RankingAward[num23].m_ulAwardItemNum));
						}
					}
					break;
				}
				case 14625080:
				{
					for (int num22 = 0; num22 < ad.m_PQRankingAward.m_RankingAward.Length; num22++)
					{
						if (CD(comparetype, (uint)ad.m_PQRankingAward.m_RankingAward[num22].m_lPeriod, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5080), mConvert.SecondsToString(ad.m_PQRankingAward.m_RankingAward[num22].m_lPeriod, 1));
						}
					}
					break;
				}
				case 14635017:
				{
					for (int num21 = 0; num21 < ad.m_plChangeKey.Length; num21++)
					{
						if (CD(comparetype, ad.m_plChangeKey[num21], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1463, appendsymbols: true) + " " + GlobalProgramData.TX(5017), ad.m_plChangeKey[num21].ToString());
						}
					}
					break;
				}
				case 14635018:
				{
					for (int num20 = 0; num20 < ad.m_plChangeKeyValue.Length; num20++)
					{
						if (CD(comparetype, ad.m_plChangeKeyValue[num20], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1463, appendsymbols: true) + " " + GlobalProgramData.TX(5018), ad.m_plChangeKeyValue[num20].ToString());
						}
					}
					break;
				}
				case 14635019:
				{
					for (int num19 = 0; num19 < ad.m_pbChangeType.Length; num19++)
					{
						if (CD(comparetype, Convert.ToInt32(ad.m_pbChangeType[num19]), parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1463, appendsymbols: true) + " " + GlobalProgramData.TX(5019), Convert.ToInt32(ad.m_pbChangeType[num19]).ToString());
						}
					}
					break;
				}
				case 14645081:
				{
					for (int num18 = 0; num18 < ad.m_plHistoryChangeKey.Length; num18++)
					{
						if (CD(comparetype, ad.m_plHistoryChangeKey[num18], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1464, appendsymbols: true) + " " + GlobalProgramData.TX(5081), ad.m_plHistoryChangeKey[num18].ToString());
						}
					}
					break;
				}
				case 14645082:
				{
					for (int num17 = 0; num17 < ad.m_plHistoryChangeKeyValue.Length; num17++)
					{
						if (CD(comparetype, ad.m_plHistoryChangeKeyValue[num17], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1464, appendsymbols: true) + " " + GlobalProgramData.TX(5082), ad.m_plHistoryChangeKeyValue[num17].ToString());
						}
					}
					break;
				}
				case 14645083:
				{
					for (int num16 = 0; num16 < ad.m_pbHistoryChangeType.Length; num16++)
					{
						if (CD(comparetype, Convert.ToInt32(ad.m_pbHistoryChangeType[num16]), parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1464, appendsymbols: true) + " " + GlobalProgramData.TX(5083), Convert.ToInt32(ad.m_pbHistoryChangeType[num16]).ToString());
						}
					}
					break;
				}
				case 14685084:
				{
					for (int num15 = 0; num15 < ad.m_plDisplayKey.Length; num15++)
					{
						if (CD(comparetype, ad.m_plDisplayKey[num15], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1468, appendsymbols: true) + " " + GlobalProgramData.TX(5084), ad.m_plDisplayKey[num15].ToString());
						}
					}
					break;
				}
				case 14695021:
				{
					for (int num13 = 0; num13 < ad.m_pExpArr.Length; num13++)
					{
						for (int num14 = 0; num14 < 64; num14++)
						{
							if (CD(comparetype, ad.m_pExpArr[num13][num14].type, parametervalue4))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1469, appendsymbols: true) + " " + GlobalProgramData.TX(5021) + (num14 + 1), ad.m_pExpArr[num13][num14].type.ToString());
							}
						}
					}
					break;
				}
				case 14695022:
				{
					for (int num11 = 0; num11 < ad.m_pExpArr.Length; num11++)
					{
						for (int num12 = 0; num12 < 64; num12++)
						{
							if (CD(comparetype, ad.m_pExpArr[num11][num12].value, parametervalue4))
							{
								AD(ref dg, t, awardtype + GlobalProgramData.TX(1469, appendsymbols: true) + " " + GlobalProgramData.TX(5022) + (num12 + 1), ad.m_pExpArr[num11][num12].value.ToString());
							}
						}
					}
					break;
				}
				case 14765085:
				{
					for (int num10 = 0; num10 < ad.m_pTitleAward.Length; num10++)
					{
						if (CD(comparetype, ad.m_pTitleAward[num10].m_ulTitleID, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1476, appendsymbols: true) + " " + GlobalProgramData.TX(5085), ad.m_pTitleAward[num10].m_ulTitleID.ToString());
						}
					}
					break;
				}
				case 14765086:
				{
					for (int num9 = 0; num9 < ad.m_pTitleAward.Length; num9++)
					{
						if (CD(comparetype, (uint)ad.m_pTitleAward[num9].m_lPeriod, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1476, appendsymbols: true) + " " + GlobalProgramData.TX(5086), mConvert.SecondsToString(ad.m_pTitleAward[num9].m_lPeriod, 1));
						}
					}
					break;
				}
				case 14885097:
				{
					for (int num8 = 0; num8 < ad.AwardFactionTargetData.Length; num8++)
					{
						if (CD(comparetype, ad.AwardFactionTargetData[num8].FactionTargetId, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1488, appendsymbols: true) + " " + GlobalProgramData.TX(5097), ad.AwardFactionTargetData[num8].FactionTargetId.ToString());
						}
					}
					break;
				}
				case 14885098:
				{
					for (int num7 = 0; num7 < ad.AwardFactionTargetData.Length; num7++)
					{
						if (CD(comparetype, ad.AwardFactionTargetData[num7].FactionNum, parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1488, appendsymbols: true) + " " + GlobalProgramData.TX(5098), mConvert.Int32ToString(ad.AwardFactionTargetData[num7].FactionNum));
						}
					}
					break;
				}
				case 15045107:
				{
					for (int num6 = 0; num6 < ad.PersonChangeKey.Length; num6++)
					{
						if (CD(comparetype, ad.PersonChangeKey[num6], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1504, appendsymbols: true) + " " + GlobalProgramData.TX(5107), ad.PersonChangeKey[num6].ToString());
						}
					}
					break;
				}
				case 15045108:
				{
					for (int num5 = 0; num5 < ad.PersonChangeKeyValue.Length; num5++)
					{
						if (CD(comparetype, ad.PersonChangeKeyValue[num5], parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1504, appendsymbols: true) + " " + GlobalProgramData.TX(5108), ad.PersonChangeKeyValue[num5].ToString());
						}
					}
					break;
				}
				case 15045109:
				{
					for (int num4 = 0; num4 < ad.PersonChangeType.Length; num4++)
					{
						if (CD(comparetype, Convert.ToInt32(ad.PersonChangeType[num4]), parametervalue4))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1504, appendsymbols: true) + " " + GlobalProgramData.TX(5109), Convert.ToInt32(ad.PersonChangeType[num4]).ToString());
						}
					}
					break;
				}
				case 60771428:
					if (CD(comparetype, ad.m_ulTransWldId, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1428), ad.m_ulTransWldId.ToString());
					}
					break;
				case 60771429:
					if (CD(comparetype, ad.m_TransPt.v[0], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6077, appendsymbols: true) + " X", ad.m_TransPt.v[0].ToString("F3"));
					}
					break;
				case 60771430:
					if (CD(comparetype, ad.m_TransPt.v[1], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6077, appendsymbols: true) + " Y", ad.m_TransPt.v[1].ToString("F3"));
					}
					break;
				case 60771431:
					if (CD(comparetype, ad.m_TransPt.v[2], parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6077, appendsymbols: true) + " Z", ad.m_TransPt.v[2].ToString("F3"));
					}
					break;
				case 60771497:
					if (CD(comparetype, ad.m_ulCrossServerWldId, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1497), ad.m_ulCrossServerWldId.ToString());
					}
					break;
				case 60811443:
					if (CD(comparetype, ad.m_SummonedMonsters.m_ulSummonRadius, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1443), mConvert.Int32ToString(ad.m_SummonedMonsters.m_ulSummonRadius));
					}
					break;
				case 61251490:
					if (CD(comparetype, ad.submit_rank.m_iSubmitType, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1490), ad.submit_rank.m_iSubmitType.ToString());
					}
					break;
				case 61251491:
					if (CD(comparetype, ad.submit_rank.m_iRankID, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1491), ad.submit_rank.m_iRankID.ToString());
					}
					break;
				case 61251492:
					if (CD(comparetype, ad.submit_rank.m_iTempRankID, parametervalue4))
					{
						AD(ref dg, t, awardtype + GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1492), mConvert.Int32ToString(ad.submit_rank.m_iTempRankID));
					}
					break;
				}
			}
			break;
		}
		case 3:
		{
			string parametervalue2 = parametervalue.ToString();
			for (int i = 0; i < al.Count; i++)
			{
				switch ((int)al[i])
				{
				case 14695066:
				{
					for (int k = 0; k < ad.m_pExpArr.Length; k++)
					{
						if (CS(comparetype, tasksConvert.CharsToString(ad.m_pszExp[k]), parametervalue2))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1469, appendsymbols: true) + " " + GlobalProgramData.TX(5066), tasksConvert.CharsToString(ad.m_pszExp[k]));
						}
					}
					break;
				}
				case 14705067:
				{
					for (int j = 0; j < ad.m_pTaskChar.Length; j++)
					{
						if (CS(comparetype, tasksConvert.ShortsToGbkString(ad.m_pTaskChar[j]), parametervalue2))
						{
							AD(ref dg, t, awardtype + GlobalProgramData.TX(1470, appendsymbols: true) + " " + GlobalProgramData.TX(5067), tasksConvert.ShortsToGbkString(ad.m_pTaskChar[j]));
						}
					}
					break;
				}
				}
			}
			break;
		}
		}
	}

	private static void SearchCheckConditionTalkProc(ref DataGridView dataGridView_ExtendedSearchResult, ATaskTempl t, talk_proc tp, int comparetype, int ptype, ArrayList parametertalkprocids, string parametername, string parametervalue, string talkproctype)
	{
		switch (ptype)
		{
		case 2:
		{
			double parametervalue3 = Convert.ToDouble(parametervalue);
			for (int m = 0; m < parametertalkprocids.Count; m++)
			{
				switch ((int)parametertalkprocids[m])
				{
				case 1709:
					if (CD(comparetype, tp.id_talk, parametervalue3))
					{
						AD(ref dataGridView_ExtendedSearchResult, t, talkproctype + GlobalProgramData.TX(1709), tp.id_talk.ToString());
					}
					break;
				case 1716:
				{
					for (int num2 = 0; num2 < tp.windows.Length; num2++)
					{
						for (int num3 = 0; num3 < tp.windows[num2].options.Length; num3++)
						{
							if (CD(comparetype, tp.windows[num2].options[num3].param, parametervalue3))
							{
								AD(ref dataGridView_ExtendedSearchResult, t, talkproctype + GlobalProgramData.TX(1711, appendsymbols: true) + " " + (num2 + 1) + ": " + GlobalProgramData.TX(1715) + " " + (num3 + 1) + ": " + GlobalProgramData.TX(1716), tp.windows[num2].options[num3].param.ToString());
							}
						}
					}
					break;
				}
				case 1719:
				{
					for (int n = 0; n < tp.windows.Length; n++)
					{
						for (int num = 0; num < tp.windows[n].options.Length; num++)
						{
							if (CD(comparetype, tp.windows[n].options[num].id, parametervalue3))
							{
								AD(ref dataGridView_ExtendedSearchResult, t, talkproctype + GlobalProgramData.TX(1711, appendsymbols: true) + " " + (n + 1) + ": " + GlobalProgramData.TX(1715) + " " + (num + 1) + ": " + GlobalProgramData.TX(1719), tp.windows[n].options[num].id.ToString());
							}
						}
					}
					break;
				}
				}
			}
			break;
		}
		case 3:
		{
			string parametervalue2 = parametervalue.ToString();
			for (int i = 0; i < parametertalkprocids.Count; i++)
			{
				switch ((int)parametertalkprocids[i])
				{
				case 1710:
					if (CS(comparetype, tp.DialogText, parametervalue2))
					{
						AD(ref dataGridView_ExtendedSearchResult, t, talkproctype + GlobalProgramData.TX(1710), tp.DialogText);
					}
					break;
				case 1714:
				{
					for (int l = 0; l < tp.windows.Length; l++)
					{
						if (CS(comparetype, tp.windows[l].talktext, parametervalue2))
						{
							AD(ref dataGridView_ExtendedSearchResult, t, talkproctype + GlobalProgramData.TX(1711) + " " + (l + 1) + ": " + GlobalProgramData.TX(1714), tp.windows[l].talktext);
						}
					}
					break;
				}
				case 1718:
				{
					for (int j = 0; j < tp.windows.Length; j++)
					{
						for (int k = 0; k < tp.windows[j].options.Length; k++)
						{
							if (CS(comparetype, tp.windows[j].options[k].optiontext, parametervalue2))
							{
								AD(ref dataGridView_ExtendedSearchResult, t, GlobalProgramData.TX(1704, appendsymbols: true) + " " + GlobalProgramData.TX(1711) + " " + (j + 1) + ": " + GlobalProgramData.TX(1715) + " " + (k + 1) + ": " + GlobalProgramData.TX(1718), tp.windows[j].options[k].optiontext);
							}
						}
					}
					break;
				}
				}
			}
			break;
		}
		}
	}

	private static void SearchInSubTask(ref DataGridView dataGridView_ExtendedSearchResult, ATaskTempl subtasks, int comparetype, int parametertype, List<long> parameterids, ArrayList awardtypes, ArrayList parameterawardids, ArrayList talkproctypes, ArrayList parametertalkprocids, string parametername, string parametervalue)
	{
		for (int i = 0; i < subtasks.m_nSubCount; i++)
		{
			SearchCheckCondition(ref dataGridView_ExtendedSearchResult, subtasks.pSub[i], comparetype, parametertype, parameterids, awardtypes, parameterawardids, talkproctypes, parametertalkprocids, parametername, parametervalue);
			if (subtasks.pSub[i].m_nSubCount > 0)
			{
				SearchInSubTask(ref dataGridView_ExtendedSearchResult, subtasks.pSub[i], comparetype, parametertype, parameterids, awardtypes, parameterawardids, talkproctypes, parametertalkprocids, parametername, parametervalue);
			}
		}
	}

	private static void AD(ref DataGridView dataGridView_ExtendedSearchResult, ATaskTempl task, string parametername, string parametervalue)
	{
		object[] values = new object[6]
		{
			task.m_usIDSpace.ToString(),
			task.m_ID.ToString(),
			Extensions.GetIcon(task),
			GlobalFunctions.ColorClean(task.Name),
			parametername,
			parametervalue
		};
		dataGridView_ExtendedSearchResult.Rows.Add(values);
		dataGridView_ExtendedSearchResult.Rows[dataGridView_ExtendedSearchResult.Rows.Count - 1].HeaderCell.Value = dataGridView_ExtendedSearchResult.Rows.Count.ToString();
		dataGridView_ExtendedSearchResult.Rows[dataGridView_ExtendedSearchResult.Rows.Count - 1].Cells[3].Style.ForeColor = Extensions.GetColor(task);
	}

	private static bool CB(int comparetype, bool value, bool parametervalue)
	{
		bool result = false;
		switch (comparetype)
		{
		case 0:
			if (value == parametervalue)
			{
				result = true;
			}
			break;
		case 1:
			if (value != parametervalue)
			{
				return true;
			}
			break;
		}
		return result;
	}

	private static bool CD(int comparetype, double value, double parametervalue)
	{
		return comparetype switch
		{
			0 => value == parametervalue, 
			1 => value != parametervalue, 
			3 => value > parametervalue, 
			4 => value < parametervalue, 
			_ => false, 
		};
	}

	private static bool CS(int comparetype, string value, string parametervalue)
	{
		bool result = false;
		switch (comparetype)
		{
		case 0:
			if (value == parametervalue)
			{
				return true;
			}
			break;
		case 1:
			if (value != parametervalue)
			{
				return true;
			}
			break;
		case 2:
			if (value.ToLower().Contains(parametervalue.ToLower()))
			{
				return true;
			}
			break;
		}
		return result;
	}

	private static bool CheckOccupations(int comparetype, bool parametervalue, ATaskTemplFixedData FixedData, int occupation)
	{
		bool result = false;
		switch (comparetype)
		{
		case 0:
			if (parametervalue)
			{
				if (FixedData.m_ulOccupations <= 0)
				{
					break;
				}
				for (int k = 0; k < FixedData.m_Occupations.Length && k < FixedData.m_ulOccupations; k++)
				{
					if (FixedData.m_Occupations[k] == occupation)
					{
						return true;
					}
				}
				break;
			}
			if (FixedData.m_ulOccupations > 0)
			{
				result = true;
				for (int l = 0; l < FixedData.m_Occupations.Length && l < FixedData.m_ulOccupations; l++)
				{
					if (FixedData.m_Occupations[l] == occupation)
					{
						return false;
					}
				}
				break;
			}
			return true;
		case 1:
			if (parametervalue)
			{
				if (FixedData.m_ulOccupations <= 0)
				{
					return true;
				}
				result = true;
				for (int i = 0; i < FixedData.m_Occupations.Length && i < FixedData.m_ulOccupations; i++)
				{
					if (FixedData.m_Occupations[i] == occupation)
					{
						return false;
					}
				}
			}
			else
			{
				if (FixedData.m_ulOccupations <= 0)
				{
					break;
				}
				for (int j = 0; j < FixedData.m_Occupations.Length && j < FixedData.m_ulOccupations; j++)
				{
					if (FixedData.m_Occupations[j] == occupation)
					{
						return true;
					}
				}
			}
			break;
		}
		return result;
	}

	public static List<string> CreateParametersTable(int parametertype, string n)
	{
		List<string> result = new List<string>();
		ArrayList awty = BuildAwardTypes(n);
		ArrayList talkproctypes = BuildTalkProcTypes(n);
		switch (parametertype)
		{
		case 1:
			ProcessBooleanParameters(n, AddP, awty);
			break;
		case 2:
			ProcessNumericParameters(n, AddP, awty, talkproctypes);
			break;
		case 3:
			ProcessStringParameters(n, AddP, awty, talkproctypes);
			break;
		}
		return result;
		void AddP(string parameter)
		{
			if (!result.Contains(parameter))
			{
				result.Add(parameter);
			}
		}
	}

	private static ArrayList BuildAwardTypes(string n)
	{
		ArrayList arrayList = new ArrayList { "" };
		int[] aWARD_TYPE_IDS = AWARD_TYPE_IDS;
		foreach (int key in aWARD_TYPE_IDS)
		{
			if (n.Contains(GlobalProgramData.TX(key).ToLower()))
			{
				arrayList.Add(GlobalProgramData.TX(key, appendsymbols: true) + " ");
			}
		}
		if (arrayList.Count == 1 && arrayList[0].ToString() == "")
		{
			int[] aWARD_TYPE_IDS2 = AWARD_TYPE_IDS;
			foreach (int key2 in aWARD_TYPE_IDS2)
			{
				arrayList.Add(GlobalProgramData.TX(key2, appendsymbols: true) + " ");
			}
		}
		return arrayList;
	}

	private static ArrayList BuildTalkProcTypes(string n)
	{
		ArrayList arrayList = new ArrayList { "" };
		int[] tALK_PROC_TYPE_IDS = TALK_PROC_TYPE_IDS;
		foreach (int key in tALK_PROC_TYPE_IDS)
		{
			if (n.Contains(GlobalProgramData.TX(key).ToLower()))
			{
				arrayList.Add(GlobalProgramData.TX(key, appendsymbols: true) + " ");
			}
		}
		if (arrayList.Count == 1 && arrayList[0].ToString() == "")
		{
			int[] tALK_PROC_TYPE_IDS2 = TALK_PROC_TYPE_IDS;
			foreach (int key2 in tALK_PROC_TYPE_IDS2)
			{
				arrayList.Add(GlobalProgramData.TX(key2, appendsymbols: true) + " ");
			}
		}
		return arrayList;
	}

	private static void ProcessBooleanParameters(string n, Action<string> addP, ArrayList awty)
	{
		(int, int?)[] array = new(int, int?)[15]
		{
			(6074, 1025),
			(6075, 1027),
			(6076, 1029),
			(1031, null),
			(6077, 1032),
			(6187, 1442),
			(6187, 1444),
			(1099, 5028),
			(1102, 5028),
			(1240, 5050),
			(1240, 5087),
			(1241, 5061),
			(1241, 5063),
			(1280, null),
			(1242, 5028)
		};
		(int, int?)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, int?) tuple = array2[i];
			int item = tuple.Item1;
			int? item2 = tuple.Item2;
			string text = (item2.HasValue ? (GlobalProgramData.TX(item, appendsymbols: true) + " " + GlobalProgramData.TX(item2.Value, appendsymbols: true)) : GlobalProgramData.TX(item, appendsymbols: true));
			if (CName(text, n))
			{
				addP(text);
			}
		}
		ProcessIdList(BOOLEAN_ONLY_IDS.Concat(COMMON_BOOLEAN_NUMERIC_IDS).ToArray(), n, addP);
		ProcessAwardBooleanParameters(n, addP, awty);
	}

	private static void ProcessAwardBooleanParameters(string n, Action<string> addP, ArrayList awty)
	{
		for (int i = 0; i < awty.Count; i++)
		{
			string prefix = awty[i].ToString();
			ProcessIdList(AWARD_BOOLEAN_IDS, n, addP, prefix);
			ProcessComplexAwardParams(prefix, n, addP);
		}
	}

	private static void ProcessComplexAwardParams(string prefix, string n, Action<string> addP)
	{
		(int[], int[])[] array = new(int[], int[])[7]
		{
			(new int[1] { 1439 }, new int[1] { 1440 }),
			(new int[2] { 1439, 1441 }, new int[1] { 5028 }),
			(new int[1] { 6081 }, new int[1] { 1442 }),
			(new int[1] { 6081 }, new int[1] { 1444 }),
			(new int[1] { 6082 }, new int[1] { 1461 }),
			(new int[2] { 6082, 1462 }, new int[1] { 5077 }),
			(new int[1] { 6125 }, new int[1] { 1489 })
		};
		(int[], int[])[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int[], int[]) tuple = array2[i];
			int[] item = tuple.Item1;
			int[] item2 = tuple.Item2;
			string text = string.Join(" ", item.Select((int id) => GlobalProgramData.TX(id, appendsymbols: true)));
			string text2 = string.Join(" ", item2.Select((int id) => GlobalProgramData.TX(id)));
			string text3 = prefix + text + " " + text2;
			if (CName(text3, n))
			{
				addP(text3);
			}
		}
	}

	private static void ProcessNumericParameters(string n, Action<string> addP, ArrayList awty, ArrayList talkproctypes)
	{
		ProcessTimeParameters(n, addP);
		ProcessBasicNumericParameters(n, addP);
		ProcessRegionParameters(n, addP);
		ProcessAwardNumericParameters(n, addP, awty);
		ProcessTalkProcNumericParameters(n, addP, talkproctypes);
	}

	private static void ProcessTimeParameters(string n, Action<string> addP)
	{
		int[] array = new int[6] { 1008, 1348, 6072, 6073, 1350, 1154 };
		int[] array2 = array;
		foreach (int key in array2)
		{
			int[] tIME_SUB_IDS = TIME_SUB_IDS;
			foreach (int key2 in tIME_SUB_IDS)
			{
				string text = GlobalProgramData.TX(key, appendsymbols: true) + " " + GlobalProgramData.TX(key2);
				if (CName(text, n))
				{
					addP(text);
				}
			}
		}
	}

	private static void ProcessBasicNumericParameters(string n, Action<string> addP)
	{
		ProcessIdList(COMMON_BOOLEAN_NUMERIC_IDS.Concat(NUMERIC_ONLY_IDS).ToArray(), n, addP);
	}

	private static void ProcessRegionParameters(string n, Action<string> addP)
	{
		int[] array = new int[6] { 6074, 6075, 6076, 6078, 6079, 6080 };
		int[] array2 = array;
		foreach (int key in array2)
		{
			int[] rEGION_SUB_IDS = REGION_SUB_IDS;
			foreach (int key2 in rEGION_SUB_IDS)
			{
				string text = GlobalProgramData.TX(key, appendsymbols: true) + " " + GlobalProgramData.TX(key2);
				if (CName(text, n))
				{
					addP(text);
				}
			}
		}
	}

	private static void ProcessAwardNumericParameters(string n, Action<string> addP, ArrayList awty)
	{
		for (int i = 0; i < awty.Count; i++)
		{
			string prefix = awty[i].ToString();
			ProcessIdList(AWARD_NUMERIC_IDS, n, addP, prefix);
		}
	}

	private static void ProcessTalkProcNumericParameters(string n, Action<string> addP, ArrayList talkproctypes)
	{
		for (int i = 0; i < talkproctypes.Count; i++)
		{
			string prefix = talkproctypes[i].ToString();
			ProcessIdList(TALKPROC_NUMERIC_IDS, n, addP, prefix);
		}
	}

	private static void ProcessStringParameters(string n, Action<string> addP, ArrayList awty, ArrayList talkproctypes)
	{
		ProcessIdList(STRING_BASIC_IDS, n, addP);
		(int, int)[] array = new(int, int)[7]
		{
			(1069, 5020),
			(1263, 5066),
			(1377, 5110),
			(1393, 5112),
			(1264, 5067),
			(1378, 5111),
			(1394, 5113)
		};
		(int, int)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, int) tuple = array2[i];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			string text = GlobalProgramData.TX(item, appendsymbols: true) + " " + GlobalProgramData.TX(item2);
			if (CName(text, n))
			{
				addP(text);
			}
		}
		for (int j = 0; j < awty.Count; j++)
		{
			string text2 = awty[j].ToString();
			(int, int)[] array3 = new(int, int)[2]
			{
				(1469, 5066),
				(1470, 5067)
			};
			(int, int)[] array4 = array3;
			for (int k = 0; k < array4.Length; k++)
			{
				(int, int) tuple2 = array4[k];
				int item3 = tuple2.Item1;
				int item4 = tuple2.Item2;
				string text3 = text2 + GlobalProgramData.TX(item3, appendsymbols: true) + " " + GlobalProgramData.TX(item4);
				if (CName(text3, n))
				{
					addP(text3);
				}
			}
		}
		for (int l = 0; l < talkproctypes.Count; l++)
		{
			string prefix = talkproctypes[l].ToString();
			ProcessIdList(TALKPROC_STRING_IDS, n, addP, prefix);
		}
	}

	private static void ProcessIdList(int[] ids, string n, Action<string> addP, string prefix = "")
	{
		foreach (int key in ids)
		{
			string text = prefix + GlobalProgramData.TX(key, appendsymbols: true);
			if (CName(text, n))
			{
				addP(prefix + GlobalProgramData.TX(key));
			}
		}
	}

	private static bool CName(string text, string parametername)
	{
		return text.Replace(" ", " ").ToLower().Contains(parametername);
	}

	public static void Search(ref ToolStripProgressBar toolStripProgressBar_Progress, ref DataGridView dataGridView_ExtendedSearchResult, ATaskTempl[] tasks, int comparetype, int parametertype, string parametername, string parametervalue)
	{
		InitializeProgressBar(toolStripProgressBar_Progress, tasks.Length);
		SearchContext context = new SearchContext
		{
			ParameterIds = new List<long>(),
			ParameterAwardIds = new ArrayList(),
			ParameterTalkProcIds = new ArrayList(),
			AwardTypes = new ArrayList(),
			TalkProcTypes = new ArrayList()
		};
		ProcessAwardTypes(parametername, context);
		ProcessTalkProcTypes(parametername, context);
		ProcessParametersByType(parametertype, parametername, context);
		ProcessTasks(tasks, dataGridView_ExtendedSearchResult, toolStripProgressBar_Progress, comparetype, parametertype, parametername, parametervalue, context);
		toolStripProgressBar_Progress.Value = 0;
	}

	private static void InitializeProgressBar(ToolStripProgressBar progressBar, int maximum)
	{
		progressBar.Maximum = maximum;
		progressBar.Value = 0;
	}

	private static void ProcessAwardTypes(string parametername, SearchContext context)
	{
		int[] aWARD_TYPE_IDS = AWARD_TYPE_IDS;
		foreach (int num in aWARD_TYPE_IDS)
		{
			if (parametername.Contains(GlobalProgramData.TX(num).ToLower()))
			{
				context.AwardTypes.Add(num);
			}
		}
		if (context.AwardTypes.Count == 0)
		{
			context.AllAwards = true;
			int[] aWARD_TYPE_IDS2 = AWARD_TYPE_IDS;
			foreach (int num2 in aWARD_TYPE_IDS2)
			{
				context.AwardTypes.Add(num2);
			}
		}
	}

	private static void ProcessTalkProcTypes(string parametername, SearchContext context)
	{
		bool flag = false;
		int[] tALK_PROC_TYPE_IDS = TALK_PROC_TYPE_IDS;
		foreach (int num in tALK_PROC_TYPE_IDS)
		{
			if (parametername.Contains(GlobalProgramData.TX(num).ToLower()))
			{
				context.TalkProcTypes.Add(num);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			context.AllTalkProcs = true;
			int[] tALK_PROC_TYPE_IDS2 = TALK_PROC_TYPE_IDS;
			foreach (int num2 in tALK_PROC_TYPE_IDS2)
			{
				context.TalkProcTypes.Add(num2);
			}
		}
	}

	private static void ProcessParametersByType(int parametertype, string parametername, SearchContext context)
	{
		switch (parametertype)
		{
		case 1:
			ProcessParameterType1(parametername, context);
			break;
		case 2:
			ProcessParameterType2(parametername, context);
			break;
		case 3:
			ProcessParameterType3(parametername, context);
			break;
		}
	}

	private static void ProcessParameterType1(string parametername, SearchContext context)
	{
		Dictionary<string, long> parameters = new Dictionary<string, long>
		{
			{
				GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
				10995028L
			},
			{
				GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(1025, appendsymbols: true),
				60741025L
			},
			{
				GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(1027, appendsymbols: true),
				60751027L
			},
			{
				GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(1029, appendsymbols: true),
				60761029L
			},
			{
				GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1032, appendsymbols: true),
				60771032L
			},
			{
				GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1442),
				61871442L
			},
			{
				GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1444),
				61871444L
			},
			{
				GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
				11025028L
			}
		};
		ProcessSpecificParameters(parametername, parameters, context.ParameterIds);
		int[] parameterIds = BOOLEAN_ONLY_IDS.Concat(COMMON_BOOLEAN_NUMERIC_IDS).ToArray();
		ProcessSingleParameters(parametername, parameterIds, context.ParameterIds);
		ProcessAdditionalType1Parameters(parametername, context);
		ProcessAwardParametersType1(parametername, context);
	}

	private static void ProcessParameterType2(string parametername, SearchContext context)
	{
		ProcessType2SpecificParameters(parametername, context);
		ProcessType2SingleParameters(parametername, context);
		ProcessCameraParameters(parametername, context);
		ProcessAwardParametersType2(parametername, context);
		ProcessTalkProcParametersType2(parametername, context);
	}

	private static void ProcessParameterType3(string parametername, SearchContext context)
	{
		ProcessSingleParameters(parametername, STRING_BASIC_IDS, context.ParameterIds);
		Dictionary<string, long> parameters = new Dictionary<string, long>
		{
			{
				GlobalProgramData.TX(1069, appendsymbols: true) + " " + GlobalProgramData.TX(5020),
				10695020L
			},
			{
				GlobalProgramData.TX(1263, appendsymbols: true) + " " + GlobalProgramData.TX(5066),
				12635066L
			},
			{
				GlobalProgramData.TX(1377, appendsymbols: true) + " " + GlobalProgramData.TX(5110),
				13775110L
			},
			{
				GlobalProgramData.TX(1393, appendsymbols: true) + " " + GlobalProgramData.TX(5112),
				13935112L
			},
			{
				GlobalProgramData.TX(1264, appendsymbols: true) + " " + GlobalProgramData.TX(5067),
				12645067L
			},
			{
				GlobalProgramData.TX(1394, appendsymbols: true) + " " + GlobalProgramData.TX(5113),
				13945113L
			}
		};
		ProcessSpecificParameters(parametername, parameters, context.ParameterIds);
		ProcessAwardParametersType3(parametername, context);
		ProcessTalkProcParametersType3(parametername, context);
	}

	private static void ProcessSpecificParameters(string parametername, Dictionary<string, long> parameters, List<long> parameterIds)
	{
		foreach (KeyValuePair<string, long> parameter in parameters)
		{
			if (CName(parameter.Key, parametername))
			{
				parameterIds.Add(parameter.Value);
			}
		}
	}

	private static void ProcessSingleParameters(string parametername, int[] parameterIds, List<long> targetList)
	{
		foreach (int num in parameterIds)
		{
			if (CName(GlobalProgramData.TX(num, appendsymbols: true), parametername))
			{
				targetList.Add(num);
			}
		}
	}

	private static void ProcessAdditionalType1Parameters(string parametername, SearchContext context)
	{
		Dictionary<string, long> parameters = new Dictionary<string, long>
		{
			{
				GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5050),
				12405050L
			},
			{
				GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5087),
				12405087L
			},
			{
				GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5061),
				12415061L
			},
			{
				GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5061),
				22415061L
			},
			{
				GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5063),
				12415063L
			},
			{
				GlobalProgramData.TX(22410, appendsymbols: true) + " " + GlobalProgramData.TX(5063),
				22415063L
			},
			{
				GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
				12425028L
			}
		};
		ProcessSpecificParameters(parametername, parameters, context.ParameterIds);
	}

	private static void ProcessAwardParametersType1(string parametername, SearchContext context)
	{
		ProcessAwardParameters(parametername, context, AWARD_BOOLEAN_IDS);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add(GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1440, appendsymbols: true), 14391440);
		dictionary.Add(GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5028), 14415028);
		dictionary.Add(GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1442), 60811442);
		dictionary.Add(GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1444), 60811444);
		dictionary.Add(GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1461, appendsymbols: true), 60821461);
		dictionary.Add(GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5077), 14625077);
		dictionary.Add(GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1489, appendsymbols: true), 61251489);
		Dictionary<string, int> specialParams = dictionary;
		ProcessSpecialAwardParameters(parametername, context, specialParams);
	}

	private static void ProcessType2SpecificParameters(string parametername, SearchContext context)
	{
		(int[], int[])[] array = new(int[], int[])[5]
		{
			(new int[6] { 1008, 1348, 6072, 6073, 1350, 1154 }, TIME_SUB_IDS),
			(new int[5] { 6074, 6075, 6076, 6078, 6080 }, new int[6] { 5011, 5012, 5013, 5014, 5015, 5016 }),
			(new int[2] { 1054, 1463 }, new int[3] { 5017, 5018, 5019 }),
			(new int[2] { 1367, 1504 }, new int[3] { 5107, 5108, 5109 }),
			(new int[2] { 1383, 1464 }, new int[3] { 5081, 5082, 5083 })
		};
		(int[], int[])[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int[], int[]) tuple = array2[i];
			int[] item = tuple.Item1;
			int[] item2 = tuple.Item2;
			int[] array3 = item;
			foreach (int num in array3)
			{
				int[] array4 = item2;
				foreach (int num2 in array4)
				{
					if (CName(GlobalProgramData.TX(num, appendsymbols: true) + " " + GlobalProgramData.TX(num2), parametername))
					{
						context.ParameterIds.Add(long.Parse($"{num}{num2}"));
					}
				}
			}
		}
	}

	private static void ProcessType2SingleParameters(string parametername, SearchContext context)
	{
		int[] parameterIds = COMMON_BOOLEAN_NUMERIC_IDS.Concat(NUMERIC_ONLY_IDS).ToArray();
		ProcessSingleParameters(parametername, parameterIds, context.ParameterIds);
	}

	private static void ProcessCameraParameters(string parametername, SearchContext context)
	{
		Dictionary<string, long> parameters = new Dictionary<string, long>
		{
			{ "Camera Start Pos X", 5648891L },
			{ "Camera Start Pos Y", 5648892L },
			{ "Camera Start Pos Z", 5648893L },
			{ "Camera Start Quat X", 5648894L },
			{ "Camera Start Quat Y", 5648895L },
			{ "Camera Start Quat Z", 5648896L },
			{ "Camera Start Quat W", 5648897L },
			{ "Camera Target Pos X", 5648898L },
			{ "Camera Target Pos Y", 5648899L },
			{ "Camera Target Pos Z", 5648900L },
			{ "Camera Target Quat X", 5648901L },
			{ "Camera Target Quat Y", 5648902L },
			{ "Camera Target Quat Z", 5648903L },
			{ "Camera Target Quat W", 5648904L },
			{ "Camera Rotate Angle", 5648905L },
			{ "Camera Take Seconds", 5648906L },
			{ "Camera Rotate Axis", 5648907L }
		};
		ProcessSpecificParameters(parametername, parameters, context.ParameterIds);
	}

	private static void ProcessAwardParametersType2(string parametername, SearchContext context)
	{
		ProcessAwardParameters(parametername, context, AWARD_NUMERIC_IDS);
		Dictionary<string, int> specialParams = new Dictionary<string, int>
		{
			{ "Random Dialog Group Num", 5648908 },
			{ "Random Dialog Num Per Group", 5648909 }
		};
		ProcessSpecialAwardParameters(parametername, context, specialParams);
	}

	private static void ProcessAwardParametersType3(string parametername, SearchContext context)
	{
		ProcessAwardParametersCombination(parametername, context, 1469, 5066, 14695066);
		ProcessAwardParametersCombination(parametername, context, 1470, 5067, 14705067);
	}

	private static void ProcessTalkProcParametersType2(string parametername, SearchContext context)
	{
		ProcessTalkProcParameters(parametername, context, TALKPROC_NUMERIC_IDS);
	}

	private static void ProcessTalkProcParametersType3(string parametername, SearchContext context)
	{
		ProcessTalkProcParameters(parametername, context, TALKPROC_STRING_IDS);
	}

	private static void ProcessAwardParameters(string parametername, SearchContext context, int[] parameters)
	{
		if (!context.AllAwards && context.AwardTypes.Count <= 0)
		{
			return;
		}
		foreach (int num in parameters)
		{
			foreach (int awardType in context.AwardTypes)
			{
				if (CName(GlobalProgramData.TX(awardType, appendsymbols: true) + " " + GlobalProgramData.TX(num, appendsymbols: true), parametername))
				{
					context.ParameterAwardIds.Add(num);
					break;
				}
			}
		}
	}

	private static void ProcessSpecialAwardParameters(string parametername, SearchContext context, Dictionary<string, int> specialParams)
	{
		if (!context.AllAwards && context.AwardTypes.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> specialParam in specialParams)
		{
			foreach (int awardType in context.AwardTypes)
			{
				if (CName(GlobalProgramData.TX(awardType, appendsymbols: true) + " " + specialParam.Key, parametername))
				{
					context.ParameterAwardIds.Add(specialParam.Value);
					break;
				}
			}
		}
	}

	private static void ProcessAwardParametersCombination(string parametername, SearchContext context, int param1, int param2, int resultId)
	{
		if (!context.AllAwards && context.AwardTypes.Count <= 0)
		{
			return;
		}
		foreach (int awardType in context.AwardTypes)
		{
			if (CName(GlobalProgramData.TX(awardType, appendsymbols: true) + " " + GlobalProgramData.TX(param1, appendsymbols: true) + " " + GlobalProgramData.TX(param2), parametername))
			{
				context.ParameterAwardIds.Add(resultId);
				break;
			}
		}
	}

	private static void ProcessTalkProcParameters(string parametername, SearchContext context, int[] parameters)
	{
		if (!context.AllTalkProcs && context.TalkProcTypes.Count <= 0)
		{
			return;
		}
		foreach (int num in parameters)
		{
			foreach (int talkProcType in context.TalkProcTypes)
			{
				if (CName(GlobalProgramData.TX(talkProcType, appendsymbols: true) + " " + GlobalProgramData.TX(num, appendsymbols: true), parametername))
				{
					context.ParameterTalkProcIds.Add(num);
					break;
				}
			}
		}
	}

	private static void ProcessTasks(ATaskTempl[] tasks, DataGridView dataGridView, ToolStripProgressBar progressBar, int comparetype, int parametertype, string parametername, string parametervalue, SearchContext context)
	{
		progressBar.Maximum = tasks.Length;
		for (int i = 0; i < tasks.Length; i++)
		{
			SearchCheckCondition(ref dataGridView, tasks[i], comparetype, parametertype, context.ParameterIds, context.AwardTypes, context.ParameterAwardIds, context.TalkProcTypes, context.ParameterTalkProcIds, parametername, parametervalue);
			if (tasks[i].m_nSubCount > 0)
			{
				SearchInSubTask(ref dataGridView, tasks[i], comparetype, parametertype, context.ParameterIds, context.AwardTypes, context.ParameterAwardIds, context.TalkProcTypes, context.ParameterTalkProcIds, parametername, parametervalue);
			}
			progressBar.Value++;
		}
	}
}
