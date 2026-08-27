using System;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public static class Conditions
{
	public static int[] Non_central()
	{
		return new int[17]
		{
			0, 1, 2, 3, 4, 8, 16, 17, 18, 19,
			20, 21, 22, 23, 24, 25, 26
		};
	}

	public static object[] Read(byte[] data, int type)
	{
		byte[] array = new byte[4];
		byte[] array2 = new byte[4];
		switch (type)
		{
		case 1:
		case 3:
			Array.Copy(data, array, 4);
			return new object[1] { BitConverter.ToSingle(array, 0) };
		case 0:
		case 16:
		case 17:
		case 19:
		case 20:
		case 21:
		case 23:
		case 25:
			Array.Copy(data, array, 4);
			return new object[1] { BitConverter.ToInt32(array, 0) };
		case 18:
		case 24:
			Array.Copy(data, array, 4);
			Array.Copy(data, 4, array2, 0, 4);
			return new object[2]
			{
				BitConverter.ToInt32(array, 0),
				BitConverter.ToInt32(array2, 0)
			};
		default:
			return new object[0];
		}
	}

	public static byte[] Write(object[] param, int type)
	{
		param[0] = ((param[0] == null) ? null : param[0].ToString().Replace('.', ','));
		switch (type)
		{
		case 1:
		case 3:
			return BitConverter.GetBytes(Convert.ToSingle(param[0]));
		case 0:
		case 16:
		case 17:
		case 19:
		case 20:
		case 21:
		case 23:
		case 25:
			return BitConverter.GetBytes(Convert.ToInt32(param[0]));
		case 18:
		case 24:
		{
			byte[] array = new byte[8];
			Array.Copy(BitConverter.GetBytes(Convert.ToInt32(param[0])), array, 4);
			Array.Copy(BitConverter.GetBytes(Convert.ToInt32(param[1])), 4, array, 0, 4);
			return array;
		}
		default:
			return new byte[0];
		}
	}

	public static byte[] CreateEmptyCondition(int type)
	{
		switch (type)
		{
		case 1:
		case 3:
			return BitConverter.GetBytes(0);
		case 0:
		case 16:
		case 17:
		case 19:
		case 20:
		case 21:
		case 23:
		case 25:
			return BitConverter.GetBytes(0);
		case 18:
		case 24:
		{
			byte[] array = new byte[8];
			Array.Copy(BitConverter.GetBytes(0), array, 4);
			Array.Copy(BitConverter.GetBytes(0), 4, array, 0, 4);
			return array;
		}
		default:
			return new byte[0];
		}
	}

	public static int GetTypeByID(int type)
	{
		switch (type)
		{
		case 6:
		case 7:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
			return 1;
		case 5:
			return 2;
		default:
			return 3;
		}
	}

	public static void SetSubnoteByID(ref CTriggerDataCondition ctdc)
	{
		switch (ctdc.OperID)
		{
		case 6:
		case 7:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
			ctdc.SubNodeL = 2;
			ctdc.SubNodeR = 4;
			break;
		case 5:
			ctdc.SubNodeL = 4;
			ctdc.SubNodeR = 0;
			break;
		default:
			ctdc.SubNodeL = 0;
			ctdc.SubNodeR = 0;
			break;
		}
	}

	public static (string[] Fields, string Name) GetInfo(int Type)
	{
		switch (Type)
		{
		case 0:
			return (Fields: new string[1] { "ID" }, Name: "time_come");
		case 1:
			return (Fields: new string[1] { "Percent" }, Name: "hp_less");
		case 2:
			return (Fields: new string[0], Name: "start_combat");
		case 3:
			return (Fields: new string[1] { "Probability" }, Name: "random");
		case 4:
			return (Fields: new string[0], Name: "kill_target");
		case 5:
			return (Fields: new string[0], Name: "not");
		case 6:
			return (Fields: new string[0], Name: "or");
		case 7:
			return (Fields: new string[0], Name: "and");
		case 8:
			return (Fields: new string[0], Name: "on_death");
		case 9:
			return (Fields: new string[0], Name: "plus");
		case 10:
			return (Fields: new string[0], Name: "minus");
		case 11:
			return (Fields: new string[0], Name: "multiply");
		case 12:
			return (Fields: new string[0], Name: "divide");
		case 13:
			return (Fields: new string[0], Name: "compare_greater");
		case 14:
			return (Fields: new string[0], Name: "compare_less");
		case 15:
			return (Fields: new string[0], Name: "compare_equal");
		case 16:
			return (Fields: new string[1] { "ID" }, Name: "common_data");
		case 17:
			return (Fields: new string[1] { "Value" }, Name: "constant");
		case 18:
			return (Fields: new string[2] { "min_damage", "max_damage" }, Name: "on_damage");
		case 19:
			return (Fields: new string[1] { "PathID" }, Name: "path_end");
		case 20:
			return (Fields: new string[1] { "ID" }, Name: "at_history_stage");
		case 21:
			return (Fields: new string[1] { "Value" }, Name: "history_value");
		case 22:
			return (Fields: new string[0], Name: "end_combat");
		case 23:
			return (Fields: new string[1] { "ID" }, Name: "local_value");
		case 24:
			return (Fields: new string[2] { "PathID", "PathIDType" }, Name: "path_end_2");
		case 25:
			return (Fields: new string[1] { "ID" }, Name: "spec_filter");
		case 26:
			return (Fields: new string[0], Name: "room_index");
		default:
			MessageBox.Show("Unknown condition type: " + Type);
			return (Fields: new string[0], Name: "Unk");
		}
	}
}
