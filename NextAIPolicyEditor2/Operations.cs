using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public static class Operations
{
	public static Dictionary<string, string> Channels = new Dictionary<string, string>();

	public static string[] Targets = new string[15]
	{
		"aggro_first", "aggro_second", "aggro_second_rand", "most_hp", "most_mp", "least_hp", "class_combo", "self", "monster_killer", "monster_birthplace_faction",
		"hate_random_one", "hate_nearest", "hate_farthest", "hate_first_redirected", "num"
	};

	public static Dictionary<string, Dictionary<string, int>> Enums = new Dictionary<string, Dictionary<string, int>>();

	public static void Init()
	{
		Channels.Add("", "Normal");
		Channels.Add("$A", "$A");
		Channels.Add("$B", "$B");
		Channels.Add("$F", "$F");
		Channels.Add("$I", "$I");
		Channels.Add("$S", "$S");
		Channels.Add("$N", "$N");
		Channels.Add("$X", "$X");
		Channels.Add("$T", "$T");
		Enums.Add("DispearCondition", new Dictionary<string, int>
		{
			{ "Never", 0 },
			{ "FollowSummoner", 1 },
			{ "FollowSummonTarget", 2 },
			{ "FollowSummonerOrSummonTarget", 3 },
			{ "Num", 4 }
		});
		Enums.Add("PatrolType", new Dictionary<string, int>
		{
			{ "StopAtEnd", 0 },
			{ "Return", 1 },
			{ "Loop", 2 },
			{ "Num", 3 }
		});
		Enums.Add("SpeedType", new Dictionary<string, int>
		{
			{ "Begin", 1 },
			{ "Slow", 1 },
			{ "Fast", 2 },
			{ "End", 2 }
		});
		Enums.Add("VarType", new Dictionary<string, int>
		{
			{ "GlobalVarID", 0 },
			{ "LocalVarID", 1 },
			{ "Const", 2 },
			{ "Random", 3 },
			{ "Num", 4 }
		});
		Enums.Add("OperatorType", new Dictionary<string, int>
		{
			{ "Add", 0 },
			{ "Sub", 1 },
			{ "Mul", 2 },
			{ "Div", 3 },
			{ "Mod", 4 },
			{ "Num", 5 }
		});
		Enums.Add("PointType", new Dictionary<string, int>
		{
			{ "MineCar", 0 },
			{ "MineBase", 1 },
			{ "MineCarArrived", 2 }
		});
		Enums.Add("AppendDataMask", new Dictionary<string, int>
		{
			{ "Name", 1 },
			{ "LocalVar0", 2 },
			{ "LocalVar1", 4 },
			{ "LocalVar2", 8 }
		});
	}

	public static object[] Read(BinaryReader br, int Type, int Version)
	{
		switch (Type)
		{
		case 0:
			return new object[1] { br.ReadInt32() };
		case 1:
			return new object[2]
			{
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 2:
		{
			int count = br.ReadInt32();
			string text = Encoding.Unicode.GetString(br.ReadBytes(count));
			string text2 = "";
			if (text.StartsWith("$"))
			{
				text2 = text.Substring(0, 2);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text = text.Substring(2);
			}
			if (Version > 16)
			{
				return new object[3]
				{
					text2,
					text,
					br.ReadInt32()
				};
			}
			return new object[2] { text2, text };
		}
		case 3:
			return new object[0];
		case 4:
			return new object[1] { br.ReadInt32() };
		case 5:
			return new object[1] { br.ReadInt32() };
		case 6:
			return new object[1] { br.ReadInt32() };
		case 7:
			return new object[3]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 8:
			return new object[1] { br.ReadInt32() };
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
			return new object[0];
		case 14:
			return new object[2]
			{
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 15:
			return new object[3]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 16:
			return new object[2]
			{
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 17:
			return new object[6]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 18:
			return new object[4]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 19:
			return new object[4]
			{
				new AIFile().GBKBytesToString(br.ReadBytes(128)),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 20:
			return new object[2]
			{
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 21:
			return new object[3]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 22:
			return new object[1] { br.ReadInt32() };
		case 23:
			return new object[7]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 24:
			return new object[9]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 25:
			return new object[5]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 26:
			return new object[4]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 27:
			return new object[3]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 28:
			return new object[2]
			{
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 29:
			return new object[7]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 30:
			return new object[9]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 31:
			return new object[7]
			{
				br.ReadInt32(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle()
			};
		case 32:
			return new object[4]
			{
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32(),
				br.ReadInt32()
			};
		case 33:
			return new object[6]
			{
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle(),
				br.ReadSingle()
			};
		default:
			MessageBox.Show("Unknown operation type: " + Type);
			return new object[0];
		}
	}

	public static void Write(BinaryWriter bw, int Type, int Version, object[] data)
	{
		switch (Type)
		{
		case 0:
			bw.Write(Convert.ToInt32(data[0]));
			break;
		case 1:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			break;
		case 2:
		{
			byte[] bytes = Encoding.Unicode.GetBytes(data[0].ToString() + data[1].ToString());
			bw.Write(bytes.Length);
			bw.Write(bytes);
			if (Version > 16)
			{
				bw.Write(Convert.ToInt32(data[2]));
			}
			break;
		}
		case 3:
			break;
		case 4:
			bw.Write(Convert.ToInt32(data[0]));
			break;
		case 5:
			bw.Write(Convert.ToInt32(data[0]));
			break;
		case 6:
			bw.Write(Convert.ToInt32(data[0]));
			break;
		case 7:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			break;
		case 8:
			bw.Write(Convert.ToInt32(data[0]));
			break;
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
			break;
		case 14:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			break;
		case 15:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			break;
		case 16:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			break;
		case 17:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			bw.Write(Convert.ToInt32(data[4]));
			bw.Write(Convert.ToInt32(data[5]));
			break;
		case 18:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			break;
		case 19:
			bw.Write(new AIFile().GBKStringToBytes(data[0].ToString()));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			break;
		case 20:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			break;
		case 21:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			break;
		case 22:
			bw.Write(Convert.ToInt32(data[0]));
			break;
		case 23:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			bw.Write(Convert.ToInt32(data[4]));
			bw.Write(Convert.ToInt32(data[5]));
			bw.Write(Convert.ToInt32(data[6]));
			break;
		case 24:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			bw.Write(Convert.ToInt32(data[4]));
			bw.Write(Convert.ToInt32(data[5]));
			bw.Write(Convert.ToInt32(data[6]));
			bw.Write(Convert.ToInt32(data[7]));
			bw.Write(Convert.ToInt32(data[8]));
			break;
		case 25:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			bw.Write(Convert.ToInt32(data[4]));
			break;
		case 26:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			break;
		case 27:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			break;
		case 28:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			break;
		case 29:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			bw.Write(Convert.ToInt32(data[4]));
			bw.Write(Convert.ToInt32(data[5]));
			bw.Write(Convert.ToInt32(data[6]));
			break;
		case 30:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			bw.Write(Convert.ToInt32(data[4]));
			bw.Write(Convert.ToInt32(data[5]));
			bw.Write(Convert.ToInt32(data[6]));
			bw.Write(Convert.ToInt32(data[7]));
			bw.Write(Convert.ToInt32(data[8]));
			break;
		case 31:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToSingle(data[1]));
			bw.Write(Convert.ToDouble(data[2]));
			bw.Write(Convert.ToSingle(data[3]));
			bw.Write(Convert.ToDouble(data[4]));
			break;
		case 32:
			bw.Write(Convert.ToInt32(data[0]));
			bw.Write(Convert.ToInt32(data[1]));
			bw.Write(Convert.ToInt32(data[2]));
			bw.Write(Convert.ToInt32(data[3]));
			break;
		case 33:
			bw.Write(Convert.ToSingle(data[0]));
			bw.Write(Convert.ToDouble(data[1]));
			bw.Write(Convert.ToSingle(data[2]));
			bw.Write(Convert.ToDouble(data[3]));
			break;
		default:
			MessageBox.Show("Unknown operation type: " + Type);
			break;
		}
	}

	public static object[] GetEmptyOperation(int Type, int Version)
	{
		switch (Type)
		{
		case 0:
			return new object[1] { 0 };
		case 1:
			return new object[2] { 0, 0 };
		case 2:
			if (Version > 16)
			{
				return new object[3] { "", "message", 0 };
			}
			return new object[2] { "", "message" };
		case 3:
			return new object[0];
		case 4:
			return new object[1] { 0 };
		case 5:
			return new object[1] { 0 };
		case 6:
			return new object[1] { 0 };
		case 7:
			return new object[3] { 0, 0, 0 };
		case 8:
			return new object[1] { 0 };
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
			return new object[0];
		case 14:
			return new object[2] { 0, 0 };
		case 15:
			return new object[3] { 0, 0, 0 };
		case 16:
			return new object[2] { 0, 0 };
		case 17:
			return new object[6] { 0, 0, 0, 0, 0, 0 };
		case 18:
			return new object[4] { 0, 0, 0, 0 };
		case 19:
			return new object[4] { "", 0, 0, 0 };
		case 20:
			return new object[2] { 0, 0 };
		case 21:
			return new object[3] { 0, 0, 0 };
		case 22:
			return new object[1] { 0 };
		case 23:
			return new object[7] { 0, 0, 0, 0, 0, 0, 0 };
		case 24:
			return new object[9] { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
		case 25:
			return new object[5] { 0, 0, 0, 0, 0 };
		case 26:
			return new object[4] { 0, 0, 0, 0 };
		case 27:
			return new object[3] { 0, 0, 0 };
		case 28:
			return new object[2] { 0, 0 };
		case 29:
			return new object[7] { 0, 0, 0, 0, 0, 0, 0 };
		case 30:
			return new object[9] { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
		case 31:
			return new object[5] { 0, 0, 0, 0, 0 };
		case 32:
			return new object[4] { 0, 0, 0, 0 };
		case 33:
			return new object[4] { 0, 0, 0, 0 };
		default:
			MessageBox.Show("Unknown operation type: " + Type);
			return new object[0];
		}
	}

	public static (string[] Fields, string Name) GetInfo(int Type, int Version)
	{
		switch (Type)
		{
		case 0:
			return (Fields: new string[1] { "Type" }, Name: "attack_type");
		case 1:
			return (Fields: new string[2] { "Skill", "Level" }, Name: "use_skill");
		case 2:
			if (Version > 16)
			{
				return (Fields: new string[3] { "channel", "msg", "AppendDataMask" }, Name: "talk");
			}
			return (Fields: new string[2] { "channel", "msg" }, Name: "talk");
		case 3:
			return (Fields: new string[0], Name: "reset_hate_list");
		case 4:
			return (Fields: new string[1] { "ID" }, Name: "run_trigger");
		case 5:
			return (Fields: new string[1] { "ID" }, Name: "stop_trigger");
		case 6:
			return (Fields: new string[1] { "ID" }, Name: "active_trigger");
		case 7:
			return (Fields: new string[3] { "ID", "Period", "Counter" }, Name: "create_timer");
		case 8:
			return (Fields: new string[1] { "ID" }, Name: "kill_timer");
		case 9:
			return (Fields: new string[0], Name: "flee");
		case 10:
			return (Fields: new string[0], Name: "set_hate_tfirst");
		case 11:
			return (Fields: new string[0], Name: "set_hate_tlast");
		case 12:
			return (Fields: new string[0], Name: "set_hate_fifty_percent");
		case 13:
			return (Fields: new string[0], Name: "skip_operation");
		case 14:
			return (Fields: new string[2] { "ID", "ctrl_id" }, Name: "active_controller");
		case 15:
			return (Fields: new string[3] { "ID", "Value", "IsValue" }, Name: "set_global");
		case 16:
			return (Fields: new string[2] { "ID", "Value" }, Name: "revise_global");
		case 17:
			return (Fields: new string[6] { "MonsterID", "Range", "Life", "DispearCondition", "PathID", "MonsterNum" }, Name: "summon_monster");
		case 18:
			return (Fields: new string[4] { "WorldID", "PathID", "PatrolType", "SpeedType" }, Name: "walk_along");
		case 19:
			return (Fields: new string[4] { "ActionName", "LoopCount", "Interval", "PlayTime" }, Name: "play_action");
		case 20:
			return (Fields: new string[2] { "ID", "Value" }, Name: "revise_history");
		case 21:
			return (Fields: new string[3] { "ID", "Value", "IsHistoryValue" }, Name: "set_history");
		case 22:
			return (Fields: new string[1] { "PointType" }, Name: "deliver_faction_pvp_points");
		case 23:
			return (Fields: new string[7] { "Dst", "VarType", "Src1", "VarType", "OperatorType", "Src2", "VarType" }, Name: "calc_var");
		case 24:
			return (Fields: new string[9] { "DispearCondition", "MonsterID", "MonsterIDType", "Range", "Life", "PathID", "PathIDType", "MonsterNum", "MonsterNumType" }, Name: "summon_monster_2");
		case 25:
			return (Fields: new string[5] { "WorldID", "PathID", "PathIDType", "PatrolType", "SpeedType" }, Name: "walk_along_2");
		case 26:
			return (Fields: new string[4] { "Skill", "SkillType", "Level", "LevelType" }, Name: "use_skill_2");
		case 27:
			return (Fields: new string[3] { "ID", "IDType", "Stop" }, Name: "active_controller_2");
		case 28:
			return (Fields: new string[2] { "ID", "IDType" }, Name: "deliver_task");
		case 29:
			return (Fields: new string[7] { "LifeType", "MineID", "MineIDType", "Range", "Life", "MineNum", "MineNumType" }, Name: "summon_mine");
		case 30:
			return (Fields: new string[9] { "LifeType", "NPCID", "NPCIDType", "Range", "Life", "PathID", "PathIDType", "NPCNum", "NPCNumType" }, Name: "summon_npc");
		case 31:
			return (Fields: new string[7] { "ID", "min_x", "min_y", "min_z", "max_x", "max_y", "max_z" }, Name: "deliver_random_task_in_region");
		case 32:
			return (Fields: new string[4] { "ID", "IDType", "Range", "PlayerNum" }, Name: "deliver_task_in_hate_list");
		case 33:
			return (Fields: new string[6] { "min_x", "min_y", "min_z", "max_x", "max_y", "max_z" }, Name: "clear_tower_task_in_region");
		default:
			MessageBox.Show("Unknown operation type: " + Type);
			return (Fields: new string[0], Name: "Unk");
		}
	}
}
