using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class ReplaceWindow : Form
{
	private MainEditor MainWindow;

	private TreeNodeCollection Nodes;

	private string[] ItemsOld;

	private string[] ItemsNew;

	private int ParameterId;

	private ArrayList parameters_properties = new ArrayList(new object[1124]
	{
		401,
		GlobalProgramData.TX(1318),
		0,
		GlobalProgramData.TX(1004),
		1,
		GlobalProgramData.TX(1005),
		2,
		GlobalProgramData.TX(1006),
		3,
		GlobalProgramData.TX(1007),
		4,
		GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5000),
		5,
		GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5001),
		6,
		GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5002),
		7,
		GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5003),
		8,
		GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5004),
		9,
		GlobalProgramData.TX(1008, appendsymbols: true) + " " + GlobalProgramData.TX(5005),
		446,
		GlobalProgramData.TX(1347),
		447,
		GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5000),
		448,
		GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5001),
		449,
		GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5002),
		450,
		GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5003),
		451,
		GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5004),
		452,
		GlobalProgramData.TX(1348, appendsymbols: true) + " " + GlobalProgramData.TX(5005),
		10,
		GlobalProgramData.TX(1009),
		11,
		GlobalProgramData.TX(1010),
		12,
		GlobalProgramData.TX(6071, appendsymbols: true) + " " + GlobalProgramData.TX(5010),
		13,
		GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5000),
		14,
		GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5001),
		15,
		GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5002),
		16,
		GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5003),
		17,
		GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5004),
		18,
		GlobalProgramData.TX(6072, appendsymbols: true) + " " + GlobalProgramData.TX(5005),
		19,
		GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5000),
		20,
		GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5001),
		21,
		GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5002),
		22,
		GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5003),
		23,
		GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5004),
		24,
		GlobalProgramData.TX(6073, appendsymbols: true) + " " + GlobalProgramData.TX(5005),
		25,
		GlobalProgramData.TX(1011),
		26,
		GlobalProgramData.TX(1012),
		453,
		GlobalProgramData.TX(1349),
		454,
		GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5000),
		455,
		GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5001),
		456,
		GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5002),
		457,
		GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5003),
		458,
		GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5004),
		459,
		GlobalProgramData.TX(1350, appendsymbols: true) + " " + GlobalProgramData.TX(5005),
		512,
		GlobalProgramData.TX(1379),
		27,
		GlobalProgramData.TX(1013),
		28,
		GlobalProgramData.TX(1014),
		29,
		GlobalProgramData.TX(1015),
		30,
		GlobalProgramData.TX(1016),
		31,
		GlobalProgramData.TX(1017),
		32,
		GlobalProgramData.TX(1018),
		33,
		GlobalProgramData.TX(1019),
		34,
		GlobalProgramData.TX(1020),
		35,
		GlobalProgramData.TX(1021),
		36,
		GlobalProgramData.TX(1022),
		37,
		GlobalProgramData.TX(1023),
		38,
		GlobalProgramData.TX(1024),
		39,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(1025),
		40,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(1026),
		420,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5104),
		41,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5011),
		42,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5012),
		43,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5013),
		44,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5014),
		45,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5015),
		46,
		GlobalProgramData.TX(6074, appendsymbols: true) + " " + GlobalProgramData.TX(5016),
		47,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(1027),
		48,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(1028),
		421,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5104),
		49,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5011),
		50,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5012),
		51,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5013),
		52,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5014),
		53,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5015),
		54,
		GlobalProgramData.TX(6075, appendsymbols: true) + " " + GlobalProgramData.TX(5016),
		55,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(1029),
		56,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(1030),
		422,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5104),
		57,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5011),
		58,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5012),
		59,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5013),
		60,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5014),
		61,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5015),
		62,
		GlobalProgramData.TX(6076, appendsymbols: true) + " " + GlobalProgramData.TX(5016),
		63,
		GlobalProgramData.TX(1031),
		64,
		GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1032),
		65,
		GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1033),
		66,
		GlobalProgramData.TX(6077, appendsymbols: true) + " X",
		67,
		GlobalProgramData.TX(6077, appendsymbols: true) + " Y",
		68,
		GlobalProgramData.TX(6077, appendsymbols: true) + " Z",
		69,
		GlobalProgramData.TX(1037),
		70,
		GlobalProgramData.TX(1038),
		71,
		GlobalProgramData.TX(1039),
		72,
		GlobalProgramData.TX(1040),
		73,
		GlobalProgramData.TX(1041),
		74,
		GlobalProgramData.TX(1042),
		75,
		GlobalProgramData.TX(1043),
		76,
		GlobalProgramData.TX(1044),
		77,
		GlobalProgramData.TX(1045),
		78,
		GlobalProgramData.TX(1046),
		79,
		GlobalProgramData.TX(1047),
		80,
		GlobalProgramData.TX(1048),
		81,
		GlobalProgramData.TX(1049),
		82,
		GlobalProgramData.TX(1050),
		83,
		GlobalProgramData.TX(1051),
		84,
		GlobalProgramData.TX(1052),
		85,
		GlobalProgramData.TX(1053),
		86,
		GlobalProgramData.TX(1054, appendsymbols: true) + " " + GlobalProgramData.TX(5017),
		87,
		GlobalProgramData.TX(1054, appendsymbols: true) + " " + GlobalProgramData.TX(5018),
		88,
		GlobalProgramData.TX(1054, appendsymbols: true) + " " + GlobalProgramData.TX(5019),
		484,
		GlobalProgramData.TX(1367, appendsymbols: true) + " " + GlobalProgramData.TX(5107),
		485,
		GlobalProgramData.TX(1367, appendsymbols: true) + " " + GlobalProgramData.TX(5108),
		486,
		GlobalProgramData.TX(1367, appendsymbols: true) + " " + GlobalProgramData.TX(5109),
		523,
		GlobalProgramData.TX(1383, appendsymbols: true) + " " + GlobalProgramData.TX(5081),
		524,
		GlobalProgramData.TX(1383, appendsymbols: true) + " " + GlobalProgramData.TX(5082),
		525,
		GlobalProgramData.TX(1383, appendsymbols: true) + " " + GlobalProgramData.TX(5083),
		89,
		GlobalProgramData.TX(1055),
		90,
		GlobalProgramData.TX(1056),
		91,
		GlobalProgramData.TX(1057),
		92,
		GlobalProgramData.TX(1058),
		93,
		GlobalProgramData.TX(1059),
		94,
		GlobalProgramData.TX(1060),
		522,
		GlobalProgramData.TX(1382),
		95,
		GlobalProgramData.TX(1061),
		96,
		GlobalProgramData.TX(1062),
		97,
		GlobalProgramData.TX(1063),
		98,
		GlobalProgramData.TX(1064),
		99,
		GlobalProgramData.TX(1065),
		100,
		GlobalProgramData.TX(1066),
		101,
		GlobalProgramData.TX(1067),
		102,
		GlobalProgramData.TX(1068),
		103,
		GlobalProgramData.TX(1070),
		104,
		GlobalProgramData.TX(1071),
		105,
		GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5023),
		106,
		GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5024),
		107,
		GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5025),
		108,
		GlobalProgramData.TX(1072, appendsymbols: true) + " " + GlobalProgramData.TX(5026),
		109,
		GlobalProgramData.TX(1073),
		110,
		GlobalProgramData.TX(1074),
		111,
		GlobalProgramData.TX(1075),
		112,
		GlobalProgramData.TX(1076),
		113,
		GlobalProgramData.TX(1077),
		114,
		GlobalProgramData.TX(1078),
		115,
		GlobalProgramData.TX(1079),
		116,
		GlobalProgramData.TX(1080),
		117,
		GlobalProgramData.TX(1081),
		118,
		GlobalProgramData.TX(1082),
		119,
		GlobalProgramData.TX(1083),
		552,
		GlobalProgramData.TX(1396),
		371,
		GlobalProgramData.TX(1278),
		390,
		GlobalProgramData.TX(1294),
		391,
		GlobalProgramData.TX(1295),
		392,
		GlobalProgramData.TX(1296),
		402,
		GlobalProgramData.TX(1311),
		403,
		GlobalProgramData.TX(1312),
		428,
		GlobalProgramData.TX(1330),
		429,
		GlobalProgramData.TX(1331),
		430,
		GlobalProgramData.TX(1332),
		487,
		GlobalProgramData.TX(1368),
		526,
		GlobalProgramData.TX(1384),
		435,
		GlobalProgramData.TX(1336),
		436,
		GlobalProgramData.TX(1337),
		437,
		GlobalProgramData.TX(1338),
		460,
		GlobalProgramData.TX(1351),
		461,
		GlobalProgramData.TX(1352),
		462,
		GlobalProgramData.TX(1353),
		463,
		GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		464,
		GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		465,
		GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		466,
		GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		467,
		GlobalProgramData.TX(1354, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		468,
		GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		469,
		GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		470,
		GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		471,
		GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		472,
		GlobalProgramData.TX(1355, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		554,
		GlobalProgramData.TX(1398),
		555,
		GlobalProgramData.TX(1399),
		556,
		GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		557,
		GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		558,
		GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		559,
		GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		560,
		GlobalProgramData.TX(21400, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		561,
		GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		562,
		GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		563,
		GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		564,
		GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		565,
		GlobalProgramData.TX(21401, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		473,
		GlobalProgramData.TX(1356),
		483,
		GlobalProgramData.TX(1366),
		513,
		GlobalProgramData.TX(1380),
		514,
		GlobalProgramData.TX(1381),
		515,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1442),
		516,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1443),
		517,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1444),
		518,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5071),
		519,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5072),
		520,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5073),
		521,
		GlobalProgramData.TX(6187, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5074),
		120,
		GlobalProgramData.TX(1084),
		121,
		GlobalProgramData.TX(1085),
		122,
		GlobalProgramData.TX(1086),
		123,
		GlobalProgramData.TX(1087),
		124,
		GlobalProgramData.TX(1088),
		125,
		GlobalProgramData.TX(1089),
		126,
		GlobalProgramData.TX(1090),
		127,
		GlobalProgramData.TX(1091),
		128,
		GlobalProgramData.TX(1092),
		129,
		GlobalProgramData.TX(1093),
		130,
		GlobalProgramData.TX(1094),
		131,
		GlobalProgramData.TX(1095),
		132,
		GlobalProgramData.TX(1096),
		133,
		GlobalProgramData.TX(1097),
		134,
		GlobalProgramData.TX(1098),
		135,
		GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5027),
		136,
		GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
		137,
		GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5029),
		138,
		GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5030),
		139,
		GlobalProgramData.TX(1099, appendsymbols: true) + " " + GlobalProgramData.TX(5031),
		140,
		GlobalProgramData.TX(1100),
		141,
		GlobalProgramData.TX(1101),
		372,
		GlobalProgramData.TX(1279),
		142,
		GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5027),
		143,
		GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
		144,
		GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5029),
		145,
		GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5030),
		146,
		GlobalProgramData.TX(1102, appendsymbols: true) + " " + GlobalProgramData.TX(5031),
		147,
		GlobalProgramData.TX(1105),
		148,
		GlobalProgramData.TX(1106),
		149,
		GlobalProgramData.TX(1107),
		150,
		GlobalProgramData.TX(1108),
		151,
		GlobalProgramData.TX(1109),
		404,
		GlobalProgramData.TX(1110, appendsymbols: true) + " " + GlobalProgramData.TX(5101),
		152,
		GlobalProgramData.TX(1110, appendsymbols: true) + " " + GlobalProgramData.TX(5102),
		153,
		GlobalProgramData.TX(1111),
		154,
		GlobalProgramData.TX(1112),
		155,
		GlobalProgramData.TX(1113),
		156,
		GlobalProgramData.TX(1114),
		157,
		GlobalProgramData.TX(1115),
		158,
		GlobalProgramData.TX(1116),
		159,
		GlobalProgramData.TX(1117),
		160,
		GlobalProgramData.TX(1118),
		161,
		GlobalProgramData.TX(1119),
		162,
		GlobalProgramData.TX(1140),
		163,
		GlobalProgramData.TX(1141),
		164,
		GlobalProgramData.TX(1142),
		165,
		GlobalProgramData.TX(1143),
		166,
		GlobalProgramData.TX(1144),
		167,
		GlobalProgramData.TX(1145),
		168,
		GlobalProgramData.TX(1146),
		169,
		GlobalProgramData.TX(1147),
		170,
		GlobalProgramData.TX(1148),
		171,
		GlobalProgramData.TX(1149),
		172,
		GlobalProgramData.TX(1150),
		173,
		GlobalProgramData.TX(1151),
		174,
		GlobalProgramData.TX(1152),
		175,
		GlobalProgramData.TX(1153),
		176,
		GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5000),
		177,
		GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5001),
		178,
		GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5002),
		179,
		GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5003),
		180,
		GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5004),
		181,
		GlobalProgramData.TX(1154, appendsymbols: true) + " " + GlobalProgramData.TX(5005),
		182,
		GlobalProgramData.TX(1155),
		405,
		GlobalProgramData.TX(1319),
		183,
		GlobalProgramData.TX(1156),
		184,
		GlobalProgramData.TX(1157),
		406,
		GlobalProgramData.TX(1158, appendsymbols: true) + " " + GlobalProgramData.TX(5101),
		185,
		GlobalProgramData.TX(1158, appendsymbols: true) + " " + GlobalProgramData.TX(5102),
		186,
		GlobalProgramData.TX(1159),
		187,
		GlobalProgramData.TX(1160),
		188,
		GlobalProgramData.TX(1161),
		189,
		GlobalProgramData.TX(1162),
		190,
		GlobalProgramData.TX(1163),
		191,
		GlobalProgramData.TX(1164),
		192,
		GlobalProgramData.TX(1165),
		193,
		GlobalProgramData.TX(1166),
		194,
		GlobalProgramData.TX(1167),
		195,
		GlobalProgramData.TX(1168),
		196,
		GlobalProgramData.TX(1169),
		197,
		GlobalProgramData.TX(1170),
		198,
		GlobalProgramData.TX(1171),
		199,
		GlobalProgramData.TX(1172),
		200,
		GlobalProgramData.TX(1173),
		201,
		GlobalProgramData.TX(1174),
		202,
		GlobalProgramData.TX(1175),
		203,
		GlobalProgramData.TX(1176),
		204,
		GlobalProgramData.TX(1177),
		205,
		GlobalProgramData.TX(1178),
		206,
		GlobalProgramData.TX(1179),
		207,
		GlobalProgramData.TX(1180),
		208,
		GlobalProgramData.TX(1181),
		209,
		GlobalProgramData.TX(1182),
		210,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5032),
		211,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5033),
		212,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5034),
		213,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5035),
		214,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5036),
		215,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5037),
		216,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5038),
		407,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5103),
		217,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5039),
		218,
		GlobalProgramData.TX(1183, appendsymbols: true) + " " + GlobalProgramData.TX(5040),
		219,
		GlobalProgramData.TX(1184),
		220,
		GlobalProgramData.TX(1185),
		221,
		GlobalProgramData.TX(1186),
		222,
		GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		223,
		GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		224,
		GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		225,
		GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		226,
		GlobalProgramData.TX(1187, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		227,
		GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		228,
		GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		229,
		GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		230,
		GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		231,
		GlobalProgramData.TX(1188, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		488,
		GlobalProgramData.TX(1369),
		489,
		GlobalProgramData.TX(1370),
		490,
		GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		491,
		GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		492,
		GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		493,
		GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		494,
		GlobalProgramData.TX(1371, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		495,
		GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		496,
		GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		497,
		GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		498,
		GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		499,
		GlobalProgramData.TX(1372, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		527,
		GlobalProgramData.TX(1385),
		528,
		GlobalProgramData.TX(1386),
		529,
		GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		530,
		GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		531,
		GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		532,
		GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		533,
		GlobalProgramData.TX(1387, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		534,
		GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		535,
		GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		536,
		GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		537,
		GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		538,
		GlobalProgramData.TX(1388, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		232,
		GlobalProgramData.TX(1189),
		233,
		GlobalProgramData.TX(1190),
		234,
		GlobalProgramData.TX(1191),
		235,
		GlobalProgramData.TX(1192),
		236,
		GlobalProgramData.TX(1193),
		237,
		GlobalProgramData.TX(1194),
		238,
		GlobalProgramData.TX(1195),
		239,
		GlobalProgramData.TX(1196),
		240,
		GlobalProgramData.TX(1197),
		241,
		GlobalProgramData.TX(1198),
		242,
		GlobalProgramData.TX(1199),
		243,
		GlobalProgramData.TX(1200),
		244,
		GlobalProgramData.TX(1201),
		245,
		GlobalProgramData.TX(1202),
		246,
		GlobalProgramData.TX(1203),
		247,
		GlobalProgramData.TX(1204),
		248,
		GlobalProgramData.TX(1205),
		249,
		GlobalProgramData.TX(1206),
		250,
		GlobalProgramData.TX(1207, appendsymbols: true) + " " + GlobalProgramData.TX(5046),
		251,
		GlobalProgramData.TX(1208),
		252,
		GlobalProgramData.TX(1209),
		253,
		GlobalProgramData.TX(1210),
		254,
		GlobalProgramData.TX(1211),
		255,
		GlobalProgramData.TX(1212),
		256,
		GlobalProgramData.TX(1213),
		257,
		GlobalProgramData.TX(1214),
		258,
		GlobalProgramData.TX(1215),
		259,
		GlobalProgramData.TX(1216),
		260,
		GlobalProgramData.TX(1217),
		261,
		GlobalProgramData.TX(1218),
		262,
		GlobalProgramData.TX(1219),
		263,
		GlobalProgramData.TX(1220),
		264,
		GlobalProgramData.TX(1221),
		265,
		GlobalProgramData.TX(1277),
		266,
		GlobalProgramData.TX(1222),
		267,
		GlobalProgramData.TX(1223),
		268,
		GlobalProgramData.TX(1224),
		269,
		GlobalProgramData.TX(1225),
		270,
		GlobalProgramData.TX(1226),
		271,
		GlobalProgramData.TX(1227),
		272,
		GlobalProgramData.TX(1228),
		273,
		GlobalProgramData.TX(1229),
		274,
		GlobalProgramData.TX(1230),
		275,
		GlobalProgramData.TX(1231),
		276,
		GlobalProgramData.TX(1232),
		277,
		GlobalProgramData.TX(1233),
		278,
		GlobalProgramData.TX(1234),
		279,
		GlobalProgramData.TX(1235),
		280,
		GlobalProgramData.TX(1236),
		281,
		GlobalProgramData.TX(1237),
		376,
		GlobalProgramData.TX(1283),
		377,
		GlobalProgramData.TX(1284),
		378,
		GlobalProgramData.TX(1285),
		393,
		GlobalProgramData.TX(1297),
		394,
		GlobalProgramData.TX(1298),
		395,
		GlobalProgramData.TX(1299),
		396,
		GlobalProgramData.TX(1300),
		397,
		GlobalProgramData.TX(1301),
		398,
		GlobalProgramData.TX(1302),
		399,
		GlobalProgramData.TX(1303),
		408,
		GlobalProgramData.TX(1313),
		409,
		GlobalProgramData.TX(1314),
		410,
		GlobalProgramData.TX(1315),
		411,
		GlobalProgramData.TX(1316),
		412,
		GlobalProgramData.TX(1317),
		413,
		GlobalProgramData.TX(1322),
		414,
		GlobalProgramData.TX(1323),
		425,
		GlobalProgramData.TX(1327),
		426,
		GlobalProgramData.TX(1328),
		431,
		GlobalProgramData.TX(1333, appendsymbols: true) + " " + GlobalProgramData.TX(5101),
		432,
		GlobalProgramData.TX(1333, appendsymbols: true) + " " + GlobalProgramData.TX(5102),
		433,
		GlobalProgramData.TX(1334),
		438,
		GlobalProgramData.TX(1339),
		439,
		GlobalProgramData.TX(1340),
		440,
		GlobalProgramData.TX(1341),
		441,
		GlobalProgramData.TX(1342),
		442,
		GlobalProgramData.TX(1343),
		443,
		GlobalProgramData.TX(1344),
		444,
		GlobalProgramData.TX(1345),
		474,
		GlobalProgramData.TX(1357),
		475,
		GlobalProgramData.TX(1358),
		476,
		GlobalProgramData.TX(1359),
		477,
		GlobalProgramData.TX(1360),
		478,
		GlobalProgramData.TX(1361),
		479,
		GlobalProgramData.TX(1362),
		282,
		GlobalProgramData.TX(1238),
		283,
		GlobalProgramData.TX(1239),
		284,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5047),
		285,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5048),
		286,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5049),
		287,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5050),
		288,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5051),
		289,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5052),
		290,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5053),
		291,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5054),
		292,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5055),
		293,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5056),
		294,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5087),
		295,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5088),
		296,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5088),
		297,
		GlobalProgramData.TX(1240, appendsymbols: true) + " " + GlobalProgramData.TX(5088),
		298,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5057),
		299,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5058),
		300,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5059),
		301,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5060),
		302,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5061),
		303,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5062),
		304,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5063),
		305,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5064),
		306,
		GlobalProgramData.TX(1241, appendsymbols: true) + " " + GlobalProgramData.TX(5065),
		373,
		GlobalProgramData.TX(1280),
		307,
		GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5027),
		308,
		GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
		309,
		GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5029),
		310,
		GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5030),
		311,
		GlobalProgramData.TX(1242, appendsymbols: true) + " " + GlobalProgramData.TX(5031),
		312,
		GlobalProgramData.TX(1243),
		313,
		GlobalProgramData.TX(1244),
		314,
		GlobalProgramData.TX(1245),
		315,
		GlobalProgramData.TX(1246),
		316,
		GlobalProgramData.TX(1247),
		317,
		GlobalProgramData.TX(1248),
		318,
		GlobalProgramData.TX(1249),
		319,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(1250),
		423,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5104),
		320,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5011),
		321,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5012),
		322,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5013),
		323,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5014),
		324,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5015),
		325,
		GlobalProgramData.TX(6078, appendsymbols: true) + " " + GlobalProgramData.TX(5016),
		326,
		GlobalProgramData.TX(1251),
		327,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1252),
		328,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1253),
		329,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1254),
		330,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1255),
		331,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1256),
		332,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1257),
		379,
		GlobalProgramData.TX(6079, appendsymbols: true) + " " + GlobalProgramData.TX(1286),
		333,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(1258),
		424,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5104),
		334,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5011),
		335,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5012),
		336,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5013),
		337,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5014),
		338,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5015),
		339,
		GlobalProgramData.TX(6080, appendsymbols: true) + " " + GlobalProgramData.TX(5016),
		340,
		GlobalProgramData.TX(1259),
		341,
		GlobalProgramData.TX(1260),
		342,
		GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		343,
		GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		344,
		GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		345,
		GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		346,
		GlobalProgramData.TX(1261, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		347,
		GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		348,
		GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		349,
		GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		350,
		GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		351,
		GlobalProgramData.TX(1262, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		500,
		GlobalProgramData.TX(1373),
		501,
		GlobalProgramData.TX(1374),
		502,
		GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		503,
		GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		504,
		GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		505,
		GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		506,
		GlobalProgramData.TX(1375, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		507,
		GlobalProgramData.TX(1376, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		508,
		GlobalProgramData.TX(1376, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		509,
		GlobalProgramData.TX(1376, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		510,
		GlobalProgramData.TX(1376, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		511,
		GlobalProgramData.TX(1376, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		539,
		GlobalProgramData.TX(1389),
		540,
		GlobalProgramData.TX(1390),
		541,
		GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		542,
		GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		543,
		GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		544,
		GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		545,
		GlobalProgramData.TX(1391, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		546,
		GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5041),
		547,
		GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5042),
		548,
		GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5043),
		549,
		GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5044),
		550,
		GlobalProgramData.TX(1392, appendsymbols: true) + " " + GlobalProgramData.TX(5045),
		352,
		GlobalProgramData.TX(1265),
		415,
		GlobalProgramData.TX(1324),
		353,
		GlobalProgramData.TX(1266),
		354,
		GlobalProgramData.TX(1267),
		355,
		GlobalProgramData.TX(1268),
		356,
		GlobalProgramData.TX(1269),
		357,
		GlobalProgramData.TX(1270),
		417,
		GlobalProgramData.TX(1325),
		358,
		GlobalProgramData.TX(1271),
		359,
		GlobalProgramData.TX(1272),
		360,
		GlobalProgramData.TX(1273),
		361,
		GlobalProgramData.TX(1274, appendsymbols: true) + " " + GlobalProgramData.TX(5068),
		362,
		GlobalProgramData.TX(1274, appendsymbols: true) + " " + GlobalProgramData.TX(5069),
		374,
		GlobalProgramData.TX(1281),
		375,
		GlobalProgramData.TX(1282),
		380,
		GlobalProgramData.TX(1287),
		445,
		GlobalProgramData.TX(1346),
		480,
		GlobalProgramData.TX(1363),
		481,
		GlobalProgramData.TX(1364),
		482,
		GlobalProgramData.TX(1365),
		382,
		GlobalProgramData.TX(1289),
		383,
		GlobalProgramData.TX(1290),
		384,
		GlobalProgramData.TX(1291, appendsymbols: true) + " " + GlobalProgramData.TX(5091),
		385,
		GlobalProgramData.TX(1291, appendsymbols: true) + " " + GlobalProgramData.TX(5092),
		386,
		GlobalProgramData.TX(1292, appendsymbols: true) + " " + GlobalProgramData.TX(5093),
		387,
		GlobalProgramData.TX(1292, appendsymbols: true) + " " + GlobalProgramData.TX(5094),
		418,
		GlobalProgramData.TX(1293, appendsymbols: true) + " " + GlobalProgramData.TX(5101),
		388,
		GlobalProgramData.TX(1293, appendsymbols: true) + " " + GlobalProgramData.TX(5095),
		389,
		GlobalProgramData.TX(1293, appendsymbols: true) + " " + GlobalProgramData.TX(5096),
		400,
		GlobalProgramData.TX(1304),
		419,
		GlobalProgramData.TX(1321),
		427,
		GlobalProgramData.TX(1329),
		551,
		GlobalProgramData.TX(1395),
		553,
		GlobalProgramData.TX(1397),
		367,
		GlobalProgramData.TX(1604),
		368,
		GlobalProgramData.TX(1605),
		369,
		GlobalProgramData.TX(1606),
		370,
		GlobalProgramData.TX(1607),
		381,
		GlobalProgramData.TX(1608),
		566,
		"Frequency Num",
		567,
		"Show Method"
	});

	private ArrayList parameters_awards = new ArrayList(new object[224]
	{
		0,
		GlobalProgramData.TX(1275),
		1,
		GlobalProgramData.TX(1276),
		2,
		GlobalProgramData.TX(1412),
		3,
		GlobalProgramData.TX(1413),
		4,
		GlobalProgramData.TX(1414),
		5,
		GlobalProgramData.TX(1415),
		97,
		GlobalProgramData.TX(1493),
		6,
		GlobalProgramData.TX(1416),
		7,
		GlobalProgramData.TX(1417),
		8,
		GlobalProgramData.TX(1418),
		9,
		GlobalProgramData.TX(1419),
		10,
		GlobalProgramData.TX(1420),
		11,
		GlobalProgramData.TX(1421),
		12,
		GlobalProgramData.TX(1422),
		13,
		GlobalProgramData.TX(1423),
		14,
		GlobalProgramData.TX(1424),
		15,
		GlobalProgramData.TX(1425),
		16,
		GlobalProgramData.TX(1426),
		17,
		GlobalProgramData.TX(1427),
		18,
		GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1428),
		101,
		GlobalProgramData.TX(6077, appendsymbols: true) + " " + GlobalProgramData.TX(1497),
		19,
		GlobalProgramData.TX(6077, appendsymbols: true) + " X",
		20,
		GlobalProgramData.TX(6077, appendsymbols: true) + " Y",
		21,
		GlobalProgramData.TX(6077, appendsymbols: true) + " Z",
		22,
		GlobalProgramData.TX(1432),
		23,
		GlobalProgramData.TX(1433),
		24,
		GlobalProgramData.TX(1434),
		25,
		GlobalProgramData.TX(1435),
		26,
		GlobalProgramData.TX(1436),
		27,
		GlobalProgramData.TX(1437),
		28,
		GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1440),
		29,
		GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5027),
		30,
		GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5028),
		31,
		GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5029),
		32,
		GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5030),
		33,
		GlobalProgramData.TX(1439, appendsymbols: true) + " " + GlobalProgramData.TX(1441, appendsymbols: true) + " " + GlobalProgramData.TX(5031),
		34,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1442),
		35,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1443),
		36,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1444),
		37,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5071),
		38,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5072),
		39,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5073),
		40,
		GlobalProgramData.TX(6081, appendsymbols: true) + " " + GlobalProgramData.TX(1445, appendsymbols: true) + " " + GlobalProgramData.TX(5074),
		41,
		GlobalProgramData.TX(1446),
		42,
		GlobalProgramData.TX(1447),
		43,
		GlobalProgramData.TX(1448),
		44,
		GlobalProgramData.TX(1449),
		45,
		GlobalProgramData.TX(1450),
		46,
		GlobalProgramData.TX(1451),
		47,
		GlobalProgramData.TX(1452),
		98,
		GlobalProgramData.TX(1494),
		48,
		GlobalProgramData.TX(1453),
		49,
		GlobalProgramData.TX(1454),
		50,
		GlobalProgramData.TX(1455),
		51,
		GlobalProgramData.TX(1456),
		52,
		GlobalProgramData.TX(1457),
		53,
		GlobalProgramData.TX(1458),
		54,
		GlobalProgramData.TX(1459),
		55,
		GlobalProgramData.TX(1460),
		56,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1461),
		57,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5075),
		58,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5076),
		59,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5077),
		60,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5078),
		61,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5079),
		62,
		GlobalProgramData.TX(6082, appendsymbols: true) + " " + GlobalProgramData.TX(1462, appendsymbols: true) + " " + GlobalProgramData.TX(5080),
		63,
		GlobalProgramData.TX(1463, appendsymbols: true) + " " + GlobalProgramData.TX(5017),
		64,
		GlobalProgramData.TX(1463, appendsymbols: true) + " " + GlobalProgramData.TX(5018),
		65,
		GlobalProgramData.TX(1463, appendsymbols: true) + " " + GlobalProgramData.TX(5019),
		108,
		GlobalProgramData.TX(1504, appendsymbols: true) + " " + GlobalProgramData.TX(5107),
		109,
		GlobalProgramData.TX(1504, appendsymbols: true) + " " + GlobalProgramData.TX(5108),
		110,
		GlobalProgramData.TX(1504, appendsymbols: true) + " " + GlobalProgramData.TX(5109),
		66,
		GlobalProgramData.TX(1464, appendsymbols: true) + " " + GlobalProgramData.TX(5081),
		67,
		GlobalProgramData.TX(1464, appendsymbols: true) + " " + GlobalProgramData.TX(5082),
		68,
		GlobalProgramData.TX(1464, appendsymbols: true) + " " + GlobalProgramData.TX(5083),
		69,
		GlobalProgramData.TX(1465),
		70,
		GlobalProgramData.TX(1466),
		71,
		GlobalProgramData.TX(1467),
		72,
		GlobalProgramData.TX(1468),
		73,
		GlobalProgramData.TX(1471),
		74,
		GlobalProgramData.TX(1472),
		75,
		GlobalProgramData.TX(1473),
		76,
		GlobalProgramData.TX(1474),
		77,
		GlobalProgramData.TX(1475),
		78,
		GlobalProgramData.TX(1476, appendsymbols: true) + " " + GlobalProgramData.TX(5085),
		79,
		GlobalProgramData.TX(1476, appendsymbols: true) + " " + GlobalProgramData.TX(5086),
		80,
		GlobalProgramData.TX(1477),
		81,
		GlobalProgramData.TX(1478),
		82,
		GlobalProgramData.TX(1479),
		83,
		GlobalProgramData.TX(1480),
		84,
		GlobalProgramData.TX(1481),
		85,
		GlobalProgramData.TX(1482),
		86,
		GlobalProgramData.TX(1483),
		87,
		GlobalProgramData.TX(1484),
		88,
		GlobalProgramData.TX(1485),
		89,
		GlobalProgramData.TX(1486),
		90,
		GlobalProgramData.TX(1487),
		91,
		GlobalProgramData.TX(1488, appendsymbols: true) + " " + GlobalProgramData.TX(5097),
		92,
		GlobalProgramData.TX(1488, appendsymbols: true) + " " + GlobalProgramData.TX(5098),
		93,
		GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1489),
		94,
		GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1490),
		95,
		GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1491),
		96,
		GlobalProgramData.TX(6125, appendsymbols: true) + " " + GlobalProgramData.TX(1492),
		99,
		GlobalProgramData.TX(1495),
		100,
		GlobalProgramData.TX(1496),
		102,
		GlobalProgramData.TX(1498),
		103,
		GlobalProgramData.TX(1499),
		104,
		GlobalProgramData.TX(1500),
		105,
		GlobalProgramData.TX(1501),
		106,
		GlobalProgramData.TX(1502),
		107,
		GlobalProgramData.TX(1503),
		111,
		GlobalProgramData.TX(1505)
	});

	private IContainer components = null;

	private TextBox textBox_OldValue;

	private Button button_Replace;

	private RadioButton radioButton_All;

	private RadioButton radioButton_Marked;

	private ComboBox comboBox_ReplaceType;

	private TextBox textBox_NewValue;

	private ComboBox comboBox_Parameters;

	private RadioButton radioButton_SetNewValue;

	private RadioButton radioButton_ReplaceOldValue;

	private CheckBox checkBox_NewValue;

	private RadioButton radioButton_Properties;

	private RadioButton radioButton_Awards;

	private Button button_Cancel;

	private Label label1;

	private Label label2;

	private Label label3;

	private Label label4;

	private CheckBox checkBox_m_Award_S;

	private CheckBox checkBox_m_Award_F;

	private CheckBox checkBox_m_AwByRatio_S;

	private CheckBox checkBox_m_AwByRatio_F;

	private ComboBox comboBox_OldValue;

	private ComboBox comboBox_NewValue;

	private CheckBox checkBox_m_AwByItems_S;

	private CheckBox checkBox_m_AwByItems_F;

	private CheckBox checkBox_AwByTaskEventRatio_S;

	private CheckBox checkBox_AwByTaskEventRatio_F;

	private CheckBox checkBox_AwByCarrierHp_S;

	private CheckBox checkBox_AwByCarrierHp_F;

	private CheckBox checkBox_AwByVar_S;

	private CheckBox checkBox_AwByVar_F;

	public ReplaceWindow(MainEditor MainWindow, TreeNodeCollection Nodes)
	{
		InitializeComponent();
		this.MainWindow = MainWindow;
		this.Nodes = Nodes;
		SetLocalization();
		comboBox_Parameters_SetItems();
		comboBox_ReplaceType.SelectedIndex = 0;
	}

	private void radioButton_All_Click(object sender, EventArgs e)
	{
		if (!radioButton_All.Checked)
		{
			radioButton_All.Checked = true;
			radioButton_Marked.Checked = false;
		}
	}

	private void radioButton_Marked_Click(object sender, EventArgs e)
	{
		if (!radioButton_Marked.Checked)
		{
			radioButton_Marked.Checked = true;
			radioButton_All.Checked = false;
		}
	}

	private void radioButton_SetNewValue_Click(object sender, EventArgs e)
	{
		if (!radioButton_SetNewValue.Checked)
		{
			radioButton_SetNewValue.Checked = true;
			radioButton_ReplaceOldValue.Checked = false;
		}
	}

	private void radioButton_ReplaceOldValue_Click(object sender, EventArgs e)
	{
		if (!radioButton_ReplaceOldValue.Checked)
		{
			radioButton_ReplaceOldValue.Checked = true;
			radioButton_SetNewValue.Checked = false;
		}
	}

	private void radioButton_Properties_Click(object sender, EventArgs e)
	{
		if (!radioButton_Properties.Checked)
		{
			radioButton_Properties.Checked = true;
			radioButton_Awards.Checked = false;
			comboBox_Parameters_SetItems();
		}
	}

	private void radioButton_Awards_Click(object sender, EventArgs e)
	{
		if (!radioButton_Awards.Checked)
		{
			radioButton_Awards.Checked = true;
			radioButton_Properties.Checked = false;
			comboBox_Parameters_SetItems();
		}
	}

	private void button_Replace_Click(object sender, EventArgs e)
	{
		if (GlobalProgramData.Tasks != null && Nodes != null && Nodes.Count == GlobalProgramData.Tasks.Length)
		{
			MainWindow.treeView_tasks.BeginUpdate();
			for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
			{
				Raplace(GlobalProgramData.Tasks[i], Nodes[i]);
			}
			MainWindow.treeView_tasks.EndUpdate();
			MainWindow.logic_select_task(null, null);
		}
	}

	public static bool RB(bool CurrentValue, bool NewValue)
	{
		bool flag = CurrentValue;
		return NewValue;
	}

	public static byte ReplaceByte(byte CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		byte result = CurrentValue;
		try
		{
			byte b = 0;
			float num = 0f;
			if (stOldValue != "")
			{
				b = Convert.ToByte(stOldValue);
			}
			if (stNewValue != "")
			{
				num = Convert.ToSingle(stNewValue);
			}
			if (SetNewValue)
			{
				switch (ReplaceType)
				{
				case 0:
					result = Convert.ToByte(num);
					break;
				case 1:
					result = Convert.ToByte((float)(int)CurrentValue + num);
					break;
				case 2:
					result = Convert.ToByte((float)(int)CurrentValue - num);
					break;
				case 3:
					result = Convert.ToByte((float)(int)CurrentValue * num);
					break;
				case 4:
					result = Convert.ToByte((float)(int)CurrentValue / num);
					break;
				}
			}
			else if (CurrentValue == b)
			{
				switch (ReplaceType)
				{
				case 0:
					result = Convert.ToByte(num);
					break;
				case 1:
					result = Convert.ToByte((float)(int)CurrentValue + num);
					break;
				case 2:
					result = Convert.ToByte((float)(int)CurrentValue - num);
					break;
				case 3:
					result = Convert.ToByte((float)(int)CurrentValue * num);
					break;
				case 4:
					result = Convert.ToByte((float)(int)CurrentValue / num);
					break;
				}
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
		return result;
	}

	public static byte ReplaceByteCombo(byte CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		byte result = CurrentValue;
		byte b = 0;
		float value = 0f;
		if (stOldValue != "")
		{
			b = Convert.ToByte(stOldValue);
		}
		if (stNewValue != "")
		{
			value = Convert.ToSingle(stNewValue);
		}
		if (SetNewValue)
		{
			result = Convert.ToByte(value);
		}
		else if (CurrentValue == b)
		{
			result = Convert.ToByte(value);
		}
		return result;
	}

	public static short ReplaceShort(short CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		short result = CurrentValue;
		try
		{
			short num = 0;
			float num2 = 0f;
			if (stOldValue != "")
			{
				num = Convert.ToInt16(stOldValue);
			}
			if (stNewValue != "")
			{
				num2 = Convert.ToSingle(stNewValue);
			}
			if (SetNewValue)
			{
				switch (ReplaceType)
				{
				case 0:
					result = Convert.ToInt16(num2);
					break;
				case 1:
					result = Convert.ToInt16((float)CurrentValue + num2);
					break;
				case 2:
					result = Convert.ToInt16((float)CurrentValue - num2);
					break;
				case 3:
					result = Convert.ToInt16((float)CurrentValue * num2);
					break;
				case 4:
					result = Convert.ToInt16((float)CurrentValue / num2);
					break;
				}
			}
			else if (CurrentValue == num)
			{
				switch (ReplaceType)
				{
				case 0:
					result = Convert.ToInt16(num2);
					break;
				case 1:
					result = Convert.ToInt16((float)CurrentValue + num2);
					break;
				case 2:
					result = Convert.ToInt16((float)CurrentValue - num2);
					break;
				case 3:
					result = Convert.ToInt16((float)CurrentValue * num2);
					break;
				case 4:
					result = Convert.ToInt16((float)CurrentValue / num2);
					break;
				}
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
		return result;
	}

	public static short ReplaceShortCombo(short CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		short result = CurrentValue;
		int num = 0;
		float value = 0f;
		if (stOldValue != "")
		{
			num = Convert.ToInt16(stOldValue);
		}
		if (stNewValue != "")
		{
			value = Convert.ToSingle(stNewValue);
		}
		if (SetNewValue)
		{
			result = Convert.ToInt16(value);
		}
		else if (CurrentValue == num)
		{
			result = Convert.ToInt16(value);
		}
		return result;
	}

	public static int RI(int CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		int result = CurrentValue;
		try
		{
			int num = 0;
			float num2 = 0f;
			if (stOldValue != "")
			{
				num = Convert.ToInt32(stOldValue);
			}
			if (stNewValue != "")
			{
				num2 = Convert.ToSingle(stNewValue);
			}
			if (SetNewValue)
			{
				switch (ReplaceType)
				{
				case 0:
					result = Convert.ToInt32(num2);
					break;
				case 1:
					result = Convert.ToInt32((float)CurrentValue + num2);
					break;
				case 2:
					result = Convert.ToInt32((float)CurrentValue - num2);
					break;
				case 3:
					result = Convert.ToInt32((float)CurrentValue * num2);
					break;
				case 4:
					result = Convert.ToInt32((float)CurrentValue / num2);
					break;
				}
			}
			else if (CurrentValue == num)
			{
				switch (ReplaceType)
				{
				case 0:
					result = Convert.ToInt32(num2);
					break;
				case 1:
					result = Convert.ToInt32((float)CurrentValue + num2);
					break;
				case 2:
					result = Convert.ToInt32((float)CurrentValue - num2);
					break;
				case 3:
					result = Convert.ToInt32((float)CurrentValue * num2);
					break;
				case 4:
					result = Convert.ToInt32((float)CurrentValue / num2);
					break;
				}
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
		return result;
	}

	public static int RIC(int CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		int result = CurrentValue;
		int num = 0;
		float value = 0f;
		if (stOldValue != "")
		{
			num = Convert.ToInt32(stOldValue);
		}
		if (stNewValue != "")
		{
			value = Convert.ToSingle(stNewValue);
		}
		if (SetNewValue)
		{
			result = Convert.ToInt32(value);
		}
		else if (CurrentValue == num)
		{
			result = Convert.ToInt32(value);
		}
		return result;
	}

	public static float ReplaceFloat(float CurrentValue, string stOldValue, string stNewValue, bool SetNewValue, int ReplaceType)
	{
		float result = CurrentValue;
		try
		{
			float num = 0f;
			float num2 = 0f;
			if (stOldValue != "")
			{
				num = Convert.ToSingle(stOldValue);
			}
			if (stNewValue != "")
			{
				num2 = Convert.ToSingle(stNewValue);
			}
			if (SetNewValue)
			{
				switch (ReplaceType)
				{
				case 0:
					result = num2;
					break;
				case 1:
					result = CurrentValue + num2;
					break;
				case 2:
					result = CurrentValue - num2;
					break;
				case 3:
					result = CurrentValue * num2;
					break;
				case 4:
					result = CurrentValue / num2;
					break;
				}
			}
			else if (CurrentValue == num)
			{
				switch (ReplaceType)
				{
				case 0:
					result = num2;
					break;
				case 1:
					result = CurrentValue + num2;
					break;
				case 2:
					result = CurrentValue - num2;
					break;
				case 3:
					result = CurrentValue * num2;
					break;
				case 4:
					result = CurrentValue / num2;
					break;
				}
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
		return result;
	}

	private void Raplace(ATaskTempl t, TreeNode n)
	{
		string stOldValue = textBox_OldValue.Text;
		string stNewValue = textBox_NewValue.Text;
		bool flag = true;
		if (radioButton_Marked.Checked && !n.Checked)
		{
			flag = false;
		}
		if (flag)
		{
			if (radioButton_Properties.Checked)
			{
				switch (ParameterId)
				{
				case 0:
					if (comboBox_OldValue.SelectedIndex < 13)
					{
						stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					}
					else
					{
						switch (comboBox_OldValue.SelectedIndex)
						{
						case 13:
							stOldValue = 100.ToString();
							break;
						case 14:
							stOldValue = 101.ToString();
							break;
						case 15:
							stOldValue = 102.ToString();
							break;
						case 16:
							stOldValue = 103.ToString();
							break;
						case 17:
							stOldValue = 104.ToString();
							break;
						case 18:
							stOldValue = 105.ToString();
							break;
						case 19:
							stOldValue = 106.ToString();
							break;
						case 20:
							stOldValue = 107.ToString();
							break;
						case 21:
							stOldValue = 108.ToString();
							break;
						case 22:
							stOldValue = 109.ToString();
							break;
						case 23:
							stOldValue = 110.ToString();
							break;
						}
					}
					if (comboBox_NewValue.SelectedIndex < 13)
					{
						stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					}
					else
					{
						switch (comboBox_NewValue.SelectedIndex)
						{
						case 13:
							stNewValue = 100.ToString();
							break;
						case 14:
							stNewValue = 101.ToString();
							break;
						case 15:
							stNewValue = 102.ToString();
							break;
						case 16:
							stNewValue = 103.ToString();
							break;
						case 17:
							stNewValue = 104.ToString();
							break;
						case 18:
							stNewValue = 105.ToString();
							break;
						case 19:
							stNewValue = 106.ToString();
							break;
						case 20:
							stNewValue = 107.ToString();
							break;
						case 21:
							stNewValue = 108.ToString();
							break;
						case 22:
							stNewValue = 109.ToString();
							break;
						case 23:
							stNewValue = 110.ToString();
							break;
						}
					}
					t.m_ulType = RIC(t.m_ulType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					GlobalFunctions.UpdateNode(n, t, 1, GlobalProgramData.imageList2.Images.Count - 1);
					MainWindow.textBox_m_szName.ForeColor = n.ForeColor;
					break;
				case 1:
					t.m_ulTimeLimit = RI(t.m_ulTimeLimit, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 2:
					t.m_bOfflineFail = RB(t.m_bOfflineFail, checkBox_NewValue.Checked);
					break;
				case 3:
					t.m_bAbsFail = RB(t.m_bAbsFail, checkBox_NewValue.Checked);
					break;
				case 4:
					t.m_tmAbsFailTime.year = RI(t.m_tmAbsFailTime.year, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 5:
					t.m_tmAbsFailTime.month = RI(t.m_tmAbsFailTime.month, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 6:
					t.m_tmAbsFailTime.day = RI(t.m_tmAbsFailTime.day, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 7:
					t.m_tmAbsFailTime.hour = RI(t.m_tmAbsFailTime.hour, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 8:
					t.m_tmAbsFailTime.min = RI(t.m_tmAbsFailTime.min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 9:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_tmAbsFailTime.wday = RIC(t.m_tmAbsFailTime.wday, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 10:
					t.m_bItemNotTakeOff = RB(t.m_bItemNotTakeOff, checkBox_NewValue.Checked);
					break;
				case 11:
					t.m_bAbsTime = RB(t.m_bAbsTime, checkBox_NewValue.Checked);
					break;
				case 12:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num111 = 0; num111 < t.m_tmType.Length; num111++)
					{
						t.m_tmType[num111] = ReplaceByteCombo(t.m_tmType[num111], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 13:
				{
					for (int num110 = 0; num110 < t.m_tmStart.Length; num110++)
					{
						t.m_tmStart[num110].year = RI(t.m_tmStart[num110].year, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 14:
				{
					for (int num103 = 0; num103 < t.m_tmStart.Length; num103++)
					{
						t.m_tmStart[num103].month = RI(t.m_tmStart[num103].month, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 15:
				{
					for (int num96 = 0; num96 < t.m_tmStart.Length; num96++)
					{
						t.m_tmStart[num96].day = RI(t.m_tmStart[num96].day, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 16:
				{
					for (int num87 = 0; num87 < t.m_tmStart.Length; num87++)
					{
						t.m_tmStart[num87].hour = RI(t.m_tmStart[num87].hour, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 17:
				{
					for (int num80 = 0; num80 < t.m_tmStart.Length; num80++)
					{
						t.m_tmStart[num80].min = RI(t.m_tmStart[num80].min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 18:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num73 = 0; num73 < t.m_tmStart.Length; num73++)
					{
						t.m_tmStart[num73].wday = RIC(t.m_tmStart[num73].wday, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 19:
				{
					for (int num64 = 0; num64 < t.m_tmEnd.Length; num64++)
					{
						t.m_tmEnd[num64].year = RI(t.m_tmEnd[num64].year, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 20:
				{
					for (int num57 = 0; num57 < t.m_tmEnd.Length; num57++)
					{
						t.m_tmEnd[num57].month = RI(t.m_tmEnd[num57].month, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 21:
				{
					for (int num50 = 0; num50 < t.m_tmEnd.Length; num50++)
					{
						t.m_tmEnd[num50].day = RI(t.m_tmEnd[num50].day, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 22:
				{
					for (int num43 = 0; num43 < t.m_tmEnd.Length; num43++)
					{
						t.m_tmEnd[num43].hour = RI(t.m_tmEnd[num43].hour, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 23:
				{
					for (int num13 = 0; num13 < t.m_tmEnd.Length; num13++)
					{
						t.m_tmEnd[num13].min = RI(t.m_tmEnd[num13].min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 24:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num6 = 0; num6 < t.m_tmEnd.Length; num6++)
					{
						t.m_tmEnd[num6].wday = RIC(t.m_tmEnd[num6].wday, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 25:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_lAvailFrequency = RIC(t.m_lAvailFrequency, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 26:
					t.m_lPeriodLimit = RI(t.m_lPeriodLimit, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 27:
					t.m_bChooseOne = RB(t.m_bChooseOne, checkBox_NewValue.Checked);
					break;
				case 28:
					t.m_bRandOne = RB(t.m_bRandOne, checkBox_NewValue.Checked);
					break;
				case 29:
					t.m_bExeChildInOrder = RB(t.m_bExeChildInOrder, checkBox_NewValue.Checked);
					break;
				case 30:
					t.m_bParentAlsoFail = RB(t.m_bParentAlsoFail, checkBox_NewValue.Checked);
					break;
				case 31:
					t.m_bParentAlsoSucc = RB(t.m_bParentAlsoSucc, checkBox_NewValue.Checked);
					break;
				case 32:
					t.m_bCanGiveUp = RB(t.m_bCanGiveUp, checkBox_NewValue.Checked);
					break;
				case 33:
					t.m_bCanRedo = RB(t.m_bCanRedo, checkBox_NewValue.Checked);
					break;
				case 34:
					t.m_bCanRedoAfterFailure = RB(t.m_bCanRedoAfterFailure, checkBox_NewValue.Checked);
					break;
				case 35:
					t.m_bClearAsGiveUp = RB(t.m_bClearAsGiveUp, checkBox_NewValue.Checked);
					break;
				case 36:
					t.m_bNeedRecord = RB(t.m_bNeedRecord, checkBox_NewValue.Checked);
					break;
				case 37:
					t.m_bFailAsPlayerDie = RB(t.m_bFailAsPlayerDie, checkBox_NewValue.Checked);
					break;
				case 38:
					t.m_ulMaxReceiver = RI(t.m_ulMaxReceiver, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 39:
					t.m_bDelvInZone = RB(t.m_bDelvInZone, checkBox_NewValue.Checked);
					break;
				case 40:
					t.m_ulDelvWorld = RI(t.m_ulDelvWorld, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 420:
				{
					for (int num112 = 0; num112 < t.m_pDelvRegion.Length; num112++)
					{
						t.m_pDelvRegion[num112].MapID = RI(t.m_pDelvRegion[num112].MapID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 41:
				{
					for (int num109 = 0; num109 < t.m_pDelvRegion.Length; num109++)
					{
						t.m_pDelvRegion[num109].zvMin.v[0] = ReplaceFloat(t.m_pDelvRegion[num109].zvMin.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 42:
				{
					for (int num108 = 0; num108 < t.m_pDelvRegion.Length; num108++)
					{
						t.m_pDelvRegion[num108].zvMin.v[1] = ReplaceFloat(t.m_pDelvRegion[num108].zvMin.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 43:
				{
					for (int num105 = 0; num105 < t.m_pDelvRegion.Length; num105++)
					{
						t.m_pDelvRegion[num105].zvMin.v[2] = ReplaceFloat(t.m_pDelvRegion[num105].zvMin.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 44:
				{
					for (int num101 = 0; num101 < t.m_pDelvRegion.Length; num101++)
					{
						t.m_pDelvRegion[num101].zvMax.v[0] = ReplaceFloat(t.m_pDelvRegion[num101].zvMax.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 45:
				{
					for (int num98 = 0; num98 < t.m_pDelvRegion.Length; num98++)
					{
						t.m_pDelvRegion[num98].zvMax.v[1] = ReplaceFloat(t.m_pDelvRegion[num98].zvMax.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 46:
				{
					for (int num94 = 0; num94 < t.m_pDelvRegion.Length; num94++)
					{
						t.m_pDelvRegion[num94].zvMax.v[2] = ReplaceFloat(t.m_pDelvRegion[num94].zvMax.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 47:
					t.m_bEnterRegionFail = RB(t.m_bEnterRegionFail, checkBox_NewValue.Checked);
					break;
				case 48:
					t.m_ulEnterRegionWorld = RI(t.m_ulEnterRegionWorld, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 421:
				{
					for (int num89 = 0; num89 < t.m_pEnterRegion.Length; num89++)
					{
						t.m_pEnterRegion[num89].MapID = RI(t.m_pEnterRegion[num89].MapID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 49:
				{
					for (int num85 = 0; num85 < t.m_pEnterRegion.Length; num85++)
					{
						t.m_pEnterRegion[num85].zvMin.v[0] = ReplaceFloat(t.m_pEnterRegion[num85].zvMin.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 50:
				{
					for (int num82 = 0; num82 < t.m_pEnterRegion.Length; num82++)
					{
						t.m_pEnterRegion[num82].zvMin.v[1] = ReplaceFloat(t.m_pEnterRegion[num82].zvMin.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 51:
				{
					for (int num78 = 0; num78 < t.m_pEnterRegion.Length; num78++)
					{
						t.m_pEnterRegion[num78].zvMin.v[2] = ReplaceFloat(t.m_pEnterRegion[num78].zvMin.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 52:
				{
					for (int num75 = 0; num75 < t.m_pEnterRegion.Length; num75++)
					{
						t.m_pEnterRegion[num75].zvMax.v[0] = ReplaceFloat(t.m_pEnterRegion[num75].zvMax.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 53:
				{
					for (int num71 = 0; num71 < t.m_pEnterRegion.Length; num71++)
					{
						t.m_pEnterRegion[num71].zvMax.v[1] = ReplaceFloat(t.m_pEnterRegion[num71].zvMax.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 54:
				{
					for (int num68 = 0; num68 < t.m_pEnterRegion.Length; num68++)
					{
						t.m_pEnterRegion[num68].zvMax.v[2] = ReplaceFloat(t.m_pEnterRegion[num68].zvMax.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 55:
					t.m_bLeaveRegionFail = RB(t.m_bLeaveRegionFail, checkBox_NewValue.Checked);
					break;
				case 56:
					t.m_ulLeaveRegionWorld = RI(t.m_ulLeaveRegionWorld, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 422:
				{
					for (int num62 = 0; num62 < t.m_pLeaveRegion.Length; num62++)
					{
						t.m_pLeaveRegion[num62].MapID = RI(t.m_pLeaveRegion[num62].MapID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 57:
				{
					for (int num59 = 0; num59 < t.m_pLeaveRegion.Length; num59++)
					{
						t.m_pLeaveRegion[num59].zvMin.v[0] = ReplaceFloat(t.m_pLeaveRegion[num59].zvMin.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 58:
				{
					for (int num55 = 0; num55 < t.m_pLeaveRegion.Length; num55++)
					{
						t.m_pLeaveRegion[num55].zvMin.v[1] = ReplaceFloat(t.m_pLeaveRegion[num55].zvMin.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 59:
				{
					for (int num52 = 0; num52 < t.m_pLeaveRegion.Length; num52++)
					{
						t.m_pLeaveRegion[num52].zvMin.v[2] = ReplaceFloat(t.m_pLeaveRegion[num52].zvMin.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 60:
				{
					for (int num48 = 0; num48 < t.m_pLeaveRegion.Length; num48++)
					{
						t.m_pLeaveRegion[num48].zvMax.v[0] = ReplaceFloat(t.m_pLeaveRegion[num48].zvMax.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 61:
				{
					for (int num45 = 0; num45 < t.m_pLeaveRegion.Length; num45++)
					{
						t.m_pLeaveRegion[num45].zvMax.v[1] = ReplaceFloat(t.m_pLeaveRegion[num45].zvMax.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 62:
				{
					for (int num41 = 0; num41 < t.m_pLeaveRegion.Length; num41++)
					{
						t.m_pLeaveRegion[num41].zvMax.v[2] = ReplaceFloat(t.m_pLeaveRegion[num41].zvMax.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 63:
					t.m_bLeaveForceFail = RB(t.m_bLeaveForceFail, checkBox_NewValue.Checked);
					break;
				case 64:
					t.m_bTransTo = RB(t.m_bTransTo, checkBox_NewValue.Checked);
					break;
				case 65:
					t.m_ulTransWldId = RI(t.m_ulTransWldId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 66:
					t.m_TransPt.v[0] = ReplaceFloat(t.m_TransPt.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 67:
					t.m_TransPt.v[1] = ReplaceFloat(t.m_TransPt.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 68:
					t.m_TransPt.v[2] = ReplaceFloat(t.m_TransPt.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 69:
					t.m_lMonsCtrl = RI(t.m_lMonsCtrl, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 70:
					t.m_bTrigCtrl = RB(t.m_bTrigCtrl, checkBox_NewValue.Checked);
					break;
				case 71:
					t.m_bAutoDeliver = RB(t.m_bAutoDeliver, checkBox_NewValue.Checked);
					break;
				case 72:
					t.m_bDisplayInExclusiveUI = RB(t.m_bDisplayInExclusiveUI, checkBox_NewValue.Checked);
					break;
				case 73:
					t.m_bReadyToNotifyServer = RB(t.m_bReadyToNotifyServer, checkBox_NewValue.Checked);
					break;
				case 74:
					t.m_bUsedInTokenShop = RB(t.m_bUsedInTokenShop, checkBox_NewValue.Checked);
					break;
				case 75:
					t.m_bDeathTrig = RB(t.m_bDeathTrig, checkBox_NewValue.Checked);
					break;
				case 76:
					t.m_bClearAcquired = RB(t.m_bClearAcquired, checkBox_NewValue.Checked);
					break;
				case 77:
					t.m_ulSuitableLevel = RI(t.m_ulSuitableLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 78:
					t.m_bShowPrompt = RB(t.m_bShowPrompt, checkBox_NewValue.Checked);
					break;
				case 79:
					t.m_bKeyTask = RB(t.m_bKeyTask, checkBox_NewValue.Checked);
					GlobalFunctions.UpdateNode(n, t, 1, GlobalProgramData.imageList2.Images.Count - 1);
					MainWindow.textBox_m_szName.ForeColor = n.ForeColor;
					break;
				case 80:
					t.m_ulDelvNPC = RI(t.m_ulDelvNPC, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 81:
					t.m_ulAwardNPC = RI(t.m_ulAwardNPC, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 82:
					t.m_bSkillTask = RB(t.m_bSkillTask, checkBox_NewValue.Checked);
					break;
				case 83:
					t.m_bCanSeekOut = RB(t.m_bCanSeekOut, checkBox_NewValue.Checked);
					break;
				case 84:
					t.m_bShowDirection = RB(t.m_bShowDirection, checkBox_NewValue.Checked);
					break;
				case 85:
					t.m_bMarriage = RB(t.m_bMarriage, checkBox_NewValue.Checked);
					break;
				case 86:
				{
					for (int num15 = 0; num15 < t.m_plChangeKey.Length; num15++)
					{
						t.m_plChangeKey[num15] = RI(t.m_plChangeKey[num15], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 87:
				{
					for (int num11 = 0; num11 < t.m_plChangeKeyValue.Length; num11++)
					{
						t.m_plChangeKeyValue[num11] = RI(t.m_plChangeKeyValue[num11], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 871:
				{
					for (int num8 = 0; num8 < t.m_plChangeKeyValue2.Length; num8++)
					{
						t.m_plChangeKeyValue2[num8] = RI(t.m_plChangeKeyValue2[num8], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 88:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num4 = 0; num4 < t.m_pbChangeType.Length; num4++)
					{
						t.m_pbChangeType[num4] = Convert.ToByte(ReplaceByteCombo(Convert.ToByte(t.m_pbChangeType[num4]), stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
					}
					break;
				}
				case 89:
					t.m_bSwitchSceneFail = RB(t.m_bSwitchSceneFail, checkBox_NewValue.Checked);
					break;
				case 90:
					t.m_bHidden = RB(t.m_bHidden, checkBox_NewValue.Checked);
					break;
				case 91:
					t.m_bDeliverySkill = RB(t.m_bDeliverySkill, checkBox_NewValue.Checked);
					break;
				case 92:
					t.m_iDeliveredSkillID = RI(t.m_iDeliveredSkillID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 93:
					t.m_iDeliveredSkillLevel = RI(t.m_iDeliveredSkillLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 94:
					t.m_bShowGfxFinished = RB(t.m_bShowGfxFinished, checkBox_NewValue.Checked);
					break;
				case 95:
					t.m_bChangePQRanking = RB(t.m_bChangePQRanking, checkBox_NewValue.Checked);
					break;
				case 96:
					t.m_bCompareItemAndInventory = RB(t.m_bCompareItemAndInventory, checkBox_NewValue.Checked);
					break;
				case 97:
					t.m_ulInventorySlotNum = RI(t.m_ulInventorySlotNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 98:
					t.m_bTowerTask = RB(t.m_bTowerTask, checkBox_NewValue.Checked);
					break;
				case 99:
					t.m_bHomeTask = RB(t.m_bHomeTask, checkBox_NewValue.Checked);
					break;
				case 100:
					t.m_bDeliverInHostHome = RB(t.m_bDeliverInHostHome, checkBox_NewValue.Checked);
					break;
				case 101:
					t.m_bFinishInHostHome = RB(t.m_bFinishInHostHome, checkBox_NewValue.Checked);
					break;
				case 102:
					t.m_bPQTask = RB(t.m_bPQTask, checkBox_NewValue.Checked);
					break;
				case 103:
					t.m_bPQSubTask = RB(t.m_bPQSubTask, checkBox_NewValue.Checked);
					break;
				case 104:
					t.m_bClearContrib = RB(t.m_bClearContrib, checkBox_NewValue.Checked);
					break;
				case 105:
				{
					for (int num127 = 0; num127 < t.m_MonstersContrib.Length; num127++)
					{
						t.m_MonstersContrib[num127].m_ulMonsterTemplId = RI(t.m_MonstersContrib[num127].m_ulMonsterTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 106:
				{
					for (int num126 = 0; num126 < t.m_MonstersContrib.Length; num126++)
					{
						t.m_MonstersContrib[num126].m_iWholeContrib = RI(t.m_MonstersContrib[num126].m_iWholeContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 107:
				{
					for (int num125 = 0; num125 < t.m_MonstersContrib.Length; num125++)
					{
						t.m_MonstersContrib[num125].m_iShareContrib = RI(t.m_MonstersContrib[num125].m_iShareContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 108:
				{
					for (int num124 = 0; num124 < t.m_MonstersContrib.Length; num124++)
					{
						t.m_MonstersContrib[num124].m_iPersonalWholeContrib = RI(t.m_MonstersContrib[num124].m_iPersonalWholeContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 109:
					t.m_iPremNeedRecordTasksNum = RI(t.m_iPremNeedRecordTasksNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 110:
					t.m_bShowByNeedRecordTasksNum = RB(t.m_bShowByNeedRecordTasksNum, checkBox_NewValue.Checked);
					break;
				case 111:
					t.m_iPremiseFactionContrib = RI(t.m_iPremiseFactionContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 112:
					t.m_bShowByFactionContrib = RB(t.m_bShowByFactionContrib, checkBox_NewValue.Checked);
					break;
				case 113:
					t.m_bAccountTaskLimit = RB(t.m_bAccountTaskLimit, checkBox_NewValue.Checked);
					break;
				case 114:
					t.m_bRoleTaskLimit = RB(t.m_bRoleTaskLimit, checkBox_NewValue.Checked);
					break;
				case 115:
					t.m_ulAccountTaskLimitCnt = RI(t.m_ulAccountTaskLimitCnt, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 116:
					t.m_bLeaveFactionFail = RB(t.m_bLeaveFactionFail, checkBox_NewValue.Checked);
					break;
				case 117:
					t.m_bNotIncCntWhenFailed = RB(t.m_bNotIncCntWhenFailed, checkBox_NewValue.Checked);
					break;
				case 118:
					t.m_bNotClearItemWhenFailed = RB(t.m_bNotClearItemWhenFailed, checkBox_NewValue.Checked);
					break;
				case 119:
					t.m_bDisplayInTitleTaskUI = RB(t.m_bDisplayInTitleTaskUI, checkBox_NewValue.Checked);
					break;
				case 120:
					t.m_ucPremiseTransformedForm = ReplaceByte(t.m_ucPremiseTransformedForm, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 121:
					t.m_bShowByTransformed = RB(t.m_bShowByTransformed, checkBox_NewValue.Checked);
					break;
				case 122:
					t.m_ulPremise_Lev_Min = RI(t.m_ulPremise_Lev_Min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 123:
					t.m_ulPremise_Lev_Max = RI(t.m_ulPremise_Lev_Max, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 124:
					t.m_bPremCheckMaxHistoryLevel = Convert.ToInt32(RB(Convert.ToBoolean(t.m_bPremCheckMaxHistoryLevel), checkBox_NewValue.Checked));
					break;
				case 125:
					t.m_bShowByLev = RB(t.m_bShowByLev, checkBox_NewValue.Checked);
					break;
				case 126:
					t.m_bPremCheckReincarnation = RB(t.m_bPremCheckReincarnation, checkBox_NewValue.Checked);
					break;
				case 127:
					t.m_ulPremReincarnationMin = RI(t.m_ulPremReincarnationMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 128:
					t.m_ulPremReincarnationMax = RI(t.m_ulPremReincarnationMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 129:
					t.m_bShowByReincarnation = RB(t.m_bShowByReincarnation, checkBox_NewValue.Checked);
					break;
				case 130:
					t.m_bPremCheckRealmLevel = RB(t.m_bPremCheckRealmLevel, checkBox_NewValue.Checked);
					break;
				case 131:
					t.m_ulPremRealmLevelMin = RI(t.m_ulPremRealmLevelMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 132:
					t.m_ulPremRealmLevelMax = RI(t.m_ulPremRealmLevelMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 133:
					t.m_bPremCheckRealmExpFull = RB(t.m_bPremCheckRealmExpFull, checkBox_NewValue.Checked);
					break;
				case 134:
					t.m_bShowByRealmLevel = RB(t.m_bShowByRealmLevel, checkBox_NewValue.Checked);
					break;
				case 135:
				{
					for (int num123 = 0; num123 < t.m_PremItems.Length; num123++)
					{
						t.m_PremItems[num123].m_ulItemTemplId = RI(t.m_PremItems[num123].m_ulItemTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 136:
				{
					for (int num122 = 0; num122 < t.m_PremItems.Length; num122++)
					{
						t.m_PremItems[num122].m_bCommonItem = RB(t.m_PremItems[num122].m_bCommonItem, checkBox_NewValue.Checked);
					}
					break;
				}
				case 137:
				{
					for (int num121 = 0; num121 < t.m_PremItems.Length; num121++)
					{
						t.m_PremItems[num121].m_ulItemNum = RI(t.m_PremItems[num121].m_ulItemNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 138:
				{
					for (int num120 = 0; num120 < t.m_PremItems.Length; num120++)
					{
						t.m_PremItems[num120].m_fProb = ReplaceFloat(t.m_PremItems[num120].m_fProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 139:
				{
					for (int num119 = 0; num119 < t.m_PremItems.Length; num119++)
					{
						t.m_PremItems[num119].m_lPeriod = RI(t.m_PremItems[num119].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 140:
					t.m_bShowByItems = RB(t.m_bShowByItems, checkBox_NewValue.Checked);
					break;
				case 141:
					t.m_bPremItemsAnyOne = RB(t.m_bPremItemsAnyOne, checkBox_NewValue.Checked);
					break;
				case 142:
				{
					for (int num118 = 0; num118 < t.m_GivenItems.Length; num118++)
					{
						t.m_GivenItems[num118].m_ulItemTemplId = RI(t.m_GivenItems[num118].m_ulItemTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 143:
				{
					for (int num117 = 0; num117 < t.m_GivenItems.Length; num117++)
					{
						t.m_GivenItems[num117].m_bCommonItem = RB(t.m_GivenItems[num117].m_bCommonItem, checkBox_NewValue.Checked);
					}
					break;
				}
				case 144:
				{
					for (int num116 = 0; num116 < t.m_GivenItems.Length; num116++)
					{
						t.m_GivenItems[num116].m_ulItemNum = RI(t.m_GivenItems[num116].m_ulItemNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 145:
				{
					for (int num115 = 0; num115 < t.m_GivenItems.Length; num115++)
					{
						t.m_GivenItems[num115].m_fProb = ReplaceFloat(t.m_GivenItems[num115].m_fProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 146:
				{
					for (int num114 = 0; num114 < t.m_GivenItems.Length; num114++)
					{
						t.m_GivenItems[num114].m_lPeriod = RI(t.m_GivenItems[num114].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 147:
					t.m_ulPremise_Deposit = RI(t.m_ulPremise_Deposit, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 148:
					t.m_bShowByDeposit = RB(t.m_bShowByDeposit, checkBox_NewValue.Checked);
					break;
				case 149:
					t.m_lPremise_Reputation = RI(t.m_lPremise_Reputation, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 150:
					t.m_lPremise_RepuMax = RI(t.m_lPremise_RepuMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 151:
					t.m_bShowByRepu = RB(t.m_bShowByRepu, checkBox_NewValue.Checked);
					break;
				case 152:
				{
					for (int num113 = 0; num113 < t.m_ulPremise_Task_Count; num113++)
					{
						t.m_ulPremise_Tasks[num113] = RI(t.m_ulPremise_Tasks[num113], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 153:
					t.m_bShowByPreTask = RB(t.m_bShowByPreTask, checkBox_NewValue.Checked);
					break;
				case 154:
					t.m_ulPremise_Task_Least_Num = RI(t.m_ulPremise_Task_Least_Num, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 155:
					if (comboBox_OldValue.SelectedIndex < 9)
					{
						stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					}
					else
					{
						switch (comboBox_OldValue.SelectedIndex)
						{
						case 9:
							stOldValue = 20.ToString();
							break;
						case 10:
							stOldValue = 30.ToString();
							break;
						case 11:
							stOldValue = 21.ToString();
							break;
						case 12:
							stOldValue = 31.ToString();
							break;
						case 13:
							stOldValue = 22.ToString();
							break;
						case 14:
							stOldValue = 32.ToString();
							break;
						case 15:
							stOldValue = 40.ToString();
							break;
						case 16:
							stOldValue = 41.ToString();
							break;
						}
					}
					if (comboBox_NewValue.SelectedIndex < 9)
					{
						stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					}
					else
					{
						switch (comboBox_NewValue.SelectedIndex)
						{
						case 9:
							stNewValue = 20.ToString();
							break;
						case 10:
							stNewValue = 30.ToString();
							break;
						case 11:
							stNewValue = 21.ToString();
							break;
						case 12:
							stNewValue = 31.ToString();
							break;
						case 13:
							stNewValue = 22.ToString();
							break;
						case 14:
							stNewValue = 32.ToString();
							break;
						case 15:
							stNewValue = 40.ToString();
							break;
						case 16:
							stNewValue = 41.ToString();
							break;
						}
					}
					t.m_ulPremise_Period = RIC(t.m_ulPremise_Period, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 156:
					t.m_bShowByPeriod = RB(t.m_bShowByPeriod, checkBox_NewValue.Checked);
					break;
				case 157:
					t.m_ulPremise_Faction = Convert.ToInt32(RB(Convert.ToBoolean(t.m_ulPremise_Faction), checkBox_NewValue.Checked));
					break;
				case 158:
					stOldValue = (6 - comboBox_OldValue.SelectedIndex).ToString();
					stNewValue = (6 - comboBox_NewValue.SelectedIndex).ToString();
					t.m_iPremise_FactionRole = RIC(t.m_iPremise_FactionRole, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 159:
					t.m_bShowByFaction = RB(t.m_bShowByFaction, checkBox_NewValue.Checked);
					break;
				case 160:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_ulGender = RIC(t.m_ulGender, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 161:
					t.m_bShowByGender = RB(t.m_bShowByGender, checkBox_NewValue.Checked);
					break;
				case 162:
					t.m_bShowByOccup = RB(t.m_bShowByOccup, checkBox_NewValue.Checked);
					break;
				case 163:
					t.m_bPremise_Spouse = RB(t.m_bPremise_Spouse, checkBox_NewValue.Checked);
					break;
				case 164:
					t.m_bShowBySpouse = RB(t.m_bShowBySpouse, checkBox_NewValue.Checked);
					break;
				case 165:
					t.m_bPremiseWeddingOwner = RB(t.m_bPremiseWeddingOwner, checkBox_NewValue.Checked);
					break;
				case 166:
					t.m_bShowByWeddingOwner = RB(t.m_bShowByWeddingOwner, checkBox_NewValue.Checked);
					break;
				case 167:
					t.m_bGM = RB(t.m_bGM, checkBox_NewValue.Checked);
					GlobalFunctions.UpdateNode(n, t, 1, GlobalProgramData.imageList2.Images.Count - 1);
					MainWindow.textBox_m_szName.ForeColor = n.ForeColor;
					break;
				case 168:
					t.m_bShieldUser = RB(t.m_bShieldUser, checkBox_NewValue.Checked);
					break;
				case 169:
					t.m_bShowByRMB = RB(t.m_bShowByRMB, checkBox_NewValue.Checked);
					break;
				case 170:
					t.m_ulPremRMBMin = RI(t.m_ulPremRMBMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 171:
					t.m_ulPremRMBMax = RI(t.m_ulPremRMBMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 172:
					t.m_bCharTime = RB(t.m_bCharTime, checkBox_NewValue.Checked);
					break;
				case 173:
					t.m_bShowByCharTime = RB(t.m_bShowByCharTime, checkBox_NewValue.Checked);
					break;
				case 174:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iCharStartTime = RIC(t.m_iCharStartTime, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 175:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iCharEndTime = RIC(t.m_iCharEndTime, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 176:
					t.m_tmCharEndTime.year = RI(t.m_tmCharEndTime.year, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 177:
					t.m_tmCharEndTime.month = RI(t.m_tmCharEndTime.month, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 178:
					t.m_tmCharEndTime.day = RI(t.m_tmCharEndTime.day, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 179:
					t.m_tmCharEndTime.hour = RI(t.m_tmCharEndTime.hour, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 180:
					t.m_tmCharEndTime.min = RI(t.m_tmCharEndTime.min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 181:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_tmCharEndTime.wday = RIC(t.m_tmCharEndTime.wday, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 182:
					t.m_ulCharTimeGreaterThan = RI(t.m_ulCharTimeGreaterThan, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 183:
					t.m_ulPremise_Cotask = RI(t.m_ulPremise_Cotask, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 184:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_ulCoTaskCond = RIC(t.m_ulCoTaskCond, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 185:
				{
					for (int num107 = 0; num107 < t.m_ulMutexTaskCount; num107++)
					{
						t.m_ulMutexTasks[num107] = RI(t.m_ulMutexTasks[num107], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 186:
					t.m_lSkillLev[0] = RI(t.m_lSkillLev[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 187:
					t.m_lSkillLev[1] = RI(t.m_lSkillLev[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 188:
					t.m_lSkillLev[2] = RI(t.m_lSkillLev[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 189:
					t.m_lSkillLev[3] = RI(t.m_lSkillLev[3], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 190:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_DynTaskType = ReplaceByteCombo(t.m_DynTaskType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 191:
					t.m_ulSpecialAward = RI(t.m_ulSpecialAward, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 192:
					t.m_bTeamwork = RB(t.m_bTeamwork, checkBox_NewValue.Checked);
					break;
				case 193:
					t.m_bRcvByTeam = RB(t.m_bRcvByTeam, checkBox_NewValue.Checked);
					break;
				case 194:
					t.m_bSharedTask = RB(t.m_bSharedTask, checkBox_NewValue.Checked);
					break;
				case 195:
					t.m_bSharedAchieved = RB(t.m_bSharedAchieved, checkBox_NewValue.Checked);
					break;
				case 196:
					t.m_bCheckTeammate = RB(t.m_bCheckTeammate, checkBox_NewValue.Checked);
					break;
				case 197:
					t.m_fTeammateDist = ReplaceFloat(t.m_fTeammateDist, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 198:
					t.m_bAllFail = RB(t.m_bAllFail, checkBox_NewValue.Checked);
					break;
				case 199:
					t.m_bCapFail = RB(t.m_bCapFail, checkBox_NewValue.Checked);
					break;
				case 200:
					t.m_bCapSucc = RB(t.m_bCapSucc, checkBox_NewValue.Checked);
					break;
				case 201:
					t.m_fSuccDist = ReplaceFloat(t.m_fSuccDist, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 202:
					t.m_bDismAsSelfFail = RB(t.m_bDismAsSelfFail, checkBox_NewValue.Checked);
					break;
				case 203:
					t.m_bRcvChckMem = RB(t.m_bRcvChckMem, checkBox_NewValue.Checked);
					break;
				case 204:
					t.m_fRcvMemDist = ReplaceFloat(t.m_fRcvMemDist, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 205:
					t.m_bCntByMemPos = RB(t.m_bCntByMemPos, checkBox_NewValue.Checked);
					break;
				case 206:
					t.m_fCntMemDist = ReplaceFloat(t.m_fCntMemDist, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 207:
					t.m_bAllSucc = RB(t.m_bAllSucc, checkBox_NewValue.Checked);
					break;
				case 208:
					t.m_bCoupleOnly = RB(t.m_bCoupleOnly, checkBox_NewValue.Checked);
					break;
				case 209:
					t.m_bDistinguishedOcc = RB(t.m_bDistinguishedOcc, checkBox_NewValue.Checked);
					break;
				case 210:
				{
					for (int num106 = 0; num106 < t.m_TeamMemsWanted.Length; num106++)
					{
						t.m_TeamMemsWanted[num106].m_ulLevelMin = RI(t.m_TeamMemsWanted[num106].m_ulLevelMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 211:
				{
					for (int num104 = 0; num104 < t.m_TeamMemsWanted.Length; num104++)
					{
						t.m_TeamMemsWanted[num104].m_ulLevelMax = RI(t.m_TeamMemsWanted[num104].m_ulLevelMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 212:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num102 = 0; num102 < t.m_TeamMemsWanted.Length; num102++)
					{
						t.m_TeamMemsWanted[num102].m_ulRace = RIC(t.m_TeamMemsWanted[num102].m_ulRace, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 213:
				{
					stOldValue = (comboBox_OldValue.SelectedIndex - 1).ToString();
					stNewValue = (comboBox_NewValue.SelectedIndex - 1).ToString();
					for (int num100 = 0; num100 < t.m_TeamMemsWanted.Length; num100++)
					{
						t.m_TeamMemsWanted[num100].m_ulOccupation = RIC(t.m_TeamMemsWanted[num100].m_ulOccupation, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 214:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num99 = 0; num99 < t.m_TeamMemsWanted.Length; num99++)
					{
						t.m_TeamMemsWanted[num99].m_ulGender = RIC(t.m_TeamMemsWanted[num99].m_ulGender, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 215:
				{
					for (int num97 = 0; num97 < t.m_TeamMemsWanted.Length; num97++)
					{
						t.m_TeamMemsWanted[num97].m_ulMinCount = RI(t.m_TeamMemsWanted[num97].m_ulMinCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 216:
				{
					for (int num95 = 0; num95 < t.m_TeamMemsWanted.Length; num95++)
					{
						t.m_TeamMemsWanted[num95].m_ulMaxCount = RI(t.m_TeamMemsWanted[num95].m_ulMaxCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 217:
				{
					for (int num93 = 0; num93 < t.m_TeamMemsWanted.Length; num93++)
					{
						t.m_TeamMemsWanted[num93].m_ulTask = RI(t.m_TeamMemsWanted[num93].m_ulTask, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 218:
				{
					for (int num92 = 0; num92 < t.m_TeamMemsWanted.Length; num92++)
					{
						t.m_TeamMemsWanted[num92].m_iForce = RIC(t.m_TeamMemsWanted[num92].m_iForce, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 219:
					t.m_bShowByTeam = RB(t.m_bShowByTeam, checkBox_NewValue.Checked);
					break;
				case 220:
					t.m_bPremNeedComp = RB(t.m_bPremNeedComp, checkBox_NewValue.Checked);
					break;
				case 221:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nPremExp1AndOrExp2 = RIC(t.m_nPremExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 222:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1KeyValue.nLeftType = RIC(t.m_Prem1KeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 223:
					t.m_Prem1KeyValue.lLeftNum = RI(t.m_Prem1KeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 224:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1KeyValue.nCompOper = RIC(t.m_Prem1KeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 225:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1KeyValue.nRightType = RIC(t.m_Prem1KeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 226:
					t.m_Prem1KeyValue.lRightNum = RI(t.m_Prem1KeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 227:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2KeyValue.nLeftType = RIC(t.m_Prem2KeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 228:
					t.m_Prem2KeyValue.lLeftNum = RI(t.m_Prem2KeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 229:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2KeyValue.nCompOper = RIC(t.m_Prem2KeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 230:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2KeyValue.nRightType = RIC(t.m_Prem2KeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 231:
					t.m_Prem2KeyValue.lRightNum = RI(t.m_Prem2KeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 232:
					t.m_bPremCheckForce = RB(t.m_bPremCheckForce, checkBox_NewValue.Checked);
					break;
				case 233:
					t.m_iPremForce = RI(t.m_iPremForce, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 234:
					t.m_bShowByForce = RB(t.m_bShowByForce, checkBox_NewValue.Checked);
					break;
				case 235:
					t.m_iPremForceReputation = RI(t.m_iPremForceReputation, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 236:
					t.m_bShowByForceReputation = RB(t.m_bShowByForceReputation, checkBox_NewValue.Checked);
					break;
				case 237:
					t.m_iPremForceContribution = RI(t.m_iPremForceContribution, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 238:
					t.m_bShowByForceContribution = RB(t.m_bShowByForceContribution, checkBox_NewValue.Checked);
					break;
				case 239:
					t.m_iPremForceExp = RI(t.m_iPremForceExp, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 240:
					t.m_bShowByForceExp = RB(t.m_bShowByForceExp, checkBox_NewValue.Checked);
					break;
				case 241:
					t.m_iPremForceSP = RI(t.m_iPremForceSP, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 242:
					t.m_bShowByForceSP = RB(t.m_bShowByForceSP, checkBox_NewValue.Checked);
					break;
				case 243:
					t.m_iPremForceActivityLevel = RI(t.m_iPremForceActivityLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 244:
					t.m_bShowByForceActivityLevel = RB(t.m_bShowByForceActivityLevel, checkBox_NewValue.Checked);
					break;
				case 245:
					t.m_bPremIsKing = RB(t.m_bPremIsKing, checkBox_NewValue.Checked);
					break;
				case 246:
					t.m_bShowByKing = RB(t.m_bShowByKing, checkBox_NewValue.Checked);
					break;
				case 247:
					t.m_bPremNotInTeam = RB(t.m_bPremNotInTeam, checkBox_NewValue.Checked);
					break;
				case 248:
					t.m_bShowByNotInTeam = RB(t.m_bShowByNotInTeam, checkBox_NewValue.Checked);
					break;
				case 249:
					t.m_iPremTitleNumRequired = RI(t.m_iPremTitleNumRequired, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 250:
				{
					for (int num91 = 0; num91 < t.m_PremTitles.Length; num91++)
					{
						t.m_PremTitles[num91] = RI(t.m_PremTitles[num91], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 251:
					t.m_bShowByTitle = RB(t.m_bShowByTitle, checkBox_NewValue.Checked);
					break;
				case 252:
					t.m_iPremHistoryStageIndex[0] = RI(t.m_iPremHistoryStageIndex[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 253:
					t.m_iPremHistoryStageIndex[1] = RI(t.m_iPremHistoryStageIndex[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 254:
					t.m_bShowByHistoryStage = RB(t.m_bShowByHistoryStage, checkBox_NewValue.Checked);
					break;
				case 255:
					t.m_ulPremGeneralCardCount = RI(t.m_ulPremGeneralCardCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 256:
					t.m_bShowByGeneralCard = RB(t.m_bShowByGeneralCard, checkBox_NewValue.Checked);
					break;
				case 257:
					stOldValue = (comboBox_OldValue.SelectedIndex - 1).ToString();
					stNewValue = (comboBox_NewValue.SelectedIndex - 1).ToString();
					t.m_iPremGeneralCardRank = RIC(t.m_iPremGeneralCardRank, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 258:
					t.m_ulPremGeneralCardRankCount = RI(t.m_ulPremGeneralCardRankCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 259:
					t.m_bShowByGeneralCardRank = RB(t.m_bShowByGeneralCardRank, checkBox_NewValue.Checked);
					break;
				case 260:
					t.m_ulPremIconStateID = RI(t.m_ulPremIconStateID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 261:
					t.m_bShowByIconStateID = RB(t.m_bShowByIconStateID, checkBox_NewValue.Checked);
					break;
				case 262:
					t.m_iVIPLevelMin = RI(t.m_iVIPLevelMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 263:
					t.m_iVIPLevelMax = RI(t.m_iVIPLevelMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 264:
					t.m_bShowByVIPLevel = RB(t.m_bShowByVIPLevel, checkBox_NewValue.Checked);
					break;
				case 265:
					t.m_bPremNoHome = RB(t.m_bPremNoHome, checkBox_NewValue.Checked);
					break;
				case 266:
					t.m_iPremHomeLevelMin = RI(t.m_iPremHomeLevelMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 267:
					t.m_iPremHomeLevelMax = RI(t.m_iPremHomeLevelMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 268:
					t.m_bShowByHomeLevel = RB(t.m_bShowByHomeLevel, checkBox_NewValue.Checked);
					break;
				case 270:
					t.m_iPremHomeResourceLevelMin = RI(t.m_iPremHomeResourceLevelMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 271:
					t.m_iPremHomeResourceLevelMax = RI(t.m_iPremHomeResourceLevelMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 272:
					t.m_bShowByHomeResourceLevel = RB(t.m_bShowByHomeResourceLevel, checkBox_NewValue.Checked);
					break;
				case 273:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iPremHomeFactoryLevelType = RIC(t.m_iPremHomeFactoryLevelType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 274:
					t.m_iPremHomeFactoryLevelMin = RI(t.m_iPremHomeFactoryLevelMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 275:
					t.m_iPremHomeFactoryLevelMax = RI(t.m_iPremHomeFactoryLevelMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 276:
					t.m_bShowByHomeFactoryLevel = RB(t.m_bShowByHomeFactoryLevel, checkBox_NewValue.Checked);
					break;
				case 277:
					t.m_iPremHomeFlourishMin = RI(t.m_iPremHomeFlourishMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 278:
					t.m_iPremHomeFlourishMax = RI(t.m_iPremHomeFlourishMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 279:
					t.m_bShowByHomeFlourish = RB(t.m_bShowByHomeFlourish, checkBox_NewValue.Checked);
					break;
				case 280:
					t.m_bPremHomeStorageTask = RB(t.m_bPremHomeStorageTask, checkBox_NewValue.Checked);
					break;
				case 281:
					t.m_bShowByHomeStorageTask = RB(t.m_bShowByHomeStorageTask, checkBox_NewValue.Checked);
					break;
				case 282:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_enumMethod = RIC(t.m_enumMethod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 283:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_enumFinishType = RIC(t.m_enumFinishType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 284:
				{
					for (int num90 = 0; num90 < t.m_PlayerWanted.Length; num90++)
					{
						t.m_PlayerWanted[num90].m_ulPlayerNum = RI(t.m_PlayerWanted[num90].m_ulPlayerNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 285:
				{
					for (int num88 = 0; num88 < t.m_PlayerWanted.Length; num88++)
					{
						t.m_PlayerWanted[num88].m_ulDropItemId = RI(t.m_PlayerWanted[num88].m_ulDropItemId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 286:
				{
					for (int num86 = 0; num86 < t.m_PlayerWanted.Length; num86++)
					{
						t.m_PlayerWanted[num86].m_ulDropItemCount = RI(t.m_PlayerWanted[num86].m_ulDropItemCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 287:
				{
					for (int num84 = 0; num84 < t.m_PlayerWanted.Length; num84++)
					{
						t.m_PlayerWanted[num84].m_bDropCmnItem = RB(t.m_PlayerWanted[num84].m_bDropCmnItem, checkBox_NewValue.Checked);
					}
					break;
				}
				case 288:
				{
					for (int num83 = 0; num83 < t.m_PlayerWanted.Length; num83++)
					{
						t.m_PlayerWanted[num83].m_fDropProb = ReplaceFloat(t.m_PlayerWanted[num83].m_fDropProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 289:
				{
					for (int num81 = 0; num81 < t.m_PlayerWanted.Length; num81++)
					{
						t.m_PlayerWanted[num81].m_Requirements.m_ulOccupations = RI(t.m_PlayerWanted[num81].m_Requirements.m_ulOccupations, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 290:
				{
					for (int num79 = 0; num79 < t.m_PlayerWanted.Length; num79++)
					{
						t.m_PlayerWanted[num79].m_Requirements.m_iMinLevel = RI(t.m_PlayerWanted[num79].m_Requirements.m_iMinLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 291:
				{
					for (int num77 = 0; num77 < t.m_PlayerWanted.Length; num77++)
					{
						t.m_PlayerWanted[num77].m_Requirements.m_iMaxLevel = RI(t.m_PlayerWanted[num77].m_Requirements.m_iMaxLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 292:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num76 = 0; num76 < t.m_PlayerWanted.Length; num76++)
					{
						t.m_PlayerWanted[num76].m_Requirements.m_iGender = RIC(t.m_PlayerWanted[num76].m_Requirements.m_iGender, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 293:
				{
					for (int num74 = 0; num74 < t.m_PlayerWanted.Length; num74++)
					{
						t.m_PlayerWanted[num74].m_Requirements.m_iForce = RI(t.m_PlayerWanted[num74].m_Requirements.m_iForce, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 294:
				{
					for (int num72 = 0; num72 < t.m_PlayerWanted.Length; num72++)
					{
						t.m_PlayerWanted[num72].m_Requirements.ModelCheck = RB(t.m_PlayerWanted[num72].m_Requirements.ModelCheck, checkBox_NewValue.Checked);
					}
					break;
				}
				case 295:
				{
					for (int num70 = 0; num70 < t.m_PlayerWanted.Length; num70++)
					{
						t.m_PlayerWanted[num70].m_Requirements.ModelType[0] = ReplaceByte(t.m_PlayerWanted[num70].m_Requirements.ModelType[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 296:
				{
					for (int num69 = 0; num69 < t.m_PlayerWanted.Length; num69++)
					{
						t.m_PlayerWanted[num69].m_Requirements.ModelType[1] = ReplaceByte(t.m_PlayerWanted[num69].m_Requirements.ModelType[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 297:
				{
					for (int num67 = 0; num67 < t.m_PlayerWanted.Length; num67++)
					{
						t.m_PlayerWanted[num67].m_Requirements.ModelType[2] = ReplaceByte(t.m_PlayerWanted[num67].m_Requirements.ModelType[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 298:
				{
					for (int num66 = 0; num66 < t.m_MonsterWanted.Length; num66++)
					{
						t.m_MonsterWanted[num66].m_ulMonsterTemplId = RI(t.m_MonsterWanted[num66].m_ulMonsterTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 299:
				{
					for (int num65 = 0; num65 < t.m_MonsterWanted.Length; num65++)
					{
						t.m_MonsterWanted[num65].m_ulMonsterNum = RI(t.m_MonsterWanted[num65].m_ulMonsterNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 300:
				{
					for (int num63 = 0; num63 < t.m_MonsterWanted.Length; num63++)
					{
						t.m_MonsterWanted[num63].m_ulDropItemId = RI(t.m_MonsterWanted[num63].m_ulDropItemId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 301:
				{
					for (int num61 = 0; num61 < t.m_MonsterWanted.Length; num61++)
					{
						t.m_MonsterWanted[num61].m_ulDropItemCount = RI(t.m_MonsterWanted[num61].m_ulDropItemCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 302:
				{
					for (int num60 = 0; num60 < t.m_MonsterWanted.Length; num60++)
					{
						t.m_MonsterWanted[num60].m_bDropCmnItem = RB(t.m_MonsterWanted[num60].m_bDropCmnItem, checkBox_NewValue.Checked);
					}
					break;
				}
				case 303:
				{
					for (int num58 = 0; num58 < t.m_MonsterWanted.Length; num58++)
					{
						t.m_MonsterWanted[num58].m_fDropProb = ReplaceFloat(t.m_MonsterWanted[num58].m_fDropProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 304:
				{
					for (int num56 = 0; num56 < t.m_MonsterWanted.Length; num56++)
					{
						t.m_MonsterWanted[num56].m_bKillerLev = ReplaceByte(t.m_MonsterWanted[num56].m_bKillerLev, t.m_MonsterWanted[num56].m_bKillerLev.ToString(), checkBox_NewValue.Checked ? "1" : "0", SetNewValue: true, 0);
					}
					break;
				}
				case 305:
				{
					for (int num54 = 0; num54 < t.m_MonsterWanted.Length; num54++)
					{
						t.m_MonsterWanted[num54].m_iDPH = RI(t.m_MonsterWanted[num54].m_iDPH, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 306:
				{
					for (int num53 = 0; num53 < t.m_MonsterWanted.Length; num53++)
					{
						t.m_MonsterWanted[num53].m_iDPS = RI(t.m_MonsterWanted[num53].m_iDPS, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 307:
				{
					for (int num51 = 0; num51 < t.m_ItemsWanted.Length; num51++)
					{
						t.m_ItemsWanted[num51].m_ulItemTemplId = RI(t.m_ItemsWanted[num51].m_ulItemTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 308:
				{
					for (int num49 = 0; num49 < t.m_MonsterWanted.Length; num49++)
					{
						t.m_ItemsWanted[num49].m_bCommonItem = RB(t.m_ItemsWanted[num49].m_bCommonItem, checkBox_NewValue.Checked);
					}
					break;
				}
				case 309:
				{
					for (int num47 = 0; num47 < t.m_ItemsWanted.Length; num47++)
					{
						t.m_ItemsWanted[num47].m_ulItemNum = RI(t.m_ItemsWanted[num47].m_ulItemNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 310:
				{
					for (int num46 = 0; num46 < t.m_ItemsWanted.Length; num46++)
					{
						t.m_ItemsWanted[num46].m_fProb = ReplaceFloat(t.m_ItemsWanted[num46].m_fProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 311:
				{
					for (int num44 = 0; num44 < t.m_ItemsWanted.Length; num44++)
					{
						t.m_ItemsWanted[num44].m_lPeriod = RI(t.m_ItemsWanted[num44].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 312:
					t.m_ulGoldWanted = RI(t.m_ulGoldWanted, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 313:
					t.m_iFactionContribWanted = RI(t.m_iFactionContribWanted, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 314:
					t.m_iFactionExpContribWanted = RI(t.m_iFactionExpContribWanted, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 315:
					t.m_ulNPCToProtect = RI(t.m_ulNPCToProtect, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 316:
					t.m_ulProtectTimeLen = RI(t.m_ulProtectTimeLen, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 317:
					t.m_ulNPCMoving = RI(t.m_ulNPCMoving, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 318:
					t.m_ulNPCDestSite = RI(t.m_ulNPCDestSite, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 319:
					t.m_ulReachSiteId = RI(t.m_ulReachSiteId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 423:
				{
					for (int num42 = 0; num42 < t.m_pReachSite.Length; num42++)
					{
						t.m_pReachSite[num42].MapID = RI(t.m_pReachSite[num42].MapID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 320:
				{
					for (int num40 = 0; num40 < t.m_pReachSite.Length; num40++)
					{
						t.m_pReachSite[num40].zvMin.v[0] = ReplaceFloat(t.m_pReachSite[num40].zvMin.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 321:
				{
					for (int num39 = 0; num39 < t.m_pReachSite.Length; num39++)
					{
						t.m_pReachSite[num39].zvMin.v[1] = ReplaceFloat(t.m_pReachSite[num39].zvMin.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 322:
				{
					for (int num38 = 0; num38 < t.m_pDelvRegion.Length; num38++)
					{
						t.m_pReachSite[num38].zvMin.v[2] = ReplaceFloat(t.m_pReachSite[num38].zvMin.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 323:
				{
					for (int num37 = 0; num37 < t.m_pReachSite.Length; num37++)
					{
						t.m_pReachSite[num37].zvMax.v[0] = ReplaceFloat(t.m_pReachSite[num37].zvMax.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 324:
				{
					for (int num36 = 0; num36 < t.m_pReachSite.Length; num36++)
					{
						t.m_pReachSite[num36].zvMax.v[1] = ReplaceFloat(t.m_pReachSite[num36].zvMax.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 325:
				{
					for (int num35 = 0; num35 < t.m_pReachSite.Length; num35++)
					{
						t.m_pReachSite[num35].zvMax.v[2] = ReplaceFloat(t.m_pReachSite[num35].zvMax.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 326:
					t.m_ulWaitTime = RI(t.m_ulWaitTime, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 327:
					t.m_TreasureStartZone.v[0] = ReplaceFloat(t.m_TreasureStartZone.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 328:
					t.m_TreasureStartZone.v[1] = ReplaceFloat(t.m_TreasureStartZone.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 329:
					t.m_TreasureStartZone.v[2] = ReplaceFloat(t.m_TreasureStartZone.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 330:
					t.m_ucZonesNumX = ReplaceByte(t.m_ucZonesNumX, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 331:
					t.m_ucZonesNumZ = ReplaceByte(t.m_ucZonesNumZ, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 332:
					t.m_ucZoneSide = ReplaceByte(t.m_ucZoneSide, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 333:
					t.m_ulLeaveSiteId = RI(t.m_ulLeaveSiteId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 424:
				{
					for (int num34 = 0; num34 < t.m_pLeaveSite.Length; num34++)
					{
						t.m_pLeaveSite[num34].MapID = RI(t.m_pLeaveSite[num34].MapID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 334:
				{
					for (int num33 = 0; num33 < t.m_pLeaveSite.Length; num33++)
					{
						t.m_pLeaveSite[num33].zvMin.v[0] = ReplaceFloat(t.m_pLeaveSite[num33].zvMin.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 335:
				{
					for (int num32 = 0; num32 < t.m_pLeaveSite.Length; num32++)
					{
						t.m_pLeaveSite[num32].zvMin.v[1] = ReplaceFloat(t.m_pLeaveSite[num32].zvMin.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 336:
				{
					for (int num31 = 0; num31 < t.m_pDelvRegion.Length; num31++)
					{
						t.m_pLeaveSite[num31].zvMin.v[2] = ReplaceFloat(t.m_pLeaveSite[num31].zvMin.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 337:
				{
					for (int num30 = 0; num30 < t.m_pLeaveSite.Length; num30++)
					{
						t.m_pLeaveSite[num30].zvMax.v[0] = ReplaceFloat(t.m_pLeaveSite[num30].zvMax.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 338:
				{
					for (int num29 = 0; num29 < t.m_pLeaveSite.Length; num29++)
					{
						t.m_pLeaveSite[num29].zvMax.v[1] = ReplaceFloat(t.m_pLeaveSite[num29].zvMax.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 339:
				{
					for (int num28 = 0; num28 < t.m_pLeaveSite.Length; num28++)
					{
						t.m_pLeaveSite[num28].zvMax.v[2] = ReplaceFloat(t.m_pLeaveSite[num28].zvMax.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 340:
					t.m_bFinNeedComp = RB(t.m_bFinNeedComp, checkBox_NewValue.Checked);
					break;
				case 341:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nFinExp1AndOrExp2 = RIC(t.m_nFinExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 342:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1KeyValue.nLeftType = RIC(t.m_Fin1KeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 343:
					t.m_Fin1KeyValue.lLeftNum = RI(t.m_Fin1KeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 344:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1KeyValue.nCompOper = RIC(t.m_Fin1KeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 345:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1KeyValue.nRightType = RIC(t.m_Fin1KeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 346:
					t.m_Fin1KeyValue.lRightNum = RI(t.m_Fin1KeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 347:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2KeyValue.nLeftType = RIC(t.m_Fin2KeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 348:
					t.m_Fin2KeyValue.lLeftNum = RI(t.m_Fin2KeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 349:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2KeyValue.nCompOper = RIC(t.m_Fin2KeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 350:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2KeyValue.nRightType = RIC(t.m_Fin2KeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 351:
					t.m_Fin2KeyValue.lRightNum = RI(t.m_Fin2KeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 352:
					t.m_ucTransformedForm = ReplaceByte(t.m_ucTransformedForm, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 353:
					t.m_ulReachLevel = RI(t.m_ulReachLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 354:
					t.m_ulReachReincarnationCount = RI(t.m_ulReachReincarnationCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 355:
					t.m_ulReachRealmLevel = RI(t.m_ulReachRealmLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 356:
					stOldValue = Extensions.GetDictionaryElementKeyByIndex(GlobalProgramData.emotionslist, comboBox_OldValue.SelectedIndex).ToString();
					stNewValue = Extensions.GetDictionaryElementKeyByIndex(GlobalProgramData.emotionslist, comboBox_NewValue.SelectedIndex).ToString();
					t.m_uiEmotion = RIC(t.m_uiEmotion, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 357:
					t.m_ulTMIconStateID = RI(t.m_ulTMIconStateID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 358:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_ulTMHomeLevelType = RIC(t.m_ulTMHomeLevelType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 359:
					t.m_ulTMReachHomeLevel = RI(t.m_ulTMReachHomeLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 360:
					t.m_ulTMReachHomeFlourish = RI(t.m_ulTMReachHomeFlourish, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 361:
				{
					for (int num27 = 0; num27 < t.m_HomeItemsWanted.Length; num27++)
					{
						t.m_HomeItemsWanted[num27].m_ulHomeItemTid = RI(t.m_HomeItemsWanted[num27].m_ulHomeItemTid, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 362:
				{
					for (int num26 = 0; num26 < t.m_HomeItemsWanted.Length; num26++)
					{
						t.m_HomeItemsWanted[num26].m_ulHomeItemCount = RI(t.m_HomeItemsWanted[num26].m_ulHomeItemCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 363:
					t.m_ulParent = RI(t.m_ulParent, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 364:
					t.m_ulPrevSibling = RI(t.m_ulPrevSibling, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 365:
					t.m_ulNextSibling = RI(t.m_ulNextSibling, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 366:
					t.m_ulFirstChild = RI(t.m_ulFirstChild, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 367:
					t.m_bIsLibraryTask = RB(t.m_bIsLibraryTask, checkBox_NewValue.Checked);
					break;
				case 368:
					t.m_fLibraryTasksProbability = ReplaceFloat(t.m_fLibraryTasksProbability, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 369:
					t.m_bIsUniqueStorageTask = RB(t.m_bIsUniqueStorageTask, checkBox_NewValue.Checked);
					break;
				case 370:
					t.m_iWorldContribution = RI(t.m_iWorldContribution, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 371:
					t.m_bCanAwardOnCarrier = RB(t.m_bCanAwardOnCarrier, checkBox_NewValue.Checked);
					break;
				case 372:
					t.m_bNotOpenWithItem = RB(t.m_bNotOpenWithItem, checkBox_NewValue.Checked);
					break;
				case 373:
					t.m_bMonsterTotalCount = RB(t.m_bMonsterTotalCount, checkBox_NewValue.Checked);
					break;
				case 374:
					t.m_ulBindOnCarrierId = RI(t.m_ulBindOnCarrierId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 375:
					t.m_ulTMReachArenaCount = RI(t.m_ulTMReachArenaCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 376:
					t.m_iPremArenaWinCount = RI(t.m_iPremArenaWinCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 377:
					t.m_bPremReachArenaWinCount = RB(t.m_bPremReachArenaWinCount, checkBox_NewValue.Checked);
					break;
				case 378:
					t.m_bShowByReachArenaWinCount = RB(t.m_bShowByReachArenaWinCount, checkBox_NewValue.Checked);
					break;
				case 379:
					t.m_usZoneMapID = ReplaceShort(t.m_usZoneMapID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 380:
					t.m_ulTMReachArenaWinCount = RI(t.m_ulTMReachArenaWinCount, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 381:
					t.m_bWriteSpecialLog = RB(t.m_bWriteSpecialLog, checkBox_NewValue.Checked);
					break;
				case 382:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_TaskEventType = RIC(t.m_TaskEventType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 383:
					t.m_usTaskEventTimeOrScore = Convert.ToInt16(RI(t.m_usTaskEventTimeOrScore, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
					break;
				case 384:
				{
					for (int num25 = 0; num25 < t.TaskEventMonsterData.Length; num25++)
					{
						t.TaskEventMonsterData[num25].Id = RI(t.TaskEventMonsterData[num25].Id, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 385:
				{
					for (int num24 = 0; num24 < t.TaskEventMonsterData.Length; num24++)
					{
						t.TaskEventMonsterData[num24].Value = ReplaceFloat(t.TaskEventMonsterData[num24].Value, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 386:
				{
					for (int num23 = 0; num23 < t.TaskEventMineData.Length; num23++)
					{
						t.TaskEventMineData[num23].Id = RI(t.TaskEventMineData[num23].Id, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 387:
				{
					for (int num22 = 0; num22 < t.TaskEventMineData.Length; num22++)
					{
						t.TaskEventMineData[num22].Value = ReplaceFloat(t.TaskEventMineData[num22].Value, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 388:
				{
					for (int num21 = 0; num21 < t.TaskEventTaskData.Length; num21++)
					{
						t.TaskEventTaskData[num21].Id = RI(t.TaskEventTaskData[num21].Id, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 389:
				{
					for (int num20 = 0; num20 < t.TaskEventTaskData.Length; num20++)
					{
						t.TaskEventTaskData[num20].Value = ReplaceFloat(t.TaskEventTaskData[num20].Value, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 390:
					t.m_bCheckFactionMember = RB(t.m_bCheckFactionMember, checkBox_NewValue.Checked);
					break;
				case 391:
					t.m_iFactionMember = RI(t.m_iFactionMember, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 392:
					t.m_bSpecialLogic = RB(t.m_bSpecialLogic, checkBox_NewValue.Checked);
					break;
				case 393:
					t.m_bPremFaction = RB(t.m_bPremFaction, checkBox_NewValue.Checked);
					break;
				case 394:
					t.m_iPremFactionScore = RI(t.m_iPremFactionScore, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 395:
					t.m_bShowByFactionScore = RB(t.m_bShowByFactionScore, checkBox_NewValue.Checked);
					break;
				case 396:
					t.m_iPremFactionMoney = RI(t.m_iPremFactionMoney, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 397:
					t.m_bShowByFactionMoney = RB(t.m_bShowByFactionMoney, checkBox_NewValue.Checked);
					break;
				case 398:
					t.m_iPremFactionPersonScore = RI(t.m_iPremFactionPersonScore, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 399:
					t.m_bShowByFactionPersonScore = RB(t.m_bShowByFactionPersonScore, checkBox_NewValue.Checked);
					break;
				case 400:
					t.m_FactionPersonScore = Convert.ToInt16(RI(t.m_FactionPersonScore, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
					break;
				case 401:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_usIDSpace = ReplaceShortCombo(t.m_usIDSpace, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 402:
					t.m_bDiscardedTask = RB(t.m_bDiscardedTask, checkBox_NewValue.Checked);
					break;
				case 403:
					t.m_bNoCheckTitleGot = RB(t.m_bNoCheckTitleGot, checkBox_NewValue.Checked);
					break;
				case 404:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num19 = 0; num19 < t.m_ulPremise_Task_Count; num19++)
					{
						t.m_usPremise_Tasks_Space[num19] = ReplaceShortCombo(t.m_usPremise_Tasks_Space[num19], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 405:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_usPremise_Cotask_Space = ReplaceShortCombo(t.m_usPremise_Cotask_Space, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 406:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num18 = 0; num18 < t.m_ulMutexTaskCount; num18++)
					{
						t.m_usMutexTasksSpace[num18] = ReplaceShortCombo(t.m_usMutexTasksSpace[num18], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 407:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num17 = 0; num17 < t.m_TeamMemsWanted.Length; num17++)
					{
						t.m_TeamMemsWanted[num17].TeamMemTaskSpace = ReplaceShortCombo(t.m_TeamMemsWanted[num17].TeamMemTaskSpace, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 408:
					t.m_bBecomeMentor = RB(t.m_bBecomeMentor, checkBox_NewValue.Checked);
					break;
				case 409:
					t.m_iPremMentorMorality = RI(t.m_iPremMentorMorality, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 410:
					t.m_bShowMentorMorality = RB(t.m_bShowMentorMorality, checkBox_NewValue.Checked);
					break;
				case 411:
					t.m_iPremMentorStudentValue = RI(t.m_iPremMentorStudentValue, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 412:
					t.m_bShowMentorStudentValue = RB(t.m_bShowMentorStudentValue, checkBox_NewValue.Checked);
					break;
				case 413:
					t.m_iPremCoupleIntimacy = RI(t.m_iPremCoupleIntimacy, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 414:
					t.m_bShowCoupleIntimacy = RB(t.m_bShowCoupleIntimacy, checkBox_NewValue.Checked);
					break;
				case 415:
					t.TransformedDescID = RI(t.TransformedDescID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 417:
					t.TMIconStateDescID = RI(t.TMIconStateDescID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 418:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num16 = 0; num16 < t.TaskEventTaskData.Length; num16++)
					{
						t.TaskEventTaskData[num16].IdSpace = ReplaceShortCombo(t.TaskEventTaskData[num16].IdSpace, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 419:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iTinyGameType = ReplaceByteCombo(t.m_iTinyGameType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 425:
					t.m_ulPremDeposit2 = RI(t.m_ulPremDeposit2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 426:
					t.m_bShowDeposit2 = RB(t.m_bShowDeposit2, checkBox_NewValue.Checked);
					break;
				case 427:
					t.m_ulGoldWanted2 = RI(t.m_ulGoldWanted2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 428:
					t.m_ulCrossServerId = RI(t.m_ulCrossServerId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 429:
					t.m_ulIconStateIDForAwardVar = RI(t.m_ulIconStateIDForAwardVar, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 430:
					t.m_lGlobalKeyForAwardVar = RI(t.m_lGlobalKeyForAwardVar, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 431:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num14 = 0; num14 < t.m_ulNeededTaskCount; num14++)
					{
						t.m_usNeededTasksSpace[num14] = ReplaceShortCombo(t.m_usNeededTasksSpace[num14], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 432:
				{
					for (int num12 = 0; num12 < t.m_ulNeededTaskCount; num12++)
					{
						t.m_ulNeededTasks[num12] = RI(t.m_ulNeededTasks[num12], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 433:
					t.m_iNeededTasksLeastNum = ReplaceByte(t.m_iNeededTasksLeastNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 435:
					t.m_bRecordFnshCnt = RB(t.m_bRecordFnshCnt, checkBox_NewValue.Checked);
					break;
				case 436:
					t.m_bTeamHaveRecaller = RB(t.m_bTeamHaveRecaller, checkBox_NewValue.Checked);
					break;
				case 437:
					t.m_bBindedRecaller = RB(t.m_bBindedRecaller, checkBox_NewValue.Checked);
					break;
				case 438:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iCamp = RIC(t.m_iCamp, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 439:
					t.m_bShowCamp = RB(t.m_bShowCamp, checkBox_NewValue.Checked);
					break;
				case 440:
					t.m_iCampPower = RI(t.m_iCampPower, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 441:
					t.m_bShowCampPower = RB(t.m_bShowCampPower, checkBox_NewValue.Checked);
					break;
				case 442:
					t.m_bReturnCampPower = RB(t.m_bReturnCampPower, checkBox_NewValue.Checked);
					break;
				case 443:
					t.m_iNeedFriendPoint = RI(t.m_iNeedFriendPoint, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 444:
					t.m_bShowNeedFriendPoint = RB(t.m_bShowNeedFriendPoint, checkBox_NewValue.Checked);
					break;
				case 445:
					t.m_iTriggerEvent = RI(t.m_iTriggerEvent, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 446:
					t.m_bNextTimeFail = RB(t.m_bNextTimeFail, checkBox_NewValue.Checked);
					break;
				case 447:
					t.m_tmNextFailTime.year = RI(t.m_tmNextFailTime.year, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 448:
					t.m_tmNextFailTime.month = RI(t.m_tmNextFailTime.month, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 449:
					t.m_tmNextFailTime.day = RI(t.m_tmNextFailTime.day, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 450:
					t.m_tmNextFailTime.hour = RI(t.m_tmNextFailTime.hour, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 451:
					t.m_tmNextFailTime.min = RI(t.m_tmNextFailTime.min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 452:
					stOldValue = (comboBox_OldValue.SelectedIndex - 1).ToString();
					stNewValue = (comboBox_NewValue.SelectedIndex - 1).ToString();
					t.m_tmNextFailTime.wday = RIC(t.m_tmNextFailTime.wday, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 453:
					t.m_bAvailFrequency = RB(t.m_bAvailFrequency, checkBox_NewValue.Checked);
					break;
				case 454:
					t.m_tmAvailFrequency.year = RI(t.m_tmAvailFrequency.year, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 455:
					t.m_tmAvailFrequency.month = RI(t.m_tmAvailFrequency.month, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 456:
					t.m_tmAvailFrequency.day = RI(t.m_tmAvailFrequency.day, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 457:
					t.m_tmAvailFrequency.hour = RI(t.m_tmAvailFrequency.hour, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 458:
					t.m_tmAvailFrequency.min = RI(t.m_tmAvailFrequency.min, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 459:
					stOldValue = (comboBox_OldValue.SelectedIndex - 1).ToString();
					stNewValue = (comboBox_NewValue.SelectedIndex - 1).ToString();
					t.m_tmAvailFrequency.wday = RIC(t.m_tmAvailFrequency.wday, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 460:
					t.m_bHistoryVarTask = RB(t.m_bHistoryVarTask, checkBox_NewValue.Checked);
					break;
				case 461:
					t.m_bPropNeedComp = RB(t.m_bPropNeedComp, checkBox_NewValue.Checked);
					break;
				case 462:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nPropExp1AndOrExp2 = RIC(t.m_nPropExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 463:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop1KeyValue.nLeftType = RIC(t.m_Prop1KeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 464:
					t.m_Prop1KeyValue.lLeftNum = RI(t.m_Prop1KeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 465:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop1KeyValue.nCompOper = RIC(t.m_Prop1KeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 466:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop1KeyValue.nRightType = RIC(t.m_Prop1KeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 467:
					t.m_Prop1KeyValue.lRightNum = RI(t.m_Prop1KeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 468:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop2KeyValue.nLeftType = RIC(t.m_Prop2KeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 469:
					t.m_Prop2KeyValue.lLeftNum = RI(t.m_Prop2KeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 470:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop2KeyValue.nCompOper = RIC(t.m_Prop2KeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 471:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop2KeyValue.nRightType = RIC(t.m_Prop2KeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 472:
					t.m_Prop2KeyValue.lRightNum = RI(t.m_Prop2KeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 473:
					t.m_bDeliverByUI = RB(t.m_bDeliverByUI, checkBox_NewValue.Checked);
					break;
				case 474:
					t.m_bRankPre = RB(t.m_bRankPre, checkBox_NewValue.Checked);
					break;
				case 475:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iRankType = RIC(t.m_iRankType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 476:
					t.m_iRankGradeMin = RI(t.m_iRankGradeMin, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 477:
					t.m_iRankGradeMax = RI(t.m_iRankGradeMax, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 480:
					t.m_iVerifyStateLayer = RI(t.m_iVerifyStateLayer, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 481:
					t.m_ulVerifyStateLayerID = RI(t.m_ulVerifyStateLayerID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 482:
					t.m_iKeyWordIndex = RI(t.m_iKeyWordIndex, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 483:
					t.m_bWarTaskAward = RB(t.m_bWarTaskAward, checkBox_NewValue.Checked);
					break;
				case 484:
				{
					for (int num10 = 0; num10 < t.m_plPersonChangeKey.Length; num10++)
					{
						t.m_plPersonChangeKey[num10] = RI(t.m_plPersonChangeKey[num10], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 485:
				{
					for (int num9 = 0; num9 < t.m_plPersonChangeKeyValue.Length; num9++)
					{
						t.m_plPersonChangeKeyValue[num9] = RI(t.m_plPersonChangeKeyValue[num9], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 4851:
				{
					for (int num7 = 0; num7 < t.m_plPersonChangeKeyValue2.Length; num7++)
					{
						t.m_plPersonChangeKeyValue2[num7] = RI(t.m_plPersonChangeKeyValue2[num7], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 486:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int num5 = 0; num5 < t.m_pbPersonChangeType.Length; num5++)
					{
						t.m_pbPersonChangeType[num5] = Convert.ToByte(ReplaceByteCombo(Convert.ToByte(t.m_pbPersonChangeType[num5]), stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
					}
					break;
				}
				case 487:
					t.m_lPersonKeyForAwardVar = RI(t.m_lPersonKeyForAwardVar, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 488:
					t.m_bPremHistoryNeedComp = RB(t.m_bPremHistoryNeedComp, checkBox_NewValue.Checked);
					break;
				case 489:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nPremPersonExp1AndOrExp2 = RIC(t.m_nPremPersonExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 490:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1PersonKeyValue.nLeftType = RIC(t.m_Prem1PersonKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 491:
					t.m_Prem1PersonKeyValue.lLeftNum = RI(t.m_Prem1PersonKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 492:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1PersonKeyValue.nCompOper = RIC(t.m_Prem1PersonKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 493:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1PersonKeyValue.nRightType = RIC(t.m_Prem1PersonKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 494:
					t.m_Prem1PersonKeyValue.lRightNum = RI(t.m_Prem1PersonKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 495:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2PersonKeyValue.nLeftType = RIC(t.m_Prem2PersonKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 496:
					t.m_Prem2PersonKeyValue.lLeftNum = RI(t.m_Prem2PersonKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 497:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2PersonKeyValue.nCompOper = RIC(t.m_Prem2PersonKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 498:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2PersonKeyValue.nRightType = RIC(t.m_Prem2PersonKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 499:
					t.m_Prem2PersonKeyValue.lRightNum = RI(t.m_Prem2PersonKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 500:
					t.m_bFinPersonNeedComp = RB(t.m_bFinPersonNeedComp, checkBox_NewValue.Checked);
					break;
				case 501:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nFinPersonExp1AndOrExp2 = RIC(t.m_nFinPersonExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 502:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1PersonKeyValue.nLeftType = RIC(t.m_Fin1PersonKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 503:
					t.m_Fin1PersonKeyValue.lLeftNum = RI(t.m_Fin1PersonKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 504:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1PersonKeyValue.nCompOper = RIC(t.m_Fin1PersonKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 505:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1PersonKeyValue.nRightType = RIC(t.m_Fin1PersonKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 506:
					t.m_Fin1PersonKeyValue.lRightNum = RI(t.m_Fin1PersonKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 507:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2PersonKeyValue.nLeftType = RIC(t.m_Fin2PersonKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 508:
					t.m_Fin2PersonKeyValue.lLeftNum = RI(t.m_Fin2PersonKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 509:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2PersonKeyValue.nCompOper = RIC(t.m_Fin2PersonKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 510:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2PersonKeyValue.nRightType = RIC(t.m_Fin2PersonKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 511:
					t.m_Fin2PersonKeyValue.lRightNum = RI(t.m_Fin2PersonKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 512:
					t.m_bMultiNpcTalk = RB(t.m_bMultiNpcTalk, checkBox_NewValue.Checked);
					break;
				case 513:
					t.m_bHideOtherPlayer = RB(t.m_bHideOtherPlayer, checkBox_NewValue.Checked);
					break;
				case 514:
					t.m_iHideOtherPlayerTime = RI(t.m_iHideOtherPlayerTime, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 515:
					t.PropMonsterSummoned.m_bRandChoose = RB(t.PropMonsterSummoned.m_bRandChoose, checkBox_NewValue.Checked);
					break;
				case 516:
					t.PropMonsterSummoned.m_ulSummonRadius = RI(t.PropMonsterSummoned.m_ulSummonRadius, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 517:
					t.PropMonsterSummoned.m_bDeathDisappear = RB(t.PropMonsterSummoned.m_bDeathDisappear, checkBox_NewValue.Checked);
					break;
				case 518:
				{
					for (int num3 = 0; num3 < t.m_ulPropSummonedMonsters; num3++)
					{
						t.PropMonsterSummoned.m_Monsters[num3].m_ulMonsterTemplId = RI(t.PropMonsterSummoned.m_Monsters[num3].m_ulMonsterTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 519:
				{
					for (int num2 = 0; num2 < t.m_ulPropSummonedMonsters; num2++)
					{
						t.PropMonsterSummoned.m_Monsters[num2].m_ulMonsterNum = RI(t.PropMonsterSummoned.m_Monsters[num2].m_ulMonsterNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 520:
				{
					for (int num = 0; num < t.m_ulPropSummonedMonsters; num++)
					{
						t.PropMonsterSummoned.m_Monsters[num].m_fSummonProb = ReplaceFloat(t.PropMonsterSummoned.m_Monsters[num].m_fSummonProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 521:
				{
					for (int m = 0; m < t.m_ulPropSummonedMonsters; m++)
					{
						t.PropMonsterSummoned.m_Monsters[m].m_lPeriod = RI(t.PropMonsterSummoned.m_Monsters[m].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 522:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_iGfxType = RIC(t.m_iGfxType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 523:
				{
					for (int l = 0; l < t.m_plHistoryChangeKey.Length; l++)
					{
						t.m_plHistoryChangeKey[l] = RI(t.m_plHistoryChangeKey[l], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 524:
				{
					for (int k = 0; k < t.m_plHistoryChangeKeyValue.Length; k++)
					{
						t.m_plHistoryChangeKeyValue[k] = RI(t.m_plHistoryChangeKeyValue[k], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 5241:
				{
					for (int j = 0; j < t.m_plHistoryChangeKeyValue2.Length; j++)
					{
						t.m_plHistoryChangeKeyValue2[j] = RI(t.m_plHistoryChangeKeyValue2[j], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					}
					break;
				}
				case 525:
				{
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					for (int i = 0; i < t.m_pbHistoryChangeType.Length; i++)
					{
						t.m_pbHistoryChangeType[i] = Convert.ToByte(ReplaceByteCombo(Convert.ToByte(t.m_pbHistoryChangeType[i]), stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
					}
					break;
				}
				case 526:
					t.m_lHistoryKeyForAwardVar = RI(t.m_lHistoryKeyForAwardVar, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 527:
					t.m_bPremNeedCompHistory = RB(t.m_bPremNeedCompHistory, checkBox_NewValue.Checked);
					break;
				case 528:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nPremHistoryExp1AndOrExp2 = RIC(t.m_nPremHistoryExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 529:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1HistoryKeyValue.nLeftType = RIC(t.m_Prem1HistoryKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 530:
					t.m_Prem1HistoryKeyValue.lLeftNum = RI(t.m_Prem1HistoryKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 531:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1HistoryKeyValue.nCompOper = RIC(t.m_Prem1HistoryKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 532:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem1HistoryKeyValue.nRightType = RIC(t.m_Prem1HistoryKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 533:
					t.m_Prem1HistoryKeyValue.lRightNum = RI(t.m_Prem1HistoryKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 534:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2HistoryKeyValue.nLeftType = RIC(t.m_Prem2HistoryKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 535:
					t.m_Prem2HistoryKeyValue.lLeftNum = RI(t.m_Prem2HistoryKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 536:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2HistoryKeyValue.nCompOper = RIC(t.m_Prem2HistoryKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 537:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prem2HistoryKeyValue.nRightType = RIC(t.m_Prem2HistoryKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 538:
					t.m_Prem2HistoryKeyValue.lRightNum = RI(t.m_Prem2HistoryKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 539:
					t.m_bFinHistoryNeedComp = RB(t.m_bFinHistoryNeedComp, checkBox_NewValue.Checked);
					break;
				case 540:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nFinHistoryExp1AndOrExp2 = RIC(t.m_nFinHistoryExp1AndOrExp2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 541:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1HistoryKeyValue.nLeftType = RIC(t.m_Fin1HistoryKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 542:
					t.m_Fin1HistoryKeyValue.lLeftNum = RI(t.m_Fin1HistoryKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 543:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1HistoryKeyValue.nCompOper = RIC(t.m_Fin1HistoryKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 544:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin1HistoryKeyValue.nRightType = RIC(t.m_Fin1HistoryKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 545:
					t.m_Fin1HistoryKeyValue.lRightNum = RI(t.m_Fin1HistoryKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 546:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2HistoryKeyValue.nLeftType = RIC(t.m_Fin2HistoryKeyValue.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 547:
					t.m_Fin2HistoryKeyValue.lLeftNum = RI(t.m_Fin2HistoryKeyValue.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 548:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2HistoryKeyValue.nCompOper = RIC(t.m_Fin2HistoryKeyValue.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 549:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Fin2HistoryKeyValue.nRightType = RIC(t.m_Fin2HistoryKeyValue.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 550:
					t.m_Fin2HistoryKeyValue.lRightNum = RI(t.m_Fin2HistoryKeyValue.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 551:
					t.m_chatGroupId = RI(t.m_chatGroupId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 552:
					t.m_bRecordDeliverTime = RB(t.m_bRecordDeliverTime, checkBox_NewValue.Checked);
					break;
				case 553:
					t.m_iGuessStringID = RI(t.m_iGuessStringID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 554:
					t.m_bPropNeedComp_personal = RB(t.m_bPropNeedComp_personal, checkBox_NewValue.Checked);
					break;
				case 555:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_nPropExp1AndOrExp2_personal = RIC(t.m_nPropExp1AndOrExp2_personal, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 556:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop1KeyValue_personal.nLeftType = RIC(t.m_Prop1KeyValue_personal.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 557:
					t.m_Prop1KeyValue_personal.lLeftNum = RI(t.m_Prop1KeyValue_personal.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 558:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop1KeyValue_personal.nCompOper = RIC(t.m_Prop1KeyValue_personal.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 559:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop1KeyValue_personal.nRightType = RIC(t.m_Prop1KeyValue_personal.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 560:
					t.m_Prop1KeyValue_personal.lRightNum = RI(t.m_Prop1KeyValue_personal.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 561:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop2KeyValue_personal.nLeftType = RIC(t.m_Prop2KeyValue_personal.nLeftType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 562:
					t.m_Prop2KeyValue_personal.lLeftNum = RI(t.m_Prop2KeyValue_personal.lLeftNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 563:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop2KeyValue_personal.nCompOper = RIC(t.m_Prop2KeyValue_personal.nCompOper, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 564:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_Prop2KeyValue_personal.nRightType = RIC(t.m_Prop2KeyValue_personal.nRightType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 565:
					t.m_Prop2KeyValue_personal.lRightNum = RI(t.m_Prop2KeyValue_personal.lRightNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 566:
					t.m_lFrequencyNum = RI(t.m_lFrequencyNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 567:
					t.m_bShowMethod = RB(t.m_bShowMethod, checkBox_NewValue.Checked);
					break;
				}
			}
			else if (comboBox_Parameters.SelectedIndex < 2)
			{
				switch (ParameterId)
				{
				case 0:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_ulAwardType_S = RIC(t.m_ulAwardType_S, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				case 1:
					stOldValue = comboBox_OldValue.SelectedIndex.ToString();
					stNewValue = comboBox_NewValue.SelectedIndex.ToString();
					t.m_ulAwardType_F = RIC(t.m_ulAwardType_F, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
					break;
				}
			}
			else
			{
				if (checkBox_m_Award_S.Checked)
				{
					RaplaceAward(t.m_Award_S);
				}
				if (checkBox_m_Award_F.Checked)
				{
					RaplaceAward(t.m_Award_F);
				}
				if (checkBox_m_AwByRatio_S.Checked)
				{
					for (int num128 = 0; num128 < t.m_AwByRatio_S.m_Awards.Length; num128++)
					{
						RaplaceAward(t.m_AwByRatio_S.m_Awards[num128]);
					}
				}
				if (checkBox_m_AwByRatio_F.Checked)
				{
					for (int num129 = 0; num129 < t.m_AwByRatio_F.m_Awards.Length; num129++)
					{
						RaplaceAward(t.m_AwByRatio_F.m_Awards[num129]);
					}
				}
				if (checkBox_m_AwByItems_S.Checked)
				{
					for (int num130 = 0; num130 < t.m_AwByItems_S.m_Awards.Length; num130++)
					{
						RaplaceAward(t.m_AwByItems_S.m_Awards[num130]);
					}
				}
				if (checkBox_m_AwByItems_F.Checked)
				{
					for (int num131 = 0; num131 < t.m_AwByItems_F.m_Awards.Length; num131++)
					{
						RaplaceAward(t.m_AwByItems_F.m_Awards[num131]);
					}
				}
				if (checkBox_AwByTaskEventRatio_S.Checked)
				{
					for (int num132 = 0; num132 < t.AwByTaskEventRatio_S.m_Awards.Length; num132++)
					{
						RaplaceAward(t.AwByTaskEventRatio_S.m_Awards[num132]);
					}
				}
				if (checkBox_AwByTaskEventRatio_F.Checked)
				{
					for (int num133 = 0; num133 < t.AwByTaskEventRatio_F.m_Awards.Length; num133++)
					{
						RaplaceAward(t.AwByTaskEventRatio_F.m_Awards[num133]);
					}
				}
				if (checkBox_AwByCarrierHp_S.Checked)
				{
					for (int num134 = 0; num134 < t.AwByCarrierHp_S.m_Awards.Length; num134++)
					{
						RaplaceAward(t.AwByCarrierHp_S.m_Awards[num134]);
					}
				}
				if (checkBox_AwByCarrierHp_F.Checked)
				{
					for (int num135 = 0; num135 < t.AwByCarrierHp_F.m_Awards.Length; num135++)
					{
						RaplaceAward(t.AwByCarrierHp_F.m_Awards[num135]);
					}
				}
				if (checkBox_AwByVar_S.Checked)
				{
					for (int num136 = 0; num136 < t.AwByVar_S.m_Awards.Length; num136++)
					{
						RaplaceAward(t.AwByVar_S.m_Awards[num136]);
					}
				}
				if (checkBox_AwByVar_F.Checked)
				{
					for (int num137 = 0; num137 < t.AwByVar_F.m_Awards.Length; num137++)
					{
						RaplaceAward(t.AwByVar_F.m_Awards[num137]);
					}
				}
			}
		}
		for (int num138 = 0; num138 < t.pSub.Length; num138++)
		{
			Raplace(t.pSub[num138], n.Nodes[num138]);
		}
	}

	private void RaplaceAward(AWARD_DATA Award)
	{
		string stOldValue = textBox_OldValue.Text;
		string stNewValue = textBox_NewValue.Text;
		switch (ParameterId)
		{
		case 2:
			Award.m_ulGoldNum = RI(Award.m_ulGoldNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 3:
			Award.m_ulExp = RI(Award.m_ulExp, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 4:
			Award.m_ulRealmExp = RI(Award.m_ulRealmExp, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 5:
			Award.m_bExpandRealmLevelMax = RB(Award.m_bExpandRealmLevelMax, checkBox_NewValue.Checked);
			break;
		case 6:
			Award.m_ulNewTask = RI(Award.m_ulNewTask, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 7:
			Award.m_ulSP = RI(Award.m_ulSP, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 8:
			Award.m_lReputation = RI(Award.m_lReputation, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 9:
			if (comboBox_OldValue.SelectedIndex < 9)
			{
				stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			}
			else
			{
				switch (comboBox_OldValue.SelectedIndex)
				{
				case 9:
					stOldValue = 20.ToString();
					break;
				case 10:
					stOldValue = 30.ToString();
					break;
				case 11:
					stOldValue = 21.ToString();
					break;
				case 12:
					stOldValue = 31.ToString();
					break;
				case 13:
					stOldValue = 22.ToString();
					break;
				case 14:
					stOldValue = 32.ToString();
					break;
				case 15:
					stOldValue = 40.ToString();
					break;
				case 16:
					stOldValue = 41.ToString();
					break;
				}
			}
			if (comboBox_NewValue.SelectedIndex < 9)
			{
				stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			}
			else
			{
				switch (comboBox_NewValue.SelectedIndex)
				{
				case 9:
					stNewValue = 20.ToString();
					break;
				case 10:
					stNewValue = 30.ToString();
					break;
				case 11:
					stNewValue = 21.ToString();
					break;
				case 12:
					stNewValue = 31.ToString();
					break;
				case 13:
					stNewValue = 22.ToString();
					break;
				case 14:
					stNewValue = 32.ToString();
					break;
				case 15:
					stNewValue = 40.ToString();
					break;
				case 16:
					stNewValue = 41.ToString();
					break;
				}
			}
			Award.m_ulNewPeriod = RIC(Award.m_ulNewPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 10:
			Award.m_ulNewRelayStation = RI(Award.m_ulNewRelayStation, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 11:
			Award.m_ulStorehouseSize = RI(Award.m_ulStorehouseSize, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 12:
			Award.m_ulStorehouseSize2 = RI(Award.m_ulStorehouseSize2, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 13:
			Award.m_ulStorehouseSize3 = RI(Award.m_ulStorehouseSize3, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 14:
			Award.m_ulStorehouseSize4 = RI(Award.m_ulStorehouseSize4, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 15:
			Award.m_lInventorySize = RI(Award.m_lInventorySize, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 16:
			Award.m_ulPetInventorySize = RI(Award.m_ulPetInventorySize, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 17:
			Award.m_ulFuryULimit = RI(Award.m_ulFuryULimit, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 18:
			Award.m_ulTransWldId = RI(Award.m_ulTransWldId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 19:
			Award.m_TransPt.v[0] = ReplaceFloat(Award.m_TransPt.v[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 20:
			Award.m_TransPt.v[1] = ReplaceFloat(Award.m_TransPt.v[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 21:
			Award.m_TransPt.v[2] = ReplaceFloat(Award.m_TransPt.v[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 22:
			Award.m_lMonsCtrl = RI(Award.m_lMonsCtrl, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 23:
			Award.m_bTrigCtrl = RB(Award.m_bTrigCtrl, checkBox_NewValue.Checked);
			break;
		case 24:
			Award.m_bUseLevCo = RB(Award.m_bUseLevCo, checkBox_NewValue.Checked);
			break;
		case 25:
			Award.m_bDivorce = RB(Award.m_bDivorce, checkBox_NewValue.Checked);
			break;
		case 26:
			Award.m_bSendMsg = RB(Award.m_bSendMsg, checkBox_NewValue.Checked);
			break;
		case 27:
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			Award.m_nMsgChannel = RIC(Award.m_nMsgChannel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 28:
		{
			for (int num5 = 0; num5 < Award.m_CandItems.Length; num5++)
			{
				Award.m_CandItems[num5].m_bRandChoose = RB(Award.m_CandItems[num5].m_bRandChoose, checkBox_NewValue.Checked);
			}
			break;
		}
		case 29:
		{
			for (int num = 0; num < Award.m_CandItems.Length; num++)
			{
				for (int num2 = 0; num2 < Award.m_CandItems[num].m_AwardItems.Length; num2++)
				{
					Award.m_CandItems[num].m_AwardItems[num2].m_ulItemTemplId = RI(Award.m_CandItems[num].m_AwardItems[num2].m_ulItemTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
				}
			}
			break;
		}
		case 30:
		{
			for (int k = 0; k < Award.m_CandItems.Length; k++)
			{
				for (int l = 0; l < Award.m_CandItems[k].m_AwardItems.Length; l++)
				{
					Award.m_CandItems[k].m_AwardItems[l].m_bCommonItem = RB(Award.m_CandItems[k].m_AwardItems[l].m_bCommonItem, checkBox_NewValue.Checked);
				}
			}
			break;
		}
		case 31:
		{
			for (int num31 = 0; num31 < Award.m_CandItems.Length; num31++)
			{
				for (int num32 = 0; num32 < Award.m_CandItems[num31].m_AwardItems.Length; num32++)
				{
					Award.m_CandItems[num31].m_AwardItems[num32].m_ulItemNum = RI(Award.m_CandItems[num31].m_AwardItems[num32].m_ulItemNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
				}
			}
			break;
		}
		case 32:
		{
			for (int num29 = 0; num29 < Award.m_CandItems.Length; num29++)
			{
				for (int num30 = 0; num30 < Award.m_CandItems[num29].m_AwardItems.Length; num30++)
				{
					Award.m_CandItems[num29].m_AwardItems[num30].m_fProb = ReplaceFloat(Award.m_CandItems[num29].m_AwardItems[num30].m_fProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
				}
			}
			break;
		}
		case 33:
		{
			for (int num27 = 0; num27 < Award.m_CandItems.Length; num27++)
			{
				for (int num28 = 0; num28 < Award.m_CandItems[num27].m_AwardItems.Length; num28++)
				{
					Award.m_CandItems[num27].m_AwardItems[num28].m_lPeriod = RI(Award.m_CandItems[num27].m_AwardItems[num28].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
				}
			}
			break;
		}
		case 34:
			Award.m_SummonedMonsters.m_bRandChoose = RB(Award.m_SummonedMonsters.m_bRandChoose, checkBox_NewValue.Checked);
			break;
		case 35:
			Award.m_SummonedMonsters.m_ulSummonRadius = RI(Award.m_SummonedMonsters.m_ulSummonRadius, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 36:
			Award.m_SummonedMonsters.m_bDeathDisappear = RB(Award.m_SummonedMonsters.m_bDeathDisappear, checkBox_NewValue.Checked);
			break;
		case 37:
		{
			for (int num26 = 0; num26 < Award.m_SummonedMonsters.m_Monsters.Length; num26++)
			{
				Award.m_SummonedMonsters.m_Monsters[num26].m_ulMonsterTemplId = RI(Award.m_SummonedMonsters.m_Monsters[num26].m_ulMonsterTemplId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 38:
		{
			for (int num25 = 0; num25 < Award.m_SummonedMonsters.m_Monsters.Length; num25++)
			{
				Award.m_SummonedMonsters.m_Monsters[num25].m_ulMonsterNum = RI(Award.m_SummonedMonsters.m_Monsters[num25].m_ulMonsterNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 39:
		{
			for (int num24 = 0; num24 < Award.m_SummonedMonsters.m_Monsters.Length; num24++)
			{
				Award.m_SummonedMonsters.m_Monsters[num24].m_fSummonProb = ReplaceFloat(Award.m_SummonedMonsters.m_Monsters[num24].m_fSummonProb, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 40:
		{
			for (int num23 = 0; num23 < Award.m_SummonedMonsters.m_Monsters.Length; num23++)
			{
				Award.m_SummonedMonsters.m_Monsters[num23].m_lPeriod = RI(Award.m_SummonedMonsters.m_Monsters[num23].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 41:
			Award.m_bAwardDeath = RB(Award.m_bAwardDeath, checkBox_NewValue.Checked);
			break;
		case 42:
			Award.m_bAwardDeathWithLoss = RB(Award.m_bAwardDeathWithLoss, checkBox_NewValue.Checked);
			break;
		case 43:
			Award.m_ulDividend = RI(Award.m_ulDividend, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 44:
			Award.m_bAwardSkill = RB(Award.m_bAwardSkill, checkBox_NewValue.Checked);
			break;
		case 45:
			Award.m_iAwardSkillID = RI(Award.m_iAwardSkillID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 46:
			Award.m_iAwardSkillLevel = RI(Award.m_iAwardSkillLevel, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 47:
			Award.m_iSoloTowerChallengeScore = RI(Award.m_iSoloTowerChallengeScore, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 48:
			Award.m_ulSpecifyContribTaskID = RI(Award.m_ulSpecifyContribTaskID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 49:
			Award.m_ulSpecifyContribSubTaskID = RI(Award.m_ulSpecifyContribSubTaskID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 50:
			Award.m_ulSpecifyContrib = RI(Award.m_ulSpecifyContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 51:
			Award.m_ulContrib = RI(Award.m_ulContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 52:
			Award.m_ulRandContrib = RI(Award.m_ulRandContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 53:
			Award.m_ulLowestcontrib = RI(Award.m_ulLowestcontrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 54:
			Award.m_iFactionContrib = RI(Award.m_iFactionContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 55:
			Award.m_iFactionExpContrib = RI(Award.m_iFactionExpContrib, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 56:
			Award.m_PQRankingAward.m_bAwardByProf = RB(Award.m_PQRankingAward.m_bAwardByProf, checkBox_NewValue.Checked);
			break;
		case 57:
		{
			for (int num22 = 0; num22 < Award.m_PQRankingAward.m_RankingAward.Length; num22++)
			{
				Award.m_PQRankingAward.m_RankingAward[num22].m_iRankingStart = RI(Award.m_PQRankingAward.m_RankingAward[num22].m_iRankingStart, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 58:
		{
			for (int num21 = 0; num21 < Award.m_PQRankingAward.m_RankingAward.Length; num21++)
			{
				Award.m_PQRankingAward.m_RankingAward[num21].m_iRankingEnd = RI(Award.m_PQRankingAward.m_RankingAward[num21].m_iRankingEnd, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 59:
		{
			for (int num20 = 0; num20 < Award.m_PQRankingAward.m_RankingAward.Length; num20++)
			{
				Award.m_PQRankingAward.m_RankingAward[num20].m_bCommonItem = RB(Award.m_PQRankingAward.m_RankingAward[num20].m_bCommonItem, checkBox_NewValue.Checked);
			}
			break;
		}
		case 60:
		{
			for (int num19 = 0; num19 < Award.m_PQRankingAward.m_RankingAward.Length; num19++)
			{
				Award.m_PQRankingAward.m_RankingAward[num19].m_ulAwardItemId = RI(Award.m_PQRankingAward.m_RankingAward[num19].m_ulAwardItemId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 61:
		{
			for (int num18 = 0; num18 < Award.m_PQRankingAward.m_RankingAward.Length; num18++)
			{
				Award.m_PQRankingAward.m_RankingAward[num18].m_ulAwardItemNum = RI(Award.m_PQRankingAward.m_RankingAward[num18].m_ulAwardItemNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 62:
		{
			for (int num17 = 0; num17 < Award.m_PQRankingAward.m_RankingAward.Length; num17++)
			{
				Award.m_PQRankingAward.m_RankingAward[num17].m_lPeriod = RI(Award.m_PQRankingAward.m_RankingAward[num17].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 63:
		{
			for (int num16 = 0; num16 < Award.m_plChangeKey.Length; num16++)
			{
				Award.m_plChangeKey[num16] = RI(Award.m_plChangeKey[num16], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 64:
		{
			for (int num15 = 0; num15 < Award.m_plChangeKeyValue.Length; num15++)
			{
				Award.m_plChangeKeyValue[num15] = RI(Award.m_plChangeKeyValue[num15], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 641:
		{
			for (int num14 = 0; num14 < Award.m_plChangeKeyValue2.Length; num14++)
			{
				Award.m_plChangeKeyValue2[num14] = RI(Award.m_plChangeKeyValue2[num14], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 65:
		{
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			for (int num13 = 0; num13 < Award.m_pbChangeType.Length; num13++)
			{
				Award.m_pbChangeType[num13] = Convert.ToByte(ReplaceByteCombo(Convert.ToByte(Award.m_pbChangeType[num13]), stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
			}
			break;
		}
		case 66:
		{
			for (int num12 = 0; num12 < Award.m_plHistoryChangeKey.Length; num12++)
			{
				Award.m_plHistoryChangeKey[num12] = RI(Award.m_plHistoryChangeKey[num12], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 67:
		{
			for (int num11 = 0; num11 < Award.m_plHistoryChangeKeyValue.Length; num11++)
			{
				Award.m_plHistoryChangeKeyValue[num11] = RI(Award.m_plHistoryChangeKeyValue[num11], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 671:
		{
			for (int num10 = 0; num10 < Award.m_plHistoryChangeKeyValue2.Length; num10++)
			{
				Award.m_plHistoryChangeKeyValue2[num10] = RI(Award.m_plHistoryChangeKeyValue2[num10], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 68:
		{
			for (int num9 = 0; num9 < Award.m_pbHistoryChangeType.Length; num9++)
			{
				Award.m_pbHistoryChangeType[num9] = Convert.ToByte(ReplaceByte(Convert.ToByte(Award.m_pbHistoryChangeType[num9]), stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
			}
			break;
		}
		case 69:
			Award.m_bMulti = RB(Award.m_bMulti, checkBox_NewValue.Checked);
			break;
		case 70:
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			Award.m_nNumType = RIC(Award.m_nNumType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 71:
			Award.m_lNum = RI(Award.m_lNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 72:
		{
			for (int num8 = 0; num8 < Award.m_plDisplayKey.Length; num8++)
			{
				Award.m_plDisplayKey[num8] = RI(Award.m_plDisplayKey[num8], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 73:
			Award.m_iForceContribution = RI(Award.m_iForceContribution, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 74:
			Award.m_iForceReputation = RI(Award.m_iForceReputation, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 75:
			Award.m_iForceActivity = RI(Award.m_iForceActivity, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 76:
			Award.m_iForceSetRepu = RI(Award.m_iForceSetRepu, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 77:
			Award.m_iTaskLimit = RI(Award.m_iTaskLimit, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 78:
		{
			for (int num7 = 0; num7 < Award.m_pTitleAward.Length; num7++)
			{
				Award.m_pTitleAward[num7].m_ulTitleID = RI(Award.m_pTitleAward[num7].m_ulTitleID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 79:
		{
			for (int num6 = 0; num6 < Award.m_pTitleAward.Length; num6++)
			{
				Award.m_pTitleAward[num6].m_lPeriod = RI(Award.m_pTitleAward[num6].m_lPeriod, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 80:
			Award.m_iLeaderShip = RI(Award.m_iLeaderShip, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 81:
			Award.m_iWorldContribution = RI(Award.m_iWorldContribution, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 82:
			Award.m_iHomeResource[0] = RI(Award.m_iHomeResource[0], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 83:
			Award.m_iHomeResource[1] = RI(Award.m_iHomeResource[1], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 84:
			Award.m_iHomeResource[2] = RI(Award.m_iHomeResource[2], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 85:
			Award.m_iHomeResource[3] = RI(Award.m_iHomeResource[3], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 86:
			Award.m_iHomeResource[4] = RI(Award.m_iHomeResource[4], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 87:
			Award.m_bCreateHome = RB(Award.m_bCreateHome, checkBox_NewValue.Checked);
			break;
		case 88:
			Award.m_bLeaveCarrier = RB(Award.m_bLeaveCarrier, checkBox_NewValue.Checked);
			break;
		case 89:
			Award.m_faction_money = RI(Award.m_faction_money, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 90:
			Award.m_faction_person_score = RI(Award.m_faction_person_score, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 91:
		{
			for (int num4 = 0; num4 < Award.AwardFactionTargetData.Length; num4++)
			{
				Award.AwardFactionTargetData[num4].FactionTargetId = RI(Award.AwardFactionTargetData[num4].FactionTargetId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 92:
		{
			for (int num3 = 0; num3 < Award.AwardFactionTargetData.Length; num3++)
			{
				Award.AwardFactionTargetData[num3].FactionNum = RI(Award.AwardFactionTargetData[num3].FactionNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 93:
			Award.m_bSubmitRankScore = RB(Award.m_bSubmitRankScore, checkBox_NewValue.Checked);
			break;
		case 94:
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			Award.submit_rank.m_iSubmitType = RIC(Award.submit_rank.m_iSubmitType, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 95:
			stOldValue = (comboBox_OldValue.SelectedIndex - 1).ToString();
			stNewValue = (comboBox_NewValue.SelectedIndex - 1).ToString();
			Award.submit_rank.m_iRankID = RIC(Award.submit_rank.m_iRankID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 96:
			Award.submit_rank.m_iTempRankID = RI(Award.submit_rank.m_iTempRankID, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 97:
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			Award.NewTaskSpace = RIC(Award.NewTaskSpace, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 98:
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			Award.m_iOpenSystem = RIC(Award.m_iOpenSystem, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 99:
			Award.m_iMentorStudentValue = RI(Award.m_iMentorStudentValue, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 100:
			Award.m_iCoupleIntimacy = RI(Award.m_iCoupleIntimacy, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 101:
			Award.m_ulCrossServerWldId = RI(Award.m_ulCrossServerWldId, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 102:
			Award.m_ulRedBookExp = RI(Award.m_ulRedBookExp, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 103:
			Award.m_iCampScore = RI(Award.m_iCampScore, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 104:
			Award.m_iCrossServerMoney = RI(Award.m_iCrossServerMoney, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 105:
			Award.m_iInviterAwardItem = RI(Award.m_iInviterAwardItem, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 106:
			Award.m_iRewardFriendPoint = RI(Award.m_iRewardFriendPoint, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 107:
			Award.m_iInviterAwardNum = RI(Award.m_iInviterAwardNum, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		case 108:
		{
			for (int n = 0; n < Award.PersonChangeKey.Length; n++)
			{
				Award.PersonChangeKey[n] = RI(Award.PersonChangeKey[n], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 109:
		{
			for (int m = 0; m < Award.PersonChangeKeyValue.Length; m++)
			{
				Award.PersonChangeKeyValue[m] = RI(Award.PersonChangeKeyValue[m], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 1091:
		{
			for (int j = 0; j < Award.PersonChangeKeyValue2.Length; j++)
			{
				Award.PersonChangeKeyValue2[j] = RI(Award.PersonChangeKeyValue2[j], stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			}
			break;
		}
		case 110:
		{
			stOldValue = comboBox_OldValue.SelectedIndex.ToString();
			stNewValue = comboBox_NewValue.SelectedIndex.ToString();
			for (int i = 0; i < Award.m_pbChangeType.Length; i++)
			{
				Award.PersonChangeType[i] = Convert.ToByte(ReplaceByteCombo(Convert.ToByte(Award.PersonChangeType[i]), stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex));
			}
			break;
		}
		case 111:
			Award.m_iPerceptionVal = RI(Award.m_iPerceptionVal, stOldValue, stNewValue, radioButton_SetNewValue.Checked, comboBox_ReplaceType.SelectedIndex);
			break;
		}
	}

	public void comboBox_Parameters_SetItems()
	{
		comboBox_Parameters.Items.Clear();
		if (radioButton_Properties.Checked)
		{
			for (int i = 1; i < parameters_properties.Count; i += 2)
			{
				comboBox_Parameters.Items.Add(parameters_properties[i]);
			}
		}
		else
		{
			for (int j = 1; j < parameters_awards.Count; j += 2)
			{
				comboBox_Parameters.Items.Add(parameters_awards[j]);
			}
		}
		comboBox_Parameters.SelectedIndex = 0;
	}

	private void comboBox_Parameters_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (radioButton_Properties.Checked)
		{
			ParameterId = (int)parameters_properties[comboBox_Parameters.SelectedIndex * 2];
			if (ParameterId == 2 || ParameterId == 3 || ParameterId == 10 || ParameterId == 11 || ParameterId == 27 || ParameterId == 28 || ParameterId == 29 || ParameterId == 30 || ParameterId == 31 || ParameterId == 32 || ParameterId == 33 || ParameterId == 34 || ParameterId == 35 || ParameterId == 36 || ParameterId == 37 || ParameterId == 39 || ParameterId == 47 || ParameterId == 55 || ParameterId == 63 || ParameterId == 64 || ParameterId == 70 || ParameterId == 71 || ParameterId == 72 || ParameterId == 73 || ParameterId == 74 || ParameterId == 75 || ParameterId == 76 || ParameterId == 78 || ParameterId == 79 || ParameterId == 82 || ParameterId == 83 || ParameterId == 84 || ParameterId == 85 || ParameterId == 89 || ParameterId == 90 || ParameterId == 91 || ParameterId == 94 || ParameterId == 95 || ParameterId == 96 || ParameterId == 98 || ParameterId == 99 || ParameterId == 100 || ParameterId == 101 || ParameterId == 102 || ParameterId == 103 || ParameterId == 104 || ParameterId == 110 || ParameterId == 112 || ParameterId == 113 || ParameterId == 114 || ParameterId == 116 || ParameterId == 117 || ParameterId == 118 || ParameterId == 119 || ParameterId == 121 || ParameterId == 124 || ParameterId == 125 || ParameterId == 126 || ParameterId == 129 || ParameterId == 130 || ParameterId == 133 || ParameterId == 134 || ParameterId == 136 || ParameterId == 140 || ParameterId == 141 || ParameterId == 143 || ParameterId == 148 || ParameterId == 151 || ParameterId == 153 || ParameterId == 156 || ParameterId == 157 || ParameterId == 159 || ParameterId == 161 || ParameterId == 162 || ParameterId == 163 || ParameterId == 164 || ParameterId == 165 || ParameterId == 166 || ParameterId == 167 || ParameterId == 168 || ParameterId == 169 || ParameterId == 172 || ParameterId == 173 || ParameterId == 192 || ParameterId == 193 || ParameterId == 194 || ParameterId == 195 || ParameterId == 196 || ParameterId == 198 || ParameterId == 199 || ParameterId == 200 || ParameterId == 202 || ParameterId == 203 || ParameterId == 205 || ParameterId == 207 || ParameterId == 208 || ParameterId == 209 || ParameterId == 219 || ParameterId == 220 || ParameterId == 232 || ParameterId == 234 || ParameterId == 236 || ParameterId == 238 || ParameterId == 240 || ParameterId == 242 || ParameterId == 244 || ParameterId == 245 || ParameterId == 246 || ParameterId == 247 || ParameterId == 248 || ParameterId == 251 || ParameterId == 254 || ParameterId == 256 || ParameterId == 259 || ParameterId == 261 || ParameterId == 264 || ParameterId == 265 || ParameterId == 268 || ParameterId == 272 || ParameterId == 276 || ParameterId == 279 || ParameterId == 280 || ParameterId == 281 || ParameterId == 287 || ParameterId == 294 || ParameterId == 302 || ParameterId == 304 || ParameterId == 308 || ParameterId == 340 || ParameterId == 367 || ParameterId == 369 || ParameterId == 371 || ParameterId == 372 || ParameterId == 373 || ParameterId == 377 || ParameterId == 378 || ParameterId == 381 || ParameterId == 390 || ParameterId == 392 || ParameterId == 393 || ParameterId == 395 || ParameterId == 397 || ParameterId == 399 || ParameterId == 402 || ParameterId == 403 || ParameterId == 408 || ParameterId == 410 || ParameterId == 412 || ParameterId == 414 || ParameterId == 426 || ParameterId == 435 || ParameterId == 436 || ParameterId == 437 || ParameterId == 439 || ParameterId == 441 || ParameterId == 442 || ParameterId == 444 || ParameterId == 446 || ParameterId == 453 || ParameterId == 460 || ParameterId == 461 || ParameterId == 473 || ParameterId == 474 || ParameterId == 483 || ParameterId == 488 || ParameterId == 500 || ParameterId == 512 || ParameterId == 513 || ParameterId == 515 || ParameterId == 517 || ParameterId == 527 || ParameterId == 539 || ParameterId == 554 || ParameterId == 552 || ParameterId == 567)
			{
				checkBox_NewValue.Visible = true;
				label3.Visible = false;
				textBox_OldValue.Visible = false;
				label4.Visible = false;
				textBox_NewValue.Visible = false;
				comboBox_OldValue.Visible = false;
				comboBox_NewValue.Visible = false;
			}
			else if (ParameterId == 0 || ParameterId == 9 || ParameterId == 12 || ParameterId == 18 || ParameterId == 24 || ParameterId == 25 || ParameterId == 88 || ParameterId == 155 || ParameterId == 158 || ParameterId == 160 || ParameterId == 174 || ParameterId == 175 || ParameterId == 181 || ParameterId == 184 || ParameterId == 190 || ParameterId == 212 || ParameterId == 213 || ParameterId == 214 || ParameterId == 221 || ParameterId == 222 || ParameterId == 224 || ParameterId == 225 || ParameterId == 227 || ParameterId == 229 || ParameterId == 230 || ParameterId == 257 || ParameterId == 269 || ParameterId == 273 || ParameterId == 282 || ParameterId == 283 || ParameterId == 292 || ParameterId == 341 || ParameterId == 342 || ParameterId == 344 || ParameterId == 345 || ParameterId == 347 || ParameterId == 349 || ParameterId == 350 || ParameterId == 356 || ParameterId == 358 || ParameterId == 382 || ParameterId == 401 || ParameterId == 404 || ParameterId == 405 || ParameterId == 406 || ParameterId == 407 || ParameterId == 418 || ParameterId == 419 || ParameterId == 428 || ParameterId == 431 || ParameterId == 438 || ParameterId == 452 || ParameterId == 459 || ParameterId == 462 || ParameterId == 463 || ParameterId == 465 || ParameterId == 466 || ParameterId == 468 || ParameterId == 470 || ParameterId == 471 || ParameterId == 475 || ParameterId == 486 || ParameterId == 489 || ParameterId == 490 || ParameterId == 492 || ParameterId == 493 || ParameterId == 495 || ParameterId == 497 || ParameterId == 498 || ParameterId == 501 || ParameterId == 502 || ParameterId == 504 || ParameterId == 505 || ParameterId == 507 || ParameterId == 509 || ParameterId == 510 || ParameterId == 522 || ParameterId == 525 || ParameterId == 528 || ParameterId == 529 || ParameterId == 531 || ParameterId == 532 || ParameterId == 534 || ParameterId == 536 || ParameterId == 537 || ParameterId == 540 || ParameterId == 541 || ParameterId == 543 || ParameterId == 544 || ParameterId == 546 || ParameterId == 548 || ParameterId == 549 || ParameterId == 555 || ParameterId == 556 || ParameterId == 558 || ParameterId == 559 || ParameterId == 561 || ParameterId == 563 || ParameterId == 564)
			{
				checkBox_NewValue.Visible = false;
				label3.Visible = true;
				textBox_OldValue.Visible = false;
				label4.Visible = true;
				textBox_NewValue.Visible = false;
				comboBox_OldValue.Visible = true;
				comboBox_NewValue.Visible = true;
				if (ParameterId == 233)
				{
					comboBox_OldValue.DropDownStyle = ComboBoxStyle.DropDown;
					comboBox_NewValue.DropDownStyle = ComboBoxStyle.DropDown;
				}
				else
				{
					comboBox_OldValue.DropDownStyle = ComboBoxStyle.DropDownList;
					comboBox_NewValue.DropDownStyle = ComboBoxStyle.DropDownList;
				}
				if (ParameterId == 0)
				{
					int num = 0;
					if (GlobalData.version >= 156)
					{
						num = 50;
					}
					ItemsOld = new string[29]
					{
						GlobalProgramData.TX(2000 + num),
						GlobalProgramData.TX(2001 + num),
						GlobalProgramData.TX(2002 + num),
						GlobalProgramData.TX(2003 + num),
						GlobalProgramData.TX(2004 + num),
						GlobalProgramData.TX(2005 + num),
						GlobalProgramData.TX(2006 + num),
						GlobalProgramData.TX(2007 + num),
						GlobalProgramData.TX(2008 + num),
						GlobalProgramData.TX(2009 + num),
						GlobalProgramData.TX(2010 + num),
						GlobalProgramData.TX(2011 + num),
						GlobalProgramData.TX(2012 + num),
						GlobalProgramData.TX(2013 + num),
						GlobalProgramData.TX(2014 + num),
						GlobalProgramData.TX(2015 + num),
						GlobalProgramData.TX(2016 + num),
						GlobalProgramData.TX(2017 + num),
						GlobalProgramData.TX(2018 + num),
						GlobalProgramData.TX(2019 + num),
						GlobalProgramData.TX(2020 + num),
						GlobalProgramData.TX(2021 + num),
						GlobalProgramData.TX(2022 + num),
						GlobalProgramData.TX(2023 + num),
						GlobalProgramData.TX(2024 + num),
						GlobalProgramData.TX(2025 + num),
						GlobalProgramData.TX(2026 + num),
						GlobalProgramData.TX(9050 + num),
						GlobalProgramData.TX(9051 + num)
					};
				}
				else if (ParameterId == 9 || ParameterId == 18 || ParameterId == 24 || ParameterId == 181)
				{
					ItemsOld = new string[8]
					{
						GlobalProgramData.TX(2100),
						GlobalProgramData.TX(2101),
						GlobalProgramData.TX(2102),
						GlobalProgramData.TX(2103),
						GlobalProgramData.TX(2104),
						GlobalProgramData.TX(2105),
						GlobalProgramData.TX(2106),
						GlobalProgramData.TX(2107)
					};
				}
				else if (ParameterId == 12)
				{
					ItemsOld = new string[4]
					{
						GlobalProgramData.TX(2200),
						GlobalProgramData.TX(2201),
						GlobalProgramData.TX(2202),
						GlobalProgramData.TX(2203)
					};
				}
				else if (ParameterId == 25)
				{
					ItemsOld = new string[5]
					{
						GlobalProgramData.TX(2300),
						GlobalProgramData.TX(2301),
						GlobalProgramData.TX(2302),
						GlobalProgramData.TX(2303),
						GlobalProgramData.TX(2304)
					};
				}
				else if (ParameterId == 88 || ParameterId == 486 || ParameterId == 525)
				{
					ItemsOld = new string[4]
					{
						GlobalProgramData.TX(2620),
						GlobalProgramData.TX(2621),
						GlobalProgramData.TX(2622),
						GlobalProgramData.TX(2623)
					};
				}
				else if (ParameterId == 522)
				{
					ItemsOld = new string[GlobalProgramData.gfxtypeslist.Count];
					Dictionary<int, int>.ValueCollection values = GlobalProgramData.gfxtypeslist.Values;
					for (int i = 0; i < ItemsOld.Length; i++)
					{
						ItemsOld[i] = GlobalProgramData.TX(values.ElementAt(i));
					}
				}
				else if (ParameterId == 428)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(2310),
						GlobalProgramData.TX(2311)
					};
				}
				else if (ParameterId == 155)
				{
					ItemsOld = new string[17]
					{
						GlobalProgramData.TX(2400),
						GlobalProgramData.TX(2401),
						GlobalProgramData.TX(2402),
						GlobalProgramData.TX(2403),
						GlobalProgramData.TX(2404),
						GlobalProgramData.TX(2405),
						GlobalProgramData.TX(2406),
						GlobalProgramData.TX(2407),
						GlobalProgramData.TX(2408),
						GlobalProgramData.TX(2420),
						GlobalProgramData.TX(2430),
						GlobalProgramData.TX(2421),
						GlobalProgramData.TX(2431),
						GlobalProgramData.TX(2422),
						GlobalProgramData.TX(2432),
						GlobalProgramData.TX(2440),
						GlobalProgramData.TX(2441)
					};
				}
				else if (ParameterId == 158)
				{
					ItemsOld = new string[5]
					{
						GlobalProgramData.TX(2450),
						GlobalProgramData.TX(2451),
						GlobalProgramData.TX(2452),
						GlobalProgramData.TX(2453),
						GlobalProgramData.TX(2454)
					};
				}
				else if (ParameterId == 160 || ParameterId == 214 || ParameterId == 292)
				{
					ItemsOld = new string[3]
					{
						GlobalProgramData.TX(2460),
						GlobalProgramData.TX(2461),
						GlobalProgramData.TX(2462)
					};
				}
				else if (ParameterId == 174)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(3880),
						GlobalProgramData.TX(3881)
					};
				}
				else if (ParameterId == 175)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(3890),
						GlobalProgramData.TX(3891)
					};
				}
				else if (ParameterId == 184)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(3900),
						GlobalProgramData.TX(3901)
					};
				}
				else if (ParameterId == 190)
				{
					ItemsOld = new string[4]
					{
						GlobalProgramData.TX(2463),
						GlobalProgramData.TX(2464),
						GlobalProgramData.TX(2465),
						GlobalProgramData.TX(2466)
					};
				}
				else if (ParameterId == 212)
				{
					ItemsOld = new string[7]
					{
						GlobalProgramData.TX(2470),
						GlobalProgramData.TX(2471),
						GlobalProgramData.TX(2472),
						GlobalProgramData.TX(2473),
						GlobalProgramData.TX(2474),
						GlobalProgramData.TX(2475),
						GlobalProgramData.TX(2476)
					};
				}
				else if (ParameterId == 213)
				{
					ItemsOld = new string[16]
					{
						GlobalProgramData.TX(2480),
						GlobalProgramData.TX(2481),
						GlobalProgramData.TX(2482),
						GlobalProgramData.TX(2483),
						GlobalProgramData.TX(2484),
						GlobalProgramData.TX(2485),
						GlobalProgramData.TX(2486),
						GlobalProgramData.TX(2487),
						GlobalProgramData.TX(2488),
						GlobalProgramData.TX(2489),
						GlobalProgramData.TX(2490),
						GlobalProgramData.TX(2491),
						GlobalProgramData.TX(2492),
						GlobalProgramData.TX(2493),
						GlobalProgramData.TX(2494),
						GlobalProgramData.TX(2495)
					};
				}
				else if (ParameterId == 221 || ParameterId == 341 || ParameterId == 462 || ParameterId == 489 || ParameterId == 501 || ParameterId == 528 || ParameterId == 540 || ParameterId == 555)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(3140),
						GlobalProgramData.TX(3141)
					};
				}
				else if (ParameterId == 222 || ParameterId == 225 || ParameterId == 227 || ParameterId == 230 || ParameterId == 342 || ParameterId == 345 || ParameterId == 347 || ParameterId == 350 || ParameterId == 463 || ParameterId == 466 || ParameterId == 468 || ParameterId == 471 || ParameterId == 490 || ParameterId == 493 || ParameterId == 495 || ParameterId == 498 || ParameterId == 502 || ParameterId == 505 || ParameterId == 507 || ParameterId == 510 || ParameterId == 529 || ParameterId == 532 || ParameterId == 534 || ParameterId == 537 || ParameterId == 541 || ParameterId == 544 || ParameterId == 546 || ParameterId == 549 || ParameterId == 556 || ParameterId == 559 || ParameterId == 561 || ParameterId == 564)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(2510),
						GlobalProgramData.TX(2511)
					};
				}
				else if (ParameterId == 224 || ParameterId == 229 || ParameterId == 344 || ParameterId == 349 || ParameterId == 465 || ParameterId == 470 || ParameterId == 492 || ParameterId == 497 || ParameterId == 504 || ParameterId == 509 || ParameterId == 531 || ParameterId == 536 || ParameterId == 543 || ParameterId == 548 || ParameterId == 558 || ParameterId == 563)
				{
					ItemsOld = new string[4]
					{
						GlobalProgramData.TX(2520),
						GlobalProgramData.TX(2521),
						GlobalProgramData.TX(2522),
						GlobalProgramData.TX(2523)
					};
				}
				else if (ParameterId == 257)
				{
					ItemsOld = new string[6]
					{
						GlobalProgramData.TX(2540),
						GlobalProgramData.TX(2541),
						GlobalProgramData.TX(2542),
						GlobalProgramData.TX(2543),
						GlobalProgramData.TX(2544),
						GlobalProgramData.TX(2545)
					};
				}
				else if (ParameterId == 269)
				{
					ItemsOld = new string[6]
					{
						GlobalProgramData.TX(2550),
						GlobalProgramData.TX(2551),
						GlobalProgramData.TX(2552),
						GlobalProgramData.TX(2553),
						GlobalProgramData.TX(2554),
						GlobalProgramData.TX(2555)
					};
				}
				else if (ParameterId == 273)
				{
					ItemsOld = new string[5]
					{
						GlobalProgramData.TX(2560),
						GlobalProgramData.TX(2561),
						GlobalProgramData.TX(2562),
						GlobalProgramData.TX(2563),
						GlobalProgramData.TX(2564)
					};
				}
				else if (ParameterId == 282)
				{
					ItemsOld = new string[43]
					{
						GlobalProgramData.TX(2570),
						GlobalProgramData.TX(2571),
						GlobalProgramData.TX(2572),
						GlobalProgramData.TX(2573),
						GlobalProgramData.TX(2574),
						GlobalProgramData.TX(2575),
						GlobalProgramData.TX(2576),
						GlobalProgramData.TX(2577),
						GlobalProgramData.TX(2578),
						GlobalProgramData.TX(2579),
						GlobalProgramData.TX(2580),
						GlobalProgramData.TX(2581),
						GlobalProgramData.TX(2582),
						GlobalProgramData.TX(2583),
						GlobalProgramData.TX(2584),
						GlobalProgramData.TX(2585),
						GlobalProgramData.TX(2586),
						GlobalProgramData.TX(2587),
						GlobalProgramData.TX(2588),
						GlobalProgramData.TX(2589),
						GlobalProgramData.TX(2590),
						GlobalProgramData.TX(2591),
						GlobalProgramData.TX(2592),
						GlobalProgramData.TX(2593),
						GlobalProgramData.TX(2594),
						GlobalProgramData.TX(2595),
						GlobalProgramData.TX(2596),
						GlobalProgramData.TX(2597),
						GlobalProgramData.TX(2598),
						GlobalProgramData.TX(2599),
						GlobalProgramData.TX(2600),
						GlobalProgramData.TX(2601),
						GlobalProgramData.TX(2602),
						GlobalProgramData.TX(2603),
						GlobalProgramData.TX(2604),
						GlobalProgramData.TX(2605),
						GlobalProgramData.TX(2606),
						GlobalProgramData.TX(2607),
						GlobalProgramData.TX(9102),
						GlobalProgramData.TX(9103),
						GlobalProgramData.TX(9104),
						GlobalProgramData.TX(9105),
						GlobalProgramData.TX(9106)
					};
				}
				else if (ParameterId == 283)
				{
					ItemsOld = new string[6]
					{
						GlobalProgramData.TX(2610),
						GlobalProgramData.TX(2611),
						GlobalProgramData.TX(2612),
						GlobalProgramData.TX(2613),
						GlobalProgramData.TX(2614),
						GlobalProgramData.TX(2615)
					};
				}
				else if (ParameterId == 356)
				{
					ItemsOld = new string[GlobalProgramData.emotionslist.Count];
					Dictionary<int, int>.ValueCollection values2 = GlobalProgramData.emotionslist.Values;
					for (int j = 0; j < ItemsOld.Length; j++)
					{
						ItemsOld[j] = GlobalProgramData.TX(values2.ElementAt(j));
					}
				}
				else if (ParameterId == 358)
				{
					ItemsOld = new string[9]
					{
						GlobalProgramData.TX(2900),
						GlobalProgramData.TX(2901),
						GlobalProgramData.TX(2902),
						GlobalProgramData.TX(2903),
						GlobalProgramData.TX(2904),
						GlobalProgramData.TX(2905),
						GlobalProgramData.TX(2906),
						GlobalProgramData.TX(2907),
						GlobalProgramData.TX(2908)
					};
				}
				else if (ParameterId == 382)
				{
					ItemsOld = new string[3]
					{
						GlobalProgramData.TX(3500),
						GlobalProgramData.TX(3501),
						GlobalProgramData.TX(3502)
					};
				}
				else if (ParameterId == 401 || ParameterId == 405)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(3840),
						GlobalProgramData.TX(3841)
					};
				}
				else if (ParameterId == 404 || ParameterId == 406 || ParameterId == 407 || ParameterId == 418 || ParameterId == 431)
				{
					ItemsOld = new string[2]
					{
						GlobalProgramData.TX(3850),
						GlobalProgramData.TX(3851)
					};
				}
				else if (ParameterId == 419)
				{
					ItemsOld = new string[6]
					{
						GlobalProgramData.TX(3860),
						GlobalProgramData.TX(3861),
						GlobalProgramData.TX(3862),
						GlobalProgramData.TX(3863),
						GlobalProgramData.TX(3864),
						GlobalProgramData.TX(3865)
					};
				}
				else if (ParameterId == 438)
				{
					ItemsOld = new string[10]
					{
						GlobalProgramData.TX(3910),
						GlobalProgramData.TX(3911),
						GlobalProgramData.TX(3912),
						GlobalProgramData.TX(3913),
						GlobalProgramData.TX(3914),
						GlobalProgramData.TX(3915),
						GlobalProgramData.TX(3916),
						GlobalProgramData.TX(3917),
						GlobalProgramData.TX(3918),
						GlobalProgramData.TX(3919)
					};
				}
				else if (ParameterId == 452 || ParameterId == 459)
				{
					ItemsOld = new string[9]
					{
						GlobalProgramData.TX(2099),
						GlobalProgramData.TX(2100),
						GlobalProgramData.TX(2101),
						GlobalProgramData.TX(2102),
						GlobalProgramData.TX(2103),
						GlobalProgramData.TX(2104),
						GlobalProgramData.TX(2105),
						GlobalProgramData.TX(2106),
						GlobalProgramData.TX(2107)
					};
				}
				else if (ParameterId == 475)
				{
					ItemsOld = new string[10]
					{
						GlobalProgramData.TX(3920),
						GlobalProgramData.TX(3921),
						GlobalProgramData.TX(3922),
						GlobalProgramData.TX(3923),
						GlobalProgramData.TX(3924),
						GlobalProgramData.TX(3925),
						GlobalProgramData.TX(3926),
						GlobalProgramData.TX(3927),
						GlobalProgramData.TX(3928),
						GlobalProgramData.TX(3929)
					};
				}
				ItemsNew = new string[ItemsOld.Length];
				ItemsOld.CopyTo(ItemsNew, 0);
				comboBox_OldValue.DataSource = ItemsOld;
				comboBox_NewValue.DataSource = ItemsNew;
			}
			else
			{
				checkBox_NewValue.Visible = false;
				label3.Visible = true;
				textBox_OldValue.Visible = true;
				label4.Visible = true;
				textBox_NewValue.Visible = true;
				comboBox_OldValue.Visible = false;
				comboBox_NewValue.Visible = false;
			}
			return;
		}
		ParameterId = (int)parameters_awards[comboBox_Parameters.SelectedIndex * 2];
		if (ParameterId == 5 || ParameterId == 23 || ParameterId == 24 || ParameterId == 25 || ParameterId == 26 || ParameterId == 28 || ParameterId == 30 || ParameterId == 34 || ParameterId == 36 || ParameterId == 41 || ParameterId == 42 || ParameterId == 44 || ParameterId == 56 || ParameterId == 59 || ParameterId == 69 || ParameterId == 87 || ParameterId == 88 || ParameterId == 93 || ParameterId == 566)
		{
			checkBox_NewValue.Visible = true;
			label3.Visible = false;
			textBox_OldValue.Visible = false;
			label4.Visible = false;
			textBox_NewValue.Visible = false;
			comboBox_OldValue.Visible = false;
			comboBox_NewValue.Visible = false;
		}
		else if (ParameterId == 0 || ParameterId == 1 || ParameterId == 9 || ParameterId == 27 || ParameterId == 65 || ParameterId == 68 || ParameterId == 70 || ParameterId == 94 || ParameterId == 95 || ParameterId == 97 || ParameterId == 98 || ParameterId == 110)
		{
			checkBox_NewValue.Visible = false;
			label3.Visible = true;
			textBox_OldValue.Visible = false;
			label4.Visible = true;
			textBox_NewValue.Visible = false;
			comboBox_OldValue.Visible = true;
			comboBox_NewValue.Visible = true;
			if (ParameterId == 0 || ParameterId == 1)
			{
				ItemsOld = new string[7]
				{
					GlobalProgramData.TX(2920),
					GlobalProgramData.TX(2921),
					GlobalProgramData.TX(2922),
					GlobalProgramData.TX(2923),
					GlobalProgramData.TX(2924),
					GlobalProgramData.TX(2925),
					GlobalProgramData.TX(2926)
				};
			}
			else if (ParameterId == 9)
			{
				ItemsOld = new string[17]
				{
					GlobalProgramData.TX(2399),
					GlobalProgramData.TX(2401),
					GlobalProgramData.TX(2402),
					GlobalProgramData.TX(2403),
					GlobalProgramData.TX(2404),
					GlobalProgramData.TX(2405),
					GlobalProgramData.TX(2406),
					GlobalProgramData.TX(2407),
					GlobalProgramData.TX(2408),
					GlobalProgramData.TX(2420),
					GlobalProgramData.TX(2430),
					GlobalProgramData.TX(2421),
					GlobalProgramData.TX(2431),
					GlobalProgramData.TX(2422),
					GlobalProgramData.TX(2432),
					GlobalProgramData.TX(2440),
					GlobalProgramData.TX(2441)
				};
			}
			else if (ParameterId == 27)
			{
				ItemsOld = new string[16]
				{
					GlobalProgramData.TX(2930),
					GlobalProgramData.TX(2931),
					GlobalProgramData.TX(2932),
					GlobalProgramData.TX(2933),
					GlobalProgramData.TX(2934),
					GlobalProgramData.TX(2935),
					GlobalProgramData.TX(2936),
					GlobalProgramData.TX(2937),
					GlobalProgramData.TX(2938),
					GlobalProgramData.TX(2939),
					GlobalProgramData.TX(2940),
					GlobalProgramData.TX(2941),
					GlobalProgramData.TX(2942),
					GlobalProgramData.TX(2943),
					GlobalProgramData.TX(2944),
					GlobalProgramData.TX(2945)
				};
			}
			else if (ParameterId == 65 || ParameterId == 68 || ParameterId == 110)
			{
				ItemsOld = new string[4]
				{
					GlobalProgramData.TX(2620),
					GlobalProgramData.TX(2621),
					GlobalProgramData.TX(2622),
					GlobalProgramData.TX(2623)
				};
			}
			else if (ParameterId == 70)
			{
				ItemsOld = new string[2]
				{
					GlobalProgramData.TX(3530),
					GlobalProgramData.TX(3531)
				};
			}
			else if (ParameterId == 94)
			{
				ItemsOld = new string[3]
				{
					GlobalProgramData.TX(3540),
					GlobalProgramData.TX(3541),
					GlobalProgramData.TX(3542)
				};
			}
			else if (ParameterId == 95)
			{
				ItemsOld = new string[5]
				{
					GlobalProgramData.TX(3550),
					GlobalProgramData.TX(3551),
					GlobalProgramData.TX(3552),
					GlobalProgramData.TX(3553),
					GlobalProgramData.TX(3554)
				};
			}
			else if (ParameterId == 97)
			{
				ItemsOld = new string[2]
				{
					GlobalProgramData.TX(3840),
					GlobalProgramData.TX(3841)
				};
			}
			else if (ParameterId == 98)
			{
				ItemsOld = new string[3]
				{
					GlobalProgramData.TX(3870),
					GlobalProgramData.TX(3871),
					GlobalProgramData.TX(3872)
				};
			}
			ItemsNew = new string[ItemsOld.Length];
			ItemsOld.CopyTo(ItemsNew, 0);
			comboBox_OldValue.DataSource = ItemsOld;
			comboBox_NewValue.DataSource = ItemsNew;
		}
		else
		{
			checkBox_NewValue.Visible = false;
			label3.Visible = true;
			textBox_OldValue.Visible = true;
			label4.Visible = true;
			textBox_NewValue.Visible = true;
			comboBox_OldValue.Visible = false;
			comboBox_NewValue.Visible = false;
		}
	}

	private void button_Cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void SetLocalization()
	{
		Dictionary<Control, int> dictionary = new Dictionary<Control, int>
		{
			{ radioButton_All, 6056 },
			{ radioButton_Marked, 6057 },
			{ radioButton_SetNewValue, 6058 },
			{ radioButton_ReplaceOldValue, 6059 },
			{ radioButton_Properties, 6060 },
			{ radioButton_Awards, 6061 },
			{ checkBox_m_Award_S, 6062 },
			{ checkBox_m_Award_F, 6063 },
			{ checkBox_m_AwByRatio_S, 6064 },
			{ checkBox_m_AwByRatio_F, 6065 },
			{ checkBox_m_AwByItems_S, 6108 },
			{ checkBox_m_AwByItems_F, 6109 },
			{ checkBox_AwByTaskEventRatio_S, 6110 },
			{ checkBox_AwByTaskEventRatio_F, 6111 },
			{ checkBox_AwByCarrierHp_S, 6126 },
			{ checkBox_AwByCarrierHp_F, 6127 },
			{ checkBox_AwByVar_S, 6146 },
			{ checkBox_AwByVar_F, 6147 },
			{ label1, 6066 },
			{ label2, 6067 },
			{ label3, 6068 },
			{ label4, 6069 },
			{ checkBox_NewValue, 6069 },
			{ button_Replace, 6070 },
			{ button_Cancel, 6002 }
		};
		foreach (KeyValuePair<Control, int> item in dictionary)
		{
			item.Key.Text = GlobalProgramData.TX(item.Value);
		}
		comboBox_ReplaceType.Items.Clear();
		comboBox_ReplaceType.Items.AddRange(new object[5]
		{
			GlobalProgramData.TX(3150),
			GlobalProgramData.TX(3151),
			GlobalProgramData.TX(3152),
			GlobalProgramData.TX(3153),
			GlobalProgramData.TX(3154)
		});
		Text = GlobalProgramData.TX(6055);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.textBox_OldValue = new System.Windows.Forms.TextBox();
		this.button_Replace = new System.Windows.Forms.Button();
		this.radioButton_All = new System.Windows.Forms.RadioButton();
		this.radioButton_Marked = new System.Windows.Forms.RadioButton();
		this.comboBox_ReplaceType = new System.Windows.Forms.ComboBox();
		this.textBox_NewValue = new System.Windows.Forms.TextBox();
		this.comboBox_Parameters = new System.Windows.Forms.ComboBox();
		this.radioButton_SetNewValue = new System.Windows.Forms.RadioButton();
		this.radioButton_ReplaceOldValue = new System.Windows.Forms.RadioButton();
		this.checkBox_NewValue = new System.Windows.Forms.CheckBox();
		this.radioButton_Properties = new System.Windows.Forms.RadioButton();
		this.radioButton_Awards = new System.Windows.Forms.RadioButton();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.comboBox_OldValue = new System.Windows.Forms.ComboBox();
		this.comboBox_NewValue = new System.Windows.Forms.ComboBox();
		this.checkBox_m_Award_S = new System.Windows.Forms.CheckBox();
		this.checkBox_m_Award_F = new System.Windows.Forms.CheckBox();
		this.checkBox_m_AwByRatio_S = new System.Windows.Forms.CheckBox();
		this.checkBox_m_AwByRatio_F = new System.Windows.Forms.CheckBox();
		this.checkBox_m_AwByItems_S = new System.Windows.Forms.CheckBox();
		this.checkBox_m_AwByItems_F = new System.Windows.Forms.CheckBox();
		this.checkBox_AwByTaskEventRatio_S = new System.Windows.Forms.CheckBox();
		this.checkBox_AwByTaskEventRatio_F = new System.Windows.Forms.CheckBox();
		this.checkBox_AwByCarrierHp_S = new System.Windows.Forms.CheckBox();
		this.checkBox_AwByCarrierHp_F = new System.Windows.Forms.CheckBox();
		this.checkBox_AwByVar_S = new System.Windows.Forms.CheckBox();
		this.checkBox_AwByVar_F = new System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this.textBox_OldValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_OldValue.Location = new System.Drawing.Point(112, 272);
		this.textBox_OldValue.Name = "textBox_OldValue";
		this.textBox_OldValue.Size = new System.Drawing.Size(410, 20);
		this.textBox_OldValue.TabIndex = 0;
		this.button_Replace.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Replace.Location = new System.Drawing.Point(11, 324);
		this.button_Replace.Name = "button_Replace";
		this.button_Replace.Size = new System.Drawing.Size(249, 23);
		this.button_Replace.TabIndex = 1;
		this.button_Replace.Text = "Replace";
		this.button_Replace.UseVisualStyleBackColor = true;
		this.button_Replace.Click += new System.EventHandler(button_Replace_Click);
		this.radioButton_All.AutoCheck = false;
		this.radioButton_All.AutoSize = true;
		this.radioButton_All.Location = new System.Drawing.Point(12, 10);
		this.radioButton_All.Name = "radioButton_All";
		this.radioButton_All.Size = new System.Drawing.Size(36, 17);
		this.radioButton_All.TabIndex = 2;
		this.radioButton_All.TabStop = true;
		this.radioButton_All.Text = "All";
		this.radioButton_All.UseVisualStyleBackColor = true;
		this.radioButton_All.Click += new System.EventHandler(radioButton_All_Click);
		this.radioButton_Marked.AutoCheck = false;
		this.radioButton_Marked.AutoSize = true;
		this.radioButton_Marked.Checked = true;
		this.radioButton_Marked.Location = new System.Drawing.Point(274, 10);
		this.radioButton_Marked.Name = "radioButton_Marked";
		this.radioButton_Marked.Size = new System.Drawing.Size(61, 17);
		this.radioButton_Marked.TabIndex = 3;
		this.radioButton_Marked.Text = "Marked";
		this.radioButton_Marked.UseVisualStyleBackColor = true;
		this.radioButton_Marked.Click += new System.EventHandler(radioButton_Marked_Click);
		this.comboBox_ReplaceType.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_ReplaceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_ReplaceType.FormattingEnabled = true;
		this.comboBox_ReplaceType.Items.AddRange(new object[5] { "Set", "Plus", "Minus", "Multiply", "Divide" });
		this.comboBox_ReplaceType.Location = new System.Drawing.Point(112, 246);
		this.comboBox_ReplaceType.Name = "comboBox_ReplaceType";
		this.comboBox_ReplaceType.Size = new System.Drawing.Size(410, 21);
		this.comboBox_ReplaceType.TabIndex = 4;
		this.textBox_NewValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_NewValue.Location = new System.Drawing.Point(112, 297);
		this.textBox_NewValue.Name = "textBox_NewValue";
		this.textBox_NewValue.Size = new System.Drawing.Size(410, 20);
		this.textBox_NewValue.TabIndex = 5;
		this.comboBox_Parameters.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_Parameters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_Parameters.FormattingEnabled = true;
		this.comboBox_Parameters.Location = new System.Drawing.Point(112, 220);
		this.comboBox_Parameters.Name = "comboBox_Parameters";
		this.comboBox_Parameters.Size = new System.Drawing.Size(410, 21);
		this.comboBox_Parameters.TabIndex = 6;
		this.comboBox_Parameters.SelectedIndexChanged += new System.EventHandler(comboBox_Parameters_SelectedIndexChanged);
		this.radioButton_SetNewValue.AutoCheck = false;
		this.radioButton_SetNewValue.AutoSize = true;
		this.radioButton_SetNewValue.Checked = true;
		this.radioButton_SetNewValue.Location = new System.Drawing.Point(12, 33);
		this.radioButton_SetNewValue.Name = "radioButton_SetNewValue";
		this.radioButton_SetNewValue.Size = new System.Drawing.Size(96, 17);
		this.radioButton_SetNewValue.TabIndex = 7;
		this.radioButton_SetNewValue.Text = "Set New Value";
		this.radioButton_SetNewValue.UseVisualStyleBackColor = true;
		this.radioButton_SetNewValue.Click += new System.EventHandler(radioButton_SetNewValue_Click);
		this.radioButton_ReplaceOldValue.AutoCheck = false;
		this.radioButton_ReplaceOldValue.AutoSize = true;
		this.radioButton_ReplaceOldValue.Location = new System.Drawing.Point(274, 33);
		this.radioButton_ReplaceOldValue.Name = "radioButton_ReplaceOldValue";
		this.radioButton_ReplaceOldValue.Size = new System.Drawing.Size(114, 17);
		this.radioButton_ReplaceOldValue.TabIndex = 8;
		this.radioButton_ReplaceOldValue.Text = "Replace Old Value";
		this.radioButton_ReplaceOldValue.UseVisualStyleBackColor = true;
		this.radioButton_ReplaceOldValue.Click += new System.EventHandler(radioButton_ReplaceOldValue_Click);
		this.checkBox_NewValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.checkBox_NewValue.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.checkBox_NewValue.Location = new System.Drawing.Point(7, 275);
		this.checkBox_NewValue.Name = "checkBox_NewValue";
		this.checkBox_NewValue.Size = new System.Drawing.Size(119, 17);
		this.checkBox_NewValue.TabIndex = 9;
		this.checkBox_NewValue.Text = "checkBox1";
		this.checkBox_NewValue.UseVisualStyleBackColor = true;
		this.radioButton_Properties.AutoCheck = false;
		this.radioButton_Properties.AutoSize = true;
		this.radioButton_Properties.Checked = true;
		this.radioButton_Properties.Location = new System.Drawing.Point(12, 56);
		this.radioButton_Properties.Name = "radioButton_Properties";
		this.radioButton_Properties.Size = new System.Drawing.Size(72, 17);
		this.radioButton_Properties.TabIndex = 10;
		this.radioButton_Properties.TabStop = true;
		this.radioButton_Properties.Text = "Properties";
		this.radioButton_Properties.UseVisualStyleBackColor = true;
		this.radioButton_Properties.Click += new System.EventHandler(radioButton_Properties_Click);
		this.radioButton_Awards.AutoCheck = false;
		this.radioButton_Awards.AutoSize = true;
		this.radioButton_Awards.Location = new System.Drawing.Point(274, 56);
		this.radioButton_Awards.Name = "radioButton_Awards";
		this.radioButton_Awards.Size = new System.Drawing.Size(60, 17);
		this.radioButton_Awards.TabIndex = 11;
		this.radioButton_Awards.TabStop = true;
		this.radioButton_Awards.Text = "Awards";
		this.radioButton_Awards.UseVisualStyleBackColor = true;
		this.radioButton_Awards.Click += new System.EventHandler(radioButton_Awards_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button_Cancel.Location = new System.Drawing.Point(274, 324);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(249, 23);
		this.button_Cancel.TabIndex = 16;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(9, 224);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(58, 13);
		this.label1.TabIndex = 17;
		this.label1.Text = "Parameter:";
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(9, 250);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(34, 13);
		this.label2.TabIndex = 18;
		this.label2.Text = "Type:";
		this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(9, 276);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(56, 13);
		this.label3.TabIndex = 19;
		this.label3.Text = "Old Value:";
		this.label4.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(9, 301);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(62, 13);
		this.label4.TabIndex = 20;
		this.label4.Text = "New Value:";
		this.comboBox_OldValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_OldValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_OldValue.FormattingEnabled = true;
		this.comboBox_OldValue.Location = new System.Drawing.Point(112, 272);
		this.comboBox_OldValue.Name = "comboBox_OldValue";
		this.comboBox_OldValue.Size = new System.Drawing.Size(410, 21);
		this.comboBox_OldValue.TabIndex = 21;
		this.comboBox_NewValue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_NewValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_NewValue.FormattingEnabled = true;
		this.comboBox_NewValue.Location = new System.Drawing.Point(112, 297);
		this.comboBox_NewValue.Name = "comboBox_NewValue";
		this.comboBox_NewValue.Size = new System.Drawing.Size(410, 21);
		this.comboBox_NewValue.TabIndex = 22;
		this.checkBox_m_Award_S.AutoSize = true;
		this.checkBox_m_Award_S.Checked = true;
		this.checkBox_m_Award_S.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkBox_m_Award_S.Location = new System.Drawing.Point(12, 79);
		this.checkBox_m_Award_S.Name = "checkBox_m_Award_S";
		this.checkBox_m_Award_S.Size = new System.Drawing.Size(83, 17);
		this.checkBox_m_Award_S.TabIndex = 23;
		this.checkBox_m_Award_S.Text = "m_Award_S";
		this.checkBox_m_Award_S.UseVisualStyleBackColor = true;
		this.checkBox_m_Award_F.AutoSize = true;
		this.checkBox_m_Award_F.Location = new System.Drawing.Point(274, 79);
		this.checkBox_m_Award_F.Name = "checkBox_m_Award_F";
		this.checkBox_m_Award_F.Size = new System.Drawing.Size(82, 17);
		this.checkBox_m_Award_F.TabIndex = 24;
		this.checkBox_m_Award_F.Text = "m_Award_F";
		this.checkBox_m_Award_F.UseVisualStyleBackColor = true;
		this.checkBox_m_AwByRatio_S.AutoSize = true;
		this.checkBox_m_AwByRatio_S.Location = new System.Drawing.Point(12, 102);
		this.checkBox_m_AwByRatio_S.Name = "checkBox_m_AwByRatio_S";
		this.checkBox_m_AwByRatio_S.Size = new System.Drawing.Size(105, 17);
		this.checkBox_m_AwByRatio_S.TabIndex = 25;
		this.checkBox_m_AwByRatio_S.Text = "m_AwByRatio_S";
		this.checkBox_m_AwByRatio_S.UseVisualStyleBackColor = true;
		this.checkBox_m_AwByRatio_F.AutoSize = true;
		this.checkBox_m_AwByRatio_F.Location = new System.Drawing.Point(274, 102);
		this.checkBox_m_AwByRatio_F.Name = "checkBox_m_AwByRatio_F";
		this.checkBox_m_AwByRatio_F.Size = new System.Drawing.Size(104, 17);
		this.checkBox_m_AwByRatio_F.TabIndex = 26;
		this.checkBox_m_AwByRatio_F.Text = "m_AwByRatio_F";
		this.checkBox_m_AwByRatio_F.UseVisualStyleBackColor = true;
		this.checkBox_m_AwByItems_S.AutoSize = true;
		this.checkBox_m_AwByItems_S.Location = new System.Drawing.Point(12, 125);
		this.checkBox_m_AwByItems_S.Name = "checkBox_m_AwByItems_S";
		this.checkBox_m_AwByItems_S.Size = new System.Drawing.Size(105, 17);
		this.checkBox_m_AwByItems_S.TabIndex = 27;
		this.checkBox_m_AwByItems_S.Text = "m_AwByItems_S";
		this.checkBox_m_AwByItems_S.UseVisualStyleBackColor = true;
		this.checkBox_m_AwByItems_F.AutoSize = true;
		this.checkBox_m_AwByItems_F.Location = new System.Drawing.Point(274, 125);
		this.checkBox_m_AwByItems_F.Name = "checkBox_m_AwByItems_F";
		this.checkBox_m_AwByItems_F.Size = new System.Drawing.Size(104, 17);
		this.checkBox_m_AwByItems_F.TabIndex = 28;
		this.checkBox_m_AwByItems_F.Text = "m_AwByItems_F";
		this.checkBox_m_AwByItems_F.UseVisualStyleBackColor = true;
		this.checkBox_AwByTaskEventRatio_S.AutoSize = true;
		this.checkBox_AwByTaskEventRatio_S.Location = new System.Drawing.Point(12, 148);
		this.checkBox_AwByTaskEventRatio_S.Name = "checkBox_AwByTaskEventRatio_S";
		this.checkBox_AwByTaskEventRatio_S.Size = new System.Drawing.Size(143, 17);
		this.checkBox_AwByTaskEventRatio_S.TabIndex = 29;
		this.checkBox_AwByTaskEventRatio_S.Text = "AwByTaskEventRatio_S";
		this.checkBox_AwByTaskEventRatio_S.UseVisualStyleBackColor = true;
		this.checkBox_AwByTaskEventRatio_F.AutoSize = true;
		this.checkBox_AwByTaskEventRatio_F.Location = new System.Drawing.Point(274, 148);
		this.checkBox_AwByTaskEventRatio_F.Name = "checkBox_AwByTaskEventRatio_F";
		this.checkBox_AwByTaskEventRatio_F.Size = new System.Drawing.Size(142, 17);
		this.checkBox_AwByTaskEventRatio_F.TabIndex = 30;
		this.checkBox_AwByTaskEventRatio_F.Text = "AwByTaskEventRatio_F";
		this.checkBox_AwByTaskEventRatio_F.UseVisualStyleBackColor = true;
		this.checkBox_AwByCarrierHp_S.AutoSize = true;
		this.checkBox_AwByCarrierHp_S.Location = new System.Drawing.Point(12, 171);
		this.checkBox_AwByCarrierHp_S.Name = "checkBox_AwByCarrierHp_S";
		this.checkBox_AwByCarrierHp_S.Size = new System.Drawing.Size(119, 17);
		this.checkBox_AwByCarrierHp_S.TabIndex = 31;
		this.checkBox_AwByCarrierHp_S.Text = "Aw By Carrier Hp_S";
		this.checkBox_AwByCarrierHp_S.UseVisualStyleBackColor = true;
		this.checkBox_AwByCarrierHp_F.AutoSize = true;
		this.checkBox_AwByCarrierHp_F.Location = new System.Drawing.Point(274, 171);
		this.checkBox_AwByCarrierHp_F.Name = "checkBox_AwByCarrierHp_F";
		this.checkBox_AwByCarrierHp_F.Size = new System.Drawing.Size(118, 17);
		this.checkBox_AwByCarrierHp_F.TabIndex = 32;
		this.checkBox_AwByCarrierHp_F.Text = "Aw By Carrier Hp_F";
		this.checkBox_AwByCarrierHp_F.UseVisualStyleBackColor = true;
		this.checkBox_AwByVar_S.AutoSize = true;
		this.checkBox_AwByVar_S.Location = new System.Drawing.Point(12, 194);
		this.checkBox_AwByVar_S.Name = "checkBox_AwByVar_S";
		this.checkBox_AwByVar_S.Size = new System.Drawing.Size(88, 17);
		this.checkBox_AwByVar_S.TabIndex = 33;
		this.checkBox_AwByVar_S.Text = "Aw By Var_S";
		this.checkBox_AwByVar_S.UseVisualStyleBackColor = true;
		this.checkBox_AwByVar_F.AutoSize = true;
		this.checkBox_AwByVar_F.Location = new System.Drawing.Point(274, 194);
		this.checkBox_AwByVar_F.Name = "checkBox_AwByVar_F";
		this.checkBox_AwByVar_F.Size = new System.Drawing.Size(87, 17);
		this.checkBox_AwByVar_F.TabIndex = 34;
		this.checkBox_AwByVar_F.Text = "Aw By Var_F";
		this.checkBox_AwByVar_F.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(534, 358);
		base.Controls.Add(this.checkBox_AwByVar_F);
		base.Controls.Add(this.checkBox_AwByVar_S);
		base.Controls.Add(this.checkBox_AwByCarrierHp_F);
		base.Controls.Add(this.checkBox_AwByCarrierHp_S);
		base.Controls.Add(this.checkBox_AwByTaskEventRatio_F);
		base.Controls.Add(this.checkBox_AwByTaskEventRatio_S);
		base.Controls.Add(this.checkBox_m_AwByItems_F);
		base.Controls.Add(this.checkBox_m_AwByItems_S);
		base.Controls.Add(this.checkBox_m_AwByRatio_F);
		base.Controls.Add(this.checkBox_m_AwByRatio_S);
		base.Controls.Add(this.checkBox_m_Award_F);
		base.Controls.Add(this.checkBox_m_Award_S);
		base.Controls.Add(this.comboBox_NewValue);
		base.Controls.Add(this.comboBox_OldValue);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.radioButton_Awards);
		base.Controls.Add(this.radioButton_Properties);
		base.Controls.Add(this.checkBox_NewValue);
		base.Controls.Add(this.radioButton_ReplaceOldValue);
		base.Controls.Add(this.radioButton_SetNewValue);
		base.Controls.Add(this.comboBox_Parameters);
		base.Controls.Add(this.textBox_NewValue);
		base.Controls.Add(this.comboBox_ReplaceType);
		base.Controls.Add(this.radioButton_Marked);
		base.Controls.Add(this.radioButton_All);
		base.Controls.Add(this.button_Replace);
		base.Controls.Add(this.textBox_OldValue);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(550, 397);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(550, 397);
		base.Name = "ReplaceWindow";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "ReplaceWindow";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
