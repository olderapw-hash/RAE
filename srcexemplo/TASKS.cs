using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using tasks;

public class TASKS
{
	public static CommonStorage CStorage;

	public static List<Bitmap> Images;

	public static ImageList QuestImageList;

	public static Dictionary<int, string> TaskTypes;

	public int Count;

	public bool FileChanged = false;

	public bool FileLoaded = false;

	public string FileName;

	public IDictionary<int, QUEST_INFO> infos;

	public IDictionary<int, ATaskTempl> quests;

	public ATaskTempl[] QuestsArray;

	public QUEST_INFO[] QuestsInfo;

	public DateTime TimeChange;

	public int TimeStamp;

	public bool UnknownVersion = false;

	public int version;

	private bool bReplaceVersion = false;

	public TASKS(string filename)
	{
		FileLoaded = false;
		FileName = filename;
		try
		{
			FileStream fileStream = File.OpenRead(filename);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			TimeStamp = binaryReader.ReadInt32();
			int num;
			if ((version = binaryReader.ReadInt32()) == 123)
			{
				string text = "Serg";
				if (CommonStorage.License.GetStaticUserName() == text)
				{
					num = 1;
					goto IL_008f;
				}
			}
			num = 0;
			goto IL_008f;
			IL_008f:
			byte b = (byte)num;
			bReplaceVersion = b != 0;
			if (b != 0)
			{
				version = 102;
			}
			int num2 = version;
			if (GlobalData.Versions.Contains(num2) && version != 146)
			{
				if ((Count = binaryReader.ReadInt32()) < 0)
				{
					UnknownVersion = true;
					binaryReader.Close();
					fileStream.Close();
					GC.KeepAlive(this);
					return;
				}
				if (version >= 223)
				{
					GlobalData.unknow_v223 = binaryReader.ReadInt32();
				}
				int[] array = new int[Count];
				int num3 = 0;
				if (0 < Count)
				{
					do
					{
						array[num3] = binaryReader.ReadInt32();
						num3++;
					}
					while (num3 < Count);
				}
				QuestsArray = ReadQuests(Count, binaryReader, version, array);
				Count = QuestsArray.Length;
			}
			else
			{
				UnknownVersion = true;
			}
			binaryReader.Close();
			fileStream.Close();
			DateTime lastWriteTime = File.GetLastWriteTime(FileName);
			TimeChange = lastWriteTime;
			QuestsInfo = null;
			IDictionary<int, ATaskTempl> dictionary = quests;
			FileLoaded = ((dictionary != null && dictionary.Count != 0) ? true : false);
		}
		catch (Exception)
		{
			throw;
		}
		GC.KeepAlive(this);
	}

	public static QUEST_INFO GetQuestInfo(ATaskTempl quest, int version, [MarshalAs(UnmanagedType.U1)] bool addSubQuestText)
	{
		QUEST_INFO qUEST_INFO = new QUEST_INFO
		{
			id = quest.ID,
			color = Color.White
		};
		RSCommon.ParseNameAndColor(quest.Name, ref qUEST_INFO.name, ref qUEST_INFO.color);
		qUEST_INFO.name = qUEST_INFO.name.Split(default(char))[0];
		if (addSubQuestText && quest.m_ulParent > 0)
		{
			qUEST_INFO.name += " (subquest)";
		}
		var (color, num) = GetQuestTypeProperties(quest.m_ulType, version, qUEST_INFO.color);
		if (quest.m_bKeyTask)
		{
			color = Color.FromArgb(238, 156, 15);
			num = 2;
		}
		if (quest.m_bGM)
		{
			num = 12;
		}
		if (quest.m_bShowByLev && quest.m_ulPremise_Lev_Min == 999 && quest.m_ulPremise_Lev_Max == 999)
		{
			color = Color.LightGray;
		}
		if (color != Color.White)
		{
			qUEST_INFO.color = color;
		}
		qUEST_INFO.ImageIndex = num;
		qUEST_INFO.image = Images[num];
		return qUEST_INFO;
	}

	private static (Color, int) GetQuestTypeProperties(int questType, int version, Color currentColor)
	{
		Dictionary<int, (Color, int)> dictionary = new Dictionary<int, (Color, int)>
		{
			{
				0,
				(Color.White, 0)
			},
			{
				1,
				(Color.White, 8)
			},
			{
				6,
				(Color.White, 4)
			},
			{
				9,
				(Color.White, 6)
			},
			{
				11,
				(Color.White, 6)
			},
			{
				100,
				((version >= 120) ? Color.FromArgb(100, 185, 250) : Color.White, 8)
			},
			{
				101,
				((version >= 120) ? Color.FromArgb(238, 156, 15) : Color.White, 0)
			},
			{
				102,
				((version >= 120) ? Color.FromArgb(255, 150, 255) : Color.White, 10)
			},
			{
				104,
				((version >= 120) ? Color.FromArgb(255, 255, 0) : Color.White, 8)
			},
			{
				105,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(180, 180, 255) : currentColor, 6)
			},
			{
				106,
				((version >= 120) ? Color.FromArgb(0, 200, 200) : Color.White, 4)
			},
			{
				107,
				((version >= 120) ? Color.FromArgb(120, 255, 120) : Color.White, 4)
			},
			{
				108,
				((version < 120) ? Color.White : ((version < 126) ? Color.FromArgb(255, 120, 120) : Color.FromArgb(255, 0, 0)), 0)
			},
			{
				109,
				((version >= 120) ? Color.FromArgb(146, 255, 216) : Color.White, 0)
			},
			{
				110,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(255, 120, 120) : currentColor, 0)
			},
			{
				111,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(255, 120, 120) : currentColor, 0)
			},
			{
				112,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(255, 120, 120) : currentColor, 0)
			},
			{
				113,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(255, 120, 120) : currentColor, 0)
			},
			{
				114,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(255, 120, 120) : currentColor, 0)
			},
			{
				115,
				((version >= 120 && currentColor == Color.White) ? Color.FromArgb(255, 120, 120) : currentColor, 0)
			}
		};
		(Color, int) value;
		return dictionary.TryGetValue(questType, out value) ? value : (Color.White, 0);
	}

	public static void InitTaskTypes()
	{
		TaskTypes = new Dictionary<int, string>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>
		{
			{ 0, "Normal" },
			{ 1, "Cycle" },
			{ 2, "Spiritual Cultivation" },
			{ 3, "Hero" },
			{ 4, "Challenge" },
			{ 5, "Adventure" },
			{ 6, "Errand" },
			{ 7, "Legendary" },
			{ 8, "Battle" },
			{ 9, "Public" },
			{ 10, "Divine Contract" },
			{ 11, "Faction Quest" },
			{ 12, "Notice" },
			{ 100, "Daily Quests" },
			{ 101, "Cultivation" },
			{ 102, "Main Quests" },
			{ 103, "Side Quests" },
			{ 104, "Event" },
			{ 105, "Divine Contract" },
			{ 106, "Faction" },
			{ 107, "Errand" },
			{ 108, "Legend" },
			{ 109, "Reply" },
			{ 110, "Homestead" },
			{ 111, "Growth" },
			{ 112, "Guild" },
			{ 113, "Unk" },
			{ 114, "Unk 2" },
			{ 115, "Unk 3" }
		};
		bool flag = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix) == "ru";
		foreach (KeyValuePair<int, string> item in dictionary)
		{
			TaskTypes.Add(item.Key, flag ? TranslateToRussian(item.Value) : item.Value);
		}
	}

	public static void LoadImageList()
	{
		try
		{
			Images = new List<Bitmap>();
			string text = "\\configs\\images\\icon_0_0_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text));
			string text2 = "\\configs\\images\\icon_0_1_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text2));
			string text3 = "\\configs\\images\\icon_1_0_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text3));
			string text4 = "\\configs\\images\\icon_1_1_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text4));
			string text5 = "\\configs\\images\\icon_2_0_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text5));
			string text6 = "\\configs\\images\\icon_2_1_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text6));
			string text7 = "\\configs\\images\\icon_3_0_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text7));
			string text8 = "\\configs\\images\\icon_3_1_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text8));
			string text9 = "\\configs\\images\\icon_4_0_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text9));
			string text10 = "\\configs\\images\\icon_4_1_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text10));
			string text11 = "\\configs\\images\\icon_5_0_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text11));
			string text12 = "\\configs\\images\\icon_5_1_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text12));
			string text13 = "\\configs\\images\\icon_gm_alpha.png";
			Images.Add(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text13));
			QuestImageList = new ImageList();
			Size imageSize = new Size(16, 16);
			QuestImageList.ImageSize = imageSize;
			QuestImageList.ColorDepth = ColorDepth.Depth32Bit;
			ImageList.ImageCollection images = QuestImageList.Images;
			Image[] images2 = Images.ToArray();
			images.AddRange(images2);
		}
		catch (Exception ex)
		{
			string text14 = "!";
			string text15 = string.Concat("NOT FOUND " + ex.Message, text14);
			string caption = "Error";
			MessageBox.Show(text15, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	public ATaskTempl AddTaskFromFile(string FileName)
	{
		TASKS tASKS = new TASKS(FileName);
		ATaskTempl aTaskTempl = null;
		if (tASKS.FileLoaded)
		{
			ATaskTempl[] questsArray = tASKS.QuestsArray;
			if ((nint)questsArray.LongLength > 0)
			{
				aTaskTempl = questsArray[0];
				aTaskTempl.ID = GetFreeID();
				ATaskTempl[] questsArray2 = QuestsArray;
				int num = questsArray2.Length;
				ATaskTempl[] array = new ATaskTempl[num + 1];
				Array.Copy(questsArray2, 0, array, 1, num);
				array[0] = aTaskTempl;
				QuestsArray = array;
				Count++;
				FileChanged = true;
			}
		}
		return aTaskTempl;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ChangeValueFromReference(REFERENCE_TYPE_EX RefType, ref REFERENCE_ENTRY reference, int new_id, string val1, string val2, [MarshalAs(UnmanagedType.U1)] bool bRemove)
	{
		ATaskTempl value = null;
		if (!quests.TryGetValue(reference.id, out value))
		{
			GC.KeepAlive(this);
			return false;
		}
		REFERENCE_ENTRY rEFERENCE_ENTRY = reference;
		ref object oParent = ref rEFERENCE_ENTRY.oParent;
		object obj2;
		if (oParent != null)
		{
			int a = rEFERENCE_ENTRY.indices.a;
			object obj = null;
			obj2 = null;
			if (val1 != null)
			{
				obj = int.Parse(val1);
			}
			if (val2 != null)
			{
				obj2 = float.Parse(val2);
			}
			Type type = oParent.GetType();
			if (type == typeof(ITEM_WANTED[]))
			{
				ref ITEM_WANTED reference2 = ref ((ITEM_WANTED[])oParent)[a];
				if (new_id > -1)
				{
					reference2.m_ulItemTemplId = new_id;
				}
				if (obj != null)
				{
					reference2.m_ulItemNum = (int)obj;
				}
				if (obj2 != null)
				{
					reference2.m_fProb = (float)obj2;
				}
			}
			else if (type == typeof(AWARD_MONSTERS_SUMMONED))
			{
				ref MONSTERS_SUMMONED reference3 = ref ((AWARD_MONSTERS_SUMMONED)oParent).m_Monsters[a];
				if (new_id > -1)
				{
					reference3.m_ulMonsterTemplId = new_id;
				}
				if (obj != null)
				{
					reference3.m_ulMonsterNum = (int)obj;
				}
				if (obj2 != null)
				{
					reference3.m_fSummonProb = (float)obj2;
				}
			}
			else if (type == typeof(TITLE_AWARD[]))
			{
				TITLE_AWARD[] array = (TITLE_AWARD[])oParent;
				if (new_id > -1)
				{
					array[a].m_ulTitleID = new_id;
				}
			}
			else if (type == typeof(MONSTER_WANTED[]))
			{
				ref MONSTER_WANTED reference4 = ref ((MONSTER_WANTED[])oParent)[a];
				ReferenceSubType subType = RefType.SubType;
				if (subType == ReferenceSubType.TASKS_MONSTER_WANTED_MONSTERS)
				{
					if (new_id > -1)
					{
						reference4.m_ulMonsterTemplId = new_id;
					}
					if (obj == null)
					{
						goto IL_0507;
					}
					reference4.m_ulMonsterNum = (int)obj;
				}
				else if (subType == ReferenceSubType.TASKS_MONSTER_WANTED_ITEMS)
				{
					if (new_id > -1)
					{
						reference4.m_ulDropItemId = new_id;
					}
					if (obj == null)
					{
						goto IL_0507;
					}
					reference4.m_ulDropItemCount = (int)obj;
				}
			}
			else if (type == typeof(MONSTERS_CONTRIB[]))
			{
				MONSTERS_CONTRIB[] array2 = (MONSTERS_CONTRIB[])oParent;
				if (new_id > -1)
				{
					array2[a].m_ulMonsterTemplId = new_id;
				}
			}
			else if (type == typeof(PLAYER_WANTED[]))
			{
				ref PLAYER_WANTED reference5 = ref ((PLAYER_WANTED[])oParent)[a];
				if (new_id > -1)
				{
					reference5.m_ulDropItemId = new_id;
				}
				if (obj == null)
				{
					goto IL_0507;
				}
				reference5.m_ulDropItemCount = (int)obj;
			}
			else if (type == typeof(HOME_ITEM_WANTED[]))
			{
				ref HOME_ITEM_WANTED reference6 = ref ((HOME_ITEM_WANTED[])oParent)[a];
				if (new_id > -1)
				{
					reference6.m_ulHomeItemTid = new_id;
				}
				if (obj == null)
				{
					goto IL_0507;
				}
				reference6.m_ulHomeItemCount = (int)obj;
			}
			else if (type == typeof(AWARD_PQ_RANKING))
			{
				ref RANKING_AWARD reference7 = ref ((AWARD_PQ_RANKING)oParent).m_RankingAward[a];
				if (new_id > -1)
				{
					reference7.m_ulAwardItemId = new_id;
				}
				if (obj == null)
				{
					goto IL_0507;
				}
				reference7.m_ulAwardItemNum = (int)obj;
			}
			else if (type == typeof(int[]))
			{
				int[] array3 = (int[])oParent;
				if (new_id > -1)
				{
					array3[a] = new_id;
				}
			}
			else
			{
				MessageBox.Show("Unknown parent type:\n" + type.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			if (obj != null)
			{
				reference.extra_value1 = obj;
			}
			goto IL_0507;
		}
		switch (RefType.SubType)
		{
		default:
			switch (rEFERENCE_ENTRY.indices.a)
			{
			case 16777201:
				value.m_AwByItems_S.m_ulItemId = new_id;
				break;
			case 16777202:
				value.m_AwByItems_F.m_ulItemId = new_id;
				break;
			}
			break;
		case ReferenceSubType.TASKS_TM_BIND_CARRTER_ID:
			value.m_ulBindOnCarrierId = new_id;
			break;
		case ReferenceSubType.TASKS_AWARD_NPC:
			value.m_ulAwardNPC = new_id;
			break;
		case ReferenceSubType.TASKS_DELV_NPC:
			value.m_ulDelvNPC = new_id;
			break;
		}
		goto IL_051e;
		IL_0507:
		if (obj2 != null)
		{
			reference.extra_value2 = obj2;
		}
		goto IL_051e;
		IL_051e:
		FileChanged = true;
		return true;
	}

	public ATaskTempl[] GetAllQuests()
	{
		IDictionary<int, ATaskTempl> dictionary = quests;
		if (dictionary == null)
		{
			return null;
		}
		ATaskTempl[] array = new ATaskTempl[dictionary.Count];
		quests.Values.CopyTo(array, 0);
		GC.KeepAlive(this);
		return array;
	}

	public int GetFreeID()
	{
		ATaskTempl[] questsArray = QuestsArray;
		int num = (int)((nint)questsArray.LongLength - 1);
		int iD = questsArray[num].ID;
		int num2 = ((QuestsArray[0].ID <= iD) ? QuestsArray[num].ID : QuestsArray[0].ID) + 1;
		if (!IsFreeID(QuestsArray, num2))
		{
			do
			{
				num2++;
			}
			while (!IsFreeID(QuestsArray, num2));
		}
		return num2;
	}

	public ATaskTempl GetQuest(int id)
	{
		ATaskTempl value = null;
		quests?.TryGetValue(id, out value);
		GC.KeepAlive(this);
		return value;
	}

	public QUEST_INFO GetQuestInfo(int id)
	{
		ATaskTempl value = null;
		IDictionary<int, ATaskTempl> dictionary = quests;
		if (dictionary != null && dictionary.TryGetValue(id, out value))
		{
			QUEST_INFO questInfo = GetQuestInfo(value, version, addSubQuestText: true);
			GC.KeepAlive(this);
			return questInfo;
		}
		GC.KeepAlive(this);
		return null;
	}

	public string GetTaskName(int id)
	{
		if (id == 0)
		{
			return "...";
		}
		QUEST_INFO value = null;
		IDictionary<int, QUEST_INFO> dictionary = infos;
		if (dictionary != null && !dictionary.TryGetValue(id, out value))
		{
			value = GetQuestInfo(id);
		}
		if (value != null)
		{
			return value.name;
		}
		object[] vars = new object[1] { id };
		string result = TextStorage.TEXTS._GetText(901, 0, vars);
		GC.KeepAlive(this);
		return result;
	}

	public QUEST_INFO[] GetTasksInfo()
	{
		IDictionary<int, ATaskTempl> dictionary = quests;
		if (dictionary == null)
		{
			return null;
		}
		QUEST_INFO[] questsInfo = QuestsInfo;
		if (questsInfo != null)
		{
			return questsInfo;
		}
		QuestsInfo = new QUEST_INFO[dictionary.Count];
		infos = new Dictionary<int, QUEST_INFO>(quests.Count);
		int num = 0;
		foreach (KeyValuePair<int, ATaskTempl> quest in quests)
		{
			ValueType valueType = quest;
			ATaskTempl value = ((KeyValuePair<int, ATaskTempl>)(object)valueType).Value;
			QUEST_INFO questInfo = GetQuestInfo(value, version, addSubQuestText: true);
			QuestsInfo[num] = questInfo;
			num++;
			infos.Add(((KeyValuePair<int, ATaskTempl>)(object)valueType).Key, questInfo);
		}
		GC.KeepAlive(this);
		return QuestsInfo;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFileChanged()
	{
		int num = ((FileLoaded && quests != null && (FileChanged || IsFileOnDiscChanged())) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFileOnDiscChanged()
	{
		int num;
		if (FileLoaded && quests != null)
		{
			DateTime lastWriteTime = File.GetLastWriteTime(FileName);
			if (!TimeChange.Equals(lastWriteTime))
			{
				num = 1;
				goto IL_0043;
			}
		}
		num = 0;
		goto IL_0043;
		IL_0043:
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(ATaskTempl[] quests, int id)
	{
		int num = 0;
		if (0 < (nint)quests.LongLength)
		{
			do
			{
				if (quests[num].ID != id)
				{
					if (quests[num].pSub == null || (nint)quests[num].pSub.LongLength <= 0 || IsFreeID(quests[num].pSub, id))
					{
						num++;
						continue;
					}
					return false;
				}
				return false;
			}
			while (num < (nint)quests.LongLength);
		}
		GC.KeepAlive(this);
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(int id)
	{
		return IsFreeID(QuestsArray, id);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsQuestExist(int id)
	{
		IDictionary<int, ATaskTempl> dictionary = quests;
		int num = ((dictionary != null && dictionary.ContainsKey(id)) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public void JoinTasks(string Tasks2FN, [MarshalAs(UnmanagedType.U1)] bool bAddNew, [MarshalAs(UnmanagedType.U1)] bool bReplaceClassMask, [MarshalAs(UnmanagedType.U1)] bool bReplaceType)
	{
		TASKS tASKS = new TASKS(Tasks2FN);
		int num = (int)((nint)tASKS.QuestsArray.LongLength - 1);
		if (num >= 0)
		{
			do
			{
				ATaskTempl aTaskTempl = tASKS.QuestsArray[num];
				int num2 = 0;
				ATaskTempl[] questsArray = QuestsArray;
				if (0 < (nint)questsArray.LongLength)
				{
					while (questsArray[num2].ID != aTaskTempl.ID)
					{
						num2++;
						questsArray = QuestsArray;
						if (num2 < (nint)questsArray.LongLength)
						{
							continue;
						}
						goto IL_00ee;
					}
					if (num2 > -1)
					{
						ATaskTempl aTaskTempl2 = QuestsArray[num2];
						if (bReplaceClassMask)
						{
							aTaskTempl2.m_Occupations = aTaskTempl.m_Occupations;
							aTaskTempl2.m_ulOccupations = aTaskTempl.m_ulOccupations;
						}
						if (bReplaceType)
						{
							aTaskTempl2.m_ulType = aTaskTempl.m_ulType;
						}
						goto IL_00e7;
					}
				}
				goto IL_00ee;
				IL_00e7:
				num--;
				continue;
				IL_00ee:
				if (bAddNew)
				{
					global::RSGlobal.RSGlobal.AddElementToArray(ref QuestsArray, aTaskTempl, bToBegin: true);
				}
				goto IL_00e7;
			}
			while (num >= 0);
		}
		Save();
	}

	public void Save()
	{
		try
		{
			string fileName = FileName;
			CStorage.CreateBackup(fileName);
			FileStream fileStream = new FileStream(FileName, FileMode.Create, FileAccess.Write);
			BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			binaryWriter.Write(TimeStamp);
			if (bReplaceVersion)
			{
				version = 123;
			}
			binaryWriter.Write(version);
			if (bReplaceVersion)
			{
				version = 102;
			}
			binaryWriter.Write(QuestsArray.Length);
			int num = QuestsArray.Length;
			int[] array = new int[num];
			binaryWriter.Write(new byte[num << 2]);
			for (int i = 0; i < (nint)QuestsArray.LongLength; i++)
			{
				int num2 = (int)binaryWriter.BaseStream.Position;
				array[i] = num2;
				QuestsArray[i].Write(version, binaryWriter);
			}
			if (version >= 223)
			{
				binaryWriter.BaseStream.Position = 16L;
			}
			else
			{
				binaryWriter.BaseStream.Position = 12L;
			}
			for (int j = 0; j < (nint)array.LongLength; j++)
			{
				binaryWriter.Write(array[j]);
			}
			binaryWriter.Close();
			fileStream.Close();
			FileChanged = false;
			DateTime lastWriteTime = File.GetLastWriteTime(FileName);
			TimeChange = lastWriteTime;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message);
		}
		GC.KeepAlive(this);
	}

	public void UpdateTasksDict()
	{
		quests = new Dictionary<int, ATaskTempl>(Count);
		int num = 0;
		if (0 < (nint)QuestsArray.LongLength)
		{
			do
			{
				ATaskTempl aTaskTempl = QuestsArray[num];
				if (!quests.ContainsKey(aTaskTempl.ID))
				{
					quests.Add(aTaskTempl.ID, aTaskTempl);
				}
				TryAddSubquests(aTaskTempl.pSub);
				num++;
			}
			while (num < (nint)QuestsArray.LongLength);
		}
		GC.KeepAlive(this);
	}

	private static string TranslateToRussian(string taskType)
	{
		return taskType;
	}

	private ATaskTempl[] ReadQuests(int count, BinaryReader br, int version, int[] offsets)
	{
		List<ATaskTempl> list = new List<ATaskTempl>(count);
		quests = new Dictionary<int, ATaskTempl>(count);
		int num = 0;
		if (0 < count)
		{
			do
			{
				try
				{
					int num2 = offsets[num];
					if (num2 < 0 || num2 >= br.BaseStream.Length)
					{
						num++;
						continue;
					}
					ATaskTempl aTaskTempl = new ATaskTempl(version, br, num2);
					list.Add(aTaskTempl);
					if (!quests.ContainsKey(aTaskTempl.ID))
					{
						quests.Add(aTaskTempl.ID, aTaskTempl);
					}
					TryAddSubquests(aTaskTempl.pSub);
				}
				catch (Exception)
				{
					num++;
					continue;
				}
				num++;
			}
			while (num < count);
		}
		GC.KeepAlive(this);
		return list.ToArray();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool TryAddSubquests(ATaskTempl[] pSub)
	{
		if (pSub != null)
		{
			int num = pSub.Length;
			if (num > 0)
			{
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						try
						{
							ATaskTempl aTaskTempl = pSub[num2];
							if (aTaskTempl == null)
							{
								num2++;
								continue;
							}
							if (!quests.ContainsKey(aTaskTempl.ID))
							{
								quests.Add(aTaskTempl.ID, aTaskTempl);
							}
							TryAddSubquests(aTaskTempl.pSub);
						}
						catch (Exception)
						{
							num2++;
							continue;
						}
						num2++;
					}
					while (num2 < (nint)pSub.LongLength);
				}
				GC.KeepAlive(this);
				return true;
			}
		}
		return false;
	}
}
