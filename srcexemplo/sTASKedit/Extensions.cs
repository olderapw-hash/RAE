using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using package;
using tasks;

namespace sTASKedit;

internal class Extensions
{
	private static readonly object lockObject = new object();

	[DllImport("Kernel32.dll")]
	private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesRead);

	public static string GetRealmLevelName(int value)
	{
		string result = "";
		if (value == 0 || value > 100)
		{
			result = GlobalProgramData.TX(402);
		}
		else if (value > 0 && value < 11)
		{
			result = GlobalProgramData.TX(3170) + value;
		}
		else if (value > 10 && value < 21)
		{
			result = GlobalProgramData.TX(3171) + (value - 10);
		}
		else if (value > 20 && value < 31)
		{
			result = GlobalProgramData.TX(3172) + (value - 20);
		}
		else if (value > 30 && value < 41)
		{
			result = GlobalProgramData.TX(3173) + (value - 30);
		}
		else if (value > 40 && value < 51)
		{
			result = GlobalProgramData.TX(3174) + (value - 40);
		}
		else if (value > 50 && value < 61)
		{
			result = GlobalProgramData.TX(3175) + (value - 50);
		}
		else if (value > 60 && value < 71)
		{
			result = GlobalProgramData.TX(3176) + (value - 60);
		}
		else if (value > 70 && value < 81)
		{
			result = GlobalProgramData.TX(3177) + (value - 70);
		}
		else if (value > 80 && value < 91)
		{
			result = GlobalProgramData.TX(3178) + (value - 80);
		}
		else if (value > 90 && value < 101)
		{
			result = GlobalProgramData.TX(3179) + (value - 90);
		}
		return result;
	}

	public static string GetOccupationsName(ATaskTemplFixedData FixedData)
	{
		string text = "";
		for (int i = 0; i < FixedData.m_Occupations.Length && i < FixedData.m_ulOccupations; i++)
		{
			if (text != "")
			{
				text += ", ";
			}
			text += GlobalProgramData.TX(1120 + FixedData.m_Occupations[i]);
		}
		return text;
	}

	public static string DecodingCharacterComboId(string character_combo_id)
	{
		string text = "";
		if ((character_combo_id != "0" && character_combo_id != "255" && GlobalProgramData.eLC.Version < 52) || (character_combo_id != "0" && character_combo_id != "4095" && GlobalProgramData.eLC.Version < 227) || (character_combo_id != "0" && character_combo_id != "16383" && GlobalProgramData.eLC.Version < 340) || (character_combo_id != "0" && character_combo_id != "32767" && GlobalProgramData.eLC.Version < 501) || (character_combo_id != "0" && character_combo_id != "65535"))
		{
			text += GlobalProgramData.TX(7017);
			int result;
			bool flag = int.TryParse(character_combo_id, out result);
			List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 15) ? (text + $" UNKNOWN CHARACTER COMBO ID(Case {list[i]})") : (text + " " + GlobalProgramData.TX(1120 + list[i])));
			}
			text += "\n";
		}
		return text;
	}

	public static string DecodingProcType(string proc_type)
	{
		string text = "";
		int result;
		bool flag = int.TryParse(proc_type, out result);
		List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] < 25)
			{
				if (list[i] != 6 && list[i] != 13 && list[i] != 15)
				{
					text += GlobalProgramData.TX(4000 + list[i]);
				}
			}
			else
			{
				text += $"UNKNOWN PROC TYPE(Case {list[i]})\n";
			}
		}
		return text;
	}

	public static string DecodingOccupation(string occupations)
	{
		string text = "";
		if (occupations != "0")
		{
			int result;
			bool flag = int.TryParse(occupations, out result);
			List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 16) ? (text + $"UNKNOWN OCCUPATION(Case {list[i]})\n") : (text + GlobalProgramData.TX(1120 + list[i]) + "\n"));
			}
		}
		return text;
	}

	public static string DecodingForce(string forces)
	{
		string text = "";
		if (forces != "0")
		{
			int result;
			bool flag = int.TryParse(forces, out result);
			List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 3) ? (text + $"UNKNOWN FORCE(Case {list[i]})\n") : (text + GlobalProgramData.TX(2501 + list[i]) + "\n"));
			}
		}
		return text;
	}

	public static string DecodingFoodMask(string food_mask)
	{
		string text = "";
		if (food_mask != "0")
		{
			text += GlobalProgramData.TX(7050);
			int result;
			bool flag = int.TryParse(food_mask, out result);
			List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 5) ? (text + $" UNKNOWN FOOD MASK(Case {list[i]})") : (text + " " + GlobalProgramData.TX(3050 + list[i])));
			}
			text += "\n";
		}
		return text;
	}

	public static string DecodingEquipMask(string equip_mask)
	{
		string text = "";
		if (equip_mask != "0")
		{
			int result;
			bool flag = int.TryParse(equip_mask, out result);
			List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 28) ? (text + $"UNKNOWN EQUIP MASK(Case {list[i]}) ") : (text + GlobalProgramData.TX(3700 + list[i])));
			}
		}
		return text + "\n";
	}

	public static string DecodingKidMask(string kid_mask)
	{
		string text = "";
		if (kid_mask != "0")
		{
			text += GlobalProgramData.TX(7157);
			int result;
			bool flag = int.TryParse(kid_mask, out result);
			List<int> list = new List<int>(GlobalFunctions.GetPowers(result));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 11) ? (text + $" UNKNOWN KID MASK(Case {list[i]})") : (text + " " + GlobalProgramData.TX(4200 + list[i])));
			}
			text += "\n";
		}
		return text;
	}

	public static string DecodingGrowthTargetMask(uint growth_target_mask)
	{
		string text = "";
		if (growth_target_mask != 0)
		{
			List<int> list = new List<int>(GlobalFunctions.GetPowers((int)growth_target_mask));
			for (int i = 0; i < list.Count; i++)
			{
				text = ((list[i] >= 24) ? (text + $"UNKNOWN GROWTH TARGET MASK(Case {list[i]})\n") : (text + GlobalProgramData.TX(3801 + list[i]) + "\n"));
			}
		}
		else
		{
			text += GlobalProgramData.TX(3800);
		}
		return text;
	}

	public static string DecodingGrowthTargetMask2(uint growth_target_mask)
	{
		string text = "";
		if (growth_target_mask != 0)
		{
			List<int> list = new List<int>(GlobalFunctions.GetPowers((int)growth_target_mask));
			for (int i = 0; i < list.Count; i++)
			{
				if (text != "")
				{
					text += " ...";
					break;
				}
				text = ((list[i] >= 24) ? (text + $"UNKNOWN GROWTH TARGET MASK(Case {list[i]})") : (text + GlobalProgramData.TX(3801 + list[i])));
			}
		}
		else
		{
			text += GlobalProgramData.TX(3800);
		}
		return text;
	}

	public static string GetOptionParam(int param, int id)
	{
		string result = "";
		try
		{
			if (param < 0)
			{
				switch ((GlobalData.SERVICE_TYPE)param)
				{
				case GlobalData.SERVICE_TYPE.NPC_TALK:
					result = GlobalProgramData.TX(2961);
					break;
				case GlobalData.SERVICE_TYPE.NPC_SELL:
					result = GlobalProgramData.TX(2962);
					break;
				case GlobalData.SERVICE_TYPE.NPC_BUY:
					result = GlobalProgramData.TX(2963);
					break;
				case GlobalData.SERVICE_TYPE.NPC_REPAIR:
					result = GlobalProgramData.TX(2964);
					break;
				case GlobalData.SERVICE_TYPE.NPC_INSTALL:
					result = GlobalProgramData.TX(2965);
					break;
				case GlobalData.SERVICE_TYPE.NPC_UNINSTALL:
					result = GlobalProgramData.TX(2966);
					break;
				case GlobalData.SERVICE_TYPE.NPC_GIVE_TASK:
					result = GlobalProgramData.TX(2967) + " " + id;
					break;
				case GlobalData.SERVICE_TYPE.NPC_COMPLETE_TASK:
					result = GlobalProgramData.TX(2968) + " " + id;
					break;
				case GlobalData.SERVICE_TYPE.NPC_GIVE_TASK_MATTER:
					result = GlobalProgramData.TX(2969);
					break;
				case GlobalData.SERVICE_TYPE.NPC_SKILL:
					result = GlobalProgramData.TX(2970);
					break;
				case GlobalData.SERVICE_TYPE.NPC_HEAL:
					result = GlobalProgramData.TX(2971);
					break;
				case GlobalData.SERVICE_TYPE.NPC_TRANSMIT:
					result = GlobalProgramData.TX(2972);
					break;
				case GlobalData.SERVICE_TYPE.NPC_TRANSPORT:
					result = GlobalProgramData.TX(2973);
					break;
				case GlobalData.SERVICE_TYPE.NPC_PROXY:
					result = GlobalProgramData.TX(2974);
					break;
				case GlobalData.SERVICE_TYPE.NPC_STORAGE:
					result = GlobalProgramData.TX(2975);
					break;
				case GlobalData.SERVICE_TYPE.NPC_MAKE:
					result = GlobalProgramData.TX(2976);
					break;
				case GlobalData.SERVICE_TYPE.NPC_DECOMPOSE:
					result = GlobalProgramData.TX(2977);
					break;
				case GlobalData.SERVICE_TYPE.TALK_RETURN:
					result = GlobalProgramData.TX(2978);
					break;
				case GlobalData.SERVICE_TYPE.TALK_EXIT:
					result = GlobalProgramData.TX(2979);
					break;
				case GlobalData.SERVICE_TYPE.NPC_STORAGE_PASSWORD:
					result = GlobalProgramData.TX(2980);
					break;
				case GlobalData.SERVICE_TYPE.NPC_IDENTIFY:
					result = GlobalProgramData.TX(2981);
					break;
				case GlobalData.SERVICE_TYPE.TALK_GIVEUP_TASK:
					result = GlobalProgramData.TX(2982) + " " + id;
					break;
				case GlobalData.SERVICE_TYPE.NPC_WAR_TOWERBUILD:
					result = GlobalProgramData.TX(2983);
					break;
				case GlobalData.SERVICE_TYPE.NPC_RESETPROP:
					result = GlobalProgramData.TX(2984);
					break;
				case GlobalData.SERVICE_TYPE.NPC_PETNAME:
					result = GlobalProgramData.TX(2985);
					break;
				case GlobalData.SERVICE_TYPE.NPC_PETLEARNSKILL:
					result = GlobalProgramData.TX(2986);
					break;
				case GlobalData.SERVICE_TYPE.NPC_PETFORGETSKILL:
					result = GlobalProgramData.TX(2987);
					break;
				case GlobalData.SERVICE_TYPE.NPC_EQUIPBIND:
					result = GlobalProgramData.TX(2988);
					break;
				case GlobalData.SERVICE_TYPE.NPC_EQUIPDESTROY:
					result = GlobalProgramData.TX(2989);
					break;
				case GlobalData.SERVICE_TYPE.NPC_EQUIPUNDESTROY:
					result = GlobalProgramData.TX(2990);
					break;
				case GlobalData.SERVICE_TYPE.NPC_ACCOUNT_STORAGE:
					result = GlobalProgramData.TX(2991);
					break;
				case GlobalData.SERVICE_TYPE.NPC_ENGRAVE:
					result = GlobalProgramData.TX(2992);
					break;
				case GlobalData.SERVICE_TYPE.NPC_RANDPROP:
					result = GlobalProgramData.TX(2993);
					break;
				}
			}
			else
			{
				result = GlobalProgramData.TX(2960) + " " + param;
			}
		}
		catch
		{
			result = "";
		}
		return result;
	}

	public static ArrayList SetIndexesRows(DataGridViewSelectedCellCollection SelectedCells)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < SelectedCells.Count; i++)
		{
			bool flag = true;
			for (int j = 0; j < arrayList.Count; j++)
			{
				if ((int)arrayList[j] == SelectedCells[i].RowIndex)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				arrayList.Add(SelectedCells[i].RowIndex);
			}
		}
		arrayList.Sort();
		return arrayList;
	}

	public static ArrayList SetIndexesColumns(DataGridViewSelectedCellCollection SelectedCells)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < SelectedCells.Count; i++)
		{
			bool flag = true;
			for (int j = 0; j < arrayList.Count; j++)
			{
				if ((int)arrayList[j] == SelectedCells[i].ColumnIndex)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				arrayList.Add(SelectedCells[i].ColumnIndex);
			}
		}
		arrayList.Sort();
		return arrayList;
	}

	public static Color GetColor(ATaskTemplFixedData FixedData)
	{
		string name = FixedData.Name;
		Color result = Color.White;
		switch ((GlobalData.ENUM_TASK_TYPE)FixedData.m_ulType)
		{
		case GlobalData.ENUM_TASK_TYPE.enumTTDaily:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 156) ? Color.FromArgb(100, 185, 250) : Color.FromArgb(38, 178, 255));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTLevel2:
			if (GlobalData.version >= 120)
			{
				result = Color.FromArgb(238, 156, 15);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTMajor:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 156) ? Color.FromArgb(255, 150, 255) : Color.FromArgb(20, 255, 255));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTBranch:
			if (GlobalData.version >= 120)
			{
				result = Color.FromArgb(255, 255, 255);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTEvent:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 156) ? Color.FromArgb(255, 255, 0) : Color.FromArgb(150, 224, 255));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTQiShaList:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 161) ? ((GlobalData.version < 156) ? Color.FromArgb(180, 180, 255) : Color.FromArgb(255, 255, 255)) : Color.FromArgb(150, 224, 255));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTFaction:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 156) ? Color.FromArgb(0, 200, 200) : Color.FromArgb(255, 255, 255));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTFunction:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 156) ? Color.FromArgb(120, 255, 120) : Color.FromArgb(20, 196, 100));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTLegend:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 126) ? Color.FromArgb(255, 120, 120) : ((GlobalData.version < 156) ? Color.FromArgb(255, 0, 0) : Color.FromArgb(255, 255, 255)));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTQuestion:
			if (GlobalData.version >= 120)
			{
				result = Color.FromArgb(146, 255, 216);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTHome:
			if (GlobalData.version >= 120)
			{
				result = ((GlobalData.version < 156) ? Color.FromArgb(255, 120, 120) : Color.FromArgb(84, 197, 255));
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTGrowth:
			if (GlobalData.version >= 120)
			{
				result = Color.FromArgb(20, 196, 100);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTStory:
			if (GlobalData.version >= 120)
			{
				result = Color.FromArgb(255, 173, 255);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTInstance:
			if (GlobalData.version >= 120)
			{
				result = Color.FromArgb(255, 255, 255);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTReserved:
			if (GlobalData.version >= 236)
			{
				result = Color.FromArgb(0, 255, 255);
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTNewAnecdote:
			if (GlobalData.version >= 237)
			{
				result = Color.FromArgb(240, 128, 128);
			}
			break;
		}
		if (FixedData.m_bKeyTask)
		{
			result = Color.FromArgb(238, 156, 15);
		}
		if (name.StartsWith("^"))
		{
			try
			{
				if (GlobalData.version <= 119 || ((FixedData.m_ulType == 105 || FixedData.m_ulType == 110) && !FixedData.m_bKeyTask))
				{
					result = mConvert.StringToColor(name, 1);
					if (result.A == 1)
					{
						result = Color.White;
					}
				}
			}
			catch
			{
				result = Color.White;
			}
		}
		return result;
	}

	public static Image GetIcon(ATaskTemplFixedData FixedData)
	{
		Image result = GlobalProgramData.imageList1.Images[0];
		switch ((GlobalData.ENUM_TASK_TYPE)FixedData.m_ulType)
		{
		case GlobalData.ENUM_TASK_TYPE.enumTTCommonOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTRepeatedOld:
			result = GlobalProgramData.imageList1.Images[8];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTKeyOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTBossOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTInstanceOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTScrollOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTBusinessOld:
			result = GlobalProgramData.imageList1.Images[4];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTFeelingOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTTacticsOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTRegionOld:
			result = GlobalProgramData.imageList1.Images[6];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTSevenKillListOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTFactionOld:
			result = GlobalProgramData.imageList1.Images[6];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTHintOld:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTDaily:
			result = GlobalProgramData.imageList1.Images[8];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTLevel2:
			if (GlobalData.version >= 156)
			{
				result = GlobalProgramData.imageList1.Images[0];
			}
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTMajor:
			result = ((GlobalData.version < 156) ? GlobalProgramData.imageList1.Images[10] : GlobalProgramData.imageList1.Images[16]);
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTBranch:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTEvent:
			result = GlobalProgramData.imageList1.Images[8];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTQiShaList:
			result = GlobalProgramData.imageList1.Images[6];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTFaction:
			result = GlobalProgramData.imageList1.Images[4];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTFunction:
			result = GlobalProgramData.imageList1.Images[4];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTLegend:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTQuestion:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTHome:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTGrowth:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTStory:
			result = GlobalProgramData.imageList1.Images[12];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTInstance:
			result = GlobalProgramData.imageList1.Images[0];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTReserved:
			result = GlobalProgramData.imageList1.Images[5];
			break;
		case GlobalData.ENUM_TASK_TYPE.enumTTNewAnecdote:
			result = GlobalProgramData.imageList1.Images[7];
			break;
		}
		if (FixedData.m_bKeyTask)
		{
			result = ((GlobalData.version < 156) ? GlobalProgramData.imageList1.Images[2] : GlobalProgramData.imageList1.Images[14]);
		}
		if (FixedData.m_bGM)
		{
			result = GlobalProgramData.imageList1.Images[GlobalProgramData.imageList1.Images.Count - 1];
		}
		return result;
	}

	public static ArrayList RowsMove(DataGridView dgv, int RowIndex)
	{
		MainEditor.LockedChange = true;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		if (Control.ModifierKeys == System.Windows.Forms.Keys.Alt && Control.MouseButtons == MouseButtons.Right && dgv.Rows.Count > 0 && RowIndex >= 0 && RowIndex < dgv.Rows.Count)
		{
			arrayList = SetIndexesRows(dgv.SelectedCells);
			if (RowIndex < MainEditor.LeaveIndex && (int)arrayList[0] > 0)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					ArrayList arrayList3 = new ArrayList();
					for (int j = 0; j < dgv.Rows[(int)arrayList[i]].Cells.Count; j++)
					{
						arrayList3.Add(dgv.Rows[(int)arrayList[i]].Cells[j].Value);
					}
					for (int k = 0; k < dgv.Rows[(int)arrayList[i]].Cells.Count; k++)
					{
						dgv.Rows[(int)arrayList[i]].Cells[k].Value = dgv.Rows[(int)arrayList[i] - 1].Cells[k].Value;
					}
					for (int l = 0; l < arrayList3.Count; l++)
					{
						dgv.Rows[(int)arrayList[i] - 1].Cells[l].Value = arrayList3[l];
					}
					for (int m = 0; m < dgv.ColumnCount; m++)
					{
						dgv.Rows[(int)arrayList[i] - 1].Cells[m].Selected = true;
						dgv.Rows[(int)arrayList[i]].Cells[m].Selected = false;
					}
				}
				for (int n = (int)arrayList[0] - 1; n <= (int)arrayList[arrayList.Count - 1]; n++)
				{
					arrayList2.Add(n);
				}
			}
			else if (RowIndex > MainEditor.LeaveIndex && (int)arrayList[arrayList.Count - 1] < dgv.Rows.Count - 1)
			{
				for (int num = arrayList.Count - 1; num >= 0; num--)
				{
					ArrayList arrayList4 = new ArrayList();
					for (int num2 = 0; num2 < dgv.Rows[(int)arrayList[num]].Cells.Count; num2++)
					{
						arrayList4.Add(dgv.Rows[(int)arrayList[num]].Cells[num2].Value);
					}
					for (int num3 = 0; num3 < dgv.Rows[(int)arrayList[num]].Cells.Count; num3++)
					{
						dgv.Rows[(int)arrayList[num]].Cells[num3].Value = dgv.Rows[(int)arrayList[num] + 1].Cells[num3].Value;
					}
					for (int num4 = 0; num4 < arrayList4.Count; num4++)
					{
						dgv.Rows[(int)arrayList[num] + 1].Cells[num4].Value = arrayList4[num4];
					}
					for (int num5 = 0; num5 < dgv.ColumnCount; num5++)
					{
						dgv.Rows[(int)arrayList[num] + 1].Cells[num5].Selected = true;
						dgv.Rows[(int)arrayList[num]].Cells[num5].Selected = false;
					}
				}
				for (int num6 = (int)arrayList[0]; num6 <= (int)arrayList[arrayList.Count - 1] + 1; num6++)
				{
					arrayList2.Add(num6);
				}
			}
		}
		MainEditor.LockedChange = false;
		return arrayList2;
	}

	public static float[] GetCoordinates(int ClientVer)
	{
		float[] array = new float[3];
		if (ClientVer > -1)
		{
			Process[] processesByName = Process.GetProcessesByName("elementclient");
			if (processesByName.Length != 0)
			{
				IntPtr handle = processesByName[0].Handle;
				byte[] array2 = new byte[4];
				Offset offset = (Offset)GlobalProgramData.clientOffsets[ClientVer];
				int num = 0;
				IntPtr lpNumberOfBytesRead;
				for (int i = 0; i < offset.BaseChain.Length; i++)
				{
					ReadProcessMemory(handle, (IntPtr)(num + offset.BaseChain[i]), array2, 4, out lpNumberOfBytesRead);
					num = BitConverter.ToInt32(array2, 0);
				}
				ReadProcessMemory(handle, (IntPtr)(num + offset.DirX), array2, 4, out lpNumberOfBytesRead);
				float num2 = BitConverter.ToSingle(array2, 0);
				ReadProcessMemory(handle, (IntPtr)(num + offset.DirY), array2, 4, out lpNumberOfBytesRead);
				float num3 = BitConverter.ToSingle(array2, 0);
				ReadProcessMemory(handle, (IntPtr)(num + offset.DirZ), array2, 4, out lpNumberOfBytesRead);
				float num4 = BitConverter.ToSingle(array2, 0);
				ReadProcessMemory(handle, (IntPtr)(num + offset.PosX), array2, 4, out lpNumberOfBytesRead);
				float num5 = BitConverter.ToSingle(array2, 0);
				ReadProcessMemory(handle, (IntPtr)(num + offset.PosY), array2, 4, out lpNumberOfBytesRead);
				float num6 = BitConverter.ToSingle(array2, 0);
				ReadProcessMemory(handle, (IntPtr)(num + offset.PosZ), array2, 4, out lpNumberOfBytesRead);
				float num7 = BitConverter.ToSingle(array2, 0);
				array[0] = num5;
				array[1] = num6;
				array[2] = num7;
			}
		}
		return array;
	}

	public static void WriteLog(string message)
	{
		lock (lockObject)
		{
			File.AppendAllText(Application.StartupPath + "\\logs.txt", "[" + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss:fff") + "] " + message + "\r\n", Encoding.Unicode);
		}
	}

	public static string GetTaskName(ATaskTempl[] tasks, int task_id_space, int task_id, bool ColorClean = true)
	{
		string text = "";
		if (task_id != 0)
		{
			ATaskTempl aTaskTempl = null;
			aTaskTempl = GetTask(tasks, task_id_space, task_id);
			if (aTaskTempl != null)
			{
				text = aTaskTempl.Name;
				if (ColorClean)
				{
					text = GlobalFunctions.ColorClean(text);
				}
			}
			else
			{
				text = GlobalProgramData.TX(404);
			}
		}
		else
		{
			text = GlobalProgramData.TX(402);
		}
		return text;
	}

	public static ATaskTempl GetTask(ATaskTempl[] tasks, int task_id_space, int task_id)
	{
		ATaskTempl aTaskTempl = null;
		if (MainEditor.LoadedTask)
		{
			for (int i = 0; i < tasks.Length; i++)
			{
				if (tasks[i].m_usIDSpace == task_id_space && tasks[i].m_ID == task_id)
				{
					return tasks[i];
				}
				aTaskTempl = GetTask(tasks[i].pSub, task_id_space, task_id);
				if (aTaskTempl != null)
				{
					break;
				}
			}
		}
		return aTaskTempl;
	}

	public static string GetElParamValue(eListCollection eLC, int ListIndex, int ItemIndex, string Parameter)
	{
		string result = null;
		for (int i = 0; i < eLC.Lists[ListIndex].elementFields.Length; i++)
		{
			if (eLC.Lists[ListIndex].elementFields[i] == Parameter)
			{
				result = eLC.GetValue(ListIndex, ItemIndex, i);
				break;
			}
		}
		return result;
	}

	public static Dictionary<int, string> ReadStringFromPCK(package.FileInfo[] FileTable, string PackagePath, string GameMode, string File)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		using (StreamReader streamReader = new StreamReader(Functions.GetFile(FileTable, PackagePath, GameMode, File)))
		{
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				while (text.StartsWith(" ") || text.StartsWith("\t"))
				{
					text = text.Remove(0, 1);
				}
				if (!(text != "") || text.StartsWith("#") || text.StartsWith("//"))
				{
					continue;
				}
				int key = Convert.ToInt32(text.Substring(0, text.IndexOf("\"")));
				string text2 = text.Substring(text.IndexOf("\"") + 1);
				int num = text2.IndexOf("\"");
				if (num > -1)
				{
					text2 = text2.Substring(0, num);
				}
				else
				{
					int num2 = -1;
					string text3 = "";
					do
					{
						text2 += text3;
						text3 = "\r\n" + streamReader.ReadLine();
						num2 = text3.IndexOf("\"");
					}
					while (num2 < 0);
					text2 += text3.Substring(0, num2);
				}
				dictionary.Add(key, text2);
			}
			streamReader.Close();
		}
		return dictionary;
	}

	public static Dictionary<int, string> ReadString(string FilePath)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		using (StreamReader streamReader = new StreamReader(new FileStream(FilePath, FileMode.Open, FileAccess.Read)))
		{
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				while (text.StartsWith(" ") || text.StartsWith("\t"))
				{
					text = text.Remove(0, 1);
				}
				if (!(text != "") || text.StartsWith("#") || text.StartsWith("//"))
				{
					continue;
				}
				int key = Convert.ToInt32(text.Substring(0, text.IndexOf("\"")));
				string text2 = text.Substring(text.IndexOf("\"") + 1);
				int num = text2.IndexOf("\"");
				if (num > -1)
				{
					text2 = text2.Substring(0, num);
				}
				else
				{
					int num2 = -1;
					string text3 = "";
					do
					{
						text2 += text3;
						text3 = "\r\n" + streamReader.ReadLine();
						num2 = text3.IndexOf("\"");
					}
					while (num2 < 0);
					text2 += text3.Substring(0, num2);
				}
				dictionary.Add(key, text2);
			}
			streamReader.Close();
		}
		return dictionary;
	}

	public static Dictionary<int, string> ReadInstanceString(string FilePath)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		using (StreamReader streamReader = new StreamReader(new FileStream(FilePath, FileMode.Open, FileAccess.Read)))
		{
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				if (!text.StartsWith("#") && !text.StartsWith("//") && !string.IsNullOrWhiteSpace(text))
				{
					string[] array = text.Split('\t');
					if (array.Length >= 5)
					{
						int key = Convert.ToInt32(array[0]);
						string text2 = "[" + array[1] + "][" + array[2] + "][" + array[3] + "] " + array[4];
						dictionary.Add(key, text2.Replace("\\n", "\r\n"));
					}
				}
			}
			streamReader.Close();
		}
		return dictionary;
	}

	public static void ConvertServerToClientCoords(Task_Region[] Region, DataGridView DGV, TextBox textBox_Min, TextBox textBox_Max)
	{
		if (Region.Length != 0 && DGV.SelectedCells.Count > 0)
		{
			int rowIndex = DGV.SelectedCells[DGV.SelectedCells.Count - 1].RowIndex;
			textBox_Min.Text = GetClientCoords(Region[rowIndex].zvMin);
			textBox_Max.Text = GetClientCoords(Region[rowIndex].zvMax);
		}
		else
		{
			textBox_Min.Text = "0, 0 (0)";
			textBox_Max.Text = "0, 0 (0)";
		}
	}

	public static void ConvertServerToClientCoords1(ZONE_VERT Zone, ToolTip toolTip, TextBox textBox_x, TextBox textBox_y, TextBox textBox_z)
	{
		string text = "";
		if (Zone != null)
		{
			text = GetClientCoords(Zone);
			if (toolTip.GetToolTip(textBox_x) != text)
			{
				toolTip.SetToolTip(textBox_x, text);
			}
			if (toolTip.GetToolTip(textBox_y) != text)
			{
				toolTip.SetToolTip(textBox_y, text);
			}
			if (toolTip.GetToolTip(textBox_z) != text)
			{
				toolTip.SetToolTip(textBox_z, text);
			}
		}
	}

	public static void SetMidleClientCoords(Task_Region[] Region, int RowIndex)
	{
		if (Region.Length != 0 && RowIndex > -1)
		{
			int num = Convert.ToInt32(mConvert.ServerXToClientX(Region[RowIndex].zvMin.v[0]));
			int num2 = Convert.ToInt32(mConvert.ServerYToClientY(Region[RowIndex].zvMin.v[1]));
			int num3 = Convert.ToInt32(mConvert.ServerZToClientZ(Region[RowIndex].zvMin.v[2]));
			int num4 = Convert.ToInt32(mConvert.ServerXToClientX(Region[RowIndex].zvMax.v[0]));
			int num5 = Convert.ToInt32(mConvert.ServerYToClientY(Region[RowIndex].zvMax.v[1]));
			int num6 = Convert.ToInt32(mConvert.ServerZToClientZ(Region[RowIndex].zvMax.v[2]));
			Clipboard.SetText(Convert.ToString(num + (num4 - num) / 2) + ", " + Convert.ToString(num3 + (num6 - num3) / 2) + " (" + num2 + "-" + num5 + ")");
		}
	}

	public static void SetMidleClientCoords1(Task_Region[] Region, int RowIndex)
	{
		if (Region.Length != 0 && RowIndex > -1)
		{
			int num = Convert.ToInt32(mConvert.ServerXToClientX(Region[RowIndex].zvMin.v[0]));
			int num2 = Convert.ToInt32(mConvert.ServerYToClientY(Region[RowIndex].zvMin.v[1]));
			int num3 = Convert.ToInt32(mConvert.ServerZToClientZ(Region[RowIndex].zvMin.v[2]));
			int num4 = Convert.ToInt32(mConvert.ServerXToClientX(Region[RowIndex].zvMax.v[0]));
			int num5 = Convert.ToInt32(mConvert.ServerYToClientY(Region[RowIndex].zvMax.v[1]));
			int num6 = Convert.ToInt32(mConvert.ServerZToClientZ(Region[RowIndex].zvMax.v[2]));
			Clipboard.SetText(Convert.ToString(num + (num4 - num) / 2) + ", " + Convert.ToString(num3 + (num6 - num3) / 2) + " (" + num2 + "-" + num5 + ")");
		}
	}

	public static void GetClientCoordsDGV(ZONE_VERT Zone, DataGridView DGV, int Cell_x, int Cell_y, int Cell_z, int ClientVersion)
	{
		float[] coordinates = GetCoordinates(ClientVersion);
		int index = DGV.CurrentRow.Index;
		for (int i = 0; i < 3; i++)
		{
			Zone.v[i] = coordinates[i];
		}
		DGV.Rows[index].Cells[Cell_x].Value = coordinates[0].ToString("F3");
		DGV.Rows[index].Cells[Cell_y].Value = coordinates[1].ToString("F3");
		DGV.Rows[index].Cells[Cell_z].Value = coordinates[2].ToString("F3");
	}

	public static void GetClientCoordsTB(ZONE_VERT Zone, TextBox textBox_x, TextBox textBox_y, TextBox textBox_z, int ClientVersion)
	{
		float[] coordinates = GetCoordinates(ClientVersion);
		for (int i = 0; i < 3; i++)
		{
			Zone.v[i] = coordinates[i];
		}
		textBox_x.Text = coordinates[0].ToString("F3");
		textBox_y.Text = coordinates[1].ToString("F3");
		textBox_z.Text = coordinates[2].ToString("F3");
	}

	public static string GetClientCoords(ZONE_VERT Zone)
	{
		return $"{mConvert.ServerXToClientX(Zone.v[0])}, {mConvert.ServerZToClientZ(Zone.v[2])} ({mConvert.ServerYToClientY(Zone.v[1])})";
	}

	public static Point SetToolTipPos(Control sender)
	{
		Point result = sender.PointToClient(Cursor.Position);
		result.X += Cursor.Current.Size.Width / 2;
		result.Y += Cursor.Current.Size.Height / 2;
		return result;
	}

	public static void InsertColorCodTB(TextBox textBox, string colorcod)
	{
		int selectionStart = textBox.SelectionStart;
		textBox.Text = textBox.Text.Insert(selectionStart, colorcod);
		textBox.SelectionStart = selectionStart + 7;
	}

	public static Color GetVersionColor(int Version)
	{
		if (Version >= 198)
		{
			return (Color)Lists.VersionsColors[9];
		}
		if (Version >= 194)
		{
			return (Color)Lists.VersionsColors[8];
		}
		if (Version >= 191)
		{
			return (Color)Lists.VersionsColors[7];
		}
		if (Version >= 140)
		{
			return (Color)Lists.VersionsColors[6];
		}
		if (Version >= 126)
		{
			return (Color)Lists.VersionsColors[5];
		}
		if (Version >= 112)
		{
			return (Color)Lists.VersionsColors[4];
		}
		if (Version >= 108)
		{
			return (Color)Lists.VersionsColors[3];
		}
		if (Version >= 94)
		{
			return (Color)Lists.VersionsColors[2];
		}
		if (Version >= 75)
		{
			return (Color)Lists.VersionsColors[1];
		}
		return (Color)Lists.VersionsColors[0];
	}

	public static bool CheckFlag(int Value, int Flag)
	{
		return (Value & Flag) != 0;
	}

	public static int GetDictionaryElementIndexByKey(Dictionary<int, int> List, int Key)
	{
		return List.Keys.ToList().IndexOf(Key);
	}

	public static int GetDictionaryElementKeyByIndex(Dictionary<int, int> List, int Index)
	{
		int num = List.Keys.ElementAt(Index);
		if (num > -1)
		{
			return num;
		}
		return 0;
	}
}
