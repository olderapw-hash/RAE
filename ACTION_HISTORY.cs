#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Windows.Forms;
using RAE;
using RSGlobal;

[Serializable]
public class ACTION_HISTORY
{
	public readonly int ClassVersion = 1;

	[NonSerialized]
	public bool antirecurse = false;

	[NonSerialized]
	public ITEM_EXT_COLOR Colors;

	[NonSerialized]
	public int ConversationListIndex;

	public uint Count;

	[NonSerialized]
	public CommonStorage CStorage;

	public int CurrentStageIndex;

	[NonSerialized]
	public ITEM_EXT_DESC Descriptions;

	public string ElementsFileName;

	[NonSerialized]
	public string FileName;

	[NonSerialized]
	public List<string> FileNames;

	public List<HISTORYSTAGE> History;

	[NonSerialized]
	public bool IsStageComplete;

	[NonSerialized]
	public bool IsSubStagesComplete = true;

	public uint LastStageID;

	[NonSerialized]
	public eList[] Lists;

	public int PrevStageIndex;

	public int SavedStage = -1;

	[NonSerialized]
	public Thread SaveHistoryThread;

	[NonSerialized]
	public HISTORYSTAGE Stage;

	[NonSerialized]
	public string UniqueID;

	[NonSerialized]
	public int UserIndex;

	public List<string> Users;

	public HISTORYSTAGE this[int index]
	{
		get
		{
			HISTORYSTAGE result = History[index];
			GC.KeepAlive(this);
			return result;
		}
	}

	public ACTION_HISTORY()
	{
		CurrentStageIndex = -1;
		PrevStageIndex = -1;
		SavedStage = -1;
		History = new List<HISTORYSTAGE>(1024);
		(Users = new List<string>()).Add(CommonStorage.License.UserName);
		UserIndex = 0;
	}

	public static string GetItemsNames(eList list, int[] itemsindices)
	{
		string result = "";
		if (itemsindices != null)
		{
			int num = itemsindices.Length;
			if (itemsindices[0] < list.ItemCount)
			{
				int num2 = itemsindices[num - 1];
				if (num2 < list.ItemCount)
				{
					switch (num)
					{
					case 1:
						result = list.GetParsedItemName(itemsindices[0]);
						break;
					case 2:
					{
						int e2 = itemsindices[1];
						string text2 = ", ";
						int e3 = itemsindices[0];
						result = string.Concat(list.GetParsedItemName(e3) + text2, list.GetParsedItemName(e2));
						break;
					}
					default:
					{
						string text = " ... ";
						int e = itemsindices[0];
						result = string.Concat(list.GetParsedItemName(e) + text, list.GetParsedItemName(num2));
						break;
					}
					}
				}
			}
		}
		return result;
	}

	public static ACTION_HISTORY LoadHistory(CommonStorage CStorage, ref eList[] Lists, int ConversationListIndex, ITEM_EXT_DESC Descriptions, ITEM_EXT_COLOR Colors, string UniqueID, string ElementsFileName, int RealTimeStamp, ref bool IsElementsUnsaved)
	{
		ACTION_HISTORY aCTION_HISTORY = null;
		string text = ".udeah";
		string text2 = "\\ActionHistory\\";
		string text3 = string.Concat(string.Concat(Application.StartupPath + text2, UniqueID), text);
		if (LICENSE_INFO.Info.LicenseType >= LICENSE_TYPE.STANDART && CommonStorage.Params.SaveActionsHistory && File.Exists(text3))
		{
			try
			{
				FileStream fileStream = new FileStream(text3, FileMode.Open);
				if (fileStream.Length > 0)
				{
					aCTION_HISTORY = new BinaryFormatter().Deserialize(fileStream) as ACTION_HISTORY;
					int currentStageIndex = aCTION_HISTORY.CurrentStageIndex;
					int num = ((aCTION_HISTORY.GetSavedStageIndex((uint)RealTimeStamp) != currentStageIndex && 0 == 0) ? 1 : 0);
					IsElementsUnsaved = (byte)num != 0;
					ACTION_HISTORY aCTION_HISTORY2 = aCTION_HISTORY;
					aCTION_HISTORY2.CurrentStageIndex = aCTION_HISTORY2.SavedStage;
					if (aCTION_HISTORY.CurrentStageIndex >= aCTION_HISTORY.History.Count)
					{
						ACTION_HISTORY aCTION_HISTORY3 = aCTION_HISTORY;
						aCTION_HISTORY3.CurrentStageIndex = aCTION_HISTORY3.History.Count - 1;
					}
					int currentStageIndex2 = aCTION_HISTORY.CurrentStageIndex;
					if (currentStageIndex2 > -1)
					{
						ACTION_HISTORY aCTION_HISTORY4 = aCTION_HISTORY;
						aCTION_HISTORY4.Stage = aCTION_HISTORY4[currentStageIndex2];
					}
					aCTION_HISTORY.PrevStageIndex = -2;
					if (!aCTION_HISTORY.Users.Contains(CommonStorage.License.UserName))
					{
						aCTION_HISTORY.Users.Add(CommonStorage.License.UserName);
					}
					ACTION_HISTORY aCTION_HISTORY5 = aCTION_HISTORY;
					aCTION_HISTORY5.UserIndex = aCTION_HISTORY5.Users.IndexOf(CommonStorage.License.UserName);
				}
				fileStream.Close();
			}
			catch (Exception ex)
			{
				object[] vars = new object[2] { ex.Message, text3 };
				TextStorage.TEXTS.ShowMessage(500, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
		}
		if (aCTION_HISTORY == null || aCTION_HISTORY.History == null)
		{
			aCTION_HISTORY = new ACTION_HISTORY();
		}
		aCTION_HISTORY.IsStageComplete = true;
		aCTION_HISTORY.FileName = text3;
		aCTION_HISTORY.UniqueID = UniqueID;
		aCTION_HISTORY.CStorage = CStorage;
		aCTION_HISTORY.Lists = Lists;
		aCTION_HISTORY.ConversationListIndex = ConversationListIndex;
		aCTION_HISTORY.Descriptions = Descriptions;
		aCTION_HISTORY.Colors = Colors;
		aCTION_HISTORY.ElementsFileName = ElementsFileName;
		return aCTION_HISTORY;
	}

	public static void SaveHistoryAsync(object data)
	{
		if (RAE.RSGlobal.antirecurse_SaveHistoryAsync)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_SaveHistoryAsync = true;
		ACTION_HISTORY aCTION_HISTORY = (ACTION_HISTORY)data;
		string text = aCTION_HISTORY.FileName + ".new";
		FileStream fileStream = null;
		bool flag = false;
		try
		{
			global::RSGlobal.RSGlobal.DeleteIfExists(text);
			string text2 = "\\ActionHistory";
			if (!Directory.Exists(Application.StartupPath + text2))
			{
				string text3 = "\\ActionHistory";
				Directory.CreateDirectory(Application.StartupPath + text3);
			}
			fileStream = new FileStream(text, FileMode.Create);
			new BinaryFormatter().Serialize(fileStream, aCTION_HISTORY);
			flag = true;
		}
		catch (Exception ex)
		{
			if (ex.GetType() != typeof(ThreadAbortException))
			{
				RAE.RSGlobal.ShowHandledException(ex);
			}
		}
		finally
		{
			fileStream?.Close();
			if (flag)
			{
				File.Copy(text, aCTION_HISTORY.FileName, overwrite: true);
			}
			global::RSGlobal.RSGlobal.DeleteIfExists(text);
			RAE.RSGlobal.antirecurse_SaveHistoryAsync = false;
		}
	}

	public HISTORYSTAGE ApplyStage(int StageIndex, [MarshalAs(UnmanagedType.U1)] bool IsRedo)
	{
		HISTORYSTAGE hISTORYSTAGE = History[StageIndex];
		if (IsRedo)
		{
			RedoStage(hISTORYSTAGE);
		}
		else
		{
			UndoStage(hISTORYSTAGE);
		}
		return hISTORYSTAGE;
	}

	public HISTORYSTAGE ApplySubstage(int StageIndex, int SubstageIndex, [MarshalAs(UnmanagedType.U1)] bool IsRedo)
	{
		if (StageIndex < 0 || StageIndex >= History.Count)
		{
			return null;
		}
		List<HISTORYSTAGE> substages = GetSubstages(StageIndex);
		if (substages == null || SubstageIndex < 0 || SubstageIndex >= substages.Count)
		{
			return null;
		}
		HISTORYSTAGE hISTORYSTAGE = substages[SubstageIndex];
		if (IsRedo)
		{
			RedoStage(hISTORYSTAGE);
		}
		else
		{
			UndoStage(hISTORYSTAGE);
		}
		return hISTORYSTAGE;
	}

	public void CancelLastStage([MarshalAs(UnmanagedType.U1)] bool cancelSuperStage)
	{
		List<HISTORYSTAGE> history = History;
		if (history == null)
		{
			return;
		}
		if (Stage != null && history.Count != 0)
		{
			bool flag = History[CurrentStageIndex].action == (AH_ACTIONS)8;
			bool flag2 = flag;
			if (flag && History[CurrentStageIndex].SubStages.Count > 0 && !cancelSuperStage)
			{
				HISTORYSTAGE stage = Stage;
				History[CurrentStageIndex].SubStages.Remove(stage);
				Stage = History[CurrentStageIndex];
				IsStageComplete = true;
				return;
			}
			History.RemoveAt(CurrentStageIndex);
			int num = --CurrentStageIndex;
			if (num > -1)
			{
				Stage = History[num];
			}
			else
			{
				Stage = null;
			}
			IsStageComplete = true;
			if (flag2)
			{
				IsSubStagesComplete = true;
			}
			SaveHistory(bAsync: true);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public void CancelLastStage()
	{
		CancelLastStage(cancelSuperStage: false);
	}

	public void CheckAndSetItemsIdsHash(ref HISTORYSTAGE Stage)
	{
		HISTORYSTAGE hISTORYSTAGE = Stage;
		if (hISTORYSTAGE.itemsindices != null && hISTORYSTAGE.Items.ListAndIdHashes == null)
		{
			ref HashSet<LISTandID> listAndIdHashes = ref Stage.Items.ListAndIdHashes;
			listAndIdHashes = new HashSet<LISTandID>();
			ref HashSet<LISTandID> listAndIdHashes2 = ref Stage.Items.ListAndIdHashes;
			ref int l = ref Stage.l;
			int count = Lists[l].IDs.Count;
			int[] itemsindices = Stage.itemsindices;
			int num = 0;
			if (0 < (nint)itemsindices.LongLength)
			{
				LISTandID item = default(LISTandID);
				do
				{
					int num2 = itemsindices[num];
					if (num2 < count)
					{
						int num3 = Lists[l].getid(num2);
						item.l = l;
						num3 = ((num3 > 1000000) ? 100000 : num3);
						item.id = num3;
						if (!listAndIdHashes2.Contains(item))
						{
							listAndIdHashes2.Add(item);
						}
					}
					num++;
				}
				while (num < (nint)itemsindices.LongLength);
			}
		}
		GC.KeepAlive(this);
	}

	public void Complete()
	{
		if (IsStageComplete)
		{
			return;
		}
		HISTORYSTAGE stage = Stage;
		int l = stage.l;
		if (stage.action != (AH_ACTIONS)4)
		{
			CheckAndSetItemsIdsHash(ref Stage);
		}
		HISTORYSTAGE stage2 = Stage;
		switch (stage2.action)
		{
		case AH_ACTIONS.Add:
		{
			ref int[] itemsindices = ref stage2.itemsindices;
			ref int[] fieldsindices = ref stage2.fieldsindices;
			stage2.values_new = new object[(nint)itemsindices.LongLength][];
			int num4 = 0;
			if (0 >= (nint)itemsindices.LongLength)
			{
				break;
			}
			int num5 = fieldsindices.Length;
			do
			{
				Stage.values_new[num4] = new object[num5];
				int num6 = itemsindices[num4];
				int num7 = 0;
				int[] array = fieldsindices;
				num5 = array.Length;
				if (0 < num5)
				{
					do
					{
						Stage.values_new[num4][num7] = Lists[l].elementValues[num6][array[num7]];
						num7++;
						array = fieldsindices;
						num5 = array.Length;
					}
					while (num7 < num5);
				}
				num4++;
			}
			while (num4 < (nint)itemsindices.LongLength);
			break;
		}
		case AH_ACTIONS.Update:
		{
			Lists[l].bItemsOrderingChanged = true;
			HISTORYSTAGE stage3 = Stage;
			ref int[] itemsindices2 = ref stage3.itemsindices;
			stage3.values_new = new object[(nint)itemsindices2.LongLength][];
			int num8 = 0;
			int[] array2 = itemsindices2;
			if (0 < (nint)array2.LongLength)
			{
				do
				{
					int num9 = array2[num8];
					Stage.values_new[num8] = new object[(nint)Lists[l].elementValues[num9].LongLength];
					Lists[l].elementValues[num9].CopyTo(Stage.values_new[num8], 0);
					num8++;
					array2 = itemsindices2;
				}
				while (num8 < (nint)array2.LongLength);
			}
			break;
		}
		case (AH_ACTIONS)4:
			Lists[l].bItemsOrderingChanged = true;
			break;
		case (AH_ACTIONS)5:
			if (!SaveStageLists(stage2.GetStageRedoFileName()))
			{
				CancelLastStage(cancelSuperStage: false);
			}
			break;
		case (AH_ACTIONS)6:
			Stage.color_new = Colors.Get(stage2.IDs[0]);
			break;
		case (AH_ACTIONS)7:
		{
			stage2.descriptions_new = new string[(nint)stage2.IDs.LongLength];
			int num3 = 0;
			if (0 < (nint)Stage.IDs.LongLength)
			{
				do
				{
					Stage.descriptions_new[num3] = Descriptions.GetClean(Stage.IDs[num3]);
					num3++;
				}
				while (num3 < (nint)Stage.IDs.LongLength);
			}
			break;
		}
		case AH_ACTIONS.Remove:
		case (AH_ACTIONS)9:
		{
			ITEMS_COLLECTION items = stage2.Items;
			int count = items.Count;
			Stage.values_new = new object[count][];
			int num = 0;
			if (0 < items.Count)
			{
				do
				{
					vITEMPOS vITEMPOS2 = items.ItemsList[num];
					int e = vITEMPOS2.e;
					int l2 = vITEMPOS2.l;
					Stage.values_new[num] = global::RSGlobal.RSGlobal.CloneArray(Lists[l2].elementValues[e]);
					num++;
				}
				while (num < items.Count);
			}
			if (items.bChangeDesc && Descriptions.FileLoaded)
			{
				int count2 = items.Count;
				Stage.descriptions_new = new string[count2];
				int num2 = 0;
				HashSet<LISTandID>.Enumerator enumerator = items.ListAndIdHashes.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						LISTandID current = enumerator.Current;
						if (Lists[current.l].bMatters)
						{
							string clean = Descriptions.GetClean(current.id);
							Stage.descriptions_new[num2] = clean;
						}
						num2++;
					}
					while (enumerator.MoveNext());
				}
			}
			if (Stage.IsMoveItems)
			{
				Lists[l].bItemsOrderingChanged = true;
			}
			break;
		}
		}
		IsStageComplete = true;
		HISTORYSTAGE stage4 = Stage;
		if (stage4 != null)
		{
			if (!stage4.IsSubStage)
			{
				SaveHistory(bAsync: true);
			}
			if (History[CurrentStageIndex].action == (AH_ACTIONS)8)
			{
				Stage = History[CurrentStageIndex];
			}
		}
		GC.KeepAlive(this);
	}

	public void ElementsSaved(string BackupFileName, uint TimeStamp, [MarshalAs(UnmanagedType.U1)] bool bSaveAsync)
	{
		SavedStage = CurrentStageIndex;
		HISTORYSTAGE stage = Stage;
		if (stage != null)
		{
			stage.BackupFileName = BackupFileName;
			if (Stage.SavedTimeStamps == null)
			{
				Stage.SavedTimeStamps = new HashSet<uint>();
			}
			Stage.SavedTimeStamps.Add(TimeStamp);
		}
		SaveHistory(bSaveAsync);
	}

	public string GetCaption(int StageIndex, int SubStageIndex, [MarshalAs(UnmanagedType.U1)] bool bSetDate)
	{
		string text;
		HISTORYSTAGE hISTORYSTAGE;
		if (StageIndex < History.Count && StageIndex >= 0)
		{
			text = "";
			hISTORYSTAGE = ((SubStageIndex <= -1) ? History[StageIndex] : History[StageIndex].SubStages[SubStageIndex]);
			string customCaption = hISTORYSTAGE.CustomCaption;
			if (customCaption != null)
			{
				text = customCaption;
			}
			else
			{
				string cachedCaption = hISTORYSTAGE.CachedCaption;
				if (cachedCaption != null && hISTORYSTAGE.CaptionLang == CommonStorage.Texts.LangIndex)
				{
					text = cachedCaption;
				}
				else
				{
					int captionIndex = hISTORYSTAGE.CaptionIndex;
					if (captionIndex > 0)
					{
						object[] captionVars = hISTORYSTAGE.CaptionVars;
						if (captionVars != null || hISTORYSTAGE.action == (AH_ACTIONS)8)
						{
							object[] vars = captionVars;
							if (captionIndex == 856)
							{
								vars = new object[2]
								{
									captionVars[0],
									GetItemsNames(Lists[hISTORYSTAGE.l], hISTORYSTAGE.itemsindices)
								};
							}
							int captionIndex2 = hISTORYSTAGE.CaptionIndex;
							text = TextStorage.TEXTS._GetText(captionIndex2, 0, vars);
							goto IL_0490;
						}
					}
					ref eList reference = ref Lists[hISTORYSTAGE.l];
					string text2 = null;
					AH_ACTIONS action = hISTORYSTAGE.action;
					if (action != (AH_ACTIONS)7 && action != (AH_ACTIONS)6)
					{
						text2 = GetItemsNames(hISTORYSTAGE.Items);
					}
					string text3 = null;
					int[] iDs = hISTORYSTAGE.IDs;
					if (iDs != null)
					{
						switch (iDs.Length)
						{
						case 1:
						{
							int num5 = iDs[0];
							text3 = num5.ToString();
							break;
						}
						case 2:
						{
							int num3 = iDs[1];
							int num4 = iDs[0];
							string text5 = ", ";
							text3 = string.Concat(num4 + text5, num3.ToString());
							break;
						}
						default:
						{
							int num = iDs[(nint)iDs.LongLength - 1];
							int num2 = iDs[0];
							string text4 = " ... ";
							text3 = string.Concat(num2 + text4, num.ToString());
							break;
						}
						}
					}
					switch (hISTORYSTAGE.action)
					{
					case AH_ACTIONS.Add:
					{
						int[] fieldsindices = hISTORYSTAGE.fieldsindices;
						int num6 = fieldsindices.Length;
						string text6;
						switch (num6)
						{
						case 1:
						{
							int f5 = fieldsindices[0];
							eList eList6 = reference;
							bool bTranslationExist5 = false;
							text6 = eList6.GetFieldName(f5, ref bTranslationExist5);
							break;
						}
						case 2:
						{
							int f3 = fieldsindices[1];
							eList eList4 = reference;
							bool bTranslationExist3 = false;
							string fieldName2 = eList4.GetFieldName(f3, ref bTranslationExist3);
							int f4 = fieldsindices[0];
							eList eList5 = reference;
							bool bTranslationExist4 = false;
							text6 = string.Concat(eList5.GetFieldName(f4, ref bTranslationExist4) + ", ", fieldName2);
							break;
						}
						default:
						{
							int f = fieldsindices[num6 - 1];
							eList eList2 = reference;
							bool bTranslationExist = false;
							string fieldName = eList2.GetFieldName(f, ref bTranslationExist);
							int f2 = fieldsindices[0];
							eList eList3 = reference;
							bool bTranslationExist2 = false;
							text6 = string.Concat(eList3.GetFieldName(f2, ref bTranslationExist2) + " ... ", fieldName);
							break;
						}
						}
						int captionIndex3 = hISTORYSTAGE.CaptionIndex;
						captionIndex3 = ((captionIndex3 <= 0) ? 136 : captionIndex3);
						object[] vars5 = new object[2] { text2, text6 };
						text = TextStorage.TEXTS._GetText(captionIndex3, 0, vars5);
						break;
					}
					case AH_ACTIONS.Update:
					{
						object[] vars4 = new object[1] { text2 };
						text = TextStorage.TEXTS._GetText(136, 2, vars4);
						break;
					}
					case (AH_ACTIONS)4:
					{
						object[] vars8 = new object[1] { text2 };
						text = TextStorage.TEXTS._GetText(136, 3, vars8);
						break;
					}
					case (AH_ACTIONS)6:
					{
						object[] vars7 = new object[1] { text3 };
						text = TextStorage.TEXTS._GetText(136, 4, vars7);
						break;
					}
					case (AH_ACTIONS)7:
					{
						object[] vars6 = new object[1] { text3 };
						text = TextStorage.TEXTS._GetText(136, 5, vars6);
						break;
					}
					case AH_ACTIONS.Remove:
					case (AH_ACTIONS)9:
						if (hISTORYSTAGE.IsMoveItems)
						{
							object[] vars2 = new object[1] { text2 };
							text = TextStorage.TEXTS._GetText(136, 6, vars2);
						}
						else
						{
							object[] vars3 = new object[1] { text2 };
							text = TextStorage.TEXTS._GetText(136, 1, vars3);
						}
						break;
					}
				}
			}
			goto IL_0490;
		}
		int num7 = StageIndex;
		string result = "INCORRECT STAGE INDEX: " + num7;
		GC.KeepAlive(this);
		return result;
		IL_0490:
		hISTORYSTAGE.CachedCaption = text;
		hISTORYSTAGE.CaptionLang = CommonStorage.Texts.LangIndex;
		if (bSetDate)
		{
			uint timeStamp = hISTORYSTAGE.TimeStamp;
			if (timeStamp != 0)
			{
				DateTime dateTime = global::RSGlobal.RSGlobal.Timestamp2DateTime(timeStamp).ToLocalTime();
				text = ((DateTime.Now.Day - dateTime.Day != 0) ? (dateTime.ToString("[d.MM HH:mm:ss] ") + text) : (dateTime.ToString("[HH:mm:ss] ") + text));
			}
		}
		GC.KeepAlive(this);
		return text;
	}

	public string GetCaption(int StageIndex, [MarshalAs(UnmanagedType.U1)] bool bSetDate)
	{
		return GetCaption(StageIndex, -1, bSetDate);
	}

	public string GetItemsNames(ITEMS_COLLECTION Items)
	{
		string result = "";
		if (Items != null)
		{
			Items.ValidateValues();
			int count = Items.Count;
			if (count == 1)
			{
				vITEMPOS vITEMPOS2 = Items[0];
				vITEMPOS vITEMPOS3 = Items[0];
				int itemCount = Lists[vITEMPOS3.l].ItemCount;
				if (vITEMPOS2.e < itemCount)
				{
					vITEMPOS vITEMPOS4 = Items[0];
					vITEMPOS vITEMPOS5 = Items[0];
					result = Lists[vITEMPOS5.l].GetParsedItemName(vITEMPOS4.e);
					goto IL_0288;
				}
			}
			else if (count == 2)
			{
				vITEMPOS vITEMPOS6 = Items[0];
				vITEMPOS vITEMPOS7 = Items[0];
				int itemCount2 = Lists[vITEMPOS7.l].ItemCount;
				if (vITEMPOS6.e < itemCount2)
				{
					vITEMPOS vITEMPOS8 = Items[1];
					vITEMPOS vITEMPOS9 = Items[1];
					int itemCount3 = Lists[vITEMPOS9.l].ItemCount;
					if (vITEMPOS8.e < itemCount3)
					{
						vITEMPOS vITEMPOS10 = Items[1];
						vITEMPOS vITEMPOS11 = Items[1];
						vITEMPOS vITEMPOS12 = Items[0];
						vITEMPOS vITEMPOS13 = Items[0];
						eList eList2 = Lists[vITEMPOS11.l];
						string text = ", ";
						result = string.Concat(Lists[vITEMPOS13.l].GetParsedItemName(vITEMPOS12.e) + text, eList2.GetParsedItemName(vITEMPOS10.e));
						goto IL_0288;
					}
				}
			}
			vITEMPOS vITEMPOS14 = Items[0];
			vITEMPOS vITEMPOS15 = Items[0];
			int itemCount4 = Lists[vITEMPOS15.l].ItemCount;
			if (vITEMPOS14.e < itemCount4)
			{
				vITEMPOS vITEMPOS16 = Items[count - 1];
				vITEMPOS vITEMPOS17 = Items[count - 1];
				int itemCount5 = Lists[vITEMPOS17.l].ItemCount;
				if (vITEMPOS16.e < itemCount5)
				{
					vITEMPOS vITEMPOS18 = Items[count - 1];
					vITEMPOS vITEMPOS19 = Items[count - 1];
					vITEMPOS vITEMPOS20 = Items[0];
					vITEMPOS vITEMPOS21 = Items[0];
					eList eList3 = Lists[vITEMPOS19.l];
					string text2 = " ... ";
					result = string.Concat(Lists[vITEMPOS21.l].GetParsedItemName(vITEMPOS20.e) + text2, eList3.GetParsedItemName(vITEMPOS18.e));
				}
			}
		}
		goto IL_0288;
		IL_0288:
		GC.KeepAlive(this);
		return result;
	}

	public int GetSavedStageIndex(uint SavedTimeStamp)
	{
		List<HISTORYSTAGE> history = History;
		int result;
		if (history != null && history.Count > 0)
		{
			int num = History.Count - 1;
			if (num >= 0)
			{
				while (History[num].SavedTimeStamps == null || !History[num].SavedTimeStamps.Contains(SavedTimeStamp))
				{
					num--;
					if (num >= 0)
					{
						continue;
					}
					goto IL_00a7;
				}
				result = num;
				SavedStage = num;
				if (num != -1)
				{
					goto IL_00b1;
				}
			}
		}
		goto IL_00a7;
		IL_00a7:
		result = SavedStage;
		goto IL_00b1;
		IL_00b1:
		return result;
	}

	public List<HISTORYSTAGE> GetSubstages(int StageIndex)
	{
		if (StageIndex < 0 || StageIndex >= History.Count)
		{
			throw new ArgumentOutOfRangeException("StageIndex", "O índice está fora do intervalo da lista History.");
		}
		if (History[StageIndex].action != (AH_ACTIONS)8)
		{
			GC.KeepAlive(this);
			return null;
		}
		LoadSubStages(History[StageIndex]);
		List<HISTORYSTAGE> subStages = History[StageIndex].SubStages;
		GC.KeepAlive(this);
		return subStages;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsElementsSaved(uint SavedTimeStamp)
	{
		int currentStageIndex = CurrentStageIndex;
		return GetSavedStageIndex(SavedTimeStamp) == currentStageIndex;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsElementsSaved()
	{
		return IsSaved(FILES_ENUM.ELEMENTS);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldChanged(vITEMPOS item, int f)
	{
		return IsItemChanged(item, f, FILES_ENUM.ELEMENTS);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(ref HISTORYSTAGE stage, ref vITEMPOS item, ref LISTandID item_id, int f, FILES_ENUM CheckFile)
	{
		HISTORYSTAGE hISTORYSTAGE = null;
		int num;
		if (CheckFile == FILES_ENUM.ALL_FILES || CheckFile == FILES_ENUM.ELEMENTS)
		{
			HISTORYSTAGE hISTORYSTAGE2 = stage;
			if (hISTORYSTAGE2.action == (AH_ACTIONS)5)
			{
				if (!hISTORYSTAGE2.IsMoveItems && Array.IndexOf(stage.listsindices, item.l) > -1)
				{
					GC.KeepAlive(this);
					return f == -1;
				}
			}
			else
			{
				if (hISTORYSTAGE2.IsMoveItems)
				{
					return false;
				}
				if (hISTORYSTAGE2.Items != null)
				{
					if (f != -1)
					{
						hISTORYSTAGE2 = stage;
						if (hISTORYSTAGE2.action != AH_ACTIONS.Add || !hISTORYSTAGE2.Items.FieldsHashes.Contains(f))
						{
							num = 0;
							goto IL_00e4;
						}
					}
					num = 1;
					goto IL_00e4;
				}
			}
		}
		goto IL_0176;
		IL_00e4:
		if ((byte)num != 0)
		{
			if (Lists[item.l].bItemsOrderingChanged)
			{
				if (stage.Items.ListAndIdHashes == null)
				{
					CheckAndSetItemsIdsHash(ref stage);
				}
				bool result = stage.Items.ContainsId(item_id);
				GC.KeepAlive(this);
				return result;
			}
			bool result2 = stage.Items.Contains(item);
			GC.KeepAlive(this);
			return result2;
		}
		goto IL_0176;
		IL_0176:
		if ((CheckFile == FILES_ENUM.ALL_FILES || CheckFile == FILES_ENUM.ITEM_EXT_DESC || CheckFile == FILES_ENUM.ITEM_EXT_DESC_AND_ITEM_COLOR) && stage.action == (AH_ACTIONS)7)
		{
			bool result3 = Array.IndexOf(stage.IDs, item_id.id) > -1;
			GC.KeepAlive(this);
			return result3;
		}
		if (CheckFile == FILES_ENUM.ALL_FILES || CheckFile == FILES_ENUM.ITEM_COLOR || CheckFile == FILES_ENUM.ITEM_EXT_DESC_AND_ITEM_COLOR)
		{
			AH_ACTIONS action = stage.action;
			if (action == (AH_ACTIONS)7 || action == (AH_ACTIONS)6)
			{
				bool result4 = Array.IndexOf(stage.IDs, item_id.id) > -1;
				GC.KeepAlive(this);
				return result4;
			}
		}
		List<HISTORYSTAGE> subStages = stage.SubStages;
		if (subStages != null)
		{
			List<HISTORYSTAGE>.Enumerator enumerator = subStages.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					hISTORYSTAGE = enumerator.Current;
					if (IsItemChanged(ref hISTORYSTAGE, ref item, ref item_id, f, CheckFile))
					{
						GC.KeepAlive(this);
						return true;
					}
				}
				while (enumerator.MoveNext());
			}
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(vITEMPOS item, int f, FILES_ENUM CheckFile)
	{
		if (IsStageComplete && !IsSaved(FILES_ENUM.ALL_FILES))
		{
			int num = Lists[item.l].getid(item.e);
			int l = item.l;
			LISTandID lISTandID = new LISTandID
			{
				l = l
			};
			num = ((num > 1000000) ? 100000 : num);
			lISTandID.id = num;
			LISTandID item_id = lISTandID;
			int currentStageIndex = CurrentStageIndex;
			int num2 = currentStageIndex;
			int savedStage = SavedStage;
			int num3 = savedStage;
			int num4 = 1;
			if (currentStageIndex >= savedStage)
			{
				num4 = -num4;
			}
			int num5 = num4;
			num3 = num5 + num3;
			if (num2 >= 0)
			{
				while (num2 != num3 && num2 < History.Count)
				{
					HISTORYSTAGE stage = History[num2];
					if (!IsItemChanged(ref stage, ref item, ref item_id, f, CheckFile))
					{
						num2 = num5 + num2;
						if (num2 < 0)
						{
							break;
						}
						continue;
					}
					return true;
				}
			}
			GC.KeepAlive(this);
			return false;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(vITEMPOS item, FILES_ENUM CheckFile)
	{
		return IsItemChanged(item, -1, CheckFile);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(vITEMPOS item)
	{
		return IsItemChanged(item, -1, FILES_ENUM.ALL_FILES);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsRedoAvailable()
	{
		int num = History.Count - 1;
		bool result = CurrentStageIndex < num;
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsSaved(FILES_ENUM CheckFile)
	{
		int currentStageIndex = CurrentStageIndex;
		if (currentStageIndex < SavedStage)
		{
			return false;
		}
		int num = -1;
		int num2 = currentStageIndex;
		if (num2 >= 0)
		{
			do
			{
				if (num2 < History.Count)
				{
					AH_ACTIONS action = History[num2].action;
					switch (CheckFile)
					{
					case FILES_ENUM.ELEMENTS:
					{
						AH_ACTIONS aH_ACTIONS = action;
						AH_ACTIONS aH_ACTIONS2 = aH_ACTIONS;
						if ((uint)(aH_ACTIONS2 - 1) <= 4u || (uint)(aH_ACTIONS2 - 8) <= 1u)
						{
							num = num2;
						}
						break;
					}
					case FILES_ENUM.ITEM_EXT_DESC:
						if (action == (AH_ACTIONS)7)
						{
							num = num2;
						}
						break;
					case FILES_ENUM.ITEM_COLOR:
						if (action == (AH_ACTIONS)6)
						{
							num = num2;
						}
						break;
					case FILES_ENUM.ITEM_EXT_DESC_AND_ITEM_COLOR:
						if (action == (AH_ACTIONS)7 || action == (AH_ACTIONS)6)
						{
							num = num2;
						}
						break;
					case FILES_ENUM.ALL_FILES:
						num = num2;
						break;
					}
				}
				if (num > -1)
				{
					break;
				}
				num2--;
			}
			while (num2 >= 0);
		}
		GC.KeepAlive(this);
		return (byte)((SavedStage >= num) ? 1 : 0) != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsUndoAvailable()
	{
		return CurrentStageIndex > -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool LoadStageLists(HISTORYSTAGE Stage, string name)
	{
		string text = "\\";
		string uniqueID = UniqueID;
		string text2 = "\\ActionHistory\\";
		string text3 = string.Concat(string.Concat(string.Concat(Application.StartupPath + text2, uniqueID), text), name);
		if (File.Exists(text3))
		{
			BinaryReader binaryReader = null;
			try
			{
				binaryReader = new BinaryReader(new MemoryStream(RSCompression.DecompressDataFast(File.ReadAllBytes(text3))));
				int[] listsindices = Stage.listsindices;
				for (int i = 0; i < (nint)listsindices.LongLength; i++)
				{
					int l = listsindices[i];
					eList.ReadList(binaryReader, l, ref Lists, ConversationListIndex, GAMES.UNKNOWN_GAME, 0);
				}
				binaryReader.Close();
				GC.KeepAlive(this);
				return true;
			}
			catch (Exception)
			{
			}
		}
		object[] vars = new object[1] { text3 };
		TextStorage.TEXTS.ShowMessage(496, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		GC.KeepAlive(this);
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool LoadSubStages(HISTORYSTAGE Stage)
	{
		if (Stage.SubStages != null)
		{
			return true;
		}
		string subStagesFileName = Stage.GetSubStagesFileName();
		string text = "\\";
		string uniqueID = UniqueID;
		string text2 = "\\ActionHistory\\";
		string text3 = string.Concat(string.Concat(string.Concat(Application.StartupPath + text2, uniqueID), text), subStagesFileName);
		if (File.Exists(text3))
		{
			try
			{
				byte[] buffer = RSCompression.DecompressDataFast(File.ReadAllBytes(text3));
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				Stage.SubStages = binaryFormatter.Deserialize(new MemoryStream(buffer)) as List<HISTORYSTAGE>;
			}
			catch (Exception)
			{
			}
		}
		else
		{
			object[] vars = new object[1] { text3 };
			TextStorage.TEXTS.ShowMessage(496, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		}
		GC.KeepAlive(this);
		return Stage.SubStages != null;
	}

	public HISTORYSTAGE Redo()
	{
		if (!IsRedoAvailable())
		{
			return null;
		}
		if (RAE.RSGlobal.antirecurse_Redo)
		{
			return null;
		}
		bool flag = false;
		try
		{
			RAE.RSGlobal.antirecurse_Redo = true;
			int index = ++CurrentStageIndex;
			(Stage = History[index]).IsRedo = true;
			HISTORYSTAGE stage = Stage;
			if (stage.action != (AH_ACTIONS)8)
			{
				RedoStage(stage);
			}
			else if (LoadSubStages(stage))
			{
				for (int i = 0; i < Stage.SubStages.Count; i++)
				{
					RedoStage(Stage.SubStages[i]);
				}
			}
			flag = true;
		}
		catch (Exception e)
		{
			HISTORYSTAGE stage2 = Stage;
			if (stage2 != null)
			{
				EmptyStage(stage2);
				Stage.action = AH_ACTIONS.None;
			}
			CommonStorage.Texts.ShowHandeledException(e, 621, null);
		}
		finally
		{
			RAE.RSGlobal.antirecurse_Redo = false;
		}
		if (flag)
		{
			GC.KeepAlive(this);
			return Stage;
		}
		return null;
	}

	public HISTORYSTAGE Redo(int StageIndex)
	{
		if (antirecurse)
		{
			return null;
		}
		int num = StageIndex - CurrentStageIndex;
		if (num > 1)
		{
			HISTORYSTAGE hISTORYSTAGE = new HISTORYSTAGE((AH_ACTIONS)8);
			hISTORYSTAGE.SubStages = new List<HISTORYSTAGE>(num);
			int num2 = 0;
			if (0 < num)
			{
				do
				{
					hISTORYSTAGE.SubStages.Add(Redo());
					int num3 = num2;
					if (num3 - (int)((uint)num3 / 500u * 500) == 0)
					{
						Application.DoEvents();
					}
					num2++;
				}
				while (num2 < num);
			}
			GC.KeepAlive(this);
			return hISTORYSTAGE;
		}
		return Redo();
	}

	public void RedoStage(HISTORYSTAGE Stage)
	{
		Stage.IsRedo = true;
		switch (Stage.action)
		{
		case AH_ACTIONS.Add:
		{
			int l3 = Stage.l;
			int[] itemsindices2 = Stage.itemsindices;
			int[] fieldsindices = Stage.fieldsindices;
			int num4 = 0;
			if (0 >= (nint)itemsindices2.LongLength)
			{
				break;
			}
			do
			{
				int num5 = itemsindices2[num4];
				int num6 = 0;
				if (0 < (nint)fieldsindices.LongLength)
				{
					do
					{
						object[][] values_new = Stage.values_new;
						if (values_new != null)
						{
							Lists[l3].elementValues[num5][fieldsindices[num6]] = values_new[num4][num6];
						}
						num6++;
					}
					while (num6 < (nint)fieldsindices.LongLength);
				}
				num4++;
			}
			while (num4 < (nint)itemsindices2.LongLength);
			break;
		}
		case AH_ACTIONS.Update:
		{
			int l2 = Stage.l;
			int[] itemsindices = Stage.itemsindices;
			int num3 = 0;
			if (0 < (nint)itemsindices.LongLength)
			{
				do
				{
					Lists[l2].AddItem(itemsindices[num3], Stage.values_new[num3]);
					num3++;
				}
				while (num3 < (nint)itemsindices.LongLength);
			}
			Lists[l2].UpdateIDs();
			break;
		}
		case (AH_ACTIONS)4:
		{
			int l4 = Stage.l;
			int[] itemsindices3 = Stage.itemsindices;
			int num8 = (int)((nint)itemsindices3.LongLength - 1);
			if (num8 >= 0)
			{
				do
				{
					Lists[l4].RemoveItem(itemsindices3[num8]);
					num8--;
				}
				while (num8 >= 0);
			}
			Lists[l4].UpdateIDs();
			break;
		}
		case (AH_ACTIONS)5:
			LoadStageLists(Stage, Stage.GetStageRedoFileName());
			break;
		case (AH_ACTIONS)6:
		{
			ITEM_EXT_COLOR colors = Colors;
			if (colors == null || !colors.FileLoaded)
			{
				break;
			}
			int num7 = 0;
			if (0 < (nint)Stage.IDs.LongLength)
			{
				do
				{
					Colors.Change(Stage.IDs[num7], Stage.color_new);
					num7++;
				}
				while (num7 < (nint)Stage.IDs.LongLength);
			}
			break;
		}
		case (AH_ACTIONS)7:
		{
			ITEM_EXT_DESC descriptions = Descriptions;
			if (descriptions == null || !descriptions.FileLoaded)
			{
				break;
			}
			int num9 = 0;
			if (0 < (nint)Stage.IDs.LongLength)
			{
				do
				{
					Descriptions.Change(Stage.IDs[num9], Stage.descriptions_new[num9]);
					num9++;
				}
				while (num9 < (nint)Stage.IDs.LongLength);
			}
			break;
		}
		case AH_ACTIONS.Remove:
		case (AH_ACTIONS)9:
		{
			ITEMS_COLLECTION items = Stage.Items;
			items.ValidateValues();
			int num = 0;
			if (0 < items.Count)
			{
				do
				{
					vITEMPOS vITEMPOS2 = items.ItemsList[num];
					int e = vITEMPOS2.e;
					int l = vITEMPOS2.l;
					Stage.values_new[num].CopyTo(Lists[l].elementValues[e], 0);
					num++;
				}
				while (num < items.Count);
			}
			if (!items.bChangeDesc || !Descriptions.FileLoaded)
			{
				break;
			}
			int num2 = 0;
			HashSet<LISTandID>.Enumerator enumerator = items.ListAndIdHashes.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				break;
			}
			do
			{
				LISTandID current = enumerator.Current;
				if (Lists[current.l].bMatters)
				{
					string desc = Stage.descriptions_new[num2];
					Descriptions.Change(current.id, desc);
				}
				num2++;
			}
			while (enumerator.MoveNext());
			break;
		}
		}
		GC.KeepAlive(this);
	}

	public void SaveHistory([MarshalAs(UnmanagedType.U1)] bool bAsync)
	{
		if (CommonStorage.Params.SaveActionsHistory)
		{
			Thread saveHistoryThread = SaveHistoryThread;
			if (saveHistoryThread != null && saveHistoryThread.IsAlive && !SaveHistoryThread.Join(9000))
			{
				SaveHistoryThread.Abort();
				global::RSGlobal.RSGlobal.Sleep(500);
			}
			(SaveHistoryThread = new Thread(SaveHistoryAsync)).Start(this);
			if (!bAsync)
			{
				SaveHistoryThread.Join(9000);
			}
			GC.KeepAlive(this);
		}
	}

	public void SaveHistory()
	{
		SaveHistory(bAsync: true);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SaveStageLists(string name)
	{
		string text = "\\ActionHistory";
		if (!Directory.Exists(Application.StartupPath + text))
		{
			string text2 = "\\ActionHistory";
			Directory.CreateDirectory(Application.StartupPath + text2);
		}
		string uniqueID = UniqueID;
		string text3 = "\\ActionHistory\\";
		if (!Directory.Exists(string.Concat(Application.StartupPath + text3, uniqueID)))
		{
			string uniqueID2 = UniqueID;
			string text4 = "\\ActionHistory\\";
			Directory.CreateDirectory(string.Concat(Application.StartupPath + text4, uniqueID2));
		}
		string text5 = "\\";
		string uniqueID3 = UniqueID;
		string text6 = "\\ActionHistory\\";
		string path = string.Concat(string.Concat(string.Concat(Application.StartupPath + text6, uniqueID3), text5), name);
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		try
		{
			int[] listsindices = Stage.listsindices;
			for (int i = 0; i < (nint)listsindices.LongLength; i++)
			{
				int l = listsindices[i];
				eList.WriteList(binaryWriter, l, ref Lists, ConversationListIndex, GAMES.UNKNOWN_GAME, 0);
			}
			File.WriteAllBytes(path, RSCompression.CompressDataFast(memoryStream.ToArray()));
		}
		catch (Exception ex)
		{
			Debug.WriteLine("Error during SaveStageLists:" + ex.Message);
			GC.KeepAlive(this);
			return false;
		}
		finally
		{
			binaryWriter.Close();
			memoryStream.Close();
		}
		GC.KeepAlive(this);
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SaveSubStages(string name)
	{
		if (!CommonStorage.Params.SaveActionsHistory)
		{
			return true;
		}
		string text = "\\ActionHistory";
		if (!Directory.Exists(Application.StartupPath + text))
		{
			string text2 = "\\ActionHistory";
			Directory.CreateDirectory(Application.StartupPath + text2);
		}
		string uniqueID = UniqueID;
		string text3 = "\\ActionHistory\\";
		if (!Directory.Exists(string.Concat(Application.StartupPath + text3, uniqueID)))
		{
			string uniqueID2 = UniqueID;
			string text4 = "\\ActionHistory\\";
			Directory.CreateDirectory(string.Concat(Application.StartupPath + text4, uniqueID2));
		}
		string text5 = "\\";
		string uniqueID3 = UniqueID;
		string text6 = "\\ActionHistory\\";
		string text7 = string.Concat(string.Concat(string.Concat(Application.StartupPath + text6, uniqueID3), text5), name);
		MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		try
		{
			binaryFormatter.Serialize(memoryStream, Stage.SubStages);
			File.WriteAllBytes(text7, RSCompression.CompressDataFast(memoryStream.ToArray()));
			memoryStream.Close();
		}
		catch (Exception)
		{
			MessageBox.Show("Error during SaveSubStages to file:\n" + text7, TextStorage.TEXTS.GetText(497, 0), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		return true;
	}

	public void SetUniqueID(string UniqueID)
	{
		this.UniqueID = UniqueID;
		string text = ".udeah";
		string text2 = "\\ActionHistory\\";
		FileName = string.Concat(string.Concat(Application.StartupPath + text2, UniqueID), text);
		GC.KeepAlive(this);
	}

	public void stAddItems(int l, int[] itemsindices, int[] selecteditems_before, int StageCaptionIndex)
	{
		CreateStage(AH_ACTIONS.Update);
		Stage.l = l;
		Stage.itemsindices = itemsindices;
		Stage.selecteditems_before = global::RSGlobal.RSGlobal.CloneArray(selecteditems_before);
		Stage.CaptionIndex = StageCaptionIndex;
		IsStageComplete = false;
	}

	public void stAddItems(int l, int[] itemsindices, int[] selecteditems_before)
	{
		stAddItems(l, itemsindices, selecteditems_before, -1);
	}

	public void stChangeElements(int StageCaptionIndex)
	{
		object[] vars = new object[0];
		int endval = (int)((nint)Lists.LongLength - 1);
		int[] listsIndices = global::RSGlobal.RSGlobal.IntArray(0, endval, 1);
		stChangeLists(listsIndices, StageCaptionIndex, vars);
		GC.KeepAlive(this);
	}

	public void stChangeFields(int l, int[] itemsindices, int[] fieldsindices, int StageCaptionIndex, params object[] vars)
	{
		CreateStage(AH_ACTIONS.Add);
		Stage.l = l;
		Stage.itemsindices = global::RSGlobal.RSGlobal.CloneArray(itemsindices);
		Stage.fieldsindices = global::RSGlobal.RSGlobal.CloneArray(fieldsindices);
		Stage.CaptionIndex = StageCaptionIndex;
		Stage.CaptionVars = vars;
		Stage.values_old = new object[(nint)itemsindices.LongLength][];
		int num = 0;
		if (0 < (nint)itemsindices.LongLength)
		{
			int num2 = fieldsindices.Length;
			do
			{
				Stage.values_old[num] = new object[num2];
				int num3 = itemsindices[num];
				int num4 = 0;
				num2 = fieldsindices.Length;
				if (0 < num2)
				{
					do
					{
						Stage.values_old[num][num4] = Lists[l].elementValues[num3][fieldsindices[num4]];
						num4++;
						num2 = fieldsindices.Length;
					}
					while (num4 < num2);
				}
				num++;
			}
			while (num < (nint)itemsindices.LongLength);
		}
		IsStageComplete = false;
	}

	public void stChangeFields(int l, int[] itemsindices, int[] fieldsindices, int StageCaptionIndex)
	{
		stChangeFields(l, itemsindices, fieldsindices, StageCaptionIndex, null);
	}

	public void stChangeFields(int l, int[] itemsindices, int[] fieldsindices)
	{
		stChangeFields(l, itemsindices, fieldsindices, -1, null);
	}

	public void stChangeFields(ITEMPOS ItemPos, int[] fieldsindices)
	{
		stChangeFields(itemsindices: new int[1] { ItemPos.e }, l: ItemPos.l, fieldsindices: fieldsindices, StageCaptionIndex: -1, vars: null);
		GC.KeepAlive(this);
	}

	public void stChangeItems(ITEMS_COLLECTION Items)
	{
		CreateStage(AH_ACTIONS.Remove);
		Items.ValidateValues();
		Stage.CaptionIndex = -1;
		vITEMPOS vITEMPOS2 = Items.ItemsList[0];
		Stage.l = vITEMPOS2.l;
		Stage.Items = Items;
		Stage.values_old = new object[Items.Count][];
		int num = 0;
		if (0 < Items.Count)
		{
			do
			{
				vITEMPOS vITEMPOS3 = Items.ItemsList[num];
				int e = vITEMPOS3.e;
				int l = vITEMPOS3.l;
				Stage.values_old[num] = global::RSGlobal.RSGlobal.CloneArray(Lists[l].elementValues[e]);
				num++;
			}
			while (num < Items.Count);
		}
		if (Items.bChangeDesc && Descriptions.FileLoaded)
		{
			Stage.descriptions_old = new string[Items.Count];
			int num2 = 0;
			HashSet<LISTandID>.Enumerator enumerator = Items.ListAndIdHashes.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					LISTandID current = enumerator.Current;
					if (Lists[current.l].bMatters)
					{
						string clean = Descriptions.GetClean(current.id);
						Stage.descriptions_old[num2] = clean;
					}
					num2++;
				}
				while (enumerator.MoveNext());
			}
		}
		IsStageComplete = false;
	}

	public void stChangeItems(int l, int[] itemsindices, int[] selecteditems_before, int[] selecteditems_after, int StageCaptionIndex)
	{
		CreateStage(AH_ACTIONS.Remove);
		Stage.CaptionIndex = StageCaptionIndex;
		Stage.l = l;
		Stage.itemsindices = global::RSGlobal.RSGlobal.CloneArray(itemsindices);
		int num = ((selecteditems_before != null) ? 1 : 0);
		Stage.IsMoveItems = (byte)num != 0;
		Stage.selecteditems_before = selecteditems_before;
		Stage.selecteditems_after = selecteditems_after;
		Stage.values_old = new object[(nint)itemsindices.LongLength][];
		int num2 = 0;
		if (0 < (nint)itemsindices.LongLength)
		{
			do
			{
				int num3 = itemsindices[num2];
				Stage.values_old[num2] = new object[(nint)Lists[l].elementValues[num3].LongLength];
				Lists[l].elementValues[num3].CopyTo(Stage.values_old[num2], 0);
				num2++;
			}
			while (num2 < (nint)itemsindices.LongLength);
		}
		IsStageComplete = false;
	}

	public void stChangeItems(int l, int[] itemsindices, int[] selecteditems_before, int[] selecteditems_after)
	{
		stChangeItems(l, itemsindices, selecteditems_before, selecteditems_after, -1);
	}

	public void stChangeItems(int l, int[] itemsindices, int StageCaptionIndex)
	{
		stChangeItems(l, itemsindices, null, null, StageCaptionIndex);
	}

	public void stChangeItems(int l, int[] itemsindices)
	{
		stChangeItems(l, itemsindices, null, null, -1);
	}

	public void stChangeLists(int[] ListsIndices, int StageCaptionIndex, params object[] vars)
	{
		CreateStage((AH_ACTIONS)5);
		Stage.CaptionIndex = StageCaptionIndex;
		Stage.CaptionVars = vars;
		Stage.listsindices = ListsIndices;
		int num = (((nint)ListsIndices.LongLength == (nint)Lists.LongLength) ? 1 : 0);
		Stage.IsElementsSnapshot = (byte)num != 0;
		IsStageComplete = false;
		if (!SaveStageLists(Stage.GetStageUndoFileName()))
		{
			CancelLastStage(cancelSuperStage: false);
		}
	}

	public void stColor(int[] IDs)
	{
		if (!Colors.FileLoaded)
		{
			return;
		}
		CreateStage((AH_ACTIONS)6);
		Stage.IDs = IDs;
		Stage.colors_old = new int[(nint)IDs.LongLength];
		int num = 0;
		if (0 < (nint)IDs.LongLength)
		{
			do
			{
				ref int reference = ref IDs[num];
				if (Colors.Colors.ContainsKey(reference))
				{
					Stage.colors_old[num] = Colors.Colors[reference];
				}
				num++;
			}
			while (num < (nint)IDs.LongLength);
		}
		IsStageComplete = false;
	}

	public void stColor(int id)
	{
		stColor(new int[1] { id });
		GC.KeepAlive(this);
	}

	public void stDeleteItems(int l, int[] itemsindices)
	{
		CreateStage((AH_ACTIONS)4);
		Stage.l = l;
		Stage.itemsindices = global::RSGlobal.RSGlobal.CloneArray(itemsindices);
		Stage.values_old = new object[(nint)itemsindices.LongLength][];
		int num = 0;
		if (0 < (nint)itemsindices.LongLength)
		{
			do
			{
				int num2 = itemsindices[num];
				Stage.values_old[num] = new object[(nint)Lists[l].elementValues[num2].LongLength];
				Lists[l].elementValues[num2].CopyTo(Stage.values_old[num], 0);
				num++;
			}
			while (num < (nint)itemsindices.LongLength);
		}
		Stage.CaptionIndex = 818;
		object[] captionVars = new object[1] { GetItemsNames(Lists[l], itemsindices) };
		Stage.CaptionVars = captionVars;
		IsStageComplete = false;
		CheckAndSetItemsIdsHash(ref Stage);
	}

	public void stDesc(int[] IDs)
	{
		if (!Descriptions.FileLoaded)
		{
			return;
		}
		CreateStage((AH_ACTIONS)7);
		Stage.IDs = IDs;
		Stage.descriptions_old = new string[(nint)IDs.LongLength];
		int num = 0;
		if (0 < (nint)IDs.LongLength)
		{
			do
			{
				Stage.descriptions_old[num] = Descriptions.GetClean(IDs[num]);
				num++;
			}
			while (num < (nint)IDs.LongLength);
		}
		IsStageComplete = false;
	}

	public void stDesc(int id)
	{
		stDesc(new int[1] { id });
		GC.KeepAlive(this);
	}

	public void stMoveItems(int l, int[] selecteditems_before, int[] selecteditems_after, int StageCaptionIndex, params object[] vars)
	{
		CreateStage((AH_ACTIONS)5);
		Stage.CaptionIndex = StageCaptionIndex;
		Stage.CaptionVars = vars;
		int[] listsindices = new int[1] { l };
		Stage.listsindices = listsindices;
		Stage.l = l;
		Stage.IsMoveItems = true;
		Stage.l_before = l;
		Stage.l_after = l;
		Stage.selecteditems_before = selecteditems_before;
		Stage.selecteditems_after = selecteditems_after;
		IsStageComplete = false;
		if (!SaveStageLists(Stage.GetStageUndoFileName()))
		{
			CancelLastStage(cancelSuperStage: false);
		}
	}

	public void SubStagesBegin(int l, int[] selecteditems_before, int StageCaptionIndex, params object[] vars)
	{
		if (CreateStage((AH_ACTIONS)8))
		{
			IsSubStagesComplete = false;
			if (l > -1 && selecteditems_before != null)
			{
				Stage.l_before = l;
				Stage.selecteditems_before = selecteditems_before;
			}
			Stage.CaptionIndex = StageCaptionIndex;
			Stage.CaptionVars = vars;
		}
	}

	public void SubStagesBegin(int StageCaptionIndex, params object[] vars)
	{
		SubStagesBegin(-1, null, StageCaptionIndex, vars);
	}

	public void SubStagesComplete(int l, int[] selecteditems_after)
	{
		if (IsSubStagesComplete)
		{
			return;
		}
		if (!IsStageComplete)
		{
			CancelLastStage(cancelSuperStage: false);
		}
		IsSubStagesComplete = true;
		List<HISTORYSTAGE> subStages = Stage.SubStages;
		if (subStages != null && subStages.Count > 1)
		{
			if (l > -1 && selecteditems_after != null)
			{
				Stage.l_after = l;
				Stage.selecteditems_after = selecteditems_after;
			}
			SaveSubStages(Stage.GetSubStagesFileName());
			SaveHistory(bAsync: true);
			return;
		}
		List<HISTORYSTAGE> subStages2 = Stage.SubStages;
		if (subStages2 != null && subStages2.Count == 1)
		{
			HISTORYSTAGE stage = Stage;
			HISTORYSTAGE hISTORYSTAGE = stage;
			(Stage = stage.SubStages[0]).IsSubStage = false;
			HISTORYSTAGE stage2 = Stage;
			if (l == stage2.l)
			{
				int[] selecteditems_before = hISTORYSTAGE.selecteditems_before;
				if (selecteditems_before != null)
				{
					stage2.selecteditems_before = selecteditems_before;
					Stage.selecteditems_after = selecteditems_after;
				}
			}
			Stage.CaptionIndex = hISTORYSTAGE.CaptionIndex;
			Stage.CaptionVars = hISTORYSTAGE.CaptionVars;
			History[CurrentStageIndex] = Stage;
			SaveHistory(bAsync: true);
		}
		else
		{
			CancelLastStage(cancelSuperStage: true);
		}
	}

	public void SubStagesComplete()
	{
		SubStagesComplete(-1, null);
	}

	public HISTORYSTAGE Undo(int StageIndex)
	{
		if (antirecurse)
		{
			return null;
		}
		int num = 1 - StageIndex + CurrentStageIndex;
		if (num > 1)
		{
			HISTORYSTAGE hISTORYSTAGE = new HISTORYSTAGE((AH_ACTIONS)8);
			hISTORYSTAGE.SubStages = new List<HISTORYSTAGE>(num);
			int num2 = 0;
			if (0 < num)
			{
				do
				{
					hISTORYSTAGE.SubStages.Add(Undo());
					int num3 = num2;
					if (num3 - (int)((uint)num3 / 500u * 500) == 0)
					{
						Application.DoEvents();
					}
					num2++;
				}
				while (num2 < num);
			}
			GC.KeepAlive(this);
			return hISTORYSTAGE;
		}
		return Undo();
	}

	public HISTORYSTAGE Undo()
	{
		if (!IsStageComplete)
		{
			CancelLastStage(cancelSuperStage: false);
		}
		if (CurrentStageIndex <= -1)
		{
			return null;
		}
		if (antirecurse)
		{
			return null;
		}
		antirecurse = true;
		bool flag = false;
		try
		{
			(Stage = History[CurrentStageIndex]).IsRedo = false;
			HISTORYSTAGE stage = Stage;
			if (stage.action != (AH_ACTIONS)8)
			{
				UndoStage(stage);
			}
			else if (LoadSubStages(stage))
			{
				for (int num = Stage.SubStages.Count - 1; num >= 0; num--)
				{
					UndoStage(Stage.SubStages[num]);
				}
			}
			flag = true;
		}
		catch (Exception e)
		{
			HISTORYSTAGE stage2 = Stage;
			if (stage2 != null)
			{
				EmptyStage(stage2);
				Stage.action = AH_ACTIONS.None;
			}
			CommonStorage.Texts.ShowHandeledException(e, 621, null);
		}
		finally
		{
			CurrentStageIndex--;
			antirecurse = false;
		}
		if (flag)
		{
			return Stage;
		}
		return null;
	}

	public void UndoStage(HISTORYSTAGE Stage)
	{
		Stage.IsRedo = false;
		switch (Stage.action)
		{
		case AH_ACTIONS.Add:
		{
			int l2 = Stage.l;
			int[] itemsindices = Stage.itemsindices;
			int[] fieldsindices = Stage.fieldsindices;
			int num5 = 0;
			if (0 >= (nint)itemsindices.LongLength)
			{
				break;
			}
			int num6 = fieldsindices.Length;
			do
			{
				int num7 = itemsindices[num5];
				int num8 = 0;
				if (0 < num6)
				{
					do
					{
						Lists[l2].elementValues[num7][fieldsindices[num8]] = Stage.values_old[num5][num8];
						num8++;
						num6 = fieldsindices.Length;
					}
					while (num8 < num6);
				}
				num5++;
			}
			while (num5 < (nint)itemsindices.LongLength);
			break;
		}
		case AH_ACTIONS.Update:
		{
			int l3 = Stage.l;
			int[] itemsindices2 = Stage.itemsindices;
			int num9 = (int)((nint)itemsindices2.LongLength - 1);
			if (num9 >= 0)
			{
				do
				{
					Lists[l3].RemoveItem(itemsindices2[num9]);
					num9--;
				}
				while (num9 >= 0);
			}
			Lists[l3].UpdateIDs();
			break;
		}
		case (AH_ACTIONS)4:
		{
			int l4 = Stage.l;
			int[] itemsindices3 = Stage.itemsindices;
			int num10 = 0;
			if (0 < (nint)itemsindices3.LongLength)
			{
				do
				{
					Lists[l4].AddItem(itemsindices3[num10], Stage.values_old[num10]);
					num10++;
				}
				while (num10 < (nint)itemsindices3.LongLength);
			}
			Lists[l4].UpdateIDs();
			break;
		}
		case (AH_ACTIONS)5:
			LoadStageLists(Stage, Stage.GetStageUndoFileName());
			break;
		case (AH_ACTIONS)6:
		{
			int num3 = 0;
			if (0 >= (nint)Stage.IDs.LongLength)
			{
				break;
			}
			do
			{
				int key = Stage.IDs[num3];
				int num4 = Stage.colors_old[num3];
				if (num4 == 0)
				{
					Colors.Colors.Remove(key);
				}
				else
				{
					Colors.Colors[key] = num4;
				}
				num3++;
			}
			while (num3 < (nint)Stage.IDs.LongLength);
			break;
		}
		case (AH_ACTIONS)7:
		{
			int num11 = 0;
			if (0 >= (nint)Stage.IDs.LongLength)
			{
				break;
			}
			do
			{
				int key2 = Stage.IDs[num11];
				string text = Stage.descriptions_old[num11];
				if (text == null)
				{
					Descriptions.Descriptions.Remove(key2);
				}
				else
				{
					Descriptions.Descriptions[key2] = text;
				}
				num11++;
			}
			while (num11 < (nint)Stage.IDs.LongLength);
			break;
		}
		case AH_ACTIONS.Remove:
		case (AH_ACTIONS)9:
		{
			ITEMS_COLLECTION items = Stage.Items;
			items.ValidateValues();
			int num = 0;
			if (0 < items.Count)
			{
				do
				{
					vITEMPOS vITEMPOS2 = items.ItemsList[num];
					int e = vITEMPOS2.e;
					int l = vITEMPOS2.l;
					Stage.values_old[num].CopyTo(Lists[l].elementValues[e], 0);
					num++;
				}
				while (num < items.Count);
			}
			if (!items.bChangeDesc || !Descriptions.FileLoaded)
			{
				break;
			}
			int num2 = 0;
			HashSet<LISTandID>.Enumerator enumerator = items.ListAndIdHashes.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				break;
			}
			do
			{
				LISTandID current = enumerator.Current;
				if (Lists[current.l].bMatters)
				{
					string desc = Stage.descriptions_old[num2];
					Descriptions.Change(current.id, desc);
				}
				num2++;
			}
			while (enumerator.MoveNext());
			break;
		}
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool CreateStage(AH_ACTIONS action)
	{
		int num = 0;
		try
		{
			if (History == null)
			{
				History = new List<HISTORYSTAGE>();
			}
			num = 1;
			HISTORYSTAGE stage = Stage;
			if (stage != null && stage.action == (AH_ACTIONS)8 && action == (AH_ACTIONS)8 && !IsSubStagesComplete)
			{
				return false;
			}
			num = 2;
			if (!IsStageComplete)
			{
				CancelLastStage(cancelSuperStage: false);
			}
			num = 3;
			HISTORYSTAGE stage2 = Stage;
			if (stage2 != null && stage2.SubStages != null && !IsSubStagesComplete)
			{
				num = 4;
				HISTORYSTAGE hISTORYSTAGE = stage2;
				(Stage = new HISTORYSTAGE(action)).IsSubStage = true;
				num = 5;
				hISTORYSTAGE.SubStages.Add(Stage);
				hISTORYSTAGE.SubStageIndex = hISTORYSTAGE.SubStages.Count - 1;
				goto IL_0217;
			}
			num = 8;
			int num2 = History.Count - 1;
			if (CurrentStageIndex < num2)
			{
				RemoveFollowingStages();
			}
			num = 9;
			if (CommonStorage.Params.ActionsHistoryLimit > 0)
			{
				int actionsHistoryLimit = CommonStorage.Params.ActionsHistoryLimit;
				if (History.Count >= actionsHistoryLimit)
				{
					int prevStageIndex = PrevStageIndex;
					if (prevStageIndex > 0)
					{
						PrevStageIndex = prevStageIndex - 1;
					}
					int savedStage = SavedStage;
					if (savedStage > 0)
					{
						SavedStage = savedStage - 1;
					}
					num = 10;
					EmptyStage(History[0]);
					History.RemoveAt(0);
					goto IL_01bc;
				}
			}
			CurrentStageIndex++;
			goto IL_01bc;
			IL_01bc:
			num = 11;
			HISTORYSTAGE item = (Stage = new HISTORYSTAGE(action));
			History.Add(item);
			int num3 = (CurrentStageIndex = History.Count - 1);
			if (SavedStage > num3)
			{
				SavedStage = num3;
			}
			goto IL_0217;
			IL_0217:
			num = 13;
			Stage.UserIndex = UserIndex;
			DateTime utcNow = DateTime.UtcNow;
			Stage.TimeStamp = global::RSGlobal.RSGlobal.DateTime2Timestamp(utcNow);
			Stage.action = action;
			if (LastStageID == uint.MaxValue)
			{
				LastStageID = 0u;
			}
			uint stage_id = ++LastStageID;
			Stage.stage_id = stage_id;
			return true;
		}
		catch (Exception ex)
		{
			string value = "PLEASE SEND THIS ERROR TO THE DEVELOPER";
			string key = "CustomMessage";
			ex.Data.Add(key, value);
			string key2 = "DebugId";
			ex.Data.Add(key2, num);
			int currentStageIndex = CurrentStageIndex;
			string key3 = "CurrentStageIndex";
			ex.Data.Add(key3, currentStageIndex);
			int actionsHistoryLimit2 = CommonStorage.Params.ActionsHistoryLimit;
			string key4 = "ActionsHistoryLimit";
			ex.Data.Add(key4, actionsHistoryLimit2);
			MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CancelLastStage(cancelSuperStage: true);
			return CreateStage(action);
		}
	}

	private void EmptyStage(HISTORYSTAGE Stage)
	{
		switch (Stage.action)
		{
		case (AH_ACTIONS)5:
		{
			string text3 = "\\";
			string uniqueID2 = UniqueID;
			string text4 = "\\ActionHistory\\";
			global::RSGlobal.RSGlobal.DeleteIfExists(string.Concat(string.Concat(string.Concat(Application.StartupPath + text4, uniqueID2), text3), Stage.GetStageUndoFileName()));
			string text5 = "\\";
			string uniqueID3 = UniqueID;
			string text6 = "\\ActionHistory\\";
			global::RSGlobal.RSGlobal.DeleteIfExists(string.Concat(string.Concat(string.Concat(Application.StartupPath + text6, uniqueID3), text5), Stage.GetStageRedoFileName()));
			break;
		}
		case (AH_ACTIONS)8:
		{
			string text = "\\";
			string uniqueID = UniqueID;
			string text2 = "\\ActionHistory\\";
			global::RSGlobal.RSGlobal.DeleteIfExists(string.Concat(string.Concat(string.Concat(Application.StartupPath + text2, uniqueID), text), Stage.GetSubStagesFileName()));
			break;
		}
		}
		GC.KeepAlive(this);
	}

	private void RemoveFollowingStages()
	{
		int num = CurrentStageIndex + 1;
		if (num < History.Count)
		{
			do
			{
				EmptyStage(History[num]);
				num++;
			}
			while (num < History.Count);
		}
		int currentStageIndex = CurrentStageIndex;
		int count = History.Count - currentStageIndex - 1;
		History.RemoveRange(currentStageIndex + 1, count);
		CurrentStageIndex = History.Count - 1;
		GC.KeepAlive(this);
	}
}
