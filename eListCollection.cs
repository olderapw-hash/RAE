#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using MppcLibrary;
using RAE;
using RAE_Extra;
using RAE_Octets;
using RSGlobal;
using tasks;
using UdE;

public class eListCollection
{
	private enum FIELDTYPE_TYPE
	{
		Auto,
		FieldTypeName,
		BindedListName,
		BindedListIndex,
		EnumId,
		MaskId,
		EnumOrMask,
		EnumOrMaskLua,
		BindedListNamesArray
	}

	public enum RECIPES_SORT_TYPE
	{
		BY_ID,
		BY_TYPE,
		BY_SUBTYPE,
		AUTO_ARMOR
	}

	public struct ListOffsetInfo(int offset, int size)
	{
		public int ListOffset = offset;

		public int ListSize = size;
	}

	public class EnumMember
	{
		public decimal Value;

		public string Name;

		public Dictionary<string, string> Translation;
	}

	public class EnumEntry
	{
		public string EnumName;

		public bool IsMask;

		public EnumMember[] Members;
	}

	public static RSCrypt SecretEncrypter;

	public static RSCrypt SecretDecrypter;

	public static CommonStorage CStorage;

	public static LICENSE_INFO License;

	public static PCK_LIST PCKs;

	public static Dictionary<string, int> CROSS_LISTS;

	public static string[] HintExcludedFields;

	public static string[] HintItemListFields;

	public Dictionary<string, string> FieldCategories;

	public bool bMultithread;

	public NPCGEN_LIST NpcGenList;

	public Dictionary<int, int[]> ShortcutItems;

	public Dictionary<int, int[]> RecentItems;

	public Dictionary<string, int> ListIndices;

	public Dictionary<string, string> ListTranslation;

	public StreamReader Localization_sr;

	public string UserCustomTypesFN;

	public string UserCustomLangFN;

	public string UserFieldSetsFN;

	public int ConfigVersion;

	public FIELDS_TRANSLATER TranslatedFieldsGlobal;

	public TASKS Tasks;

	public bool bCustomProtection;

	public bool FileLoaded;

	public ELEMENTS_PROTECTION_STATUS ProtectionStatus;

	public bool IsElementsAllowed;

	public bool IsElementsEncrypted;

	public bool IsUsersCanEditPermissions;

	public bool IsProtectionVersionNotSupported;

	public string[] AllowedLogins;

	public int ProtectionVersion;

	public ELEMENTS_CRYPTER ElementsCrypter;

	public int[] MainSimilarLists;

	public Dictionary<int, int[]> SimilarListsCache;

	public int[] ListsWithSubIcons;

	public Dictionary<int, List<int[]>> ProbFieldsSuites;

	public Dictionary<int, List<PROB_SUITE_EXTENDED>> ProbFieldsSuitesEx;

	public Dictionary<int, int[]> FieldsToEncrypt;

	public string ConfigPath;

	public NotesClass Notes;

	public Dictionary<int, ITEMINFO>[] ItemsCache;

	public List<int>[] IDsCache;

	public PATH_DATA PathData;

	public ICONS Icons;

	public Dictionary<int, int> LastAddons;

	public ID_2[] first2IDs;

	public ELEMENTS_DECODED_VALUES DecodedValues;

	public GAMES Game;

	public string GamePrefix;

	public ACTION_HISTORY ActionsHistory;

	public ITEM_EXT_DESC Descriptions;

	public ITEM_EXT_COLOR Colors;

	public bool FileChanged;

	public ParamsClass Params;

	public AddonsCollection Addons;

	public SkillsCollection Skills;

	public int[] AllLists;

	public int[] MattersLists;

	public int[] NpcMobMineLists;

	public int[] EquipmentLists;

	public int[] AllListsAndCoversations;

	public int[] NPCServicesLists;

	public int addons_l;

	public HashSet<int> MattersListsFast;

	public bool bLoadedWithErrors;

	public byte[] BytesAfterEndOfFile;

	public bool unkVersion;

	public bool badStructure;

	public List<int> StructChangedLists;

	public DBReaderClass DBReader;

	public DateTime TimeChange;

	public bool IsNewUIDCreated;

	public int ListCount;

	public int ConfigIndex;

	public int ConfigCount;

	public CONFIG_LOADING_STATUS status;

	public Dictionary<ID_SPACE, List<int>> Spaces;

	public bool isPacked;

	public int full_signature;

	public short Version;

	public short Signature;

	public uint TimeStamp;

	public uint RealTimeStamp;

	public int ConversationListIndex;

	public string ConfigFile;

	public string FileName;

	public string UniqueID;

	public eList[] Lists;

	public int ItemCount;

	public bool bOnlyConfig;

	public bool domesticPW;

	public StreamReader FieldTypes_sr;

	public eList _matterTemplate;

	public string MATTER_TEMPLATE;

	public Exception sharedException;

	public Dictionary<int, List<int>> MattersReferencesBase;

	private bool bLuaEnumsLoaded;

	private Dictionary<string, List<vFIELDPOS>> LuaEnums;

	public int[] MattersAnd90;

	public Dictionary<int, int[]> FieldListsCache;

	public int LastFoundedItemList;

	public bool bDontWriteOctets;

	public static Bitmap DefaultRAEImage;

	public string sDefaultRAEImage32;

	public string sDefaultRAEImage16;

	public byte[] ComputerName = Array.Empty<byte>();

	public byte[] HardInfo = Array.Empty<byte>();

	public byte[] OrgData = Array.Empty<byte>();

	public uint tag_name;

	public uint tag_info;

	public uint ComputerTimestamp;

	public HashSet<string> MattersFields;

	public static object[] Bridge;

	public Dictionary<int, List<string>> ProbSuitesNames;

	public ELEMENTS_REFERENCES References;

	public bool bRefsGenerated;

	// PW 1.5.3 clients are found in the wild with either the native v153
	// layout or the SeleEdit-compatible v145 layout.  Both layouts are large
	// enough that eager reference and item caches can multiply memory usage.
	public bool LowMemory153Compatibility
	{
		get
		{
			return Game == GAMES.PW && (Version == 145 || Version == 153);
		}
	}

	public HashSet<int> ListsWithItemsSet;

	private UniversalStatusHandler _003Cbacking_store_003EOnStatusChanged;

	public Dictionary<string, Dictionary<string, Dictionary<string, string>>> EnumsTranslations;

	public Dictionary<string, int> EnumToStrId;

	public Dictionary<int, string> StrIdToEnum;

	private ProgressHandler _003Cbacking_store_003EOnExportProgress;

	public eList this[string LIST_NAME]
	{
		get
		{
			int value = 0;
			if (ListIndices.TryGetValue(LIST_NAME, out value) && value < ListCount)
			{
				return Lists[value];
			}
			return null;
		}
		set
		{
			int value2 = 0;
			if (ListIndices.TryGetValue(LIST_NAME, out value2))
			{
				Lists[value2] = value;
			}
		}
	}

	public eList this[int l]
	{
		get
		{
			return Lists[l];
		}
		set
		{
			Lists[l] = value;
		}
	}

	public object this[int l, int e, string field_name]
	{
		get
		{
			object result = Lists[l][e, field_name];
			GC.KeepAlive(this);
			return result;
		}
		set
		{
			Lists[l][e, field_name] = value;
			GC.KeepAlive(this);
		}
	}

	public object this[int l, int e, int f]
	{
		get
		{
			return GetValueO(l, e, f, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
		}
		set
		{
			Lists[l].elementValues[e][f] = value;
		}
	}

	[SpecialName]
	public event ProgressHandler OnExportProgress
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EOnExportProgress = (ProgressHandler)Delegate.Combine(_003Cbacking_store_003EOnExportProgress, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EOnExportProgress = (ProgressHandler)Delegate.Remove(_003Cbacking_store_003EOnExportProgress, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event UniversalStatusHandler OnStatusChanged
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EOnStatusChanged = (UniversalStatusHandler)Delegate.Combine(_003Cbacking_store_003EOnStatusChanged, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EOnStatusChanged = (UniversalStatusHandler)Delegate.Remove(_003Cbacking_store_003EOnStatusChanged, value);
			GC.KeepAlive(this);
		}
	}

	public int get_LI(string LIST_NAME)
	{
		int value = -1;
		if (ListIndices != null && ListIndices.TryGetValue(LIST_NAME, out value))
		{
			GC.KeepAlive(this);
			return value;
		}
		return -1;
	}

	public eListCollection(string elFile, [MarshalAs(UnmanagedType.U1)] bool bMultithread, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		List<int> list = null;
		this.bMultithread = false;
		ConfigVersion = 0;
		bCustomProtection = false;
		FileLoaded = false;
		addons_l = 0;
		ConfigIndex = 0;
		ConfigCount = 0;
		isPacked = false;
		RealTimeStamp = 0u;
		bOnlyConfig = false;
		domesticPW = false;
		MATTER_TEMPLATE = "MATTER_TEMPLATE";
		bLuaEnumsLoaded = false;
		LuaEnums = new Dictionary<string, List<vFIELDPOS>>();
		LastFoundedItemList = -1;
		bDontWriteOctets = false;
		sDefaultRAEImage16 = global::RSGlobal.RSGlobal.ImageToBase64(ICONS.ResizeImage(DefaultRAEImage, 14, 12));
		bRefsGenerated = false;
		EnumToStrId = new Dictionary<string, int>();
		StrIdToEnum = new Dictionary<int, string>();
		this.bMultithread = bMultithread;
		bLoadedWithErrors = false;
		MattersLists = new int[0];
		MattersReferencesBase = new Dictionary<int, List<int>>();
		LoadElements(elFile, isFirstItems);
		eList[] lists = Lists;
		if (lists == null)
		{
			return;
		}
		int num = lists.Length;
		bool flag;
		if (num == 0 || lists[0].elementValues == null || (!(flag = unkVersion) && sharedException != null))
		{
			return;
		}
		ListCount = num;
		if (!flag)
		{
			DecodeLogins();
		}
		else
		{
			IsElementsAllowed = true;
		}
		if (!IsElementsAllowed)
		{
			FileLoaded = false;
			Lists = null;
			if (IsProtectionVersionNotSupported)
			{
				TextStorage.TEXTS.ShowErrorMessage(511);
			}
			else
			{
				TextStorage.TEXTS.ShowErrorMessage(478);
			}
			GC.KeepAlive(this);
			return;
		}
		if (RealTimeStamp == 0)
		{
			RealTimeStamp = global::RSGlobal.RSGlobal.DateTime2Timestamp(TimeChange);
		}
		Encode_talk_proc();
		string langPrefix = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
		ushort file_version = (ushort)Version;
		string gamePrefix = GamePrefix;
		GAMES game = Game;
		DBReader = new DBReaderClass(CStorage, langPrefix, game, gamePrefix, file_version);
		UpdateItemCount();
		FileChanged = false;
		ItemsCache = new Dictionary<int, ITEMINFO>[(nint)Lists.LongLength];
		CreateOrGetFileUID(bNew: false);
		GAMES game2 = Game;
		if (game2 == GAMES.ROG || game2 == GAMES.TOS)
		{
			Spaces = new Dictionary<ID_SPACE, List<int>>();
			int num2 = 0;
			if (0 < ListCount)
			{
				do
				{
					if (num2 != ConversationListIndex)
					{
						eList eList2 = Lists[num2];
						eList2.SpaceId = (ID_SPACE)eList2._idSpace;
						eList[] lists2 = Lists;
						if (lists2[num2].SpaceId != ID_SPACE.invalid)
						{
							list = null;
							if (!Spaces.TryGetValue(lists2[num2].SpaceId, out list))
							{
								ID_SPACE spaceId = Lists[num2].SpaceId;
								Spaces.Add(spaceId, new List<int>(num2));
							}
							else
							{
								list.Add(num2);
							}
						}
					}
					num2++;
				}
				while (num2 < ListCount);
			}
		}
		int num3 = 0;
		if (0 < ListCount)
		{
			do
			{
				Lists[num3].Game = Game;
				Lists[num3].CreateFastDataTypes();
				bool bMatters = MattersListsFast.Contains(num3);
				GC.KeepAlive(this);
				Lists[num3].bMatters = bMatters;
				num3++;
			}
			while (num3 < ListCount);
		}
		string text = "_FieldLimits.txt";
		string gamePrefix2 = GamePrefix;
		string text2 = "\\UserData\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix2), text);
		if (File.Exists(path))
		{
			ParseFieldLimits(File.OpenText(path));
		}
		GC.KeepAlive(this);
	}

	public eListCollection(string elFile, [MarshalAs(UnmanagedType.U1)] bool bMultithread)
		: this(elFile, bMultithread, isFirstItems: false)
	{
	}

	public eListCollection(GAMES Game, short Version)
	{
		bMultithread = false;
		ConfigVersion = 0;
		bCustomProtection = false;
		FileLoaded = false;
		addons_l = 0;
		ConfigIndex = 0;
		ConfigCount = 0;
		isPacked = false;
		RealTimeStamp = 0u;
		bOnlyConfig = false;
		domesticPW = false;
		MATTER_TEMPLATE = "MATTER_TEMPLATE";
		bLuaEnumsLoaded = false;
		LuaEnums = new Dictionary<string, List<vFIELDPOS>>();
		LastFoundedItemList = -1;
		bDontWriteOctets = false;
		sDefaultRAEImage16 = global::RSGlobal.RSGlobal.ImageToBase64(ICONS.ResizeImage(DefaultRAEImage, 14, 12));
		bRefsGenerated = false;
		EnumToStrId = new Dictionary<string, int>();
		StrIdToEnum = new Dictionary<int, string>();
		this.Game = Game;
		this.Version = Version;
		GamePrefix = RAE.RSGlobal.GetGamePrefix(Game);
		LoadConfig(null);
		MattersLists = new int[0];
		MattersReferencesBase = new Dictionary<int, List<int>>();
		DecodedValues = new ELEMENTS_DECODED_VALUES();
		int num = 0;
		if (0 >= (nint)Lists.LongLength)
		{
			return;
		}
		do
		{
			if (num != ConversationListIndex)
			{
				eList eList2 = Lists[num];
				eList2.fieldtypes = new FIELDTYPE[(nint)eList2.elementFields.LongLength];
				SetFieldsTypes(num, bSetSpecilaTypes: false);
			}
			num++;
		}
		while (num < (nint)Lists.LongLength);
	}

	public eListCollection(GAMES Game)
	{
		bMultithread = false;
		ConfigVersion = 0;
		bCustomProtection = false;
		FileLoaded = false;
		addons_l = 0;
		ConfigIndex = 0;
		ConfigCount = 0;
		isPacked = false;
		RealTimeStamp = 0u;
		bOnlyConfig = false;
		domesticPW = false;
		MATTER_TEMPLATE = "MATTER_TEMPLATE";
		bLuaEnumsLoaded = false;
		LuaEnums = new Dictionary<string, List<vFIELDPOS>>();
		LastFoundedItemList = -1;
		bDontWriteOctets = false;
		sDefaultRAEImage16 = global::RSGlobal.RSGlobal.ImageToBase64(ICONS.ResizeImage(DefaultRAEImage, 14, 12));
		bRefsGenerated = false;
		EnumToStrId = new Dictionary<string, int>();
		StrIdToEnum = new Dictionary<int, string>();
		this.Game = Game;
		GamePrefix = RAE.RSGlobal.GetGamePrefix(Game);
		bOnlyConfig = true;
	}

	public static void SaveListsSize(GAMES game, short version, string outputFN)
	{
		eListCollection eListCollection2 = new eListCollection(game, version);
		FileStream fileStream = File.OpenWrite(outputFN);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		eList[] lists = eListCollection2.Lists;
		int num = 0;
		if (0 < (nint)lists.LongLength)
		{
			do
			{
				eList eList2 = lists[num];
				int listItemSize = eList.GetListItemSize(eList2, skipStrings: false);
				streamWriter.WriteLine(string.Concat(eList2.uListName + " ", listItemSize));
				num++;
			}
			while (num < (nint)lists.LongLength);
		}
		streamWriter.Close();
		fileStream.Close();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsListExist(string LIST_NAME)
	{
		return get_LI(LIST_NAME) != -1;
	}

	public void Encode_talk_proc()
	{
		int talk_proc_ListIndex = Get_talk_proc_ListIndex();
		if (talk_proc_ListIndex > -1 && talk_proc_ListIndex < ListCount)
		{
			byte[] listOffsetData = Lists[talk_proc_ListIndex].listOffsetData;
			if (listOffsetData != null)
			{
				byte[] listOffsetData2 = SecretEncrypter.EncryptBytes(listOffsetData, bBase64: false);
				Lists[talk_proc_ListIndex].listOffsetData = listOffsetData2;
			}
		}
		GC.KeepAlive(this);
	}

	public void DecodeLogins()
	{
		int nPC_TALK_ListIndex = Get_NPC_TALK_ListIndex();
		bool flag;
		if (nPC_TALK_ListIndex >= 0 && nPC_TALK_ListIndex < ListCount)
		{
			eList eList2 = Lists[nPC_TALK_ListIndex];
			if (eList2.NPC_TALK != null)
			{
				int version = Version;
				int num = ((version == 1488 || version >= 30000) ? 1 : 0);
				if ((byte)num == 0)
				{
					ref EL_COMPUTER_DATA nPC_TALK = ref eList2.NPC_TALK;
					RealTimeStamp = (uint)nPC_TALK.timestamp;
					EL_COMPUTER_DATA eL_COMPUTER_DATA = nPC_TALK;
					byte[] array = new byte[eL_COMPUTER_DATA.len];
					int num2 = 0;
					byte[] body = eL_COMPUTER_DATA.body;
					if (0 < (nint)body.LongLength)
					{
						do
						{
							array[num2] = (byte)(eL_COMPUTER_DATA.tag[3 - num2 % 4] ^ body[num2]);
							num2++;
							eL_COMPUTER_DATA = nPC_TALK;
							body = eL_COMPUTER_DATA.body;
						}
						while (num2 < (nint)body.LongLength);
					}
					ProtectionStatus = ELEMENTS_PROTECTION_STATUS.UNKNOWN;
					if ((nint)array.LongLength > 12)
					{
						switch (array[0])
						{
						case 1:
							ProtectionStatus = ELEMENTS_PROTECTION_STATUS.PROTECTED_BY_LOGIN;
							break;
						case 0:
							ProtectionStatus = ELEMENTS_PROTECTION_STATUS.UNPROTECTED;
							break;
						}
					}
					if (ProtectionStatus != ELEMENTS_PROTECTION_STATUS.UNKNOWN)
					{
						flag = false;
						int num3 = (ProtectionVersion = array[1]);
						if (num3 > 6)
						{
							ProtectionVersion = 0;
							int num4 = array[1];
							int num5 = array.Length;
							flag = num5 > num4 + 3;
							byte[] array2 = new byte[num4];
							byte[] array3 = new byte[num5 - num4 - 2];
							Array.Copy(array, 2, array2, 0, num4);
							Array.Copy(array, num4 + 2, array3, 0, array3.Length);
							RSCrypt rSCrypt = new RSCrypt(array2);
							char[] separator = new char[1] { '\n' };
							AllowedLogins = rSCrypt.DecryptString(array3).Split(separator);
						}
						else
						{
							if (num3 != 0)
							{
								if (num3 != 1 && num3 != 2 && num3 != 3)
								{
									goto IL_0420;
								}
							}
							else
							{
								ProtectionVersion = 2;
							}
							BinaryReader binaryReader = new BinaryReader(new MemoryStream(array));
							binaryReader.BaseStream.Position = 2L;
							if (binaryReader.ReadInt32() == binaryReader.BaseStream.Length)
							{
								RealTimeStamp = binaryReader.ReadUInt32();
								IsUsersCanEditPermissions = binaryReader.ReadBoolean();
								IsElementsEncrypted = binaryReader.ReadBoolean();
								int count = binaryReader.ReadInt32();
								int num6 = binaryReader.ReadInt32();
								int count2 = binaryReader.ReadInt32();
								int count3 = binaryReader.ReadInt32();
								byte[] key = binaryReader.ReadBytes(count);
								byte[] array4 = null;
								if (num6 > 0)
								{
									array4 = binaryReader.ReadBytes(num6);
								}
								byte[] input = binaryReader.ReadBytes(count2);
								binaryReader.ReadBytes(count3);
								byte[] array5 = binaryReader.ReadBytes(16);
								RSCrypt rSCrypt2 = null;
								if (ProtectionVersion < 3)
								{
									rSCrypt2 = new RSCrypt(key);
								}
								byte[] key2 = null;
								byte[] array6;
								if (rSCrypt2 != null)
								{
									array6 = rSCrypt2.DecryptBytes(input, bBase64: true);
									if (array4 != null)
									{
										key2 = rSCrypt2.DecryptBytes(array4, bBase64: false);
									}
								}
								else
								{
									array6 = RAE.RSGlobal.MapDecrypt(input, key);
									if (array4 != null)
									{
										key2 = RAE.RSGlobal.MapDecrypt(array4, key);
									}
								}
								if (RAE.RSGlobal.IsArraysEquals(array5, RSMD5.GetBytes(array6)))
								{
									char[] separator2 = new char[1] { '\n' };
									AllowedLogins = Encoding.UTF8.GetString(array6).Split(separator2);
									if (array4 != null)
									{
										ElementsCrypter = new ELEMENTS_CRYPTER(key2);
									}
									flag = true;
								}
							}
							binaryReader.Close();
						}
						goto IL_0420;
					}
					IsElementsAllowed = true;
					nPC_TALK.ComputerName = Encoding.UTF8.GetString(array);
					goto IL_055d;
				}
			}
		}
		AllowedLogins = new string[1] { License.GetStaticUserName() };
		IsElementsAllowed = true;
		return;
		IL_0420:
		int num7 = ((ProtectionVersion > RAE.RSGlobal.MAX_SUPPORTED_PROTECTION_VERSION) ? 1 : 0);
		IsProtectionVersionNotSupported = (byte)num7 != 0;
		int num8;
		if (flag)
		{
			if (ProtectionStatus != ELEMENTS_PROTECTION_STATUS.UNPROTECTED && !License.Licenses.IgnoreElProtectionByLogin)
			{
				string staticUserName = License.GetStaticUserName();
				string[] allowedLogins = AllowedLogins;
				if (allowedLogins == null || allowedLogins.Length == 0 || Array.IndexOf(allowedLogins, staticUserName) <= -1)
				{
					num8 = 0;
					goto IL_0505;
				}
			}
			num8 = 1;
			goto IL_0505;
		}
		int num9 = ((ProtectionStatus == ELEMENTS_PROTECTION_STATUS.UNPROTECTED || License.Licenses.IgnoreElProtectionByLogin) ? 1 : 0);
		IsElementsAllowed = (byte)num9 != 0;
		goto IL_04d8;
		IL_04d8:
		if (AllowedLogins == null)
		{
			AllowedLogins = new string[1] { License.GetStaticUserName() };
		}
		goto IL_055d;
		IL_0505:
		byte b = (byte)num8;
		IsElementsAllowed = b != 0;
		if (b != 0 && IsElementsEncrypted && ElementsCrypter != null)
		{
			if (!IsProtectionVersionNotSupported)
			{
				DecryptElements();
			}
			else
			{
				IsElementsAllowed = false;
			}
		}
		goto IL_04d8;
		IL_055d:
		string[] allowedLogins2 = AllowedLogins;
		if (allowedLogins2 == null || allowedLogins2.Length == 0 || allowedLogins2[0] == "")
		{
			AllowedLogins = new string[1] { License.GetStaticUserName() };
		}
	}

	public void DecryptElements()
	{
		ElementsCrypter.Reset();
		GetFieldsToEncrypt(IsDecrypt: true);
		Dictionary<int, int[]>.Enumerator enumerator = FieldsToEncrypt.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				int key = ((KeyValuePair<int, int[]>)(object)valueType).Key;
				int[] value = ((KeyValuePair<int, int[]>)(object)valueType).Value;
				int itemsCount = GetItemsCount(key);
				int num = 0;
				if (0 >= itemsCount)
				{
					continue;
				}
				int num2 = value.Length;
				do
				{
					int num3 = 0;
					if (0 < num2)
					{
						do
						{
							int num4 = value[num3];
							Lists[key].elementValues[num][num4] = ElementsCrypter.DecodeValue((float)Lists[key].elementValues[num][num4]);
							num3++;
							num2 = value.Length;
						}
						while (num3 < num2);
					}
					num++;
				}
				while (num < itemsCount);
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
	}

	public void UpdateNamesCache(int l)
	{
		if (l == addons_l)
		{
			AddonsCollection addons = Addons;
			if (addons != null && addons.bLoaded)
			{
				eList eList2 = Lists[l];
				ref string[] namesCache = ref eList2.NamesCache;
				if (namesCache != null)
				{
					string[] array = namesCache;
					if ((nint)array.LongLength == eList2.ItemCount)
					{
						goto IL_0101;
					}
					if (array != null)
					{
						Array array2 = array;
						Array.Clear(array2, 0, array2.Length);
					}
				}
				int num = Lists[l].elementValues.Length;
				namesCache = new string[num];
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						AddonsCollection addons2 = Addons;
						namesCache[num2] = addons2.GetAddonNameByID(GetIdFast(l, num2)).ToLowerInvariant();
						num2++;
					}
					while (num2 < num);
				}
				goto IL_0101;
			}
		}
		Lists[l].UpdateNamesCache();
		goto IL_0101;
		IL_0101:
		GC.KeepAlive(this);
	}

	public void UpdateNamesCache()
	{
		int[] allLists = AllLists;
		int num = 0;
		if (0 < (nint)allLists.LongLength)
		{
			do
			{
				UpdateNamesCache(allLists[num]);
				num++;
			}
			while (num < (nint)allLists.LongLength);
		}
	}

	public void UpdateItemCount()
	{
		ItemCount = 0;
		int num = 0;
		eList[] lists = Lists;
		if (0 >= (nint)lists.LongLength)
		{
			return;
		}
		do
		{
			object[][] elementValues = lists[num].elementValues;
			if (elementValues != null)
			{
				ItemCount = (int)((nint)elementValues.LongLength + ItemCount);
			}
			num++;
		}
		while (num < (nint)lists.LongLength);
	}

	public void RemoveItem(int ListIndex, int ElementIndex)
	{
		Lists[ListIndex].RemoveItem(ElementIndex);
		FileChanged = true;
		ResetCachedList(ListIndex);
	}

	public ITEMPOS AddItem(int ListIndex, [MarshalAs(UnmanagedType.U1)] bool bSetUniqueID, ref int id, string Name)
	{
		object[] array = CreateEmptyItem(ListIndex);
		if (bSetUniqueID)
		{
			id = GetFreeID(ListIndex, ref id);
		}
		array[0] = id;
		int nameFieldIndex = Lists[ListIndex].NameFieldIndex;
		array[nameFieldIndex] = RAE.RSGlobal.ToBytesW(Name, 32);
		int num = Lists[ListIndex].AddItem(array);
		ItemChanged(ListIndex, num);
		FileChanged = true;
		return new ITEMPOS(ListIndex, num);
	}

	public void AddItem(int l, int e, object[] ItemValues)
	{
		Lists[l].AddItem(e, ItemValues);
		ResetCachedList(l);
		ItemChanged(l, e);
		FileChanged = true;
	}

	public int AddItem(int ListIndex, object[] ItemValues)
	{
		int num = Lists[ListIndex].AddItem(ItemValues);
		ItemChanged(ListIndex, num);
		FileChanged = true;
		return num;
	}

	public void ItemChanged(int l, int e)
	{
		eList eList2 = Lists[l];
		object[][] elementValues = eList2.elementValues;
		if (e < (nint)elementValues.LongLength)
		{
			eList2.IDs[e] = (int)elementValues[e][0];
		}
		Dictionary<int, ITEMINFO> dictionary = ItemsCache[l];
		if (dictionary != null && dictionary.ContainsKey(e))
		{
			ItemsCache[l].Remove(e);
		}
		FileChanged = true;
	}

	public void ItemChanged(ITEMPOS ItemPos)
	{
		ItemChanged(ItemPos.l, ItemPos.e);
	}

	public string GetOffset(int ListIndex)
	{
		string result = BitConverter.ToString(Lists[ListIndex].listOffsetData);
		GC.KeepAlive(this);
		return result;
	}

	public void SetOffset(int ListIndex, string Offset)
	{
		if (Offset != "")
		{
			string[] array = Offset.Split('-');
			Lists[ListIndex].listOffsetData = new byte[(nint)array.LongLength];
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					Lists[ListIndex].listOffsetData[num] = Convert.ToByte(array[num], 16);
					num++;
				}
				while (num < (nint)array.LongLength);
			}
		}
		else
		{
			Lists[ListIndex].listOffsetData = new byte[0];
		}
	}

	public string GetAddonValue(int e, int f)
	{
		if (IsFloatAddon(0, e, f))
		{
			string result = BitConverter.ToSingle(BitConverter.GetBytes((int)Lists[0].elementValues[e][f]), 0).ToString();
			GC.KeepAlive(this);
			return result;
		}
		string result2 = ((int)Lists[0].elementValues[e][f]).ToString();
		GC.KeepAlive(this);
		return result2;
	}

	public string GetValue(ITEMPOS ItemPos, string field_name)
	{
		int num = Lists[ItemPos.l].get_fields(field_name);
		GC.KeepAlive(this);
		return (num <= -1) ? "" : GetValue(ItemPos.l, ItemPos.e, num);
	}

	public string GetValue(int ListIndex, int ElementIndex, int FieldIndex)
	{
		string result;
		if (IsFloatAddon(ListIndex, ElementIndex, FieldIndex))
		{
			result = GetAddonValue(ElementIndex, FieldIndex);
		}
		else
		{
			switch (GetFieldType(ListIndex, ElementIndex, FieldIndex))
			{
			case FIELDTYPE.MaskId:
			{
				int valueIFast = Lists[ListIndex].GetValueIFast(ElementIndex, FieldIndex);
				GC.KeepAlive(this);
				result = CStorage.GetGamePricePW(valueIFast).ToString();
				break;
			}
			case (FIELDTYPE)90:
				result = RAE.RSGlobal.Color2HTML(global::RSGlobal.RSGlobal.Bgab2Argb((byte[])Lists[ListIndex].elementValues[ElementIndex][FieldIndex])).ToUpper();
				break;
			default:
				result = Lists[ListIndex].GetValue(ElementIndex, FieldIndex);
				break;
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public string GetValue(int ListIndex, int ElementIndex, string FieldUName)
	{
		int num = Lists[ListIndex].get_fields(FieldUName);
		if (num > -1)
		{
			GC.KeepAlive(this);
			return GetValue(ListIndex, ElementIndex, num);
		}
		return null;
	}

	public string GetValue(ITEMPOS ip, int f)
	{
		return GetValue(ip.l, ip.e, f);
	}

	public string GetValue(FIELDPOS fieldpos)
	{
		return GetValue(fieldpos.l, fieldpos.e, fieldpos.f);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFloatAddon(int e)
	{
		GAMES game = Game;
		if (game != GAMES.SW && game != GAMES.ROG && game != GAMES.TOS)
		{
			int num = addons_l;
			int id = Lists[num].getid(e);
			GC.KeepAlive(this);
			FIELD_DATA_TYPE_ENUM customAddonType = CommonStorage.AParams.GetCustomAddonType(id);
			if (customAddonType > FIELD_DATA_TYPE_ENUM.Unknown)
			{
				GC.KeepAlive(this);
				return customAddonType == FIELD_DATA_TYPE_ENUM.Float;
			}
			int num2 = 3;
			num2 = ((Game != GAMES.PW) ? 4 : num2);
			return (int)Lists[0].elementValues[e][num2] > 500000000;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFloatAddon(int l, int e, int f)
	{
		GAMES game = Game;
		if (game != GAMES.SW && game != GAMES.ROG && game != GAMES.TOS)
		{
			int num = addons_l;
			if (l == num)
			{
				int num2 = 3;
				num2 = ((game != GAMES.PW) ? 4 : num2);
				if (f >= num2)
				{
					int num3 = num;
					int id = Lists[num3].getid(e);
					GC.KeepAlive(this);
					FIELD_DATA_TYPE_ENUM customAddonType = CommonStorage.AParams.GetCustomAddonType(id);
					if (customAddonType > FIELD_DATA_TYPE_ENUM.Unknown)
					{
						GC.KeepAlive(this);
						int num4 = ((f < num2 + 2 && customAddonType == FIELD_DATA_TYPE_ENUM.Float) ? 1 : 0);
						return (byte)num4 != 0;
					}
					if ((int)Lists[0].elementValues[e][f] > 500000000)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	public decimal GetValueDecimal(int l, int e, int f)
	{
		if (IsFloatAddon(l, e, f))
		{
			float value = BitConverter.ToSingle(BitConverter.GetBytes((int)Lists[0].elementValues[e][f]), 0);
			decimal result = RAE.RSGlobal.ToDecimalSafe(value);
			GC.KeepAlive(this);
			return result;
		}
		decimal num = default(decimal);
		if (GetFieldType(l, e, f) == FIELDTYPE.MaskId && Game == GAMES.PW)
		{
			int valueIFast = Lists[l].GetValueIFast(e, f);
			GC.KeepAlive(this);
			num = CStorage.GetGamePricePW(valueIFast);
		}
		else
		{
			num = Lists[l].GetValueDecimal(e, f);
		}
		GC.KeepAlive(this);
		return num;
	}

	public decimal GetValueDecimal(FIELDPOS fp)
	{
		return GetValueDecimal(fp.l, fp.e, fp.f);
	}

	public decimal GetValueDecimal(int l, int e, string field_name)
	{
		int num = Lists[l].get_fields(field_name);
		GC.KeepAlive(this);
		return (num <= -1) ? 0m : GetValueDecimal(l, e, num);
	}

	public float GetValueF(int l, int e, string field_name)
	{
		int num = Lists[l].get_fields(field_name);
		GC.KeepAlive(this);
		if (num > -1)
		{
			float valueF = Lists[l].GetValueF(e, num);
			GC.KeepAlive(this);
			return valueF;
		}
		return 0f;
	}

	public float GetValueF(ITEMPOS ItemPos, string field_name)
	{
		int num = Lists[ItemPos.l].get_fields(field_name);
		GC.KeepAlive(this);
		if (num > -1)
		{
			int e = ItemPos.e;
			float valueF = Lists[ItemPos.l].GetValueF(e, num);
			GC.KeepAlive(this);
			return valueF;
		}
		return 0f;
	}

	public float GetValueF(int ListIndex, int ElementIndex, int FieldIndex)
	{
		float valueF = Lists[ListIndex].GetValueF(ElementIndex, FieldIndex);
		GC.KeepAlive(this);
		return valueF;
	}

	public float GetValueF(FIELDPOS fieldpos)
	{
		int f = fieldpos.f;
		int e = fieldpos.e;
		float valueF = Lists[fieldpos.l].GetValueF(e, f);
		GC.KeepAlive(this);
		return valueF;
	}

	public double GetValueD(int ListIndex, int ElementIndex, int FieldIndex)
	{
		double valueD = Lists[ListIndex].GetValueD(ElementIndex, FieldIndex);
		GC.KeepAlive(this);
		return valueD;
	}

	public double GetValueD(FIELDPOS fieldpos)
	{
		int f = fieldpos.f;
		int e = fieldpos.e;
		double valueD = Lists[fieldpos.l].GetValueD(e, f);
		GC.KeepAlive(this);
		return valueD;
	}

	public int GetValueI(int l, int e, int f)
	{
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		return valueIFast;
	}

	public int GetValueI(int l, int e, string field_name)
	{
		int num = Lists[l].get_fields(field_name);
		GC.KeepAlive(this);
		int result;
		if (num > -1)
		{
			result = Lists[l].GetValueIFast(e, num);
			GC.KeepAlive(this);
		}
		else
		{
			result = 0;
		}
		return result;
	}

	public int GetValueI(FIELDPOS fieldpos)
	{
		int f = fieldpos.f;
		int e = fieldpos.e;
		int l = fieldpos.l;
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		return valueIFast;
	}

	public int GetValueI(ITEMPOS ItemPos, int f)
	{
		int e = ItemPos.e;
		int l = ItemPos.l;
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		return valueIFast;
	}

	public int GetValueI(ITEMPOS ItemPos, string field_name)
	{
		int num = Lists[ItemPos.l].get_fields(field_name);
		GC.KeepAlive(this);
		int result;
		if (num > -1)
		{
			int e = ItemPos.e;
			int l = ItemPos.l;
			result = Lists[l].GetValueIFast(e, num);
			GC.KeepAlive(this);
		}
		else
		{
			result = 0;
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(int l, int e, int f, string Value, [MarshalAs(UnmanagedType.U1)] bool AutoSaveStage)
	{
		if (AutoSaveStage)
		{
			int[] fieldsindices = new int[1] { f };
			int[] itemsindices = new int[1] { e };
			ActionsHistory.stChangeFields(l, itemsindices, fieldsindices, -1, null);
		}
		if (f == 0)
		{
			if (!global::RSGlobal.RSGlobal.IsNumber(Value))
			{
				Value = "0";
			}
			int old_id = Lists[l].getid(e);
			GC.KeepAlive(this);
			Notes.IDChanged(l, old_id, global::RSGlobal.RSGlobal.UIntParseFast(Value));
		}
		if (string.IsNullOrWhiteSpace(Value) && IsNumericType(l, f))
		{
			if (Game == GAMES.FW)
			{
				eList eList2 = Lists[l];
				if (eList2.ListType == ItemType.FW_ITEM_TRADE_PAGE_CONFIG)
				{
					ref string reference = ref eList2.elementFields[f];
					int num = ((reference.Contains("repu") && reference.EndsWith("id")) ? 1 : 0);
					if ((byte)num != 0)
					{
						Value = "4294967295";
						goto IL_019f;
					}
				}
			}
			Value = "0";
		}
		goto IL_019f;
		IL_012b:
		bool flag;
		if (AutoSaveStage)
		{
			if (flag)
			{
				ActionsHistory.Complete();
			}
			else
			{
				ActionsHistory.CancelLastStage(cancelSuperStage: false);
			}
		}
		goto IL_02ec;
		IL_0161:
		FileChanged = true;
		ItemChanged(l, e);
		if (AutoSaveStage)
		{
			if (l == addons_l)
			{
				Addons.Refresh();
			}
			goto IL_012b;
		}
		goto IL_02ec;
		IL_02ec:
		GC.KeepAlive(this);
		return flag;
		IL_019f:
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		bool flag2 = false;
		if (IsFloatAddon(l, e, f))
		{
			float value = Convert.ToSingle(Value);
			Value = BitConverter.ToInt32(BitConverter.GetBytes(value), 0).ToString();
		}
		else if (fieldType == FIELDTYPE.MaskId)
		{
			if (!global::RSGlobal.RSGlobal.IsNumber(Value))
			{
				Value = "0";
			}
			int price = global::RSGlobal.RSGlobal.UIntParseFast(Value);
			Value = CStorage.GetElementPricePW(price).ToString();
		}
		else
		{
			if (fieldType == (FIELDTYPE)90)
			{
				Value = Value.Trim();
				if (Value.StartsWith("#") || Value.StartsWith("^"))
				{
					Value = Value.Substring(1);
				}
				object obj = null;
				try
				{
					obj = RSCommon.HexToColor_o(Value);
				}
				catch
				{
				}
				if (obj != null)
				{
					byte[] array = global::RSGlobal.RSGlobal.Rgb2Bgab((Color)obj);
					Lists[l].elementValues[e][f] = array;
				}
				flag2 = true;
			}
			flag = flag2;
			if (flag2)
			{
				goto IL_0161;
			}
		}
		if (flag = Lists[l].SetValue(e, f, Value))
		{
			goto IL_0161;
		}
		goto IL_012b;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(int ListIndex, int ElementIndex, int FieldIndex, string Value)
	{
		return SetValue(ListIndex, ElementIndex, FieldIndex, Value, AutoSaveStage: true);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(FIELDPOS fieldpos, string Value)
	{
		int f = fieldpos.f;
		int e = fieldpos.e;
		int l = fieldpos.l;
		return SetValue(l, e, f, Value, AutoSaveStage: true);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(ITEMPOS ItemPos, string FieldUName, string Value, [MarshalAs(UnmanagedType.U1)] bool AutoSaveStage)
	{
		int num = Lists[ItemPos.l].get_fields(FieldUName);
		if (num > -1)
		{
			GC.KeepAlive(this);
			return SetValue(ItemPos.l, ItemPos.e, num, Value, AutoSaveStage);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(ITEMPOS ItemPos, string FieldUName, string Value)
	{
		int num = Lists[ItemPos.l].get_fields(FieldUName);
		if (num > -1)
		{
			GC.KeepAlive(this);
			int e = ItemPos.e;
			int l = ItemPos.l;
			return SetValue(l, e, num, Value, AutoSaveStage: true);
		}
		return false;
	}

	public void SetValueI(int ListIndex, int ElementIndex, int FieldIndex, int Value, [MarshalAs(UnmanagedType.U1)] bool AutoSaveStage)
	{
		if (AutoSaveStage)
		{
			int[] fieldsindices = new int[1] { FieldIndex };
			int[] itemsindices = new int[1] { ElementIndex };
			ActionsHistory.stChangeFields(ListIndex, itemsindices, fieldsindices, -1, null);
		}
		if (Lists[ListIndex].elementTypes[FieldIndex] == "int")
		{
			Lists[ListIndex].elementValues[ElementIndex][FieldIndex] = Value;
		}
		else
		{
			Lists[ListIndex].elementValues[ElementIndex][FieldIndex] = (uint)Value;
		}
		if (AutoSaveStage)
		{
			ActionsHistory.Complete();
		}
		GC.KeepAlive(this);
	}

	public void SetValueI(ITEMPOS ItemPos, int FieldIndex, int Value, [MarshalAs(UnmanagedType.U1)] bool AutoSaveStage)
	{
		SetValueI(ItemPos.l, ItemPos.e, FieldIndex, Value, AutoSaveStage);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetNum(int ListIndex, int ElementIndex, int FieldIndex, decimal Value)
	{
		if (FieldIndex == 0)
		{
			int old_id = Lists[ListIndex].getid(ElementIndex);
			GC.KeepAlive(this);
			Notes.IDChanged(ListIndex, old_id, Convert.ToInt32(Value));
		}
		if (IsFloatAddon(ListIndex, ElementIndex, FieldIndex))
		{
			Value = BitConverter.ToInt32(BitConverter.GetBytes((float)Value), 0);
		}
		else if (GetFieldType(ListIndex, ElementIndex, FieldIndex) == FIELDTYPE.MaskId)
		{
			decimal num = 2147483647m;
			if (Value > num)
			{
				Value = 2147483647m;
			}
			else if (Value < default(decimal))
			{
				Value = default(decimal);
			}
			Value = CStorage.GetElementPricePW(decimal.ToInt32(Value));
		}
		bool result;
		if (result = Lists[ListIndex].SetValue(ElementIndex, FieldIndex, Value))
		{
			FileChanged = true;
			ItemChanged(ListIndex, ElementIndex);
			if (ListIndex == 0)
			{
				Addons.Refresh();
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldChanged(int l, int e, int f)
	{
		vITEMPOS item = new vITEMPOS
		{
			l = l,
			e = e
		};
		bool result = ActionsHistory.IsItemChanged(item, f, FILES_ENUM.ELEMENTS);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(int l, int e)
	{
		bool result = IsItemChanged(new vITEMPOS
		{
			l = l,
			e = e
		});
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(vITEMPOS item)
	{
		if (RAE.RSGlobal.ELEMENTS_DEBUG)
		{
			return false;
		}
		bool result = ActionsHistory.IsItemChanged(item, -1, FILES_ENUM.ALL_FILES);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemChanged(ITEMPOS ItemPos)
	{
		vITEMPOS item = new vITEMPOS(ItemPos);
		bool result = IsItemChanged(item);
		GC.KeepAlive(this);
		return result;
	}

	public string GetTypeS(int ListIndex, int FieldIndex)
	{
		return Lists[ListIndex].elementTypes[FieldIndex];
	}

	public FIELD_DATA_TYPE_ENUM GetTypeFast(int l, int f)
	{
		return Lists[l].FieldDataTypes[f].data_type;
	}

	private CONFIG_LOADING_STATUS LoadConfig(BinaryReader br_elements)
	{
		if (LoadConfigOffline(br_elements) == CONFIG_LOADING_STATUS.None)
		{
			return CONFIG_LOADING_STATUS.None;
		}
		int num = 0;
		CONFIG_LOADING_STATUS cONFIG_LOADING_STATUS;
		do
		{
			if (br_elements != null)
			{
				br_elements.BaseStream.Position = 0L;
			}
			cONFIG_LOADING_STATUS = LoadConfigOffline(br_elements);
			num++;
		}
		while (cONFIG_LOADING_STATUS == CONFIG_LOADING_STATUS.Error && num < 3);
		return cONFIG_LOADING_STATUS;
	}

	public void LoadConfig(StreamReader sr, StreamReader fieldTypes_sr, StreamReader Localization_sr, StreamReader ExtraTypes_sr, StreamReader fieldSets_sr, [MarshalAs(UnmanagedType.U1)] bool bSetMainFieldsTypes)
	{
		ListCount = global::RSGlobal.RSGlobal.UIntParseFast(sr.ReadLine());
		int num = (ConversationListIndex = global::RSGlobal.RSGlobal.UIntParseFast(sr.ReadLine()));
		GAMES game = Game;
		if (game != GAMES.PW && game != GAMES.UNKNOWN_GAME && num != 999)
		{
			ConversationListIndex = ListCount - 1;
		}
		if (game == GAMES.PW)
		{
			short version = Version;
			if (version >= 350)
			{
				int num2 = version;
				int num3 = ((num2 == 1488 || num2 >= 30000) ? 1 : 0);
				if ((byte)num3 == 0 && ConversationListIndex != 999)
				{
					ConversationListIndex = ListCount - 1;
				}
			}
		}
		ListIndices = new Dictionary<string, int>((Lists = new eList[ListCount]).Length);
		int num4 = 0;
		if (0 < (nint)Lists.LongLength)
		{
			while (true)
			{
				string text = sr.ReadLine();
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				Lists[num4] = new eList();
				Lists[num4].ListIndex = num4;
				string text2 = Regex.Replace(text, "\\d+ - ", "");
				Lists[num4].ListName = text2;
				Lists[num4].uListName = text2;
				ListIndices.Add(Lists[num4].uListName, num4);
				Lists[num4].ListType = ParseListType(text2);
				string text3 = sr.ReadLine();
				if (Version != 32222)
				{
					if (text3 != "AUTO" && global::RSGlobal.RSGlobal.IsUIntFast(text3))
					{
						int num5 = global::RSGlobal.RSGlobal.UIntParseFast(text3);
						if (num4 == 0 && Version > 7)
						{
							num5 -= 4;
						}
						Lists[num4].listOffsetData = new byte[num5];
					}
					else
					{
						Lists[num4].sAutoOffset = text3;
					}
				}
				char[] separator = new char[1] { ';' };
				Lists[num4].elementFields = sr.ReadLine().Split(separator);
				char[] separator2 = new char[1] { ';' };
				Lists[num4].elementTypes = sr.ReadLine().Split(separator2);
				for (int i = 0; i < Lists[num4].elementTypes.Length; i++)
				{
					if (Lists[num4].elementTypes[i] == "int32")
					{
						Lists[num4].elementTypes[i] = "int";
					}
					else if (Lists[num4].elementTypes[i] == "uint32")
					{
						Lists[num4].elementTypes[i] = "uint";
					}
				}
				eList eList2 = Lists[num4];
				int num6 = eList2.elementTypes.Length;
				int num7 = eList2.elementFields.Length;
				if (num7 != num6)
				{
					Array.Resize(ref eList2.elementFields, num6);
					int num8 = num7 - 1;
					if (num8 < (nint)Lists[num4].elementFields.LongLength)
					{
						do
						{
							Lists[num4].elementFields[num8] = "—";
							num8++;
						}
						while (num8 < (nint)Lists[num4].elementFields.LongLength);
					}
				}
				if (bSetMainFieldsTypes && num4 != ConversationListIndex)
				{
					if (Game == GAMES.PW && text2 == "NPC_ESSENCE")
					{
						Lists[num4].NameFieldIndex = 1;
						Lists[num4].TypeFieldIndex = 2;
					}
					else
					{
						eList eList3 = Lists[num4];
						if ((nint)eList3.elementFields.LongLength > 1)
						{
							int num9 = Array.IndexOf(eList3.elementFields, "Name");
							if (num9 <= 0)
							{
								num9 = Array.IndexOf(eList3.elementFields, "name");
							}
							if (num9 <= 0)
							{
								num9 = Array.IndexOf(eList3.elementFields, "item_name");
							}
							if (num9 <= 0)
							{
								num9 = Array.IndexOf(eList3.elementFields, "object_name");
							}
							if (num9 > 0)
							{
								Lists[num4].NameFieldIndex = num9;
								int num10 = Array.IndexOf(eList3.elementFields, "id_major_type");
								if (num10 > 0)
								{
									Lists[num4].TypeFieldIndex = num10;
								}
								int num11 = Array.IndexOf(eList3.elementFields, "id_sub_type");
								if (num11 > 0)
								{
									Lists[num4].SubTypeFieldIndex = num11;
								}
							}
							else
							{
								string text4 = "Type";
								if (eList3.FriendlyFields[1].ToString() == text4)
								{
									Lists[num4].TypeFieldIndex = 1;
									string text5 = "Subtype";
									if (Lists[num4].FriendlyFields[2].ToString() == text5)
									{
										Lists[num4].SubTypeFieldIndex = 2;
										Lists[num4].NameFieldIndex = 3;
									}
									else
									{
										Lists[num4].NameFieldIndex = 2;
									}
								}
								else
								{
									string text6 = "Subtype";
									if (Lists[num4].FriendlyFields[1].ToString() == text6)
									{
										Lists[num4].TypeFieldIndex = 1;
										Lists[num4].NameFieldIndex = 2;
									}
									else
									{
										Lists[num4].NameFieldIndex = 1;
									}
								}
							}
							GAMES game2 = Game;
							if (game2 == GAMES.ESO || game2 == GAMES.Chibi)
							{
								Lists[num4].IconFieldIndex = Array.IndexOf(Lists[num4].elementFields, "Icon");
							}
						}
					}
				}
				num4++;
				if (num4 < (nint)Lists.LongLength)
				{
					continue;
				}
				break;
			}
		}
		sr.Close();
		CROSS_LISTS = ListIndices;
		if (!bOnlyConfig)
		{
			if (fieldTypes_sr != null)
			{
				ParseFieldTypes(fieldTypes_sr, bUserTypes: false);
			}
			string text7 = "_UserTypes.csv";
			string gamePrefix = GamePrefix;
			string text8 = "\\UserData\\";
			if (File.Exists(UserCustomTypesFN = string.Concat(string.Concat(Application.StartupPath + text8, gamePrefix), text7)))
			{
				ParseFieldTypes(File.OpenText(UserCustomTypesFN), bUserTypes: true);
			}
		}
		this.Localization_sr = Localization_sr;
		LoadLocalization();
		string text9 = "_HintFields.csv";
		string gamePrefix2 = GamePrefix;
		string text10 = "\\UserData\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text10, gamePrefix2), text9);
		if (File.Exists(path))
		{
			ParseHintFields(File.OpenText(path));
		}
		if (fieldSets_sr != null)
		{
			ParseFieldSets(fieldSets_sr, bUser: false);
		}
		string text11 = "_FieldSets.csv";
		string gamePrefix3 = GamePrefix;
		string text12 = "\\UserData\\";
		if (File.Exists(UserFieldSetsFN = string.Concat(string.Concat(Application.StartupPath + text12, gamePrefix3), text11)))
		{
			ParseFieldSets(File.OpenText(UserCustomTypesFN), bUser: true);
		}
		GAMES game3 = Game;
		if (game3 != GAMES.ROG && game3 != GAMES.TOS)
		{
			ParseSpacesId();
		}
		ReplaceTypes();
		InitDecodedValues(ExtraTypes_sr);
		FillListsArrays();
	}

	public void LoadConfig(StreamReader sr, [MarshalAs(UnmanagedType.U1)] bool bSetMainFieldsTypes)
	{
		LoadConfig(sr, null, null, null, null, bSetMainFieldsTypes);
	}

	public void ParseFieldLang(StreamReader Localization_sr, [MarshalAs(UnmanagedType.U1)] bool bCheckExistence)
	{
		int num = 16777215;
		int num2 = 0;
		string text = null;
		try
		{
			bool flag = false;
			if (!bCheckExistence)
			{
				string text2 = "2";
				flag = Localization_sr.ReadLine() == text2;
				Localization_sr.ReadLine();
				Localization_sr.ReadLine();
				int num3 = global::RSGlobal.RSGlobal.UIntParseFast(Localization_sr.ReadLine());
				int regexCount = (flag ? num3 : 0);
				TranslatedFieldsGlobal = new FIELDS_TRANSLATER(num3, regexCount);
			}
			else
			{
				int num4 = 0;
				do
				{
					num4 = Localization_sr.BaseStream.ReadByte();
					switch (num4)
					{
					case -1:
						Localization_sr.Close();
						return;
					default:
						continue;
					case 64:
						break;
					}
					break;
				}
				while (num4 != 35);
				Stream baseStream = Localization_sr.BaseStream;
				long position = baseStream.Position;
				position += -1;
				baseStream.Position = position;
				flag = true;
			}
			FIELDS_TRANSLATER fIELDS_TRANSLATER = TranslatedFieldsGlobal;
			while (true)
			{
				text = Localization_sr.ReadLine();
				if (text == null)
				{
					break;
				}
				num2++;
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				if (text[0] == '@')
				{
					string[] array = text.Split(';');
					string lIST_NAME = array[0].Substring(1);
					string listName = array[1];
					num = get_LI(lIST_NAME);
					if (num > -1)
					{
						Lists[num].ListName = listName;
					}
				}
				else if (text[0] == '#')
				{
					if (text == "#ALL")
					{
						num = 16777215;
					}
					else if (text == "#ALL_EXTRA")
					{
						num = 16777215;
						bCheckExistence = true;
					}
					else
					{
						bCheckExistence = true;
						int num5 = text.IndexOf(":");
						string text3 = null;
						text3 = ((num5 <= -1) ? text.Substring(1) : text.Substring(num5 + 1, text.Length - num5 - 1));
						flag = true;
						string text4 = text3;
						if (text4[text4.Length - 1] == '~')
						{
							text3 = text3.Substring(0, text3.Length - 1);
							flag = true;
						}
						num = get_LI(text3);
						switch (num)
						{
						default:
							if (Lists[num].FieldsTranslation == null)
							{
								FIELDS_TRANSLATER fieldsTranslation = new FIELDS_TRANSLATER(8, 8);
								Lists[num].FieldsTranslation = fieldsTranslation;
							}
							fIELDS_TRANSLATER = Lists[num].FieldsTranslation;
							continue;
						case -1:
							fIELDS_TRANSLATER = null;
							continue;
						case 16777215:
							break;
						}
					}
					fIELDS_TRANSLATER = TranslatedFieldsGlobal;
				}
				else if (fIELDS_TRANSLATER != null)
				{
					string[] array2 = text.Split(';');
					string text5 = array2[0];
					string translated = array2[1];
					bool isRegex = false;
					if (text5[0] == '~')
					{
						isRegex = true;
						text5 = text5.Substring(1);
					}
					else if (flag)
					{
						isRegex = text5.Contains("$");
					}
					fIELDS_TRANSLATER.Add(text5, translated, bCheckExistence, isRegex);
				}
			}
			if (!RAE.RSGlobal.ELEMENTS_DEBUG)
			{
				for (int num6 = ListCount - 1; num6 >= 0; num6--)
				{
					if (!Lists[num6].ListName.Contains("_"))
					{
						eList eList2 = Lists[num6];
						if (!(eList2.ListName == eList2.uListName))
						{
							continue;
						}
					}
					Lists[num6].ListName = global::RSGlobal.RSGlobal.GetListFriendlyName(Lists[num6].ListName);
				}
			}
		}
		catch (Exception ex)
		{
			if (ex.GetType() == typeof(ApplicationException))
			{
				object[] vars = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
			else
			{
				string key = "line";
				ex.Data.Add(key, text);
				string key2 = "line_number";
				ex.Data.Add(key2, num2);
				string uListName = (Lists != null && num >= 0 && num < Lists.Length && Lists[num] != null)
					? Lists[num].uListName
					: "(lista não identificada)";
				string key3 = "ListName";
				ex.Data.Add(key3, uListName);
				string format = "{0} / {1}";
				string key4 = "Position";
				ex.Data.Add(key4, string.Format(format, Localization_sr.BaseStream.Position, Localization_sr.BaseStream.Length));
				MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		Localization_sr.Close();
		GC.KeepAlive(this);
	}

	public void ParseFieldTypes(StreamReader FieldTypes_sr, [MarshalAs(UnmanagedType.U1)] bool bUserTypes)
	{
		eList eList2 = null;
		string text = null;
		try
		{
			while (true)
			{
				switch (FieldTypes_sr.BaseStream.ReadByte())
				{
				case 35:
				{
					Stream baseStream = FieldTypes_sr.BaseStream;
					long position = baseStream.Position;
					position += -1;
					baseStream.Position = position;
					bool flag = false;
					while (true)
					{
						text = FieldTypes_sr.ReadLine();
						if (text == null)
						{
							break;
						}
						if (string.IsNullOrWhiteSpace(text))
						{
							continue;
						}
						if (text[0] == '#')
						{
							int num = text.IndexOf(":");
							string text2 = null;
							text2 = ((num <= -1) ? text.Substring(1) : text.Substring(num + 1, text.Length - num - 1));
							string text3 = text2;
							bool flag2 = text3[text3.Length - 1] == '~';
							flag = flag2;
							if (flag2)
							{
								text2 = text2.Substring(0, text2.Length - 1);
							}
							if (text2 == MATTER_TEMPLATE)
							{
								if (_matterTemplate == null)
								{
									_matterTemplate = new eList();
								}
								eList2 = _matterTemplate;
								flag = true;
							}
							else
							{
								int num2 = get_LI(text2);
								eList2 = ((num2 == -1) ? null : Lists[num2]);
							}
						}
						else
						{
							if (eList2 == null)
							{
								continue;
							}
							if (eList2.FieldTypesDB == null && !bUserTypes)
							{
								eList2.FieldTypesDB = new FIELD_TYPES_DB();
							}
							FIELD_TYPES_DB fieldTypesDB = eList2.FieldTypesDB;
							if (text.StartsWith("&"))
							{
								string text4 = text.Substring(1);
								if (text4 == MATTER_TEMPLATE)
								{
									eList matterTemplate = _matterTemplate;
									if (matterTemplate != null)
									{
										FIELD_TYPES_DB fieldTypesDB2 = matterTemplate.FieldTypesDB;
										if (fieldTypesDB2 != null)
										{
											fieldTypesDB2.CopyMembersTo(ref fieldTypesDB.Fields);
											continue;
										}
									}
									throw new Exception("MATTER_TEMPLATE list not initialized!");
								}
								int num3 = get_LI(text4);
								if (num3 > -1)
								{
									FIELD_TYPES_DB fieldTypesDB3 = Lists[num3].FieldTypesDB;
									if (fieldTypesDB3 != null)
									{
										fieldTypesDB3.CopyMembersTo(ref fieldTypesDB.Fields);
										continue;
									}
								}
								string text5 = " are not set!";
								throw new Exception(string.Concat("Fields for base list " + text4, text5));
							}
							string[] array = text.Split(';');
							string text6 = array[0];
							string text7 = null;
							text7 = (((nint)array.LongLength <= 1 || string.IsNullOrWhiteSpace(array[1])) ? text6 : array[1]);
							bool bRegex = false;
							if (text6[0] == '~')
							{
								bRegex = true;
								text6 = text6.Substring(1);
							}
							if (flag)
							{
								bRegex = text6.Contains("$");
							}
							fieldTypesDB.Add(text6, text7, bRegex, bUserTypes);
						}
					}
					goto end_IL_0327;
				}
				case -1:
					FieldTypes_sr.Close();
					return;
				}
				continue;
				end_IL_0327:
				break;
			}
		}
		catch (Exception ex)
		{
			if (ex.GetType() == typeof(ApplicationException))
			{
				object[] vars = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
			else
			{
				string key = "line";
				ex.Data.Add(key, text);
				string uListName = eList2 != null ? eList2.uListName : "(lista não identificada)";
				string key2 = "ListName";
				ex.Data.Add(key2, uListName);
				string format = "{0} / {1}";
				string key3 = "Position";
				ex.Data.Add(key3, string.Format(format, FieldTypes_sr.BaseStream.Position, FieldTypes_sr.BaseStream.Length));
				MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		FieldTypes_sr.Close();
		GC.KeepAlive(this);
	}

	public void LoadElements(string elFile, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		FileStream fs = null;
		BinaryReader br = null;
		Exception ex = null;
		try
		{
			fs = File.OpenRead(elFile);
			br = new BinaryReader(fs);
			switch (status = LoadConfig(br))
			{
			case CONFIG_LOADING_STATUS.Loading:
				unkVersion = true;
				break;
			case CONFIG_LOADING_STATUS.Loaded:
			{
				object[] vars3 = new object[1] { Version };
				TextStorage.TEXTS.ThrowEcxeptionT(553, vars3);
				break;
			}
			case (CONFIG_LOADING_STATUS)4:
				TextStorage.TEXTS.ThrowEcxeptionT(660, null);
				break;
			case (CONFIG_LOADING_STATUS)5:
				TextStorage.TEXTS.ThrowEcxeptionT(490, null);
				break;
			case (CONFIG_LOADING_STATUS)6:
				TextStorage.TEXTS.ThrowEcxeptionT(360, null);
				break;
			case (CONFIG_LOADING_STATUS)7:
				TextStorage.TEXTS.ThrowEcxeptionT(672, null);
				break;
			case (CONFIG_LOADING_STATUS)8:
			{
				string text = "";
				Exception ex2 = sharedException;
				if (ex2 != null)
				{
					text = ex2.Message;
				}
				object[] vars2 = new object[1] { text };
				TextStorage.TEXTS.ThrowEcxeptionT(359, vars2);
				break;
			}
			case (CONFIG_LOADING_STATUS)254:
				TextStorage.TEXTS.ThrowEcxeptionT(673, null);
				break;
			default:
			{
				object[] vars = new object[1] { sharedException.Message };
				TextStorage.TEXTS.ThrowEcxeptionT(483, vars);
				return;
			}
			case (CONFIG_LOADING_STATUS)255:
				TextStorage.TEXTS.ThrowEcxeptionT(552, null);
				break;
			case CONFIG_LOADING_STATUS.None:
				break;
			}
			DateTime lastWriteTime = File.GetLastWriteTime(elFile);
			TimeChange = lastWriteTime;
			if (unkVersion)
			{
				LoadFirst2IDs();
			}
			if (eList.IsElementsPacked(Game, Version) && !isFirstItems)
			{
				isPacked = true;
				br = UnpackElements(ref fs, ref br, Game, Version, Lists, ConversationListIndex, unkVersion, first2IDs);
			}
			if (unkVersion)
			{
				TryReadUnknownVersion(br);
			}
			else if (!bMultithread && !CommonStorage.AParams.DisableParallelElementsLoading)
			{
				ReadKnownVersionParallel(br, isFirstItems);
			}
			else
			{
				ReadKnownVersion(br, isFirstItems);
			}
			int num = (int)(br.BaseStream.Length - br.BaseStream.Position);
			if ((uint)(num - 1) <= 99999998u)
			{
				BytesAfterEndOfFile = br.ReadBytes(num);
			}
			LoadLastAddonsID();
			FileName = elFile;
			FileLoaded = true;
		}
		catch (Exception ex3)
		{
			Lists = null;
			FileLoaded = false;
			if (ex3.GetType() == typeof(ApplicationException) && sharedException == null)
			{
				object[] vars4 = new object[1] { ex3.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars4);
				ex = ex3;
				string key = "notexception";
				ex3.Data.Add(key, true);
			}
			else
			{
				Exception ex4 = sharedException;
				Exception ex5 = ((ex4 == null) ? ex3 : ex4);
				ex = ex5;
				GAMES game = Game;
				string key2 = "EL Game";
				ex5.Data.Add(key2, (int)game);
				short version = Version;
				string key3 = "EL Version";
				ex5.Data.Add(key3, version);
				short version2 = Version;
				string key4 = "EL Signature";
				ex5.Data.Add(key4, version2);
				uint timeStamp = TimeStamp;
				string key5 = "EL TimeStamp";
				ex5.Data.Add(key5, timeStamp);
				string key6 = "EL File";
				ex5.Data.Add(key6, elFile);
				if (fs != null)
				{
					string format = "{0} / {1}";
					string key7 = "Position";
					ex5.Data.Add(key7, string.Format(format, fs.Position, fs.Length));
				}
			}
		}
		finally
		{
			br?.Close();
			fs?.Close();
			CONFIG_LOADING_STATUS cONFIG_LOADING_STATUS = status;
			if (cONFIG_LOADING_STATUS == (CONFIG_LOADING_STATUS)5 || cONFIG_LOADING_STATUS == (CONFIG_LOADING_STATUS)6 || cONFIG_LOADING_STATUS == (CONFIG_LOADING_STATUS)7 || cONFIG_LOADING_STATUS == (CONFIG_LOADING_STATUS)254)
			{
				License.Unregister(bDeleteLicense: true);
				int num2 = (int)status;
				RAE.RSGlobal.End("License is invalid: " + num2, null);
			}
		}
		if (ex == null)
		{
			return;
		}
		int configCount = ConfigCount;
		if (configCount > 1 && ++ConfigIndex < configCount)
		{
			LoadElements(elFile, isFirstItems);
			return;
		}
		string key8 = "notexception";
		if (!ex.Data.Contains(key8))
		{
			MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		sharedException = ex;
	}

	public static BinaryReader UnpackElements(ref FileStream fs, ref BinaryReader br, GAMES Game, short Version, eList[] Lists, int ConversationListIndex, [MarshalAs(UnmanagedType.U1)] bool unkVersion, ID_2[] first2IDs)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		for (int i = 0; i < (nint)Lists.LongLength; i++)
		{
			Application.DoEvents();
			if (i == ConversationListIndex)
			{
				int conversationListLength = eList.GetConversationListLength(br);
				binaryWriter.Write(br.ReadBytes(conversationListLength));
				continue;
			}
			if (Game == GAMES.PW && i == 0)
			{
				byte[] buffer = Read_PW_ZeroOffsets(br, Version);
				binaryWriter.Write(buffer);
			}
			int num = eList.GetListItemSize(Lists[i], skipStrings: false);
			int num2 = ((Game == GAMES.ROG || Game == GAMES.TOS) ? 1 : 0);
			bool flag = (byte)num2 != 0;
			int num3 = -1;
			int num4 = -1;
			if (flag)
			{
				num3 = br.ReadInt32();
				num4 = br.ReadInt32();
				num = br.ReadInt32();
			}
			uint num5 = br.ReadUInt32();
			byte[][] array = new byte[0][];
			int[] array2 = new int[num5];
			bool flag2 = false;
			if (num5 != 0)
			{
				short[] array3 = new short[num5];
				uint num6 = 0u;
				if (0 < num5)
				{
					do
					{
						array2[num6] = (int)br.ReadUInt32();
						if (unkVersion && i < (nint)first2IDs.LongLength)
						{
							switch (num6)
							{
							case 0u:
								first2IDs[i].id1 = array2[0];
								break;
							case 1u:
								first2IDs[i].id2 = array2[1];
								break;
							}
						}
						short num7 = (short)br.ReadUInt16();
						array3[num6] = num7;
						num6++;
					}
					while (num6 < num5);
				}
				br.ReadUInt32();
				array = new byte[num5][];
				for (uint num8 = 0u; num8 < num5; num8++)
				{
					byte[] array4 = br.ReadBytes(array3[num8]);
					byte[] array5 = null;
					if (flag)
					{
						array5 = ZlibHelpers.Uncompress_SharpZipLib(array4, num);
					}
					else
					{
						bool flag3 = false;
						try
						{
							int num9 = num;
							array5 = Lists[i].mppc_unmanaged.decompress(array4, num9);
							if (num9 != num)
							{
								num = num9;
								flag2 = true;
							}
							flag3 = true;
						}
						catch
						{
						}
						if (!flag3)
						{
							array5 = TryDecompressUnknownVersion(array4, num);
							int num10 = array5.Length;
							if (num10 != num)
							{
								num = num10;
								flag2 = true;
							}
						}
					}
					array[num8] = array5;
				}
			}
			if (!flag && flag2)
			{
				uint num11 = 0u;
				if (0 < num5)
				{
					do
					{
						if ((nint)array[num11].LongLength != num)
						{
							array[num11] = new byte[num];
						}
						num11++;
					}
					while (num11 < num5);
				}
			}
			int value = ((num3 <= -1) ? Lists[i]._idSpace : num3);
			binaryWriter.Write(value);
			int value2 = ((num4 > -1) ? num4 : i);
			binaryWriter.Write(value2);
			binaryWriter.Write(num);
			binaryWriter.Write(num5);
			int num12 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					binaryWriter.Write(array[num12]);
					num12++;
				}
				while (num12 < (nint)array.LongLength);
			}
		}
		BinaryReader binaryReader = br;
		BinaryReader binaryReader2 = br;
		int num13 = (int)(binaryReader.BaseStream.Length - binaryReader2.BaseStream.Position);
		if ((uint)(num13 - 1) <= 99999998u)
		{
			binaryWriter.Write(br.ReadBytes(num13));
		}
		memoryStream.Position = 0L;
		br.Close();
		fs.Close();
		return new BinaryReader(memoryStream);
	}

	public static byte[] TryDecompressUnknownVersion(byte[] packedItem, int origStructSize)
	{
		for (int i = 4; i < 1000; i += 4)
		{
			int dataSize = i + origStructSize;
			try
			{
				pw_mppc_unmanaged pw_mppc_unmanaged2 = new pw_mppc_unmanaged();
				return pw_mppc_unmanaged2.decompress(packedItem, dataSize);
			}
			catch
			{
			}
		}
		try
		{
			return MppcUnpacker.Decompress(packedItem);
		}
		catch
		{
		}
		return null;
	}

	public static byte[] AutoDetectOffset(BinaryReader br, GAMES Game, short Version, int l, eList list, [MarshalAs(UnmanagedType.U1)] bool domesticPW)
	{
		if (Version == 32222)
		{
			return null;
		}
		list.listOffset = br.BaseStream.Position;
		byte[] listOffsetData = list.listOffsetData;
		if (listOffsetData != null)
		{
			int num = listOffsetData.Length;
			if (num != 0)
			{
				byte[] array = (list.listOffsetData = br.ReadBytes(num));
				if (Game != GAMES.PW && (nint)array.LongLength == 4)
				{
					br.BaseStream.Position -= 4L;
					list.item_size = br.ReadInt32();
				}
				return list.listOffsetData;
			}
		}
		int offset_after = 0;
		if (Game != GAMES.PW)
		{
			offset_after = 4;
		}
		else if (l == 0 && Version >= 191)
		{
			int num2 = ((Version == 1488 || Version >= 30000) ? 1 : 0);
			if ((byte)num2 == 0)
			{
				return Read_PW_ZeroOffsets(br, Version);
			}
		}
		if (l == Get_NPC_TALK_ListIndex(Game, Version, CROSS_LISTS, domesticPW))
		{
			return Read_NPC_TALK_Offsets(list, br, offset_after);
		}
		if (l == Get_talk_proc_ListIndex(Game, Version, CROSS_LISTS, domesticPW))
		{
			return Read_talk_proc_Offsets(br, offset_after);
		}
		return null;
	}

	public static byte[] Read_PW_ZeroOffsets(BinaryReader br, int version)
	{
		if (version >= 350)
		{
			int num = ((version == 1488 || version >= 30000) ? 1 : 0);
			if ((byte)num == 0)
			{
				return Read_PW_ZeroOffsets_v350plus(br);
			}
		}
		uint num2 = br.ReadUInt32();
		br.BaseStream.Position -= 4L;
		int num4;
		if (version >= 350)
		{
			int num3 = ((version == 1488 || version >= 30000) ? 1 : 0);
			if ((byte)num3 == 0)
			{
				num4 = 100;
				goto IL_0098;
			}
		}
		num4 = 0;
		goto IL_0098;
		IL_0098:
		return br.ReadBytes((int)num2 + num4 + 4);
	}

	public static byte[] Read_PW_ZeroOffsets_v350plus(BinaryReader br)
	{
		long position = br.BaseStream.Position;
		uint num = br.ReadUInt32();
		br.BaseStream.Position += num + 4;
		uint num2 = br.ReadUInt32();
		br.BaseStream.Position += num2 + 8;
		uint num3 = br.ReadUInt32();
		long num4 = br.BaseStream.Position + num3;
		br.BaseStream.Position = position;
		return br.ReadBytes((int)(num4 - position));
	}

	public static byte[] Read_NPC_TALK_Offsets(eList list, BinaryReader br, int offset_after)
	{
		list.NPC_TALK = new EL_COMPUTER_DATA();
		list.NPC_TALK.tag = br.ReadBytes(4);
		list.NPC_TALK.len = br.ReadInt32();
		list.NPC_TALK.body = br.ReadBytes(list.NPC_TALK.len);
		list.NPC_TALK.timestamp = br.ReadInt32();
		EL_COMPUTER_DATA nPC_TALK = list.NPC_TALK;
		byte[] array = new byte[offset_after + nPC_TALK.len + 12];
		byte[] tag = nPC_TALK.tag;
		Array.Copy(tag, 0, array, 0, tag.Length);
		Array.Copy(BitConverter.GetBytes(list.NPC_TALK.len), 0, array, 4, 4);
		byte[] body = list.NPC_TALK.body;
		Array.Copy(body, 0, array, 8, body.Length);
		EL_COMPUTER_DATA nPC_TALK2 = list.NPC_TALK;
		int destinationIndex = nPC_TALK2.len + 8;
		Array.Copy(BitConverter.GetBytes(nPC_TALK2.timestamp), 0, array, destinationIndex, 4);
		list.NPC_TALK.offset_after = offset_after;
		if (offset_after != 0)
		{
			list.NPC_TALK.ExtraOffset = br.ReadBytes(offset_after);
			Array.Copy(list.NPC_TALK.ExtraOffset, 0, array, (int)((nint)array.LongLength - offset_after), offset_after);
		}
		return array;
	}

	public void Write_NPC_TALK_Offsets(EL_COMPUTER_DATA NPC_TALK, BinaryWriter bw, [MarshalAs(UnmanagedType.U1)] bool bEncryptElements)
	{
		bool flag = false;
		bool flag2 = ProtectionStatus == ELEMENTS_PROTECTION_STATUS.PROTECTED_BY_LOGIN;
		if (!LICENSE_INFO.Info.bTrial && flag2)
		{
			byte[] array = RAE.RSGlobal.GenerateMapKey(8, 8);
			byte[] array2 = new byte[0];
			if (IsElementsEncrypted && bEncryptElements)
			{
				array2 = RAE.RSGlobal.MapEncrypt(ElementsCrypter.key, array);
			}
			if (AllowedLogins == null)
			{
				AllowedLogins = new string[1] { "" };
			}
			string[] allowedLogins = AllowedLogins;
			string separator = "\n";
			byte[] bytes = Encoding.UTF8.GetBytes(string.Join(separator, allowedLogins));
			byte[] array3 = RAE.RSGlobal.MapEncrypt(bytes, array);
			string userName = License.UserName;
			byte[] array4 = RAE.RSGlobal.MapEncrypt(Encoding.UTF8.GetBytes(userName), array);
			byte[] bytes2 = RSMD5.GetBytes(bytes);
			int value = (int)((nint)array.LongLength + ((nint)bytes2.LongLength + (nint)array4.LongLength + (nint)array3.LongLength + (nint)array2.LongLength) + 28);
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			int num = ((ProtectionStatus == ELEMENTS_PROTECTION_STATUS.PROTECTED_BY_LOGIN) ? 1 : 0);
			binaryWriter.Write((byte)num);
			binaryWriter.Write((byte)3);
			binaryWriter.Write(value);
			binaryWriter.Write(RealTimeStamp);
			binaryWriter.Write((byte)(IsUsersCanEditPermissions ? 1 : 0));
			binaryWriter.Write((byte)(IsElementsEncrypted ? 1 : 0));
			binaryWriter.Write(array.Length);
			binaryWriter.Write(array2.Length);
			binaryWriter.Write(array3.Length);
			binaryWriter.Write(array4.Length);
			binaryWriter.Write(array);
			if ((nint)array2.LongLength > 0)
			{
				binaryWriter.Write(array2);
			}
			binaryWriter.Write(array3);
			binaryWriter.Write(array4);
			binaryWriter.Write(bytes2);
			binaryWriter.Close();
			NPC_TALK.body = memoryStream.ToArray();
			memoryStream.Close();
			int num2 = 0;
			do
			{
				byte b = (byte)RND.GenerateRnd(1, 254);
				NPC_TALK.tag[num2] = b;
				num2++;
			}
			while (num2 < 4);
			flag = true;
		}
		else if ((nint)NPC_TALK.body.LongLength > 16)
		{
			NPC_TALK.tag = BitConverter.GetBytes(2876672477u);
			string s = "HANLEI";
			NPC_TALK.body = Encoding.UTF8.GetBytes(s);
			flag = true;
		}
		int num3 = (NPC_TALK.len = NPC_TALK.body.Length);
		if (flag)
		{
			int num4 = 0;
			if (0 < num3)
			{
				do
				{
					byte[] body = NPC_TALK.body;
					body[num4] = (byte)(NPC_TALK.tag[3 - num4 % 4] ^ body[num4]);
					num4++;
				}
				while (num4 < NPC_TALK.len);
			}
		}
		if (!CommonStorage.AParams.DontUpdateRealTimestamp)
		{
			NPC_TALK.timestamp = (int)RealTimeStamp;
		}
		bw.Write(NPC_TALK.tag);
		bw.Write(NPC_TALK.len);
		bw.Write(NPC_TALK.body);
		bw.Write(NPC_TALK.timestamp);
		if (NPC_TALK.offset_after != 0)
		{
			bw.Write(NPC_TALK.ExtraOffset);
		}
		GC.KeepAlive(this);
	}

	public static byte[] Read_talk_proc_Offsets(BinaryReader br, int offset_after)
	{
		byte[] array = br.ReadBytes(4);
		int num = br.ReadInt32();
		byte[] array2 = br.ReadBytes(num);
		byte[] array3 = new byte[offset_after + num + 8];
		Array.Copy(array, 0, array3, 0, array.Length);
		Array.Copy(BitConverter.GetBytes(num), 0, array3, 4, 4);
		Array.Copy(array2, 0, array3, 8, array2.Length);
		if (offset_after != 0)
		{
			int destinationIndex = (int)((nint)array3.LongLength - offset_after);
			Array.Copy(br.ReadBytes(offset_after), 0, array3, destinationIndex, offset_after);
		}
		return array3;
	}

	public static byte[] DetectOffsetByFirstID(BinaryReader br, int id)
	{
		long position = br.BaseStream.Position;
		int num = 0;
		if (br.ReadInt32() != id)
		{
			do
			{
				br.BaseStream.Position -= 3L;
				num++;
			}
			while (br.ReadInt32() != id);
		}
		br.BaseStream.Position = position;
		return br.ReadBytes(num - 4);
	}

	public int GetItemNameIndex(int l)
	{
		return Lists[l].NameFieldIndex;
	}

	public int GetItemTypeIndex(int l)
	{
		return Lists[l].TypeFieldIndex;
	}

	public int GetItemSubtypeIndex(int l)
	{
		return Lists[l].SubTypeFieldIndex;
	}

	public void SetFieldBindedList(int l, int f, int BindedListIndex)
	{
		SetFieldBindedLists(l, f, new int[1] { BindedListIndex });
		GC.KeepAlive(this);
	}

	public void SetFieldBindedList(int l, string FieldUName, int BindedListIndex)
	{
		int num = Lists[l].get_fields(FieldUName);
		if (num > -1)
		{
			SetFieldBindedList(l, num, BindedListIndex);
		}
	}

	public void SetFieldBindedLists(int l, int f, int[] BindedListIndexes)
	{
		Lists[l].fieldtypes[f] = (FIELDTYPE)97;
		if (Lists[l].FieldsBindedLists == null)
		{
			Lists[l].FieldsBindedLists = new Dictionary<int, int[]>();
		}
		if (!Lists[l].FieldsBindedLists.ContainsKey(f))
		{
			Lists[l].FieldsBindedLists.Add(f, BindedListIndexes);
		}
		else
		{
			Lists[l].FieldsBindedLists[f] = BindedListIndexes;
		}
		int num = 0;
		if (0 < (nint)BindedListIndexes.LongLength)
		{
			do
			{
				AddReferenceToList(BindedListIndexes[num], l, f);
				num++;
			}
			while (num < (nint)BindedListIndexes.LongLength);
		}
	}

	public void AddReferenceToList(int binded_l, int referenced_l, int referenced_list_f)
	{
		List<int> list = null;
		if (Lists[binded_l].References == null)
		{
			Lists[binded_l].References = new Dictionary<int, List<int>>();
		}
		list = null;
		if (!Lists[binded_l].References.TryGetValue(referenced_l, out list))
		{
			list = new List<int>();
			Lists[binded_l].References.Add(referenced_l, list);
		}
		list.Add(referenced_list_f);
		GC.KeepAlive(this);
	}

	private void SetFieldType(int l, int f, string sType, [MarshalAs(UnmanagedType.U1)] bool bShowErrorMessage, FIELDTYPE_TYPE preType)
	{
		List<vFIELDPOS> list = null;
		FIELDTYPE_TYPE fIELDTYPE_TYPE = preType;
		int num = 0;
		List<int> list2 = null;
		if (preType != FIELDTYPE_TYPE.Auto)
		{
			goto IL_0108;
		}
		char c = sType[0];
		int value;
		if (c == '@')
		{
			fIELDTYPE_TYPE = FIELDTYPE_TYPE.EnumOrMask;
			value = -1;
		}
		else
		{
			if (c != '-')
			{
				if (c == '[')
				{
					fIELDTYPE_TYPE = FIELDTYPE_TYPE.BindedListNamesArray;
					value = -1;
					goto IL_045b;
				}
				if ((uint)(ushort)(c + 65439) <= 25u)
				{
					fIELDTYPE_TYPE = FIELDTYPE_TYPE.FieldTypeName;
					value = -1;
					goto IL_025b;
				}
				if ((uint)c >= 65u)
				{
					fIELDTYPE_TYPE = FIELDTYPE_TYPE.BindedListName;
					value = -1;
					goto IL_0249;
				}
				if (sType.Length > 1)
				{
					string text = sType;
					if (text[text.Length - 1] == 'm')
					{
						fIELDTYPE_TYPE = FIELDTYPE_TYPE.MaskId;
						value = -1;
						goto IL_021a;
					}
				}
				if (global::RSGlobal.RSGlobal.IsUIntFast(sType))
				{
					fIELDTYPE_TYPE = ((global::RSGlobal.RSGlobal.UIntParseFast(sType) >= 2000) ? FIELDTYPE_TYPE.EnumId : FIELDTYPE_TYPE.BindedListIndex);
				}
				goto IL_0108;
			}
			fIELDTYPE_TYPE = FIELDTYPE_TYPE.EnumOrMaskLua;
			value = -1;
		}
		goto IL_02b9;
		IL_01a0:
		value = global::RSGlobal.RSGlobal.UIntParseFast(sType);
		FIELDTYPE fIELDTYPE = (FIELDTYPE)18;
		SetFieldExtraType(l, f, value, parseFromStrings: true);
		goto IL_01bb;
		IL_025b:
		FIELDTYPE_MANAGED result = FIELDTYPE_MANAGED.not_set;
		if (Enum.TryParse<FIELDTYPE_MANAGED>(sType, out result))
		{
			fIELDTYPE = (FIELDTYPE)result;
			goto IL_040b;
		}
		if (bShowErrorMessage)
		{
			object[] vars = new object[3] { sType, f, GamePrefix };
			TextStorage.TEXTS.ShowMessage(695, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		}
		goto IL_041f;
		IL_0249:
		num = get_LI(sType);
		fIELDTYPE = (FIELDTYPE)97;
		goto IL_042c;
		IL_045b:
		string text2 = sType.Substring(1, sType.Length - 2);
		char[] separator = new char[1] { ',' };
		string[] array = text2.Replace(" ", "").Split(separator);
		list2 = new List<int>();
		int num2 = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				string lIST_NAME = array[num2];
				num = get_LI(lIST_NAME);
				if (num > -1)
				{
					list2.Add(num);
				}
				num2++;
			}
			while (num2 < (nint)array.LongLength);
		}
		if (list2.Count > 0)
		{
			fIELDTYPE = (FIELDTYPE)97;
			goto IL_042c;
		}
		goto IL_041f;
		IL_0108:
		value = -1;
		switch (fIELDTYPE_TYPE)
		{
		case FIELDTYPE_TYPE.EnumId:
			goto IL_01a0;
		case FIELDTYPE_TYPE.MaskId:
			goto IL_021a;
		case FIELDTYPE_TYPE.BindedListName:
			goto IL_0249;
		case FIELDTYPE_TYPE.FieldTypeName:
			goto IL_025b;
		case FIELDTYPE_TYPE.EnumOrMask:
		case FIELDTYPE_TYPE.EnumOrMaskLua:
			goto IL_02b9;
		case FIELDTYPE_TYPE.BindedListIndex:
			goto IL_03f9;
		case FIELDTYPE_TYPE.BindedListNamesArray:
			goto IL_045b;
		}
		if (bShowErrorMessage)
		{
			object[] vars2 = new object[3] { sType, f, GamePrefix };
			TextStorage.TEXTS.ShowMessage(695, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars2);
		}
		goto IL_041f;
		IL_040b:
		if (fIELDTYPE != FIELDTYPE.Auto)
		{
			goto IL_01bb;
		}
		goto IL_041f;
		IL_01bb:
		SetFieldType(Lists[l], f, fIELDTYPE);
		if (fIELDTYPE == (FIELDTYPE)97)
		{
			if (list2 != null)
			{
				SetFieldBindedLists(l, f, list2.ToArray());
			}
			else
			{
				SetFieldBindedLists(l, f, new int[1] { num });
			}
		}
		GC.KeepAlive(this);
		return;
		IL_042c:
		if (num == -1 && (list2 == null || list2.Count == 0))
		{
			GC.KeepAlive(this);
			return;
		}
		goto IL_01bb;
		IL_041f:
		GC.KeepAlive(this);
		return;
		IL_03f9:
		value = global::RSGlobal.RSGlobal.UIntParseFast(sType);
		num = value;
		fIELDTYPE = (FIELDTYPE)97;
		goto IL_042c;
		IL_02b9:
		string key = sType.Substring(1);
		if (fIELDTYPE_TYPE == FIELDTYPE_TYPE.EnumOrMaskLua && !bLuaEnumsLoaded)
		{
			list = null;
			bool flag = LuaEnums.TryGetValue(key, out list);
			if (list == null)
			{
				list = new List<vFIELDPOS>();
			}
			vFIELDPOS item = new vFIELDPOS
			{
				l = l,
				f = f
			};
			list.Add(item);
			if (!flag)
			{
				LuaEnums.Add(key, list);
			}
		}
		else
		{
			if (EnumToStrId.TryGetValue(key, out value))
			{
				if (value > 200000)
				{
					fIELDTYPE = (FIELDTYPE)58;
					if (Lists[l].elementTypes[f] == "int")
					{
						Lists[l].elementTypes[f] = "uint";
					}
				}
				else
				{
					fIELDTYPE = (FIELDTYPE)18;
				}
				SetFieldExtraType(l, f, value, parseFromStrings: false);
				goto IL_040b;
			}
			if (bShowErrorMessage)
			{
				object[] vars3 = new object[3] { sType, f, GamePrefix };
				TextStorage.TEXTS.ShowMessage(695, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars3);
			}
		}
		goto IL_041f;
		IL_021a:
		sType = sType.Substring(0, sType.Length - 1);
		fIELDTYPE = (FIELDTYPE)58;
		value = global::RSGlobal.RSGlobal.UIntParseFast(sType);
		SetFieldExtraType(l, f, value, parseFromStrings: true);
		goto IL_01bb;
	}

	public void SetFieldType(eList list, int f, FIELDTYPE ftype)
	{
		List<int> list2 = null;
		list.fieldtypes[f] = ftype;
		switch (ftype)
		{
		case (FIELDTYPE)20:
		case (FIELDTYPE)41:
			list.ColorFieldIndex = f;
			break;
		case (FIELDTYPE)90:
			list.ColorFieldIndex = f;
			list.elementTypes[f] = "byte:4";
			break;
		case (FIELDTYPE)92:
			if (list.ModelFieldIndex <= 0)
			{
				list.ModelFieldIndex = f;
			}
			break;
		case (FIELDTYPE)93:
			if (list.IconFieldIndex < 0)
			{
				list.IconFieldIndex = f;
			}
			break;
		case (FIELDTYPE)94:
			if (list.IconFieldIndex < 0)
			{
				list.IconFieldIndex = f;
				list.IsTgaIcon = true;
			}
			break;
		}
		int listIndex = list.ListIndex;
		switch (ftype)
		{
		case (FIELDTYPE)96:
			list2 = null;
			if (!MattersReferencesBase.TryGetValue(listIndex, out list2))
			{
				list2 = new List<int>();
				MattersReferencesBase.Add(listIndex, list2);
			}
			list2.Add(f);
			return;
		default:
			if (ftype != (FIELDTYPE)86 && ftype != (FIELDTYPE)87)
			{
				return;
			}
			break;
		case (FIELDTYPE)98:
		case (FIELDTYPE)99:
		case (FIELDTYPE)100:
		case (FIELDTYPE)101:
		case (FIELDTYPE)102:
		case (FIELDTYPE)103:
		case (FIELDTYPE)104:
		case (FIELDTYPE)105:
			break;
		}
		int[] fieldLists = GetFieldLists(ftype);
		int num = 0;
		if (0 < (nint)fieldLists.LongLength)
		{
			do
			{
				AddReferenceToList(fieldLists[num], listIndex, f);
				num++;
			}
			while (num < (nint)fieldLists.LongLength);
		}
	}

	public void SetFieldType(int l, int f, FIELDTYPE ftype)
	{
		SetFieldType(Lists[l], f, ftype);
	}

	private void SetFieldExtraType(int l, int f, int extra_type, [MarshalAs(UnmanagedType.U1)] bool parseFromStrings)
	{
		if (Lists[l].fieldtypes_extra == null)
		{
			Lists[l].fieldtypes_extra = new Dictionary<int, int>();
		}
		if (Lists[l].fieldtypes_extra.ContainsKey(f))
		{
			Lists[l].fieldtypes_extra[f] = extra_type;
		}
		else
		{
			Lists[l].fieldtypes_extra.Add(f, extra_type);
		}
		if (parseFromStrings)
		{
			DecodedValues.AddValues(extra_type);
		}
		GC.KeepAlive(this);
	}

	private void SetFieldTypesFromDB(int l)
	{
		eList eList2 = Lists[l];
		FIELD_TYPES_DB fieldTypesDB = eList2.FieldTypesDB;
		if (fieldTypesDB == null)
		{
			return;
		}
		_ = fieldTypesDB.Count;
		int num = eList2.elementTypes.Length;
		Dictionary<string, FIELD_TYPE_INFO>.Enumerator enumerator = eList2.FieldTypesDB.Fields.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		do
		{
			ValueType valueType = enumerator.Current;
			string key = ((KeyValuePair<string, FIELD_TYPE_INFO>)(object)valueType).Key;
			FIELD_TYPE_INFO value = ((KeyValuePair<string, FIELD_TYPE_INFO>)(object)valueType).Value;
			if (!value.bRegex)
			{
				int num2 = eList2.get_fields(key);
				if (num2 > -1)
				{
					SetFieldType(l, num2, value.Type, value.bUserType, FIELDTYPE_TYPE.Auto);
				}
				continue;
			}
			int num3 = 1;
			if (1 >= num)
			{
				continue;
			}
			do
			{
				if (Regex.IsMatch(eList2.elementFields[num3], key))
				{
					SetFieldType(l, num3, value.Type, value.bUserType, FIELDTYPE_TYPE.Auto);
				}
				num3++;
			}
			while (num3 < num);
		}
		while (enumerator.MoveNext());
	}

	private void SetFieldsTypes(int l, [MarshalAs(UnmanagedType.U1)] bool bSetSpecilaTypes)
	{
		eList eList2 = Lists[l];
		if (Game != GAMES.PW)
		{
			int iconFieldIndex = eList2.IconFieldIndex;
			if (iconFieldIndex > 0)
			{
				eList2.fieldtypes[iconFieldIndex] = (FIELDTYPE)93;
			}
		}
		if (RAE.RSGlobal.ELEMENTS_DEBUG)
		{
			return;
		}
		if (eList2.FieldTypesDB != null)
		{
			SetFieldTypesFromDB(l);
			return;
		}
		int typeFieldIndex = eList2.TypeFieldIndex;
		if (typeFieldIndex > 0)
		{
			int bindedListIndex = ((eList2.SubTypeFieldIndex <= 0) ? (l - 1) : (l - 2));
			SetFieldBindedList(l, typeFieldIndex, bindedListIndex);
		}
		int subTypeFieldIndex = eList2.SubTypeFieldIndex;
		if (subTypeFieldIndex > 0)
		{
			SetFieldBindedList(l, subTypeFieldIndex, l - 1);
		}
	}

	public int[] GetFieldLists(FIELDTYPE fieldtype)
	{
		int[] value = null;
		Dictionary<int, int[]> fieldListsCache = FieldListsCache;
		if (fieldListsCache != null && fieldListsCache.TryGetValue((int)fieldtype, out value))
		{
			GC.KeepAlive(this);
			return value;
		}
		switch (fieldtype)
		{
		case (FIELDTYPE)86:
		case (FIELDTYPE)87:
			value = new int[1] { addons_l };
			break;
		case (FIELDTYPE)96:
			return MattersLists;
		case (FIELDTYPE)98:
			return EquipmentLists;
		case (FIELDTYPE)99:
		{
			string lIST_NAME8 = "MINE_ESSENCE";
			string lIST_NAME9 = "NPC_ESSENCE";
			string lIST_NAME10 = "MONSTER_ESSENCE";
			value = RAE.RSGlobal.iarr(get_LI(lIST_NAME10), get_LI(lIST_NAME9), get_LI(lIST_NAME8));
			break;
		}
		case (FIELDTYPE)100:
			if (MattersAnd90 == null)
			{
				int[] mattersLists = MattersLists;
				mattersLists.CopyTo(MattersAnd90 = new int[(nint)mattersLists.LongLength + 1], 0);
				int[] mattersAnd = MattersAnd90;
				int num = (int)((nint)mattersAnd.LongLength - 1);
				mattersAnd[num] = get_LI("SUITE_ESSENCE");
			}
			return MattersAnd90;
		case (FIELDTYPE)101:
		{
			string lIST_NAME5 = "HOME_SKIN_ENTITY";
			string lIST_NAME6 = "HOME_GRASS_ENTITY";
			string lIST_NAME7 = "HOME_TEXTURE_ENTITY";
			value = RAE.RSGlobal.iarr(get_LI(lIST_NAME7), get_LI(lIST_NAME6), get_LI(lIST_NAME5));
			break;
		}
		case (FIELDTYPE)102:
		{
			string lIST_NAME3 = "TOWER_TRANSCRIPTION_CONFIG";
			string lIST_NAME4 = "TRANSCRIPTION_CONFIG";
			value = RAE.RSGlobal.iarr(get_LI(lIST_NAME4), get_LI(lIST_NAME3));
			break;
		}
		case (FIELDTYPE)103:
			value = NPCServicesLists;
			break;
		case (FIELDTYPE)104:
		{
			string lIST_NAME = "LOOTTABLE_ESSENCE";
			string lIST_NAME2 = "DROPTABLE_ESSENCE";
			value = RAE.RSGlobal.iarr(get_LI(lIST_NAME2), get_LI(lIST_NAME));
			break;
		}
		default:
			return AllLists;
		}
		if (FieldListsCache == null)
		{
			FieldListsCache = new Dictionary<int, int[]>();
		}
		int num2 = 0;
		int num3 = value.Length;
		if (0 < num3)
		{
			do
			{
				if (value[num2] != -1)
				{
					num2++;
					continue;
				}
				List<int> list = new List<int>(new List<int>());
				int[] array = value;
				int num4 = 0;
				if (0 < (nint)value.LongLength)
				{
					do
					{
						int num5 = array[num4];
						if (num5 != -1)
						{
							list.Add(num5);
						}
						num4++;
					}
					while (num4 < (nint)array.LongLength);
				}
				value = list.ToArray();
				break;
			}
			while (num2 < num3);
		}
		FieldListsCache.Add((int)fieldtype, value);
		GC.KeepAlive(this);
		return value;
	}

	public int[] GetFieldLists(int l, int e, int f)
	{
		int[] array = null;
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		if (fieldType == (FIELDTYPE)97)
		{
			Dictionary<int, int[]> fieldsBindedLists = Lists[l].FieldsBindedLists;
			array = null;
			if (fieldsBindedLists != null && fieldsBindedLists.TryGetValue(f, out array))
			{
				GC.KeepAlive(this);
				return array;
			}
			int endval = ListCount - 1;
			int[] result = global::RSGlobal.RSGlobal.IntArray(1, endval, 1);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return GetFieldLists(fieldType);
	}

	public void FillFieldsType(eList list, int[] indices, FIELDTYPE ftype)
	{
		int num = 0;
		if (0 < (nint)indices.LongLength)
		{
			do
			{
				SetFieldType(list, indices[num], ftype);
				num++;
			}
			while (num < (nint)indices.LongLength);
		}
	}

	public FIELDTYPE GetFieldType(int l, int e, int f)
	{
		if (l >= 0 && f >= 0)
		{
			eList eList2 = Lists[l];
			if (eList2.fieldtypes != null)
			{
				if (eList2.ListType == ItemType.PW_EQUIPMENT_ADDON && f == 2 && CommonStorage.AParams.AllowToEditAddonsId)
				{
					GC.KeepAlive(this);
					return (FIELDTYPE)56;
				}
				eList eList3 = Lists[l];
				FIELDTYPE fIELDTYPE = eList3.fieldtypes[f];
				switch (fIELDTYPE)
				{
				case (FIELDTYPE)14:
					if (e > -1)
					{
						int valueIFast2 = eList3.GetValueIFast(e, f - 1);
						GC.KeepAlive(this);
						if (valueIFast2 == 5)
						{
							fIELDTYPE = (FIELDTYPE)96;
							break;
						}
					}
					fIELDTYPE = FIELDTYPE.FieldTypeName;
					break;
				case (FIELDTYPE)15:
				case (FIELDTYPE)16:
				case (FIELDTYPE)17:
					switch (Game)
					{
					case GAMES.JD:
					{
						int num3 = -1;
						if (e > -1)
						{
							num3 = GetValueI(l, e, "type");
						}
						switch (num3)
						{
						default:
							fIELDTYPE = FIELDTYPE.FieldTypeName;
							break;
						case 34:
						case 35:
						case 38:
							fIELDTYPE = ((fIELDTYPE != (FIELDTYPE)15) ? FIELDTYPE.FieldTypeName : ((FIELDTYPE)80));
							break;
						case -1:
						case 39:
							fIELDTYPE = (FIELDTYPE)80;
							break;
						}
						break;
					}
					case GAMES.PW:
						{
							if (fIELDTYPE == (FIELDTYPE)15)
							{
								if (e != -1)
								{
									int num = eList3.getid(e);
									GC.KeepAlive(this);
									int num2 = num;
									if (!Addons.IsAbility(num2.ToString()))
									{
										goto IL_01fb;
									}
								}
								fIELDTYPE = (FIELDTYPE)80;
								break;
							}
							if (fIELDTYPE == (FIELDTYPE)17 && e > -1 && CommonStorage.AParams.AllowToEditAddonsId)
							{
								int valueIFast = Lists[l].GetValueIFast(e, 2);
								GC.KeepAlive(this);
								fIELDTYPE = ((valueIFast <= 3) ? FIELDTYPE.FieldTypeName : ((FIELDTYPE)87));
								break;
							}
							goto IL_01fb;
						}
						IL_01fb:
						fIELDTYPE = FIELDTYPE.FieldTypeName;
						break;
					}
					break;
				}
				return fIELDTYPE;
			}
		}
		return FIELDTYPE.Auto;
	}

	public FIELDTYPE GetFieldType(ITEMPOS ItemPos, int f)
	{
		return GetFieldType(ItemPos.l, ItemPos.e, f);
	}

	public FIELDTYPE GetFieldType(int l, int f)
	{
		if (l < 0)
		{
			return FIELDTYPE.Auto;
		}
		eList eList2 = Lists[l];
		FIELDTYPE result;
		if (f >= 0)
		{
			FIELDTYPE[] fieldtypes = eList2.fieldtypes;
			if (fieldtypes != null)
			{
				result = fieldtypes[f];
				goto IL_0045;
			}
		}
		result = FIELDTYPE.Auto;
		goto IL_0045;
		IL_0045:
		GC.KeepAlive(this);
		return result;
	}

	public void SetItemID(int l, int e, int id, [MarshalAs(UnmanagedType.U1)] bool bAutoSaveStage)
	{
		if (bAutoSaveStage)
		{
			int[] fieldsindices = new int[1];
			int[] itemsindices = new int[1] { e };
			ActionsHistory.stChangeFields(l, itemsindices, fieldsindices, -1, null);
		}
		int old_id = Lists[l].getid(e);
		GC.KeepAlive(this);
		Notes.IDChanged(l, old_id, id);
		Lists[l].elementValues[e][0] = id;
		Lists[l].IDs[e] = id;
		if (bAutoSaveStage)
		{
			ActionsHistory.Complete();
		}
		ItemChanged(l, e);
	}

	public void SetItemID(int l, int e, string ID)
	{
		SetItemID(l, e, global::RSGlobal.RSGlobal.UIntParseFast(ID), bAutoSaveStage: true);
		GC.KeepAlive(this);
	}

	public void SetItemName(int l, int e, string name, [MarshalAs(UnmanagedType.U1)] bool AutoSaveStage)
	{
		SetValue(l, e, Lists[l].NameFieldIndex, name, AutoSaveStage);
	}

	public string GetRealItemName(int l, int e)
	{
		int nameFieldIndex = Lists[l].NameFieldIndex;
		return GetValue(l, e, nameFieldIndex);
	}

	public string GetRealItemName(ITEMPOS ip)
	{
		return GetRealItemName(ip.l, ip.e);
	}

	public string GetRecipeNameFromResultItem(int l, int e, [MarshalAs(UnmanagedType.U1)] bool isCaption)
	{
		string text = "";
		ITEMPOS iTEMPOS = new ITEMPOS(l, e);
		new List<ITEMPOS>(4);
		HashSet<string> hashSet = new HashSet<string>();
		int num = 0;
		do
		{
			string text2 = "_id_to_make";
			ITEMPOS iTEMPOS2 = FindItemPos(iTEMPOS, string.Concat("targets_" + num, text2));
			if (iTEMPOS2 != null)
			{
				string text3 = GetParsedItemName(iTEMPOS2);
				if (num > 0 && isCaption)
				{
					text3 = text3.Replace("☆", "");
				}
				if (!hashSet.Contains(text3))
				{
					string text5;
					if (isCaption)
					{
						string text4 = "]";
						text5 = string.Concat(" [" + GetItemID(iTEMPOS2), text4);
					}
					else
					{
						text5 = "";
					}
					hashSet.Add(text3 + text5);
				}
			}
			num++;
		}
		while (num < 4);
		if (hashSet.Count > 0)
		{
			text = string.Join(", ", hashSet);
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = GetRealItemName(l, e);
		}
		if (!text.Contains("×"))
		{
			int valueI = GetValueI(iTEMPOS, "num_to_make");
			if (valueI > 1)
			{
				text = string.Concat(text, " ×" + valueI);
			}
		}
		GC.KeepAlive(this);
		return text;
	}

	public int FindItemIndexByID(int l, int id)
	{
		if (id > 0 && l >= 0 && l < ListCount)
		{
			int result = Lists[l].IDs.IndexOf(id);
			GC.KeepAlive(this);
			return result;
		}
		return -1;
	}

	public int FindItemIndexByID(int l, string id)
	{
		if (!(id == "0") && global::RSGlobal.RSGlobal.IsUIntFast(id) && l >= 0 && l < ListCount)
		{
			int result = FindItemIndexByID(l, global::RSGlobal.RSGlobal.UIntParseFast(id));
			GC.KeepAlive(this);
			return result;
		}
		return -1;
	}

	public ITEMPOS FindMatter(string id)
	{
		int id2 = global::RSGlobal.RSGlobal.UIntParseFast(id);
		ITEMPOS result = FindItemPos(MattersLists, id2);
		GC.KeepAlive(this);
		return result;
	}

	public ITEMPOS FindMatter(int id)
	{
		return FindItemPos(MattersLists, id);
	}

	public ITEMPOS FindItemPos(int[] lists, int id)
	{
		if (id > 0 && lists != null)
		{
			ITEMPOS result = null;
			if ((nint)lists.LongLength == 1)
			{
				int num = lists[0];
				int num2 = FindItemIndexByID(num, id);
				if (num2 > -1)
				{
					result = new ITEMPOS(num, num2);
				}
				return result;
			}
			int lastFoundedItemList = LastFoundedItemList;
			if (lastFoundedItemList > -1)
			{
				int num3 = lastFoundedItemList;
				int num4 = FindItemIndexByID(num3, id);
				int num5;
				if (num4 > -1)
				{
					result = new ITEMPOS(num3, num4);
					num5 = 1;
				}
				else
				{
					num5 = 0;
				}
				if ((byte)num5 != 0)
				{
					return result;
				}
			}
			int num6 = lists.Length;
			int num7 = 0;
			if (0 < num6)
			{
				do
				{
					int num8 = lists[num7];
					if (num8 != ConversationListIndex && num8 != LastFoundedItemList && num8 < ListCount)
					{
						int num9 = FindItemIndexByID(num8, id);
						int num10;
						if (num9 > -1)
						{
							result = new ITEMPOS(num8, num9);
							num10 = 1;
						}
						else
						{
							num10 = 0;
						}
						if ((byte)num10 != 0)
						{
							LastFoundedItemList = num8;
							return result;
						}
					}
					num7++;
				}
				while (num7 < num6);
			}
			return null;
		}
		return null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool FindItemPos(int l, int id, ref ITEMPOS ItemPos)
	{
		int num = FindItemIndexByID(l, id);
		int num2;
		if (num > -1)
		{
			ItemPos = new ITEMPOS(l, num);
			num2 = 1;
		}
		else
		{
			num2 = 0;
		}
		return (byte)num2 != 0;
	}

	public ITEMPOS FindItemPos(string ListName, int id)
	{
		int num = get_LI(ListName);
		if (num > -1)
		{
			object obj = null;
			int num2 = FindItemIndexByID(num, id);
			if (num2 > -1)
			{
				obj = new ITEMPOS(num, num2);
			}
			return (ITEMPOS)obj;
		}
		return null;
	}

	public ITEMPOS FindItemPos(int l, int id)
	{
		object obj = null;
		int num = FindItemIndexByID(l, id);
		if (num > -1)
		{
			obj = new ITEMPOS(l, num);
		}
		return (ITEMPOS)obj;
	}

	public ITEMPOS FindItemPos(int[] lists, string id)
	{
		ITEMPOS result = FindItemPos(lists, global::RSGlobal.RSGlobal.UIntParseFast(id));
		GC.KeepAlive(this);
		return result;
	}

	public ITEMPOS FindItemPos(int parent_l, int parent_e, int f)
	{
		int valueIFast = Lists[parent_l].GetValueIFast(parent_e, f);
		GC.KeepAlive(this);
		if (valueIFast > 0)
		{
			return FindItemPos(GetFieldLists(parent_l, parent_e, f), valueIFast);
		}
		return null;
	}

	public ITEMPOS FindItemPos(ITEMPOS ParentItem, string FieldUName)
	{
		int num = Lists[ParentItem.l].get_fields(FieldUName);
		if (num > -1)
		{
			GC.KeepAlive(this);
			int e = ParentItem.e;
			int l = ParentItem.l;
			int valueIFast = Lists[l].GetValueIFast(e, num);
			GC.KeepAlive(this);
			return FindItemPos(GetFieldLists(ParentItem.l, ParentItem.e, num), valueIFast);
		}
		return null;
	}

	public ITEMPOS FindItemPos(ITEMPOS ParentItem, int f)
	{
		int e = ParentItem.e;
		int l = ParentItem.l;
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		return FindItemPos(GetFieldLists(ParentItem.l, ParentItem.e, f), valueIFast);
	}

	public ITEMPOS FindItemPos(FIELDTYPE ftype, int id)
	{
		return FindItemPos(GetFieldLists(ftype), id);
	}

	public ITEMPOS FindItemPos(ItemType item_type, int id)
	{
		return FindItemPos(GetLists(item_type), id);
	}

	public ITEMPOS FindItemFromField(FIELDPOS FieldPos)
	{
		int f = FieldPos.f;
		int e = FieldPos.e;
		int l = FieldPos.l;
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		return FindItemPos(GetFieldLists(FieldPos.l, FieldPos.e, FieldPos.f), valueIFast);
	}

	public ITEMPOS FindItemPosByID(int id)
	{
		ITEMPOS result = null;
		int num = 0;
		if (0 < ListCount)
		{
			do
			{
				if (num != ConversationListIndex)
				{
					int num2 = FindItemIndexByID(num, id);
					int num3;
					if (num2 > -1)
					{
						result = new ITEMPOS(num, num2);
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
					if ((byte)num3 != 0)
					{
						return result;
					}
				}
				num++;
			}
			while (num < ListCount);
		}
		return null;
	}

	public ITEMPOS FindItemPosByID(int parent_l, int f, int id)
	{
		return FindItemPos(GetFieldLists(parent_l, 0, f), id);
	}

	public int LoadClientSign()
	{
		HttpWebRequest httpWebRequest = null;
		short signature = Signature;
		short version = Version;
		string sLang = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
		string text = "\n";
		string text2 = "\n";
		string sExtraData = string.Concat(string.Concat(string.Concat(GamePrefix + text2, version.ToString()), text), signature.ToString());
		string gamePrefix = GamePrefix;
		string action = "ep_gfs";
		httpWebRequest = License.GenerateRequest(new LICENSE_INFO.REQUEST_DATA(action, gamePrefix, sLang, sExtraData, UseBetaUpdateChannel: false));
		string andDecodeResponse = License.GetAndDecodeResponse(ref httpWebRequest);
		if (!string.IsNullOrWhiteSpace(andDecodeResponse) && global::RSGlobal.RSGlobal.IsUIntFast(andDecodeResponse))
		{
			int result = Convert.ToInt32(andDecodeResponse);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return -1;
	}

	public void SaveList(string fn, int l, [MarshalAs(UnmanagedType.U1)] bool skipStrings)
	{
		BinaryWriter binaryWriter = new BinaryWriter(new FileStream(fn, FileMode.Create, FileAccess.Write));
		binaryWriter.Write(l);
		eList.WriteList(binaryWriter, l, Lists, ConversationListIndex, Game, Version, skipStrings, isRealm: false);
		binaryWriter.Close();
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Save(string FN, ToolStripProgressBar progress, [MarshalAs(UnmanagedType.U1)] bool bEncryptElements, ELEMENTS_SAVE_TYPE SaveType)
	{
		string elFile = FN + ".new";
		Save(elFile, FN, progress);
		return true;
	}

	public bool Save(string elFile, string FN, ToolStripProgressBar progress)
	{
		if (File.Exists(elFile))
		{
			File.Delete(elFile);
		}
		FileStream fileStream = new FileStream(elFile, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		binaryWriter.Write(Version);
		binaryWriter.Write(Signature);
		if (Version >= 350)
		{
			binaryWriter.Write(TimeStamp);
			OrgData ??= Array.Empty<byte>();
			ComputerName ??= Array.Empty<byte>();
			HardInfo ??= Array.Empty<byte>();
			binaryWriter.Write(OrgData.Length);
			binaryWriter.Write(OrgData);
			binaryWriter.Write(tag_name);
			binaryWriter.Write(ComputerName.Length);
			binaryWriter.Write(ComputerName);
			binaryWriter.Write(ComputerTimestamp);
			binaryWriter.Write(tag_info);
			binaryWriter.Write(HardInfo.Length);
			binaryWriter.Write(HardInfo);
			for (int i = 0; i < Lists.Length; i++)
			{
				if (i == ConversationListIndex)
				{
					for (int j = 0; j < Lists[i].elementValues.Length; j++)
					{
						int num = Math.Min(Lists[i].elementValues[j].Length, Lists[i].FieldDataTypes.Length);
						for (int k = 0; k < num; k++)
						{
							WriteElementValue(binaryWriter, i, j, k);
						}
					}
				}
				else
				{
					List<byte> list = new List<byte>();
					int num2 = Lists[i].elementValues.Length;
					binaryWriter.Write(num2);
					if (num2 <= 0)
					{
						continue;
					}
					for (int l = 0; l < num2; l++)
					{
						using MemoryStream memoryStream = new MemoryStream();
						using BinaryWriter bw = new BinaryWriter(memoryStream);
						int num3 = Math.Min(Lists[i].elementValues[l].Length, Lists[i].FieldDataTypes.Length);
						for (int m = 0; m < num3; m++)
						{
							WriteElementValue(bw, i, l, m);
						}
						byte[] array = memoryStream.ToArray();
						int num4 = array.Length;
						byte[] array2 = Lists[i].mppc_managed.compress(array);
						list.AddRange(array2);
						binaryWriter.Write(Convert.ToInt32(Lists[i].GetValue(l, 0)));
						binaryWriter.Write(Convert.ToInt16(array2.Length));
					}
					int value = list.ToArray().Length;
					binaryWriter.Write(value);
					binaryWriter.Write(list.ToArray());
				}
				if (progress != null)
				{
					int listCount = ListCount;
					int value2;
					if (i <= 0)
					{
						value2 = 0;
					}
					else if (listCount <= 0)
					{
						value2 = 100;
					}
					else
					{
						int num5 = 1 - (int)((double)i / (double)listCount * -99.0);
						num5 = ((num5 > 100) ? 100 : num5);
						value2 = num5;
					}
					progress.Value = value2;
					Application.DoEvents();
				}
			}
		}
		binaryWriter.Close();
		fileStream.Close();
		File.Copy(elFile, FN, overwrite: true);
		return true;
	}

	private void WriteElementValue(BinaryWriter writer, int listIndex, int elementIndex, int fieldIndex)
	{
		eList list = Lists[listIndex];
		object value = list.elementValues[elementIndex][fieldIndex];
		FIELD_DATA_TYPE fieldType = list.FieldDataTypes[fieldIndex];
		if (value == null && (fieldType.data_type == FIELD_DATA_TYPE_ENUM.String || fieldType.data_type == FIELD_DATA_TYPE_ENUM.WString || fieldType.data_type == FIELD_DATA_TYPE_ENUM.Bool))
		{
			// Campos binários do elements.data têm largura fixa. Um valor vazio deve
			// ocupar a largura declarada no schema, e não ser enviado como buffer nulo.
			value = new byte[fieldType.size];
			list.elementValues[elementIndex][fieldIndex] = value;
		}
		try
		{
			eList.writeValue(writer, value, fieldType.data_type, fieldIndex, null);
		}
		catch (Exception ex)
		{
			string listName = string.IsNullOrEmpty(list.uListName) ? list.Name : list.uListName;
			string fieldName = (list.elementFields != null && fieldIndex < list.elementFields.Length) ? list.elementFields[fieldIndex] : fieldIndex.ToString();
			throw new InvalidDataException($"Falha ao salvar a lista {listIndex} ({listName}), item {elementIndex}, campo {fieldIndex} ({fieldName}).", ex);
		}
	}

	private void WriteValue(BinaryWriter bw, object value, string type)
	{
		if (type.StartsWith("int") || type.StartsWith("int32"))
		{
			bw.Write((int)value);
		}
		else if (type.StartsWith("short") || type.StartsWith("int16") || type.StartsWith("uint16"))
		{
			bw.Write((short)value);
		}
		else if (type.StartsWith("uint") || type.StartsWith("uint32"))
		{
			bw.Write((uint)value);
		}
		else if (type.StartsWith("long") || type.StartsWith("int64"))
		{
			bw.Write((long)value);
		}
		else if (type.StartsWith("ulong") || type.StartsWith("uint64"))
		{
			bw.Write((ulong)value);
		}
		else if (type.StartsWith("float"))
		{
			bw.Write((float)value);
		}
		else if (type.StartsWith("double"))
		{
			bw.Write((double)value);
		}
		else if (type.StartsWith("byte") || type.StartsWith("byte:"))
		{
			bw.Write((byte[])value);
		}
		else if (type.StartsWith("wstring") || type.StartsWith("string") || type.StartsWith("wstring:") || type.StartsWith("string:"))
		{
			bw.Write((byte[])value);
		}
		else
		{
			bw.Write((byte[])value);
		}
	}

	public unsafe void Export(string RulesFile, string TargetFile)
	{
		Hashtable hashtable = null;
		hashtable = new Hashtable();
		global::RSGlobal.RSGlobal.loadRules(RulesFile, &hashtable, isinclude: false);
		if (File.Exists(TargetFile))
		{
			File.Delete(TargetFile);
		}
		FileStream fileStream = new FileStream(TargetFile, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		short num = Convert.ToInt16((string)hashtable["SETVERSION"]);
		binaryWriter.Write(num);
		if (hashtable.ContainsKey("SETSIGNATURE"))
		{
			binaryWriter.Write(Convert.ToInt16((string)hashtable["SETSIGNATURE"]));
		}
		else
		{
			binaryWriter.Write(Signature);
		}
		int num2 = Lists.Length;
		if (hashtable.ContainsKey("REMOVELISTSCOUNT"))
		{
			num2 -= Convert.ToInt32((string)hashtable["REMOVELISTSCOUNT"]);
		}
		int num3 = 0;
		if (0 < (nint)Lists.LongLength)
		{
			do
			{
				if (!hashtable.ContainsKey("REMOVELIST:" + num3))
				{
					if (num3 >= num2)
					{
						break;
					}
					if (num3 == 0 && Game == GAMES.PW && num > 7)
					{
						binaryWriter.Write(TimeStamp);
					}
					else if (hashtable.ContainsKey("REPLACEOFFSET:" + num3))
					{
						char[] separator = new char[2] { '-', ' ' };
						string[] array = ((string)hashtable["REPLACEOFFSET:" + num3]).Split(separator);
						int num4 = array.Length;
						if (num4 > 1)
						{
							byte[] array2 = new byte[num4];
							int num5 = 0;
							if (0 < num4)
							{
								do
								{
									array2[num5] = Convert.ToByte(array[num5], 16);
									num5++;
								}
								while (num5 < (nint)array.LongLength);
							}
							if ((nint)array2.LongLength > 0)
							{
								binaryWriter.Write(array2);
							}
						}
					}
					else if (Lists[num3].listOffsetData != null)
					{
						if (num3 == Get_NPC_TALK_ListIndex())
						{
							Write_NPC_TALK_Offsets(Lists[num3].NPC_TALK, binaryWriter, bEncryptElements: false);
						}
						else if (num3 == Get_talk_proc_ListIndex())
						{
							byte[] listOffsetData = Lists[num3].listOffsetData;
							binaryWriter.Write(SecretDecrypter.DecryptBytes(listOffsetData, bBase64: false));
						}
						else
						{
							binaryWriter.Write(Lists[num3].listOffsetData);
						}
					}
					if (num3 == ConversationListIndex)
					{
						eList.writeValue(binaryWriter, Lists[num3].elementValues[0][0], FIELD_DATA_TYPE_ENUM.Bool, 0, null);
					}
					else
					{
						binaryWriter.Write(Lists[num3].elementValues.Length);
						int num6 = 0;
						if (0 < (nint)Lists[num3].elementValues.LongLength)
						{
							do
							{
								int num7 = 0;
								if (0 < GetFieldsCount(num3))
								{
									do
									{
										Application.DoEvents();
										if (GetFieldType(num3, num6, num7) == (FIELDTYPE)87 && LastAddons != null && LastAddons.ContainsKey(num))
										{
											int valueIFast = Lists[num3].GetValueIFast(num6, num7);
											GC.KeepAlive(this);
											if (valueIFast > LastAddons[num] && num3 == 35)
											{
												switch (num7)
												{
												case 11:
													eList.writeValue(binaryWriter, 672, FIELD_DATA_TYPE_ENUM.Int, 11, null);
													goto IL_0597;
												case 12:
													eList.writeValue(binaryWriter, 673, FIELD_DATA_TYPE_ENUM.Int, 12, null);
													goto IL_0597;
												}
											}
										}
										if (Game == GAMES.PW && Version == 29 && (num == 27 || num == 28) && num3 == 123 && num7 == 2)
										{
											eList.writeValue(binaryWriter, 0, FIELD_DATA_TYPE_ENUM.Int, 2, null);
										}
										else
										{
											string text = ":";
											if (hashtable.ContainsKey(string.Concat(string.Concat("ADDVALUE:" + num3, text), num7)))
											{
												binaryWriter.Write(0);
											}
											string text2 = ":";
											if (!hashtable.ContainsKey(string.Concat(string.Concat("REMOVEVALUE:" + num3, text2), num7)))
											{
												eList eList2 = Lists[num3];
												eList.writeValue(binaryWriter, eList2.elementValues[num6][num7], eList2.FieldDataTypes[num7].data_type, num7, null);
											}
											string text3 = ":";
											if (hashtable.ContainsKey(string.Concat(string.Concat("ADDVALUESRANGE:" + num3, text3), num7 + 1)))
											{
												string text4 = ":";
												int num8 = Convert.ToInt32(hashtable[string.Concat(string.Concat("ADDVALUESRANGE:" + num3, text4), num7 + 1)]);
												if (0 < num8)
												{
													int num9 = num8;
													do
													{
														binaryWriter.Write(0);
														num9--;
													}
													while (num9 != 0);
												}
											}
										}
										goto IL_0597;
										IL_0597:
										num7++;
									}
									while (num7 < GetFieldsCount(num3));
								}
								if (hashtable.ContainsKey("ADDVALUESRANGE:" + num3))
								{
									int num10 = Convert.ToInt32(hashtable["ADDVALUESRANGE:" + num3]);
									if (0 < num10)
									{
										int num11 = num10;
										do
										{
											binaryWriter.Write(0);
											num11--;
										}
										while (num11 != 0);
									}
								}
								num6++;
							}
							while (num6 < (nint)Lists[num3].elementValues.LongLength);
						}
					}
				}
				num3++;
			}
			while (num3 < (nint)Lists.LongLength);
		}
		if (hashtable.ContainsKey("ADDLISTSCOUNT"))
		{
			int num12 = Convert.ToInt32((string)hashtable["ADDLISTSCOUNT"]);
			if (0 < num12)
			{
				int num13 = num12;
				do
				{
					binaryWriter.Write(0);
					num13--;
				}
				while (num13 != 0);
			}
		}
		binaryWriter.Close();
		fileStream.Close();
		GC.KeepAlive(this);
	}

	public string GetItemID(ITEMPOS ItemPos)
	{
		int e = ItemPos.e;
		int l = ItemPos.l;
		int num = Lists[l].getid(e);
		GC.KeepAlive(this);
		int num2 = num;
		string result = num2.ToString();
		GC.KeepAlive(this);
		return result;
	}

	public string GetItemID(int l, int e)
	{
		int num = Lists[l].getid(e);
		GC.KeepAlive(this);
		int num2 = num;
		string result = num2.ToString();
		GC.KeepAlive(this);
		return result;
	}

	public int getid(ITEMPOS ItemPos)
	{
		int e = ItemPos.e;
		int l = ItemPos.l;
		int result = Lists[l].getid(e);
		GC.KeepAlive(this);
		return result;
	}

	public int getid(int l, int e)
	{
		int result = Lists[l].getid(e);
		GC.KeepAlive(this);
		return result;
	}

	public int GetItemsCount()
	{
		return ItemCount;
	}

	public int GetItemsCount(int l)
	{
		if (l >= 0 && l < ListCount)
		{
			object[][] elementValues = Lists[l].elementValues;
			if (elementValues != null)
			{
				return elementValues.Length;
			}
		}
		return 0;
	}

	public ListViewItem GetItem(int l, int e, [MarshalAs(UnmanagedType.U1)] bool NameIsFirst)
	{
		return CreateListViewItem(GetItemInfo(new ITEMPOS(l, e), bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst);
	}

	public ListViewItem GetItem(int l, int e)
	{
		return CreateListViewItem(GetItemInfo(new ITEMPOS(l, e), bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst: false);
	}

	public ListViewItem GetItem(ITEMPOS ItemPos)
	{
		return CreateListViewItem(GetItemInfo(ItemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst: true);
	}

	public string GetParsedItemName(int l, int e, [MarshalAs(UnmanagedType.U1)] bool bRealAddonName)
	{
		if (l < 0)
		{
			string result = TextStorage.TEXTS._GetText(151, 0, null);
			GC.KeepAlive(this);
			return result;
		}
		string text = null;
		int f3;
		FIELDTYPE fIELDTYPE;
		if (l == addons_l && bRealAddonName)
		{
			AddonsCollection addons = Addons;
			if (addons != null && addons.bLoaded)
			{
				switch (Game)
				{
				case GAMES.PW:
				{
					int id2 = Lists[l].getid(e);
					GC.KeepAlive(this);
					text = RSCommon.GetParsedItemName(Addons.GetAddonNameByID(id2));
					break;
				}
				case GAMES.JD:
				{
					if (Skills == null)
					{
						break;
					}
					string name = "param1";
					int f = Lists[l].get_fields(name);
					if (GetFieldType(l, e, f) == (FIELDTYPE)80)
					{
						int valueI = GetValueI(l, e, "param1");
						text = Skills.GetSkillName(valueI, bNormalText: false);
						string name2 = "param2";
						int f2 = Lists[l].get_fields(name2);
						if (GetFieldType(l, e, f2) == (FIELDTYPE)80)
						{
							int valueI2 = GetValueI(l, e, "param2");
							string skillName = Skills.GetSkillName(valueI2, bNormalText: false);
							text = string.Concat(text, " -> " + skillName);
						}
						else
						{
							string text2 = " +";
							text = string.Concat(text, text2 + GetValue(l, e, "param2"));
						}
					}
					else
					{
						int id = Lists[l].getid(e);
						GC.KeepAlive(this);
						text = RSCommon.GetParsedItemName(Addons.GetAddonNameByID(id));
					}
					break;
				}
				}
			}
			else
			{
				GAMES game = Game;
				if (game == GAMES.FW || game == GAMES.SW || game == GAMES.ROG || game == GAMES.TOS)
				{
					string name3 = "type";
					f3 = Lists[l].get_fields(name3);
					FIELDTYPE fieldType = GetFieldType(l, e, f3);
					if (fieldType != (FIELDTYPE)18 && fieldType != (FIELDTYPE)58)
					{
						if (fieldType == (FIELDTYPE)55)
						{
							fIELDTYPE = (FIELDTYPE)4005;
							goto IL_02de;
						}
						fIELDTYPE = fieldType;
					}
					else
					{
						fIELDTYPE = (FIELDTYPE)GetExtraType(l, e, f3);
					}
					if (fIELDTYPE > FIELDTYPE.Auto)
					{
						goto IL_02de;
					}
				}
			}
		}
		goto IL_0274;
		IL_02de:
		int num = addons_l;
		int valueIFast = Lists[num].GetValueIFast(e, f3);
		GC.KeepAlive(this);
		int valueI3 = GetValueI(addons_l, e, "num_params");
		decimal num2 = GetValueDecimal(addons_l, e, "param1");
		decimal num3 = GetValueDecimal(addons_l, e, "param2");
		decimal valueDecimal = GetValueDecimal(addons_l, e, "param3");
		decimal value = valueIFast;
		text = DecodedValues.DecodeValue((int)fIELDTYPE, value);
		bool flag = text.Contains("%s");
		if (valueI3 >= 2)
		{
			decimal num4 = 500m;
			if (num3 > num4)
			{
				goto IL_03ae;
			}
		}
		if (flag)
		{
			goto IL_03ae;
		}
		goto IL_040e;
		IL_0274:
		if (string.IsNullOrWhiteSpace(text))
		{
			text = GetRealItemName(l, e);
			if (RSCommon.IsTagColorExist(text))
			{
				text = text.Substring(7, text.Length - 7);
			}
		}
		if (RAE.RSGlobal.debug_show_listindex)
		{
			text = string.Concat(l + ": ", text);
		}
		GC.KeepAlive(this);
		return text;
		IL_040e:
		int _valCount = 0;
		text = Helpers.ConvertCStringToCompositeFormatting(text, out _valCount);
		switch (_valCount)
		{
		case 3:
			text = string.Format(text, num2, num3, valueDecimal);
			break;
		case 2:
			text = string.Format(text, num2, num3);
			break;
		case 1:
			text = string.Format(text, num2);
			break;
		}
		goto IL_0274;
		IL_03ae:
		_ = (int)num2;
		num2 = num3;
		num3 = valueDecimal;
		string text3 = " $skill ";
		if (text.Contains("%s"))
		{
			text = text.Replace("%s", text3);
		}
		else
		{
			string text4 = ")";
			text = string.Concat(text, string.Concat(" (" + text3, text4));
		}
		goto IL_040e;
	}

	public string GetParsedItemName(int l, int e)
	{
		return GetParsedItemName(l, e, bRealAddonName: true);
	}

	public string GetParsedItemName(ITEMPOS pos)
	{
		if (pos == null)
		{
			string result = TextStorage.TEXTS._GetText(151, 0, null);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		int e = pos.e;
		int l = pos.l;
		return GetParsedItemName(l, e, bRealAddonName: true);
	}

	public string GenerateItemTagColor(int l, int e, Color newcolor)
	{
		string text = GetRealItemName(l, e);
		if (RSCommon.IsTagColorExist(text))
		{
			text = text.Substring(7);
		}
		text = RSCommon.Color2ColorTag(newcolor) + text;
		GC.KeepAlive(this);
		return text;
	}

	public Color GetTagColor(int l, int e)
	{
		Color tagColor = RSCommon.GetTagColor(GetRealItemName(l, e));
		GC.KeepAlive(this);
		return tagColor;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsNumericType(int l, int f)
	{
		FIELD_DATA_TYPE_ENUM data_type = Lists[l].FieldDataTypes[f].data_type;
		FIELD_DATA_TYPE_ENUM fIELD_DATA_TYPE_ENUM = data_type;
		if ((uint)(fIELD_DATA_TYPE_ENUM - 1) > 6u)
		{
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFloatedField(int l, int f)
	{
		FIELD_DATA_TYPE_ENUM data_type = Lists[l].FieldDataTypes[f].data_type;
		int num = ((data_type == FIELD_DATA_TYPE_ENUM.Float || data_type == FIELD_DATA_TYPE_ENUM.Double) ? 1 : 0);
		return (byte)num != 0;
	}

	public void LoadDataBase([MarshalAs(UnmanagedType.U1)] bool isPCK, [MarshalAs(UnmanagedType.U1)] bool onlyAddons)
	{
		string text = null;
		if (RAE.RSGlobal.antirecurse_LoadDataBase)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_LoadDataBase = true;
		try
		{
			if (!onlyAddons)
			{
				text = null;
				if (Params.UsePck && PCKs != null && !CommonStorage.AParams.DontLoadLuaFromPck)
				{
					GAMES game = Game;
					bool fromPck;
					int num;
					switch (game)
					{
					case GAMES.PW:
					{
						string pck_name3 = "configs";
						if (PCKs.LoadIfNotLoaded(pck_name3) && PCKs["configs"].Game == Game)
						{
							string path = "configs\\skillstr.txt";
							byte[] fileB = PCKs.GetFileB(path);
							if (fileB != null)
							{
								text = Encoding.Unicode.GetString(fileB);
							}
						}
						break;
					}
					case GAMES.FW:
					case GAMES.SW:
						{
							fromPck = false;
							if (game == GAMES.FW)
							{
								string pck_name = "script";
								if (PCKs.LoadIfNotLoaded(pck_name))
								{
									string pck_name2 = "script";
									GAMES game2 = PCKs[pck_name2].Game;
									if (game2 == Game)
									{
										num = 1;
										goto IL_014e;
									}
								}
								num = 0;
								goto IL_014e;
							}
							goto IL_015a;
						}
						IL_014e:
						fromPck = (byte)num != 0;
						goto IL_015a;
						IL_015a:
						try
						{
							LoadGameLuaScriptsDb(fromPck);
						}
						catch (Exception ex)
						{
							string text2 = "Error loading one of lua script: " + ex.Message;
							string caption = "Error";
							MessageBox.Show(text2, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							LoadGameLuaScriptsDb(fromPck: false);
						}
						break;
					}
				}
				else
				{
					GAMES game3 = Game;
					if (game3 == GAMES.FW || game3 == GAMES.SW)
					{
						LoadGameLuaScriptsDb(fromPck: false);
					}
				}
				if (text == null)
				{
					string path2 = null;
					switch (Game)
					{
					case GAMES.FW:
					{
						string text7 = "\\Database\\FW_skillstr_ch.txt";
						path2 = Application.StartupPath + text7;
						break;
					}
					default:
					{
						string text3 = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
						string text4 = ".txt";
						string text5 = "_skillstr_";
						string gamePrefix = GamePrefix;
						string text6 = "\\Database\\";
						path2 = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text6, gamePrefix), text5), text3), text4);
						break;
					}
					case GAMES.Chibi:
						break;
					}
					if (File.Exists(path2))
					{
						text = File.ReadAllText(path2);
					}
					if (text == null)
					{
						goto IL_02b2;
					}
				}
				Skills = new SkillsCollection(Lists, GamePrefix, ref text);
			}
			goto IL_02b2;
			IL_02b2:
			if (!isPCK)
			{
				GAMES game4 = Game;
				if (game4 == GAMES.PW || game4 == GAMES.JD)
				{
					Addons = new AddonsCollection(Lists, Params.UseAddonsFilter, DBReader, LastAddons, DecodedValues, Skills);
				}
			}
		}
		finally
		{
			RAE.RSGlobal.antirecurse_LoadDataBase = false;
		}
	}

	public ITEMINFO GetItemInfoByID(int l, int id)
	{
		ITEMPOS itemPos = null;
		int num = FindItemIndexByID(l, id);
		if (num > -1)
		{
			itemPos = new ITEMPOS(l, num);
		}
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bUseCache, [MarshalAs(UnmanagedType.U1)] bool bCheckIsFreeID, [MarshalAs(UnmanagedType.U1)] bool bCheckHasReferences)
	{
		List<string> list = null;
		if (ItemPos != null)
		{
			Dictionary<int, ITEMINFO>[] itemsCache = ItemsCache;
			if (itemsCache != null)
			{
				int l = ItemPos.l;
				if (itemsCache[l] == null)
				{
					// v145/v153 can touch many lists while the navigation UI is built.
					// Reserving 2K slots for every touched list retains hundreds of MB
					// even when only a handful of rows are visible.
					int initialCapacity = LowMemory153Compatibility ? 64 : 2048;
					ItemsCache[l] = new Dictionary<int, ITEMINFO>(Math.Min(GetItemsCount(l), initialCapacity));
				}
				if (bUseCache && ItemsCache[l].ContainsKey(ItemPos.e))
				{
					ITEMINFO result = ItemsCache[l][ItemPos.e];
					GC.KeepAlive(this);
					return result;
				}
				ITEMINFO iTEMINFO = new ITEMINFO();
				iTEMINFO.pos = new ITEMPOS(ItemPos.l, ItemPos.e);
				int e = ItemPos.e;
				int num = Lists[l].getid(e);
				GC.KeepAlive(this);
				iTEMINFO.id = num;
				int num2 = num;
				iTEMINFO.ID = num2.ToString();
				if (bCheckIsFreeID)
				{
					int id = iTEMINFO.id;
					int e2 = ItemPos.e;
					int num3 = ((!IsFreeID(l, e2, id, null, bInAllLists: false)) ? 1 : 0);
					iTEMINFO.bOcupiedID = (byte)num3 != 0;
				}
				ItemType item_type = (iTEMINFO.item_type = GetItemType(l, bNpcMobAndMineIsSame: false));
				if (bCheckHasReferences)
				{
					int num4 = (((iTEMINFO.RefCount = References.GetCount(l, item_type, iTEMINFO.id)) > 0) ? 1 : 0);
					iTEMINFO.bHasReferences = (byte)num4 != 0;
				}
				list = null;
				iTEMINFO.bHasErrors = CheckItemErrors(ItemPos, bFast: true, ref list);
				if (iTEMINFO.name == null)
				{
					iTEMINFO.name = GetParsedItemName(ItemPos);
					Color itemColor = GetItemColor(ItemPos.l, ItemPos.e);
					iTEMINFO.color = itemColor;
				}
				if (Lists[l].ListType != ItemType.PW_RECIPE_ESSENCE)
				{
					if (IsMobsList(l))
					{
						string name = iTEMINFO.name;
						iTEMINFO.name = GetPowerLvlPrefix(ItemPos) + name;
					}
					if (IsListContainSubItems(l))
					{
						iTEMINFO.SubItemsCount = GetItemSubItemsCount(iTEMINFO.pos);
					}
				}
				else if (Params.UseAlternativeRecipesNames)
				{
					int result_f = 0;
					ITEMPOS iTEMPOS = GenerateRecipeResult(ItemPos, ref result_f, bRandomItem: false);
					if (iTEMPOS != null)
					{
						iTEMINFO.name = GetParsedItemName(iTEMPOS);
						int valueI = GetValueI(ItemPos, "num_to_make");
						if (valueI > 1)
						{
							string name2 = iTEMINFO.name;
							iTEMINFO.name = string.Concat(name2, " ×" + valueI);
						}
						Color itemColor2 = GetItemColor(iTEMPOS.l, iTEMPOS.e);
						iTEMINFO.color = itemColor2;
					}
				}
				iTEMINFO.IconName = GetIconName(ItemPos, ref iTEMINFO.IsTgaIcon);
				int id2 = iTEMINFO.id;
				LISTandID item = new LISTandID
				{
					l = l
				};
				id2 = ((id2 > 1000000) ? 100000 : id2);
				item.id = id2;
				Color itemCategoryColor = GetItemCategoryColor(item);
				iTEMINFO.CatColor = itemCategoryColor;
				if (!ItemsCache[l].ContainsKey(ItemPos.e))
				{
					// The visible grid asks for every row repeatedly while painting,
					// sorting and measuring.  A tiny cache on a 2K-4K row list causes
					// constant eviction/recreation and can allocate several GB per
					// minute. Keep the active list stable, while background lists stay
					// tightly bounded for PW v145/v153.
					// During startup selected_list is not assigned yet, although list 0
					// is already being painted. Treat it as active explicitly so the
					// first screen cannot enter an eviction/allocation loop.
					bool activeOrStartupList = l == RAE.RSGlobal.selected_list || l == 0;
					int cacheLimit = (LowMemory153Compatibility && activeOrStartupList)
						? Math.Min(Math.Max(GetItemsCount(l), 512), 4096)
						: 256;
					if (LowMemory153Compatibility && ItemsCache[l].Count >= cacheLimit)
					{
						using (Dictionary<int, ITEMINFO>.KeyCollection.Enumerator enumerator = ItemsCache[l].Keys.GetEnumerator())
						{
							if (enumerator.MoveNext())
							{
								ItemsCache[l].Remove(enumerator.Current);
							}
						}
					}
					ItemsCache[l].Add(ItemPos.e, iTEMINFO);
				}
				else
				{
					ItemsCache[l][ItemPos.e] = iTEMINFO;
				}
				GC.KeepAlive(this);
				return iTEMINFO;
			}
		}
		return null;
	}

	public ITEMINFO GetItemInfo(ITEMPOS ItemPos)
	{
		return GetItemInfo(ItemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(int l, int e)
	{
		ITEMPOS itemPos = new ITEMPOS(l, e);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(ITEMPOS ParentItem, string fieldName)
	{
		if (ParentItem == null)
		{
			return null;
		}
		ITEMPOS itemPos = FindItemPos(ParentItem, fieldName);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(ITEMPOS ParentItem, int f)
	{
		if (ParentItem == null)
		{
			return null;
		}
		int e = ParentItem.e;
		int l = ParentItem.l;
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		ITEMPOS itemPos = FindItemPos(GetFieldLists(ParentItem.l, ParentItem.e, f), valueIFast);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(int id)
	{
		ITEMPOS itemPos = FindItemPos(MattersLists, id);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(string id)
	{
		ITEMPOS itemPos = FindMatter(id);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(int[] lists, int id)
	{
		ITEMPOS itemPos = FindItemPos(lists, id);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public ITEMINFO GetItemInfo(int[] lists, string id)
	{
		ITEMPOS itemPos = FindItemPos(lists, global::RSGlobal.RSGlobal.UIntParseFast(id));
		GC.KeepAlive(this);
		return GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
	}

	public int valindex(int l, int f)
	{
		switch (Game)
		{
		default:
			GC.KeepAlive(this);
			return f;
		case GAMES.JD:
		{
			int valueIndexByBaseVersion150_JD = RAE.RSGlobal.GetValueIndexByBaseVersion150_JD(l, f, (ushort)Version);
			GC.KeepAlive(this);
			return valueIndexByBaseVersion150_JD;
		}
		case GAMES.FW:
		{
			int valueIndexByBaseVersion547_FW = RAE.RSGlobal.GetValueIndexByBaseVersion547_FW(l, f, (ushort)Version);
			GC.KeepAlive(this);
			return valueIndexByBaseVersion547_FW;
		}
		case GAMES.PW:
			GC.KeepAlive(this);
			return f;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldExist(FIELDPOS fp)
	{
		int l = fp.l;
		int num = ((l > -1 && fp.e > -1 && fp.f > -1 && l < (nint)Lists.LongLength && fp.e < GetItemsCount(l) && fp.f < GetFieldsCount(fp.l)) ? 1 : 0);
		return (byte)num != 0;
	}

	public int GetFieldsCount(int l)
	{
		nint num = (nint)Lists[l].elementTypes.LongLength;
		GC.KeepAlive(this);
		return (int)num;
	}

	public void ExportItems(string file, int ListIndex, int[] itemsindices)
	{
		if (File.Exists(file))
		{
			File.Delete(file);
		}
		StreamWriter streamWriter = new StreamWriter(file, append: false, Encoding.Unicode);
		int num = ListIndex;
		string text = num.ToString();
		if (Game != GAMES.Chibi && !CommonStorage.AParams.ItemsImportCompatibilityUdE)
		{
			text = Lists[ListIndex].uListName;
		}
		short version = Version;
		string text2 = " ";
		streamWriter.Write(string.Concat(version + text2, text));
		int num2 = 0;
		if (0 < (nint)itemsindices.LongLength)
		{
			do
			{
				int elementIndex = itemsindices[num2];
				string text3 = "\n";
				streamWriter.Write(text3 + Lists[ListIndex].GetValue(elementIndex, 0));
				int num3 = 1;
				if (1 < GetFieldsCount(ListIndex))
				{
					do
					{
						string text4 = Lists[ListIndex].GetValue(elementIndex, num3, roundTrip: true);
						if (text4.Length > 1 && (text4.Contains("\n") || text4.Contains("\r")))
						{
							text4 = text4.Replace("\n", "\\n");
							text4 = text4.Replace("\r", "\\r");
						}
						streamWriter.Write("\r" + text4);
						num3++;
					}
					while (num3 < GetFieldsCount(ListIndex));
				}
				num2++;
			}
			while (num2 < (nint)itemsindices.LongLength);
		}
		streamWriter.Close();
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ImportItemsContent(string FileContent, ref int ChangedListIndex, ref int[] ChangedItemsIndices, ref int ChangedElementsCounter, ref int AddedElementsCounter, ref ITEM_REPLACE_MODE ReplaceMode, Form owner)
	{
		int num = FileContent.IndexOf("\n");
		if (num == -1)
		{
			MessageBox.Show("Erro: O conteúdo do arquivo não está no formato esperado. Não foi encontrado um caractere de nova linha.", "Erro de Importação", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		string text = FileContent.Substring(0, num);
		string[] array = text.Split(' ');
		if (!short.TryParse(array[0], out var result))
		{
			MessageBox.Show("Erro: A versão especificada no arquivo não é válida. Valor encontrado: '" + array[0] + "'", "Erro de Importação", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		string text2 = array[1];
		int num2;
		if (global::RSGlobal.RSGlobal.IsUIntFast(text2))
		{
			num2 = global::RSGlobal.RSGlobal.UIntParseFast(text2);
			text2 = Lists[num2].uListName;
		}
		else
		{
			num2 = get_LI(text2);
		}
		ChangedListIndex = num2;
		char[] separator = new char[1] { '\n' };
		string[] array2 = FileContent.Substring(text.Length + 1).Split(separator);
		ChangedItemsIndices = new int[(nint)array2.LongLength];
		eListCollection eListCollection2 = new eListCollection(Game, result);
		int num3 = ((Game == GAMES.Chibi) ? num2 : eListCollection2.get_LI(text2));
		int num4 = 0;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				char[] separator2 = new char[1] { '\r' };
				string[] array3 = array2[num4].Split(separator2);
				int num5 = array3.Length;
				object[] array4 = new object[num5 + 1];
				int num6 = 0;
				if (0 < num5)
				{
					do
					{
						eList[] lists = eListCollection2.Lists;
						if (lists == null)
						{
							string type = "int";
							string[] elementTypes = Lists[num2].elementTypes;
							if (num6 < (nint)elementTypes.LongLength)
							{
								type = elementTypes[num6];
							}
							array4[num6] = DeserializeValue(array3[num6], type);
						}
						else
						{
							array4[num6] = DeserializeValue(array3[num6], lists[num3].elementTypes[num6]);
						}
						num6++;
					}
					while (num6 < (nint)array3.LongLength);
				}
				if (eListCollection2.Lists != null && (nint)array3.LongLength != GetFieldsCount(num2))
				{
					eList destList = Lists[num2];
					array4 = ConvertItem(eListCollection2.Lists[num3], destList, array4, Lists[0].IDsHashSet);
				}
				string id = array3[0];
				int num7 = FindItemIndexByID(num2, id);
				if (num7 > -1)
				{
					int num8 = (int)ReplaceMode;
					if (num8 != 3)
					{
						if (num8 != 4)
						{
							switch (num8)
							{
							default:
							{
								int[] itemsindices = new int[1] { num7 };
								ActionsHistory.stChangeItems(num2, itemsindices, null, null, -1);
								if ((nint)array4.LongLength - 1 == GetFieldsCount(num2))
								{
									array4.CopyTo(Lists[num2].elementValues[num7], 0);
								}
								else
								{
									int num9 = 1;
									if (1 < (nint)Lists[num2].elementTypes.LongLength - 1)
									{
										while (num9 + 1 < (nint)array4.LongLength - 1)
										{
											Lists[num2].elementValues[num7][num9] = array4[num9];
											num9++;
											if (num9 >= (nint)Lists[num2].elementTypes.LongLength - 1)
											{
												break;
											}
										}
									}
								}
								ActionsHistory.Complete();
								ChangedElementsCounter++;
								ItemChanged(num2, num7);
								ChangedItemsIndices[num4] = num7;
								goto IL_0459;
							}
							case 0:
								break;
							case 2:
								goto IL_0459;
							}
							if (new ImportModeSelector(CStorage).ShowDialog(owner) != DialogResult.OK)
							{
								break;
							}
							ReplaceMode = (ITEM_REPLACE_MODE)CommonStorage.iData;
							num4--;
							goto IL_0459;
						}
					}
					else if (num8 != 4)
					{
						goto IL_0462;
					}
					int e = GetItemsCount(num2) - 1;
					int num10 = Lists[num2].getid(e);
					GC.KeepAlive(this);
					int firstnewid = num10 + 1;
					array4[0] = GetFreeID(num2, ref firstnewid);
				}
				goto IL_0462;
				IL_0459:
				num4++;
				continue;
				IL_0462:
				int num11 = GetItemsCount(num2) - 1;
				int[] selecteditems_before = new int[1] { num11 };
				int itemsCount = GetItemsCount(num2);
				int[] itemsindices2 = new int[1] { itemsCount };
				ActionsHistory.stAddItems(num2, itemsindices2, selecteditems_before, -1);
				ChangedItemsIndices[num4] = AddItem(num2, array4);
				ActionsHistory.Complete();
				AddedElementsCounter++;
				goto IL_0459;
			}
			while (num4 < (nint)array2.LongLength);
		}
		int num12 = ((FileChanged || ChangedElementsCounter > 0 || AddedElementsCounter > 0) ? 1 : 0);
		FileChanged = (byte)num12 != 0;
		ItemsCache[num2] = null;
		int num13 = ((ChangedElementsCounter > 0 || AddedElementsCounter > 0) ? 1 : 0);
		return (byte)num13 != 0;
	}

	public static object[] GetDefaultItem(eList List)
	{
		return (List.ItemCount <= 0) ? CreateEmptyItem(List) : global::RSGlobal.RSGlobal.CloneArray(List.elementValues[0]);
	}

	public object[] CreateEmptyItem(int l)
	{
		object[] result = CreateEmptyItem(Lists[l]);
		GC.KeepAlive(this);
		return result;
	}

	public static object[] CreateEmptyItem(eList List)
	{
		string[] elementTypes = List.elementTypes;
		int num = elementTypes.Length;
		object[] array = new object[num + 1];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				array[num2] = CreateEmptyField(elementTypes[num2]);
				num2++;
				elementTypes = List.elementTypes;
			}
			while (num2 < (nint)elementTypes.LongLength);
		}
		return array;
	}

	public object CreateEmptyField(int l, int f)
	{
		object result = CreateEmptyField(Lists[l].elementTypes[f]);
		GC.KeepAlive(this);
		return result;
	}

	public static object CreateEmptyField(string type)
	{
		switch (type)
		{
		case "int16":
			return (short)0;
		case "uint16":
			return (ushort)0;
		case "int":
			return 0;
		case "uint":
			return 0u;
		case "int64":
			return 0L;
		case "uint64":
			return 0uL;
		case "float":
			return 0f;
		case "double":
			return 0.0;
		default:
			if (type.StartsWith("byte:"))
			{
				return new byte[global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(5))];
			}
			if (type.StartsWith("wstring:"))
			{
				return new byte[global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(8))];
			}
			if (type.StartsWith("string:"))
			{
				return new byte[global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(7))];
			}
			return null;
		}
	}

	public static object DeserializeValue(string Value, string type)
	{
		switch (type)
		{
		case "int16":
			if (Value == "")
			{
				Value = "0";
			}
			return Convert.ToInt16(Value);
		case "uint16":
			if (Value == "")
			{
				Value = "0";
			}
			return Convert.ToUInt16(Value);
		case "int":
			if (Value == "")
			{
				Value = "0";
			}
			return global::RSGlobal.RSGlobal.UIntParseFast(Value);
		case "uint":
			if (Value == "")
			{
				Value = "0";
			}
			return (!Value.StartsWith("-")) ? Convert.ToUInt32(Value) : BitConverter.ToUInt32(BitConverter.GetBytes(global::RSGlobal.RSGlobal.UIntParseFast(Value)), 0);
		case "int64":
			if (Value == "")
			{
				Value = "0";
			}
			return Convert.ToInt64(Value);
		case "uint64":
			if (Value == "")
			{
				Value = "0";
			}
			return Convert.ToUInt64(Value);
		case "float":
		{
			float f = 0f;
			NumberConverter.TryParseUniversalFloat(Value, ref f);
			return f;
		}
		case "double":
			if (Value == "")
			{
				Value = "0";
			}
			return Convert.ToDouble(Value);
		default:
			switch (type[0])
			{
			case 'b':
			{
				string[] array3 = Value.Split('-');
				byte[] array4 = new byte[global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(5))];
				int num5 = 0;
				if (0 < (nint)array3.LongLength)
				{
					do
					{
						array4[num5] = Convert.ToByte(array3[num5], 16);
						num5++;
					}
					while (num5 < (nint)array3.LongLength);
				}
				return array4;
			}
			case 'w':
			{
				Encoding unicode = Encoding.Unicode;
				byte[] array2 = new byte[global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(8))];
				byte[] bytes2 = unicode.GetBytes(Value);
				int num3 = bytes2.Length;
				int num4 = array2.Length;
				if (num4 > num3)
				{
					Array.Copy(bytes2, array2, num3);
				}
				else
				{
					Array.Copy(bytes2, array2, num4);
				}
				return array2;
			}
			case 's':
			{
				Encoding encoding = Encoding.GetEncoding("GBK");
				byte[] array = new byte[global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(7))];
				byte[] bytes = encoding.GetBytes(Value);
				int num = bytes.Length;
				int num2 = array.Length;
				if (num2 > num)
				{
					Array.Copy(bytes, array, num);
				}
				else
				{
					Array.Copy(bytes, array, num2);
				}
				return array;
			}
			default:
				return null;
			}
		}
	}

	public HashSet<int> GetCachedIDs(int ListIndex)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<int> list = new List<int>();
		IsFreeID(ListIndex, 0, 0, list, bInAllLists: false);
		List<int>.Enumerator enumerator = list.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				int current = enumerator.Current;
				hashSet.UnionWith(Lists[current].IDs);
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
		return hashSet;
	}

	public List<int> GetAllSimilarLists(int l)
	{
		List<int> list = new List<int>();
		IsFreeID(l, 0, 0, list, bInAllLists: false);
		return list;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(int current_l, int current_e, int id, int ListIndex)
	{
		if (RAE.RSGlobal.ELEMENTS_DEBUG)
		{
			return true;
		}
		if (ListIndex < ListCount)
		{
			List<int> iDs = Lists[ListIndex].IDs;
			if (iDs != null && iDs.Count != 0)
			{
				int num = Lists[ListIndex].IDs.IndexOf(id);
				if (num > -1)
				{
					if (current_e == -1)
					{
						GC.KeepAlive(this);
						return false;
					}
					if (current_l == ListIndex)
					{
						if (current_e == num)
						{
							int num2 = num + 1;
							if (num2 >= Lists[ListIndex].IDs.Count || Lists[ListIndex].IDs.IndexOf(id, num2) <= -1)
							{
								goto IL_0105;
							}
						}
						GC.KeepAlive(this);
						return false;
					}
					return false;
				}
				goto IL_0105;
			}
		}
		GC.KeepAlive(this);
		return true;
		IL_0105:
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(int current_l, int current_e, int id, List<int> outResultLists, [MarshalAs(UnmanagedType.U1)] bool bInAllLists)
	{
		List<int> list = null;
		if (id < 0 && outResultLists == null)
		{
			return false;
		}
		int num = ((current_e > -1 || CommonStorage.AParams.UseSmartUniqueID) ? 1 : 0);
		if (!bInAllLists && current_l > -1 && (byte)num != 0)
		{
			list = null;
			ref ID_SPACE spaceId = ref Lists[current_l].SpaceId;
			if (Spaces.TryGetValue(spaceId, out list))
			{
				if (!IsFreeID(current_l, current_e, id, current_l))
				{
					return false;
				}
				int num2 = 0;
				if (0 < list.Count)
				{
					do
					{
						int num3 = list[num2];
						if (num3 == current_l || IsFreeID(current_l, current_e, id, num3))
						{
							num2++;
							continue;
						}
						return false;
					}
					while (num2 < list.Count);
				}
			}
			else
			{
				outResultLists?.Add(current_l);
				if (!IsFreeID(current_l, current_e, id, current_l))
				{
					return false;
				}
			}
		}
		else if (current_l == addons_l)
		{
			outResultLists?.Add(current_l);
			if (!IsFreeID(current_l, current_e, id, current_l))
			{
				return false;
			}
		}
		else
		{
			int num4 = 1;
			if (1 < (nint)Lists.LongLength)
			{
				do
				{
					if (num4 != ConversationListIndex)
					{
						outResultLists?.Add(num4);
						if (!IsFreeID(current_l, current_e, id, num4))
						{
							return false;
						}
					}
					num4++;
				}
				while (num4 < (nint)Lists.LongLength);
			}
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(int current_l, int current_e, int id)
	{
		return IsFreeID(current_l, current_e, id, null, bInAllLists: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFreeID(int current_l, int current_e)
	{
		int id = Lists[current_l].getid(current_e);
		GC.KeepAlive(this);
		return IsFreeID(current_l, current_e, id, null, bInAllLists: false);
	}

	public int GetFreeID(int l, ref int firstnewid)
	{
		if (RAE.RSGlobal.ELEMENTS_DEBUG)
		{
			return 0;
		}
		while (true)
		{
			byte b = ((!CommonStorage.AParams.UseSmartUniqueID) ? ((byte)1) : ((byte)0));
			if (IsFreeID(l, -1, firstnewid, null, b != 0))
			{
				break;
			}
			firstnewid++;
		}
		GC.KeepAlive(this);
		return firstnewid;
	}

	public static int GetFreeID(HashSet<int> CachedIDs, ref int firstnewid)
	{
		if (CachedIDs.Contains(firstnewid))
		{
			int item;
			do
			{
				firstnewid++;
				item = firstnewid;
			}
			while (CachedIDs.Contains(item));
		}
		return firstnewid;
	}

	public void SetUniqueID(int l, int e)
	{
		int e2 = GetItemsCount(l) - 1;
		int num = Lists[l].getid(e2);
		GC.KeepAlive(this);
		SetUniqueID(l, e, num + 1, bAutoSaveStage: true);
	}

	public int SetUniqueID(int l, int e, int firstnewid, [MarshalAs(UnmanagedType.U1)] bool bAutoSaveStage)
	{
		if (l > -1 && l < ListCount && e > -1 && e < GetItemsCount(l))
		{
			if (IsFreeID(l, e) && Params.DontChangeUniqueID)
			{
				return firstnewid;
			}
			SetItemID(l, e, GetFreeID(l, ref firstnewid), bAutoSaveStage);
			return firstnewid + 1;
		}
		return firstnewid;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ProtectElements()
	{
		bool flag = false;
		int num = get_LI("UNIONSCROLL_ESSENCE");
		if (GetItemsCount(num) == 0)
		{
			object[] array = CreateEmptyItem(num);
			array[4] = 10f;
			array[5] = 1;
			array[6] = 105;
			array[7] = 100;
			int e = AddItem(num, array);
			SetUniqueID(num, e, 60000, bAutoSaveStage: false);
			flag = true;
		}
		int num2 = get_LI("NPC_TRANSPORT_SERVICE");
		if (GetItemsCount(num2) == 0)
		{
			int e2 = AddItem(num2, CreateEmptyItem(num2));
			SetUniqueID(num2, e2, 60001, bAutoSaveStage: false);
			flag = true;
		}
		int num3 = get_LI("NPC_PROXY_SERVICE");
		if (GetItemsCount(num3) == 0)
		{
			int e3 = AddItem(num3, CreateEmptyItem(num3));
			SetUniqueID(num3, e3, 60002, bAutoSaveStage: false);
			flag = true;
		}
		int num4 = get_LI("FACE_TEXTURE_ESSENCE");
		string value = "Facedata";
		if (!GetValue(num4, 0, 2).StartsWith(value))
		{
			string newValue = "Facedata";
			string oldValue = "facedata";
			Lists[num4].SetValue(0, 2, GetValue(num4, 0, 2).Replace(oldValue, newValue));
			flag = true;
		}
		else if (!flag)
		{
			goto IL_0171;
		}
		FileChanged = true;
		goto IL_0171;
		IL_0171:
		return flag;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool UnProtectElements()
	{
		bool flag = false;
		if (GetItemsCount(25) > 0)
		{
			int num = 0;
			if (0 < GetItemsCount(25))
			{
				do
				{
					RemoveItem(25, num);
					num++;
				}
				while (num < GetItemsCount(25));
			}
			flag = true;
		}
		if (GetItemsCount(51) > 0)
		{
			int num2 = 0;
			if (0 < GetItemsCount(51))
			{
				do
				{
					RemoveItem(51, num2);
					num2++;
				}
				while (num2 < GetItemsCount(51));
			}
			flag = true;
		}
		if (GetItemsCount(52) > 0)
		{
			int num3 = 0;
			if (0 < GetItemsCount(52))
			{
				do
				{
					RemoveItem(52, num3);
					num3++;
				}
				while (num3 < GetItemsCount(52));
			}
			flag = true;
		}
		string value = "facedata";
		if (!GetValue(59, 0, 2).StartsWith(value))
		{
			Lists[59].SetValue(0, 2, GetValue(59, 0, 2).ToLowerInvariant());
			flag = true;
		}
		else if (!flag)
		{
			goto IL_0147;
		}
		FileChanged = true;
		goto IL_0147;
		IL_0147:
		return flag;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsElementsProtected()
	{
		if (Game != GAMES.PW)
		{
			return false;
		}
		if (GetItemsCount(get_LI("UNIONSCROLL_ESSENCE")) > 0 && GetItemsCount(get_LI("NPC_TRANSPORT_SERVICE")) > 0 && GetItemsCount(get_LI("NPC_PROXY_SERVICE")) > 0)
		{
			string value = "Facedata";
			if (GetValue(get_LI("FACE_TEXTURE_ESSENCE"), 0, 2).StartsWith(value))
			{
				GC.KeepAlive(this);
				return true;
			}
		}
		return false;
	}

	public object GetValueO(ITEMPOS ItemPos, string FieldUName)
	{
		int num = Lists[ItemPos.l].get_fields(FieldUName);
		if (num > -1)
		{
			GC.KeepAlive(this);
			return Lists[ItemPos.l].elementValues[ItemPos.e][num];
		}
		return null;
	}

	public object GetValueO(int l, int e, int f, [MarshalAs(UnmanagedType.U1)] bool bConvertString, [MarshalAs(UnmanagedType.U1)] bool bConvertShopPrice, [MarshalAs(UnmanagedType.U1)] bool bConvertHexColor, [MarshalAs(UnmanagedType.U1)] bool bConvertFloatAddon)
	{
		if (f >= 0 && f <= (nint)Lists[l].elementTypes.LongLength - 1)
		{
			object obj = null;
			if (bConvertFloatAddon && IsFloatAddon(l, e, f))
			{
				if (IsFloatAddon(0, e, f))
				{
					float num = BitConverter.ToSingle(BitConverter.GetBytes((int)Lists[0].elementValues[e][f]), 0);
					obj = num;
				}
				else
				{
					obj = (int)Lists[0].elementValues[e][f];
				}
			}
			else
			{
				FIELDTYPE fieldType = GetFieldType(l, e, f);
				if (bConvertShopPrice && fieldType == FIELDTYPE.MaskId)
				{
					int valueIFast = Lists[l].GetValueIFast(e, f);
					GC.KeepAlive(this);
					obj = CStorage.GetGamePricePW(valueIFast);
				}
				else if (bConvertHexColor && fieldType == (FIELDTYPE)90)
				{
					obj = RAE.RSGlobal.Color2HTML(global::RSGlobal.RSGlobal.Bgab2Argb((byte[])Lists[l].elementValues[e][f])).ToUpper();
				}
				else if (bConvertString && IsStringOrByteType(l, f))
				{
					obj = Lists[l].GetValue(e, f);
				}
			}
			if (obj == null)
			{
				obj = Lists[l].elementValues[e][f];
			}
			return obj;
		}
		GC.KeepAlive(this);
		return null;
	}

	public object GetValueO(int l, int e, int f)
	{
		return GetValueO(l, e, f, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
	}

	public object GetValueO(FIELDPOS fp)
	{
		int f = fp.f;
		if (f >= 0)
		{
			eList eList2 = Lists[fp.l];
			if (f <= (nint)eList2.elementTypes.LongLength - 1)
			{
				return eList2.elementValues[fp.e][f];
			}
		}
		GC.KeepAlive(this);
		return null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsStringOrByteType(int l, int f)
	{
		FIELD_DATA_TYPE_ENUM data_type = Lists[l].FieldDataTypes[f].data_type;
		int num = ((data_type == FIELD_DATA_TYPE_ENUM.WString || data_type == FIELD_DATA_TYPE_ENUM.String || data_type == FIELD_DATA_TYPE_ENUM.Bool) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsStringType(int l, int f)
	{
		FIELD_DATA_TYPE_ENUM data_type = Lists[l].FieldDataTypes[f].data_type;
		int num = ((data_type == FIELD_DATA_TYPE_ENUM.WString || data_type == FIELD_DATA_TYPE_ENUM.String) ? 1 : 0);
		return (byte)num != 0;
	}

	public string GenerateCreaterOctets(string creator)
	{
		string text = null;
		if (creator != null && !(creator == ""))
		{
			text += (creator.Length << 1).ToString("X2");
			char[] array = creator.ToCharArray();
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					string newValue = "";
					string oldValue = "-";
					text += BitConverter.ToString(BitConverter.GetBytes(array[num])).Replace(oldValue, newValue);
					num++;
				}
				while (num < (nint)array.LongLength);
			}
			GC.KeepAlive(this);
			return text;
		}
		GC.KeepAlive(this);
		return "00";
	}

	public unsafe string GenerateEquipmentOctetsPW(ITEMPOS ItemPos, string creator, ITEMDATA* ItemData)
	{
		string text = "";
		string text2 = text;
		if (Game != GAMES.PW)
		{
			return text;
		}
		ItemType listType = Lists[ItemPos.l].ListType;
		int num = ((listType == ItemType.PW_ARMOR_ESSENCE || listType == ItemType.PW_NEW_ARMOR_ESSENCE) ? 1 : 0);
		bool flag = (byte)num != 0;
		bool flag2 = false;
		if (License.Special.TrialFunctionsMask == 1 && !License.Special.PW.PreviewRefine)
		{
			License.Special.PW.PreviewRefine = true;
			flag2 = true;
		}
		bDontWriteOctets = true;
		((int*)ItemData)[2] = GetValueI(ItemPos, "id_major_type");
		((int*)ItemData)[3] = GetValueI(ItemPos, "id_sub_type");
		((int*)ItemData)[4] = GetValueI(ItemPos, "level");
		ADDONINFO[] array = (((((int*)ItemData)[250] = GetValueI(ItemPos, "fixed_props")) <= 0) ? GetRandomAddons(ItemPos.l, ItemPos.e) : GetCraftAddons(ItemPos.l, ItemPos.e));
		float valueF = GetValueF(ItemPos, "probability_addon_num0");
		float valueF2 = GetValueF(ItemPos, "probability_addon_num1");
		float valueF3 = GetValueF(ItemPos, "probability_addon_num2");
		float valueF4 = GetValueF(ItemPos, "probability_addon_num3");
		float valueByFieldNameF = GetValueByFieldNameF(ItemPos, "probability_addon_num4", 0f);
		float num2 = 0f;
		if (Version >= 120 && ItemPos.l == get_LI("WEAPON_ESSENCE"))
		{
			num2 = GetValueByFieldNameF(ItemPos, "probability_addon_num5", 0f);
		}
		int num3 = -1;
		if ((double)valueF2 + (double)valueF + (double)valueF3 + (double)valueF4 + (double)valueByFieldNameF + (double)num2 < 9.999999974752427E-07)
		{
			num3 = 0;
		}
		else
		{
			while (true)
			{
				num3 = ((!TestProbability(valueF)) ? num3 : 0);
				num3 = (TestProbability(valueF2) ? 1 : num3);
				num3 = (TestProbability(valueF3) ? 2 : num3);
				num3 = (TestProbability(valueF4) ? 3 : num3);
				num3 = (TestProbability(valueByFieldNameF) ? 4 : num3);
				if (!TestProbability(num2))
				{
					if (num3 == -1)
					{
						continue;
					}
					if (num3 == 0)
					{
						break;
					}
				}
				else
				{
					num3 = 5;
				}
				num = array.Length;
				if (num != 0)
				{
					num3 = ((((int*)ItemData)[250] > 0) ? num : num3);
				}
				break;
			}
		}
		num = array.Length;
		num3 = (((int*)ItemData)[48] = ((num < num3) ? num : num3));
		bool flag3 = false;
		ADDONINFO[] uniqueAddons = GetUniqueAddons(ItemPos.l, ItemPos.e);
		int num4;
		int id;
		if (ItemPos.l == get_LI("WEAPON_ESSENCE"))
		{
			float valueF5 = GetValueF(ItemPos, "probability_unique");
			num = ((TestProbability(valueF5) && uniqueAddons.Length != 0) ? 1 : 0);
			byte b = (byte)num;
			flag3 = b != 0;
			if (b != 0)
			{
				if (((int*)ItemData)[250] > 0)
				{
					((int*)ItemData)[48]++;
				}
				else
				{
					num3--;
				}
			}
			id = ((int*)ItemData)[3];
			num4 = get_LI("WEAPON_SUB_TYPE");
			ITEMPOS iTEMPOS = null;
			id = FindItemIndexByID(num4, id);
			if (id > -1)
			{
				iTEMPOS = new ITEMPOS(num4, id);
			}
			if (iTEMPOS != null)
			{
				num4 = iTEMPOS.e;
				float valueF6 = Lists[iTEMPOS.l].GetValueF(num4, 9);
				GC.KeepAlive(this);
				((float*)ItemData)[10] = valueF6;
				num4 = iTEMPOS.e;
				float valueF7 = Lists[iTEMPOS.l].GetValueF(num4, 10);
				GC.KeepAlive(this);
				((float*)ItemData)[13] = valueF7;
			}
		}
		List<int> list = new List<int>();
		num4 = 0;
		id = 0;
		int num5;
		if (array.Length != 0)
		{
			num5 = num3;
			while (num4 < num3)
			{
				num = ((((int*)ItemData)[250] == 0 || !list.Contains(id)) ? 1 : 0);
				if ((byte)num != 0)
				{
					num = ((((int*)ItemData)[250] > 0 && ((nint)num3 == (nint)array.LongLength || num5 == 1)) ? 1 : 0);
					num = (((byte)num != 0 || TestProbability(array[id].probability)) ? 1 : 0);
					if ((byte)num != 0)
					{
						AddAddon(array[id], ItemData, num4);
						num4++;
						num5--;
						list.Add(id);
					}
				}
				id++;
				num = array.Length;
				id = ((id <= num - 1) ? id : 0);
				if (num == 0)
				{
					break;
				}
			}
		}
		ADDONINFO addon = null;
		if (flag3)
		{
			num5 = 0;
			if (uniqueAddons.Length != 0)
			{
				do
				{
					if (!TestProbability(uniqueAddons[num5].probability))
					{
						num5++;
						num = uniqueAddons.Length;
						num5 = ((num5 <= num - 1) ? num5 : 0);
						continue;
					}
					addon = uniqueAddons[num5];
					AddAddon(addon, ItemData, num4);
					break;
				}
				while (num != 0);
			}
		}
		bDontWriteOctets = false;
		((int*)ItemData)[42] = GetValueI(ItemPos, "require_level");
		((int*)ItemData)[41] = GetValueI(ItemPos, "character_combo_id");
		((int*)ItemData)[43] = GetValueI(ItemPos, "require_strength");
		((int*)ItemData)[46] = GetValueI(ItemPos, "require_tili");
		((int*)ItemData)[44] = GetValueI(ItemPos, "require_agility");
		((int*)ItemData)[45] = GetValueI(ItemPos, "require_energy");
		((int*)ItemData)[47] = 0;
		if (Version >= 60)
		{
			((int*)ItemData)[47] = GetValueI(ItemPos, "require_reputation");
		}
		if (!bDontWriteOctets)
		{
			num5 = ((int*)ItemData)[42];
			string text3 = Get4bytes(num5).Substring(0, 4);
			GC.KeepAlive(this);
			text2 += text3;
		}
		if (!bDontWriteOctets)
		{
			num5 = ((int*)ItemData)[41];
			string text4 = Get4bytes(num5).Substring(0, 4);
			GC.KeepAlive(this);
			text2 += text4;
		}
		if (!bDontWriteOctets)
		{
			num5 = ((int*)ItemData)[43];
			string text5 = Get4bytes(num5).Substring(0, 4);
			GC.KeepAlive(this);
			text2 += text5;
		}
		if (!bDontWriteOctets)
		{
			num5 = ((int*)ItemData)[46];
			string text6 = Get4bytes(num5).Substring(0, 4);
			GC.KeepAlive(this);
			text2 += text6;
		}
		if (!bDontWriteOctets)
		{
			num5 = ((int*)ItemData)[44];
			string text7 = Get4bytes(num5).Substring(0, 4);
			GC.KeepAlive(this);
			text2 += text7;
		}
		if (!bDontWriteOctets)
		{
			num5 = ((int*)ItemData)[45];
			string text8 = Get4bytes(num5).Substring(0, 4);
			GC.KeepAlive(this);
			text2 += text8;
		}
		num5 = GetValueI(ItemPos, "durability_min");
		int valueI = GetValueI(ItemPos, "durability_max");
		if (num5 > valueI)
		{
			num5 = valueI - 1;
		}
		num5 = RND.GenerateRnd(num5, valueI);
		if (!bDontWriteOctets)
		{
			text2 += Get4bytes(num5 * 100);
		}
		if (!bDontWriteOctets)
		{
			text2 += Get4bytes(valueI * 100);
		}
		((int*)ItemData)[38] = num5;
		((int*)ItemData)[39] = valueI;
		text2 = ((listType != ItemType.PW_WEAPON_ESSENCE) ? (text2 + "2400") : (text2 + "2c00"));
		text2 += "01";
		if (!bDontWriteOctets)
		{
			text2 += GenerateCreaterOctets(creator);
		}
		((int*)ItemData)[19] = 0;
		((int*)ItemData)[20] = 0;
		((int*)ItemData)[21] = 0;
		((int*)ItemData)[22] = 0;
		((int*)ItemData)[23] = 0;
		num5 = GetValueI(ItemPos, "levelup_addon");
		int num6;
		if (num5 > 0)
		{
			ParamsClass paramsClass = Params;
			if (paramsClass.PreviewRefine && paramsClass.PreviewRefineLevel > 0 && License.Special.PW.PreviewRefine)
			{
				num6 = 1;
				goto IL_090a;
			}
		}
		num6 = 0;
		goto IL_090a;
		IL_090a:
		bool flag4 = (byte)num6 != 0;
		if (listType == ItemType.PW_WEAPON_ESSENCE)
		{
			((sbyte*)ItemData)[996] = 0;
			int val = GetValueI(ItemPos, "short_range_mode") switch
			{
				2 => 2, 
				1 => 0, 
				_ => 1, 
			};
			string text9;
			if (!bDontWriteOctets)
			{
				text9 = Get4bytes(val).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text9;
			}
			if (!bDontWriteOctets)
			{
				text9 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text9;
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[2]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[4]);
			}
			num6 = (((int*)ItemData)[40] = GetValueI(ItemPos, "require_projectile"));
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(num6);
			}
			((int*)ItemData)[14] = GetValueI(ItemPos, "damage_low");
			text9 = "_max";
			string text10 = "damage_high";
			string text11 = "_min";
			string text12 = "damage_high";
			((int*)ItemData)[15] = GetMinMaxRange(ItemPos, text12 + text11, text10 + text9);
			((int*)ItemData)[16] = GetValueI(ItemPos, "magic_damage_low");
			text12 = "_max";
			text11 = "magic_damage_high";
			text10 = "_min";
			text9 = "magic_damage_high";
			num6 = (((int*)ItemData)[17] = GetMinMaxRange(ItemPos, text9 + text10, text11 + text12));
			((int*)ItemData)[28] = ((int*)ItemData)[14];
			((int*)ItemData)[29] = ((int*)ItemData)[15];
			((int*)ItemData)[30] = ((int*)ItemData)[16];
			((int*)ItemData)[31] = num6;
			ParamsClass paramsClass2 = Params;
			int previewRefineLevel;
			if (paramsClass2.PreviewRefine && License.Special.PW.PreviewRefine)
			{
				int num7 = num5;
				previewRefineLevel = paramsClass2.PreviewRefineLevel;
				Addons.RefineWeapon(num7.ToString(), previewRefineLevel, (int*)ItemData + 14, (int*)ItemData + 15, (int*)ItemData + 16, (int*)ItemData + 17);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[28]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[29]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[30]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[31]);
			}
			previewRefineLevel = (int)((double)((float*)ItemData)[10] * 20.0);
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(previewRefineLevel);
			}
			float val2 = (((float*)ItemData)[12] = GetValueF(ItemPos, "attack_range"));
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(val2);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((float*)ItemData)[13]);
			}
		}
		else
		{
			((int*)ItemData)[9] = 0;
			((int*)ItemData)[8] = 0;
			((int*)ItemData)[5] = 0;
			((int*)ItemData)[6] = 0;
			string text13;
			string text14;
			string text15;
			string text16;
			if (flag)
			{
				text13 = "_high";
				text14 = "defence";
				text15 = "_low";
				text16 = "defence";
				((int*)ItemData)[18] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
				text13 = "_high";
				text14 = "armor_enhance";
				text15 = "_low";
				text16 = "armor_enhance";
				((int*)ItemData)[7] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
				text13 = "_high";
				text14 = "mp_enhance";
				text15 = "_low";
				text16 = "mp_enhance";
				((int*)ItemData)[6] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
				text13 = "_high";
				text14 = "hp_enhance";
				text15 = "_low";
				text16 = "hp_enhance";
				((int*)ItemData)[24] = (((int*)ItemData)[5] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13));
				((int*)ItemData)[32] = ((int*)ItemData)[18];
				((int*)ItemData)[25] = ((int*)ItemData)[7];
				ParamsClass paramsClass3 = Params;
				if (paramsClass3.PreviewRefine && License.Special.PW.PreviewRefine)
				{
					int num8 = num5;
					int previewRefineLevel2 = paramsClass3.PreviewRefineLevel;
					Addons.RefineArmor(num8.ToString(), previewRefineLevel2, (int*)ItemData + 5);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[32]);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[25]);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[6]);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[24]);
				}
			}
			else if (Lists[ItemPos.l].ListType == ItemType.PW_DECORATION_ESSENCE)
			{
				text13 = "_high";
				text14 = "damage";
				text15 = "_low";
				text16 = "damage";
				((int*)ItemData)[9] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
				text13 = "_high";
				text14 = "magic_damage";
				text15 = "_low";
				text16 = "magic_damage";
				((int*)ItemData)[8] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
				text13 = "_high";
				text14 = "defence";
				text15 = "_low";
				text16 = "defence";
				((int*)ItemData)[18] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
				text13 = "_high";
				text14 = "armor_enhance";
				text15 = "_low";
				text16 = "armor_enhance";
				int num9 = (((int*)ItemData)[7] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13));
				((int*)ItemData)[27] = ((int*)ItemData)[9];
				((int*)ItemData)[26] = ((int*)ItemData)[8];
				((int*)ItemData)[32] = ((int*)ItemData)[18];
				((int*)ItemData)[25] = num9;
				ParamsClass paramsClass4 = Params;
				if (paramsClass4.PreviewRefine && License.Special.PW.PreviewRefine)
				{
					int num10 = num5;
					int previewRefineLevel3 = paramsClass4.PreviewRefineLevel;
					Addons.RefineOrnament(num10.ToString(), previewRefineLevel3, ItemData);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[27]);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[26]);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[32]);
				}
				if (!bDontWriteOctets)
				{
					text2 += Get4bytes(((int*)ItemData)[25]);
				}
			}
			text13 = "_high";
			text14 = "magic_defences_1";
			text15 = "_low";
			text16 = "magic_defences_1";
			((int*)ItemData)[33] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
			text13 = "_high";
			text14 = "magic_defences_2";
			text15 = "_low";
			text16 = "magic_defences_2";
			((int*)ItemData)[34] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
			text13 = "_high";
			text14 = "magic_defences_3";
			text15 = "_low";
			text16 = "magic_defences_3";
			((int*)ItemData)[35] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
			text13 = "_high";
			text14 = "magic_defences_4";
			text15 = "_low";
			text16 = "magic_defences_4";
			((int*)ItemData)[36] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13);
			text13 = "_high";
			text14 = "magic_defences_5";
			text15 = "_low";
			text16 = "magic_defences_5";
			int num11 = (((int*)ItemData)[37] = GetMinMaxRange(ItemPos, text16 + text15, text14 + text13));
			int num12 = ((int*)ItemData)[33];
			((int*)ItemData)[19] += num12;
			((int*)ItemData)[20] += ((int*)ItemData)[34];
			((int*)ItemData)[21] += ((int*)ItemData)[35];
			((int*)ItemData)[22] += ((int*)ItemData)[36];
			((int*)ItemData)[23] += num11;
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(num12);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[34]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[35]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[36]);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(((int*)ItemData)[37]);
			}
		}
		ItemType listType2 = Lists[ItemPos.l].ListType;
		if (listType2 != ItemType.PW_WEAPON_ESSENCE && listType2 != ItemType.PW_ARMOR_ESSENCE && listType2 != ItemType.PW_NEW_ARMOR_ESSENCE)
		{
			text2 += "0000";
			text2 += "0000";
			((int*)ItemData)[1] = 0;
		}
		else
		{
			float valueF8 = GetValueF(ItemPos, "make_probability_socket0");
			float valueF9 = GetValueF(ItemPos, "make_probability_socket1");
			float valueF10 = GetValueF(ItemPos, "make_probability_socket2");
			float num13;
			float num14;
			if (flag)
			{
				num13 = GetValueF(ItemPos, "make_probability_socket3");
				num14 = GetValueF(ItemPos, "make_probability_socket4");
			}
			else
			{
				num13 = 0f;
				num14 = 0f;
			}
			short num15 = -1;
			if ((double)valueF9 + (double)valueF8 + (double)valueF10 + (double)num13 + (double)num14 < 9.999999974752427E-07)
			{
				num15 = 0;
			}
			else
			{
				do
				{
					num15 = (short)((!TestProbability(valueF8)) ? num15 : 0);
					num15 = (short)(TestProbability(valueF9) ? 1 : num15);
					num15 = (short)(TestProbability(valueF10) ? 2 : num15);
					num15 = (short)(TestProbability(num13) ? 3 : num15);
					if (TestProbability(num14))
					{
						num15 = 4;
						break;
					}
				}
				while (num15 == -1);
			}
			int num16 = num15;
			((int*)ItemData)[1] = num16;
			if (!bDontWriteOctets)
			{
				num16 = num15;
				string text17 = Get4bytes(num16).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text17;
			}
			text2 += "0000";
			num16 = num15;
			if (1 <= num16)
			{
				uint num17 = (uint)num16;
				do
				{
					text2 += "00000000";
					num17--;
				}
				while (num17 != 0);
			}
		}
		ADDONINFO aDDONINFO = null;
		if (flag4 && num5 > 0)
		{
			aDDONINFO = GetAddonInfo(num5);
		}
		int num18;
		if (!bDontWriteOctets)
		{
			num18 = ((aDDONINFO != null) ? 1 : 0);
			text2 += Get4bytes(num18 + ((int*)ItemData)[48]);
		}
		num18 = 0;
		if (0 < list.Count)
		{
			do
			{
				text2 += AddAddon(array[list[num18]], ItemData, num18);
				num18++;
			}
			while (num18 < list.Count);
		}
		if (flag3)
		{
			text2 += AddAddon(addon, ItemData, num4);
		}
		if (aDDONINFO != null)
		{
			text2 += ADDON.GetAddonHeadOctet(num5, 2);
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(aDDONINFO.param1);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(Params.PreviewRefineLevel);
			}
		}
		if (ItemPos.l == get_LI("WEAPON_ESSENCE"))
		{
			float num19 = ((float*)ItemData)[10];
			if (num19 > 0f)
			{
				((float*)ItemData)[11] = (float)(1.0 / (double)num19);
			}
		}
		if (flag2)
		{
			License.Special.PW.PreviewRefine = false;
		}
		((int*)ItemData)[248] = num5;
		string result = text2.ToLowerInvariant();
		GC.KeepAlive(this);
		return result;
	}

	public unsafe string AddAddon(ADDONINFO addon, ITEMDATA* ItemData, int index)
	{
		string text = null;
		int id = addon.id;
		ITEMDATA* ptr = (ITEMDATA*)((byte*)ItemData + index * 24);
		((int*)ptr)[50] = id;
		ITEMDATA* ptr2 = (ITEMDATA*)((byte*)ItemData + (index + 9) * 24);
		*(sbyte*)ptr2 = 0;
		int num;
		if (Addons.Abilities != null)
		{
			int id2 = addon.id;
			string value = id2.ToString();
			string[] iDs = Addons.Abilities.IDs;
			if (iDs != null && iDs.Length != 0 && Array.IndexOf(iDs, value) > -1)
			{
				num = 1;
				goto IL_0089;
			}
		}
		num = 0;
		goto IL_0089;
		IL_0089:
		byte b = (((byte*)ptr)[217] = (byte)num);
		int num2 = addon.num_params;
		if (b == 0 && num2 > 1)
		{
			num2--;
		}
		text += ADDON.GetAddonHeadOctet(id, num2);
		if (((bool*)ptr)[217])
		{
			if (!bDontWriteOctets)
			{
				text += Get4bytes(addon.param1);
			}
			if (addon.num_params >= 2 && !bDontWriteOctets)
			{
				text += Get4bytes(addon.param2);
			}
			if (addon.num_params == 3 && !bDontWriteOctets)
			{
				text += Get4bytes(addon.param3);
			}
			((double*)ptr)[26] = addon.param1;
			goto IL_03a5;
		}
		double num3 = 0.0;
		int val = 0;
		int val2;
		if (addon.num_params > 0)
		{
			if (IsFloatAddon(addon.pos.e))
			{
				*(sbyte*)ptr2 = 1;
				if (addon.num_params == 1)
				{
					float num4 = BitConverter.ToSingle(BitConverter.GetBytes(addon.param1), 0);
					num3 = num4;
				}
				else
				{
					float num5 = BitConverter.ToSingle(BitConverter.GetBytes(addon.param1), 0);
					float num6 = BitConverter.ToSingle(BitConverter.GetBytes(addon.param2), 0);
					num3 = RND.GenerateRnd((double)num5, (double)num6);
				}
				string value2 = TextStorage.TEXTS._GetText(296, 0, null);
				if (Addons.GetAddonNameByID(addon.id).StartsWith(value2))
				{
					val2 = Convert.ToInt32(num3 * 20.0);
					if (bDontWriteOctets)
					{
						((float*)ItemData)[10] = (float)((double)((float*)ItemData)[10] - (double)(float)num3);
					}
					((sbyte*)ItemData)[996] = 1;
				}
				else
				{
					string value3 = TextStorage.TEXTS._GetText(296, 1, null);
					if (Addons.GetAddonNameByID(addon.id).StartsWith(value3))
					{
						string text2 = TextStorage.TEXTS._GetText(296, 1, null);
						string text3 = "+%";
						int id3 = addon.id;
						if (!Addons.GetAddonNameByID(id3).StartsWith(text2 + text3))
						{
							val2 = addon.param1;
							goto IL_03b2;
						}
					}
					val2 = Convert.ToInt32(num3 * 100.0);
				}
			}
			else
			{
				switch (addon.num_params)
				{
				case 1:
					num3 = addon.param1;
					break;
				case 2:
					num3 = RND.GenerateRnd(addon.param1, addon.param2);
					break;
				default:
					num3 = addon.param1;
					val = RND.GenerateRnd(addon.param2, addon.param3);
					break;
				}
				val2 = (int)num3;
			}
			goto IL_03b2;
		}
		goto IL_0392;
		IL_0392:
		((double*)ptr)[26] = Math.Round(num3, 2);
		goto IL_03a5;
		IL_03a5:
		GC.KeepAlive(this);
		return text;
		IL_03b2:
		if (!bDontWriteOctets)
		{
			text += Get4bytes(val2);
		}
		if (addon.num_params == 3 && !bDontWriteOctets)
		{
			text += Get4bytes(val);
		}
		goto IL_0392;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TestProbability(float probability)
	{
		if (probability < 1E-07f)
		{
			return false;
		}
		if (probability >= 1f)
		{
			return true;
		}
		if (RND.Randomer.NextDouble() <= (double)probability)
		{
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	public ADDONINFO GetAddonInfo(int id)
	{
		if (id == 0)
		{
			return null;
		}
		int num = addons_l;
		ITEMPOS iTEMPOS = null;
		int num2 = FindItemIndexByID(num, id);
		if (num2 > -1)
		{
			iTEMPOS = new ITEMPOS(num, num2);
		}
		if (iTEMPOS == null)
		{
			return null;
		}
		ADDONINFO aDDONINFO = new ADDONINFO();
		aDDONINFO.pos = iTEMPOS;
		aDDONINFO.id = id;
		aDDONINFO.num_params = (int)Lists[iTEMPOS.l].elementValues[iTEMPOS.e][2];
		aDDONINFO.param1 = (int)Lists[iTEMPOS.l].elementValues[iTEMPOS.e][3];
		aDDONINFO.param2 = (int)Lists[iTEMPOS.l].elementValues[iTEMPOS.e][4];
		aDDONINFO.param3 = (int)Lists[iTEMPOS.l].elementValues[iTEMPOS.e][5];
		return aDDONINFO;
	}

	public ADDONINFO[] GetCraftAddons(int l, int e)
	{
		List<ADDONINFO> list = new List<ADDONINFO>();
		string name = "addons_1_id_addon";
		string name2 = "addons_32_id_addon";
		int num = Lists[l].get_fields(name);
		int num2 = Lists[l].get_fields(name2);
		int num3 = num;
		if (num < num2)
		{
			do
			{
				int valueIFast = Lists[l].GetValueIFast(e, num3);
				GC.KeepAlive(this);
				float valueF = Lists[l].GetValueF(e, num3 + 1);
				GC.KeepAlive(this);
				if (LastAddons == null || !LastAddons.ContainsKey(Version) || valueIFast <= LastAddons[Version])
				{
					ADDONINFO addonInfo = GetAddonInfo(valueIFast);
					if (addonInfo != null)
					{
						addonInfo.probability = valueF;
						list.Add(addonInfo);
					}
				}
				num3 += 2;
			}
			while (num3 < num2);
		}
		ADDONINFO[] result = list.ToArray();
		GC.KeepAlive(this);
		return result;
	}

	public ADDONINFO[] GetRandomAddons(int l, int e)
	{
		List<ADDONINFO> list = new List<ADDONINFO>();
		string name = null;
		string name2 = null;
		switch (Lists[l].uListName)
		{
		case "WEAPON_ESSENCE":
			name = "rands_1_id_rand";
			name2 = "rands_32_probability_rand";
			break;
		case "ARMOR_ESSENCE":
			name = "rands_1_id_rand";
			name2 = "rands_32_probability_rand";
			break;
		case "DECORATION_ESSENCE":
			name = "rands_1_id_rand";
			name2 = "rands_32_probability_rand";
			break;
		}
		int num = Lists[l].get_fields(name);
		int num2 = Lists[l].get_fields(name2);
		int num3 = num;
		if (num < num2)
		{
			do
			{
				int valueIFast = Lists[l].GetValueIFast(e, num3);
				GC.KeepAlive(this);
				float valueF = Lists[l].GetValueF(e, num3 + 1);
				GC.KeepAlive(this);
				if ((LastAddons == null || !LastAddons.ContainsKey(Version) || valueIFast <= LastAddons[Version]) && !(valueF < 1E-06f))
				{
					ADDONINFO addonInfo = GetAddonInfo(valueIFast);
					if (addonInfo != null)
					{
						addonInfo.probability = valueF;
						list.Add(addonInfo);
					}
				}
				num3 += 2;
			}
			while (num3 < num2);
		}
		ADDONINFO[] result = list.ToArray();
		GC.KeepAlive(this);
		return result;
	}

	public ADDONINFO[] GetUniqueAddons(int l, int e)
	{
		List<ADDONINFO> list = new List<ADDONINFO>(0);
		if (l == get_LI("WEAPON_ESSENCE"))
		{
			string name = "uniques_1_id_unique";
			int num = Lists[l].get_fields(name);
			string name2 = "uniques_16_id_unique";
			eList eList2 = Lists[l];
			if (num < eList2.get_fields(name2))
			{
				string name3;
				eList eList3;
				do
				{
					int valueIFast = Lists[l].GetValueIFast(e, num);
					GC.KeepAlive(this);
					float valueF = Lists[l].GetValueF(e, num + 1);
					GC.KeepAlive(this);
					if (!(valueF < 1E-06f) && (LastAddons == null || !LastAddons.ContainsKey(Version) || valueIFast <= LastAddons[Version]))
					{
						ADDONINFO addonInfo = GetAddonInfo(valueIFast);
						if (addonInfo != null)
						{
							addonInfo.probability = valueF;
							list.Add(addonInfo);
						}
					}
					num += 2;
					name3 = "uniques_16_id_unique";
					eList3 = Lists[l];
				}
				while (num < eList3.get_fields(name3));
			}
		}
		ADDONINFO[] result = list.ToArray();
		GC.KeepAlive(this);
		return result;
	}

	public string Get2bytes(int l, int e, int f)
	{
		string result = Get4bytes(l, e, f).Substring(0, 4);
		GC.KeepAlive(this);
		return result;
	}

	public string Get2bytes(int val)
	{
		string result = Get4bytes(val).Substring(0, 4);
		GC.KeepAlive(this);
		return result;
	}

	public string Get4bytes(float val)
	{
		string newValue = "";
		string oldValue = "-";
		string result = BitConverter.ToString(BitConverter.GetBytes(val)).Replace(oldValue, newValue);
		GC.KeepAlive(this);
		return result;
	}

	public string Get4bytes(int val)
	{
		string newValue = "";
		string oldValue = "-";
		string result = BitConverter.ToString(BitConverter.GetBytes(val)).Replace(oldValue, newValue);
		GC.KeepAlive(this);
		return result;
	}

	public string Get4bytes(int l, int e, int f)
	{
		eList eList2 = Lists[l];
		byte[] valueBytes = eList.GetValueBytes(eList2.elementValues[e][f], eList2.FieldDataTypes[f].data_type);
		if ((nint)valueBytes.LongLength != 4)
		{
			throw new ApplicationException("result is not 4 bytes!");
		}
		string newValue = "";
		string oldValue = "-";
		string result = BitConverter.ToString(valueBytes).Replace(oldValue, newValue);
		GC.KeepAlive(this);
		return result;
	}

	public int GetMinMaxRange(ITEMPOS ItemPos, string field_min, string field_max)
	{
		int num = Lists[ItemPos.l].get_fields(field_min);
		int e = ItemPos.e;
		int l = ItemPos.l;
		int num2 = (int)GetValueO(l, e, num, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
		int e2 = ItemPos.e;
		int l2 = ItemPos.l;
		int num3 = (int)GetValueO(l2, e2, num + 1, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
		num2 = ((num2 > num3) ? num3 : num2);
		int result = RND.GenerateRnd(num2, num3);
		GC.KeepAlive(this);
		return result;
	}

	public float GetMinMaxRangeF(ITEMPOS ItemPos, string fn_min, string fn_max)
	{
		int num = Lists[ItemPos.l].get_fields(fn_min);
		int e = ItemPos.e;
		int l = ItemPos.l;
		float num2 = (float)GetValueO(l, e, num, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
		int e2 = ItemPos.e;
		int l2 = ItemPos.l;
		float num3 = (float)GetValueO(l2, e2, num + 1, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
		if ((double)num2 > (double)num3)
		{
			num2 = num3;
		}
		float result = RND.GenerateRnd(num2, num3);
		GC.KeepAlive(this);
		return result;
	}

	public unsafe string GenerateOctets(ITEMPOS ItemPos, string creator, ITEMDATA* ItemData)
	{
		int[] array = null;
		float[] array2 = null;
		string text = "";
		string text2 = text;
		if (Game != GAMES.PW)
		{
			return text;
		}
		int l = ItemPos.l;
		int num = l;
		eList eList2 = Lists[l];
		switch (eList2.ListType)
		{
		case ItemType.PW_MEDICINE_ESSENCE:
		{
			int e36;
			switch (GetValueI(ItemPos, "id_major_type"))
			{
			case 1810:
				if (!bDontWriteOctets)
				{
					e36 = ItemPos.e;
					int l48 = ItemPos.l;
					text2 += Get4bytes(l48, e36, Lists[ItemPos.l].get_fields("mp_add_total"));
				}
				if (!bDontWriteOctets)
				{
					e36 = ItemPos.e;
					int l49 = ItemPos.l;
					text2 += Get4bytes(l49, e36, Lists[ItemPos.l].get_fields("hp_add_total"));
				}
				break;
			case 1802:
				if (!bDontWriteOctets)
				{
					e36 = ItemPos.e;
					int l46 = ItemPos.l;
					text2 += Get4bytes(l46, e36, Lists[ItemPos.l].get_fields("mp_add_total"));
				}
				if (!bDontWriteOctets)
				{
					e36 = ItemPos.e;
					int l47 = ItemPos.l;
					text2 += Get4bytes(l47, e36, Lists[ItemPos.l].get_fields("mp_add_time"));
				}
				break;
			case 1794:
				if (!bDontWriteOctets)
				{
					e36 = ItemPos.e;
					int l44 = ItemPos.l;
					text2 += Get4bytes(l44, e36, Lists[ItemPos.l].get_fields("hp_add_total"));
				}
				if (!bDontWriteOctets)
				{
					e36 = ItemPos.e;
					int l45 = ItemPos.l;
					text2 += Get4bytes(l45, e36, Lists[ItemPos.l].get_fields("hp_add_time"));
				}
				break;
			}
			e36 = GetValueI(ItemPos, "cool_time");
			if (e36 < 1000)
			{
				e36 *= 100;
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(e36);
			}
			if (!bDontWriteOctets)
			{
				e36 = ItemPos.e;
				int l50 = ItemPos.l;
				text2 += Get4bytes(l50, e36, Lists[ItemPos.l].get_fields("require_level"));
			}
			break;
		}
		case ItemType.PW_DAMAGERUNE_ESSENCE:
			if (!bDontWriteOctets)
			{
				int f = eList2.get_fields("damage_type");
				int e11 = ItemPos.e;
				int l19 = ItemPos.l;
				string text8 = Get4bytes(l19, e11, f).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text8;
			}
			if (!bDontWriteOctets)
			{
				int f2 = Lists[ItemPos.l].get_fields("require_weapon_level_min");
				int e12 = ItemPos.e;
				int l20 = ItemPos.l;
				string text9 = Get4bytes(l20, e12, f2).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text9;
			}
			if (!bDontWriteOctets)
			{
				int f3 = Lists[ItemPos.l].get_fields("require_weapon_level_max");
				int e13 = ItemPos.e;
				int l21 = ItemPos.l;
				string text10 = Get4bytes(l21, e13, f3).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text10;
			}
			if (!bDontWriteOctets)
			{
				int f4 = Lists[ItemPos.l].get_fields("damage_increased");
				int e14 = ItemPos.e;
				int l22 = ItemPos.l;
				string text11 = Get4bytes(l22, e14, f4).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text11;
			}
			break;
		case ItemType.PW_ARMORRUNE_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e32 = ItemPos.e;
				int l40 = ItemPos.l;
				text2 += Get4bytes(l40, e32, eList2.get_fields("damage_type"));
			}
			if (!bDontWriteOctets)
			{
				int e33 = ItemPos.e;
				int l41 = ItemPos.l;
				text2 += Get4bytes(l41, e33, Lists[ItemPos.l].get_fields("require_player_level_min"));
			}
			if (!bDontWriteOctets)
			{
				int e34 = ItemPos.e;
				int l42 = ItemPos.l;
				text2 += Get4bytes(l42, e34, Lists[ItemPos.l].get_fields("damage_reduce_percent"));
			}
			if (!bDontWriteOctets)
			{
				int e35 = ItemPos.e;
				int l43 = ItemPos.l;
				text2 += Get4bytes(l43, e35, Lists[ItemPos.l].get_fields("damage_reduce_time"));
			}
			break;
		case ItemType.PW_FLYSWORD_ESSENCE:
		{
			if (!bDontWriteOctets)
			{
				float valueF5 = GetValueF(ItemPos, "time_max_min");
				int val6 = ((valueF5 < -2.1474836E+09f) ? int.MinValue : ((!(valueF5 > 2.1474836E+09f)) ? Convert.ToInt32(valueF5) : int.MaxValue));
				text2 += Get4bytes(val6);
			}
			if (!bDontWriteOctets)
			{
				float valueF6 = GetValueF(ItemPos, "time_max_max");
				int val7 = ((valueF6 < -2.1474836E+09f) ? int.MinValue : ((!(valueF6 > 2.1474836E+09f)) ? Convert.ToInt32(valueF6) : int.MaxValue));
				text2 += Get4bytes(val7);
			}
			if (!bDontWriteOctets)
			{
				int f5 = Lists[ItemPos.l].get_fields("require_player_level_min");
				int e23 = ItemPos.e;
				int l31 = ItemPos.l;
				string text12 = Get4bytes(l31, e23, f5).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text12;
			}
			if (!bDontWriteOctets)
			{
				int f6 = Lists[ItemPos.l].get_fields("level");
				int e24 = ItemPos.e;
				int l32 = ItemPos.l;
				string text13 = Get4bytes(l32, e24, f6).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text13;
			}
			if (!bDontWriteOctets)
			{
				int e25 = ItemPos.e;
				int l33 = ItemPos.l;
				text2 += Get4bytes(l33, e25, Lists[ItemPos.l].get_fields("character_combo_id"));
			}
			if (!bDontWriteOctets)
			{
				float valueF7 = GetValueF(ItemPos, "time_increase_per_element");
				int val8 = ((valueF7 < -2.1474836E+09f) ? int.MinValue : ((!(valueF7 > 2.1474836E+09f)) ? Convert.ToInt32(valueF7) : int.MaxValue));
				text2 += Get4bytes(val8);
			}
			float valueF8 = GetValueF(ItemPos, "speed_increase_min");
			float valueF9 = GetValueF(ItemPos, "speed_increase_max");
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(RND.GenerateRnd(valueF8, valueF9));
			}
			valueF8 = GetValueF(ItemPos, "speed_rush_increase_min");
			valueF9 = GetValueF(ItemPos, "speed_rush_increase_max");
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(RND.GenerateRnd(valueF8, valueF9));
			}
			text2 += "03";
			if (!bDontWriteOctets)
			{
				text2 += GenerateCreaterOctets(creator);
			}
			text2 += "0000";
			break;
		}
		case ItemType.PW_TOWNSCROLL_ESSENCE:
			if (!bDontWriteOctets)
			{
				float valueF = GetValueF(ItemPos, "use_time");
				int val4 = ((valueF < -2.1474836E+09f) ? int.MinValue : ((!(valueF > 2.1474836E+09f)) ? Convert.ToInt32(valueF) : int.MaxValue));
				text2 += Get4bytes(val4);
			}
			break;
		case ItemType.PW_TOSSMATTER_ESSENCE:
		{
			if (!bDontWriteOctets)
			{
				int e16 = ItemPos.e;
				int l24 = ItemPos.l;
				text2 += Get4bytes(l24, e16, eList2.get_fields("require_level"));
			}
			if (!bDontWriteOctets)
			{
				int e17 = ItemPos.e;
				int l25 = ItemPos.l;
				text2 += Get4bytes(l25, e17, Lists[ItemPos.l].get_fields("require_strength"));
			}
			if (!bDontWriteOctets)
			{
				int e18 = ItemPos.e;
				int l26 = ItemPos.l;
				text2 += Get4bytes(l26, e18, Lists[ItemPos.l].get_fields("require_agility"));
			}
			if (!bDontWriteOctets)
			{
				int e19 = ItemPos.e;
				int l27 = ItemPos.l;
				text2 += Get4bytes(l27, e19, Lists[ItemPos.l].get_fields("damage_low"));
			}
			float valueF2 = GetValueF(ItemPos, "damage_high_min");
			float valueF3 = GetValueF(ItemPos, "damage_high_max");
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(RND.GenerateRnd(valueF2, valueF3));
			}
			if (!bDontWriteOctets)
			{
				int e20 = ItemPos.e;
				int l28 = ItemPos.l;
				text2 += Get4bytes(l28, e20, Lists[ItemPos.l].get_fields("attack_range"));
			}
			if (!bDontWriteOctets)
			{
				float valueF4 = GetValueF(ItemPos, "use_time");
				int val5 = ((valueF4 < -2.1474836E+09f) ? int.MinValue : ((!(valueF4 > 2.1474836E+09f)) ? Convert.ToInt32(valueF4) : int.MaxValue));
				text2 += Get4bytes(val5);
			}
			break;
		}
		case ItemType.PW_STONE_ESSENCE:
		{
			ADDONINFO addonInfo = GetAddonInfo(GetValueI(ItemPos, "id_addon_damage"));
			ADDONINFO addonInfo2 = GetAddonInfo(GetValueI(ItemPos, "id_addon_defence"));
			if (addonInfo != null && addonInfo2 != null)
			{
				text2 += "01000000";
				text2 += AddAddon(addonInfo, ItemData, 0);
				text2 += "01000000";
				text2 += AddAddon(addonInfo2, ItemData, 1);
			}
			else
			{
				text2 += "0000000000000000";
			}
			break;
		}
		case ItemType.PW_TASKDICE_ESSENCE:
		{
			array = new int[0];
			array2 = new float[0];
			int num4 = 0;
			int num5 = 1;
			string text14 = "_id";
			int num6 = Lists[num].get_fields(string.Concat("task_lists_" + 1, text14));
			if (num6 > 0)
			{
				do
				{
					int e26 = ItemPos.e;
					int l34 = ItemPos.l;
					l34 = Lists[l34].GetValueIFast(e26, num6);
					GC.KeepAlive(this);
					e26 = ItemPos.e;
					float valueF10 = Lists[ItemPos.l].GetValueF(e26, num6 + 1);
					GC.KeepAlive(this);
					if (l34 > 0 && valueF10 > 1E-07f)
					{
						num4++;
						Array.Resize(ref array, num4);
						Array.Resize(ref array2, num4);
						array[num4 - 1] = l34;
						array2[num4 - 1] = valueF10;
					}
					num5++;
					text14 = "_id";
					num6 = Lists[num].get_fields(string.Concat("task_lists_" + num5, text14));
				}
				while (num6 > 0);
				if (num4 > 0)
				{
					int num7 = 0;
					if (!TestProbability(array2[0]))
					{
						do
						{
							num7++;
							num7 = ((num7 < (nint)array.LongLength) ? num7 : 0);
						}
						while (!TestProbability(array2[num7]));
					}
					num7 = array[num7];
					if (!bDontWriteOctets)
					{
						text2 += Get4bytes(num7);
					}
					break;
				}
			}
			text2 += "00000000";
			break;
		}
		case ItemType.PW_FASHION_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e44 = ItemPos.e;
				int l58 = ItemPos.l;
				text2 += Get4bytes(l58, e44, eList2.get_fields("require_level"));
			}
			text2 += "0000";
			if (!bDontWriteOctets)
			{
				int f11 = Lists[ItemPos.l].get_fields("gender");
				int e45 = ItemPos.e;
				int l59 = ItemPos.l;
				string text28 = Get4bytes(l59, e45, f11).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text28;
			}
			text2 += "0000";
			break;
		case ItemType.PW_FACEPILL_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e3 = ItemPos.e;
				int l11 = ItemPos.l;
				text2 += Get4bytes(l11, e3, eList2.get_fields("duration"));
			}
			if (!bDontWriteOctets)
			{
				int e4 = ItemPos.e;
				int l12 = ItemPos.l;
				text2 += Get4bytes(l12, e4, Lists[ItemPos.l].get_fields("character_combo_id"));
			}
			break;
		case ItemType.PW_PET_EGG_ESSENCE:
		{
			int val2 = 1;
			int val3 = 4095;
			int num2 = 0;
			ITEMPOS iTEMPOS2 = FindItemPos(ItemPos, "id_pet");
			if (iTEMPOS2 != null)
			{
				val2 = GetValueI(iTEMPOS2, "level_require");
				val3 = GetValueI(iTEMPOS2, "character_combo_id");
				num2 = GetValueI(iTEMPOS2, "id_type") switch
				{
					8783 => 2, 
					8782 => 1, 
					8781 => 0, 
					28752 => 3, 
					37698 => 5, 
					28913 => 4, 
					_ => 4, 
				};
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			int num3 = Lists[num].get_fields("skills_1_id_skill");
			int l5;
			if (num3 <= Lists[num].get_fields("skills_32_id_skill"))
			{
				do
				{
					int e = ItemPos.e;
					l5 = ItemPos.l;
					l5 = Lists[l5].GetValueIFast(e, num3);
					GC.KeepAlive(this);
					if (l5 > 0)
					{
						list.Add(l5);
						l5 = ItemPos.e;
						e = ItemPos.l;
						l5 = Lists[e].GetValueIFast(l5, num3 + 1);
						GC.KeepAlive(this);
						list2.Add(l5);
					}
					num3 += 2;
				}
				while (num3 <= Lists[num].get_fields("skills_32_id_skill"));
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(val2);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(val3);
			}
			if (!bDontWriteOctets)
			{
				l5 = ItemPos.e;
				int l6 = ItemPos.l;
				text2 += Get4bytes(l6, l5, Lists[ItemPos.l].get_fields("honor_point"));
			}
			if (!bDontWriteOctets)
			{
				l5 = ItemPos.e;
				int l7 = ItemPos.l;
				text2 += Get4bytes(l7, l5, Lists[ItemPos.l].get_fields("id_pet"));
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(0);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(getid(ItemPos));
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(num2);
			}
			if (!bDontWriteOctets)
			{
				l5 = Lists[ItemPos.l].get_fields("level");
				int e2 = ItemPos.e;
				int l8 = ItemPos.l;
				string text3 = Get4bytes(l8, e2, l5).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text3;
			}
			if (!bDontWriteOctets)
			{
				string text4 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text4;
			}
			if (!bDontWriteOctets)
			{
				l5 = ItemPos.e;
				int l9 = ItemPos.l;
				text2 += Get4bytes(l9, l5, Lists[ItemPos.l].get_fields("exp"));
			}
			if (!bDontWriteOctets)
			{
				l5 = ItemPos.e;
				int l10 = ItemPos.l;
				text2 += Get4bytes(l10, l5, Lists[ItemPos.l].get_fields("skill_point"));
			}
			if (!bDontWriteOctets)
			{
				string text5 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text5;
			}
			if (!bDontWriteOctets)
			{
				l5 = list.Count;
				string text6 = Get4bytes(l5).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text6;
			}
			text2 += new string('0', 32);
			l5 = 0;
			if (0 < list.Count)
			{
				do
				{
					if (!bDontWriteOctets)
					{
						text2 += Get4bytes(list[l5]);
					}
					if (!bDontWriteOctets)
					{
						text2 += Get4bytes(list2[l5]);
					}
					l5++;
				}
				while (l5 < list.Count);
			}
			if (num2 == 5)
			{
				string text7 = new string('0', 48);
				text2 += text7;
			}
			break;
		}
		case ItemType.PW_PET_FOOD_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e42 = ItemPos.e;
				int l56 = ItemPos.l;
				text2 += Get4bytes(l56, e42, eList2.get_fields("hornor"));
			}
			if (!bDontWriteOctets)
			{
				int e43 = ItemPos.e;
				int l57 = ItemPos.l;
				text2 += Get4bytes(l57, e43, Lists[ItemPos.l].get_fields("exp"));
			}
			break;
		case ItemType.PW_SKILLMATTER_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e8 = ItemPos.e;
				int l16 = ItemPos.l;
				text2 += Get4bytes(l16, e8, eList2.get_fields("level_required"));
			}
			if (!bDontWriteOctets)
			{
				int e9 = ItemPos.e;
				int l17 = ItemPos.l;
				text2 += Get4bytes(l17, e9, Lists[ItemPos.l].get_fields("id_skill"));
			}
			if (!bDontWriteOctets)
			{
				int e10 = ItemPos.e;
				int l18 = ItemPos.l;
				text2 += Get4bytes(l18, e10, Lists[ItemPos.l].get_fields("level_skill"));
			}
			break;
		case ItemType.PW_SPEAKER_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e15 = ItemPos.e;
				int l23 = ItemPos.l;
				text2 += Get4bytes(l23, e15, eList2.get_fields("id_icon_set"));
			}
			break;
		case ItemType.PW_AUTOHP_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e46 = ItemPos.e;
				int l60 = ItemPos.l;
				text2 += Get4bytes(l60, e46, eList2.get_fields("total_hp"));
			}
			if (!bDontWriteOctets)
			{
				int e47 = ItemPos.e;
				int l61 = ItemPos.l;
				text2 += Get4bytes(l61, e47, Lists[ItemPos.l].get_fields("trigger_amount"));
			}
			break;
		case ItemType.PW_AUTOMP_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e37 = ItemPos.e;
				int l51 = ItemPos.l;
				text2 += Get4bytes(l51, e37, eList2.get_fields("total_mp"));
			}
			if (!bDontWriteOctets)
			{
				int e38 = ItemPos.e;
				int l52 = ItemPos.l;
				text2 += Get4bytes(l52, e38, Lists[ItemPos.l].get_fields("trigger_amount"));
			}
			break;
		case ItemType.PW_DOUBLE_EXP_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e27 = ItemPos.e;
				int l35 = ItemPos.l;
				text2 += Get4bytes(l35, e27, eList2.get_fields("double_exp_time"));
			}
			break;
		case ItemType.PW_GOBLIN_ESSENCE:
		{
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(0);
			}
			if (!bDontWriteOctets)
			{
				string text15 = Get4bytes(1).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text15;
			}
			if (!bDontWriteOctets)
			{
				string text16 = Get4bytes(1).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text16;
			}
			if (!bDontWriteOctets)
			{
				int f7 = Lists[ItemPos.l].get_fields("init_strength");
				int e28 = ItemPos.e;
				int l36 = ItemPos.l;
				string text17 = Get4bytes(l36, e28, f7).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text17;
			}
			if (!bDontWriteOctets)
			{
				int f8 = Lists[ItemPos.l].get_fields("init_agility");
				int e29 = ItemPos.e;
				int l37 = ItemPos.l;
				string text18 = Get4bytes(l37, e29, f8).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text18;
			}
			if (!bDontWriteOctets)
			{
				int f9 = Lists[ItemPos.l].get_fields("init_tili");
				int e30 = ItemPos.e;
				int l38 = ItemPos.l;
				string text19 = Get4bytes(l38, e30, f9).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text19;
			}
			if (!bDontWriteOctets)
			{
				int f10 = Lists[ItemPos.l].get_fields("init_energy");
				int e31 = ItemPos.e;
				int l39 = ItemPos.l;
				string text20 = Get4bytes(l39, e31, f10).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text20;
			}
			if (!bDontWriteOctets)
			{
				string text21 = Get4bytes(1).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text21;
			}
			if (!bDontWriteOctets)
			{
				string text22 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text22;
			}
			if (!bDontWriteOctets)
			{
				string text23 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text23;
			}
			if (!bDontWriteOctets)
			{
				string text24 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text24;
			}
			if (!bDontWriteOctets)
			{
				string text25 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text25;
			}
			if (!bDontWriteOctets)
			{
				string text26 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text26;
			}
			if (!bDontWriteOctets)
			{
				string text27 = Get4bytes(0).Substring(0, 4);
				GC.KeepAlive(this);
				text2 += text27;
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(20000);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(0);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(0);
			}
			int num8 = 0;
			int valueI = GetValueI(ItemPos, "default_skill1");
			num8 = ((valueI > 0) ? 1 : num8);
			int valueI2 = GetValueI(ItemPos, "default_skill2");
			if (valueI2 > 0)
			{
				num8++;
			}
			int valueI3 = GetValueI(ItemPos, "default_skill3");
			if (valueI3 > 0)
			{
				num8++;
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(num8);
			}
			if (valueI > 0 && !bDontWriteOctets)
			{
				text2 += Get4bytes(valueI);
			}
			if (valueI2 > 0 && !bDontWriteOctets)
			{
				text2 += Get4bytes(valueI2);
			}
			if (valueI3 > 0 && !bDontWriteOctets)
			{
				text2 += Get4bytes(valueI3);
			}
			break;
		}
		case ItemType.PW_GOBLIN_EXPPILL_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e21 = ItemPos.e;
				int l29 = ItemPos.l;
				text2 += Get4bytes(l29, e21, eList2.get_fields("exp"));
			}
			if (!bDontWriteOctets)
			{
				int e22 = ItemPos.e;
				int l30 = ItemPos.l;
				text2 += Get4bytes(l30, e22, Lists[ItemPos.l].get_fields("level"));
			}
			break;
		case ItemType.PW_WEDDING_BOOKCARD_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e5 = ItemPos.e;
				int l13 = ItemPos.l;
				text2 += Get4bytes(l13, e5, eList2.get_fields("year"));
			}
			if (!bDontWriteOctets)
			{
				int e6 = ItemPos.e;
				int l14 = ItemPos.l;
				text2 += Get4bytes(l14, e6, Lists[ItemPos.l].get_fields("month"));
			}
			if (!bDontWriteOctets)
			{
				int e7 = ItemPos.e;
				int l15 = ItemPos.l;
				text2 += Get4bytes(l15, e7, Lists[ItemPos.l].get_fields("day"));
			}
			break;
		case ItemType.PW_FORCE_TOKEN_ESSENCE:
			if (!bDontWriteOctets)
			{
				int e39 = ItemPos.e;
				int l53 = ItemPos.l;
				text2 += Get4bytes(l53, e39, eList2.get_fields("require_force"));
			}
			if (!bDontWriteOctets)
			{
				int e40 = ItemPos.e;
				int l54 = ItemPos.l;
				text2 += Get4bytes(l54, e40, Lists[ItemPos.l].get_fields("reputation_add"));
			}
			if (!bDontWriteOctets)
			{
				int e41 = ItemPos.e;
				int l55 = ItemPos.l;
				text2 += Get4bytes(l55, e41, Lists[ItemPos.l].get_fields("reputation_increase_ratio"));
			}
			break;
		case ItemType.PW_POKER_ESSENCE:
		{
			int val = 0;
			ITEMPOS iTEMPOS = FindItemPos(ItemPos, "id_sub_type");
			if (iTEMPOS != null)
			{
				val = GetValueI(iTEMPOS, "type");
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(val);
			}
			if (!bDontWriteOctets)
			{
				val = ItemPos.e;
				int l2 = ItemPos.l;
				text2 += Get4bytes(l2, val, Lists[ItemPos.l].get_fields("rank"));
			}
			if (!bDontWriteOctets)
			{
				val = ItemPos.e;
				int l3 = ItemPos.l;
				text2 += Get4bytes(l3, val, Lists[ItemPos.l].get_fields("require_level"));
			}
			val = GetMinMaxRange(ItemPos, "require_control_point_1", "require_control_point_2");
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(val);
			}
			if (!bDontWriteOctets)
			{
				val = ItemPos.e;
				int l4 = ItemPos.l;
				text2 += Get4bytes(l4, val, Lists[ItemPos.l].get_fields("max_level"));
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(1);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(0);
			}
			if (!bDontWriteOctets)
			{
				text2 += Get4bytes(0);
			}
			break;
		}
		case ItemType.PW_WEAPON_ESSENCE:
		case ItemType.PW_ARMOR_ESSENCE:
		case ItemType.PW_DECORATION_ESSENCE:
		case ItemType.PW_NEW_ARMOR_ESSENCE:
			text2 = GenerateEquipmentOctetsPW(ItemPos, creator, ItemData);
			break;
		}
		string result = text2.ToLowerInvariant();
		GC.KeepAlive(this);
		return result;
	}

	public unsafe string GenerateOctets(ITEMPOS ItemPos, string creator)
	{
		ITEMDATA source = default(ITEMDATA);
		Unsafe.InitBlock(ref Unsafe.As<ITEMDATA, byte>(ref source), 0, 2048u);
		ITEMDATA iTEMDATA = RAE.RSGlobal.ITEMDATA();
		string result = GenerateOctets(ItemPos, creator, &iTEMDATA);
		GC.KeepAlive(this);
		return result;
	}

	public unsafe string GenerateXML(ITEMPOS ItemPos, int count, string creator, ITEMDATA* ItemData, ref string octet)
	{
		int l = ItemPos.l;
		int e = ItemPos.e;
		int num = 1;
		ItemType itemType = ParseListType(Lists[l].uListName);
		if (Game == GAMES.PW && (itemType == ItemType.PW_WEAPON_ESSENCE || itemType == ItemType.PW_ARMOR_ESSENCE || itemType == ItemType.PW_DECORATION_ESSENCE || itemType == ItemType.PW_FLYSWORD_ESSENCE || itemType == ItemType.PW_NEW_ARMOR_ESSENCE))
		{
			num = count;
			count = 1;
		}
		int num2 = Lists[l].getid(e);
		GC.KeepAlive(this);
		*(int*)ItemData = num2;
		int num3 = 1;
		num3 = (((int*)ItemData)[254] = ((count > 1) ? count : num3));
		if (Game != GAMES.PW || (l != get_LI("QUIVER_ESSENCE") && l != get_LI("POKER_SUITE_ESSENCE") && l != get_LI("FASHION_SUITE_ESSENCE")))
		{
			int num4 = Lists[l].get_fields("pile_num_max");
			if (num4 > 0)
			{
				int valueIFast = Lists[l].GetValueIFast(e, num4);
				GC.KeepAlive(this);
				num3 = valueIFast;
			}
		}
		int num5 = 0;
		string name = "proc_type";
		if (Lists[l].get_fields(name) > -1)
		{
			num5 = GetValueI(ItemPos, "proc_type");
		}
		((int*)ItemData)[252] = num5;
		if (Game == GAMES.PW)
		{
			int l2 = ItemPos.l;
			bool flag = MattersListsFast.Contains(l2);
			GC.KeepAlive(this);
			if (flag)
			{
				string text = "";
				int num6 = 0;
				if (0 < num)
				{
					ITEMDATA* ptr = (ITEMDATA*)((byte*)ItemData + 1020);
					ITEMDATA* ptr2 = (ITEMDATA*)((byte*)ItemData + 1012);
					do
					{
						text = ((Version > 12) ? (text + "<item>") : (text + "<items>"));
						if (Version > 12)
						{
							string text2 = "</id>";
							string text3 = "\n<id>";
							text = string.Concat(text, string.Concat(text3 + GetItemID(l, e), text2));
						}
						else
						{
							string text4 = "</variable>";
							string text5 = "\n<variable name=\"id\" type=\"int\">";
							text = string.Concat(text, string.Concat(text5 + GetItemID(l, e), text4));
						}
						if (Version > 12)
						{
							string text6 = "</pos>";
							text = string.Concat(text, string.Concat("\n<pos>" + num6, text6));
						}
						else
						{
							string text7 = "</variable>";
							text = string.Concat(text, string.Concat("\n<variable name=\"pos\" type=\"int\">" + num6, text7));
						}
						num3 = ((count > num3) ? count : num3);
						if (Version > 12)
						{
							string text8 = "</count>";
							text = string.Concat(text, string.Concat("\n<count>" + count, text8));
						}
						else
						{
							string text9 = "</variable>";
							text = string.Concat(text, string.Concat("\n<variable name=\"count\" type=\"int\">" + count, text9));
						}
						if (Version > 12)
						{
							string text10 = "</max_count>";
							text = string.Concat(text, string.Concat("\n<max_count>" + num3, text10));
						}
						else
						{
							string text11 = "</variable>";
							text = string.Concat(text, string.Concat("\n<variable name=\"max_count\" type=\"int\">" + num3, text11));
						}
						((int*)ItemData)[254] = num3;
						text = ((Version <= 12) ? (text + "\n<variable name=\"data\" type=\"Octets\">") : (text + "\n<data>"));
						text += (octet = GenerateOctets(ItemPos, creator, ItemData));
						text = ((Version <= 12) ? (text + "</variable>") : (text + "</data>"));
						byte[] array = new byte[*(int*)ptr = octet.Length / 2];
						int num7 = 0;
						if (0 < octet.Length)
						{
							do
							{
								byte b = Convert.ToByte(octet.Substring(num7, 2), 16);
								int num8 = num7 / 2;
								array[num8] = b;
								((byte*)ItemData + num8)[1024] = (byte)(sbyte)b;
								num7 += 2;
							}
							while (num7 < octet.Length);
						}
						if (Version > 12)
						{
							string text12 = "</proctype>";
							text = string.Concat(text, string.Concat("\n<proctype>" + num5, text12));
						}
						else
						{
							string text13 = "</variable>";
							text = string.Concat(text, string.Concat("\n<variable name=\"proctype\" type=\"int\">" + num5, text13));
						}
						text = ((Version <= 12) ? (text + "\n<variable name=\"expire_date\" type=\"int\">0</variable>") : (text + "\n<expire_date>0</expire_date>"));
						text = ((Version <= 12) ? (text + "\n<variable name=\"guid1\" type=\"int\">0</variable>") : (text + "\n<guid1>0</guid1>"));
						text = ((Version <= 12) ? (text + "\n<variable name=\"guid2\" type=\"int\">0</variable>") : (text + "\n<guid2>0</guid2>"));
						text = ((Version <= 12) ? (text + "\n<variable name=\"mask\" type=\"int\">") : (text + "\n<mask>"));
						uint num9 = 0u;
						if (Game == GAMES.PW)
						{
							switch (itemType)
							{
							case ItemType.PW_WEAPON_ESSENCE:
								num9 = 1u;
								break;
							case ItemType.PW_DAMAGERUNE_ESSENCE:
								num9 = 131072u;
								break;
							case ItemType.PW_FLYSWORD_ESSENCE:
								num9 = 4096u;
								break;
							case ItemType.PW_PROJECTILE_ESSENCE:
								num9 = 2048u;
								break;
							case ItemType.PW_BIBLE_ESSENCE:
								num9 = 262144u;
								break;
							case ItemType.PW_SPEAKER_ESSENCE:
								num9 = 524288u;
								break;
							case ItemType.PW_AUTOHP_ESSENCE:
								num9 = 1048576u;
								break;
							case ItemType.PW_AUTOMP_ESSENCE:
								num9 = 2097152u;
								break;
							case ItemType.PW_GOBLIN_ESSENCE:
								num9 = 8388608u;
								break;
							case ItemType.PW_SELL_CERTIFICATE_ESSENCE:
								num9 = 16777216u;
								break;
							case ItemType.PW_FORCE_TOKEN_ESSENCE:
								num9 = 67108864u;
								break;
							case ItemType.PW_DYNSKILLEQUIP_ESSENCE:
								num9 = 402653184u;
								break;
							case ItemType.PW_POKER_ESSENCE:
							{
								ITEMPOS iTEMPOS2 = FindItemPos(l, e, Lists[l].TypeFieldIndex);
								if (iTEMPOS2 != null)
								{
									ulong num10 = RAE.RSGlobal.UInt64ParseFast(GetValue(iTEMPOS2, "equip_mask"));
									ulong num11 = num10 >> 32;
									num9 = (uint)((num11 == 0L) ? ((int)num10 & 0x3FFFFFFF) : (((int)num11 & 0x3FFFFFFF) | int.MinValue));
								}
								break;
							}
							case ItemType.PW_ARMOR_ESSENCE:
							case ItemType.PW_DECORATION_ESSENCE:
							case ItemType.PW_FASHION_ESSENCE:
							case ItemType.PW_NEW_ARMOR_ESSENCE:
							case ItemType.PW_FASHION2_ESSENCE:
							{
								ITEMPOS iTEMPOS = FindItemPos(l, e, Lists[l].SubTypeFieldIndex);
								if (iTEMPOS != null)
								{
									num9 = (uint)GetValueI(iTEMPOS, "equip_mask");
								}
								break;
							}
							}
						}
						uint num12 = num9;
						text += num12;
						*(uint*)ptr2 = num9;
						text = ((Version <= 12) ? (text + "</variable>") : (text + "</mask>"));
						text = ((Version <= 12) ? (text + "\n</items>") : (text + "\n</item>"));
						num6++;
					}
					while (num6 < num);
				}
				object obj = null;
				if (l != get_LI("POKER_SUITE_ESSENCE") && l != get_LI("FASHION_SUITE_ESSENCE"))
				{
					obj = GetValueO(ItemPos, "price");
				}
				if (obj != null)
				{
					((int*)ItemData)[251] = GetValueI(ItemPos, "price");
				}
				else
				{
					((int*)ItemData)[251] = 0;
				}
				string result = text.Replace("\n", "\r\n");
				GC.KeepAlive(this);
				return result;
			}
		}
		return "";
	}

	public unsafe string GenerateXML(ITEMPOS ItemPos, int count, string creator, ITEMDATA* ItemData)
	{
		string octet = null;
		return GenerateXML(ItemPos, count, creator, ItemData, ref octet);
	}

	public unsafe string GenerateXML(int l, int e, int count, string creator, ITEMDATA* ItemData)
	{
		string text = null;
		ITEMPOS itemPos = new ITEMPOS(l, e);
		text = null;
		return GenerateXML(itemPos, count, creator, ItemData, ref text);
	}

	public void SetRecipeNameFromItem(int l, int e)
	{
		string recipeNameFromResultItem = GetRecipeNameFromResultItem(l, e, isCaption: false);
		SetValue(l, e, Lists[l].NameFieldIndex, recipeNameFromResultItem, AutoSaveStage: false);
	}

	public void SetAlternativeItemName(int l, int e, string fromFieldName)
	{
		string value = GetRealItemName(l, e);
		ITEMPOS iTEMPOS = new ITEMPOS(l, e);
		ITEMINFO iTEMINFO;
		if (iTEMPOS == null)
		{
			iTEMINFO = null;
		}
		else
		{
			ITEMPOS itemPos = FindItemPos(iTEMPOS, fromFieldName);
			iTEMINFO = GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		}
		if (iTEMINFO != null)
		{
			value = iTEMINFO.name;
		}
		SetValue(l, e, Lists[l].NameFieldIndex, value, AutoSaveStage: false);
	}

	public void InitDecodedValues(StreamReader ExtraTypes_sr)
	{
		if (bOnlyConfig)
		{
			return;
		}
		if (ExtraTypes_sr != null)
		{
			string fileCaption = "ExtraTypes";
			CommonStorage.Texts.LoadTextsFromCSV(ExtraTypes_sr, bCheckExistence: true, bCheckLangCount: false, fileCaption);
		}
		string text = "_ExtraTypes.txt";
		string gamePrefix = GamePrefix;
		string text2 = "\\UserData\\";
		string text3 = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text);
		if (File.Exists(text3))
		{
			CommonStorage.Texts.LoadTexts(text3, bCheckExistence: true, bCheckLangCount: false);
		}
		DecodedValues = new ELEMENTS_DECODED_VALUES();
		string[] texts = TextStorage.TEXTS.GetTexts(14);
		DecodedValues.AddValues(19, texts);
		ulong[] realvalues = new ulong[2] { 1uL, 0uL };
		string[] texts2 = TextStorage.TEXTS.GetTexts(14);
		DecodedValues.AddValues(40, texts2, realvalues);
		string[] texts3 = TextStorage.TEXTS.GetTexts(15);
		DecodedValues.AddValues(27, texts3);
		string[] texts4 = TextStorage.TEXTS.GetTexts(23);
		DecodedValues.AddValues(26, texts4);
		string[] texts5 = TextStorage.TEXTS.GetTexts(390);
		DecodedValues.AddValues(42, texts5);
		string[] texts6 = TextStorage.TEXTS.GetTexts(830);
		DecodedValues.AddValues(48, texts6);
		switch (Game)
		{
		default:
		{
			string[] texts46 = TextStorage.TEXTS.GetTexts(18);
			DecodedValues.AddValues(30, texts46);
			ulong[] realvalues10 = new ulong[44]
			{
				0uL, 1uL, 2uL, 3uL, 4uL, 5uL, 6uL, 7uL, 8uL, 9uL,
				10uL, 11uL, 12uL, 13uL, 14uL, 15uL, 16uL, 17uL, 18uL, 19uL,
				25uL, 29uL, 32uL, 33uL, 34uL, 35uL, 36uL, 38uL, 39uL, 40uL,
				41uL, 42uL, 43uL, 44uL, 47uL, 48uL, 49uL, 55uL, 56uL, 57uL,
				58uL, 59uL, 60uL, 61uL
			};
			string[] texts47 = TextStorage.TEXTS.GetTexts(434);
			DecodedValues.AddValues(33, texts47, realvalues10);
			string[] texts48 = TextStorage.TEXTS.GetTexts(684);
			DecodedValues.AddValues(72, texts48);
			ulong[] realvalues11 = new ulong[3] { 0uL, 3uL, 5uL };
			string[] texts49 = TextStorage.TEXTS.GetTexts(841);
			DecodedValues.AddValues(54, texts49, realvalues11);
			string[] texts50 = TextStorage.TEXTS.GetTexts(853);
			DecodedValues.AddValues(60, texts50);
			if (CommonStorage.Texts.Texts.ContainsKey(4005))
			{
				DecodedValues.AddValues(4005);
			}
			break;
		}
		case GAMES.FW:
		{
			string[] texts51 = TextStorage.TEXTS.GetTexts(18);
			DecodedValues.AddValues(30, texts51);
			ulong[] realvalues12 = new ulong[6] { 0uL, 1uL, 2uL, 3uL, 6uL, 7uL };
			string[] texts52 = TextStorage.TEXTS.GetTexts(116);
			DecodedValues.AddValues(36, texts52, realvalues12);
			string[] texts53 = TextStorage.TEXTS.GetTexts(117);
			DecodedValues.AddValues(62, texts53);
			string[] texts54 = TextStorage.TEXTS.GetTexts(118);
			DecodedValues.AddValues(37, texts54);
			string[] texts55 = TextStorage.TEXTS.GetTexts(119);
			DecodedValues.AddValues(59, texts55);
			string[] texts56 = TextStorage.TEXTS.GetTexts(120);
			DecodedValues.AddValues(61, texts56);
			string[] texts57 = TextStorage.TEXTS.GetTexts(385);
			DecodedValues.AddValues(41, texts57);
			if (CommonStorage.Texts.Texts.ContainsKey(5001))
			{
				string[] texts58 = TextStorage.TEXTS.GetTexts(5001);
				DecodedValues.AddValues(60, texts58);
			}
			break;
		}
		case GAMES.PW:
		{
			string[] texts7 = TextStorage.TEXTS.GetTexts(16);
			DecodedValues.AddValues(30, texts7);
			string[] texts8 = TextStorage.TEXTS.GetTexts(17);
			DecodedValues.AddValues(20, texts8);
			ulong[] realvalues2 = new ulong[8] { 0uL, 158uL, 159uL, 160uL, 161uL, 164uL, 165uL, 1402uL };
			string[] texts9 = TextStorage.TEXTS.GetTexts(19);
			DecodedValues.AddValues(22, texts9, realvalues2);
			ulong[] realvalues3 = new ulong[7] { 0uL, 1uL, 3uL, 4uL, 2uL, 6uL, 7uL };
			string[] texts10 = TextStorage.TEXTS.GetTexts(20);
			DecodedValues.AddValues(21, texts10, realvalues3);
			ulong[] realvalues4 = new ulong[5] { 0uL, 1uL, 3uL, 4uL, 5uL };
			string[] texts11 = TextStorage.TEXTS.GetTexts(21);
			DecodedValues.AddValues(23, texts11, realvalues4);
			ulong[] realvalues5 = new ulong[7] { 48uL, 49uL, 50uL, 51uL, 52uL, 53uL, 0uL };
			string[] texts12 = TextStorage.TEXTS.GetTexts(22);
			DecodedValues.AddValues(24, texts12, realvalues5);
			string[] texts13 = TextStorage.TEXTS.GetTexts(24);
			DecodedValues.AddValues(25, texts13);
			string[] texts14 = TextStorage.TEXTS.GetTexts(25);
			DecodedValues.AddValues(28, texts14);
			ulong[] realvalues6 = new ulong[14]
			{
				0uL, 1uL, 2uL, 3uL, 4uL, 5uL, 6uL, 7uL, 8uL, 9uL,
				11uL, 12uL, 13uL, 14uL
			};
			string[] texts15 = TextStorage.TEXTS.GetTexts(26);
			DecodedValues.AddValues(29, texts15, realvalues6);
			ulong[] realvalues7 = new ulong[6] { 1uL, 2uL, 3uL, 4uL, 8uL, 16uL };
			string[] texts16 = TextStorage.TEXTS.GetTexts(27);
			DecodedValues.AddValues(31, texts16, realvalues7);
			ulong[] realvalues8 = new ulong[9] { 1uL, 2uL, 3uL, 4uL, 5uL, 6uL, 8uL, 9uL, 10uL };
			string[] texts17 = TextStorage.TEXTS.GetTexts(28);
			DecodedValues.AddValues(32, texts17, realvalues8);
			string[] texts18 = TextStorage.TEXTS.GetTexts(29);
			DecodedValues.AddValues(34, texts18);
			string[] texts19 = TextStorage.TEXTS.GetTexts(82);
			DecodedValues.AddValues(35, texts19);
			string[] texts20 = TextStorage.TEXTS.GetTexts(80);
			DecodedValues.AddValues(59, texts20);
			List<string> list = new List<string>(TextStorage.TEXTS.GetTexts(80));
			string item = TextStorage.TEXTS._GetText(10, 2, null);
			list.Insert(0, item);
			List<decimal> list2 = new List<decimal>(list.Count);
			foreach (int item3 in Enumerable.Range(-1, list.Count))
			{
				decimal item2 = item3;
				list2.Add(item2);
			}
			decimal[] realvalues9 = list2.ToArray();
			string[] decodedvalues = list.ToArray();
			DecodedValues.AddValues(57, decodedvalues, realvalues9);
			string[] texts21 = TextStorage.TEXTS.GetTexts(9);
			DecodedValues.AddValues(67, texts21);
			string[] texts22 = TextStorage.TEXTS.GetTexts(81);
			DecodedValues.AddValues(68, texts22);
			string[] texts23 = TextStorage.TEXTS.GetTexts(178);
			DecodedValues.AddValues(38, texts23);
			string[] texts24 = TextStorage.TEXTS.GetTexts(83);
			DecodedValues.AddValues(64, texts24);
			string[] texts25 = TextStorage.TEXTS.GetTexts(84);
			DecodedValues.AddValues(65, texts25);
			string[] texts26 = TextStorage.TEXTS.GetTexts(416);
			DecodedValues.AddValues(43, texts26);
			string[] texts27 = TextStorage.TEXTS.GetTexts(391);
			DecodedValues.AddValues(66, texts27);
			string[] texts28 = TextStorage.TEXTS.GetTexts(443);
			DecodedValues.AddValues(44, texts28);
			string[] texts29 = TextStorage.TEXTS.GetTexts(444);
			DecodedValues.AddValues(45, texts29);
			string[] texts30 = TextStorage.TEXTS.GetTexts(446);
			DecodedValues.AddValues(69, texts30);
			string[] texts31 = TextStorage.TEXTS.GetTexts(690);
			DecodedValues.AddValues(74, texts31);
			string[] texts32 = TextStorage.TEXTS.GetTexts(691);
			DecodedValues.AddValues(75, texts32);
			string[] texts33 = TextStorage.TEXTS.GetTexts(692);
			DecodedValues.AddValues(76, texts33);
			string[] texts34 = TextStorage.TEXTS.GetTexts(471);
			DecodedValues.AddValues(70, texts34);
			string[] texts35 = TextStorage.TEXTS.GetTexts(527);
			DecodedValues.AddValues(39, texts35);
			string[] texts36 = TextStorage.TEXTS.GetTexts(528);
			DecodedValues.AddValues(71, texts36);
			string[] texts37 = TextStorage.TEXTS.GetTexts(831);
			DecodedValues.AddValues(49, texts37);
			string[] texts38 = TextStorage.TEXTS.GetTexts(832);
			DecodedValues.AddValues(51, texts38);
			string[] texts39 = TextStorage.TEXTS.GetTexts(18);
			DecodedValues.AddValues(50, texts39);
			string[] texts40 = TextStorage.TEXTS.GetTexts(833);
			DecodedValues.AddValues(77, texts40);
			string[] texts41 = TextStorage.TEXTS.GetTexts(834);
			DecodedValues.AddValues(52, texts41);
			string[] texts42 = TextStorage.TEXTS.GetTexts(927);
			DecodedValues.AddValues(53, texts42);
			string[] texts43 = TextStorage.TEXTS.GetTexts(929);
			DecodedValues.AddValues(78, texts43);
			string[] texts44 = TextStorage.TEXTS.GetTexts(836);
			DecodedValues.AddValues(60, texts44);
			string[] texts45 = TextStorage.TEXTS.GetTexts(926);
			DecodedValues.AddValues(56, texts45);
			break;
		}
		}
		LoadInstanceList();
		LoadWorldTargets();
		LoadEnumsAndMasks();
	}

	public void LoadInstanceList()
	{
		List<string> list = new List<string>(95);
		List<decimal> list2 = new List<decimal>(95);
		string text = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
		string text2 = ".txt";
		string text3 = "_instance_";
		string gamePrefix = GamePrefix;
		string text4 = "\\UserData\\";
		string text5 = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text4, gamePrefix), text3), text), text2);
		if (!File.Exists(text5))
		{
			GC.KeepAlive(this);
			return;
		}
		try
		{
			INSTANCE_LIST.Load(text5);
			List<INSTANCE>.Enumerator enumerator = INSTANCE_LIST.Instances.GetEnumerator();
			while (enumerator.MoveNext())
			{
				INSTANCE current = enumerator.Current;
				decimal item = current.ID;
				list2.Add(item);
				string text6 = null;
				string serverMapTag = current.ServerMapTag;
				text6 = (string.IsNullOrWhiteSpace(serverMapTag) ? current.Name : ("[" + serverMapTag + ", " + current.ProcName + "] " + current.Name));
				list.Add(text6);
			}
		}
		catch (Exception ex)
		{
			string text7 = "ERROR LOADING INSTANCE LIST\n" + ex.Message;
			string caption = "Error";
			MessageBox.Show(text7, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		decimal[] realvalues = list2.ToArray();
		string[] decodedvalues = list.ToArray();
		DecodedValues.AddValues(46, decodedvalues, realvalues);
		GC.KeepAlive(this);
	}

	public void LoadWorldTargets()
	{
		if (CommonStorage.AParams == null)
		{
			return;
		}
		List<string> list = new List<string>(110);
		List<decimal> list2 = new List<decimal>(110);
		string text = CommonStorage.AParams.WorldTargetsPath;
		if (string.IsNullOrWhiteSpace(text) || !File.Exists(text))
		{
			string text2 = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			string text3 = ".txt";
			string text4 = "_world_targets_";
			string gamePrefix = GamePrefix;
			string text5 = "\\UserData\\";
			text = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text5, gamePrefix), text4), text2), text3);
		}
		if (File.Exists(text))
		{
			try
			{
				StreamReader streamReader = File.OpenText(text);
				while (!streamReader.EndOfStream)
				{
					string text6 = streamReader.ReadLine();
					if (string.IsNullOrWhiteSpace(text6) || text6.StartsWith("/") || text6.StartsWith("#"))
					{
						continue;
					}
					string text7 = null;
					int num = text6.IndexOf("\"");
					if (num > -1)
					{
						int startIndex = num + 1;
						int num2 = text6.IndexOf("\"", startIndex);
						if (num2 > -1 && text6.IndexOf("\"", num2 + 1) > -1)
						{
							text7 = text6.Substring(startIndex, num2 - num - 1);
							text6 = text6.Replace(text7, "n");
						}
					}
					text6 = text6.Replace(" ", "\t");
					while (text6.Contains("\t\t"))
					{
						text6 = text6.Replace("\t\t", "\t");
					}
					string[] array = text6.Split('\t');
					if (text7 == null)
					{
						text7 = array[1];
					}
					int result = 0;
					if (int.TryParse(array[0], out result))
					{
						decimal item = result;
						list2.Add(item);
						list.Add(text7);
					}
				}
				streamReader.Close();
			}
			catch (Exception ex)
			{
				string text8 = "ERROR LOADING WORLD TARGETS\n" + ex.Message;
				string caption = "Error";
				MessageBox.Show(text8, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		decimal[] realvalues = list2.ToArray();
		string[] decodedvalues = list.ToArray();
		DecodedValues.AddValues(47, decodedvalues, realvalues);
		GC.KeepAlive(this);
	}

	public unsafe ITEMDATA* GenerateItemData(ITEMDATA* pItemdata_0, ITEMPOS ItemPos)
	{
		string text = null;
		RAE.RSGlobal.ITEMDATA(pItemdata_0);
		text = null;
		GenerateXML(ItemPos, 1, "", pItemdata_0, ref text);
		return pItemdata_0;
	}

	public string GetHTMLDescription(int id)
	{
		string result = ((!IsDescsLoaded()) ? "" : global::RSGlobal.RSGlobal.ToHTML(Descriptions.Get(id), bCutLine: false));
		GC.KeepAlive(this);
		return result;
	}

	public string GetRAEwatemark()
	{
		if (CommonStorage.AParams.DisableRAEwatemark)
		{
			GC.KeepAlive(this);
			return "";
		}
		string arg = ((!(((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix) == "ru")) ? "https://rodysoft.ru/" : "https://rodysoft.ru/ru/");
		string result = string.Format("&nbsp;<a target='_blank' href={0}>{1}</a>", arg, "[rae]");
		GC.KeepAlive(this);
		return result;
	}

	public string GetHtmlItemImage(string IconName, int l, [MarshalAs(UnmanagedType.U1)] bool compact)
	{
		string text = null;
		if (!compact)
		{
			text = ((Game != GAMES.PW) ? TextStorage.TEXTS._GetText(288, 0, null) : (ParseListType(Lists[l].uListName) switch
			{
				ItemType.PW_NPC_ESSENCE => TextStorage.TEXTS._GetText(338, 0, null), 
				ItemType.PW_MONSTER_ESSENCE => TextStorage.TEXTS._GetText(337, 0, null), 
				_ => TextStorage.TEXTS._GetText(288, 0, null), 
			}));
			text = "Ctrl + Shift + G :: " + text;
		}
		Bitmap bitmap;
		if (IconName != null)
		{
			ICONS icons = Icons;
			if (icons.Icons != null)
			{
				int size = (compact ? 24 : 0);
				bitmap = icons.GetIcon(IconName, Lists[l].IsTgaIcon, size);
				goto IL_011e;
			}
		}
		if (compact)
		{
			GC.KeepAlive(this);
			return "";
		}
		bitmap = DefaultRAEImage;
		goto IL_011e;
		IL_011e:
		string text2 = "</span></td></tr></table>";
		string text3 = "</WATEMARK_TEXT>";
		string text4 = "</td><td><span style='color: ABA7A7; text-align: center; font-size: 80%; vertical-align: center;'><WATEMARK_TEXT>";
		string text5 = "' />";
		string text6 = "' src='data:image/png;base64,";
		string text7 = "_";
		string result = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("<table border='0'><tr><td><img id='main_imgsize_" + bitmap.Width, text7), bitmap.Height), text6), global::RSGlobal.RSGlobal.ImageToBase64(bitmap)), text5), text4), text), text3), text2);
		GC.KeepAlive(this);
		return result;
	}

	public unsafe string GenerateHTMLPreview(ITEMPOS ItemPos, ITEMDATA data, string creator, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool IsCleanHtml, [MarshalAs(UnmanagedType.U1)] bool bUnlimited, [MarshalAs(UnmanagedType.U1)] bool bViewIcon, ref DESC_EX Desc)
	{
		string text = "";
		ITEMINFO itemInfo = GetItemInfo(ItemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		int l = ItemPos.l;
		bool flag = MattersListsFast.Contains(l);
		GC.KeepAlive(this);
		text += "\n<strong>";
		string text2 = itemInfo.name;
		string uListName = Lists[ItemPos.l].uListName;
		string text3;
		if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(4))) > 0 && Game == GAMES.PW)
		{
			switch (uListName)
			{
			case "WEAPON_ESSENCE":
			case "ARMOR_ESSENCE":
			case "NEW_ARMOR_ESSENCE":
			{
				object[] vars = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(4))) };
				text3 = TextStorage.TEXTS._GetText(298, 0, vars);
				text2 += text3;
				break;
			}
			}
		}
		if (!Desc.bOnlyRefines && (License.Special.PW.PreviewRefine || License.Special.TrialFunctionsMask == 1))
		{
			ParamsClass paramsClass = Params;
			if (paramsClass.PreviewRefine && paramsClass.PreviewRefineLevel > 0 && Game == GAMES.PW)
			{
				switch (uListName)
				{
				case "WEAPON_ESSENCE":
				case "ARMOR_ESSENCE":
				case "DECORATION_ESSENCE":
				case "NEW_ARMOR_ESSENCE":
				{
					int previewRefineLevel = Params.PreviewRefineLevel;
					text3 = " +";
					text2 = string.Concat(text2, text3 + previewRefineLevel);
					break;
				}
				}
			}
		}
		HTML_HELPER hTML_HELPER = new HTML_HELPER(itemInfo.pos);
		hTML_HELPER.bViewReferences = false;
		hTML_HELPER.bNameBold = true;
		hTML_HELPER.bViewID = CommonStorage.AParams.bShowItemIdOnHint;
		hTML_HELPER.IdAfterName = CommonStorage.AParams.bShowItemIdOnHint;
		hTML_HELPER.bViewIcon = bViewIcon;
		hTML_HELPER.Name = text2;
		hTML_HELPER.bDisableLinks = IsCleanHtml;
		text3 = EchoItem(hTML_HELPER, bOneLine: true);
		text += text3;
		text += "</strong>";
		if (IsCleanHtml)
		{
			text += GetRAEwatemark();
		}
		Desc.head = text;
		text3 = "";
		bool flag2 = false;
		if (flag)
		{
			text3 += "<strong>";
			if (Game == GAMES.PW)
			{
				ulong flags = (ulong)(int)Unsafe.As<ITEMDATA, uint>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1008)));
				if (RAE.RSGlobal.IsFlagExist(flags, 64uL))
				{
					uListName = TextStorage.TEXTS._GetText(297, 0, null);
					text2 = "</span>";
					uListName = string.Concat("<span style='color: ff6000'>" + uListName, text2);
					text2 = ((uListName.Length <= 40) ? "" : "<space/>");
					uListName += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + uListName);
					Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1008))) -= 64;
				}
				else if (RAE.RSGlobal.IsFlagExistP(flags, 15))
				{
					uListName = TextStorage.TEXTS._GetText(297, 1, null);
					text2 = "</span>";
					uListName = string.Concat("<span style='color: 30e6e6'>" + uListName, text2);
					text2 = ((uListName.Length <= 40) ? "" : "<space/>");
					uListName += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + uListName);
					Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1008))) -= (int)Math.Pow(2.0, 15.0);
				}
				ItemType itemType = ParseListType(Lists[ItemPos.l].uListName);
				switch (itemType)
				{
				case ItemType.PW_WEAPON_ESSENCE:
				case ItemType.PW_ARMOR_ESSENCE:
				case ItemType.PW_DECORATION_ESSENCE:
				case ItemType.PW_NEW_ARMOR_ESSENCE:
				{
					flag2 = true;
					int previewRefineLevel2 = Params.PreviewRefineLevel;
					uListName = GenerateRefineText(Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(992))), previewRefineLevel2);
					Color lightGreen = Color.LightGreen;
					uListName = EchoAddon(Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(992))), uListName, lightGreen, IsCleanHtml);
					GC.KeepAlive(this);
					text2 = ((uListName.Length <= 40) ? "" : "<space/>");
					text2 = uListName + text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + text2);
					if (itemType == ItemType.PW_ARMOR_ESSENCE || itemType == ItemType.PW_NEW_ARMOR_ESSENCE)
					{
						Desc.AddRefinedProp(uListName);
					}
					previewRefineLevel2 = ItemPos.l - 1;
					ITEMPOS pos = null;
					int num = FindItemIndexByID(previewRefineLevel2, Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(12))));
					if (num > -1)
					{
						pos = new ITEMPOS(previewRefineLevel2, num);
					}
					uListName = GetParsedItemName(pos);
					text2 = ((uListName.Length <= 40) ? "" : "<space/>");
					uListName += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + uListName);
					object[] vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(16))) };
					uListName = TextStorage.TEXTS._GetText(299, 0, vars2);
					text2 = ((uListName.Length <= 40) ? "" : "<space/>");
					uListName += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + uListName);
					switch (itemType)
					{
					case ItemType.PW_WEAPON_ESSENCE:
					{
						float num2 = Unsafe.As<ITEMDATA, float>(ref Unsafe.AddByteOffset(ref data, new IntPtr(44)));
						uListName = ((Unsafe.As<ITEMDATA, byte>(ref Unsafe.AddByteOffset(ref data, new IntPtr(996))) == 0) ? ">" : " style='color: #7272f0'>");
						text2 = "</span>";
						string text4 = "F2";
						uListName = string.Concat(string.Concat("<span" + uListName, TextStorage.TEXTS.GetText(300, num2.ToString(text4))), text2);
						text2 = ((uListName.Length <= 40) ? "" : "<space/>");
						uListName += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + uListName);
						float num3 = Unsafe.As<ITEMDATA, float>(ref Unsafe.AddByteOffset(ref data, new IntPtr(48)));
						uListName = "F2";
						uListName = TextStorage.TEXTS.GetText(301, num3.ToString(uListName));
						text2 = ((uListName.Length <= 40) ? "" : "<space/>");
						uListName += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + uListName);
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(8))) == 13)
						{
							float num4 = Unsafe.As<ITEMDATA, float>(ref Unsafe.AddByteOffset(ref data, new IntPtr(52)));
							uListName = "F2";
							uListName = TextStorage.TEXTS.GetText(302, num4.ToString(uListName));
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						vars2 = new object[2]
						{
							Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(56))),
							Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(60)))
						};
						uListName = TextStorage.TEXTS._GetText(303, 0, vars2);
						text2 = ((uListName.Length <= 40) ? "" : "<space/>");
						uListName += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + uListName);
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(56))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(112))) || Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(60))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(116))))
						{
							Color cornflowerBlue11 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue11, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(112)))}-{Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(116)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(8))) == 292 || Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(8))) == 25333 || Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(8))) == 44879)
						{
							vars2 = new object[2]
							{
								Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(64))),
								Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(68)))
							};
							uListName = TextStorage.TEXTS._GetText(303, 1, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
							if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(64))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(120))) || Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(68))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(124))))
							{
								Color cornflowerBlue12 = Color.CornflowerBlue;
								text3 += HTML_HELPER.EchoTextColored(cornflowerBlue12, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(120)))}-{Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(124)))})");
								Desc.AddRefinedProp(uListName);
							}
						}
						break;
					}
					case ItemType.PW_ARMOR_ESSENCE:
					case ItemType.PW_DECORATION_ESSENCE:
					case ItemType.PW_NEW_ARMOR_ESSENCE:
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(36))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(36))) };
							uListName = TextStorage.TEXTS._GetText(304, 0, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(36))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(108))))
						{
							Color cornflowerBlue = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(108)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(32))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(32))) };
							uListName = TextStorage.TEXTS._GetText(304, 1, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(32))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(104))))
						{
							Color cornflowerBlue2 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue2, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(104)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(72))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(72))) };
							uListName = TextStorage.TEXTS._GetText(305, 0, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(72))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(128))))
						{
							Color cornflowerBlue3 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue3, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(128)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(28))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(28))) };
							uListName = TextStorage.TEXTS._GetText(306, 0, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(28))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(100))))
						{
							Color cornflowerBlue4 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue4, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(100)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(20))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(20))) };
							uListName = TextStorage.TEXTS._GetText(307, 0, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(20))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(96))) && Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(96))) != 0)
						{
							Color cornflowerBlue5 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue5, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(96)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(24))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(24))) };
							uListName = TextStorage.TEXTS._GetText(308, 0, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(76))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(76))) };
							uListName = TextStorage.TEXTS._GetText(309, 0, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(76))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(132))))
						{
							Color cornflowerBlue6 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue6, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(132)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(80))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(80))) };
							uListName = TextStorage.TEXTS._GetText(309, 1, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(80))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(136))))
						{
							Color cornflowerBlue7 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue7, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(136)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(84))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(84))) };
							uListName = TextStorage.TEXTS._GetText(309, 2, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(84))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(140))))
						{
							Color cornflowerBlue8 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue8, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(140)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(88))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(88))) };
							uListName = TextStorage.TEXTS._GetText(309, 3, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(88))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(144))))
						{
							Color cornflowerBlue9 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue9, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(144)))})");
							Desc.AddRefinedProp(uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(92))) > 0)
						{
							vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(92))) };
							uListName = TextStorage.TEXTS._GetText(309, 4, vars2);
							text2 = ((uListName.Length <= 40) ? "" : "<space/>");
							uListName += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + uListName);
						}
						if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(92))) != Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(148))))
						{
							Color cornflowerBlue10 = Color.CornflowerBlue;
							text3 += HTML_HELPER.EchoTextColored(cornflowerBlue10, $" ({Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(148)))})");
							Desc.AddRefinedProp(uListName);
						}
						break;
					}
					if (Desc.bOnlyRefines)
					{
						return null;
					}
					vars2 = new object[2]
					{
						Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(152))),
						Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(156)))
					};
					string text5 = TextStorage.TEXTS._GetText(310, 0, vars2);
					text2 = ((text5.Length <= 40) ? "" : "<space/>");
					text5 += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + text5);
					if (itemType == ItemType.PW_WEAPON_ESSENCE && Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(160))) != 0)
					{
						ITEMPOS pos2 = null;
						int num5 = FindItemIndexByID(30, Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(160))));
						if (num5 > -1)
						{
							pos2 = new ITEMPOS(30, num5);
						}
						text5 = GetParsedItemName(pos2);
						text5 = TextStorage.TEXTS.GetText(311, text5);
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(164))) != 1023 && (Version >= 60 || Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(164))) != 255))
					{
						text5 = DecodeMask(59, (ulong)(int)Unsafe.As<ITEMDATA, uint>(ref Unsafe.AddByteOffset(ref data, new IntPtr(164))));
						text2 = "";
						string oldValue = ",";
						text5 = TextStorage.TEXTS.GetText(312, text5.Replace(oldValue, text2));
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(168))) };
					text5 = TextStorage.TEXTS._GetText(313, 0, vars2);
					text2 = ((text5.Length <= 40) ? "" : "<space/>");
					text5 += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + text5);
					if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(172))) > 0)
					{
						vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(172))) };
						text5 = TextStorage.TEXTS._GetText(313, 1, vars2);
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(176))) > 0)
					{
						vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(176))) };
						text5 = TextStorage.TEXTS._GetText(313, 2, vars2);
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(180))) > 0)
					{
						vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(180))) };
						text5 = TextStorage.TEXTS._GetText(313, 3, vars2);
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(184))) > 0)
					{
						vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(184))) };
						text5 = TextStorage.TEXTS._GetText(313, 4, vars2);
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					if (Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(188))) > 0)
					{
						vars2 = new object[1] { Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(188))) };
						text5 = TextStorage.TEXTS._GetText(313, 5, vars2);
						text2 = ((text5.Length <= 40) ? "" : "<space/>");
						text5 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text5);
					}
					text3 += "<span style='color: #7272f0'>";
					if (0 < Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(192))))
					{
						IntPtr intPtr = (IntPtr)Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref data, new IntPtr(208)));
						IntPtr intPtr2 = (IntPtr)Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref data, new IntPtr(216)));
						IntPtr intPtr3 = (IntPtr)Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref data, new IntPtr(217)));
						IntPtr intPtr4 = (IntPtr)Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref data, new IntPtr(200)));
						uint num6 = Unsafe.As<ITEMDATA, uint>(ref Unsafe.AddByteOffset(ref data, new IntPtr(192)));
						do
						{
							int num7 = *(int*)(void*)intPtr4;
							if (*(byte*)(void*)intPtr3 == 0)
							{
								text5 = Addons.GetAddonTitleByID(num7);
								text5 = text5.Replace("%", "");
								if (*(bool*)(void*)intPtr2)
								{
									int num8 = num7;
									if (Addons.IsPercentAddon(num8.ToString()))
									{
										float num9 = (float)(*(double*)(void*)intPtr);
										int numAfterDecimal = 2;
										if ((double)num9 < 0.0001)
										{
											numAfterDecimal = 4;
										}
										text2 = global::RSGlobal.RSGlobal.ToPercent(num9, numAfterDecimal);
									}
									else
									{
										double num10 = *(double*)(void*)intPtr;
										text2 = num10.ToString("F2");
									}
								}
								else
								{
									double num11 = *(double*)(void*)intPtr;
									text2 = num11.ToString("F0");
								}
								text5 += text2;
							}
							else
							{
								text5 = Addons.GetAddonNameByID(num7);
							}
							text5 = EchoAddon(num7, text5, IsCleanHtml);
							text2 = ((text5.Length <= 40) ? "" : "<space/>");
							text5 += text2;
							GC.KeepAlive(this);
							text3 = string.Concat(text3, "\n<br/>" + text5);
							intPtr4 += 24;
							intPtr3 += 24;
							intPtr2 += 24;
							intPtr += 24;
							num6--;
						}
						while (num6 != 0);
					}
					text3 += "</span>";
					break;
				}
				}
				object valueO = GetValueO(ItemPos, "shop_price");
				if (IsShopPrice)
				{
					if (valueO != null)
					{
						Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1004))) = GetValueI(ItemPos, "shop_price");
						Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1004))) = CStorage.GetGamePricePW(Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1004))));
					}
					else
					{
						Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1004))) = 0;
					}
				}
				if (valueO != null && Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1004))) > 0)
				{
					int num12 = Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1004)));
					string text6 = "N0";
					text6 = TextStorage.TEXTS.GetText(314, num12.ToString(text6));
					text2 = ((text6.Length <= 40) ? "" : "<space/>");
					text6 += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + text6);
				}
				text3 += "\n</strong>";
			}
			Desc.body = text3;
			text3 = "";
			if (!string.IsNullOrWhiteSpace(creator))
			{
				creator = HttpUtility.HtmlEncode(creator);
				string text7 = "</span>";
				text7 = string.Concat("<span style='color: #66f03a'>" + TextStorage.TEXTS.GetText(315, creator), text7);
				text2 = ((text7.Length <= 40) ? "" : "<space/>");
				text7 += text2;
				GC.KeepAlive(this);
				text3 = string.Concat(text3, "\n<br/>" + text7);
				Desc.creator = text3;
				text3 = "";
			}
			if (Game == GAMES.PW)
			{
				bool flag3 = false;
				int e = -1;
				int num13 = get_LI("SUITE_ESSENCE");
				int num14 = 0;
				if (0 < GetItemsCount(num13))
				{
					do
					{
						int f = findex(num13, "max_equips");
						f = Lists[num13].GetValueIFast(num14, f);
						GC.KeepAlive(this);
						int num15 = f;
						num15 = ((f <= 12) ? num15 : 12);
						f = 0;
						if (0 < num15)
						{
							do
							{
								int valueIFast = Lists[num13].GetValueIFast(num14, f + 3);
								GC.KeepAlive(this);
								if (valueIFast != *(int*)(&data))
								{
									if (flag3)
									{
										break;
									}
									f++;
									continue;
								}
								flag3 = true;
								e = num14;
								break;
							}
							while (f < num15);
						}
						num14++;
					}
					while (num14 < GetItemsCount(num13));
					if (flag3)
					{
						text3 += "\n<br/>";
						int f2 = findex(num13, "max_equips");
						f2 = Lists[num13].GetValueIFast(e, f2);
						GC.KeepAlive(this);
						text3 += "<span style='color: #7272f0'>";
						int num16 = 1;
						string text8;
						if (1 < f2)
						{
							do
							{
								int num17 = num16;
								text8 = "_id";
								text2 = "addons_";
								num14 = findex(num13, string.Concat(text2 + num17, text8));
								num14 = Lists[num13].GetValueIFast(e, num14);
								GC.KeepAlive(this);
								if (num14 > 0)
								{
									int num18 = num16 + 1;
									text8 = ") ";
									text8 = string.Concat(string.Concat("(" + num18, text8), EchoAddon(num14, IsCleanHtml));
									text2 = ((text8.Length <= 40) ? "" : "<space/>");
									text8 += text2;
									GC.KeepAlive(this);
									text3 = string.Concat(text3, "\n<br/>" + text8);
								}
								num16++;
							}
							while (num16 < f2);
						}
						text3 += "</span>";
						Color c = Color.FromArgb(15917184);
						text8 = GetRealItemName(num13, e);
						if (RSCommon.IsTagColorExist(text8))
						{
							c = RSCommon.GetTagColor(text8);
							text8 = RSCommon.GetParsedItemName(text8);
						}
						text2 = "'>";
						string text9 = "<span style='color: ";
						text3 = string.Concat(text3, string.Concat(text9 + RAE.RSGlobal.Color2HTML(c), text2));
						text2 = ")";
						text9 = " / ";
						text8 = string.Concat(string.Concat(string.Concat(string.Concat(text8 + " (", f2), text9), f2), text2);
						text2 = ((text8.Length <= 40) ? "" : "<space/>");
						text8 += text2;
						GC.KeepAlive(this);
						text3 = string.Concat(text3, "\n<br/>" + text8);
						text3 += "</span>";
						num16 = 1;
						if (1 <= f2)
						{
							do
							{
								int num19 = num16;
								text8 = "_id";
								text2 = "equipments_";
								num14 = findex(num13, string.Concat(text2 + num19, text8));
								num14 = Lists[num13].GetValueIFast(e, num14);
								GC.KeepAlive(this);
								ITEMPOS iTEMPOS = FindItemPos(EquipmentLists, num14);
								if (iTEMPOS != null)
								{
									HTML_HELPER hTML_HELPER2 = new HTML_HELPER();
									hTML_HELPER2.bViewID = false;
									hTML_HELPER2.LinkItem = iTEMPOS;
									hTML_HELPER2.ItemInfo = GetItemInfo(iTEMPOS, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
									Color nameColor = Color.FromArgb(6746170);
									hTML_HELPER2.NameColor = nameColor;
									hTML_HELPER2.bDisableLinks = IsCleanHtml;
									text8 = GetRealItemName(iTEMPOS.l, iTEMPOS.e);
									if (RSCommon.IsTagColorExist(text8))
									{
										Color tagColor = RSCommon.GetTagColor(text8);
										hTML_HELPER2.NameColor = tagColor;
										text8.Substring(7, text8.Length - 7);
									}
									hTML_HELPER2.bNameBold = true;
									if (iTEMPOS == ItemPos)
									{
										hTML_HELPER2.bNameUnderline = true;
									}
									text8 = EchoItem(hTML_HELPER2, bOneLine: true);
									text3 = string.Concat(text3, "\n<br/>&nbsp;&nbsp;&nbsp;" + text8);
								}
								num16++;
							}
							while (num16 <= f2);
						}
					}
				}
				Desc.suite = text3;
				text3 = "";
				if (Version > 12 && Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1008))) > 0)
				{
					string text10 = ".";
					text2 = ".\n<br/>";
					string oldValue2 = ", ";
					text10 = DecodeMask(60, (ulong)(int)Unsafe.As<ITEMDATA, uint>(ref Unsafe.AddByteOffset(ref data, new IntPtr(1008)))).Replace(oldValue2, text2) + text10;
					text10 = HTML_HELPER.EchoTextColored(Color.FromArgb(48, 230, 230), text10);
					text2 = ((text10.Length <= 40) ? "" : "<space/>");
					text10 += text2;
					GC.KeepAlive(this);
					text3 = string.Concat(text3, "\n<br/>" + text10);
					Desc.proc = text3;
					text3 = "";
				}
			}
			if (IsDescExist(*(int*)(&data)))
			{
				string desc = "\n<br/>" + global::RSGlobal.RSGlobal.ToHTML(Descriptions.Get(*(int*)(&data)), bCutLine: true);
				Desc.desc = desc;
			}
		}
		if (!IsCleanHtml)
		{
			string text11;
			if (!flag2)
			{
				text11 = ((!flag) ? "" : "\n<br/>—");
				Desc.props = text11 + GenerateHTMLPreview_SetProperties(ItemPos, flag, bUnlimited, Desc.HighlightItem, null);
			}
			byte b = ((global::RSGlobal.RSGlobal.CountWords(text3, "<br") > 20) ? ((byte)1) : ((byte)0));
			Desc.refs = GenerateHTMLPreview_References(ItemPos, bManyRefs: false, b != 0, bAddLine: false, bUnlimited);
			Desc.errors = GenerateHTMLPreview_SetErrors(ItemPos, bAddLine: true);
			Desc.duplicates = GenerateHTMLPreview_SetDuplicates(ItemPos, bAddLine: true);
			text11 = "\n<br/>" + GetHtmlItemImage(itemInfo.IconName, ItemPos.l, compact: false);
			Desc.watemark = text11;
		}
		if (Desc.bBuild)
		{
			StringBuilder stringBuilder = new StringBuilder(20480);
			string text12 = ((!IsCleanHtml) ? "line-height: 150%;" : "line-height: 180%;");
			string text13 = "'>";
			stringBuilder.Append(string.Concat("<span style='font-family: Segoe UI, san-serif; background-color: #202020; font-size: 8pt;" + text12, text13));
			stringBuilder.Append(Desc.head);
			stringBuilder.Append(Desc.body);
			stringBuilder.Append(Desc.creator);
			stringBuilder.Append(Desc.suite);
			stringBuilder.Append(Desc.desc);
			stringBuilder.Append(Desc.proc);
			stringBuilder.Append(Desc.props);
			stringBuilder.Append(Desc.refs);
			stringBuilder.Append(Desc.errors);
			stringBuilder.Append(Desc.duplicates);
			stringBuilder.Append(Desc.watemark);
			stringBuilder.Append("\n</span>");
			text3 = stringBuilder.ToString();
		}
		GC.KeepAlive(this);
		return text3;
	}

	public string GenerateHTMLPreview(ITEMPOS ItemPos, ITEMDATA data, string creator)
	{
		DESC_EX dESC_EX = null;
		dESC_EX = new DESC_EX(bBuild: true);
		return GenerateHTMLPreview(ItemPos, data, creator, IsShopPrice: false, IsCleanHtml: false, bUnlimited: false, bViewIcon: false, ref dESC_EX);
	}

	public unsafe string GenerateHTMLPreview(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool IsCleanHtml, [MarshalAs(UnmanagedType.U1)] bool bUnlimited)
	{
		DESC_EX dESC_EX = null;
		string text = null;
		dESC_EX = new DESC_EX(bBuild: true);
		ITEMDATA data = default(ITEMDATA);
		RAE.RSGlobal.ITEMDATA(&data);
		text = null;
		GenerateXML(ItemPos, 1, "", &data, ref text);
		return GenerateHTMLPreview(ItemPos, data, Params.DefaultCreator, IsShopPrice, IsCleanHtml, bUnlimited, IsCleanHtml, ref dESC_EX);
	}

	public string GenerateHTMLPreview(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool IsCleanHtml)
	{
		return GenerateHTMLPreview(ItemPos, IsShopPrice, IsCleanHtml, bUnlimited: false);
	}

	public string GenerateHTMLPreview(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice)
	{
		return GenerateHTMLPreview(ItemPos, IsShopPrice, IsCleanHtml: false, bUnlimited: false);
	}

	public string GenerateHTMLPreview(ITEMPOS ItemPos)
	{
		return GenerateHTMLPreview(ItemPos, IsShopPrice: false, IsCleanHtml: false, bUnlimited: false);
	}

	public unsafe DESC_EX GetItemHTML(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bUnlimited, [MarshalAs(UnmanagedType.U1)] bool bOnlyRefines, ITEMPOS HighlightItem)
	{
		DESC_EX dESC_EX = null;
		string text = null;
		dESC_EX = new DESC_EX(bBuild: false);
		dESC_EX.HighlightItem = HighlightItem;
		dESC_EX.bOnlyRefines = bOnlyRefines;
		ITEMDATA data = default(ITEMDATA);
		RAE.RSGlobal.ITEMDATA(&data);
		text = null;
		GenerateXML(ItemPos, 1, "", &data, ref text);
		GenerateHTMLPreview(ItemPos, data, Params.DefaultCreator, IsShopPrice, IsCleanHtml: false, bUnlimited, bViewIcon: false, ref dESC_EX);
		return dESC_EX;
	}

	public unsafe DESC_EX GetItemHTML(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsShopPrice, [MarshalAs(UnmanagedType.U1)] bool bUnlimited)
	{
		DESC_EX dESC_EX = null;
		string text = null;
		dESC_EX = new DESC_EX(bBuild: false);
		ITEMDATA data = default(ITEMDATA);
		RAE.RSGlobal.ITEMDATA(&data);
		text = null;
		GenerateXML(ItemPos, 1, "", &data, ref text);
		GenerateHTMLPreview(ItemPos, data, Params.DefaultCreator, IsShopPrice, IsCleanHtml: false, bUnlimited, bViewIcon: false, ref dESC_EX);
		return dESC_EX;
	}

	public string AddLineSmart(string line, ref DESC_EX Desc, ref string LatestLine, [MarshalAs(UnmanagedType.U1)] bool IsRefinedProps)
	{
		LatestLine = line;
		string text = ((line.Length <= 40) ? "" : "<space/>");
		LatestLine += text;
		GC.KeepAlive(this);
		return LatestLine;
	}

	public string GenerateHTMLPreview_SetErrors(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bAddLine)
	{
		string text = null;
		List<string> details = null;
		if (CheckItemErrors(ItemPos, bFast: false, ref details))
		{
			if (bAddLine)
			{
				text += "\n<br/>";
			}
			object[] vars = new object[1] { details.Count };
			Color red = Color.Red;
			string text2 = TextStorage.TEXTS._GetText(821, 0, vars);
			text += HTML_HELPER.EchoTextColored(red, bBold: true, text2);
			string text3 = "&nbsp;&nbsp;" + string.Join("\n<br/>&nbsp;&nbsp;", details);
			Color red2 = Color.Red;
			string text4 = "\n<br/>";
			text = string.Concat(text, text4 + HTML_HELPER.EchoTextColored(red2, bBold: false, text3));
		}
		GC.KeepAlive(this);
		return text;
	}

	public string GenerateHTMLPreview_SetDuplicates(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bAddLine)
	{
		if (CommonStorage.AParams.HintIdDuplicatesLimit < 1)
		{
			CommonStorage.AParams.HintIdDuplicatesLimit = 1;
		}
		string text = null;
		int num = getid(ItemPos);
		List<vITEMPOS> idDublicates = GetIdDublicates(ItemPos.l, ItemPos.e, num, bInAllLists: false);
		if (idDublicates != null)
		{
			object[] vars = new object[1] { idDublicates.Count };
			Color red = Color.Red;
			string text2 = TextStorage.TEXTS._GetText(766, 0, vars);
			string title = HTML_HELPER.EchoTextColored(red, text2);
			bool bMany = false;
			if (idDublicates.Count > CommonStorage.AParams.HintIdDuplicatesLimit)
			{
				int count = idDublicates.Count - CommonStorage.AParams.HintIdDuplicatesLimit;
				idDublicates.RemoveRange(CommonStorage.AParams.HintIdDuplicatesLimit, count);
				bMany = true;
			}
			if (bAddLine)
			{
				text += "\n<br/>";
			}
			Color red2 = Color.Red;
			text += GenerateItemListHtml(idDublicates, title, null, bMany, bMargin: true, bViewList: true, new HighlightInfo(num, red2), null);
		}
		GC.KeepAlive(this);
		return text;
	}

	public unsafe string GenerateHTMLPreview_SetProperties(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool IsMatter, [MarshalAs(UnmanagedType.U1)] bool bUnlimited, ITEMPOS HighlightItem, int[] CustomFields)
	{
		object obj = null;
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = "";
		HashSet<string> hashSet = new HashSet<string>();
		int num;
		if (bUnlimited)
		{
			num = 9999;
		}
		else
		{
			num = Params.ToolTipFieldsNumLimit;
			if (num == 0)
			{
				return "";
			}
		}
		int l = ItemPos.l;
		int e = ItemPos.e;
		if (Lists == null || l < 0 || l >= Lists.Length || Lists[l] == null ||
			Lists[l].elementValues == null || e < 0 || e >= Lists[l].elementValues.Length ||
			Lists[l].elementValues[e] == null)
		{
			return "";
		}
		if (FieldCategories == null)
		{
			MakeFieldCategories();
		}
		text4 += "<span style='font-style: normal'>";
		int num2 = 0;
		List<string> hintFields = Lists[l].HintFields;
		int num3 = GetFieldsCount(ItemPos.l);
		int num4 = 0;
		if (CustomFields != null)
		{
			num3 = CustomFields.Length;
			num4 = -1;
		}
		else if (hintFields != null)
		{
			num3 = hintFields.Count;
			num4 = -1;
		}
		bool flag = IsListWithPages(ItemPos.l);
		if (0 < num)
		{
			int num6 = default(int);
			FIELDTYPE fIELDTYPE = default(FIELDTYPE);
			do
			{
				num4++;
				int num5 = num4;
				if (num4 >= num3)
				{
					break;
				}
				string text5;
				if (CustomFields != null)
				{
					num5 = CustomFields[num4];
					if (num5 < 0 || num5 >= Lists[l].elementFields.Length)
					{
						continue;
					}
					text5 = Lists[l].elementFields[num5];
					goto IL_0b3c;
				}
				if (hintFields != null)
				{
					text5 = hintFields[num4];
					num5 = Lists[l].get_fields(text5);
					if (num5 != -1)
					{
						goto IL_0b3c;
					}
				}
				else if (num4 >= 5 || num4 != Lists[ItemPos.l].NameFieldIndex)
				{
					text5 = Lists[l].elementFields[num4];
					string[] hintExcludedFields = HintExcludedFields;
					if (hintExcludedFields == null || hintExcludedFields.Length == 0 || Array.IndexOf(hintExcludedFields, text5) <= -1)
					{
						goto IL_0b3c;
					}
				}
				continue;
				IL_020b:
				Color nameColor = Color.White;
				Image image = null;
				obj = null;
				text = null;
				text2 = null;
				FIELDTYPE fieldType;
				if (fieldType >= (FIELDTYPE)96 || fieldType == (FIELDTYPE)86 || fieldType == (FIELDTYPE)87 || fieldType == (FIELDTYPE)88)
				{
					FIELDPOS fieldPos = new FIELDPOS(l, e, num5);
					if (TryGetRefExtraVal(fieldPos, ref obj, ref text, ref text2, &num6, &fIELDTYPE))
					{
						num4++;
						if (fIELDTYPE != FIELDTYPE.BindedListIndex)
						{
							text = ((!(text != "0")) ? null : string.Concat(text2 + " ", text));
						}
					}
				}
				bool flag2;
				string text6;
				if (!flag2 && text6 == "0")
				{
					continue;
				}
				if (IsProbFieldStrict(l, num5))
				{
					PROB_ONE_FIELD_SET suiteByProb = GetSuiteByProb(ItemPos, num5);
					if (suiteByProb != null && suiteByProb.Fields.IsSomeFieldsPresent() && !suiteByProb.Values.IsSomeValuesPresent())
					{
						continue;
					}
				}
				text6 = DecodeValue(ItemPos.l, num5, ItemPos.e, text6);
				if (!flag2)
				{
					switch (text6)
					{
					case "":
					case "...":
					case "0":
					case "0%":
					case "None":
					case "Нет":
					case "00":
						continue;
					}
				}
				ITEMINFO iTEMINFO = null;
				bool flag3 = false;
				if (fieldType > FIELDTYPE.FieldTypeName)
				{
					nameColor = Color.FromArgb(225, 255, 225);
					if (fieldType < (FIELDTYPE)96 && fieldType != (FIELDTYPE)87)
					{
						switch (fieldType)
						{
						case (FIELDTYPE)88:
							if (Tasks != null)
							{
								int valueIFast = Lists[l].GetValueIFast(e, num5);
								GC.KeepAlive(this);
								QUEST_INFO questInfo = Tasks.GetQuestInfo(valueIFast);
								if (questInfo != null)
								{
									valueIFast = Params.FieldHeight;
									Bitmap image2 = (Bitmap)questInfo.image;
									int num7 = valueIFast;
									image = ICONS.ResizeImage(image2, num7, num7);
									nameColor = questInfo.color;
								}
							}
							break;
						case (FIELDTYPE)90:
						{
							byte[] array = (byte[])Lists[l].elementValues[e][num5];
							if (array[0] != 0 || array[1] != 0 || array[2] != 0 || array[3] != 0)
							{
								Color color = Color.FromArgb(global::RSGlobal.RSGlobal.Bgab2Argb(array).ToArgb());
								image = global::RSGlobal.RSGlobal.GenerateImage(16, 16, color);
							}
							break;
						}
						}
					}
					else
					{
						flag3 = true;
						ITEMPOS iTEMPOS = FindItemPos(new ITEMPOS(l, e), num5);
						if (iTEMPOS != null)
						{
							iTEMINFO = GetItemInfo(iTEMPOS, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
							if (Params.ShowIcons)
							{
								ICONS icons = Icons;
								if (icons.Icons != null)
								{
									nameColor = iTEMINFO.color;
									string iconName = iTEMINFO.IconName;
									if (iconName != null)
									{
										image = icons.GetIcon(iconName, Lists[iTEMPOS.l].IsTgaIcon, 16);
									}
								}
							}
						}
					}
					if (image != null)
					{
						string text7 = "nope";
						if (image.Tag as string == text7)
						{
							image = null;
						}
					}
				}
				string text8;
				if (text8 == "float")
				{
					nameColor = Color.FromArgb(255, 255, 230);
				}
				else if (text8.Contains("string"))
				{
					nameColor = Color.FromArgb(135, 206, 250);
				}
				bool flag4 = false;
				if (text6.Length > 50)
				{
					text6 = RAE.RSGlobal.CutString(text6, 50);
				}
				if (text8.Contains("wstring") && text6.Contains("^"))
				{
					nameColor = Color.White;
					text6 = global::RSGlobal.RSGlobal.ToHTML(text6, bCutLine: false);
					flag4 = true;
				}
				bool flag5;
				string text9;
				if (flag5)
				{
					text4 = string.Concat(text4, " - " + text6);
				}
				else
				{
					text9 += ":";
					string text10;
					string text11;
					if (flag)
					{
						if (fieldType == (FIELDTYPE)96 || fieldType == (FIELDTYPE)97)
						{
							text9 = "";
						}
					}
					else
					{
						text3 = null;
						if (global::RSGlobal.RSGlobal.IsStringEqualWithRegexList(text5, HintItemListFields.ToList().ToArray(), ref text3))
						{
							text9 = "";
							if (FieldCategories.ContainsKey(text3) && !hashSet.Contains(text3))
							{
								text10 = ":";
								Dictionary<string, string> fieldCategories = FieldCategories;
								text11 = "\n<br/>";
								text4 = string.Concat(text4, text11 + EchoFieldName(fieldCategories[text3] + text10, new FIELDPOS(ItemPos, num5)));
								hashSet.Add(text3);
							}
						}
					}
					FIELDPOS fp = new FIELDPOS(ItemPos, num5);
					text10 = " ";
					text11 = "\n<br/>";
					text4 = string.Concat(text4, string.Concat(text11 + EchoFieldName(text9, fp), text10));
					HTML_HELPER hTML_HELPER = new HTML_HELPER();
					int num8 = ((flag3 && text9 == "") ? 1 : 0);
					hTML_HELPER.bViewID = (byte)num8 != 0;
					hTML_HELPER.icon = image;
					if (iTEMINFO != null)
					{
						hTML_HELPER.bIconNecessarily = true;
						hTML_HELPER.ItemInfo = iTEMINFO;
						hTML_HELPER.LinkItem = iTEMINFO.pos;
						hTML_HELPER.bViewIcon = IsIconsExist(iTEMINFO.pos.l);
						hTML_HELPER.bNameUnderline = iTEMINFO.pos == HighlightItem;
					}
					else if (fieldType == (FIELDTYPE)88)
					{
						int l2 = ItemPos.l;
						l2 = Lists[l2].GetValueIFast(e, num5);
						GC.KeepAlive(this);
						hTML_HELPER.LinkTaskID = l2;
					}
					else
					{
						hTML_HELPER.bViewIcon = false;
						if (flag3)
						{
							int l3 = ItemPos.l;
							l3 = Lists[l3].GetValueIFast(e, num5);
							GC.KeepAlive(this);
							hTML_HELPER.ID = l3;
							Color red = Color.Red;
							hTML_HELPER.IDColor = red;
							Color red2 = Color.Red;
							hTML_HELPER.NameColor = red2;
						}
					}
					num8 = ((!flag4) ? 1 : 0);
					hTML_HELPER.bHtmlEncode = (byte)num8 != 0;
					hTML_HELPER.Name = text6;
					hTML_HELPER.NameColor = nameColor;
					hTML_HELPER.extra1 = text;
					string text12 = EchoItem(hTML_HELPER, bOneLine: true);
					text4 += text12;
				}
				num2++;
				continue;
				IL_01f2:
				text6 = GetValue(ItemPos.l, ItemPos.e, num5);
				goto IL_020b;
				IL_09ac:
				int num9;
				flag2 = (byte)num9 != 0;
				num9 = ((num5 > 0 && text5.EndsWith("_max") && Lists[l].elementFields[num5 - 1].EndsWith("_min")) ? 1 : 0);
				flag5 = (byte)num9 != 0;
				text9 = GetFieldName(ItemPos.l, num5);
				if (text9 == "—")
				{
					continue;
				}
				if (flag2)
				{
					text9 = text9.Replace(" (min)", "");
				}
				text8 = Lists[l].elementTypes[num5];
				fieldType = GetFieldType(ItemPos.l, ItemPos.e, num5);
				if ((CustomFields == null && (text8.StartsWith("string:") || fieldType == (FIELDTYPE)91 || fieldType == (FIELDTYPE)94 || fieldType == (FIELDTYPE)92)) || (IsMatter && CustomFields == null && (fieldType == (FIELDTYPE)60 || text5.EndsWith("guid"))))
				{
					continue;
				}
				if (num5 <= -1)
				{
					goto IL_01f2;
				}
				eList eList2 = Lists[l];
				FIELD_DATA_TYPE_ENUM data_type = eList2.FieldDataTypes[num5].data_type;
				FIELD_DATA_TYPE_ENUM fIELD_DATA_TYPE_ENUM = data_type;
				if (fIELD_DATA_TYPE_ENUM != FIELD_DATA_TYPE_ENUM.Float)
				{
					FIELD_DATA_TYPE_ENUM fIELD_DATA_TYPE_ENUM2 = data_type;
					if (fIELD_DATA_TYPE_ENUM2 != FIELD_DATA_TYPE_ENUM.Double)
					{
						goto IL_01f2;
					}
				}
				double valueD = eList2.GetValueD(e, num5);
				GC.KeepAlive(this);
				text6 = Math.Round(valueD, 3).ToString();
				goto IL_020b;
				IL_0b3c:
				if (num5 < 0 || num5 >= Lists[l].elementFields.Length ||
					num5 >= Lists[l].elementTypes.Length ||
					num5 >= Lists[l].FieldDataTypes.Length ||
					num5 >= Lists[l].elementValues[e].Length)
				{
					continue;
				}
				if (text5.EndsWith("_min"))
				{
					eList eList3 = Lists[l];
					if (num5 < (nint)eList3.elementTypes.LongLength - 1 && eList3.elementFields[num5 + 1].EndsWith("_max"))
					{
						num9 = 1;
						goto IL_09ac;
					}
				}
				num9 = 0;
				goto IL_09ac;
			}
			while (num2 < num);
			if (num2 > 0)
			{
				text4 += "</span>";
				goto IL_0bd3;
			}
		}
		text4 = "";
		goto IL_0bd3;
		IL_0bd3:
		GC.KeepAlive(this);
		return text4;
	}

	public string GenerateHTMLPreview_SetProperties(ITEMPOS ItemPos, int[] CustomFields)
	{
		int l = ItemPos.l;
		bool isMatter = MattersListsFast.Contains(l);
		GC.KeepAlive(this);
		return GenerateHTMLPreview_SetProperties(ItemPos, isMatter, bUnlimited: false, null, CustomFields);
	}

	public string EchoFieldName(string FieldName, FIELDPOS fp)
	{
		string text = "</span>";
		string result = EchoLink(fp, string.Concat("<span style='font-weight: bold; color: #95B6CF'>" + FieldName, text));
		GC.KeepAlive(this);
		return result;
	}

	public string EchoLink(FIELDPOS fp, string text)
	{
		string text2 = "</a>";
		string result = string.Concat($"<a name='fieldpos' href=\"ude:{fp.l}-{fp.e}-{fp.f}\">" + text, text2);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsMattersList(int l)
	{
		bool result = MattersListsFast.Contains(l);
		GC.KeepAlive(this);
		return result;
	}

	public void CreateFirst2IDsFile()
	{
		string text = "_ids";
		string gamePrefix = GamePrefix;
		string text2 = "\\Data\\";
		StreamWriter streamWriter = new StreamWriter(string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text), append: false, Encoding.ASCII);
		streamWriter.WriteLine(Lists.Length);
		int num = 0;
		if (0 < (nint)Lists.LongLength)
		{
			do
			{
				if (num != ConversationListIndex)
				{
					int num2 = -1;
					int num3 = -1;
					if (GetItemsCount(num) > 1)
					{
						int num4 = Lists[num].getid(0);
						GC.KeepAlive(this);
						num2 = num4;
						int num5 = Lists[num].getid(1);
						GC.KeepAlive(this);
						num3 = num5;
					}
					else if (GetItemsCount(num) == 1)
					{
						int num6 = Lists[num].getid(0);
						GC.KeepAlive(this);
						num2 = num6;
					}
					string text3 = "=";
					string text4 = "|";
					streamWriter.WriteLine(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(num + text3, num2), text4), num3), text3), GetItemsCount(num)));
				}
				else
				{
					streamWriter.WriteLine("");
				}
				num++;
			}
			while (num < (nint)Lists.LongLength);
		}
		streamWriter.Close();
		GC.KeepAlive(this);
	}

	public void LoadFirst2IDs()
	{
		string text = "_ids";
		string gamePrefix = GamePrefix;
		string text2 = "\\Data\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text);
		if (!File.Exists(path))
		{
			GC.KeepAlive(this);
			return;
		}
		StreamReader streamReader = new StreamReader(path, Encoding.ASCII);
		first2IDs = new ID_2[global::RSGlobal.RSGlobal.UIntParseFast(streamReader.ReadLine())];
		int num = 0;
		string text3 = streamReader.ReadLine();
		if (text3 == null)
		{
			return;
		}
		do
		{
			if (text3 != "")
			{
				first2IDs[num].Init();
				string[] array = text3.Split('=');
				char[] separator = new char[1] { '|' };
				string[] array2 = array[1].Split(separator);
				first2IDs[num].id1 = Convert.ToInt32(array2[0]);
				first2IDs[num].id2 = Convert.ToInt32(array2[1]);
				if ((nint)array.LongLength > 2)
				{
					first2IDs[num].item_count = global::RSGlobal.RSGlobal.UIntParseFast(array[2]);
				}
				else
				{
					first2IDs[num].item_count = -1;
				}
			}
			num++;
			text3 = streamReader.ReadLine();
		}
		while (text3 != null);
	}

	private void AddField(eList list, string type, int f)
	{
		string item = $"?_unk_v{Version}_{f}";
		list.elementFields = RAE.RSGlobal.InsertToArray(list.elementFields, item, f);
		list.elementTypes = RAE.RSGlobal.InsertToArray(list.elementTypes, type, f);
		object[][] elementValues = list.elementValues;
		if (elementValues != null && (nint)elementValues.LongLength > 0)
		{
			Array.Resize(ref elementValues[0], (int)((nint)list.elementTypes.LongLength + 1));
		}
		GC.KeepAlive(this);
	}

	private void AddField(eList list, string type)
	{
		AddField(list, type, list.elementTypes.Length);
	}

	private void AddField(eList list, int value, int f)
	{
		string type;
		if (value < 500000000)
		{
			type = "int";
			list.elementValues[0][f] = value;
		}
		else
		{
			type = "float";
			float num = BitConverter.ToSingle(BitConverter.GetBytes(value), 0);
			list.elementValues[0][f] = num;
		}
		AddField(list, type, f);
	}

	private void AddField(eList list, int value)
	{
		AddField(list, value, list.elementTypes.Length);
	}

	private void LoadLastAddonsID()
	{
		if (Game != GAMES.PW)
		{
			return;
		}
		string text = "_LastAddons";
		string gamePrefix = GamePrefix;
		string text2 = "/Data/";
		string path = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text);
		if (!File.Exists(path))
		{
			GC.KeepAlive(this);
			return;
		}
		StreamReader streamReader = new StreamReader(path, Encoding.ASCII);
		LastAddons = new Dictionary<int, int>();
		string text3 = streamReader.ReadLine();
		if (text3 != null)
		{
			do
			{
				if (text3 != "" && !text3.StartsWith("#"))
				{
					string[] array = text3.Split('=');
					string value = array[1];
					string value2 = array[0];
					LastAddons.Add(Convert.ToInt32(value2), Convert.ToInt32(value));
				}
				text3 = streamReader.ReadLine();
			}
			while (text3 != null);
		}
		GC.KeepAlive(this);
	}

	public unsafe string GetIconPath(int l, int e, int f)
	{
		if (f < 0)
		{
			return null;
		}
		string result = null;
		if (Game == GAMES.PW)
		{
			result = GetValue(l, e, f);
		}
		else
		{
			PATH_DATA pathData = PathData;
			if (pathData != null && pathData.Paths != null)
			{
				int valueIFast = Lists[l].GetValueIFast(e, f);
				GC.KeepAlive(this);
				bool flag = default(bool);
				result = PathData.GetPath((uint)valueIFast, &flag);
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public string GetIconPath(ITEMPOS ip)
	{
		int l = ip.l;
		return GetIconPath(l, ip.e, Lists[l].IconFieldIndex);
	}

	public string GetIconPath(int l, int e)
	{
		return GetIconPath(l, e, Lists[l].IconFieldIndex);
	}

	public unsafe string GetFilePath(int l, int e, int f)
	{
		bool flag = default(bool);
		return GetFilePath(l, e, f, &flag);
	}

	public unsafe string GetFilePath(int l, int e, int f, bool* path_found)
	{
		if (f < 0)
		{
			return null;
		}
		string result = "";
		if (Game == GAMES.PW)
		{
			result = GetValue(l, e, f);
			*path_found = true;
		}
		else
		{
			PATH_DATA pathData = PathData;
			if (pathData != null && pathData.Paths != null)
			{
				int valueIFast = Lists[l].GetValueIFast(e, f);
				GC.KeepAlive(this);
				result = PathData.GetPath((uint)valueIFast, path_found);
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public string GetIconName(ITEMPOS ip, int f, [MarshalAs(UnmanagedType.U1)] bool bStrict, ref bool isTga)
	{
		int l = ip.l;
		if (l < 0)
		{
			return null;
		}
		int num = l;
		int e = ip.e;
		string uListName = Lists[l].uListName;
		ITEMPOS iTEMPOS;
		if (!bStrict && Game == GAMES.PW)
		{
			iTEMPOS = null;
			if (uListName == "MINE_ESSENCE" && (f == -1 || string.IsNullOrWhiteSpace(GetValue(ip.l, ip.e, f))))
			{
				float num2 = 0f;
				int num3 = 0;
				int num4 = 1;
				do
				{
					string text = "_id";
					int num5 = Lists[ip.l].get_fields(string.Concat("materials_" + num4, text));
					string text2 = "_probability";
					int fieldIndex = Lists[ip.l].get_fields(string.Concat("materials_" + num4, text2));
					int valueIFast = Lists[num].GetValueIFast(e, num5);
					GC.KeepAlive(this);
					float valueF = Lists[num].GetValueF(e, fieldIndex);
					GC.KeepAlive(this);
					if (valueIFast > 0 && (double)valueF > (double)num2)
					{
						num3 = num5;
						num2 = valueF;
					}
					num4++;
				}
				while (num4 <= 16);
				if (num3 > 0)
				{
					iTEMPOS = FindItemPos(ip, num3);
				}
			}
			else
			{
				switch (uListName)
				{
				case "NPC_SELL_SERVICE":
					break;
				case "NPC_ESSENCE":
					goto IL_02b8;
				default:
					goto IL_04cd;
				case "MONSTER_ESSENCE":
					goto IL_05ae;
				case "NPC_ENGRAVE_SERVICE":
					goto IL_06ab;
				case "NPC_MAKE_SERVICE":
					goto IL_06cc;
				case "RECIPE_ESSENCE":
					goto IL_06ed;
				case "SUITE_ESSENCE":
					goto IL_070e;
				}
				iTEMPOS = FindItemPos(ip, Lists[num].get_fields("pages_1_goods_1_id"));
			}
			goto IL_04b3;
		}
		goto IL_0348;
		IL_04cd:
		string text3 = "SOLO_TOWER_CHALLENGE_AWARD_PAGE_CONFIG";
		string text4 = "SIGN_AWARD_CONFIG";
		string text5 = "FASHION_BEST_COLOR_CONFIG";
		int num6 = ((uListName == text5 || uListName == text4 || uListName == text3) ? 1 : 0);
		if ((byte)num6 != 0)
		{
			iTEMPOS = FindItemPos(ip, Lists[num].get_fields("list_1_id"));
		}
		else if (uListName == "SOLO_TOWER_CHALLENGE_AWARD_LIST_CONFIG")
		{
			iTEMPOS = FindItemPos(ip, Lists[num].get_fields("level_1_award_page_config_id"));
		}
		else if (uListName == "POKER_SUITE_ESSENCE")
		{
			iTEMPOS = FindItemPos(ip, Lists[num].get_fields("list_1"));
		}
		goto IL_04b3;
		IL_05ae:
		float num7 = 0f;
		int num8 = 0;
		int num9 = 1;
		do
		{
			string text6 = "_id";
			int num10 = Lists[ip.l].get_fields(string.Concat("drop_matters_" + num9, text6));
			string text7 = "_probability";
			int fieldIndex2 = Lists[ip.l].get_fields(string.Concat("drop_matters_" + num9, text7));
			int valueIFast2 = Lists[num].GetValueIFast(e, num10);
			GC.KeepAlive(this);
			float valueF2 = Lists[num].GetValueF(e, fieldIndex2);
			GC.KeepAlive(this);
			if (valueIFast2 > 0 && (double)valueF2 > (double)num7)
			{
				num8 = num10;
				num7 = valueF2;
			}
			num9++;
		}
		while (num9 <= 32);
		if (num8 > 0)
		{
			iTEMPOS = FindItemPos(ip, num8);
		}
		goto IL_04b3;
		IL_04b3:
		if (iTEMPOS != null)
		{
			goto IL_0595;
		}
		goto IL_0348;
		IL_06ab:
		iTEMPOS = FindItemPos(ip, Lists[num].get_fields("id_engrave_1"));
		goto IL_04b3;
		IL_06ed:
		iTEMPOS = FindItemPos(ip, Lists[num].get_fields("targets_1_id_to_make"));
		goto IL_04b3;
		IL_0595:
		GC.KeepAlive(this);
		return GetIconName(iTEMPOS, ref isTga);
		IL_06cc:
		iTEMPOS = FindItemPos(ip, Lists[num].get_fields("pages_1_id_goods_1"));
		goto IL_04b3;
		IL_02b8:
		iTEMPOS = FindItemPos(ip, Lists[num].get_fields("id_sell_service"));
		if (iTEMPOS == null)
		{
			iTEMPOS = FindItemPos(ip, Lists[num].get_fields("id_make_service"));
			if (iTEMPOS == null)
			{
				if (Version >= 60)
				{
					iTEMPOS = FindItemPos(ip, Lists[num].get_fields("id_engrave_service"));
				}
				goto IL_04b3;
			}
		}
		goto IL_0595;
		IL_070e:
		iTEMPOS = FindItemPos(ip, Lists[num].get_fields("equipments_1_id"));
		goto IL_04b3;
		IL_0348:
		string text8 = null;
		if (num > -1 && f > 0)
		{
			text8 = GetIconPath(num, e, f);
			if (text8 != null)
			{
				FIELDTYPE fieldType = GetFieldType(num, e, f);
				if (fieldType != (FIELDTYPE)93 && fieldType != (FIELDTYPE)95)
				{
					isTga = true;
				}
				else
				{
					if (text8.Contains("/"))
					{
						text8 = text8.Replace("/", "\\");
					}
					if (text8.Contains("\\"))
					{
						string text9 = text8;
						text8 = text9.Substring(text9.LastIndexOf("\\") + 1);
					}
				}
				text8 = text8.ToLowerInvariant();
			}
		}
		else if (!bStrict)
		{
			string text10 = TryGetIconByFields(ip, ref isTga);
			if (text10 == null)
			{
				text10 = TryGetIconByReferences(ip, ref isTga);
				if (text10 == null)
				{
					if (uListName == "MONSTER_ESSENCE")
					{
						text10 = "__monster";
					}
					else if (uListName == "NPC_ESSENCE")
					{
						text10 = "__npc";
					}
					else if (uListName.EndsWith("CONFIG"))
					{
						text10 = "__config";
					}
				}
			}
			text8 = text10;
		}
		GC.KeepAlive(this);
		return text8;
	}

	public string GetIconName(ITEMPOS ip, ref bool isTga)
	{
		int iconFieldIndex = Lists[ip.l].IconFieldIndex;
		string iconName = GetIconName(ip, iconFieldIndex, bStrict: false, ref isTga);
		if (iconFieldIndex > 0 && string.IsNullOrWhiteSpace(iconName))
		{
			int num = iconFieldIndex + 1;
			int l = ip.l;
			if (num < (nint)Lists[l].elementTypes.LongLength)
			{
				do
				{
					FIELDTYPE fieldType = GetFieldType(l, ip.e, num);
					if (fieldType == (FIELDTYPE)93 || fieldType == (FIELDTYPE)94)
					{
						iconName = GetIconName(ip, num, bStrict: false, ref isTga);
						if (!string.IsNullOrWhiteSpace(iconName))
						{
							break;
						}
					}
					num++;
					l = ip.l;
				}
				while (num < (nint)Lists[l].elementTypes.LongLength);
			}
		}
		GC.KeepAlive(this);
		return iconName;
	}

	public string GetIconName(int l, int e, ref bool isTga)
	{
		int iconFieldIndex = Lists[l].IconFieldIndex;
		return GetIconName(new ITEMPOS(l, e), iconFieldIndex, bStrict: false, ref isTga);
	}

	public string GetIconNameStrict(ITEMPOS ip, int f)
	{
		bool isTga = false;
		return GetIconName(ip, f, bStrict: true, ref isTga);
	}

	public string GetIconNameStrict(ITEMPOS ip)
	{
		int iconFieldIndex = Lists[ip.l].IconFieldIndex;
		bool isTga = false;
		return GetIconName(ip, iconFieldIndex, bStrict: true, ref isTga);
	}

	public string GetIconNameStrict(int l, int e)
	{
		int iconFieldIndex = Lists[l].IconFieldIndex;
		ITEMPOS ip = new ITEMPOS(l, e);
		bool isTga = false;
		return GetIconName(ip, iconFieldIndex, bStrict: true, ref isTga);
	}

	public string TryGetIconByFields(ITEMPOS ItemPos, ref bool isTga)
	{
		if (RAE.RSGlobal.antirecurse_TryGetIconFromField)
		{
			return null;
		}
		RAE.RSGlobal.antirecurse_TryGetIconFromField = true;
		try
		{
			string result = null;
			eList eList2 = Lists[ItemPos.l];
			eList eList3 = eList2;
			int num = eList3.elementTypes.Length;
			int num2 = 2;
			if (Game == GAMES.PW)
			{
				if (eList2.uListName == "NPC_ESSENCE")
				{
					num2 = 8;
				}
				else if (Lists[ItemPos.l].uListName == "MONSTER_ESSENCE")
				{
					GC.KeepAlive(this);
					return null;
				}
			}
			int num3 = num2;
			if (num2 < num)
			{
				do
				{
					if (eList3.fieldtypes[num3] >= (FIELDTYPE)96)
					{
						ITEMPOS iTEMPOS = FindItemPos(ItemPos, num3);
						if (iTEMPOS != null && IsIconsExist(iTEMPOS.l))
						{
							result = GetIconName(iTEMPOS, ref isTga);
							break;
						}
					}
					num3++;
				}
				while (num3 < num);
			}
			return result;
		}
		finally
		{
			RAE.RSGlobal.antirecurse_TryGetIconFromField = false;
		}
	}

	public string TryGetIconByReferences(ITEMPOS ItemPos, ref bool isTga)
	{
		List<ELEMENTS_REFERENCES_SUITE> list = null;
		if (RAE.RSGlobal.antirecurse_GetIconName)
		{
			return null;
		}
		if (Lists[ItemPos.l].uListName == "MONSTER_ESSENCE")
		{
			GC.KeepAlive(this);
			return null;
		}
		RAE.RSGlobal.antirecurse_GetIconName = true;
		try
		{
			string text = null;
			list = null;
			if (GetReferencesFast(ref list, ItemPos, bOnlyElements: true))
			{
				int num = 0;
				if (0 < list.Count)
				{
					do
					{
						ELEMENTS_REFERENCES_SUITE eLEMENTS_REFERENCES_SUITE = list[num];
						if (!IsIconsExist(eLEMENTS_REFERENCES_SUITE.ListIndex))
						{
							goto IL_0141;
						}
						eLEMENTS_REFERENCES_SUITE.InitEnumerator(50);
						REFERENCE_ENTRY next = eLEMENTS_REFERENCES_SUITE.GetNext();
						if (next != null)
						{
							while (true)
							{
								int e = next.FieldPos.e;
								ITEMPOS ip = new ITEMPOS(next.FieldPos.l, e);
								if (IsItemExist(ip))
								{
									text = GetIconName(ip, ref isTga);
								}
								if (text != null)
								{
									break;
								}
								next = eLEMENTS_REFERENCES_SUITE.GetNext();
								if (next != null)
								{
									continue;
								}
								goto IL_0130;
							}
							break;
						}
						goto IL_0130;
						IL_0130:
						if (text != null)
						{
							break;
						}
						goto IL_0141;
						IL_0141:
						num++;
					}
					while (num < list.Count);
				}
			}
			return text;
		}
		finally
		{
			RAE.RSGlobal.antirecurse_GetIconName = false;
		}
	}

	public string DecodeMask(int ftype, ulong mask)
	{
		if (Game == GAMES.PW)
		{
			if (ftype != 60)
			{
				if (ftype != 67)
				{
					if (ftype == 78)
					{
						if (mask == 0)
						{
							string result = TextStorage.TEXTS._GetText(928, 0, null);
							GC.KeepAlive(this);
							return result;
						}
						goto IL_01f0;
					}
				}
				else if (Version <= 12)
				{
					if (mask > 131071)
					{
						string result2 = TextStorage.TEXTS._GetText(10, 0, null);
						GC.KeepAlive(this);
						return result2;
					}
				}
				else if (mask == uint.MaxValue)
				{
					string result3 = TextStorage.TEXTS._GetText(10, 2, null);
					GC.KeepAlive(this);
					return result3;
				}
			}
			else
			{
				if (mask == 0)
				{
					string result4 = TextStorage.TEXTS._GetText(8, 0, null);
					GC.KeepAlive(this);
					return result4;
				}
				if (Version <= 12 && mask == 32895)
				{
					string result5 = TextStorage.TEXTS._GetText(8, 1, null);
					GC.KeepAlive(this);
					return result5;
				}
			}
		}
		if (mask == 0)
		{
			string result6 = TextStorage.TEXTS._GetText(10, 1, null);
			GC.KeepAlive(this);
			return result6;
		}
		switch (ftype)
		{
		case 73:
		{
			ulong num = mask;
			string result8 = num.ToString();
			GC.KeepAlive(this);
			return result8;
		}
		case 59:
			if (mask == uint.MaxValue || mask == ulong.MaxValue)
			{
				string result7 = TextStorage.TEXTS._GetText(10, 2, null);
				GC.KeepAlive(this);
				return result7;
			}
			break;
		}
		goto IL_01f0;
		IL_01f0:
		string[] decodedValuesArray = DecodedValues.GetDecodedValuesArray(ftype);
		ulong num2 = (ulong)decodedValuesArray.LongLength;
		ulong num3;
		if (num2 == 0)
		{
			num3 = 1uL;
		}
		else
		{
			ulong num4 = 2uL;
			int num5 = 1;
			if (1 < num2)
			{
				do
				{
					num4 *= 2;
					num5++;
				}
				while ((ulong)num5 < num2);
			}
			num3 = num4;
		}
		if (mask > (ulong)((long)num3 + -1L))
		{
			ulong num6 = mask;
			string text = TextStorage.TEXTS._GetText(10, 0, null);
			string text2 = ": ";
			string result9 = string.Concat(text + text2, num6.ToString());
			GC.KeepAlive(this);
			return result9;
		}
		if (mask > 1)
		{
			ulong num7 = (ulong)decodedValuesArray.LongLength;
			ulong num8;
			if (num7 == 0)
			{
				num8 = 1uL;
			}
			else
			{
				ulong num9 = 2uL;
				int num10 = 1;
				if (1 < num7)
				{
					do
					{
						num9 *= 2;
						num10++;
					}
					while ((ulong)num10 < num7);
				}
				num8 = num9;
			}
			if (mask == (ulong)((long)num8 + -1L))
			{
				string result10 = TextStorage.TEXTS._GetText(10, 2, null);
				GC.KeepAlive(this);
				return result10;
			}
		}
		string text3 = "";
		int num11 = (int)((nint)decodedValuesArray.LongLength - 1);
		if (num11 >= 0)
		{
			do
			{
				ulong num12 = (ulong)num11;
				ulong num13 = num12;
				ulong num16;
				if (num13 != 0)
				{
					ulong num14 = 2uL;
					int num15 = 1;
					if (1 < num13)
					{
						do
						{
							num14 *= 2;
							num15++;
						}
						while ((ulong)num15 < num13);
					}
					num16 = num14;
				}
				else
				{
					num16 = 1uL;
				}
				if (mask / num16 != 0)
				{
					text3 = string.Concat(", " + decodedValuesArray[num11], text3);
					ulong num17 = num12;
					ulong num18;
					if (num17 == 0)
					{
						num18 = 1uL;
					}
					else
					{
						ulong num19 = 2uL;
						int num20 = 1;
						if (1 < num17)
						{
							do
							{
								num19 *= 2;
								num20++;
							}
							while ((ulong)num20 < num17);
						}
						num18 = num19;
					}
					mask %= num18;
				}
				num11--;
			}
			while (num11 >= 0);
		}
		text3 = text3.Substring(2);
		GC.KeepAlive(this);
		return text3;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsIconsExist(int l)
	{
		if (l < 0)
		{
			return false;
		}
		bool flag = false;
		if (Game == GAMES.PW)
		{
			if (ListsWithSubIcons == null)
			{
				ListsWithSubIcons = new int[14]
				{
					get_LI("RECIPE_ESSENCE"),
					get_LI("SUITE_ESSENCE"),
					get_LI("NPC_MAKE_SERVICE"),
					get_LI("NPC_SELL_SERVICE"),
					get_LI("NPC_ESSENCE"),
					get_LI("SOLO_TOWER_CHALLENGE_AWARD_PAGE_CONFIG"),
					get_LI("SOLO_TOWER_CHALLENGE_AWARD_LIST_CONFIG"),
					get_LI("MONSTER_ESSENCE"),
					get_LI("FASHION_SUITE_ESSENCE"),
					get_LI("POKER_SUITE_ESSENCE"),
					get_LI("NPC_ENGRAVE_SERVICE"),
					get_LI("FASHION_BEST_COLOR_CONFIG"),
					get_LI("SIGN_AWARD_CONFIG"),
					get_LI("MINE_ESSENCE")
				};
			}
			int[] listsWithSubIcons = ListsWithSubIcons;
			byte b = (byte)((listsWithSubIcons != null && listsWithSubIcons.Length != 0 && Array.IndexOf(listsWithSubIcons, l) > -1) ? 1 : 0);
			flag = b != 0;
		}
		GC.KeepAlive(this);
		int num = ((Lists[l].IconFieldIndex > 0 || flag) ? 1 : 0);
		return (byte)num != 0;
	}

	public Image GetIcon(ITEMPOS ip, [MarshalAs(UnmanagedType.U1)] bool bRealSize, int size)
	{
		if (Icons == null || ip == null || Lists == null || ip.l < 0 || ip.l >= Lists.Length || Lists[ip.l] == null ||
			Lists[ip.l].elementValues == null || ip.e < 0 || ip.e >= Lists[ip.l].elementValues.Length || Lists[ip.l].elementValues[ip.e] == null)
		{
			return ICONS.GetFallbackIcon();
		}
		bool isTga = false;
		if (bRealSize)
		{
			Bitmap icon = Icons.GetIcon(GetIconName(ip, ref isTga), isTga);
			GC.KeepAlive(this);
			return icon;
		}
		Bitmap icon2 = Icons.GetIcon(GetIconName(ip, ref isTga), isTga, size);
		GC.KeepAlive(this);
		return icon2;
	}

	public Image GetIcon(ITEMINFO info, int size)
	{
		if (Icons == null || info == null)
		{
			return ICONS.GetFallbackIcon();
		}
		Bitmap icon = Icons.GetIcon(info.IconName, info.IsTgaIcon, size);
		GC.KeepAlive(this);
		return icon;
	}

	public Image GetIcon(ITEMINFO info)
	{
		if (Icons == null || info == null)
		{
			return ICONS.GetFallbackIcon();
		}
		Bitmap icon = Icons.GetIcon(info.IconName, info.IsTgaIcon);
		GC.KeepAlive(this);
		return icon;
	}

	public Image GetIcon(ITEMPOS ip, [MarshalAs(UnmanagedType.U1)] bool bRealSize)
	{
		return GetIcon(ip, bRealSize, 32);
	}

	public Image GetIcon(ITEMPOS ip)
	{
		return GetIcon(ip, bRealSize: false, 32);
	}

	public Image GetIcon(int l, int e)
	{
		ITEMPOS ip = new ITEMPOS(l, e);
		return GetIcon(ip, bRealSize: false, 32);
	}

	public string GetIconValue(string iconName)
	{
		if (Game == GAMES.PW)
		{
			return iconName;
		}
		PATH_DATA pathData = PathData;
		if (pathData.Paths != null)
		{
			string result = pathData.GetPathID(iconName, bContains: true).ToString();
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return "0";
	}

	public string GetIconValue(int line_icons_count, int x, int y)
	{
		string iconName = Icons.GetIconName(line_icons_count, x, y);
		GC.KeepAlive(this);
		return GetIconValue(iconName);
	}

	public void TranslateItem(int l, int e, int from, int to, [MarshalAs(UnmanagedType.U1)] bool bTranslateDesc)
	{
		string text = null;
		for (int i = 0; i < GetFieldsCount(l); i++)
		{
			if (!IsLocalizableField(l, i))
			{
				continue;
			}
			Application.DoEvents();
			string text2 = null;
			string value = GetValue(l, e, i);
			if (value.Contains("\\"))
			{
				continue;
			}
			text = value;
			if (RSCommon.IsTagColorExist(value))
			{
				text2 = text.Substring(0, 7);
				int length = text.Length - 7;
				text = text.Substring(7, length);
			}
			string prefix = global::RSGlobal.RSGlobal.GetPrefix(ref text, bCut: true);
			string postfix = global::RSGlobal.RSGlobal.GetPostfix(ref text, bCut: true);
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					text = UniversalTranslator.Translate(text, from, to);
				}
				catch (Exception ex)
				{
					API.ShowBackgroundMessage(ex.Message);
					Application.DoEvents();
					Thread.Sleep(10000);
					i--;
					continue;
				}
				if (text2 != null)
				{
					text = text2 + text;
				}
				text = string.Concat(prefix + text, postfix);
				SetValue(l, e, i, text, AutoSaveStage: false);
			}
		}
		if (bTranslateDesc)
		{
			bool flag = MattersListsFast.Contains(l);
			GC.KeepAlive(this);
			if (flag)
			{
				int num = Lists[l].getid(e);
				GC.KeepAlive(this);
				int id = num;
				string text3 = Descriptions.Get(num);
				if (!string.IsNullOrWhiteSpace(text3))
				{
					bool flag2 = false;
					while (!flag2)
					{
						try
						{
							if (Regex.IsMatch(text3, "\\^[A-Fa-f0-9]{6}"))
							{
								string[] array = Regex.Split(text3, "\\^[A-Fa-f0-9]{6}");
								MatchCollection matchCollection = Regex.Matches(text3, "(\\^[A-Fa-f0-9]{6})");
								StringBuilder stringBuilder = new StringBuilder(text3.Length);
								for (int j = 0; j < (nint)array.LongLength; j++)
								{
									string text4 = array[j];
									if (!string.IsNullOrWhiteSpace(text4))
									{
										text4 = UniversalTranslator.Translate(text4, from, to);
									}
									string text5 = ((j <= 0) ? "" : matchCollection[j - 1].Value);
									stringBuilder.Append(text5 + text4);
								}
								text3 = stringBuilder.ToString();
							}
							else
							{
								text3 = UniversalTranslator.Translate(text3, from, to);
							}
							flag2 = true;
						}
						catch
						{
						}
					}
					text3 = text3.Replace("\r\n", "\n");
					text3 = text3.Replace("\r", "\n");
					text3 = text3.Replace("\n", "\r\n");
					Descriptions.Change(id, text3);
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void TranslateItem(vITEMPOS item, int from, int to, [MarshalAs(UnmanagedType.U1)] bool bTranslateDesc)
	{
		TranslateItem(item.l, item.e, from, to, bTranslateDesc);
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsLocalizableField(int l, int f)
	{
		if (f < 1)
		{
			return false;
		}
		eList eList2 = Lists[l];
		if (f == eList2.IconFieldIndex)
		{
			return false;
		}
		return eList2.FieldDataTypes[f].data_type == FIELD_DATA_TYPE_ENUM.WString;
	}

	public unsafe FIELDTYPE TryToFindFieldBindedList(int l, int f, int[] TestLists, int* BindedListIndex)
	{
		if (MattersFields == null)
		{
			MattersFields = new HashSet<string>(new string[2] { "sell_to_shop_item_id", "shop_item_id" });
		}
		FIELDTYPE fIELDTYPE = FIELDTYPE.Auto;
		string text = Lists[l].elementFields[f];
		if (MattersFields.Contains(text))
		{
			GC.KeepAlive(this);
			return (FIELDTYPE)96;
		}
		*BindedListIndex = -1;
		FIELD_DATA_TYPE_ENUM data_type = Lists[l].FieldDataTypes[f].data_type;
		if (data_type == FIELD_DATA_TYPE_ENUM.Int || data_type == FIELD_DATA_TYPE_ENUM.UInt)
		{
			text = text.Replace("id_", "");
			text = text.Replace("_id", "");
			if (text.Length >= 6 && Lists[l].uListName == "NPC_ESSENCE")
			{
				int num = FindList(text.ToUpperInvariant(), 1, bStrict: true);
				if (num > -1)
				{
					*BindedListIndex = num;
					GC.KeepAlive(this);
					return (FIELDTYPE)97;
				}
			}
			bool flag = !RAE.RSGlobal.ContainsIgnoreCase(text, "addon");
			fIELDTYPE = ((TestLists == MattersLists) ? ((FIELDTYPE)96) : ((TestLists == EquipmentLists) ? ((FIELDTYPE)98) : fIELDTYPE));
			HashSet<int> hashSet = new HashSet<int>();
			int num2 = 0;
			if (0 < (nint)Lists.LongLength)
			{
				do
				{
					if ((!flag || !RAE.RSGlobal.ContainsIgnoreCase(Lists[num2].uListName, "addon")) && RAE.RSGlobal.ContainsIgnoreCase(Lists[num2].uListName, text))
					{
						hashSet.Add(num2);
					}
					num2++;
				}
				while (num2 < (nint)Lists.LongLength);
			}
			int num3 = ListCount - 1;
			int endval = ((num3 < l + 5) ? num3 : (l + 5));
			int[] other = global::RSGlobal.RSGlobal.IntArray((0 <= l - 5) ? (l - 5) : 0, endval, 1);
			hashSet.UnionWith(other);
			int endval2 = ListCount - 1;
			int[] other2 = global::RSGlobal.RSGlobal.IntArray(0, endval2, 1);
			hashSet.UnionWith(other2);
			if (flag)
			{
				hashSet.Remove(addons_l);
			}
			int[] lists = new List<int>(hashSet).ToArray();
			List<int> list = new List<int>();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num4 = 0;
			if (0 < GetItemsCount(l))
			{
				do
				{
					int valueIFast = Lists[l].GetValueIFast(num4, f);
					GC.KeepAlive(this);
					if (valueIFast >= 100)
					{
						ITEMPOS iTEMPOS;
						if (TestLists != null)
						{
							iTEMPOS = FindItemPos(TestLists, valueIFast);
							if (iTEMPOS == null)
							{
								GC.KeepAlive(this);
								return FIELDTYPE.Auto;
							}
						}
						else
						{
							iTEMPOS = FindItemPos(lists, valueIFast);
							if (iTEMPOS == null)
							{
								goto IL_03b3;
							}
						}
						list.Add(iTEMPOS.l);
						int num5 = 0;
						if (0 < ListCount)
						{
							do
							{
								if (num5 != ConversationListIndex && (!flag || !Lists[num5].uListName.Contains("ADDON")) && Lists[num5].IDs.Contains(valueIFast))
								{
									if (dictionary.ContainsKey(num5))
									{
										int value = dictionary[num5] + 1;
										dictionary[num5] = value;
									}
									else
									{
										dictionary.Add(num5, 1);
									}
								}
								num5++;
							}
							while (num5 < ListCount);
						}
					}
					goto IL_03b3;
					IL_03b3:
					num4++;
				}
				while (num4 < GetItemsCount(l));
			}
			if (TestLists != null)
			{
				GC.KeepAlive(this);
				return fIELDTYPE;
			}
			if (list.Count == 1)
			{
				fIELDTYPE = (FIELDTYPE)97;
				*BindedListIndex = list[0];
			}
			else if (list.Count > 1)
			{
				if (dictionary.Count == 0)
				{
					GC.KeepAlive(this);
					return FIELDTYPE.Auto;
				}
				int maxValueKeyInDict = global::RSGlobal.RSGlobal.GetMaxValueKeyInDict(dictionary);
				if (list.Count - dictionary[maxValueKeyInDict] > 3)
				{
					fIELDTYPE = ((Game == GAMES.PW && TryToFindFieldBindedList(l, f, EquipmentLists, BindedListIndex) == (FIELDTYPE)98) ? ((FIELDTYPE)98) : ((TryToFindFieldBindedList(l, f, MattersLists, BindedListIndex) == (FIELDTYPE)96) ? ((FIELDTYPE)96) : ((FIELDTYPE)105)));
				}
				else
				{
					fIELDTYPE = (FIELDTYPE)97;
					*BindedListIndex = maxValueKeyInDict;
				}
			}
		}
		return fIELDTYPE;
	}

	public unsafe string _GenerateFieldsBindedLists(int l, int first_f, int last_f, int* BindedListIndex)
	{
		return "";
	}

	public int FindList(string NameOrIndex, int start_l, [MarshalAs(UnmanagedType.U1)] bool bStrict)
	{
		if (string.IsNullOrWhiteSpace(NameOrIndex))
		{
			GC.KeepAlive(this);
			return -1;
		}
		start_l = ((start_l < (nint)Lists.LongLength - 1) ? start_l : 0);
		int num = get_LI(NameOrIndex);
		if (num > -1)
		{
			return num;
		}
		if (global::RSGlobal.RSGlobal.IsUIntFast(NameOrIndex))
		{
			num = global::RSGlobal.RSGlobal.UIntParseFast(NameOrIndex);
			if (num > 0 && num < ListCount)
			{
				return num;
			}
		}
		int num2 = start_l;
		eList[] lists = Lists;
		if (start_l < (nint)lists.LongLength)
		{
			do
			{
				if (!bStrict)
				{
					if (RAE.RSGlobal.ContainsIgnoreCase(lists[num2].ListName, NameOrIndex) || RAE.RSGlobal.ContainsIgnoreCase(Lists[num2].uListName, NameOrIndex))
					{
						return num2;
					}
				}
				else if (lists[num2].uListName.StartsWith(NameOrIndex, StringComparison.InvariantCultureIgnoreCase) || Lists[num2].uListName.EndsWith(NameOrIndex, StringComparison.InvariantCultureIgnoreCase))
				{
					return num2;
				}
				num2++;
				lists = Lists;
			}
			while (num2 < (nint)lists.LongLength);
		}
		GC.KeepAlive(this);
		return -1;
	}

	public int FindList(string Name)
	{
		return FindList(Name, 0, bStrict: false);
	}

	public int FindListSuperStrict(string Name, int start_l, [MarshalAs(UnmanagedType.U1)] bool bOnlyStruct)
	{
		if (string.IsNullOrWhiteSpace(Name))
		{
			GC.KeepAlive(this);
			return -1;
		}
		start_l = ((start_l < (nint)Lists.LongLength - 1) ? start_l : 0);
		int num = get_LI(Name);
		if (num > -1)
		{
			return num;
		}
		if (bOnlyStruct)
		{
			return -1;
		}
		int num2 = start_l;
		eList[] lists = Lists;
		if (start_l < (nint)lists.LongLength)
		{
			do
			{
				if (!(lists[num2].ListName == Name))
				{
					num2++;
					lists = Lists;
					continue;
				}
				return num2;
			}
			while (num2 < (nint)lists.LongLength);
		}
		GC.KeepAlive(this);
		return -1;
	}

	public int AddRange(int l, object[] itemValues, int count)
	{
		eList eList2 = Lists[l];
		int num = eList2.elementValues.Length;
		int num2 = num;
		Array.Resize(ref eList2.elementValues, num + count);
		int num3 = num2;
		object[][] elementValues = Lists[l].elementValues;
		if (num2 < (nint)elementValues.LongLength)
		{
			do
			{
				elementValues[num3] = new object[(nint)itemValues.LongLength];
				itemValues.CopyTo(Lists[l].elementValues[num3], 0);
				Lists[l].IDs.Add((int)itemValues[0]);
				ItemChanged(l, num3);
				num3++;
				elementValues = Lists[l].elementValues;
			}
			while (num3 < (nint)elementValues.LongLength);
		}
		Lists[l].bItemsOrderingChanged = true;
		FileChanged = true;
		return num2;
	}

	public void MoveItem(int l, int src_e, int dest_e)
	{
		Lists[l].MoveItem(src_e, dest_e);
		ItemsCache[l] = null;
		FileChanged = true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemExist(int l, int e)
	{
		if (l > -1 && l < ListCount && e > -1 && e < GetItemsCount(l))
		{
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemExist(ITEMPOS ip)
	{
		int num;
		if (ip != null)
		{
			int e = ip.e;
			int l = ip.l;
			if (l > -1 && l < ListCount && e > -1 && e < GetItemsCount(l))
			{
				num = 1;
				goto IL_0049;
			}
		}
		num = 0;
		goto IL_0049;
		IL_0049:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemExist(ITEMINFO info)
	{
		int num = ((info != null && IsItemExist(info.pos)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsItemsExist(int l, int[] items)
	{
		if (l >= 0 && l < ListCount && items != null)
		{
			int num = items.Length;
			if (num != 0)
			{
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						int num3 = items[num2];
						if (l > -1 && l < ListCount && num3 > -1 && num3 < GetItemsCount(l))
						{
							num2++;
							continue;
						}
						return false;
					}
					while (num2 < (nint)items.LongLength);
				}
				return true;
			}
		}
		return false;
	}

	public ListViewItem CreateListViewItem(ITEMINFO info, [MarshalAs(UnmanagedType.U1)] bool NameIsFirst)
	{
		ListViewItem listViewItem = new ListViewItem();
		if (info == null)
		{
			return listViewItem;
		}
		string text = info.NameWithSubItems();
		if (text == "")
		{
			text = "—";
		}
		listViewItem.UseItemStyleForSubItems = false;
		if (NameIsFirst)
		{
			text = "\u2005" + text;
			listViewItem.Text = text;
			string text2 = info.ID;
			vITEMPOS item = new vITEMPOS(info.pos);
			bool flag = IsItemChanged(item);
			GC.KeepAlive(this);
			if (flag)
			{
				text2 += "*";
			}
			listViewItem.SubItems.Add(text2);
			ListViewItem.ListViewSubItem listViewSubItem = listViewItem.SubItems[1];
			Color foreColor = Color.Silver;
			if (!info.bOcupiedID && !info.bHasErrors)
			{
				if (info.bHasReferences)
				{
					listViewSubItem.Font = new Font(CommonStorage.AParams.ItemsFont, FontStyle.Underline);
					listViewSubItem.Tag = true;
				}
			}
			else
			{
				foreColor = Color.Red;
				listViewSubItem.Font = new Font(CommonStorage.AParams.ItemsFont, FontStyle.Bold);
			}
			listViewSubItem.ForeColor = foreColor;
			if (Params.ShowItemsColor)
			{
				listViewItem.SubItems[0].ForeColor = info.color;
			}
			int refCount = info.RefCount;
			listViewItem.SubItems.Add(refCount.ToString());
			Color foreColor2 = ((info.RefCount <= 0) ? Color.Gray : Color.Cyan);
			listViewItem.SubItems[2].ForeColor = foreColor2;
			listViewSubItem.BackColor = info.CatColor;
			listViewSubItem.BackColor = SpecialColors.ItemDark;
		}
		else
		{
			listViewItem.Text = info.ID;
			listViewItem.SubItems.Add(text);
			Color silver = Color.Silver;
			listViewItem.SubItems[0].ForeColor = silver;
			if (Params.ShowItemsColor)
			{
				listViewItem.SubItems[1].ForeColor = info.color;
			}
			listViewItem.SubItems[0].BackColor = SpecialColors.ItemDark;
			listViewItem.SubItems[1].BackColor = SpecialColors.ItemDark;
		}
		listViewItem.Tag = info.pos;
		if (info.IsTgaIcon)
		{
			int imageIndex = Icons?.GetPckIconIndex(info.IconName) ?? 1;
			listViewItem.ImageIndex = imageIndex;
		}
		else
		{
			int imageIndex2 = Icons?.GetIconIndex(info.IconName) ?? 1;
			listViewItem.ImageIndex = imageIndex2;
		}
		GC.KeepAlive(this);
		return listViewItem;
	}

	public unsafe ListViewItem.ListViewSubItem[] GetSubItems(ListViewItem owner, ITEMPOS ip, int* icon_index)
	{
		ListViewItem.ListViewSubItem[] array = new ListViewItem.ListViewSubItem[2];
		ITEMINFO itemInfo = GetItemInfo(ip, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		if (itemInfo == null)
		{
			return array;
		}
		array[1] = new ListViewItem.ListViewSubItem(owner, itemInfo.ID);
		Color silver = Color.Silver;
		array[1].ForeColor = silver;
		array[1].BackColor = SpecialColors.ItemDark;
		array[0] = new ListViewItem.ListViewSubItem(owner, itemInfo.name);
		if (Params.ShowItemsColor)
		{
			array[0].ForeColor = itemInfo.color;
		}
		array[0].BackColor = SpecialColors.ItemDark;
		int num = itemInfo.IsTgaIcon
			? (Icons?.GetPckIconIndex(itemInfo.IconName) ?? 1)
			: (Icons?.GetIconIndex(itemInfo.IconName) ?? 1);
		*icon_index = num;
		GC.KeepAlive(this);
		return array;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsMobsList(int l)
	{
		bool result = Lists[l].uListName == "MONSTER_ESSENCE";
		GC.KeepAlive(this);
		return result;
	}

	public int GetPowerLVL(ITEMPOS ip)
	{
		int l = ip.l;
		int num = ((Game == GAMES.PW) ? Lists[l].get_fields("show_level") : Lists[l].get_fields("level"));
		int result = 0;
		if (num > 0)
		{
			int e = ip.e;
			int l2 = ip.l;
			int valueIFast = Lists[l2].GetValueIFast(e, num);
			GC.KeepAlive(this);
			result = valueIFast;
			if (Game != GAMES.PW)
			{
				result = valueIFast / 20;
			}
			result = ((result > 5) ? 5 : result);
		}
		return result;
	}

	public string GetPowerLvlPrefix(ITEMPOS ip)
	{
		string text = null;
		switch (GetPowerLVL(ip))
		{
		case 1:
			text = "♟";
			break;
		case 2:
			text = "♝";
			break;
		case 3:
			text = "♜";
			break;
		case 4:
			text = "♛";
			break;
		case 5:
			text = "♚";
			break;
		}
		if (text != null)
		{
			string text2 = "] ";
			text = string.Concat("[" + text, text2);
		}
		GC.KeepAlive(this);
		return text;
	}

	public int GetTypeID(ITEMPOS ItemPos)
	{
		int l = ItemPos.l;
		eList[] lists = Lists;
		int typeFieldIndex = lists[l].TypeFieldIndex;
		if (typeFieldIndex > 0)
		{
			int f = typeFieldIndex;
			int e = ItemPos.e;
			int num = l;
			int valueIFast = lists[num].GetValueIFast(e, f);
			GC.KeepAlive(this);
			return valueIFast;
		}
		return -1;
	}

	public int GetSubTypeID(ITEMPOS ItemPos)
	{
		int l = ItemPos.l;
		eList[] lists = Lists;
		int subTypeFieldIndex = lists[l].SubTypeFieldIndex;
		if (subTypeFieldIndex > 0)
		{
			int f = subTypeFieldIndex;
			int e = ItemPos.e;
			int num = l;
			int valueIFast = lists[num].GetValueIFast(e, f);
			GC.KeepAlive(this);
			return valueIFast;
		}
		return -1;
	}

	public int? GetTypeIdOrNull(int l, int e)
	{
		eList eList2 = Lists[l];
		int typeFieldIndex = eList2.TypeFieldIndex;
		if (typeFieldIndex > 0)
		{
			int f = typeFieldIndex;
			int valueIFast = eList2.GetValueIFast(e, f);
			GC.KeepAlive(this);
			int? result = valueIFast;
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return null;
	}

	public int? GetSubTypeIdOrNull(int l, int e)
	{
		eList eList2 = Lists[l];
		int subTypeFieldIndex = eList2.SubTypeFieldIndex;
		if (subTypeFieldIndex > 0)
		{
			int f = subTypeFieldIndex;
			int valueIFast = eList2.GetValueIFast(e, f);
			GC.KeepAlive(this);
			int? result = valueIFast;
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return null;
	}

	public unsafe int SortRecipes(ITEMPOS ip, int TabFieldIndex, int LastIndex)
	{
		List<int> list = null;
		List<ITEMPOS> list2 = null;
		Dictionary<int, List<int>> uniqueTypesBase = null;
		list = new List<int>();
		list2 = new List<ITEMPOS>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		int[,] array = new int[8, 4];
		int num = 0;
		int num2 = TabFieldIndex;
		if (TabFieldIndex <= LastIndex)
		{
			do
			{
				if (GetFieldLists(ip.l, ip.e, num2)[0] == get_LI("RECIPE_ESSENCE"))
				{
					int num3 = num % 8;
					int num4 = num / 8;
					num++;
					array[num3, num4] = num2;
					int e = ip.e;
					int l = ip.l;
					int valueIFast = Lists[l].GetValueIFast(e, num2);
					GC.KeepAlive(this);
					int num5 = get_LI("RECIPE_ESSENCE");
					ITEMPOS iTEMPOS = null;
					int num6 = FindItemIndexByID(num5, valueIFast);
					if (num6 > -1)
					{
						iTEMPOS = new ITEMPOS(num5, num6);
					}
					if (iTEMPOS != null)
					{
						int l2 = iTEMPOS.l;
						ITEMPOS iTEMPOS2 = FindItemPos(iTEMPOS, Lists[l2].get_fields("targets_1_id_to_make"));
						if (iTEMPOS2 != null)
						{
							list.Add(valueIFast);
							list2.Add(iTEMPOS2);
							list3.Add(iTEMPOS2.l);
						}
					}
					Lists[ip.l].elementValues[ip.e][num2] = 0;
				}
				num2++;
			}
			while (num2 <= LastIndex);
		}
		if (list2.Count == 0)
		{
			GC.KeepAlive(this);
			return 0;
		}
		RECIPES_SORT_TYPE rECIPES_SORT_TYPE = RECIPES_SORT_TYPE.BY_ID;
		int maxFrequentValue = global::RSGlobal.RSGlobal.GetMaxFrequentValue(list3);
		int num7 = global::RSGlobal.RSGlobal.CountInList(list3, maxFrequentValue);
		int num8 = (int)((double)list3.Count * 0.2 + 1.0);
		if (list3.Count - num7 < num8)
		{
			eList eList2 = Lists[maxFrequentValue];
			if (eList2.TypeFieldIndex > 0)
			{
				rECIPES_SORT_TYPE = RECIPES_SORT_TYPE.BY_TYPE;
				if (eList2.SubTypeFieldIndex > 0)
				{
					List<ITEMPOS>.Enumerator enumerator = list2.GetEnumerator();
					if (enumerator.MoveNext())
					{
						do
						{
							ITEMPOS current = enumerator.Current;
							if (current.l == maxFrequentValue)
							{
								list4.Add(GetTypeID(current));
							}
						}
						while (enumerator.MoveNext());
					}
					int maxFrequentValue2 = global::RSGlobal.RSGlobal.GetMaxFrequentValue(list4);
					int num9 = global::RSGlobal.RSGlobal.CountInList(list4, maxFrequentValue2);
					int num10 = (int)((double)list4.Count * 0.2 + 1.0);
					if (list4.Count - num9 < num10)
					{
						rECIPES_SORT_TYPE = RECIPES_SORT_TYPE.BY_SUBTYPE;
					}
					else if (maxFrequentValue == get_LI("ARMOR_ESSENCE") || maxFrequentValue == get_LI("NEW_ARMOR_ESSENCE"))
					{
						rECIPES_SORT_TYPE = RECIPES_SORT_TYPE.AUTO_ARMOR;
					}
				}
			}
		}
		uniqueTypesBase = null;
		RecipesSorter_SortItems(&list, &list2, &uniqueTypesBase, rECIPES_SORT_TYPE, maxFrequentValue);
		int num11 = 0;
		int num12 = 0;
		int num13 = 0;
		int num14 = 0;
		int num15 = 0;
		if (0 < list.Count)
		{
			int num16 = 8;
			do
			{
				int num17 = 8;
				if (num11 < 8)
				{
					num17 = num16;
				}
				int num18 = 4;
				if (list2[num15] != null)
				{
					int typeID = GetTypeID(list2[num15]);
					int subTypeID = GetSubTypeID(list2[num15]);
					switch (rECIPES_SORT_TYPE)
					{
					case RECIPES_SORT_TYPE.BY_ID:
						num17 = num15 % 8 + 1;
						num18 = num15 / 8 + 1;
						break;
					case RECIPES_SORT_TYPE.BY_TYPE:
						typeID = ((list2[num15].l != maxFrequentValue) ? (-1) : typeID);
						if (!RecipesSorter_GetCell(uniqueTypesBase, list[num15], typeID, &num17, &num18))
						{
							num11++;
							num16--;
						}
						break;
					case RECIPES_SORT_TYPE.BY_SUBTYPE:
						subTypeID = ((list2[num15].l != maxFrequentValue) ? (-1) : subTypeID);
						if (!RecipesSorter_GetCell(uniqueTypesBase, list[num15], subTypeID, &num17, &num18))
						{
							num11++;
							num16--;
						}
						break;
					case RECIPES_SORT_TYPE.AUTO_ARMOR:
						if (!RecipesSorter_GetEquipCell(typeID, subTypeID, &num17, &num18, &num12, &num13, &num14, ip, array))
						{
							num11++;
							num16--;
						}
						break;
					}
				}
				else
				{
					num11++;
					num16--;
				}
				int num19 = num17;
				if (num17 > 8)
				{
					num17 = 8;
				}
				if (num18 > 4)
				{
					num18 = 4;
				}
				if (!RecipesSorter_IsCellEmpty(num18, num17, ip, array))
				{
					num17 = ((num11 < 8) ? num16 : 8);
					num18 = 4;
					if (!RecipesSorter_IsCellEmpty(4, num17, ip, array))
					{
						num17 = num19;
						RecipesSorter_FindEmtyCell(&num18, &num17, ip, array);
					}
				}
				int num20 = array[num17 - 1, num18 - 1];
				Lists[ip.l].elementValues[ip.e][num20] = list[num15];
				num15++;
			}
			while (num15 < list.Count);
			if (num11 != 0)
			{
				return (num11 < 8) ? 2 : 3;
			}
		}
		GC.KeepAlive(this);
		return 1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool RecipesSorter_IsCellEmpty(int row, int column, ITEMPOS ip, int[,] fields_indices)
	{
		int num = fields_indices[column - 1, row - 1];
		return (int)Lists[ip.l].elementValues[ip.e][num] == 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool RecipesSorter_FindEmtyCell(int* row, int* column, ITEMPOS ip, int[,] fields_indices)
	{
		int num = 0;
		bool result = false;
		int num2 = *column;
		if (num2 <= 8)
		{
			do
			{
				int num3 = 1;
				while (!RecipesSorter_IsCellEmpty(num3, num2, ip, fields_indices))
				{
					num3++;
					if (num3 <= 4)
					{
						continue;
					}
					goto IL_0054;
				}
				*row = num3;
				*column = num2;
				result = true;
				break;
				IL_0054:
				num2 = ((num2 == 8) ? 1 : num2);
				num++;
				if (num == 8)
				{
					break;
				}
				num2++;
			}
			while (num2 <= 8);
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool RecipesSorter_GetCell(Dictionary<int, List<int>> UniqueTypesBase, int item_id, int type, int* column, int* row)
	{
		if ((*row = new List<int>(UniqueTypesBase.Keys).IndexOf(type) + 1) > 0)
		{
			if ((*column = UniqueTypesBase[type].IndexOf(item_id) + 1) <= 8)
			{
				GC.KeepAlive(this);
				return true;
			}
			*column = 0;
		}
		Dictionary<int, List<int>>.Enumerator enumerator = UniqueTypesBase.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				if (((KeyValuePair<int, List<int>>)(object)valueType).Value.Count < 8)
				{
					((KeyValuePair<int, List<int>>)(object)valueType).Value.Add(item_id);
					*column = ((KeyValuePair<int, List<int>>)(object)valueType).Value.Count;
					*row = new List<int>(UniqueTypesBase.Keys).IndexOf(((KeyValuePair<int, List<int>>)(object)valueType).Key) + 1;
					break;
				}
			}
			while (enumerator.MoveNext());
		}
		if (*column == 0)
		{
			*column = 8;
			*row = 4;
		}
		GC.KeepAlive(this);
		return false;
	}

	public unsafe void RecipesSorter_SortItems(List<int>* recipes_ids, List<ITEMPOS>* Items, Dictionary<int, List<int>>* UniqueTypesBase, RECIPES_SORT_TYPE sort_type, int l)
	{
		List<int> list = new List<int>(recipes_ids->Count);
		List<ITEMPOS> list2 = new List<ITEMPOS>(Items->Count);
		Unsafe.Write(UniqueTypesBase, new Dictionary<int, List<int>>());
		switch (sort_type)
		{
		case RECIPES_SORT_TYPE.BY_ID:
		{
			int num8 = 0;
			if (0 >= Items->Count)
			{
				break;
			}
			do
			{
				int num9 = -1;
				int index4 = 0;
				int num10 = 0;
				if (0 < Items->Count)
				{
					do
					{
						if ((*Items)[num10] != null && (getid((*Items)[num10]) < num9 || num9 == -1))
						{
							index4 = num10;
							num9 = getid((*Items)[num10]);
						}
						num10++;
					}
					while (num10 < Items->Count);
				}
				list2.Add((*Items)[index4]);
				list.Add((*recipes_ids)[index4]);
				(*Items)[index4] = null;
				num8++;
			}
			while (num8 < Items->Count);
			break;
		}
		case RECIPES_SORT_TYPE.BY_TYPE:
		case RECIPES_SORT_TYPE.BY_SUBTYPE:
		case RECIPES_SORT_TYPE.AUTO_ARMOR:
		{
			int num = 0;
			if (0 < Items->Count)
			{
				do
				{
					list.Add(0);
					list2.Add(null);
					num++;
				}
				while (num < Items->Count);
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (0 >= Items->Count)
			{
				break;
			}
			do
			{
				if ((*Items)[num4] == null || (*Items)[num4].l == l)
				{
					int num5 = -1;
					int index = 0;
					int num6 = 0;
					if (0 < Items->Count)
					{
						do
						{
							if ((*Items)[num6] != null && (*Items)[num6].l == l)
							{
								int num7 = ((sort_type != RECIPES_SORT_TYPE.BY_SUBTYPE) ? GetTypeID((*Items)[num6]) : GetSubTypeID((*Items)[num6]));
								if (num7 < num5 || num5 == -1)
								{
									index = num6;
									num5 = num7;
								}
							}
							num6++;
						}
						while (num6 < Items->Count);
					}
					list2[num2] = (*Items)[index];
					list[num2] = (*recipes_ids)[index];
					if (!UniqueTypesBase->ContainsKey(num5) && UniqueTypesBase->Count < 4)
					{
						UniqueTypesBase->Add(num5, new List<int>());
					}
					if (UniqueTypesBase->ContainsKey(num5))
					{
						List<int> list3 = *recipes_ids;
						(*UniqueTypesBase)[num5].Add(list3[index]);
					}
					(*Items)[index] = null;
					num2++;
				}
				else
				{
					num3++;
					List<ITEMPOS> list4 = *Items;
					int index2 = Items->Count - num3;
					list2[index2] = list4[num4];
					List<int> list5 = *recipes_ids;
					int index3 = Items->Count - num3;
					list[index3] = list5[num4];
				}
				num4++;
			}
			while (num4 < Items->Count);
			break;
		}
		}
		Unsafe.Write(recipes_ids, list);
		Unsafe.Write(Items, list2);
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool RecipesSorter_GetEquipCell(int type, int subtype, int* column, int* row, int* hands_count, int* heads_count, int* mantles_count, ITEMPOS ip, int[,] fields_indices)
	{
		if (type <= 216)
		{
			if (type != 125)
			{
				if (type != 150)
				{
					if (type != 216)
					{
						goto IL_01e8;
					}
					*column = 3;
					switch (subtype)
					{
					default:
						*row = ((subtype != 219) ? 4 : 3);
						break;
					case 218:
						*row = 2;
						break;
					case 217:
						*row = 1;
						break;
					}
				}
				else
				{
					*column = 2;
					switch (subtype)
					{
					default:
						*row = ((subtype != 202) ? 4 : 3);
						break;
					case 188:
						*row = 2;
						break;
					case 163:
						*row = 1;
						break;
					}
				}
			}
			else
			{
				*column = 1;
				switch (subtype)
				{
				default:
					*row = ((subtype != 153) ? 4 : 3);
					break;
				case 140:
					*row = 2;
					break;
				case 127:
					*row = 1;
					break;
				}
			}
			goto IL_0219;
		}
		if (type != 316)
		{
			if (type == 346)
			{
				*column = 4;
				(*hands_count)++;
				int num = *hands_count;
				if (subtype != 347)
				{
					if (subtype == 356)
					{
						int num2 = ((num > 3) ? num : 3);
						*row = num2;
						goto IL_0204;
					}
					*row = ((subtype != 2875) ? 4 : 2);
				}
				else
				{
					*row = 1;
				}
				goto IL_0219;
			}
			if (type != 369)
			{
				goto IL_01e8;
			}
			*column = 8;
			(*mantles_count)++;
			int num3 = *mantles_count;
			*row = num3;
		}
		else
		{
			*column = 7;
			(*heads_count)++;
			int num4 = *heads_count;
			switch (subtype)
			{
			default:
				*row = num4;
				break;
			case 318:
			{
				int num6 = (RecipesSorter_IsCellEmpty(1, *column, ip, fields_indices) ? 1 : (*heads_count));
				*row = num6;
				break;
			}
			case 317:
			{
				int num5 = ((!RecipesSorter_IsCellEmpty(2, *column, ip, fields_indices)) ? (*heads_count) : 2);
				*row = num5;
				break;
			}
			}
		}
		goto IL_0204;
		IL_0204:
		if (*row > 4)
		{
			*row = 4;
		}
		goto IL_0219;
		IL_0219:
		if (!RecipesSorter_IsCellEmpty(*row, *column, ip, fields_indices))
		{
			RecipesSorter_FindEmtyCell(row, column, ip, fields_indices);
		}
		return true;
		IL_01e8:
		return false;
	}

	public ITEMPOS GenerateRecipeResult(ITEMPOS RecipePos, ref int result_f, [MarshalAs(UnmanagedType.U1)] bool bRandomItem)
	{
		List<int> list = null;
		list = new List<int>();
		TryGetSimilarFields(RecipePos.l, "targets_1_id_to_make", ref list);
		List<int> list2 = new List<int>(list.Count);
		List<float> list3 = new List<float>(list.Count);
		float num = 0f;
		int num2 = 0;
		if (0 < list.Count)
		{
			do
			{
				int f = list[num2];
				int valueI = GetValueI(RecipePos, f);
				float valueF = GetValueF(RecipePos, $"targets_{num2 + 1}_probability");
				list2.Add(valueI);
				list3.Add(valueF);
				num = (float)((double)valueF + (double)num);
				num2++;
			}
			while (num2 < list.Count);
		}
		if (list2.Count == 0)
		{
			GC.KeepAlive(this);
			return null;
		}
		if (list3.Sum() < 0f)
		{
			GC.KeepAlive(this);
			return null;
		}
		int num4;
		if (bRandomItem && Math.Abs((float)(1.0 - (double)num)) < 0.01f)
		{
			int num3 = 0;
			if (!TestProbability(list3[0]))
			{
				do
				{
					num3++;
					num3 = ((num3 != list.Count) ? num3 : 0);
				}
				while (!TestProbability(list3[num3]));
			}
			num4 = num3;
		}
		else
		{
			num4 = global::RSGlobal.RSGlobal.GetMaxValueIndex(list3.ToArray());
			if (list2[num4] == 0)
			{
				int num5 = 0;
				if (0 < list2.Count)
				{
					do
					{
						if (list2[num5] <= 0)
						{
							num5++;
							continue;
						}
						num4 = num5;
						break;
					}
					while (num5 < list2.Count);
				}
				num4 = ((list2[num4] != 0) ? num4 : 0);
			}
		}
		int id = list2[num4];
		result_f = list[num4];
		GC.KeepAlive(this);
		return FindItemPos(MattersLists, id);
	}

	public Color GetDyeColor(ITEMPOS ItemPos)
	{
		Color result = global::RSGlobal.RSGlobal.ColorFromHSV(new HSV
		{
			Hue = GetMinMaxRangeF(ItemPos, "h_min", "h_max"),
			Saturation = GetMinMaxRangeF(ItemPos, "s_min", "s_max"),
			Brightness = GetMinMaxRangeF(ItemPos, "v_min", "v_max")
		});
		GC.KeepAlive(this);
		return result;
	}

	public static object[] ConvertItem(eList DestList, string[] SourceFields, string[] SourceTypes, object[] item, [MarshalAs(UnmanagedType.U1)] bool IsDifferentList, HashSet<int> AddonIDs)
	{
		string[] elementFields = DestList.elementFields;
		string[] elementTypes = DestList.elementTypes;
		if (RAE.RSGlobal.IsArraysEquals(elementFields, SourceFields))
		{
			return global::RSGlobal.RSGlobal.CloneArray(item);
		}
		object[] defaultItem = GetDefaultItem(DestList);
		for (int i = 0; i < (nint)elementFields.LongLength; i++)
		{
			string text = elementFields[i];
			int num = Array.IndexOf(SourceFields, text);
			if (num <= -1)
			{
				continue;
			}
			if (IsDifferentList)
			{
				switch (text)
				{
				case "id_type":
				case "id_major_type":
				case "id_sub_type":
					continue;
				}
			}
			if (SourceTypes[num] == elementTypes[i])
			{
				defaultItem[i] = item[num];
			}
			else
			{
				try
				{
					string value = eList.GetValue(item[num], SourceTypes[num], roundTrip: true);
					defaultItem[i] = DeserializeValue(value, elementTypes[i]);
				}
				catch (Exception ex)
				{
					object[] vars = new object[2] { text, ex.Message };
					CStorage.Alert(946, vars);
				}
			}
			if (DestList.Game != GAMES.PW || i < 0)
			{
				continue;
			}
			FIELDTYPE[] fieldtypes = DestList.fieldtypes;
			if (fieldtypes == null)
			{
				continue;
			}
			FIELDTYPE fIELDTYPE = fieldtypes[i];
			if (fIELDTYPE == (FIELDTYPE)87)
			{
				uint num2 = ((!(defaultItem[i].GetType() == typeof(int))) ? ((uint)defaultItem[i]) : ((uint)(int)defaultItem[i]));
				if ((int)num2 > 0 && !AddonIDs.Contains((int)num2))
				{
					defaultItem[i] = eList.i0;
				}
			}
		}
		int num3 = (int)((nint)defaultItem.LongLength - 1);
		defaultItem[num3] = new object();
		return defaultItem;
	}

	public static object[] ConvertItem(eList SourceList, eList DestList, object[] item, HashSet<int> AddonIDs)
	{
		string[] elementTypes = SourceList.elementTypes;
		string[] elementFields = SourceList.elementFields;
		return ConvertItem(DestList, elementFields, elementTypes, item, SourceList.uListName != DestList.uListName, AddonIDs);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsConvertable(eList DestList, string[] SourceFields, string[] SourceTypes)
	{
		string[] elementFields = DestList.elementFields;
		int num = 0;
		int num2 = 0;
		if (0 < (nint)elementFields.LongLength)
		{
			do
			{
				string value = elementFields[num2];
				if (Array.IndexOf(SourceFields, value) > -1)
				{
					num++;
				}
				num2++;
			}
			while (num2 < (nint)elementFields.LongLength);
		}
		return (double)num / (double)Math.Max(SourceFields.Length, elementFields.Length) >= 0.7;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsConvertable(eList SourceList, eList DestList)
	{
		return IsConvertable(DestList, SourceList.elementFields, SourceList.elementTypes);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsConvertable(RAE_DATA_LIST rdata, int l)
	{
		if (l < 0)
		{
			return false;
		}
		if (Lists[l].uListName == rdata.ListName)
		{
			GC.KeepAlive(this);
			return false;
		}
		bool result = IsConvertable(Lists[l], rdata.elementFields, rdata.elementTypes);
		GC.KeepAlive(this);
		return result;
	}

	public void SaveConfig(string ConfigFile)
	{
	}

	public void SaveConfig()
	{
	}

	public static int GetListSize(int l, eList List, BinaryReader br, GAMES Game, int Version, int ConversationListIndex, [MarshalAs(UnmanagedType.U1)] bool autoSkip, [MarshalAs(UnmanagedType.U1)] bool domesticPW, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		long position = br.BaseStream.Position;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		byte[] array = AutoDetectOffset(br, Game, (short)Version, l, List, domesticPW);
		bool flag = eList.IsElementsPacked(Game, Version);
		if (array != null)
		{
			num = array.Length;
			if (num == 4 && (Game == GAMES.FW || Game == GAMES.JD))
			{
				num3 = BitConverter.ToInt32(array, 0);
			}
		}
		byte b = (byte)((l != ConversationListIndex) ? 1u : 0u);
		bool flag2 = b != 0;
		if (b != 0)
		{
			if (flag)
			{
				br.ReadInt32();
				br.ReadInt32();
				int num4 = br.ReadInt32();
				num2 = br.ReadInt32() * num4;
				num += 12;
			}
			else
			{
				if (Game == GAMES.PW && Version >= 191)
				{
					int num5 = ((Version == 1488 || Version >= 30000) ? 1 : 0);
					if ((byte)num5 == 0)
					{
						br.ReadInt32();
						int num6 = br.ReadInt32();
						int num7 = br.ReadInt32();
						if (num6 > 0)
						{
							num2 = num6 * num7;
						}
						num += 8;
						goto IL_01dd;
					}
				}
				int num8 = br.ReadInt32();
				if (num8 > 0)
				{
					int listItemSize = eList.GetListItemSize(List);
					num2 = listItemSize * num8;
					if (num3 > 0 && listItemSize != num3)
					{
						int num9 = num3 - listItemSize;
						object[] array2 = new object[6] { l, List.uListName, listItemSize, num3, num9, null };
						int num10 = Math.Abs(num9) / 4;
						array2[5] = num10;
						TextStorage.TEXTS.ThrowEcxeptionT(858, array2);
					}
				}
			}
		}
		else
		{
			num2 = eList.GetConversationListLength(br);
		}
		goto IL_01dd;
		IL_01dd:
		if (autoSkip)
		{
			br.BaseStream.Position += num2;
		}
		else
		{
			br.BaseStream.Position = position;
		}
		int num11 = (flag2 ? 4 : 0) + num2 + num;
		if (num11 < 0)
		{
			string text = "  ListIndex: ";
			throw new ApplicationException(string.Concat(string.Concat("Incorrect list size: " + num11, text), l));
		}
		return num11;
	}

	public int GetListSize(int l, BinaryReader br, [MarshalAs(UnmanagedType.U1)] bool autoSkip, [MarshalAs(UnmanagedType.U1)] bool domesticPW, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		int listSize = GetListSize(l, Lists[l], br, Game, Version, ConversationListIndex, autoSkip, domesticPW, isFirstItems);
		GC.KeepAlive(this);
		return listSize;
	}

	public int GetListItemSize(int l)
	{
		int listItemSize = eList.GetListItemSize(Lists[l], skipStrings: false);
		GC.KeepAlive(this);
		return listItemSize;
	}

	public float GetValueByFieldNameF(ITEMPOS ItemPos, string FieldName, float DefaultValueIfFieldDontExists)
	{
		object valueO = GetValueO(ItemPos, FieldName);
		if (valueO != null)
		{
			return (float)valueO;
		}
		if (DefaultValueIfFieldDontExists != -1f)
		{
			return DefaultValueIfFieldDontExists;
		}
		object[] vars = new object[1] { FieldName };
		TextStorage.TEXTS.ThrowEcxeptionT(547, vars);
		GC.KeepAlive(this);
		return 0f;
	}

	public float GetValueByFieldNameF(ITEMPOS ItemPos, string FieldName)
	{
		return GetValueByFieldNameF(ItemPos, FieldName, -1f);
	}

	public int GetValueByFieldNameI(ITEMPOS ItemPos, string FieldName, int DefaultValueIfFieldDontExists)
	{
		object valueO = GetValueO(ItemPos, FieldName);
		if (valueO != null)
		{
			if (valueO.GetType() == typeof(int))
			{
				GC.KeepAlive(this);
				return (int)valueO;
			}
			return (int)(uint)valueO;
		}
		if (DefaultValueIfFieldDontExists != -1)
		{
			return DefaultValueIfFieldDontExists;
		}
		object[] vars = new object[1] { FieldName };
		TextStorage.TEXTS.ThrowEcxeptionT(547, vars);
		GC.KeepAlive(this);
		return 0;
	}

	public int GetValueByFieldNameI(ITEMPOS ItemPos, string FieldName)
	{
		return GetValueByFieldNameI(ItemPos, FieldName, -1);
	}

	public FIELDPOS FindFieldPos(ITEMPOS ItemPos, string FieldUName)
	{
		int num = Lists[ItemPos.l].get_fields(FieldUName);
		if (num > -1)
		{
			GC.KeepAlive(this);
			return new FIELDPOS(ItemPos, num);
		}
		return null;
	}

	public static GAMES DetectGame(short Version, short Signature, uint TimeStamp)
	{
		if (Signature != 12288 && Signature != 8192)
		{
			int num = ((Version == 1488 || Version >= 30000) ? 1 : 0);
			if ((byte)num == 0)
			{
				if (Signature == 0)
				{
					if (Version > 900)
					{
						return GAMES.ROG;
					}
					return (Version > 500) ? GAMES.TOS : GAMES.SW;
				}
				if (TimeStamp != 1298874673 && TimeStamp != 1482259767)
				{
					if (Version > 300)
					{
						return GAMES.FW;
					}
					if (Version == 136 && TimeStamp != 1246505186)
					{
						return GAMES.ESO;
					}
					return GAMES.JD;
				}
				return GAMES.Chibi;
			}
		}
		return GAMES.PW;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsGameAccepted()
	{
		LICENSE_INFO.LICENSES licenses = License.Licenses;
		switch (Game)
		{
		case GAMES.PW:
		{
			int num2 = ((licenses.PW.Elements || licenses.PW.GShop || licenses.PW.AI) ? 1 : 0);
			return (byte)num2 != 0;
		}
		case GAMES.FW:
		{
			int num = ((licenses.FW.Elements || licenses.FW.GShop || licenses.FW.NPCGen) ? 1 : 0);
			return (byte)num != 0;
		}
		case GAMES.JD:
			return licenses.JD.Elements;
		case GAMES.ESO:
			return licenses.ESO;
		case GAMES.Chibi:
			return licenses.Chibi;
		case GAMES.SW:
			return licenses.SW;
		default:
			return false;
		case GAMES.ROG:
			return licenses.ttcz;
		case GAMES.TOS:
			return licenses.TOS;
		}
	}

	public string FindConfig()
	{
		int num = Version;
		string path;
		if (Game != GAMES.Chibi)
		{
			string text = "\\configs\\";
			string gamePrefix = GamePrefix;
			string text2 = "\\Configs\\";
			path = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text);
		}
		else
		{
			string text3 = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			string text4 = "\\Configs\\";
			path = string.Concat(Application.StartupPath + text4, text3);
		}
		string text5 = ".*cfg*";
		uint timeStamp = TimeStamp;
		string text6 = "_";
		string[] files = Directory.GetFiles(path, string.Concat(string.Concat(string.Concat(string.Concat(GamePrefix + "_*_v", num), text6), timeStamp), text5));
		if (files == null || files.Length == 0)
		{
			num = Version;
			if (num > 0)
			{
				do
				{
					if (!domesticPW)
					{
						string text7 = ".*cfg*";
						files = Directory.GetFiles(path, string.Concat(string.Concat(GamePrefix + "_*_v", num), text7));
					}
					else
					{
						string text8 = ".*cfg*";
						files = Directory.GetFiles(path, string.Concat(string.Concat(GamePrefix + "_*p2p*_v", num), text8));
					}
					if ((nint)files.LongLength > 0)
					{
						break;
					}
					num--;
				}
				while (num > 0);
			}
		}
		int num2 = ((num < Version) ? 1 : 0);
		unkVersion = (byte)num2 != 0;
		if (files != null && files.Length != 0)
		{
			return files[0];
		}
		return null;
	}

	private CONFIG_LOADING_STATUS LoadConfigOnline(BinaryReader elements_br)
	{
		HttpWebRequest httpWebRequest = null;
		string text = null;
		try
		{
			string text2 = null;
			string text3 = null;
			int num = -1;
			byte[] array = null;
			if (elements_br != null)
			{
				text2 = RAE.RSGlobal.GetPSByKeyE("mCjsVxvB");
				num = global::RSGlobal.RSGlobal.UIntParseFast(RAE.RSGlobal.GetPSByKeyE("AdmhbZEm"));
				License.GenerateNonce();
				byte[] smap_b = License.smap_b;
				array = RAE.RSGlobal.MapEncrypt(elements_br.ReadBytes(num), smap_b);
				int configIndex = ConfigIndex;
				string text4 = "\n";
				text3 = string.Concat(Convert.ToBase64String(array) + text4, configIndex.ToString());
				GamePrefix = "auto";
			}
			else
			{
				text2 = "gcf";
				int configIndex2 = ConfigIndex;
				uint timeStamp = TimeStamp;
				short signature = Signature;
				short version = Version;
				string text5 = "\n";
				string text6 = "\n";
				string text7 = "\n";
				text3 = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(version + text7, signature.ToString()), text6), timeStamp.ToString()), text5), configIndex2.ToString());
			}
			string sLang = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			string gamePrefix = GamePrefix;
			httpWebRequest = License.GenerateRequest(text2, gamePrefix, sLang, text3, UseBetaUpdateChannel: false);
			if (httpWebRequest == null)
			{
				sharedException = new ApplicationException("webRequest is null");
				return (CONFIG_LOADING_STATUS)8;
			}
			text = null;
			HttpWebResponse webResponseOrNull = License.GetWebResponseOrNull(ref httpWebRequest, ref text, autoRetry: false);
			if (webResponseOrNull == null)
			{
				sharedException = new ApplicationException(text);
				return (CONFIG_LOADING_STATUS)8;
			}
			Stream responseStream = webResponseOrNull.GetResponseStream();
			byte[] array2 = new byte[8024];
			byte[] array3 = new byte[131072];
			int num2 = 0;
			int num3 = 0;
			do
			{
				num3 = responseStream.Read(array2, 0, array2.Length);
				if (num3 != 0)
				{
					array2.CopyTo(array3, num2);
					num2 = num3 + num2;
				}
			}
			while (num3 > 0);
			webResponseOrNull.Close();
			int num4 = ((num2 <= 0) ? 3 : array3[0]);
			int num5 = num4;
			if (num4 > 8 && num4 != 254 && num4 != 255)
			{
				num5 = 3;
				goto IL_0414;
			}
			if (num4 != 0)
			{
				if (num4 != 1)
				{
					goto IL_0414;
				}
				unkVersion = true;
			}
			else
			{
				unkVersion = false;
			}
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(array3));
			binaryReader.ReadByte();
			if (elements_br != null)
			{
				if (binaryReader.ReadByte() != 0)
				{
					int count = binaryReader.ReadInt32();
					License.UpdateLicense(binaryReader.ReadBytes(count));
				}
				GamePrefix = RAE.RSGlobal.GetGamePrefix(Game = (GAMES)binaryReader.ReadByte());
				Version = (short)binaryReader.ReadInt32();
				short num6 = (Signature = (short)binaryReader.ReadInt32());
				int num7 = ((Game == GAMES.PW && num6 == 8192) ? 1 : 0);
				domesticPW = (byte)num7 != 0;
				TimeStamp = binaryReader.ReadUInt32();
				if (Game == GAMES.PW && Version <= 7)
				{
					elements_br.BaseStream.Position = 4L;
				}
			}
			if (Game == GAMES.PW)
			{
				short version2 = Version;
				if (version2 >= 191)
				{
					int num8 = version2;
					int num9 = ((num8 == 1488 || num8 >= 30000) ? 1 : 0);
					if ((byte)num9 == 0)
					{
						goto IL_04b8;
					}
				}
				if (elements_br != null)
				{
					if (elements_br.ReadUInt32() > 30000)
					{
						binaryReader.Close();
						return (CONFIG_LOADING_STATUS)4;
					}
					elements_br.BaseStream.Position -= 4L;
				}
			}
			goto IL_04b8;
			IL_04b8:
			byte[] array4 = null;
			StreamReader localization_sr = null;
			StreamReader fieldTypes_sr = null;
			StreamReader extraTypes_sr = null;
			StreamReader fieldSets_sr = null;
			int num10 = binaryReader.ReadByte();
			int num11;
			if (num10 >= 1)
			{
				int count2 = binaryReader.ReadInt32();
				num11 = binaryReader.ReadInt32();
				array4 = binaryReader.ReadBytes(count2);
				localization_sr = LoadFileFromResponse(binaryReader);
				byte[] key = binaryReader.ReadBytes(4);
				int count3 = binaryReader.ReadInt32();
				fieldTypes_sr = new StreamReader(new MemoryStream(RSCompression.DecompressData(RAE.RSGlobal.MapDecrypt(binaryReader.ReadBytes(count3), key))));
				if (num10 >= 2)
				{
					extraTypes_sr = LoadFileFromResponse(binaryReader);
					fieldSets_sr = LoadFileFromResponse(binaryReader);
				}
			}
			else
			{
				int count4 = binaryReader.ReadByte();
				int count5 = binaryReader.ReadInt32();
				num11 = binaryReader.ReadInt32();
				byte[] input = binaryReader.ReadBytes(count4);
				byte[] key2 = LICENSE_INFO.SrvEncrypter.DecryptBytes(input, bBase64: true);
				byte[] input2 = binaryReader.ReadBytes(count5);
				array4 = new RSCrypt(key2).DecryptBytes(input2, bBase64: false);
			}
			if (elements_br != null)
			{
				full_signature = (int)binaryReader.ReadUInt32();
				ConfigCount = binaryReader.ReadByte();
			}
			binaryReader.Close();
			byte[] array5 = RSCompression.DecompressData(array4);
			if ((nint)array5.LongLength != num11)
			{
				return CONFIG_LOADING_STATUS.Error;
			}
			LoadConfig(new StreamReader(new MemoryStream(array5)), fieldTypes_sr, localization_sr, extraTypes_sr, fieldSets_sr, bSetMainFieldsTypes: true);
			return CONFIG_LOADING_STATUS.None;
			IL_0414:
			if ((uint)(num2 - 1) <= 18u && array3[0] == 35)
			{
				string caption = "Error";
				MessageBox.Show("Cannot load the config file. Try to reinstall the program! (perhaps bad image)", caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				RAE.RSGlobal.End("Cannot load the config file", null);
			}
			else if (num5 == 3)
			{
				int num12 = ((!License.bUseReserveServer) ? 1 : 0);
				License.bUseReserveServer = (byte)num12 != 0;
			}
			if (num5 == 2 && (nint)array3.LongLength >= 5)
			{
				Version = (short)BitConverter.ToInt32(array3, 1);
			}
			return (CONFIG_LOADING_STATUS)num5;
		}
		catch (Exception ex)
		{
			sharedException = ex;
			return CONFIG_LOADING_STATUS.Error;
		}
	}

	private StreamReader LoadFileFromResponse(BinaryReader br)
	{
		object obj = null;
		int num = br.ReadInt32();
		if (num > 0)
		{
			obj = new StreamReader(new MemoryStream(RSCompression.DecompressData(br.ReadBytes(num))));
		}
		GC.KeepAlive(this);
		return (StreamReader)obj;
	}

	private CONFIG_LOADING_STATUS LoadConfigOffline(BinaryReader br_elements)
	{
		if (br_elements != null)
		{
			full_signature = (int)br_elements.ReadUInt32();
			br_elements.BaseStream.Position = 0L;
			Version = br_elements.ReadInt16();
			Signature = br_elements.ReadInt16();
			if (Version > 7)
			{
				TimeStamp = br_elements.ReadUInt32();
				if (Version >= 350)
				{
					long position = br_elements.BaseStream.Position;
					OrgData = br_elements.ReadBytes(br_elements.ReadInt32());
					tag_name = br_elements.ReadUInt32();
					ComputerName = br_elements.ReadBytes(br_elements.ReadInt32());
					ComputerTimestamp = br_elements.ReadUInt32();
					tag_info = br_elements.ReadUInt32();
					HardInfo = br_elements.ReadBytes(br_elements.ReadInt32());
					br_elements.BaseStream.Position = position;
				}
			}
			else
			{
				TimeStamp = 0u;
			}
			GAMES gAMES = (Game = DetectGame(Version, Signature, TimeStamp));
			int num = ((gAMES == GAMES.PW && Signature == 8192) ? 1 : 0);
			domesticPW = (byte)num != 0;
			GamePrefix = RAE.RSGlobal.GetGamePrefix(gAMES);
		}
		if (!IsGameAccepted())
		{
			return (CONFIG_LOADING_STATUS)255;
		}
		if (!string.IsNullOrEmpty(ConfigFile = FindConfig()))
		{
			int startIndex = ConfigFile.Length - 1;
			string text = ConfigFile.Substring(startIndex);
			if (global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				ConfigVersion = global::RSGlobal.RSGlobal.UIntParseFast(text);
			}
			else
			{
				ConfigVersion = 1;
			}
			StreamReader localization_sr = null;
			StreamReader fieldTypes_sr = null;
			StreamReader extraTypes_sr = null;
			StreamReader fieldSets_sr = null;
			string text2 = "_types.csv";
			string gamePrefix = GamePrefix;
			string text3 = "\\";
			string text4 = "\\Configs\\";
			string path = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text4, gamePrefix), text3), gamePrefix), text2);
			string text5 = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			string text6 = ".csv";
			string text7 = "_";
			string gamePrefix2 = GamePrefix;
			string text8 = "\\";
			string text9 = "\\Configs\\";
			string path2 = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text9, gamePrefix2), text8), gamePrefix2), text7), text5), text6);
			string text10 = "\\Configs\\ExtraTypes.txt";
			string path3 = Application.StartupPath + text10;
			string text11 = "_FieldSets.csv";
			string gamePrefix3 = GamePrefix;
			string text12 = "\\";
			string text13 = "\\Configs\\";
			string path4 = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text13, gamePrefix3), text12), gamePrefix3), text11);
			if (File.Exists(path))
			{
				fieldTypes_sr = new StreamReader(path);
			}
			if (File.Exists(path2))
			{
				localization_sr = new StreamReader(path2);
			}
			if (File.Exists(path3))
			{
				extraTypes_sr = new StreamReader(path3);
			}
			if (File.Exists(path4))
			{
				fieldSets_sr = new StreamReader(path4);
			}
			LoadConfig(new StreamReader(ConfigFile), fieldTypes_sr, localization_sr, extraTypes_sr, fieldSets_sr, bSetMainFieldsTypes: true);
			return unkVersion ? CONFIG_LOADING_STATUS.Loading : CONFIG_LOADING_STATUS.None;
		}
		return CONFIG_LOADING_STATUS.Loaded;
	}

	public static void ReadListsAsync(object data)
	{
		eList[] array = null;
		object[] array2 = (object[])data;
		BinaryReader binaryReader = (BinaryReader)array2[0];
		GAMES game = (GAMES)(int)array2[1];
		short version = (short)array2[2];
		array = (eList[])array2[3];
		int conversationListIndex = (int)array2[4];
		int num = (int)array2[5];
		int num2 = (int)array2[6];
		bool flag = (bool)array2[7];
		int num3 = num;
		int num4 = num + num2;
		if (num < num4)
		{
			do
			{
				ReadList(binaryReader, game, version, num3, ref array, conversationListIndex, bReadOffset: true, flag);
				num3++;
			}
			while (num3 < num4);
		}
		binaryReader.Close();
	}

	public void ReadKnownVersion(BinaryReader br, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		int num = 0;
		eList[] lists = Lists;
		if (0 < (nint)lists.LongLength)
		{
			do
			{
				if (num != ConversationListIndex)
				{
					eList eList2 = lists[num];
					eList2.fieldtypes = new FIELDTYPE[(nint)eList2.elementFields.LongLength];
					SetFieldsTypes(num, bSetSpecilaTypes: true);
				}
				ReadList(br, Game, Version, num, ref Lists, ConversationListIndex, bReadOffset: true, domesticPW);
				num++;
				lists = Lists;
			}
			while (num < (nint)lists.LongLength);
		}
		GC.KeepAlive(this);
	}

	public static void ReadListParallelFunc(int l)
	{
		eList[] array = null;
		GAMES game = (GAMES)(int)Bridge[1];
		short version = (short)Bridge[2];
		array = (eList[])Bridge[3];
		int conversationListIndex = (int)Bridge[4];
		byte[] buffer = ((byte[][])Bridge[6])[l];
		bool flag = (bool)Bridge[7];
		MemoryStream memoryStream = new MemoryStream(buffer);
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		ReadList(binaryReader, game, version, l, ref array, conversationListIndex, bReadOffset: true, flag);
		binaryReader.Close();
		memoryStream.Close();
	}

	public void ReadKnownVersionParallel(BinaryReader br, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		eList[] lists = Lists;
		int num = lists.Length;
		ListOffsetInfo[] array = new ListOffsetInfo[num];
		byte[][] array2 = new byte[num][];
		int num2 = 0;
		if (0 < num)
		{
			ListOffsetInfo listOffsetInfo = default(ListOffsetInfo);
			do
			{
				if (num2 != ConversationListIndex)
				{
					eList eList2 = lists[num2];
					eList2.fieldtypes = new FIELDTYPE[(nint)eList2.elementFields.LongLength];
					SetFieldsTypes(num2, bSetSpecilaTypes: true);
				}
				int listSize = GetListSize(num2, br, autoSkip: false, domesticPW, isFirstItems);
				listOffsetInfo.ListOffset = (int)br.BaseStream.Position;
				listOffsetInfo.ListSize = listSize;
				array[num2] = listOffsetInfo;
				array2[num2] = br.ReadBytes(array[num2].ListSize);
				num2++;
				lists = Lists;
			}
			while (num2 < (nint)lists.LongLength);
		}
		Bridge = new object[8]
		{
			br,
			(int)Game,
			Version,
			Lists,
			ConversationListIndex,
			array,
			array2,
			domesticPW
		};
		Action<int> body = ReadListParallelFunc;
		Parallel.For(0, Lists.Length, body);
		Bridge = null;
		GC.KeepAlive(this);
	}

	public void ReadKnownVersionMultiThread(BinaryReader br, [MarshalAs(UnmanagedType.U1)] bool isFirstItems)
	{
		int num = 0;
		eList[] lists = Lists;
		if (0 < (nint)lists.LongLength)
		{
			do
			{
				if (num != ConversationListIndex)
				{
					eList eList2 = lists[num];
					eList2.fieldtypes = new FIELDTYPE[(nint)eList2.elementFields.LongLength];
					SetFieldsTypes(num, bSetSpecilaTypes: true);
				}
				num++;
				lists = Lists;
			}
			while (num < (nint)lists.LongLength);
		}
		long position = br.BaseStream.Position;
		int num2 = (int)((nint)Lists.LongLength / 3);
		int num3 = num2;
		int num4 = num2;
		int num5 = 0;
		int num6 = 0;
		if (0 < num3)
		{
			do
			{
				num5 = GetListSize(num6, br, autoSkip: true, domesticPW, isFirstItems) + num5;
				num6++;
			}
			while (num6 < num3);
		}
		int num7 = 0;
		int num8 = num3;
		if (num3 < num3 + num4)
		{
			do
			{
				num7 = GetListSize(num8, br, autoSkip: true, domesticPW, isFirstItems) + num7;
				num8++;
			}
			while (num8 < num3 + num4);
		}
		br.BaseStream.Position = position;
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(br.ReadBytes(num5)));
		Thread thread = new Thread(ReadListsAsync);
		thread.Start(new object[8]
		{
			binaryReader,
			(int)Game,
			Version,
			Lists,
			ConversationListIndex,
			0,
			num3,
			domesticPW
		});
		BinaryReader binaryReader2 = new BinaryReader(new MemoryStream(br.ReadBytes(num7)));
		Thread thread2 = new Thread(ReadListsAsync);
		thread2.Start(new object[8]
		{
			binaryReader2,
			(int)Game,
			Version,
			Lists,
			ConversationListIndex,
			num3,
			num4,
			domesticPW
		});
		int num9 = num3 + num4;
		if (num9 < (nint)Lists.LongLength)
		{
			do
			{
				ReadList(br, Game, Version, num9, ref Lists, ConversationListIndex, bReadOffset: true, domesticPW);
				num9++;
			}
			while (num9 < (nint)Lists.LongLength);
		}
		thread.Join();
		thread2.Join();
		GC.KeepAlive(this);
	}

	public void TryReadUnknownVersion(BinaryReader br)
	{
		StructChangedLists = new List<int>();
		string text = "_firstitems.data";
		string gamePrefix = GamePrefix;
		string text2 = "\\Data\\";
		string text3 = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text);
		eListCollection eListCollection2 = null;
		if (File.Exists(text3))
		{
			eListCollection2 = new eListCollection(text3, bMultithread: false, isFirstItems: true);
		}
		for (int i = 0; i < (nint)Lists.LongLength; i++)
		{
			Application.DoEvents();
			long position = br.BaseStream.Position;
			try
			{
				if (i == ConversationListIndex)
				{
					try
					{
						ReadList(br, Game, Version, i, ref Lists, ConversationListIndex, bReadOffset: true, domesticPW);
					}
					catch
					{
					}
					continue;
				}
				eList eList2;
				if (Game == GAMES.PW)
				{
					eList2 = Lists[i];
					eList eList3 = eList2;
					eList3.fieldtypes = new FIELDTYPE[(nint)eList3.elementFields.LongLength];
					SetFieldsTypes(i, bSetSpecilaTypes: true);
				}
				if (eListCollection2 != null)
				{
					if (isPacked || !TryReadListNewUnknownVersion(br, i, eListCollection2))
					{
						Lists[i].bListStructChanged = true;
						if (Game != GAMES.PW)
						{
							goto IL_01ae;
						}
						short version = Version;
						if (version >= 191)
						{
							int num = version;
							int num2 = ((num == 1488 || num >= 30000) ? 1 : 0);
							if ((byte)num2 == 0)
							{
								goto IL_01ae;
							}
						}
						ReadListUnknownVersion_old(br, i);
					}
				}
				else
				{
					ReadListUnknownVersion_old(br, i);
				}
				goto IL_01bb;
				IL_01ae:
				ReadListUnknownVersionPW191Upper(br, i);
				goto IL_01bb;
				IL_01bb:
				Lists[i].UpdateIDs();
				eList2 = Lists[i];
				FIELDTYPE[] fieldtypes = eList2.fieldtypes;
				if (fieldtypes == null || (nint)fieldtypes.LongLength != (nint)eList2.elementTypes.LongLength)
				{
					eList eList4 = eList2;
					eList4.fieldtypes = new FIELDTYPE[(nint)eList4.elementFields.LongLength];
					byte b = ((!StructChangedLists.Contains(i)) ? ((byte)1) : ((byte)0));
					SetFieldsTypes(i, b != 0);
				}
			}
			catch (Exception ex)
			{
				if (!RAE.RSGlobal.ELEMENTS_DEBUG)
				{
					object[] vars = new object[3]
					{
						i,
						br.BaseStream.Position,
						ex.Message
					};
					TextStorage.TEXTS.ShowMessage(183, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
				}
				br.BaseStream.Position = position;
				int newSize = (ListCount = i - 1);
				Array.Resize(ref Lists, newSize);
				FillListsArrays();
				bLoadedWithErrors = true;
				break;
			}
		}
	}

	public static void ReadList(BinaryReader br, GAMES Game, short Version, int l, ref eList[] Li, int ConversationListIndex, [MarshalAs(UnmanagedType.U1)] bool bReadOffset, [MarshalAs(UnmanagedType.U1)] bool domesticPW)
	{
		if (bReadOffset && Version != 32222)
		{
			Li[l].listOffsetData = AutoDetectOffset(br, Game, Version, l, Li[l], domesticPW);
		}
		eList.ReadList(br, l, ref Li, ConversationListIndex, Game, Version);
	}

	public int[] GetLists([MarshalAs(UnmanagedType.U1)] bool bIncludeConversations)
	{
		return (!bIncludeConversations) ? AllLists : AllListsAndCoversations;
	}

	public int[] GetLists(ItemType item_type)
	{
		switch (item_type)
		{
		default:
		{
			int startIndex = GamePrefix.Length + 1;
			string lIST_NAME = Enum.GetName(typeof(ItemType), item_type).Substring(startIndex);
			int[] result = INTARRFAST.SetInt(get_LI(lIST_NAME));
			GC.KeepAlive(this);
			return result;
		}
		case ItemType.NpcOrMobOrMine:
			return NpcMobMineLists;
		case ItemType.Matter:
			return MattersLists;
		case ItemType.All:
			return AllLists;
		}
	}

	public unsafe void GenerateItemOctets(ITEMPOS ItemPos, ITEMOCTETS* ItemOctets)
	{
		string text = null;
		bDontWriteOctets = false;
		ITEMDATA source = default(ITEMDATA);
		RAE.RSGlobal.ITEMDATA(&source);
		text = null;
		GenerateXML(ItemPos, 1, "", &source, ref text);
		*(int*)ItemOctets = Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref source, new IntPtr(1016)));
		((int*)ItemOctets)[1] = Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref source, new IntPtr(1008)));
		((int*)ItemOctets)[2] = Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref source, new IntPtr(1012)));
		((int*)ItemOctets)[3] = Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref source, new IntPtr(1020)));
		Unsafe.CopyBlock(ref Unsafe.AsRef<byte>((byte*)ItemOctets + 16), ref Unsafe.As<ITEMDATA, byte>(ref Unsafe.AddByteOffset(ref source, new IntPtr(1024))), (uint)Unsafe.As<ITEMDATA, int>(ref Unsafe.AddByteOffset(ref source, new IntPtr(1020))));
	}

	public unsafe ITEMOCTETS* GenerateItemOctets(ITEMOCTETS* pItemoctets_0, ITEMPOS ItemPos)
	{
		bDontWriteOctets = false;
		Unsafe.InitBlock(pItemoctets_0, 0, 1556u);
		GenerateItemOctets(ItemPos, pItemoctets_0);
		return pItemoctets_0;
	}

	public string GeneratePaintNumDesc(string sNum)
	{
		if (!string.IsNullOrWhiteSpace(sNum) && global::RSGlobal.RSGlobal.IsUIntFast(sNum))
		{
			if (sNum == "0")
			{
				string result = TextStorage.TEXTS._GetText(892, 0, null);
				GC.KeepAlive(this);
				return result;
			}
			string s = sNum.Substring(sNum.Length - 1);
			int result2 = 0;
			int.TryParse(s, out result2);
			int num = result2;
			if (sNum.Length >= 2)
			{
				string s2 = sNum.Substring(sNum.Length - 2);
				int result3 = 0;
				int.TryParse(s2, out result3);
				num = result3;
			}
			string text = ((result2 == 1) ? TextStorage.TEXTS._GetText(891, 0, null) : ((result2 == 0 || (num > 9 && num < 21) || (result2 >= 5 && result2 <= 9)) ? TextStorage.TEXTS._GetText(891, 1, null) : TextStorage.TEXTS._GetText(891, 2, null)));
			object[] vars = new object[2] { sNum, text };
			string result4 = TextStorage.TEXTS._GetText(892, 1, vars);
			GC.KeepAlive(this);
			return result4;
		}
		GC.KeepAlive(this);
		return "";
	}

	public void ResetCachedList(int l)
	{
		if (l == ConversationListIndex)
		{
			return;
		}
		switch (l)
		{
		case 8388607:
		{
			int[] mattersLists = MattersLists;
			int num = 0;
			if (0 < (nint)mattersLists.LongLength)
			{
				do
				{
					ResetCachedList(mattersLists[num]);
					num++;
				}
				while (num < (nint)mattersLists.LongLength);
			}
			break;
		}
		case 16777215:
			ResetCachedLists();
			break;
		default:
		{
			Dictionary<int, ITEMINFO> dictionary = ItemsCache[l];
			if (dictionary != null)
			{
				dictionary.Clear();
				ItemsCache[l] = null;
			}
			Lists[l].UpdateIDs();
			break;
		}
		}
		GC.KeepAlive(this);
	}

	public void ResetCachedLists()
	{
		Array itemsCache = ItemsCache;
		if (itemsCache != null)
		{
			Array.Clear(itemsCache, 0, itemsCache.Length);
		}
		ItemsCache = new Dictionary<int, ITEMINFO>[(nint)Lists.LongLength];
		int[] allLists = AllLists;
		int num = 0;
		if (0 < (nint)allLists.LongLength)
		{
			do
			{
				Lists[allLists[num]].UpdateIDs();
				num++;
			}
			while (num < (nint)allLists.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void ResetCachedItem(int l, int e)
	{
		ItemsCache[l]?.Remove(e);
		GC.KeepAlive(this);
	}

	public void SortItemsByFieldValue(int l, int[] itemsindicies, int f, [MarshalAs(UnmanagedType.U1)] bool bDesc)
	{
		object obj = null;
		string type = Lists[l].elementTypes[f];
		int num = 1;
		num = (bDesc ? (-1) : num);
		ActionsHistory.stChangeItems(l, itemsindicies, null, null, 394);
		object[] captionVars = new object[1] { GetItemID(l, itemsindicies[0]) };
		ActionsHistory.Stage.CaptionVars = captionVars;
		int num2 = 0;
		int num3 = itemsindicies.Length;
		if (0 < num3)
		{
			do
			{
				int num4 = itemsindicies[num2];
				object obj2 = null;
				int num5 = num4;
				int num6 = num2;
				if (num2 < num3)
				{
					do
					{
						int num7 = itemsindicies[num6];
						obj = null;
						if (CompareValues(obj2, l, num7, f, type, ref obj) == num || obj2 == null)
						{
							obj2 = obj;
							num5 = num7;
						}
						num6++;
					}
					while (num6 < (nint)itemsindicies.LongLength);
				}
				ItemChanged(l, num4);
				if (num4 != num5)
				{
					object[][] elementValues = Lists[l].elementValues;
					object[] array = elementValues[num4];
					elementValues[num4] = elementValues[num5];
					Lists[l].elementValues[num5] = array;
				}
				num2++;
				num3 = itemsindicies.Length;
			}
			while (num2 < num3);
		}
		ActionsHistory.Complete();
		Lists[l].UpdateIDs();
		GC.KeepAlive(this);
	}

	public int CompareValues(object val1, int l, int e, int f, string type, ref object val2)
	{
		int num = 0;
		ulong num2 = 0uL;
		ulong num3 = 0uL;
		val2 = Lists[l].elementValues[e][f];
		switch (type)
		{
		case "int":
			if (val1 != null)
			{
				num = ((int)val1).CompareTo((int)val2);
				num2 = (ulong)(int)val1;
				num3 = (ulong)(int)val2;
			}
			break;
		case "float":
			if (val1 != null)
			{
				num = ((float)val1).CompareTo((float)val2);
			}
			break;
		case "uint":
			if (val1 != null)
			{
				num = ((uint)val1).CompareTo((uint)val2);
				num2 = (uint)val1;
				num3 = (uint)val2;
			}
			break;
		case "int64":
			if (val1 != null)
			{
				num = ((long)val1).CompareTo((long)val2);
			}
			break;
		case "uint64":
			if (val1 != null)
			{
				num = ((ulong)val1).CompareTo((ulong)val2);
			}
			break;
		default:
		{
			string y = (string)(val2 = Lists[l].GetValue(e, f));
			if (val1 != null)
			{
				num = RAE.RSGlobal.StrCmpLogical((string)val1, y);
			}
			break;
		}
		}
		if ((uint)(GetFieldType(l, e, f) - 58) <= 20u && num2 != 0 && num3 != 0 && num2 != num3)
		{
			bool flag = RAE.RSGlobal.IsOneBit(num2);
			bool flag2 = RAE.RSGlobal.IsOneBit(num3);
			if (flag)
			{
				if (!flag2)
				{
					num = -1;
				}
			}
			else
			{
				num = (flag2 ? 1 : num);
			}
		}
		int result = Math.Sign(num);
		GC.KeepAlive(this);
		return result;
	}

	public void SortItemsByID(int l, int[] itemsindicies)
	{
		ActionsHistory.stChangeItems(l, itemsindicies, null, null, 394);
		object[] captionVars = new object[1] { GetItemID(l, itemsindicies[0]) };
		ActionsHistory.Stage.CaptionVars = captionVars;
		int num = 0;
		if (0 < (nint)itemsindicies.LongLength)
		{
			do
			{
				int num2 = itemsindicies[num];
				if (ItemsCache[l].ContainsKey(num2))
				{
					ItemsCache[l].Remove(num2);
				}
				int num3 = Lists[l].getid(num2);
				GC.KeepAlive(this);
				int num4 = num3;
				int num5 = num2;
				int num6 = num + 1;
				if (num + 1 < (nint)itemsindicies.LongLength)
				{
					do
					{
						int num7 = itemsindicies[num6];
						int num8 = Lists[l].getid(num7);
						GC.KeepAlive(this);
						if (num8 < num4)
						{
							num4 = num8;
							num5 = num7;
						}
						num6++;
					}
					while (num6 < (nint)itemsindicies.LongLength);
				}
				ItemChanged(l, num2);
				if (num2 != num5)
				{
					object[][] elementValues = Lists[l].elementValues;
					object[] array = elementValues[num2];
					elementValues[num2] = elementValues[num5];
					Lists[l].elementValues[num5] = array;
				}
				num++;
			}
			while (num < (nint)itemsindicies.LongLength);
		}
		ActionsHistory.Complete();
		GC.KeepAlive(this);
	}

	public void SortItemsByID_desc(int l, int[] itemsindicies)
	{
		ActionsHistory.stChangeItems(l, itemsindicies, null, null, 395);
		object[] captionVars = new object[1] { GetItemID(l, itemsindicies[0]) };
		ActionsHistory.Stage.CaptionVars = captionVars;
		int num = 0;
		if (0 < (nint)itemsindicies.LongLength)
		{
			do
			{
				int num2 = itemsindicies[num];
				if (ItemsCache[l].ContainsKey(num2))
				{
					ItemsCache[l].Remove(num2);
				}
				object obj = null;
				int num3 = 0;
				int num4 = num;
				if (num < (nint)itemsindicies.LongLength)
				{
					do
					{
						int num5 = itemsindicies[num4];
						int num6 = Lists[l].getid(num5);
						GC.KeepAlive(this);
						if (obj == null || num6 > (int)obj)
						{
							obj = num6;
							num3 = num5;
						}
						num4++;
					}
					while (num4 < (nint)itemsindicies.LongLength);
				}
				ItemChanged(l, num3);
				object[][] elementValues = Lists[l].elementValues;
				object[] array = elementValues[num2];
				elementValues[num2] = elementValues[num3];
				Lists[l].elementValues[num3] = array;
				num++;
			}
			while (num < (nint)itemsindicies.LongLength);
		}
		ActionsHistory.Complete();
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CompareWithIntOrUintValue(int val, int l, int e, int f)
	{
		string text = Lists[l].elementTypes[f];
		if (text[0] == 'i')
		{
			GC.KeepAlive(this);
			return val == (int)Lists[l].elementValues[e][f];
		}
		if (text[0] == 'u')
		{
			GC.KeepAlive(this);
			return val == (int)(uint)Lists[l].elementValues[e][f];
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsMattersField(int l, int e, int f)
	{
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		if (fieldType == (FIELDTYPE)96 || fieldType == (FIELDTYPE)98)
		{
			goto IL_0066;
		}
		if (fieldType == (FIELDTYPE)97)
		{
			int item = GetFieldLists(l, e, f)[0];
			bool flag = MattersListsFast.Contains(item);
			GC.KeepAlive(this);
			if (flag)
			{
				goto IL_0066;
			}
		}
		int num = 0;
		goto IL_005c;
		IL_005c:
		return (byte)num != 0;
		IL_0066:
		num = 1;
		goto IL_005c;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsAnyListInField(int l, int e, int f)
	{
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		int num = (((fieldType >= (FIELDTYPE)96 && fieldType <= (FIELDTYPE)105) || fieldType == (FIELDTYPE)87 || fieldType == (FIELDTYPE)86) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public static void RebuildAllConfigs(GAMES Game)
	{
		string text = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
		string text2 = "_*.udecfg";
		string text3 = "\\Configs\\";
		string[] files = Directory.GetFiles(string.Concat(Application.StartupPath + text3, text), RAE.RSGlobal.GetGamePrefix(Game) + text2);
		eListCollection eListCollection2 = new eListCollection(Game);
		int num = 0;
		if (0 >= (nint)files.LongLength)
		{
			return;
		}
		do
		{
			string path = files[num];
			eListCollection2.LoadConfig(new StreamReader(path), null, null, null, null, bSetMainFieldsTypes: false);
			if (Game == GAMES.PW)
			{
				short version = eListCollection2.Version;
				if (version <= 12)
				{
					string text4 = "uint";
					eListCollection2["NPC_ESSENCE"].elementTypes[37] = text4;
				}
				else if (version >= 136)
				{
					string text5 = "uint";
					eListCollection2["NPC_ESSENCE"].elementTypes[39] = text5;
				}
				else
				{
					string text6 = "uint";
					eListCollection2["NPC_ESSENCE"].elementTypes[38] = text6;
				}
			}
			num++;
		}
		while (num < (nint)files.LongLength);
	}

	public int[] GetProbFieldsSuite(int l, int f, ref int index)
	{
		GetProbFieldsSuites();
		if (ProbFieldsSuites.ContainsKey(l))
		{
			List<int[]>.Enumerator enumerator = ProbFieldsSuites[l].GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					int[] current = enumerator.Current;
					if ((index = Array.IndexOf(current, f)) > -1)
					{
						GC.KeepAlive(this);
						return current;
					}
				}
				while (enumerator.MoveNext());
			}
		}
		return null;
	}

	public Dictionary<int, List<int[]>> GetProbFieldsSuites()
	{
		Dictionary<int, List<int[]>> probFieldsSuites = ProbFieldsSuites;
		if (probFieldsSuites != null)
		{
			return probFieldsSuites;
		}
		ProbSuitesNames = new Dictionary<int, List<string>>();
		ProbFieldsSuites = new Dictionary<int, List<int[]>>();
		if (Game == GAMES.PW)
		{
			int num = get_LI("WEAPON_ESSENCE");
			ProbFieldsSuites.Add(num, new List<int[]>());
			List<int[]> list = ProbFieldsSuites[num];
			int endval = Lists[num].get_fields("drop_probability_socket2");
			int[] item = global::RSGlobal.RSGlobal.IntArray(Lists[num].get_fields("drop_probability_socket0"), endval, 1);
			list.Add(item);
			endval = Lists[num].get_fields("make_probability_socket2");
			item = global::RSGlobal.RSGlobal.IntArray(Lists[num].get_fields("make_probability_socket0"), endval, 1);
			list.Add(item);
			string name = "probability_addon_num3";
			if (Lists[num].get_fields("probability_addon_num5") > -1)
			{
				name = "probability_addon_num5";
			}
			else if (Lists[num].get_fields("probability_addon_num4") > -1)
			{
				name = "probability_addon_num4";
			}
			int endval2 = Lists[num].get_fields(name);
			int[] item2 = global::RSGlobal.RSGlobal.IntArray(Lists[num].get_fields("probability_addon_num0"), endval2, 1);
			list.Add(item2);
			string name2 = "addons_32_probability_addon";
			eList eList2 = Lists[num];
			string name3 = "addons_1_probability_addon";
			eList eList3 = Lists[num];
			list.Add(global::RSGlobal.RSGlobal.IntArray(eList3.get_fields(name3), eList2.get_fields(name2), 2));
			name3 = "rands_32_probability_rand";
			eList3 = Lists[num];
			name2 = "rands_1_probability_rand";
			eList2 = Lists[num];
			list.Add(global::RSGlobal.RSGlobal.IntArray(eList2.get_fields(name2), eList3.get_fields(name3), 2));
			name3 = "uniques_16_probability_unique";
			eList3 = Lists[num];
			name2 = "uniques_1_probability_unique";
			eList2 = Lists[num];
			list.Add(global::RSGlobal.RSGlobal.IntArray(eList2.get_fields(name2), eList3.get_fields(name3), 2));
			if (Lists[num].get_fields("hides_1_probability_hide") > -1)
			{
				name3 = "hides_16_probability_hide";
				eList3 = Lists[num];
				name2 = "hides_1_probability_hide";
				eList2 = Lists[num];
				list.Add(global::RSGlobal.RSGlobal.IntArray(eList2.get_fields(name2), eList3.get_fields(name3), 2));
			}
			int num2 = get_LI("ARMOR_ESSENCE");
			ProbFieldsSuites.Add(num2, new List<int[]>());
			List<int[]> list2 = ProbFieldsSuites[num2];
			int endval3 = Lists[num2].get_fields("drop_probability_socket4");
			int[] item3 = global::RSGlobal.RSGlobal.IntArray(Lists[num2].get_fields("drop_probability_socket0"), endval3, 1);
			list2.Add(item3);
			endval3 = Lists[num2].get_fields("make_probability_socket4");
			item3 = global::RSGlobal.RSGlobal.IntArray(Lists[num2].get_fields("make_probability_socket0"), endval3, 1);
			list2.Add(item3);
			string name4 = "probability_addon_num3";
			if (Lists[num2].get_fields("probability_addon_num4") > -1)
			{
				name4 = "probability_addon_num4";
			}
			endval3 = Lists[num2].get_fields(name4);
			item3 = global::RSGlobal.RSGlobal.IntArray(Lists[num2].get_fields("probability_addon_num0"), endval3, 1);
			list2.Add(item3);
			name4 = "addons_32_probability_addon";
			eList eList4 = Lists[num2];
			string name5 = "addons_1_probability_addon";
			eList eList5 = Lists[num2];
			list2.Add(global::RSGlobal.RSGlobal.IntArray(eList5.get_fields(name5), eList4.get_fields(name4), 2));
			name4 = "rands_32_probability_rand";
			eList4 = Lists[num2];
			name5 = "rands_1_probability_rand";
			eList5 = Lists[num2];
			list2.Add(global::RSGlobal.RSGlobal.IntArray(eList5.get_fields(name5), eList4.get_fields(name4), 2));
			int num3 = get_LI("DECORATION_ESSENCE");
			ProbFieldsSuites.Add(num3, new List<int[]>());
			List<int[]> list3 = ProbFieldsSuites[num3];
			name4 = "probability_addon_num3";
			if (Lists[num3].get_fields("probability_addon_num4") > -1)
			{
				name4 = "probability_addon_num4";
			}
			int endval4 = Lists[num3].get_fields(name4);
			int[] item4 = global::RSGlobal.RSGlobal.IntArray(Lists[num3].get_fields("probability_addon_num0"), endval4, 1);
			list3.Add(item4);
			name4 = "addons_32_probability_addon";
			eList eList6 = Lists[num3];
			string name6 = "addons_1_probability_addon";
			eList eList7 = Lists[num3];
			list3.Add(global::RSGlobal.RSGlobal.IntArray(eList7.get_fields(name6), eList6.get_fields(name4), 2));
			name4 = "rands_32_probability_rand";
			eList6 = Lists[num3];
			name6 = "rands_1_probability_rand";
			eList7 = Lists[num3];
			list3.Add(global::RSGlobal.RSGlobal.IntArray(eList7.get_fields(name6), eList6.get_fields(name4), 2));
			int num4 = get_LI("MONSTER_TYPE");
			ProbFieldsSuites.Add(num4, new List<int[]>());
			List<int[]> list4 = ProbFieldsSuites[num4];
			name4 = "addons_16_probability_addon";
			eList6 = Lists[num4];
			name6 = "addons_1_probability_addon";
			eList7 = Lists[num4];
			list4.Add(global::RSGlobal.RSGlobal.IntArray(eList7.get_fields(name6), eList6.get_fields(name4), 2));
			if (!ProbSuitesNames.ContainsKey(num4))
			{
				ProbSuitesNames.Add(num4, new List<string>());
			}
			name4 = TextStorage.TEXTS._GetText(781, 0, null);
			ProbSuitesNames[num4].Add(name4);
			int num5 = get_LI("MONSTER_ESSENCE");
			ProbFieldsSuites.Add(num5, new List<int[]>());
			List<int[]> list5 = ProbFieldsSuites[num5];
			name4 = "aggro_strategy_4_probability";
			eList eList8 = Lists[num5];
			string name7 = "aggro_strategy_1_probability";
			eList eList9 = Lists[num5];
			list5.Add(global::RSGlobal.RSGlobal.IntArray(eList9.get_fields(name7), eList8.get_fields(name4), 2));
			name4 = "skill_hp75_5_probability";
			eList8 = Lists[num5];
			name7 = "skill_hp75_1_probability";
			eList9 = Lists[num5];
			list5.Add(global::RSGlobal.RSGlobal.IntArray(eList9.get_fields(name7), eList8.get_fields(name4), 3));
			name4 = "skill_hp50_5_probability";
			eList8 = Lists[num5];
			name7 = "skill_hp50_1_probability";
			eList9 = Lists[num5];
			list5.Add(global::RSGlobal.RSGlobal.IntArray(eList9.get_fields(name7), eList8.get_fields(name4), 3));
			name4 = "skill_hp25_5_probability";
			eList8 = Lists[num5];
			name7 = "skill_hp25_1_probability";
			eList9 = Lists[num5];
			list5.Add(global::RSGlobal.RSGlobal.IntArray(eList9.get_fields(name7), eList8.get_fields(name4), 3));
			int endval5 = Lists[num5].get_fields("probability_drop_num3");
			int[] item5 = global::RSGlobal.RSGlobal.IntArray(Lists[num5].get_fields("probability_drop_num0"), endval5, 1);
			list5.Add(item5);
			name4 = "drop_matters_32_probability";
			eList8 = Lists[num5];
			name7 = "drop_matters_1_probability";
			eList9 = Lists[num5];
			list5.Add(global::RSGlobal.RSGlobal.IntArray(eList9.get_fields(name7), eList8.get_fields(name4), 2));
			if (Lists[num5].get_fields("drop_mines_1_probability") > -1)
			{
				name4 = "drop_mines_4_probability";
				eList8 = Lists[num5];
				name7 = "drop_mines_1_probability";
				eList9 = Lists[num5];
				list5.Add(global::RSGlobal.RSGlobal.IntArray(eList9.get_fields(name7), eList8.get_fields(name4), 3));
			}
			name4 = "targets_4_probability";
			name7 = "targets_1_probability";
			int l = get_LI("RECIPE_ESSENCE");
			AddProbFields(l, name7, name4, 2, 783, 0);
			l = get_LI("TASKDICE_ESSENCE");
			int step = ((Lists[l].get_fields("task_lists_1_id_space") > -1) ? 3 : 2);
			name4 = "task_lists_8_probability";
			if (Lists[l].get_fields("task_lists_20_probability") > -1)
			{
				name4 = "task_lists_20_probability";
			}
			AddProbFields(l, "task_lists_1_probability", name4, step, 784, 0);
			l = get_LI("MINE_ESSENCE");
			step = ((Lists[l].get_fields("materials_1_life") > -1) ? 3 : 2);
			AddProbFields(l, "materials_1_probability", "materials_16_probability", step, 785, 0);
			AddProbFields(l, "probability1", "probability2", 2, 785, 1);
			if (Version <= 12)
			{
				return ProbFieldsSuites;
			}
			string f_last = "rand_prop_10_rand_rate";
			string f_first = "rand_prop_1_rand_rate";
			l = get_LI("GOBLIN_ESSENCE");
			AddProbFields(l, f_first, f_last, 2, 786, 0);
			f_last = "addons_32_probability";
			f_first = "addons_1_probability";
			AddProbFields(get_LI("ENGRAVE_ESSENCE"), f_first, f_last, 2, 787, 1);
			f_last = "probability_addon_num_4";
			f_first = "probability_addon_num_1";
			AddProbFields(get_LI("ENGRAVE_ESSENCE"), f_first, f_last, 1, 787, 0);
			f_last = "list_256_probability";
			f_first = "list_1_probability";
			l = get_LI("POKER_DICE_ESSENCE");
			AddProbFields(l, f_first, f_last, 2, 788, 0);
			l = get_LI("RAND_SHOP_CONFIG");
			if (l < 0)
			{
				return ProbFieldsSuites;
			}
			int num6 = 2;
			num6 = ((Lists[l].get_fields("list_1_point") > -1) ? 3 : num6);
			AddProbFields(l, "list_1_probability", "list_256_probability", num6, 788, 0);
			string f_last2 = "rands_32_probability_rand";
			string f_first2 = "rands_1_probability_rand";
			l = get_LI("ASTROLABE_ESSENCE");
			AddProbFields(l, f_first2, f_last2, 3, 789, 0);
			f_last2 = "rand_skill_group_3_probability";
			f_first2 = "rand_skill_group_1_probability";
			l = get_LI("PET_EVOLVED_SKILL_RAND_CONFIG");
			AddProbFields(l, f_first2, f_last2, 31, 798, 0);
			f_last2 = "increase_probability_10";
			f_first2 = "increase_probability_1";
			l = get_LI("ASTROLABE_INC_INNER_POINT_VALUE_ESSENCE");
			AddProbFields(l, f_first2, f_last2, 1, 790, 0);
			f_last2 = "list_20_probability";
			f_first2 = "list_1_probability";
			l = get_LI("SOLO_TOWER_CHALLENGE_AWARD_PAGE_CONFIG");
			AddProbFields(l, f_first2, f_last2, 3, 791, 0);
			f_last2 = "list_100_probability";
			f_first2 = "list_1_probability";
			l = get_LI("LOTTORY_TICKET_STORAGE_CONFIG");
			AddProbFields(l, f_first2, f_last2, 4, 792, 0);
			f_last2 = "award_32_probability";
			f_first2 = "award_1_probability";
			l = get_LI("LOTTORY_TICKET_OTHER_AWARD_CONFIG");
			AddProbFields(l, f_first2, f_last2, 3, 792, 0);
			f_last2 = "enemy_32_probability";
			f_first2 = "enemy_1_probability";
			AddProbFields(get_LI("GUARDIAN_BEAST_ENTITY"), f_first2, f_last2, 2, 793, 1);
			f_last2 = "probability_element_5";
			f_first2 = "probability_element_1";
			AddProbFields(get_LI("GUARDIAN_BEAST_ENTITY"), f_first2, f_last2, 1, 793, 0);
			f_last2 = "targets_6_probability";
			f_first2 = "targets_1_probability";
			l = get_LI("EASY_PRODUCE_ITEM_ESSENCE");
			AddProbFields(l, f_first2, f_last2, 3, 783, 0);
			f_last2 = "drop_50_probability";
			f_first2 = "drop_1_probability";
			l = get_LI("DRIFT_BOTTLE_DROP_CONFIG");
			AddProbFields(l, f_first2, f_last2, 3, 792, 0);
			f_last2 = "drop_matters_32_probability";
			f_first2 = "drop_matters_1_probability";
			AddProbFields(get_LI("FACTION_INSTANCE_DROP_CONFIG"), f_first2, f_last2, 2, 794, 1);
			f_last2 = "probability_drop_num3";
			f_first2 = "probability_drop_num0";
			AddProbFields(get_LI("FACTION_INSTANCE_DROP_CONFIG"), f_first2, f_last2, 1, 794, 0);
			l = get_LI("NEW_ARMOR_ESSENCE");
			if (l > -1)
			{
				ProbFieldsSuites.Add(l, new List<int[]>());
				List<int[]> list6 = ProbFieldsSuites[l];
				int endval6 = Lists[l].get_fields("drop_probability_socket4");
				int[] item6 = global::RSGlobal.RSGlobal.IntArray(Lists[l].get_fields("drop_probability_socket0"), endval6, 1);
				list6.Add(item6);
				endval6 = Lists[l].get_fields("make_probability_socket4");
				item6 = global::RSGlobal.RSGlobal.IntArray(Lists[l].get_fields("make_probability_socket0"), endval6, 1);
				list6.Add(item6);
				string name8 = "probability_addon_num3";
				if (Lists[l].get_fields("probability_addon_num4") > -1)
				{
					name8 = "probability_addon_num4";
				}
				endval6 = Lists[l].get_fields(name8);
				item6 = global::RSGlobal.RSGlobal.IntArray(Lists[l].get_fields("probability_addon_num0"), endval6, 1);
				list6.Add(item6);
				name8 = "addons_32_probability_addon";
				eList eList10 = Lists[l];
				string name9 = "addons_1_probability_addon";
				eList eList11 = Lists[l];
				list6.Add(global::RSGlobal.RSGlobal.IntArray(eList11.get_fields(name9), eList10.get_fields(name8), 2));
				name8 = "rands_32_probability_rand";
				eList10 = Lists[l];
				name9 = "rands_1_probability_rand";
				eList11 = Lists[l];
				list6.Add(global::RSGlobal.RSGlobal.IntArray(eList11.get_fields(name9), eList10.get_fields(name8), 2));
			}
		}
		else
		{
			CreateProbFieldsAutomatically();
		}
		return ProbFieldsSuites;
	}

	public void AddProbFields(int l, int[] fields, int str_id, int str_index)
	{
		if (!ProbFieldsSuites.ContainsKey(l))
		{
			ProbFieldsSuites.Add(l, new List<int[]>());
		}
		List<int[]> list = ProbFieldsSuites[l];
		list.Add(fields);
		string item;
		if (str_id > 0)
		{
			item = TextStorage.TEXTS._GetText(str_id, str_index, null);
		}
		else
		{
			object[] array = new object[2] { list.Count, null };
			int f = fields[0];
			string text = RAE.RSGlobal.WithCapitalLetter(NamesConverter.RemoveIndices(GetFieldName(l, f)));
			GC.KeepAlive(this);
			array[1] = text;
			item = TextStorage.TEXTS._GetText(799, 0, array);
		}
		if (!ProbSuitesNames.ContainsKey(l))
		{
			ProbSuitesNames.Add(l, new List<string>());
		}
		ProbSuitesNames[l].Add(item);
		GC.KeepAlive(this);
	}

	public void AddProbFields(int l, string f_first, string f_last, int step, int str_id, int str_index)
	{
		if (l != -1 && l < ListCount)
		{
			if (Lists[l].get_fields(f_first) != -1 && Lists[l].get_fields(f_last) != -1)
			{
				eList eList2 = Lists[l];
				eList eList3 = Lists[l];
				AddProbFields(l, global::RSGlobal.RSGlobal.IntArray(eList3.get_fields(f_first), eList2.get_fields(f_last), step), str_id, str_index);
				GC.KeepAlive(this);
			}
			else
			{
				GC.KeepAlive(this);
			}
		}
	}

	public void AddProbFields(int l, string f_first, string f_last, int step)
	{
		AddProbFields(l, f_first, f_last, step, 0, 0);
	}

	public void AddProbFields(int l, string f_first, string f_last, int step, int str_id)
	{
		AddProbFields(l, f_first, f_last, step, str_id, 0);
	}

	public void AddProbFields(int l, string f_first, string f_last)
	{
		AddProbFields(l, f_first, f_last, 1, 0, 0);
	}

	public void AddProbFields(int l, int[] fields)
	{
		AddProbFields(l, fields, 0, 0);
	}

	public string GetCleanFieldName(int l, int f)
	{
		return Lists[l].elementFields[f];
	}

	public string GetRealFieldName(int l, int f)
	{
		return Lists[l].elementFields[f];
	}

	public string GetFieldName(int l, int f)
	{
		eList eList2 = Lists[l];
		bool bTranslationExist = false;
		string fieldName = eList2.GetFieldName(f, ref bTranslationExist);
		GC.KeepAlive(this);
		return fieldName;
	}

	public string GetFieldName(FIELDPOS fp)
	{
		return GetFieldName(fp.l, fp.f);
	}

	public int GetIDinField(int l, int e, int f)
	{
		int valueIFast = Lists[l].GetValueIFast(e, f);
		GC.KeepAlive(this);
		return valueIFast;
	}

	public void FixCrLfInNames()
	{
		int num = 0;
		eList[] lists = Lists;
		if (0 >= (nint)lists.LongLength)
		{
			return;
		}
		do
		{
			int num2 = 0;
			if (0 < (nint)lists[num].elementValues.LongLength)
			{
				do
				{
					string realItemName = GetRealItemName(num, num2);
					if (realItemName.Contains("\r") || realItemName.Contains("\n"))
					{
						realItemName = realItemName.Replace("\r", "");
						realItemName = realItemName.Replace("\n", "");
						SetValue(num, num2, Lists[num].NameFieldIndex, realItemName, AutoSaveStage: false);
					}
					num2++;
				}
				while (num2 < (nint)Lists[num].elementValues.LongLength);
			}
			num++;
			lists = Lists;
		}
		while (num < (nint)lists.LongLength);
	}

	public Color GetMobColor(int moblvl)
	{
		ParamsClass paramsClass = Params;
		if (paramsClass != null && !paramsClass.ShowMobsColor)
		{
			Color white = Color.White;
			GC.KeepAlive(this);
			return white;
		}
		int num = 150;
		if (paramsClass != null)
		{
			num = paramsClass.MaxMobLevel;
		}
		if (moblvl < 0)
		{
			Color red = Color.Red;
			GC.KeepAlive(this);
			return red;
		}
		moblvl = ((moblvl > num) ? num : moblvl);
		Color dynamicColor = RAE.RSGlobal.GetDynamicColor(moblvl, num, IsStrict: true);
		GC.KeepAlive(this);
		return dynamicColor;
	}

	public Color GetItemColor(int l, int e)
	{
		ParamsClass paramsClass = Params;
		if (paramsClass != null && !paramsClass.ShowItemsColor)
		{
			Color white = Color.White;
			GC.KeepAlive(this);
			return white;
		}
		if (RAE.RSGlobal.ELEMENTS_DEBUG)
		{
			Color white2 = Color.White;
			GC.KeepAlive(this);
			return white2;
		}
		Color result = Color.White;
		int num = Lists[l].getid(e);
		GC.KeepAlive(this);
		Color color;
		if (l == 0)
		{
			GAMES game = Game;
			if (game == GAMES.PW)
			{
				bool flag = Addons.IsAbility(num);
				bool flag2 = num == 2311;
				if (flag || flag2)
				{
					goto IL_024c;
				}
			}
			else if (game == GAMES.JD)
			{
				string name = "param1";
				int f = Lists[0].get_fields(name);
				if (GetFieldType(0, e, f) == (FIELDTYPE)80)
				{
					goto IL_024c;
				}
			}
			color = SpecialColors.AddonColor;
			goto IL_0247;
		}
		object tagColor_o = RSCommon.GetTagColor_o(GetRealItemName(l, e));
		if (tagColor_o != null)
		{
			result = (Color)tagColor_o;
		}
		else
		{
			bool flag3 = MattersListsFast.Contains(l);
			GC.KeepAlive(this);
			if (flag3 && IsColorExist(num))
			{
				int num2 = Colors.Colors[num];
				if (CommonStorage.AParams.colors != null)
				{
					ADDITIONAL_PARAMS aParams = CommonStorage.AParams;
					if (num2 < (nint)aParams.colors.LongLength)
					{
						result = CommonStorage.AParams.colors[num2];
					}
				}
			}
			else
			{
				switch (Game)
				{
				case GAMES.JD:
					switch (Lists[l].ListType)
					{
					case ItemType.JD_MONSTER_ESSENCE:
						result = GetMobColor(GetValueI(l, e, "level"));
						break;
					case ItemType.JD_NPC_ESSENCE:
						result = SpecialColors.NpcColorJD;
						break;
					}
					break;
				case GAMES.FW:
					result = GetItemColorFW(l, e, num);
					break;
				case GAMES.PW:
					result = GetItemColorPW(l, e, num);
					break;
				}
			}
		}
		goto IL_0255;
		IL_0247:
		result = color;
		goto IL_0255;
		IL_0255:
		return result;
		IL_024c:
		color = SpecialColors.AddonSkillColorPW;
		goto IL_0247;
	}

	public Color GetItemColor(ITEMPOS ItemPos)
	{
		return GetItemColor(ItemPos.l, ItemPos.e);
	}

	public Color GetItemColorPW(int l, int e, int id)
	{
		Color result = Color.White;
		eList eList2 = Lists[l];
		ItemType listType = eList2.ListType;
		switch (listType)
		{
		case ItemType.PW_MONSTER_ESSENCE:
		{
			int valueIFast2 = eList2.GetValueIFast(e, 15);
			GC.KeepAlive(this);
			result = GetMobColor(valueIFast2);
			break;
		}
		case ItemType.PW_NPC_ESSENCE:
			result = SpecialColors.NpcColorPW;
			break;
		case ItemType.PW_TITLE_CONFIG:
		case ItemType.PW_COMPLEX_TITLE_CONFIG:
		{
			byte[] array = (byte[])eList2.elementValues[e][4];
			if (array[0] != 0 || array[1] != 0 || array[2] != 0 || array[3] != 0)
			{
				result = Color.FromArgb(global::RSGlobal.RSGlobal.Bgab2Argb(array).ToArgb());
			}
			break;
		}
		case ItemType.PW_WEAPON_ESSENCE:
		case ItemType.PW_ARMOR_ESSENCE:
		case ItemType.PW_DECORATION_ESSENCE:
		case ItemType.PW_NEW_ARMOR_ESSENCE:
		{
			int colorFieldIndex = eList2.ColorFieldIndex;
			int valueIFast = eList2.GetValueIFast(e, colorFieldIndex);
			GC.KeepAlive(this);
			ITEMCOLORS_PW iTEMCOLORS_PW = (ITEMCOLORS_PW)valueIFast;
			if (valueIFast == 0 && GetValueF(l, e, "probability_addon_num0") < 0.3f)
			{
				iTEMCOLORS_PW = ITEMCOLORS_PW.Yellow;
				goto IL_0252;
			}
			switch (iTEMCOLORS_PW)
			{
			case ITEMCOLORS_PW.None:
				break;
			case ITEMCOLORS_PW.Green:
				goto IL_0237;
			case ITEMCOLORS_PW.Red:
				goto IL_0240;
			case ITEMCOLORS_PW.Blue:
				goto IL_0249;
			default:
				goto IL_0252;
			}
			result = Color.White;
			break;
		}
		case ItemType.PW_FACE_TEXTURE_ESSENCE:
		case ItemType.PW_FACE_SHAPE_ESSENCE:
		case ItemType.PW_FACE_EXPRESSION_ESSENCE:
		case ItemType.PW_FACE_HAIR_ESSENCE:
		case ItemType.PW_FACE_MOUSTACHE_ESSENCE:
		case ItemType.PW_COLORPICKER_ESSENCE:
		case ItemType.PW_CUSTOMIZEDATA_ESSENCE:
		case ItemType.PW_FACE_FALING_ESSENCE:
		case ItemType.PW_FASHION_ESSENCE:
		case ItemType.PW_FACE_THIRDEYE_ESSENCE:
		case ItemType.PW_FASHION2_ESSENCE:
			{
				string field_name = ((listType != ItemType.PW_FASHION_ESSENCE) ? "gender_id" : "gender");
				switch (GetValueI(l, e, field_name))
				{
				case 0:
					result = Color.LawnGreen;
					break;
				case 1:
					result = Color.HotPink;
					break;
				}
				break;
			}
			IL_0240:
			result = SpecialColors.GreenColorPW;
			break;
			IL_0237:
			result = SpecialColors.GoldColorPW;
			break;
			IL_0249:
			result = SpecialColors.OrangeColorPW;
			break;
			IL_0252:
			result = SpecialColors.BlueColorPW;
			break;
		}
		GC.KeepAlive(this);
		return result;
	}

	public Color GetItemColorFW(int l, int e, int id)
	{
		Color result = Color.White;
		eList eList2 = Lists[l];
		switch (eList2.ListType)
		{
		default:
		{
			int colorFieldIndex = eList2.ColorFieldIndex;
			if (colorFieldIndex > 0)
			{
				int f = colorFieldIndex;
				int valueIFast = eList2.GetValueIFast(e, f);
				GC.KeepAlive(this);
				result = valueIFast switch
				{
					0 => Color.Gray, 
					1 => Color.White, 
					2 => Color.Green, 
					3 => SpecialColors.BlueColorFW, 
					4 => Color.DarkViolet, 
					5 => Color.Gold, 
					_ => Color.DarkViolet, 
				};
			}
			break;
		}
		case ItemType.FW_NPC_ESSENCE:
			result = SpecialColors.NpcColorFW;
			break;
		case ItemType.FW_MONSTER_ESSENCE:
			result = GetMobColor(GetValueI(l, e, "level_1"));
			break;
		}
		GC.KeepAlive(this);
		return result;
	}

	public int GetItemColorIndex(int l)
	{
		return Lists[l].ColorFieldIndex;
	}

	public void GetIdDublicates(int current_l, int current_e, int id, int ListIndex, ref List<vITEMPOS> IdDublicates)
	{
		if (ListIndex >= ListCount)
		{
			return;
		}
		List<int> iDs = Lists[ListIndex].IDs;
		if (iDs == null)
		{
			return;
		}
		int num = iDs.IndexOf(id, 0);
		if (num <= -1)
		{
			return;
		}
		vITEMPOS item = default(vITEMPOS);
		do
		{
			if (num != current_e || ListIndex != current_l)
			{
				if (IdDublicates == null)
				{
					IdDublicates = new List<vITEMPOS>(2);
				}
				item.l = ListIndex;
				item.e = num;
				IdDublicates.Add(item);
				GC.KeepAlive(this);
			}
			num = Lists[ListIndex].IDs.IndexOf(id, num + 1);
		}
		while (num > -1);
	}

	public List<vITEMPOS> GetIdDublicates(int current_l, int current_e, int id, [MarshalAs(UnmanagedType.U1)] bool bInAllLists)
	{
		if (RAE.RSGlobal.ELEMENTS_DEBUG)
		{
			return null;
		}
		if (badStructure)
		{
			return null;
		}
		List<vITEMPOS> IdDublicates = null;
		if (!bInAllLists && current_l >= 1)
		{
			List<int> similarLists = GetSimilarLists(current_l);
			if (similarLists != null)
			{
				int num = 0;
				if (0 < similarLists.Count)
				{
					do
					{
						GetIdDublicates(current_l, current_e, id, similarLists[num], ref IdDublicates);
						num++;
					}
					while (num < similarLists.Count);
				}
			}
			else
			{
				GetIdDublicates(current_l, current_e, id, current_l, ref IdDublicates);
			}
		}
		else if (current_l == 0)
		{
			GetIdDublicates(0, current_e, id, 0, ref IdDublicates);
		}
		else
		{
			int num2 = 1;
			if (1 < (nint)Lists.LongLength)
			{
				do
				{
					if (num2 != ConversationListIndex)
					{
						GetIdDublicates(current_l, current_e, id, num2, ref IdDublicates);
					}
					num2++;
				}
				while (num2 < (nint)Lists.LongLength);
			}
		}
		return IdDublicates;
	}

	public void AddIdDublicate(int l, int e, ref List<vITEMPOS> IdDublicates)
	{
		if (IdDublicates == null)
		{
			IdDublicates = new List<vITEMPOS>(2);
		}
		vITEMPOS item = new vITEMPOS
		{
			l = l,
			e = e
		};
		IdDublicates.Add(item);
		GC.KeepAlive(this);
	}

	public List<int> GetSimilarLists(int ListIndex)
	{
		List<int> value = null;
		Dictionary<ID_SPACE, List<int>> spaces = Spaces;
		if (spaces != null && spaces.TryGetValue(Lists[ListIndex].SpaceId, out value))
		{
			GC.KeepAlive(this);
			return value;
		}
		return new List<int> { ListIndex };
	}

	public void FixProbs(ref List<float> probs)
	{
		float value = 0f;
		float num = 0f;
		int num2 = 0;
		if (0 < probs.Count)
		{
			do
			{
				num = (float)((double)probs[num2] + (double)num);
				num2++;
			}
			while (num2 < probs.Count);
			if (num > 1.5f)
			{
				num = 0f;
			}
			else if (!(num <= 0f))
			{
				goto IL_0085;
			}
		}
		value = (float)(1.0 / (double)(float)probs.Count);
		goto IL_0085;
		IL_0085:
		int num3 = 0;
		if (0 < probs.Count)
		{
			do
			{
				if (num > 0f)
				{
					value = (float)((double)probs[num3] / (double)num);
				}
				probs[num3] = value;
				num3++;
			}
			while (num3 < probs.Count);
		}
		decimal num4 = default(decimal);
		int num5 = 0;
		if (0 < probs.Count)
		{
			do
			{
				decimal d = (decimal)probs[num5];
				num4 = decimal.Add(num4, d);
				num5++;
			}
			while (num5 < probs.Count);
		}
		decimal num6 = 1m;
		if (num4 != num6)
		{
			int maxValueIndex = global::RSGlobal.RSGlobal.GetMaxValueIndex(probs.ToArray());
			decimal d2 = 1m;
			decimal d3 = decimal.Subtract(d2, num4);
			decimal num7 = decimal.Add((decimal)probs[maxValueIndex], d3);
			probs[maxValueIndex] = (float)num7;
		}
		GC.KeepAlive(this);
	}

	public static int Get_NPC_TALK_ListIndex(GAMES Game, short Version, Dictionary<string, int> LI, [MarshalAs(UnmanagedType.U1)] bool domesticPW)
	{
		switch (Game)
		{
		default:
			return -1;
		case GAMES.PW:
			if (Version > 7 && !domesticPW)
			{
				if (Version >= 350)
				{
					int num = ((Version == 1488 || Version >= 30000) ? 1 : 0);
					if ((byte)num == 0)
					{
						goto IL_007e;
					}
				}
				return LI["SKILLTOME_SUB_TYPE"];
			}
			goto IL_007e;
		case GAMES.FW:
		case GAMES.JD:
		case GAMES.ESO:
			{
				return LI["NPC_TALK_SERVICE"];
			}
			IL_007e:
			return -1;
		}
	}

	public int Get_NPC_TALK_ListIndex()
	{
		int result = Get_NPC_TALK_ListIndex(Game, Version, ListIndices, domesticPW);
		GC.KeepAlive(this);
		return result;
	}

	public static int Get_talk_proc_ListIndex(GAMES Game, short Version, Dictionary<string, int> LI, [MarshalAs(UnmanagedType.U1)] bool domesticPW)
	{
		if (domesticPW)
		{
			return LI["ARMOR_SUB_TYPE"];
		}
		switch (Game)
		{
		default:
			return -1;
		case GAMES.PW:
			if (Version <= 7 || Version >= 350)
			{
				int num = ((Version == 1488 || Version >= 30000) ? 1 : 0);
				if ((byte)num == 0)
				{
					return -1;
				}
			}
			return LI["NPC_WAR_TOWERBUILD_SERVICE"];
		case GAMES.FW:
		case GAMES.JD:
		case GAMES.ESO:
		{
			int value = -1;
			if (LI.TryGetValue("RECIPEROLL_MAJOR_TYPE", out value))
			{
				return LI["RECIPEROLL_MAJOR_TYPE"];
			}
			return value;
		}
		case GAMES.Chibi:
			return 40;
		}
	}

	public int Get_talk_proc_ListIndex()
	{
		int result = Get_talk_proc_ListIndex(Game, Version, ListIndices, domesticPW);
		GC.KeepAlive(this);
		return result;
	}

	public static string _CreateQueryConfigDB(string FileName)
	{
		return null;
	}

	public static string CreateQueryConfigDB_OLD(string FileName, int lang_index)
	{
		return null;
	}

	public string GenerateUniqueFileID(string BaseName)
	{
		int num = Lists[0].getid(0);
		GC.KeepAlive(this);
		int e = GetItemsCount(0) - 1;
		int num2 = Lists[0].getid(e);
		GC.KeepAlive(this);
		int num3 = num2 + num;
		if (GetItemsCount(ListCount - 2) > 0)
		{
			int num4 = ListCount - 2;
			int num5 = Lists[num4].getid(0);
			GC.KeepAlive(this);
			num3 = num5 + num3;
		}
		string result = $"{BaseName}{GamePrefix}_{Version}_{TimeStamp}_{num3}";
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CreateOrGetFileUID([MarshalAs(UnmanagedType.U1)] bool bNew)
	{
		string text = "_";
		string text2 = Path.GetFileNameWithoutExtension(FileName) + text;
		bool flag = false;
		uint timeStamp = TimeStamp;
		string text3 = ".udeah";
		if (File.Exists(string.Concat(string.Concat("ActionHistory\\" + text2, timeStamp.ToString()), text3)))
		{
			uint timeStamp2 = TimeStamp;
			UniqueID = text2 + timeStamp2;
			flag = true;
		}
		else
		{
			string text4 = (UniqueID = GenerateUniqueFileID(text2));
			string text5 = ".udeah";
			flag = File.Exists(string.Concat("ActionHistory\\" + text4, text5)) || flag;
		}
		if (bNew || !flag)
		{
			UniqueID = GenerateUniqueFileID(text2);
			IsNewUIDCreated = true;
		}
		ActionsHistory?.SetUniqueID(UniqueID);
		GC.KeepAlive(this);
		return IsNewUIDCreated;
	}

	public Dictionary<int, int[]> GetFieldsToEncrypt([MarshalAs(UnmanagedType.U1)] bool IsDecrypt)
	{
		GetProbFieldsSuites();
		FieldsToEncrypt = new Dictionary<int, int[]>(ProbFieldsSuites.Count);
		Dictionary<int, List<int[]>>.Enumerator enumerator = ProbFieldsSuites.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				List<int> list = new List<int>();
				int key = ((KeyValuePair<int, List<int[]>>)(object)valueType).Key;
				if (!IsDecrypt)
				{
					if (key != get_LI("ENGRAVE_ESSENCE"))
					{
						goto IL_00fb;
					}
					continue;
				}
				int protectionVersion = ProtectionVersion;
				if (protectionVersion == 1)
				{
					if (key != get_LI("PET_EVOLVED_SKILL_RAND_CONFIG"))
					{
						if (key == get_LI("ASTROLABE_INC_INNER_POINT_VALUE_ESSENCE"))
						{
							break;
						}
						goto IL_00fb;
					}
				}
				else if (protectionVersion != 2 || key != get_LI("ENGRAVE_ESSENCE"))
				{
					goto IL_00fb;
				}
				continue;
				IL_00fb:
				List<int[]>.Enumerator enumerator2 = ((KeyValuePair<int, List<int[]>>)(object)valueType).Value.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					do
					{
						int[] current = enumerator2.Current;
						list.AddRange(current);
					}
					while (enumerator2.MoveNext());
				}
				FieldsToEncrypt.Add(key, list.ToArray());
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
		return FieldsToEncrypt;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool ReadListUnknownVersion_old(BinaryReader br, int l)
	{
		bool flag = false;
		bool flag2 = false;
		int num = l + 1;
		long position = br.BaseStream.Position;
		long position2 = 0L;
		try
		{
			ReadList(br, Game, Version, l, ref Lists, ConversationListIndex, bReadOffset: true, domesticPW);
			ID_2[] array = first2IDs;
			if (array != null && l < (nint)array.LongLength)
			{
				if (array[l].id2 <= -1)
				{
					goto IL_00d1;
				}
				int id = array[l].id1;
				if (getid(l, 0) != id)
				{
					goto IL_00d1;
				}
				int id2 = first2IDs[l].id2;
				flag = (byte)((getid(l, 1) != id2) ? 1 : 0) != 0;
			}
			goto end_IL_0019;
			IL_00d1:
			if (num < (nint)first2IDs.LongLength && num < (nint)Lists.LongLength)
			{
				position2 = br.BaseStream.Position;
				AutoDetectOffset(br, Game, Version, l, Lists[num], domesticPW);
				uint test_count = br.ReadUInt32();
				if (!first2IDs[num].CheckItemCount(test_count))
				{
					flag = true;
					flag2 = true;
				}
				else
				{
					ID_2[] array2 = first2IDs;
					if (array2[num].id1 > -1)
					{
						flag = (byte)((array2[num].id1 != br.ReadInt32()) ? 1 : 0) != 0;
					}
				}
				br.BaseStream.Position = position2;
			}
			end_IL_0019:;
		}
		catch
		{
		}
		if (!flag)
		{
			GC.KeepAlive(this);
			return true;
		}
		br.BaseStream.Position = position;
		eList eList2 = new eList();
		eList2.elementTypes = Lists[l].elementTypes;
		eList2.elementFields = Lists[l].elementFields;
		eList2._elementTypes = Lists[l]._elementTypes;
		eList2._elementFields = Lists[l]._elementFields;
		eList2.listOffsetData = AutoDetectOffset(br, Game, Version, l, Lists[l], domesticPW);
		uint num2 = br.ReadUInt32();
		if (num2 > 70000)
		{
			throw new Exception(TextStorage.TEXTS.GetText(182));
		}
		eList2.elementValues = new object[num2][];
		int num3 = 0;
		if (0 < (int)num2)
		{
			do
			{
				eList2.elementValues[num3] = new object[(nint)eList2.elementTypes.LongLength + 1];
				int num4 = 0;
				if (0 < (nint)eList2.elementTypes.LongLength)
				{
					do
					{
						eList2.elementValues[num3][num4] = eList.readValue(br, eList2.elementTypes[num4]);
						num4++;
					}
					while (num4 < (nint)eList2.elementTypes.LongLength);
				}
				if (num3 <= 0)
				{
					int num5 = eList2.elementTypes.Length;
					long position3 = br.BaseStream.Position;
					if (!StructChangedLists.Contains(l))
					{
						Lists[l].bListStructChanged = true;
						StructChangedLists.Add(l);
					}
					bool flag3 = false;
					int num6 = 0;
					if (first2IDs[l].IdExists())
					{
						uint num7 = br.ReadUInt32();
						if (num7 != (uint)first2IDs[l].id2)
						{
							do
							{
								int f = eList2.elementTypes.Length;
								AddField(eList2, (int)num7, f);
								num7 = (uint)br.ReadInt32();
								num6++;
								if (num6 > 20 && num6 >= num5)
								{
									flag3 = true;
									break;
								}
							}
							while (num7 != (uint)first2IDs[l].id2);
						}
						br.BaseStream.Position -= 4L;
						if (flag3)
						{
							break;
						}
					}
					else
					{
						bool flag4 = false;
						AutoDetectOffset(br, Game, Version, num, Lists[num], domesticPW);
						uint test_count2 = (uint)br.ReadInt32();
						if (first2IDs[num].CheckItemCount(test_count2))
						{
							ID_2[] array3 = first2IDs;
							if (array3[num].id1 > -1)
							{
								int id3 = array3[num].id1;
								flag4 = br.ReadInt32() == id3;
							}
							else
							{
								flag4 = true;
							}
						}
						br.BaseStream.Position = position3;
						if (!flag4)
						{
							while (true)
							{
								uint num8 = (uint)br.ReadInt32();
								int f2 = eList2.elementTypes.Length;
								AddField(eList2, (int)num8, f2);
								if (first2IDs[num].CheckItemCount(num8))
								{
									ID_2[] array4 = first2IDs;
									if (array4[num].id1 > -1)
									{
										int id4 = array4[num].id1;
										bool flag5 = br.ReadInt32() == id4;
										flag4 = flag5;
										if (!flag5)
										{
											goto IL_0611;
										}
									}
									else
									{
										flag4 = true;
									}
									int num9 = Lists[num].listOffsetData.Length;
									br.BaseStream.Position -= num9 + 8;
									int num10 = num9 / 4;
									Array.Resize(ref eList2.elementFields, (int)((nint)eList2.elementFields.LongLength - num10));
									Array.Resize(ref eList2.elementTypes, (int)((nint)eList2.elementTypes.LongLength - num10));
									Array.Resize(ref eList2.elementValues[0], (int)((nint)eList2.elementTypes.LongLength + 1));
								}
								goto IL_0611;
								IL_0611:
								num6++;
								if (flag4)
								{
									break;
								}
								if (num6 > 20 && num6 >= num5)
								{
									goto end_IL_02a0;
								}
							}
						}
					}
				}
				num3++;
				continue;
				end_IL_02a0:
				break;
			}
			while (num3 < (int)num2);
		}
		bool flag6 = num3 == (int)num2;
		bool result = flag6;
		if (flag6)
		{
			Lists[l].elementFields = eList2.elementFields;
			Lists[l].elementValues = eList2.elementValues;
			Lists[l].elementTypes = eList2.elementTypes;
			Lists[l].listOffsetData = eList2.listOffsetData;
		}
		else
		{
			if (flag2)
			{
				throw new ApplicationException("Incorrect item count!");
			}
			br.BaseStream.Position = position2;
		}
		GC.KeepAlive(this);
		return result;
	}

	private int LoadUserAddingKey()
	{
		HttpWebRequest httpWebRequest = null;
		short signature = Signature;
		short version = Version;
		string sLang = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
		string text = "\n";
		string text2 = "\n";
		string sExtraData = string.Concat(string.Concat(string.Concat(GamePrefix + text2, version.ToString()), text), signature.ToString());
		string gamePrefix = GamePrefix;
		string action = "ep_guak";
		httpWebRequest = License.GenerateRequest(new LICENSE_INFO.REQUEST_DATA(action, gamePrefix, sLang, sExtraData, UseBetaUpdateChannel: false));
		string andDecodeResponse = License.GetAndDecodeResponse(ref httpWebRequest);
		if (string.IsNullOrWhiteSpace(andDecodeResponse) && !global::RSGlobal.RSGlobal.IsUIntFast(andDecodeResponse))
		{
			GC.KeepAlive(this);
			return -1;
		}
		int result = Convert.ToInt32(andDecodeResponse);
		GC.KeepAlive(this);
		return result;
	}

	public unsafe string DecodeValue(int l, int f, int e, string value)
	{
		string text;
		if (!string.IsNullOrWhiteSpace(value) && f != 0)
		{
			text = null;
			FIELDTYPE fieldType = GetFieldType(l, e, f);
			if (fieldType >= (FIELDTYPE)96)
			{
				int valueIFast = Lists[l].GetValueIFast(e, f);
				text = FindItemName(GetFieldLists(l, e, f), valueIFast, IsDefinitelyID: true);
			}
			else if (fieldType >= (FIELDTYPE)79)
			{
				switch (fieldType)
				{
				case (FIELDTYPE)80:
				case (FIELDTYPE)81:
				case (FIELDTYPE)82:
				case (FIELDTYPE)83:
				case (FIELDTYPE)84:
				case (FIELDTYPE)85:
					if (Skills != null)
					{
						text = Skills.GetSkillNameAndDesc(global::RSGlobal.RSGlobal.UIntParseFast(value));
					}
					break;
				case (FIELDTYPE)86:
				{
					int previewRefineLevel = Params.PreviewRefineLevel;
					text = GenerateRefineText(global::RSGlobal.RSGlobal.UIntParseFast(value), previewRefineLevel);
					break;
				}
				case (FIELDTYPE)87:
				{
					int num = global::RSGlobal.RSGlobal.UIntParseFast(value);
					string text3;
					if (num != 0)
					{
						int num2 = addons_l;
						ITEMPOS pos = null;
						int num3 = FindItemIndexByID(num2, num);
						if (num3 > -1)
						{
							pos = new ITEMPOS(num2, num3);
						}
						text3 = GetParsedItemName(pos);
					}
					else
					{
						text3 = "";
					}
					text = text3;
					break;
				}
				case (FIELDTYPE)88:
					if (Tasks != null)
					{
						int valueIFast2 = Lists[l].GetValueIFast(e, f);
						GC.KeepAlive(this);
						text = Tasks.GetTaskName(valueIFast2);
					}
					else
					{
						string text4 = TextStorage.TEXTS._GetText(207, 0, null);
						text = value + text4;
					}
					break;
				case (FIELDTYPE)91:
				case (FIELDTYPE)92:
				case (FIELDTYPE)93:
				case (FIELDTYPE)94:
				{
					if (Game == GAMES.PW && fieldType != (FIELDTYPE)91)
					{
						break;
					}
					PATH_DATA pathData = PathData;
					if (pathData != null && pathData.Paths != null)
					{
						if (value != "0")
						{
							uint id = (uint)global::RSGlobal.RSGlobal.UIntParseFast(value);
							bool flag = default(bool);
							text = PathData.GetPath(id, &flag);
						}
						else
						{
							text = TextStorage.TEXTS._GetText(14, 0, null);
						}
					}
					else
					{
						string text2 = TextStorage.TEXTS._GetText(206, 0, null);
						text = value + text2;
					}
					break;
				}
				}
			}
			else if (fieldType >= (FIELDTYPE)58)
			{
				if (global::RSGlobal.RSGlobal.IsNumber(value))
				{
					if (fieldType == (FIELDTYPE)65)
					{
						text = DecodeMonsterImmunity(value);
					}
					else
					{
						decimal num4 = Convert.ToDecimal(value);
						decimal num5 = -1m;
						if (num4 == num5)
						{
							text = TextStorage.TEXTS._GetText(10, 2, null);
						}
						else if (Lists[l].elementTypes[f] == "uint")
						{
							decimal num6 = 4294967295m;
							if (num4 == num6)
							{
								text = TextStorage.TEXTS._GetText(10, 2, null);
							}
						}
						else if (Lists[l].elementTypes[f] == "uint64")
						{
							decimal num7 = 18446744073709551615m;
							if (num4 == num7)
							{
								text = TextStorage.TEXTS._GetText(10, 2, null);
							}
						}
						if (text != null)
						{
							goto IL_09b7;
						}
						int num8;
						switch (fieldType)
						{
						default:
							num8 = (int)fieldType;
							break;
						case (FIELDTYPE)55:
							num8 = 4005;
							break;
						case (FIELDTYPE)18:
						case (FIELDTYPE)58:
							num8 = GetExtraType(l, e, f);
							break;
						}
						int ftype = num8;
						text = DecodeMask(ftype, (ulong)num4);
					}
				}
			}
			else if (fieldType < (FIELDTYPE)18)
			{
				if (fieldType >= FIELDTYPE.MaskId)
				{
					int valueIFast3;
					string text6;
					object[] vars;
					int valueI;
					switch (fieldType)
					{
					case FIELDTYPE.MaskId:
					{
						valueIFast3 = Lists[l].GetValueIFast(e, f);
						GC.KeepAlive(this);
						if (CommonStorage.AParams.DisableShopPriceTaxCalculation)
						{
							int num11 = valueIFast3;
							text = num11.ToString("N0");
							break;
						}
						int num12 = CStorage.GetGamePricePW(valueIFast3);
						if (num12 < 0)
						{
							num12 = 0;
						}
						else if (num12 > 9999)
						{
							int num13 = num12;
							text6 = num13.ToString("N0");
							goto IL_06a4;
						}
						int num14 = num12;
						text6 = num14.ToString();
						goto IL_06a4;
					}
					case FIELDTYPE.EnumOrMask:
					{
						string field_name = "max_dmg";
						string field_name2 = "min_dmg";
						text = DecodeRefineJD(GetValueI(l, e, field_name2), GetValueI(l, e, field_name), value);
						break;
					}
					case FIELDTYPE.EnumOrMaskLua:
					{
						int num15 = (int)(Convert.ToDouble(value) * (2.0 / 15.0));
						object[] array = new object[2];
						int num16 = num15;
						array[0] = num16.ToString("N0");
						array[1] = (num15 * 60).ToString("N0");
						string text7 = TextStorage.TEXTS._GetText(12, 0, array);
						text = value + text7;
						break;
					}
					case FIELDTYPE.BindedListNamesArray:
					{
						string text5 = TextStorage.TEXTS._GetText(179, 0, null);
						float num9 = Convert.ToSingle(value);
						int numAfterDecimal = 2;
						if ((double)num9 < 0.0001)
						{
							numAfterDecimal = 4;
						}
						text = global::RSGlobal.RSGlobal.ToPercent(num9, numAfterDecimal) + text5;
						break;
					}
					case (FIELDTYPE)9:
						text = CommonStorage.SecondsToString((uint)global::RSGlobal.RSGlobal.UIntParseFast(value), bShowSeconds: true, bZeroIsNotForever: false);
						break;
					case (FIELDTYPE)10:
						if (global::RSGlobal.RSGlobal.UIntParseFast(value) == -1)
						{
							text = TextStorage.TEXTS._GetText(10, 1, null);
						}
						break;
					case (FIELDTYPE)11:
					{
						uint num10 = (uint)global::RSGlobal.RSGlobal.UIntParseFast(value);
						text = ((num10 <= 2147483648u) ? CommonStorage.SecondsToString(num10, bShowSeconds: true, bZeroIsNotForever: false) : global::RSGlobal.RSGlobal.Period2String(num10, 1));
						break;
					}
					case (FIELDTYPE)12:
						text = CommonStorage.Timestamp2String((uint)global::RSGlobal.RSGlobal.UIntParseFast(value), ShowSeconds: true);
						break;
					case (FIELDTYPE)13:
						text = DecodePriceJD((uint)global::RSGlobal.RSGlobal.UIntParseFast(value));
						break;
					case (FIELDTYPE)15:
					case (FIELDTYPE)16:
					case (FIELDTYPE)17:
						{
							if (f > -1)
							{
								eList eList2 = Lists[l];
								FIELD_DATA_TYPE_ENUM data_type = eList2.FieldDataTypes[f].data_type;
								if (data_type == FIELD_DATA_TYPE_ENUM.Double)
								{
									double value2 = (double)eList2.elementValues[e][f];
									text = Math.Round(value2, 15).ToString();
								}
							}
							break;
						}
						IL_06a4:
						vars = new object[2] { text6, valueIFast3 };
						text = TextStorage.TEXTS._GetText(184, 0, vars);
						valueI = GetValueI(l, e, "price");
						if (valueI >= valueIFast3 && valueI != 1 && valueIFast3 != 1)
						{
							string text8 = TextStorage.TEXTS._GetText(889, 0, null);
							text += text8;
						}
						if (valueI > 195000000)
						{
							string text9 = TextStorage.TEXTS._GetText(185, 0, null);
							text += text9;
						}
						break;
					}
				}
				else
				{
					FIELD_DATA_TYPE_ENUM fIELD_DATA_TYPE_ENUM = ((f > -1) ? Lists[l].FieldDataTypes[f].data_type : FIELD_DATA_TYPE_ENUM.Unknown);
					if (l == addons_l && fIELD_DATA_TYPE_ENUM != FIELD_DATA_TYPE_ENUM.Double)
					{
						return value;
					}
					switch (fIELD_DATA_TYPE_ENUM)
					{
					case FIELD_DATA_TYPE_ENUM.Int:
					{
						int num22 = (int)Lists[l].elementValues[e][f];
						if (num22 > 9999)
						{
							int num23 = num22;
							text = num23.ToString("N0");
						}
						else
						{
							int num24 = num22;
							text = num24.ToString();
						}
						break;
					}
					case FIELD_DATA_TYPE_ENUM.UInt:
					{
						uint num19 = (uint)Lists[l].elementValues[e][f];
						if (num19 > 9999)
						{
							uint num20 = num19;
							text = num20.ToString("N0");
						}
						else
						{
							uint num21 = num19;
							text = num21.ToString();
						}
						break;
					}
					case FIELD_DATA_TYPE_ENUM.Float:
					{
						float valueF = Lists[l].GetValueF(e, f);
						GC.KeepAlive(this);
						if (IsProbField(l, f))
						{
							int numAfterDecimal2 = 2;
							if ((double)valueF < 0.0001)
							{
								numAfterDecimal2 = 4;
							}
							text = global::RSGlobal.RSGlobal.ToPercent(valueF, numAfterDecimal2);
						}
						else if (valueF > 0.01f)
						{
							float num25 = valueF;
							text = num25.ToString("N2");
						}
						else
						{
							text = Math.Round(valueF, 7).ToString();
						}
						break;
					}
					case FIELD_DATA_TYPE_ENUM.Double:
					{
						double num17 = (double)Lists[l].elementValues[e][f];
						if (num17 > 9999.0)
						{
							double num18 = num17;
							text = num18.ToString("N0");
						}
						else
						{
							text = Math.Round(num17, 15).ToString();
						}
						break;
					}
					}
				}
			}
			else if (global::RSGlobal.RSGlobal.IsUIntFast(value))
			{
				decimal value3 = RAE.RSGlobal.UInt64ParseFast(value);
				int ftype2 = fieldType switch
				{
					(FIELDTYPE)55 => 4005, 
					(FIELDTYPE)18 => GetExtraType(l, e, f), 
					_ => (int)fieldType, 
				};
				text = DecodedValues.DecodeValue(ftype2, value3);
			}
			if (text == null)
			{
				text = value;
			}
			goto IL_09b7;
		}
		GC.KeepAlive(this);
		return value;
		IL_09b7:
		GC.KeepAlive(this);
		return text;
	}

	public string DecodeValue(int l, int e, int f)
	{
		return DecodeValue(l, f, e, GetValue(l, e, f));
	}

	public string DecodeValue(ITEMPOS ItemPos, int f)
	{
		string value = GetValue(ItemPos.l, ItemPos.e, f);
		return DecodeValue(ItemPos.l, f, ItemPos.e, value);
	}

	public string DecodeRefineJD(int min_atc, int max_atc, string value)
	{
		int num = Convert.ToInt32(value);
		object[] vars = new object[3]
		{
			num,
			num + min_atc,
			num + max_atc
		};
		string result = TextStorage.TEXTS._GetText(440, 0, vars);
		GC.KeepAlive(this);
		return result;
	}

	public string DecodeMonsterImmunity(string mask)
	{
		int num = Convert.ToInt32(mask);
		switch (num)
		{
		case 62:
		{
			string result2 = TextStorage.TEXTS._GetText(209, 0, null);
			GC.KeepAlive(this);
			return result2;
		}
		default:
			GC.KeepAlive(this);
			return DecodeMask(65, (ulong)num);
		case 63:
		case 16383:
		case 262143:
		case 524287:
		{
			string result = TextStorage.TEXTS._GetText(208, 0, null);
			GC.KeepAlive(this);
			return result;
		}
		}
	}

	public string FindItemName(int[] lists, int id, [MarshalAs(UnmanagedType.U1)] bool IsDefinitelyID)
	{
		if (id == 0)
		{
			if (IsDefinitelyID)
			{
				return "...";
			}
			return "";
		}
		ITEMPOS iTEMPOS = FindItemPos(lists, id);
		if (iTEMPOS != null)
		{
			if (Game == GAMES.PW)
			{
				int l = iTEMPOS.l;
				if (l == get_LI("RECIPE_ESSENCE") && Params.UseAlternativeRecipesNames)
				{
					return GetRecipeNameFromResultItem(l, iTEMPOS.e, isCaption: true);
				}
			}
			int e = iTEMPOS.e;
			int l2 = iTEMPOS.l;
			string text = GetParsedItemName(l2, e, bRealAddonName: true);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "—";
			}
			GC.KeepAlive(this);
			return text;
		}
		if (IsDefinitelyID)
		{
			string result = TextStorage.TEXTS._GetText(151, 2, null);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return "";
	}

	public string GetItemModelPath(int l, int e)
	{
		int modelFieldIndex = Lists[l].ModelFieldIndex;
		if (modelFieldIndex > 0)
		{
			string value = GetValue(l, e, modelFieldIndex);
			if (string.IsNullOrWhiteSpace(value))
			{
				eList eList2 = Lists[l];
				int num = eList2.ModelFieldIndex + 1;
				if (num < (nint)eList2.elementTypes.LongLength)
				{
					do
					{
						if (GetFieldType(l, e, num) == (FIELDTYPE)92)
						{
							value = GetValue(l, e, num);
							if (!string.IsNullOrWhiteSpace(value))
							{
								break;
							}
						}
						num++;
					}
					while (num < (nint)Lists[l].elementTypes.LongLength);
				}
			}
			string result = value.Trim().ToLowerInvariant();
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return null;
	}

	public string GetItemModelPath(ITEMPOS ItemPos)
	{
		return GetItemModelPath(ItemPos.l, ItemPos.e);
	}

	public int GetItemModelIndex(int l, int e)
	{
		int num = Lists[l].ModelFieldIndex;
		if (l != get_LI("FASHION_ESSENCE") && l != get_LI("FASHION2_ESSENCE"))
		{
			if (num > 0 && string.IsNullOrWhiteSpace(GetValue(l, e, num)))
			{
				eList eList2 = Lists[l];
				int num2 = eList2.ModelFieldIndex + 1;
				if (Game == GAMES.FW && eList2.ListType == ItemType.FW_PET_BEDGE_ESSENCE)
				{
					string name = "file_to_shown_1";
					num2 = eList2.get_fields(name);
				}
				int num3 = num2;
				if (num2 < (nint)Lists[l].elementTypes.LongLength)
				{
					do
					{
						if (GetFieldType(l, e, num3) != (FIELDTYPE)92 || string.IsNullOrWhiteSpace(GetValue(l, e, num3)))
						{
							num3++;
							continue;
						}
						num = num3;
						break;
					}
					while (num3 < (nint)Lists[l].elementTypes.LongLength);
				}
			}
			GC.KeepAlive(this);
			return num;
		}
		return num;
	}

	public int GetItemModelIndex(ITEMPOS ItemPos)
	{
		return GetItemModelIndex(ItemPos.l, ItemPos.e);
	}

	public void CreateFieldsTranslationDB(string UniversalConfigFile, string LocalizedFieldPath, [MarshalAs(UnmanagedType.U1)] bool bSetUniversalListName)
	{
	}

	public void CreateFieldsTypesDB(string UniversalConfigFile, string FieldTypesPath)
	{
	}

	public void ReplaceTypes()
	{
		if (Game != GAMES.PW || ListCount <= 60)
		{
			return;
		}
		string value = "uint";
		string type = "type";
		string field_name = "combined_services";
		Lists[get_LI("NPC_ESSENCE")][field_name, type] = value;
		string value2 = "uint";
		string type2 = "type";
		string field_name2 = "combined_services2";
		Lists[get_LI("NPC_ESSENCE")][field_name2, type2] = value2;
		string value3 = "uint";
		string type3 = "type";
		string field_name3 = "faction";
		Lists[get_LI("MONSTER_ESSENCE")][field_name3, type3] = value3;
		string value4 = "uint";
		string type4 = "type";
		string field_name4 = "monster_faction";
		Lists[get_LI("MONSTER_ESSENCE")][field_name4, type4] = value4;
		string value5 = "uint";
		string type5 = "type";
		string field_name5 = "monster_faction_ask_help";
		Lists[get_LI("MONSTER_ESSENCE")][field_name5, type5] = value5;
		string value6 = "uint";
		string type6 = "type";
		string field_name6 = "monster_faction_can_help";
		Lists[get_LI("MONSTER_ESSENCE")][field_name6, type6] = value6;
		string value7 = "int";
		string type7 = "type";
		string field_name7 = "prop";
		Lists[get_LI("MONSTER_ESSENCE")][field_name7, type7] = value7;
		string value8 = "int";
		string type8 = "type";
		string field_name8 = "npcgen_4_id_monster";
		Lists[get_LI("MINE_ESSENCE")][field_name8, type8] = value8;
		string item = "wstring:28";
		Lists[get_LI("MONSTER_ESSENCE")].elementTypes = RAE.RSGlobal.InsertToArray(Lists[get_LI("MONSTER_ESSENCE")].elementTypes, item, 4);
		string item2 = "edesc";
		Lists[get_LI("MONSTER_ESSENCE")].elementFields = RAE.RSGlobal.InsertToArray(Lists[get_LI("MONSTER_ESSENCE")].elementFields, item2, 4);
		eList eList2 = Lists[get_LI("NPC_SELL_SERVICE")];
		if (eList2.get_fields("pages_1_id_goods_1") > -1)
		{
			int num = 1;
			do
			{
				int num2 = 1;
				do
				{
					string format = "pages_{0}_goods_{1}_id";
					string format2 = "pages_{0}_id_goods_{1}";
					if (!ChangeFieldName(eList2, string.Format(format2, num, num2), string.Format(format, num, num2)))
					{
						break;
					}
					num2++;
				}
				while (num2 <= 32);
				num++;
			}
			while (num <= 8);
		}
		eList[] lists = Lists;
		int num3 = 0;
		if (0 < (nint)lists.LongLength)
		{
			do
			{
				eList eList3 = lists[num3];
				int num4 = 0;
				string[] elementFields = eList3.elementFields;
				if (0 < (nint)elementFields.LongLength)
				{
					do
					{
						if ((elementFields[num4] == "equip_mask" || eList3.elementFields[num4] == "equip_fashion_mask") && eList3.elementTypes[num4] == "int")
						{
							eList3.elementTypes[num4] = "uint";
						}
						num4++;
						elementFields = eList3.elementFields;
					}
					while (num4 < (nint)elementFields.LongLength);
				}
				num3++;
			}
			while (num3 < (nint)lists.LongLength);
		}
		FixTasksIdFieldName("NPC_TASK_IN_SERVICE");
		FixTasksIdFieldName("NPC_TASK_OUT_SERVICE");
		FixTasksIdFieldName("NPC_TASK_MATTER_SERVICE");
		FixTasksIdFieldName("TASK_LIST_CONFIG");
		FixTasksIdFieldName("NPC_ESSENCE");
		FixTasksIdFieldName("TITLE_PROGRESS_CONFIG");
		ChangeFieldName("MINE_ESSENCE", "task_in", "task_in_id");
		ChangeFieldName("MINE_ESSENCE", "task_out", "task_out_id");
	}

	public void FixTasksIdFieldName(string listName)
	{
		int num = get_LI(listName);
		if (num == -1)
		{
			return;
		}
		eList eList2 = Lists[num];
		if (eList2.get_fields("id_tasks_1") > -1)
		{
			int num2 = 1;
			do
			{
				string format = "tasks_{0}_id";
				string format2 = "id_tasks_{0}";
				if (!ChangeFieldName(eList2, string.Format(format2, num2), string.Format(format, num2)))
				{
					break;
				}
				num2++;
			}
			while (num2 <= 512);
		}
		if (eList2.get_fields("tasks_1_id_task") > -1)
		{
			int num3 = 1;
			do
			{
				string format3 = "tasks_{0}_id";
				string format4 = "tasks_{0}_id_task";
				if (!ChangeFieldName(eList2, string.Format(format4, num3), string.Format(format3, num3)))
				{
					break;
				}
				num3++;
			}
			while (num3 <= 512);
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ChangeFieldName(eList list, string fieldName, string newFieldName)
	{
		int num = list.get_fields(fieldName);
		if (num > -1)
		{
			list.elementFields[num] = newFieldName;
			if (list._elementFields != null)
			{
				int num2 = -1;
				for (int i = 0; i < list._elementFields.Length; i++)
				{
					if (list._elementFields[i] == fieldName)
					{
						num2 = i;
						break;
					}
				}
				if (num2 > -1)
				{
					list._elementFields[num2] = newFieldName;
				}
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ChangeFieldName(string listName, string fieldName, string newFieldName)
	{
		int num = get_LI(listName);
		if (num == -1)
		{
			return false;
		}
		bool result = ChangeFieldName(Lists[num], fieldName, newFieldName);
		GC.KeepAlive(this);
		return result;
	}

	public void SaveFirstItems(string fn)
	{
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool TryReadListNewUnknownVersion(BinaryReader br, int l, eListCollection knownLC)
	{
		long position = br.BaseStream.Position;
		try
		{
			eList eList2 = new eList();
			eList2.elementTypes = Lists[l].elementTypes;
			eList2.elementFields = Lists[l].elementFields;
			eList2._elementTypes = Lists[l]._elementTypes;
			eList2._elementFields = Lists[l]._elementFields;
			eList2.listOffsetData = AutoDetectOffset(br, Game, Version, l, Lists[l], domesticPW);
			int listItemSize = eList.GetListItemSize(eList2, skipStrings: false);
			short version = Version;
			if (version >= 191 && Game == GAMES.PW)
			{
				int num = version;
				int num2 = ((num == 1488 || num >= 30000) ? 1 : 0);
				if ((byte)num2 == 0)
				{
					goto IL_00f3;
				}
			}
			if (Game == GAMES.SW)
			{
				goto IL_00f3;
			}
			int num3 = 0;
			goto IL_00f9;
			IL_00f9:
			bool flag = (byte)num3 != 0;
			uint num4;
			if (isPacked)
			{
				eList2._idSpace = (int)br.ReadUInt32();
				eList2._list_type = (int)br.ReadUInt32();
				eList2.item_size = (int)br.ReadUInt32();
				num4 = br.ReadUInt32();
			}
			else
			{
				if (flag)
				{
					eList2._list_type = (int)br.ReadUInt32();
				}
				num4 = br.ReadUInt32();
				if (flag)
				{
					eList2.item_size = (int)br.ReadUInt32();
				}
			}
			if (num4 > 70000)
			{
				throw new Exception(TextStorage.TEXTS.GetText(182));
			}
			bool flag2 = false;
			if (Game != GAMES.PW || flag || isPacked)
			{
				flag2 = Lists[l].item_size == listItemSize;
			}
			eList2.elementValues = new object[num4][];
			if (num4 != 0)
			{
				if (!flag2 && !TryCreateNewStructure(br, eList2, l, knownLC))
				{
					br.BaseStream.Position = position;
					GC.KeepAlive(this);
					return false;
				}
				Lists[l].d_elementOffsets = new long[num4];
				Lists[l].d_elementBytes = new byte[num4][];
				int listItemSize2 = eList.GetListItemSize(eList2);
				for (int i = 0; i < (int)num4; i++)
				{
					eList2.elementValues[i] = new object[(nint)eList2.elementTypes.LongLength + 1];
					Lists[l].d_elementOffsets[i] = br.BaseStream.Position;
					Lists[l].d_elementBytes[i] = br.ReadBytes(listItemSize2);
					br.BaseStream.Position -= listItemSize2;
					int num5 = 0;
					while (true)
					{
						string[] elementTypes = eList2.elementTypes;
						if (num5 >= (nint)elementTypes.LongLength)
						{
							break;
						}
						eList2.elementValues[i][num5] = eList.readValue(br, elementTypes[num5]);
						num5++;
					}
				}
			}
			Lists[l]._idSpace = eList2._idSpace;
			Lists[l]._list_type = eList2._list_type;
			Lists[l].item_size = eList2.item_size;
			Lists[l].elementValues = eList2.elementValues;
			Lists[l].elementFields = eList2.elementFields;
			Lists[l].elementTypes = eList2.elementTypes;
			Lists[l]._elementFields = eList2._elementFields;
			Lists[l]._elementTypes = eList2._elementTypes;
			Lists[l].listOffsetData = eList2.listOffsetData;
			goto end_IL_000d;
			IL_00f3:
			num3 = 1;
			goto IL_00f9;
			end_IL_000d:;
		}
		catch (Exception ex)
		{
			br.BaseStream.Position = position;
			Debug.WriteLine(ex.Message);
			GC.KeepAlive(this);
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool TryCreateNewStructure(BinaryReader br, eList list, int l, eListCollection knownLC)
	{
		list.bListStructChanged = true;
		eList eList2 = knownLC.Lists[l];
		if ((nint)eList2.elementValues.LongLength < 1)
		{
			GC.KeepAlive(this);
			return true;
		}
		if ((nint)eList2.elementTypes.LongLength == 2)
		{
			return true;
		}
		list.elementValues[0] = new object[(nint)list.elementTypes.LongLength + 1];
		int num = 0;
		int num2 = 0;
		bool flag = false;
		int num3 = l + 1;
		long position = br.BaseStream.Position;
		int num4 = 0;
		do
		{
			IL_0088:
			long num5 = br.BaseStream.Position;
			int num6;
			int num9;
			if (num2 >= (nint)eList2.elementTypes.LongLength)
			{
				num6 = br.ReadInt32();
				object[][] elementValues = eList2.elementValues;
				if ((nint)elementValues.LongLength > 1)
				{
					if (num6 != (int)elementValues[1][0])
					{
						goto IL_036f;
					}
					flag = true;
				}
				else
				{
					if (num3 < knownLC.ListCount)
					{
						br.BaseStream.Position = num5;
						AutoDetectOffset(br, Game, Version, num3, Lists[num3], domesticPW);
						short version = Version;
						if (version >= 191 && Game == GAMES.PW)
						{
							int num7 = version;
							int num8 = ((num7 == 1488 || num7 >= 30000) ? 1 : 0);
							if ((byte)num8 == 0)
							{
								goto IL_03ea;
							}
						}
						if (Game == GAMES.SW)
						{
							goto IL_03ea;
						}
						num9 = 0;
						goto IL_02bf;
					}
					flag = true;
				}
				goto IL_03d9;
			}
			object obj_val = eList.readValue(br, list.elementTypes[num]);
			if (num2 > eList2.NameFieldIndex && !((num2 <= -1) ? "" : eList2.elementTypes[num2]).StartsWith("wstring"))
			{
				string value = eList.GetValue(obj_val, list.elementTypes[num], roundTrip: false);
				string value2 = eList2.GetValue(0, num2, roundTrip: false);
				if (value != value2)
				{
					int num10 = num4;
					string value4;
					do
					{
						br.BaseStream.Position = num5;
						int value3 = br.ReadInt32();
						AddField(list, value3, num);
						num5 += 4;
						num++;
						num10++;
						value4 = eList.GetValue(eList.readValue(br, list.elementTypes[num]), list.elementTypes[num], roundTrip: false);
						if (num10 > 30)
						{
							GC.KeepAlive(this);
							return false;
						}
					}
					while (value4 != value2);
				}
				num4 = 0;
			}
			num++;
			num2++;
			continue;
			IL_02bf:
			byte b = (byte)num9;
			bool flag2 = b != 0;
			if (b != 0)
			{
				br.ReadUInt32();
			}
			uint test_count = br.ReadUInt32();
			uint num11 = 68u;
			if (flag2)
			{
				num11 = br.ReadUInt32();
			}
			if (first2IDs[num3].CheckItemCount(test_count) && num11 >= 68)
			{
				ID_2[] array = first2IDs;
				if (array[num3].id1 <= -1)
				{
					flag = true;
					goto IL_03d9;
				}
				int id = array[num3].id1;
				flag = br.ReadInt32() == id;
			}
			goto IL_036f;
			IL_036f:
			if (!flag)
			{
				br.BaseStream.Position = num5 + 4;
				AddField(list, num6, list.elementTypes.Length);
				num++;
				num4++;
				if (num4 <= 50)
				{
					goto IL_0088;
				}
				br.BaseStream.Position = position;
				GC.KeepAlive(this);
				return false;
			}
			goto IL_03d9;
			IL_03d9:
			br.BaseStream.Position = position;
			continue;
			IL_03ea:
			num9 = 1;
			goto IL_02bf;
		}
		while (!flag);
		return true;
	}

	public void SaveFieldTypesDB()
	{
	}

	public string GetListTypesDB(int l, eListCollection eLC, string ListName, [MarshalAs(UnmanagedType.U1)] bool bAutoSetTypes)
	{
		bool flag = false;
		string[] elementFields = eLC.Lists[l].elementFields;
		List<string> list = new List<string>();
		int num = 0;
		eList eList2 = Lists[l];
		if (0 < (nint)eList2.elementTypes.LongLength)
		{
			do
			{
				string text = elementFields[num];
				FIELDTYPE fIELDTYPE = eList2.fieldtypes[num];
				if (fIELDTYPE != FIELDTYPE.FieldTypeName)
				{
					if (fIELDTYPE > FIELDTYPE.FieldTypeName)
					{
						goto IL_0125;
					}
				}
				else if (bAutoSetTypes)
				{
					if (text == "proc_type")
					{
						fIELDTYPE = (FIELDTYPE)60;
					}
					else if (text == "file_icon")
					{
						fIELDTYPE = (FIELDTYPE)93;
					}
					else if (Game != GAMES.PW && (text == "file_matter" || text == "file_model"))
					{
						fIELDTYPE = (FIELDTYPE)91;
					}
					else
					{
						if (!text.Contains("item_id") && !text.Contains("itemid"))
						{
							goto IL_02ab;
						}
						fIELDTYPE = (FIELDTYPE)96;
					}
					goto IL_0125;
				}
				goto IL_02ab;
				IL_0125:
				if (!flag)
				{
					list.Add("#" + ListName);
					flag = true;
				}
				string text3;
				switch (fIELDTYPE)
				{
				case (FIELDTYPE)97:
				{
					int[] fieldLists = GetFieldLists(l, 0, num);
					List<string> list2 = new List<string>();
					int num3 = 0;
					if (0 < (nint)fieldLists.LongLength)
					{
						do
						{
							list2.Add(eLC.Lists[fieldLists[num3]].uListName);
							num3++;
						}
						while (num3 < (nint)fieldLists.LongLength);
					}
					text3 = string.Join(",", list2);
					break;
				}
				default:
					text3 = Enum.GetName(typeof(FIELDTYPE_MANAGED), (FIELDTYPE_MANAGED)fIELDTYPE);
					break;
				case (FIELDTYPE)18:
				case (FIELDTYPE)58:
				{
					int extraType = GetExtraType(l, -1, num);
					if (extraType >= 100000)
					{
						string text2 = StrIdToEnum[extraType];
						text3 = ((!LuaEnums.ContainsKey(text2)) ? "@" : "-") + text2;
					}
					else
					{
						string text4 = ((fIELDTYPE != (FIELDTYPE)58) ? "" : "m");
						int num2 = extraType;
						text3 = num2 + text4;
					}
					break;
				}
				}
				string item = text;
				if (elementFields[num] != text3)
				{
					item = string.Concat(text, ";" + text3);
				}
				list.Add(item);
				goto IL_02ab;
				IL_02ab:
				num++;
				eList2 = Lists[l];
			}
			while (num < (nint)eList2.elementTypes.LongLength);
		}
		string result = string.Join("\r\n", list);
		GC.KeepAlive(this);
		return result;
	}

	public string GetListTypesDB(int l)
	{
		return GetListTypesDB(l, this, Lists[l].uListName, bAutoSetTypes: false);
	}

	public string[] GetListNames([MarshalAs(UnmanagedType.U1)] bool bIncludeConversations)
	{
		int[] array = ((!bIncludeConversations) ? AllLists : AllListsAndCoversations);
		string[] array2 = new string[(nint)array.LongLength];
		int num = 0;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				int num2 = array[num];
				int num3 = (Params.FirstListIndexIs1 ? (num2 + 1) : num2);
				eList eList2 = Lists[num2];
				string text = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
				int num4 = num3;
				string text2 = num4.ToString("D3");
				array2[num] = string.Concat(text2 + ": ", text);
				num++;
			}
			while (num < (nint)array2.LongLength);
		}
		GC.KeepAlive(this);
		return array2;
	}

	public string GetListTranslation(int l)
	{
		List<string> list = new List<string>();
		list.Add("#" + Lists[l].uListName);
		int num = 1;
		eList eList2 = Lists[l];
		if (1 < (nint)eList2.elementTypes.LongLength)
		{
			do
			{
				string text = eList2.elementFields[num];
				string fieldName = GetFieldName(l, num);
				if (!(text == "—"))
				{
					list.Add(string.Concat(text + ";", fieldName));
				}
				num++;
				eList2 = Lists[l];
			}
			while (num < (nint)eList2.elementTypes.LongLength);
		}
		string result = string.Join("\r\n", list);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsProbField(int l, int f)
	{
		bool flag = GetFieldType(l, f) == FIELDTYPE.BindedListIndex;
		bool result = flag;
		if (!flag)
		{
			eList eList2 = Lists[l];
			if (eList2.FieldDataTypes[f].data_type == FIELD_DATA_TYPE_ENUM.Float)
			{
				ref string reference = ref eList2.elementFields[f];
				int num = ((reference.Contains("prob") || reference.Contains("_ratio") || reference.Contains("_rate") || reference.Contains("_odds") || reference.StartsWith("odds_")) ? 1 : 0);
				result = (byte)num != 0;
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsProbFieldStrict(int l, int f)
	{
		List<int[]> list = null;
		FIELDTYPE fieldType = GetFieldType(l, f);
		bool flag = fieldType == FIELDTYPE.BindedListIndex;
		bool result = flag;
		FIELDTYPE fIELDTYPE;
		if (!flag && fieldType == FIELDTYPE.Auto && Lists[l].FieldDataTypes[f].data_type == FIELD_DATA_TYPE_ENUM.Float)
		{
			GetProbFieldsSuites();
			list = null;
			if (ProbFieldsSuites.TryGetValue(l, out list))
			{
				List<int[]>.Enumerator enumerator = list.GetEnumerator();
				if (!enumerator.MoveNext())
				{
					goto IL_00af;
				}
				while (Array.IndexOf(enumerator.Current, f) <= -1)
				{
					if (enumerator.MoveNext())
					{
						continue;
					}
					goto IL_00af;
				}
				result = true;
				fIELDTYPE = FIELDTYPE.BindedListIndex;
				goto IL_00b5;
			}
		}
		goto IL_00c9;
		IL_00b5:
		Lists[l].fieldtypes[f] = fIELDTYPE;
		goto IL_00c9;
		IL_00af:
		fIELDTYPE = FIELDTYPE.FieldTypeName;
		goto IL_00b5;
		IL_00c9:
		return result;
	}

	public void SaveListNamesTranslation([MarshalAs(UnmanagedType.U1)] bool bConvertToNormalEnglish, string FieldTypesPath)
	{
	}

	public void SaveListNamesAsTitledEnglish()
	{
		List<string> list = new List<string>(ListCount);
		int[] allLists = AllLists;
		int num = 0;
		if (0 < (nint)allLists.LongLength)
		{
			do
			{
				int num2 = allLists[num];
				string uListName = Lists[num2].uListName;
				string text = ";";
				string uListName2 = Lists[num2].uListName;
				string text2 = "@";
				list.Add(string.Concat(string.Concat(text2 + uListName2, text), global::RSGlobal.RSGlobal.GetListFriendlyName(uListName)));
				num++;
			}
			while (num < (nint)allLists.LongLength);
		}
		global::RSGlobal.RSGlobal.OpenInNotepad(list);
		GC.KeepAlive(this);
	}

	private void ReadListUnknownVersionPW191Upper(BinaryReader br, int l)
	{
		eList eList2 = Lists[l];
		long position = br.BaseStream.Position;
		eList2.listOffsetData = AutoDetectOffset(br, Game, Version, l, eList2, domesticPW);
		if (isPacked)
		{
			eList2._idSpace = (int)br.ReadUInt32();
			eList2._list_type = (int)br.ReadUInt32();
			eList2.item_size = (int)br.ReadUInt32();
			br.ReadUInt32();
		}
		else if (Game == GAMES.PW)
		{
			eList2._list_type = (int)br.ReadUInt32();
			br.ReadUInt32();
			eList2.item_size = (int)br.ReadUInt32();
		}
		else
		{
			br.BaseStream.Position -= 4L;
			eList2.item_size = (int)br.ReadUInt32();
		}
		int listItemSize = eList.GetListItemSize(eList2, skipStrings: false);
		int item_size = eList2.item_size;
		int num = item_size - listItemSize;
		if (num > 30000)
		{
			object[] vars = new object[1] { eList2.uListName };
			TextStorage.TEXTS.ThrowEcxeptionT(694, vars);
			badStructure = true;
		}
		else
		{
			if (num > 0)
			{
				goto IL_021d;
			}
			if (num < 0)
			{
				int num2 = item_size;
				string text = "; list size: ";
				string uListName = eList2.uListName;
				Debug.WriteLine(string.Concat(string.Concat("Possible new unknown list starts at: " + uListName, text), num2.ToString()));
				int num3 = 0;
				int num4 = (int)((nint)eList2.elementTypes.LongLength - 1);
				if (num4 >= 0)
				{
					do
					{
						num = eList.GetFieldSize(eList2.elementTypes[num4]) + num;
						num3++;
						if (num >= 0)
						{
							break;
						}
						num4--;
					}
					while (num4 >= 0);
				}
				Array.Resize(ref eList2.elementFields, (int)((nint)eList2.elementFields.LongLength - num3));
				Array.Resize(ref eList2.elementTypes, (int)((nint)eList2.elementTypes.LongLength - num3));
				if (num > 0)
				{
					goto IL_021d;
				}
			}
		}
		goto IL_02ab;
		IL_021d:
		int num5 = num % 4;
		if (num5 > 0)
		{
			num -= num5;
		}
		int num6 = num / 4;
		if (0 < num6)
		{
			int num7 = num6;
			do
			{
				AddField(eList2, "int", eList2.elementTypes.Length);
				num7--;
			}
			while (num7 != 0);
		}
		if (num5 > 0)
		{
			string type = "byte:" + num5;
			AddField(eList2, type, eList2.elementTypes.Length);
		}
		goto IL_02ab;
		IL_02ab:
		br.BaseStream.Position = position;
		ReadList(br, Game, Version, l, ref Lists, ConversationListIndex, bReadOffset: true, domesticPW);
		GC.KeepAlive(this);
	}

	public void UpdateElementsReferences(int l)
	{
		ELEMENTS_IDS_REFERENCES eLEMENTS_IDS_REFERENCES = null;
		if (l >= (nint)Lists.LongLength)
		{
			return;
		}
		switch (l)
		{
		case 8388607:
			UpdateMattersReferences();
			break;
		case 16777215:
			UpdateElementsReferences();
			break;
		default:
		{
			ELEMENTS_REFERENCES references = References;
			if (references.ReferencesSpecial == null)
			{
				references.InitElementsRefs(ListCount);
			}
			eLEMENTS_IDS_REFERENCES = new ELEMENTS_IDS_REFERENCES(ReferenceType.ELEMENTS_LIST);
			FillReferences(ref eLEMENTS_IDS_REFERENCES, Lists[l].References);
			if (References.ReferencesSpecial.ContainsKey(l))
			{
				References.ReferencesSpecial[l] = eLEMENTS_IDS_REFERENCES;
			}
			else
			{
				References.ReferencesSpecial.Add(l, eLEMENTS_IDS_REFERENCES);
			}
			break;
		}
		}
		GC.KeepAlive(this);
	}

	public void UpdateElementsReferences()
	{
		References.InitElementsRefs(ListCount);
		int[] allLists = AllLists;
		int num = 0;
		if (0 < (nint)allLists.LongLength)
		{
			do
			{
				UpdateElementsReferences(allLists[num]);
				num++;
			}
			while (num < (nint)allLists.LongLength);
		}
		UpdateMattersReferences();
		bRefsGenerated = true;
	}

	public void UpdateMattersReferences()
	{
		References.ReferencesMatters = new ELEMENTS_IDS_REFERENCES(ReferenceType.ELEMENTS_MATTERS);
		FillReferences(ref References.ReferencesMatters, MattersReferencesBase);
		Dictionary<ReferenceType, ELEMENTS_IDS_REFERENCES> referencesExtra = References.ReferencesExtra;
		if (referencesExtra != null)
		{
			if (referencesExtra.ContainsKey(ReferenceType.ELEMENTS_MATTERS))
			{
				ELEMENTS_REFERENCES references = References;
				references.ReferencesExtra[ReferenceType.ELEMENTS_MATTERS] = references.ReferencesMatters;
			}
			else
			{
				ELEMENTS_REFERENCES references2 = References;
				references2.ReferencesExtra.Add(ReferenceType.ELEMENTS_MATTERS, references2.ReferencesMatters);
			}
		}
		GC.KeepAlive(this);
	}

	public void FillReferences(ref ELEMENTS_IDS_REFERENCES ListRefs, Dictionary<int, List<int>> ReferencesBase)
	{
		if (ReferencesBase == null)
		{
			return;
		}
		Dictionary<int, List<int>>.Enumerator enumerator = ReferencesBase.GetEnumerator();
		if (enumerator.MoveNext())
		{
			INDICES ind = default(INDICES);
			do
			{
				ValueType valueType = enumerator.Current;
				int key = ((KeyValuePair<int, List<int>>)(object)valueType).Key;
				List<int> value = ((KeyValuePair<int, List<int>>)(object)valueType).Value;
				int num = GetItemsCount(key) - 1;
				if (num < 0)
				{
					continue;
				}
				do
				{
					int id = Lists[key].getid(num);
					GC.KeepAlive(this);
					List<int>.Enumerator enumerator2 = value.GetEnumerator();
					if (enumerator2.MoveNext())
					{
						do
						{
							int current = enumerator2.Current;
							int valueIFast = Lists[key].GetValueIFast(num, current);
							GC.KeepAlive(this);
							if (valueIFast > 0)
							{
								ind.a = key;
								ind.b = num;
								ind.c = current;
								ListRefs.AddRef(ReferenceSubType.ELEMENTS_ANY_ITEM, key, null, ind, null, id, valueIFast);
							}
						}
						while (enumerator2.MoveNext());
					}
					num--;
				}
				while (num >= 0);
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
	}

	public int GetReferences(ref Dictionary<int, List<ELEMENTS_REFERENCES_SUITE>> dest, int l, List<int> IDs)
	{
		if (dest == null)
		{
			dest = new Dictionary<int, List<ELEMENTS_REFERENCES_SUITE>>();
		}
		if (IDs == null)
		{
			return 0;
		}
		ELEMENTS_REFERENCES references = References;
		if (references != null)
		{
			Dictionary<int, ELEMENTS_IDS_REFERENCES> referencesSpecial = references.ReferencesSpecial;
			if (referencesSpecial != null && referencesSpecial.ContainsKey(l))
			{
				goto IL_0060;
			}
		}
		UpdateElementsReferences(l);
		goto IL_0060;
		IL_0060:
		ItemType itemType = GetItemType(l, bNpcMobAndMineIsSame: false);
		int references2 = References.GetReferences(l, itemType, IDs, ref dest);
		GC.KeepAlive(this);
		return references2;
	}

	public int GetReferences(ref List<ELEMENTS_REFERENCES_SUITE> dest, ITEMPOS ItemPos)
	{
		List<ELEMENTS_REFERENCES_SUITE> list = null;
		int e = ItemPos.e;
		int l = ItemPos.l;
		int num = Lists[l].getid(e);
		GC.KeepAlive(this);
		if (num < 1)
		{
			return 0;
		}
		ELEMENTS_REFERENCES references = References;
		if (references != null)
		{
			Dictionary<int, ELEMENTS_IDS_REFERENCES> referencesSpecial = references.ReferencesSpecial;
			if (referencesSpecial != null && referencesSpecial.ContainsKey(ItemPos.l))
			{
				goto IL_0084;
			}
		}
		UpdateElementsReferences(ItemPos.l);
		goto IL_0084;
		IL_0084:
		int l2 = ItemPos.l;
		ItemType itemType = GetItemType(l2, bNpcMobAndMineIsSame: false);
		list = null;
		References.GetReferences(ItemPos.l, itemType, num, ref list);
		dest = list;
		int count = ELEMENTS_REFERENCES.GetCount(list);
		GC.KeepAlive(this);
		return count;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetReferencesFast(ref List<ELEMENTS_REFERENCES_SUITE> dest, ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bOnlyElements)
	{
		List<ELEMENTS_REFERENCES_SUITE> list = null;
		int e = ItemPos.e;
		int l = ItemPos.l;
		int num = Lists[l].getid(e);
		GC.KeepAlive(this);
		if (num < 1)
		{
			return false;
		}
		ELEMENTS_REFERENCES references = References;
		if (references != null)
		{
			Dictionary<int, ELEMENTS_IDS_REFERENCES> referencesSpecial = references.ReferencesSpecial;
			if (referencesSpecial != null && referencesSpecial.ContainsKey(ItemPos.l))
			{
				goto IL_0084;
			}
		}
		UpdateElementsReferences(ItemPos.l);
		goto IL_0084;
		IL_0084:
		int l2 = ItemPos.l;
		ItemType itemType = GetItemType(l2, bNpcMobAndMineIsSame: false);
		if (bOnlyElements)
		{
			dest = References.GetElementsReferences(ItemPos.l, itemType, num);
		}
		else
		{
			list = null;
			References.GetReferences(ItemPos.l, itemType, num, ref list);
			dest = list;
		}
		List<ELEMENTS_REFERENCES_SUITE> list2 = dest;
		int num2 = ((list2 != null && list2.Count > 0) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num2 != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsItemHasReferences(ITEMINFO info)
	{
		int num = ((References.ReferencesSpecial.ContainsKey(info.pos.l) && References.IsItemHasReferences(info.pos.l, info.item_type, info.id)) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsItemHasReferences(ITEMPOS ItemPos)
	{
		int num;
		if (References.ReferencesSpecial.ContainsKey(ItemPos.l))
		{
			int l = ItemPos.l;
			ItemType itemType = GetItemType(l, bNpcMobAndMineIsSame: false);
			int l2 = ItemPos.l;
			if (References.IsItemHasReferences(l2, itemType, getid(ItemPos)))
			{
				num = 1;
				goto IL_0059;
			}
		}
		num = 0;
		goto IL_0059;
		IL_0059:
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public ItemType GetItemType(int l, [MarshalAs(UnmanagedType.U1)] bool bNpcMobAndMineIsSame)
	{
		ItemType result = ItemType.All;
		bool flag = MattersListsFast.Contains(l);
		GC.KeepAlive(this);
		if (flag)
		{
			return ItemType.Matter;
		}
		string uListName = Lists[l].uListName;
		Enum.TryParse<ItemType>(string.Concat(GamePrefix + "_", uListName), out result);
		if (bNpcMobAndMineIsSame && Array.IndexOf(GetNpcMobMineListsIT(), result) > -1)
		{
			result = ItemType.NpcOrMobOrMine;
		}
		GC.KeepAlive(this);
		return result;
	}

	public ItemType GetItemType(int l)
	{
		return GetItemType(l, bNpcMobAndMineIsSame: false);
	}

	public ItemType[] GetNpcMobMineListsIT()
	{
		ItemType[] result = null;
		switch (Game)
		{
		case GAMES.PW:
			result = new ItemType[3]
			{
				ItemType.PW_NPC_ESSENCE,
				ItemType.PW_MONSTER_ESSENCE,
				ItemType.PW_MINE_ESSENCE
			};
			break;
		case GAMES.FW:
			result = new ItemType[3]
			{
				ItemType.FW_NPC_ESSENCE,
				ItemType.FW_MONSTER_ESSENCE,
				ItemType.FW_MINE_ESSENCE
			};
			break;
		case GAMES.JD:
			result = new ItemType[3]
			{
				ItemType.JD_NPC_ESSENCE,
				ItemType.JD_MONSTER_ESSENCE,
				ItemType.JD_MINE_ESSENCE
			};
			break;
		case GAMES.ESO:
			result = new ItemType[3]
			{
				ItemType.ESO_NPC_ESSENCE,
				ItemType.ESO_MONSTER_ESSENCE,
				ItemType.ESO_MINE_ESSENCE
			};
			break;
		}
		return result;
	}

	public ItemType ParseListType(string ListName)
	{
		ItemType result = ItemType.NONE;
		Enum.TryParse<ItemType>(string.Concat(GamePrefix + "_", ListName), out result);
		GC.KeepAlive(this);
		return result;
	}

	public ItemType GetListType(int l)
	{
		return Lists[l].ListType;
	}

	public string GenerateHTMLPreview_References(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bManyRefs, [MarshalAs(UnmanagedType.U1)] bool bReduceRefs, [MarshalAs(UnmanagedType.U1)] bool bAddLine, [MarshalAs(UnmanagedType.U1)] bool bUnlimited)
	{
		string text = "";
		List<ELEMENTS_REFERENCES_SUITE> dest = null;
		int references = GetReferences(ref dest, ItemPos);
		int num = CommonStorage.AParams.ToolTipReferencesNumLimit;
		if (bManyRefs)
		{
			num = ((40 < num * 2) ? 40 : (num * 2));
		}
		else if (bReduceRefs)
		{
			num = num / 2 + 3;
		}
		num = (bUnlimited ? 99999 : num);
		if (references != 0 && num > 0)
		{
			if (!bManyRefs)
			{
				text += "\n<br/>";
			}
			if (bAddLine)
			{
				text += "\n<br/>";
			}
			text += "<span style='font-weight: normal;'>";
			Color cyan = Color.Cyan;
			object[] vars = new object[1] { references };
			string text2 = TextStorage.TEXTS._GetText(709, 1, vars);
			text += HTML_HELPER.EchoReferencesLink(text2, ItemPos, cyan);
			int num2 = num / dest.Count;
			if (num2 == 0)
			{
				num2 = 1;
				num = dest.Count;
			}
			int num3 = 0;
			int num4 = 0;
			if (0 < dest.Count)
			{
				do
				{
					ELEMENTS_REFERENCES_SUITE eLEMENTS_REFERENCES_SUITE = dest[num4];
					bool flag = eLEMENTS_REFERENCES_SUITE.RefType.DataFileType == DATA_FILES_ENUM.ELEMENTS;
					_ = Color.White;
					Color c;
					string text3;
					switch (eLEMENTS_REFERENCES_SUITE.RefType.DataFileType)
					{
					case DATA_FILES_ENUM.NPCGEN:
						text3 = NPCGEN_LIST.GetInstanceName(eLEMENTS_REFERENCES_SUITE.RefType.param1);
						c = Color.MediumOrchid;
						break;
					case DATA_FILES_ENUM.TASKS:
						text3 = eLEMENTS_REFERENCES_SUITE.GetRefCaption();
						c = ((eLEMENTS_REFERENCES_SUITE.RefType.SubType < ReferenceSubType.TASKS_AWARD_SUCCESS_CAND_ITEMS) ? Color.LightSalmon : Color.LightGreen);
						break;
					default:
						text3 = eLEMENTS_REFERENCES_SUITE.GetRefCaption();
						c = Color.CornflowerBlue;
						break;
					case DATA_FILES_ENUM.ELEMENTS:
					{
						eList eList2 = Lists[eLEMENTS_REFERENCES_SUITE.ListIndex];
						text3 = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
						c = Color.Gold;
						break;
					}
					}
					if (eLEMENTS_REFERENCES_SUITE.Count > 1)
					{
						int count = eLEMENTS_REFERENCES_SUITE.Count;
						string text4 = ")";
						string text5 = " (";
						text3 = string.Concat(text3, string.Concat(text5 + count, text4));
					}
					text3 += ":";
					string text6 = "</span>";
					string text7 = ";'>";
					string text8 = "&nbsp;<span style = 'color: ";
					string text9 = "\n<br/>";
					text = string.Concat(text, string.Concat(string.Concat(string.Concat(string.Concat(text9 + text8, RAE.RSGlobal.Color2HTML(c)), text7), text3), text6));
					if (num4 == dest.Count - 1)
					{
						num2 = num - num3;
					}
					int num5 = ((((num2 >= eLEMENTS_REFERENCES_SUITE.Count) ? eLEMENTS_REFERENCES_SUITE.Count : num2) == 1 && dest.Count > 7) ? 1 : 0);
					bool bOneLine = (byte)num5 != 0;
					eLEMENTS_REFERENCES_SUITE.InitEnumerator(num2);
					REFERENCE_ENTRY next = eLEMENTS_REFERENCES_SUITE.GetNext();
					if (next == null)
					{
						goto IL_035f;
					}
					while (num3 < num)
					{
						text = ((!flag) ? (text + EchoItem(ItemPos, next, eLEMENTS_REFERENCES_SUITE.RefType, bOneLine, IsTaskHint: false, 0, bUnderline: false)) : (text + EchoItem(next.FieldPos, bOneLine)));
						num3++;
						next = eLEMENTS_REFERENCES_SUITE.GetNext();
						if (next != null)
						{
							continue;
						}
						goto IL_035f;
					}
					goto IL_0387;
					IL_035f:
					if (num3 >= num || eLEMENTS_REFERENCES_SUITE.Count > num2)
					{
						goto IL_0387;
					}
					goto IL_037e;
					IL_037e:
					num4++;
					continue;
					IL_0387:
					text += "&nbsp;...";
					if (num3 >= num)
					{
						break;
					}
					goto IL_037e;
				}
				while (num4 < dest.Count);
			}
			text += "</span>";
			if (bManyRefs)
			{
				text += "\n<br/>";
			}
			GC.KeepAlive(this);
			return text;
		}
		GC.KeepAlive(this);
		return "";
	}

	public string GenerateHTMLPreview_References(ITEMPOS ItemPos)
	{
		return GenerateHTMLPreview_References(ItemPos, bManyRefs: true, bReduceRefs: false, bAddLine: false, bUnlimited: false);
	}

	public string EchoItem(HTML_HELPER HtmlData, [MarshalAs(UnmanagedType.U1)] bool bOneLine)
	{
		FIELDPOS linkField = HtmlData.LinkField;
		if (linkField != null && HtmlData.LinkItem == null)
		{
			HtmlData.LinkItem = new ITEMPOS(linkField.l, linkField.e);
		}
		if (HtmlData.ItemInfo == null)
		{
			ITEMPOS linkItem = HtmlData.LinkItem;
			if (linkItem != null)
			{
				ITEMINFO iTEMINFO = (HtmlData.ItemInfo = GetItemInfo(linkItem, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true));
				if (HtmlData.bViewIcon && HtmlData.icon == null)
				{
					string iconName = iTEMINFO.IconName;
					if (iconName != null)
					{
						HtmlData.icon = Icons.GetIcon(iconName, Lists[HtmlData.LinkItem.l].IsTgaIcon, HtmlData.icon_size);
					}
				}
			}
		}
		ITEMINFO itemInfo = HtmlData.ItemInfo;
		if (itemInfo != null)
		{
			if (HtmlData.ID == 0)
			{
				HtmlData.ID = itemInfo.id;
			}
			if (HtmlData.Name == null)
			{
				HtmlData.Name = itemInfo.name;
			}
			Color white = Color.White;
			if (HtmlData.NameColor == white)
			{
				ref Color nameColor = ref HtmlData.NameColor;
				nameColor = HtmlData.ItemInfo.color;
			}
			if (HtmlData.bIconNecessarily && HtmlData.icon == null)
			{
				HtmlData.icon = Icons.GetIcon(null, IsTga: false, 16);
			}
			else
			{
				Image icon = HtmlData.icon;
				if (icon != null && icon.Tag != null)
				{
					string text = "nope";
					if ((string)HtmlData.icon.Tag == text)
					{
						HtmlData.icon = null;
					}
				}
			}
			if (Lists[HtmlData.ItemInfo.pos.l].uListName == "TITLE_CONFIG" || Lists[HtmlData.ItemInfo.pos.l].uListName == "COMPLEX_TITLE_CONFIG")
			{
				Color titleBorderColor = global::RSGlobal.RSGlobal.GetTitleBorderColor(HtmlData.NameColor);
				HtmlData.NameBorderColor = titleBorderColor;
			}
		}
		if (HtmlData.bViewListName)
		{
			ITEMPOS linkItem2 = HtmlData.LinkItem;
			if (linkItem2 != null)
			{
				eList eList2 = Lists[linkItem2.l];
				string listName = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
				HtmlData.ListName = listName;
			}
		}
		HtmlData.FirstListIndexIs1 = CommonStorage.Params.FirstListIndexIs1;
		string result = ((!bOneLine) ? "\n<br/>" : "") + HtmlData.GetItemHtml();
		GC.KeepAlive(this);
		return result;
	}

	public string EchoItem(HTML_HELPER HtmlData)
	{
		return EchoItem(HtmlData, bOneLine: true);
	}

	public unsafe string EchoItem(FIELDPOS fp, [MarshalAs(UnmanagedType.U1)] bool bOneLine)
	{
		object obj = null;
		string text = null;
		string text2 = null;
		string fieldName = GetFieldName(fp.l, fp.f);
		obj = null;
		text = null;
		text2 = null;
		int num = default(int);
		FIELDTYPE fIELDTYPE = default(FIELDTYPE);
		TryGetRefExtraVal(fp, ref obj, ref text, ref text2, &num, &fIELDTYPE);
		HTML_HELPER hTML_HELPER = new HTML_HELPER();
		hTML_HELPER.LinkField = fp;
		hTML_HELPER.extra1 = fieldName;
		hTML_HELPER.extra2 = text;
		hTML_HELPER.bIconNecessarily = true;
		return EchoItem(hTML_HELPER, bOneLine);
	}

	public string EchoItem(ITEMPOS ItemPos, REFERENCE_ENTRY reference, REFERENCE_TYPE_EX RefType, [MarshalAs(UnmanagedType.U1)] bool bOneLine, [MarshalAs(UnmanagedType.U1)] bool IsTaskHint, int item_id, [MarshalAs(UnmanagedType.U1)] bool bUnderline)
	{
		HTML_HELPER hTML_HELPER = new HTML_HELPER();
		switch (RefType.DataFileType)
		{
		case DATA_FILES_ENUM.TASKS:
			if (!IsTaskHint)
			{
				QUEST_INFO qUEST_INFO = (QUEST_INFO)reference.oSpecial;
				hTML_HELPER.ID = qUEST_INFO.id;
				hTML_HELPER.Name = qUEST_INFO.name;
				ref Color nameColor2 = ref hTML_HELPER.NameColor;
				nameColor2 = qUEST_INFO.color;
				hTML_HELPER.icon = qUEST_INFO.image;
				hTML_HELPER.LinkTaskID = qUEST_INFO.id;
			}
			else
			{
				hTML_HELPER.ID = item_id;
				if (ItemPos != null)
				{
					hTML_HELPER.LinkItem = ItemPos;
					hTML_HELPER.bNameUnderline = bUnderline;
				}
				else
				{
					TextStorage tEXTS = TextStorage.TEXTS;
					hTML_HELPER.Name = tEXTS._GetText(151, 0, null);
					Color red2 = Color.Red;
					hTML_HELPER.NameColor = red2;
					hTML_HELPER.bNameBold = true;
				}
			}
			hTML_HELPER.extra2 = reference.Value2;
			break;
		case DATA_FILES_ENUM.NPCGEN:
		{
			ITEMINFO itemInfo2 = GetItemInfo(ItemPos, bUseCache: true, bCheckIsFreeID: false, bCheckHasReferences: false);
			if (itemInfo2 == null)
			{
				return "";
			}
			hTML_HELPER.ID = reference.id;
			NPCGEN_LIST npcGenList = NpcGenList;
			if (npcGenList != null)
			{
				hTML_HELPER.Name = HttpUtility.HtmlEncode(npcGenList.GetAreaName(RefType.param1, RefType.param2, reference));
			}
			hTML_HELPER.bHtmlEncode = false;
			Color white = Color.White;
			string text3 = "</span>";
			string text4 = ";'> ";
			string text5 = "<span style='color: ";
			string name2 = hTML_HELPER.Name;
			hTML_HELPER.Name = string.Concat(name2, string.Concat(string.Concat(string.Concat(text5 + RAE.RSGlobal.Color2HTML(white), text4), reference.GetNpcCoords(bWithRealCoords: false)), text3));
			ReferenceType sectionType = RefType.SectionType;
			if ((sectionType == ReferenceType.NPCGEN_MONSTERS && itemInfo2.item_type != ItemType.PW_MONSTER_ESSENCE) || (sectionType == ReferenceType.NPCGEN_NPCS && itemInfo2.item_type != ItemType.PW_NPC_ESSENCE))
			{
				int index = ((sectionType != ReferenceType.NPCGEN_MONSTERS) ? 1 : 0);
				string text6 = TextStorage.TEXTS._GetText(725, index, null);
				string name3 = hTML_HELPER.Name;
				string text7 = " :: ";
				hTML_HELPER.Name = string.Concat(string.Concat(text6 + itemInfo2.name, text7), name3);
				Color red3 = Color.Red;
				hTML_HELPER.NameColor = red3;
			}
			else
			{
				ref Color nameColor3 = ref hTML_HELPER.NameColor;
				nameColor3 = itemInfo2.color;
			}
			object[] vars = new object[1] { reference.Value2 };
			TextStorage tEXTS2 = TextStorage.TEXTS;
			hTML_HELPER.extra2 = tEXTS2._GetText(717, 0, vars);
			break;
		}
		case DATA_FILES_ENUM.GSHOP:
		case DATA_FILES_ENUM.GSHOP1:
		case DATA_FILES_ENUM.GSHOP2:
		case DATA_FILES_ENUM.EXTRA_DROPS:
		case DATA_FILES_ENUM.GSHOP3:
		{
			ITEMINFO itemInfo = GetItemInfo(ItemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
			hTML_HELPER.ID = reference.id;
			hTML_HELPER.Name = reference.Name;
			if (itemInfo != null)
			{
				ref Color nameColor = ref hTML_HELPER.NameColor;
				nameColor = itemInfo.color;
				if (IsIconsExist(itemInfo.pos.l))
				{
					hTML_HELPER.icon = Icons.GetIcon(itemInfo.IconName, itemInfo.IsTgaIcon, 16);
				}
			}
			else
			{
				Color red = Color.Red;
				hTML_HELPER.NameColor = red;
				string text = TextStorage.TEXTS._GetText(151, 0, null);
				string name = hTML_HELPER.Name;
				hTML_HELPER.Name = string.Concat(name, " " + text);
			}
			string text2 = (hTML_HELPER.extra2 = reference.Value2);
			ReferenceSubType subType = RefType.SubType;
			if (subType == ReferenceSubType.GSHOP_GOODS || subType == ReferenceSubType.GSHOP1_GOODS || subType == ReferenceSubType.GSHOP2_GOODS || subType == ReferenceSubType.GSHOP3_GOODS)
			{
				hTML_HELPER.extra2 = text2 + "€";
			}
			break;
		}
		}
		if (global::RSGlobal.RSGlobal.IsUIntFast(hTML_HELPER.extra1 = reference.Value1))
		{
			hTML_HELPER.extra1 = CommonStorage.GetPieces(global::RSGlobal.RSGlobal.UIntParseFast(hTML_HELPER.extra1));
		}
		GC.KeepAlive(this);
		return EchoItem(hTML_HELPER, bOneLine);
	}

	public unsafe string GetExtraRefValue(FIELDPOS RefFieldPos)
	{
		object dest = null;
		string str = null;
		string ExtraValFieldName = null;
		int num = default(int);
		FIELDTYPE fIELDTYPE = default(FIELDTYPE);
		TryGetRefExtraVal(RefFieldPos, ref dest, ref str, ref ExtraValFieldName, &num, &fIELDTYPE);
		return str;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool TryGetRefExtraVal(FIELDPOS FieldPos, ref object dest, ref string str, ref string ExtraValFieldName, int* ExtraValFieldIndex, FIELDTYPE* ftype)
	{
		if (Lists[FieldPos.l].uListName == "NPC_SELL_SERVICE")
		{
			GC.KeepAlive(this);
			return false;
		}
		int e = FieldPos.e;
		int l = FieldPos.l;
		if (l > -1 && l < ListCount && e > -1 && e < GetItemsCount(l))
		{
			int num = FieldPos.f + 1;
			int l2 = FieldPos.l;
			int num2 = ((num < (nint)Lists[l2].elementTypes.LongLength && GetFieldType(l2, FieldPos.e, num) <= FIELDTYPE.BindedListIndex && IsNumericType(FieldPos.l, num)) ? 1 : 0);
			byte b = (byte)num2;
			bool flag = b != 0;
			if (b != 0)
			{
				if (Game != GAMES.Chibi)
				{
					string text = Lists[FieldPos.l].elementFields[FieldPos.f];
					int num3 = text.IndexOf("_");
					if (num3 > 0)
					{
						string value = text.Substring(0, num3);
						flag = Lists[FieldPos.l].elementFields[num].StartsWith(value);
					}
				}
				if (flag)
				{
					*ExtraValFieldIndex = num;
					if (IsProbField(FieldPos.l, num))
					{
						TextStorage tEXTS = TextStorage.TEXTS;
						ExtraValFieldName = tEXTS._GetText(703, 0, null);
						*ftype = FIELDTYPE.BindedListIndex;
					}
					else if (IsCountField(FieldPos.l, num))
					{
						TextStorage tEXTS2 = TextStorage.TEXTS;
						ExtraValFieldName = tEXTS2._GetText(703, 1, null);
						*ftype = FIELDTYPE.EnumId;
					}
					else
					{
						ExtraValFieldName = NamesConverter.RemoveIndices(GetFieldName(FieldPos.l, num));
					}
					int l3 = FieldPos.l;
					eList[] lists = Lists;
					eList eList2 = lists[l3];
					if (eList2.FieldDataTypes[num].data_type == FIELD_DATA_TYPE_ENUM.Float)
					{
						int e2 = FieldPos.e;
						float valueF = eList2.GetValueF(e2, num);
						GC.KeepAlive(this);
						dest = valueF;
						int numAfterDecimal = 2;
						if ((double)valueF < 0.0001)
						{
							numAfterDecimal = 4;
						}
						str = global::RSGlobal.RSGlobal.ToPercent(valueF, numAfterDecimal);
					}
					else
					{
						int e3 = FieldPos.e;
						int num4 = l3;
						int valueIFast = lists[num4].GetValueIFast(e3, num);
						GC.KeepAlive(this);
						dest = valueIFast;
						if (*ftype == FIELDTYPE.EnumId)
						{
							str = CommonStorage.GetPieces(valueIFast);
						}
						else
						{
							int num5 = valueIFast;
							str = num5.ToString("N0");
						}
					}
					goto IL_02c2;
				}
			}
			*ExtraValFieldIndex = -1;
			goto IL_02c2;
		}
		return false;
		IL_02c2:
		GC.KeepAlive(this);
		return dest != null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsCountField(int l, int f)
	{
		eList eList2 = Lists[l];
		ref string reference = ref eList2.elementFields[f];
		FIELD_DATA_TYPE_ENUM data_type = eList2.FieldDataTypes[f].data_type;
		int num = ((((data_type == FIELD_DATA_TYPE_ENUM.Int || data_type == FIELD_DATA_TYPE_ENUM.UInt) && reference.EndsWith("_num")) || reference.Contains("count") || reference.Contains("amount")) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public void ParseHintFields(StreamReader HintFields_sr)
	{
		eList eList2 = null;
		bool flag = false;
		string text = HintFields_sr.ReadLine();
		if (text != null)
		{
			do
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (text[0] == '#')
					{
						int num = text.IndexOf(":");
						string text2 = ((num <= -1) ? text.Substring(1) : text.Substring(num + 1, text.Length - num - 1));
						string text3 = text2;
						bool flag2 = text3[text3.Length - 1] == '~';
						flag = flag2;
						if (flag2)
						{
							text2 = text2.Substring(0, text2.Length - 1);
						}
						int num2 = get_LI(text2);
						eList2 = ((num2 == -1) ? null : Lists[num2]);
					}
					else if (eList2 != null)
					{
						if (eList2.HintFields == null)
						{
							eList2.HintFields = new List<string>();
						}
						string text4 = text;
						bool flag3 = false;
						if (text[0] == '~')
						{
							flag3 = true;
							text4 = text.Substring(1);
						}
						if (flag)
						{
							flag3 = text4.Contains("$");
						}
						if (flag3)
						{
							int num3 = 0;
							if (0 < (nint)eList2.elementTypes.LongLength)
							{
								do
								{
									if (Regex.IsMatch(eList2.elementFields[num3], text4))
									{
										eList2.HintFields.Add(eList2.elementFields[num3]);
									}
									num3++;
								}
								while (num3 < (nint)eList2.elementTypes.LongLength);
							}
						}
						else
						{
							eList2.HintFields.Add(text4);
						}
					}
				}
				text = HintFields_sr.ReadLine();
			}
			while (text != null);
		}
		HintFields_sr.Close();
		GC.KeepAlive(this);
	}

	public void ParseFieldLimits(StreamReader sr)
	{
		eList eList2 = null;
		string text = sr.ReadLine();
		if (text != null)
		{
			long result = 0L;
			FIELD_LIMITS value = default(FIELD_LIMITS);
			do
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (text[0] == '#')
					{
						int num = text.IndexOf(":");
						string lIST_NAME = ((num <= -1) ? text.Substring(1) : text.Substring(num + 1, text.Length - num - 1));
						int num2 = get_LI(lIST_NAME);
						eList2 = ((num2 == -1) ? null : Lists[num2]);
					}
					else if (eList2 != null)
					{
						if (eList2.FieldLimits == null)
						{
							eList2.FieldLimits = new Dictionary<int, FIELD_LIMITS>();
						}
						string[] array = text.Split(';');
						string text2 = array[0];
						if (text2[0] == '~')
						{
							text2 = text2.Substring(1);
						}
						bool isRegex = text2.Contains("$");
						List<int> fields = eList2.GetFields(text2, isRegex);
						if (fields.Count > 0)
						{
							long result2 = 0L;
							switch (array.Length)
							{
							case 2:
								long.TryParse(array[1], out result);
								break;
							case 3:
								long.TryParse(array[1], out result2);
								long.TryParse(array[2], out result);
								break;
							}
							if (result < result2)
							{
								result = result2;
							}
							List<int>.Enumerator enumerator = fields.GetEnumerator();
							if (enumerator.MoveNext())
							{
								do
								{
									int current = enumerator.Current;
									value.minimum = result2;
									value.maximum = result;
									eList2.FieldLimits.Add(current, value);
								}
								while (enumerator.MoveNext());
							}
						}
					}
				}
				text = sr.ReadLine();
			}
			while (text != null);
		}
		sr.Close();
		GC.KeepAlive(this);
	}

	public void LoadLocalization()
	{
		string text = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
		string text2 = ".csv";
		string text3 = "_UserLang_";
		string gamePrefix = GamePrefix;
		string text4 = "\\UserData\\";
		UserCustomLangFN = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text4, gamePrefix), text3), text), text2);
		StreamReader localization_sr = Localization_sr;
		if (localization_sr != null)
		{
			localization_sr.BaseStream.Position = 0L;
			ParseFieldLang(Localization_sr, bCheckExistence: false);
		}
		if (File.Exists(UserCustomLangFN))
		{
			ParseFieldLang(File.OpenText(UserCustomLangFN), bCheckExistence: true);
		}
		SetGlobalTranslation();
	}

	public void SetGlobalTranslation()
	{
		eList[] lists = Lists;
		int num = 0;
		if (0 < (nint)lists.LongLength)
		{
			do
			{
				lists[num].TranslationGlobal = TranslatedFieldsGlobal;
				num++;
			}
			while (num < (nint)lists.LongLength);
		}
	}

	public void UpdateShortcuts(List<ITEMINFO> Shortcuts)
	{
		int[] array = null;
		ShortcutItems = new Dictionary<int, int[]>(Shortcuts.Count);
		List<ITEMINFO>.Enumerator enumerator = Shortcuts.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ITEMINFO current = enumerator.Current;
				array = null;
				if (!ShortcutItems.TryGetValue(current.pos.l, out array))
				{
					int[] value = new int[1] { current.id };
					ShortcutItems.Add(current.pos.l, value);
				}
				else
				{
					global::RSGlobal.RSGlobal.AddValueToStack(ref array, current.id, 10);
					ShortcutItems[current.pos.l] = array;
				}
			}
			while (enumerator.MoveNext());
		}
		PRIORITY_ITEMS.ShortcutItems = ShortcutItems;
	}

	public int findex(int l, string field_name)
	{
		int result = Lists[l].get_fields(field_name);
		GC.KeepAlive(this);
		return result;
	}

	public int GetIdFast(int l, int e)
	{
		int result = Lists[l].IDs[e];
		GC.KeepAlive(this);
		return result;
	}

	public string GenerateRefineHint(ITEMPOS ItemPos, int f)
	{
		int valueI = GetValueI(ItemPos, f);
		if (valueI == 0)
		{
			string result = TextStorage.TEXTS._GetText(761, 2, null);
			GC.KeepAlive(this);
			return result;
		}
		ITEMPOS iTEMPOS = null;
		int num = FindItemIndexByID(0, valueI);
		if (num > -1)
		{
			iTEMPOS = new ITEMPOS(0, num);
		}
		if (iTEMPOS == null)
		{
			string result2 = TextStorage.TEXTS._GetText(761, 1, null);
			GC.KeepAlive(this);
			return result2;
		}
		if (RAE.RSGlobal.antirecurse_RefinePreview)
		{
			GC.KeepAlive(this);
			return "";
		}
		RAE.RSGlobal.antirecurse_RefinePreview = true;
		try
		{
			StringBuilder stringBuilder = new StringBuilder(20480);
			ParamsClass paramsClass = Params;
			bool previewRefine = paramsClass.PreviewRefine;
			int previewRefineLevel = paramsClass.PreviewRefineLevel;
			paramsClass.PreviewRefine = true;
			int num2 = 1;
			string head;
			do
			{
				Params.PreviewRefineLevel = num2;
				Color dynamicColor = RAE.RSGlobal.GetDynamicColor(num2, 12, IsStrict: true);
				DESC_EX itemHTML = GetItemHTML(ItemPos, IsShopPrice: false, bUnlimited: false, bOnlyRefines: true, null);
				head = itemHTML.head;
				if (Lists[ItemPos.l].ListType != ItemType.PW_WEAPON_ESSENCE)
				{
					if (itemHTML.Refines.Count >= 5)
					{
						string text = null;
						List<string>.Enumerator enumerator = itemHTML.Refines.GetEnumerator();
						if (enumerator.MoveNext())
						{
							do
							{
								string text2 = Regex.Match(enumerator.Current, "\\d+").Groups[0].ToString();
								if (text != null)
								{
									if (text != text2)
									{
										text = null;
										break;
									}
								}
								else
								{
									text = text2;
								}
							}
							while (enumerator.MoveNext());
						}
						if (text != null)
						{
							bool flag = itemHTML.Refines.Count == 6;
							itemHTML.Refines.Clear();
							if (flag)
							{
								itemHTML.Refines.Add(TextStorage.TEXTS.GetText(894, text));
							}
							else
							{
								itemHTML.Refines.Add(TextStorage.TEXTS.GetText(893, text));
							}
						}
					}
				}
				else
				{
					itemHTML.Refines.Reverse();
				}
				string text3 = string.Format("[+{0}]: {1}", num2, string.Join(" | ", itemHTML.Refines));
				string text4 = "<br/>";
				stringBuilder.AppendLine(text4 + HTML_HELPER.EchoTextColored(dynamicColor, bBold: true, text3));
				num2++;
			}
			while (num2 <= 12);
			Params.PreviewRefine = previewRefine;
			Params.PreviewRefineLevel = previewRefineLevel;
			DESC_EX itemHTML2 = GetItemHTML(iTEMPOS, IsShopPrice: false, bUnlimited: false);
			StringBuilder stringBuilder2 = new StringBuilder(40000);
			stringBuilder2.Append("<span style='font-family: Segoe UI, san-serif; background-color: #202020; font-size: 8pt; line-height: 150%;'>");
			stringBuilder2.Append(itemHTML2.head);
			stringBuilder2.Append(itemHTML2.body);
			string text5 = " ]";
			stringBuilder2.AppendLine(string.Concat("<br/>[ " + head, text5));
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.AppendLine(stringBuilder.ToString());
			}
			stringBuilder2.Append(itemHTML2.refs);
			stringBuilder2.Append(itemHTML2.errors);
			stringBuilder2.Append(itemHTML2.duplicates);
			stringBuilder2.Append("\n</span>");
			string result3 = stringBuilder2.ToString();
			GC.KeepAlive(this);
			return result3;
		}
		finally
		{
			RAE.RSGlobal.antirecurse_RefinePreview = false;
		}
	}

	public string GenerateRefineHint(int l, int e, int f)
	{
		return GenerateRefineHint(new ITEMPOS(l, e), f);
	}

	public string GenerateRefineHint(int l, int e)
	{
		string name = "levelup_addon";
		int f = Lists[l].get_fields(name);
		string result = GenerateRefineHint(new ITEMPOS(l, e), f);
		GC.KeepAlive(this);
		return result;
	}

	public string GenerateRefineText(int addonid, int level)
	{
		if (addonid == 0)
		{
			string result = TextStorage.TEXTS._GetText(761, 2, null);
			GC.KeepAlive(this);
			return result;
		}
		ITEMPOS iTEMPOS = null;
		int num = FindItemIndexByID(0, addonid);
		if (num > -1)
		{
			iTEMPOS = new ITEMPOS(0, num);
		}
		if (iTEMPOS == null)
		{
			string result2 = TextStorage.TEXTS._GetText(761, 1, null);
			GC.KeepAlive(this);
			return result2;
		}
		int valueI = GetValueI(iTEMPOS.l, iTEMPOS.e, "param1");
		level = ((level < 1) ? 12 : level);
		object[] array = new object[3];
		string newValue = "";
		string oldValue = "+";
		string text = Addons.GetAddonTitleByID(addonid).Replace(oldValue, newValue);
		array[0] = text;
		int num2 = addonid;
		array[1] = num2.ToString();
		array[2] = Addons.GetRefineBonus(level, valueI).ToString();
		string result3 = TextStorage.TEXTS._GetText(761, 0, array);
		GC.KeepAlive(this);
		return result3;
	}

	public string EchoRefineAddon(int addonid, int level, [MarshalAs(UnmanagedType.U1)] bool disableLinks)
	{
		string text = GenerateRefineText(addonid, level);
		Color lightGreen = Color.LightGreen;
		string result = EchoAddon(addonid, text, lightGreen, disableLinks);
		GC.KeepAlive(this);
		return result;
	}

	public string EchoAddon(int addonid, string text, Color color, [MarshalAs(UnmanagedType.U1)] bool disableLinks)
	{
		HTML_HELPER hTML_HELPER = new HTML_HELPER();
		hTML_HELPER.bViewIcon = false;
		hTML_HELPER.bNameBold = true;
		hTML_HELPER.bViewID = false;
		ITEMPOS linkItem = null;
		int num = FindItemIndexByID(0, addonid);
		if (num > -1)
		{
			linkItem = new ITEMPOS(0, num);
		}
		hTML_HELPER.LinkItem = linkItem;
		hTML_HELPER.Name = text;
		hTML_HELPER.NameColor = color;
		hTML_HELPER.bDisableLinks = disableLinks;
		string itemHtml = hTML_HELPER.GetItemHtml();
		GC.KeepAlive(this);
		return itemHtml;
	}

	public string EchoAddon(int addonid, [MarshalAs(UnmanagedType.U1)] bool disableLinks)
	{
		Color color = Color.FromArgb(7500528);
		string result = EchoAddon(addonid, Addons.GetAddonNameByID(addonid), color, disableLinks);
		GC.KeepAlive(this);
		return result;
	}

	public string EchoAddon(int addonid, string text, [MarshalAs(UnmanagedType.U1)] bool disableLinks)
	{
		ITEMPOS itemPos = null;
		int num = FindItemIndexByID(0, addonid);
		if (num > -1)
		{
			itemPos = new ITEMPOS(0, num);
		}
		ITEMINFO itemInfo = GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		Color color = Color.FromArgb(7500528);
		if (itemInfo != null)
		{
			color = itemInfo.color;
		}
		GC.KeepAlive(this);
		return EchoAddon(addonid, text, color, disableLinks);
	}

	public void SaveFieldsTranslationRegEx(string LocalizedFieldPath)
	{
	}

	public void SetFieldName(int l, string field, string TranslatedField, [MarshalAs(UnmanagedType.U1)] bool bCheckRegex)
	{
		if (string.IsNullOrEmpty(field))
		{
			throw new ArgumentException("Field name cannot be null or empty", "field");
		}
		if (string.IsNullOrEmpty(TranslatedField))
		{
			throw new ArgumentException("Translated field name cannot be null or empty", "TranslatedField");
		}
		if (Lists == null)
		{
			throw new InvalidOperationException("Lists array is not initialized");
		}
		if (l < 0 || l >= Lists.Length)
		{
			throw new ArgumentOutOfRangeException("l", $"List index {l} is out of range");
		}
		if (Lists[l] == null)
		{
			throw new InvalidOperationException($"List at index {l} is not initialized");
		}
		if (TranslatedFieldsGlobal == null)
		{
			TranslatedFieldsGlobal = new FIELDS_TRANSLATER(0, 0);
		}
		if (bCheckRegex)
		{
			field = Regex.Replace(field, "_\\d+", "_$");
			if (Regex.Replace(field, "\\d+", "_$") != field)
			{
				field = Regex.Replace(field, "\\d+", "$");
			}
			if (field.Contains("$") || field.Contains("\\"))
			{
				if (TranslatedField.Contains("$"))
				{
					int num = 1;
					int num2 = 0;
					if (0 < TranslatedField.Length)
					{
						int num3 = 1;
						do
						{
							if (TranslatedField[num2] == '$')
							{
								int num4 = ((num2 < TranslatedField.Length - 1 && ((uint)TranslatedField[num3] > 57u || (uint)TranslatedField[num3] < 48u)) ? 1 : 0);
								if ((byte)num4 != 0 || num2 == TranslatedField.Length - 1)
								{
									int num5 = num;
									num2++;
									num3++;
									TranslatedField = TranslatedField.Insert(num2, num5.ToString());
									num++;
								}
							}
							num2++;
							num3++;
						}
						while (num2 < TranslatedField.Length);
					}
				}
				TranslatedFieldsGlobal.Add(field, TranslatedField, bCheckExistence: true, IsRegex: true);
				goto IL_0238;
			}
		}
		TranslatedFieldsGlobal.Add(field, TranslatedField, bCheckExistence: true, IsRegex: false);
		goto IL_0238;
		IL_0238:
		GC.KeepAlive(this);
	}

	public void SaveAllGlobalTranslation([MarshalAs(UnmanagedType.U1)] bool userData)
	{
		string[] array = new string[ListCount];
		new Dictionary<string, string>();
		int num = 0;
		if (0 < ListCount)
		{
			do
			{
				string newValue = "";
				string oldValue = " ESSENCE";
				Lists[num].uListName.Replace("_", " ").Replace(oldValue, newValue);
				eList eList2 = Lists[num];
				string listName = eList2.ListName;
				string text = ";";
				string text2 = string.Concat(string.Concat("@" + eList2.uListName, text), listName);
				array[num] = text2;
				num++;
			}
			while (num < ListCount);
		}
		string path;
		if (userData)
		{
			path = UserCustomLangFN;
		}
		else
		{
			string text3 = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			string text4 = ".csv";
			string text5 = "_";
			string gamePrefix = GamePrefix;
			string text6 = "\\";
			string text7 = "\\Configs\\";
			path = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text7, gamePrefix), text6), gamePrefix), text5), text3), text4);
		}
		StreamWriter streamWriter = File.CreateText(path);
		streamWriter.WriteLine("2");
		short version = Version;
		streamWriter.WriteLine(version.ToString());
		int listCount = ListCount;
		streamWriter.WriteLine(listCount.ToString());
		streamWriter.WriteLine(TranslatedFieldsGlobal.Count);
		streamWriter.WriteLine("");
		streamWriter.WriteLine(string.Join("\r\n", array));
		streamWriter.WriteLine("");
		streamWriter.WriteLine("#ALL");
		Dictionary<string, string>.Enumerator enumerator = TranslatedFieldsGlobal.TranslatedFields.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				string text8 = ";";
				streamWriter.WriteLine(string.Concat(((KeyValuePair<string, string>)(object)valueType).Key + text8, ((KeyValuePair<string, string>)(object)valueType).Value));
			}
			while (enumerator.MoveNext());
		}
		streamWriter.WriteLine("");
		int num2 = 0;
		if (0 < TranslatedFieldsGlobal.TranslatedFieldsRegEx.Count)
		{
			do
			{
				string text9 = TranslatedFieldsGlobal.TranslatedFieldsRegEx.sRegexes[num2];
				text9 = text9.Replace("(\\d+)", "$");
				string text10 = TranslatedFieldsGlobal.TranslatedFieldsRegEx.Translations[num2];
				if (text9[0] == '^')
				{
					text9 = text9.Substring(1, text9.Length - 2);
				}
				string text11 = ";";
				streamWriter.WriteLine(string.Concat(string.Concat("~" + text9, text11), text10));
				num2++;
			}
			while (num2 < TranslatedFieldsGlobal.TranslatedFieldsRegEx.Count);
		}
		streamWriter.Close();
		GC.KeepAlive(this);
	}

	public void SaveAllGlobalTranslation()
	{
		SaveAllGlobalTranslation(userData: true);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsListWithPages(int l)
	{
		eList eList2 = Lists[l];
		string uListName = eList2.uListName;
		int num = ((eList2.get_fields("pages_2_page_title") > -1 && uListName != "NPC_RANDPROP_SERVICE" && uListName != "NPC_PRIDICTABLE_ENGRAVE_SERVICE") ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public int TryGetPageCount(int l)
	{
		int num = 0;
		do
		{
			num++;
		}
		while (Lists[l].get_fields($"pages_{num}_page_title") > -1);
		num = ((num > 9) ? 9 : num);
		GC.KeepAlive(this);
		return num - 1;
	}

	public unsafe void SetFieldTypesAutomatically(ToolStripProgressBar progress)
	{
		string[] searchedStrings = new string[30]
		{
			"skill", "task", "control", "controller", "strategy", "ctrl", "_repu", "dialog", "icon", "valid_",
			"forbid_", "world", "script", "map_variable", "trans", "area_id", "guid_", "combo_id", "gender", "class",
			"money", "buff_", "character_class_id", "trigger", "_num", "model", "file", "path", "instance", "scene"
		};
		HashSet<string> hashSet = new HashSet<string>(new string[6] { "id_task_in_service", "id_task_out_service", "id_task_matter_service", "id_gatherfood_task_out_service", "id_npc_produce_skill_upgrade_service_1", "sell_to_shop_item_id" });
		int num = 0;
		if (0 < ListCount)
		{
			do
			{
				if (num != ConversationListIndex)
				{
					eList eList2 = Lists[num];
					int num2 = 1;
					if (1 < (nint)eList2.elementTypes.LongLength)
					{
						do
						{
							FIELDTYPE fIELDTYPE = eList2.fieldtypes[num2];
							if (fIELDTYPE <= FIELDTYPE.FieldTypeName || fIELDTYPE == (FIELDTYPE)91)
							{
								string text = eList2.elementFields[num2];
								FIELD_DATA_TYPE_ENUM data_type = eList2.FieldDataTypes[num2].data_type;
								if (data_type != FIELD_DATA_TYPE_ENUM.WString && data_type != FIELD_DATA_TYPE_ENUM.String && data_type != FIELD_DATA_TYPE_ENUM.Double && data_type != FIELD_DATA_TYPE_ENUM.Bool)
								{
									if (text == "file_icon" && eList2.IconFieldIndex < 0)
									{
										eList2.IconFieldIndex = num2;
										if (num2 > 0)
										{
											eList2.fieldtypes[num2] = (FIELDTYPE)93;
										}
									}
									else if (text.Contains("_repu") && text.EndsWith("id"))
									{
										SetFieldType(Lists[num], num2, (FIELDTYPE)10);
									}
									else if (Game == GAMES.JD && (text == "character_combo_id" || text == "character_combo_id2"))
									{
										SetFieldType(Lists[num], num2, (FIELDTYPE)55);
									}
									else if (Game == GAMES.JD && (text == "price" || text == "shop_price"))
									{
										SetFieldType(Lists[num], num2, (FIELDTYPE)13);
									}
									else if (text.Contains("file") && text.Contains("model"))
									{
										SetFieldType(Lists[num], num2, (FIELDTYPE)92);
									}
									else if (text.Contains("icon"))
									{
										FIELDTYPE ftype = DetermineIconType(num, num2);
										SetFieldType(Lists[num], num2, ftype);
									}
									else if (!text.StartsWith("file_") && !text.Contains("_file_") && !text.EndsWith("_file"))
									{
										if ((data_type == FIELD_DATA_TYPE_ENUM.Int || data_type == FIELD_DATA_TYPE_ENUM.UInt) && (text.StartsWith("is_") || text.StartsWith("has_") || text.StartsWith("can_") || text.StartsWith("for_") || text.Contains("_for_") || text.StartsWith("force")) && IsBooleanField(num, num2))
										{
											SetFieldType(Lists[num], num2, (FIELDTYPE)19);
										}
										else if (text.Contains("argb"))
										{
											Lists[num].elementTypes[num2] = "byte:4";
											SetFieldType(Lists[num], num2, (FIELDTYPE)90);
										}
										else if (IsProbField(num, num2))
										{
											SetFieldType(Lists[num], num2, FIELDTYPE.BindedListIndex);
										}
										else if ((text.StartsWith("id_") || text.Contains("_id")) && (hashSet.Contains(text) || text.EndsWith("matter") || !global::RSGlobal.RSGlobal.IsStringContainsAnyStringInArray(text, searchedStrings)))
										{
											int bindedListIndex = -1;
											FIELDTYPE fIELDTYPE2 = TryToFindFieldBindedList(num, num2, null, &bindedListIndex);
											if (fIELDTYPE2 == (FIELDTYPE)97)
											{
												SetFieldBindedList(num, num2, bindedListIndex);
											}
											else
											{
												SetFieldType(Lists[num], num2, fIELDTYPE2);
											}
										}
									}
									else
									{
										SetFieldType(Lists[num], num2, (FIELDTYPE)91);
									}
									if (eList2.fieldtypes[num2] != FIELDTYPE.FieldTypeName)
									{
										SetFieldTypeToSimilarFields(num, num2);
									}
								}
							}
							num2++;
						}
						while (num2 < (nint)eList2.elementTypes.LongLength);
					}
					int listCount = ListCount;
					int value;
					if (num <= 0)
					{
						value = 0;
					}
					else if (listCount <= 0)
					{
						value = 100;
					}
					else
					{
						int num3 = 1 - (int)((double)num / (double)listCount * -99.0);
						num3 = ((num3 > 100) ? 100 : num3);
						value = num3;
					}
					progress.Value = value;
					Application.DoEvents();
				}
				num++;
			}
			while (num < ListCount);
		}
		progress.Value = 0;
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsBooleanField(int l, int f)
	{
		int num = 0;
		if (0 < Lists[l].ItemCount)
		{
			do
			{
				int valueIFast = Lists[l].GetValueIFast(num, f);
				GC.KeepAlive(this);
				if ((uint)valueIFast <= 1u)
				{
					num++;
					continue;
				}
				return false;
			}
			while (num < Lists[l].ItemCount);
		}
		return true;
	}

	public unsafe FIELDTYPE DetermineIconType(int l, int f)
	{
		int num = 0;
		if (0 < Lists[l].ItemCount)
		{
			bool flag = default(bool);
			do
			{
				int valueIFast = Lists[l].GetValueIFast(num, f);
				GC.KeepAlive(this);
				string path = PathData.GetPath((uint)valueIFast, &flag);
				if (string.IsNullOrWhiteSpace(path) || !path.EndsWith(".tga"))
				{
					num++;
					continue;
				}
				return (FIELDTYPE)94;
			}
			while (num < Lists[l].ItemCount);
		}
		GC.KeepAlive(this);
		return (FIELDTYPE)93;
	}

	public void SetFieldTypeToSimilarFields(int l, int f)
	{
		string text = Lists[l].elementFields[f];
		string text2 = "\\d+";
		string text3 = Regex.Replace(text, text2, text2);
		if (text3 == text)
		{
			GC.KeepAlive(this);
			return;
		}
		eList eList2 = Lists[l];
		FIELDTYPE fIELDTYPE = eList2.fieldtypes[f];
		int bindedListIndex = -1;
		if (fIELDTYPE == (FIELDTYPE)97)
		{
			bindedListIndex = eList2.FieldsBindedLists[f][0];
		}
		int num = 1;
		eList2 = Lists[l];
		if (1 >= (nint)eList2.elementTypes.LongLength)
		{
			return;
		}
		do
		{
			if (eList2.fieldtypes[num] <= FIELDTYPE.FieldTypeName)
			{
				string text4 = eList2.elementFields[num];
				if (!(text4 == "—") && !text4.StartsWith("unk") && !text4.StartsWith("_unk") && Regex.IsMatch(text4, text3))
				{
					if (fIELDTYPE == (FIELDTYPE)97)
					{
						SetFieldBindedList(l, num, bindedListIndex);
					}
					else
					{
						SetFieldType(Lists[l], num, fIELDTYPE);
					}
				}
			}
			num++;
			eList2 = Lists[l];
		}
		while (num < (nint)eList2.elementTypes.LongLength);
	}

	public List<vITEMPOS> GetFavoriteItems()
	{
		List<LISTandID> favoriteItems = PRIORITY_ITEMS.GetFavoriteItems(CommonStorage.AParams.FavoriteItemsLimit);
		GC.KeepAlive(this);
		return GetItemsV(favoriteItems);
	}

	public List<vITEMPOS> GetItemsV(List<LISTandID> items)
	{
		List<vITEMPOS> list = new List<vITEMPOS>(items.Count);
		List<LISTandID>.Enumerator enumerator = items.GetEnumerator();
		if (enumerator.MoveNext())
		{
			vITEMPOS item = default(vITEMPOS);
			do
			{
				LISTandID current = enumerator.Current;
				int listCount = ListCount;
				if (current.l < listCount)
				{
					int num = Lists[current.l].IDs.IndexOf(current.id);
					if (num > -1)
					{
						int l = current.l;
						item.l = l;
						item.e = num;
						list.Add(item);
					}
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
		return list;
	}

	public List<LISTandID> GetItemsListAndId(List<vITEMPOS> items)
	{
		List<LISTandID> list = new List<LISTandID>(items.Count);
		List<vITEMPOS>.Enumerator enumerator = items.GetEnumerator();
		if (enumerator.MoveNext())
		{
			LISTandID item = default(LISTandID);
			do
			{
				vITEMPOS current = enumerator.Current;
				if (current.l < ListCount)
				{
					int l = current.l;
					int itemCount = Lists[l].ItemCount;
					if (current.e < itemCount)
					{
						int e = current.e;
						int l2 = current.l;
						int num = Lists[l2].getid(e);
						GC.KeepAlive(this);
						int num2 = num;
						int l3 = current.l;
						item.l = l3;
						num2 = ((num > 1000000) ? 100000 : num2);
						item.id = num2;
						list.Add(item);
					}
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
		return list;
	}

	public ITEMPOS GetItemPos(LISTandID item)
	{
		ITEMPOS result = null;
		int listCount = ListCount;
		if (item.l < listCount)
		{
			int num = Lists[item.l].IDs.IndexOf(item.id);
			if (num > -1)
			{
				result = new ITEMPOS(item.l, num);
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public vITEMPOS GetItemPosV(LISTandID item)
	{
		int listCount = ListCount;
		if (item.l < listCount)
		{
			int num = Lists[item.l].IDs.IndexOf(item.id);
			if (num > -1)
			{
				int l = item.l;
				vITEMPOS result = new vITEMPOS
				{
					l = l,
					e = num
				};
				GC.KeepAlive(this);
				return result;
			}
		}
		vITEMPOS result2 = new vITEMPOS
		{
			l = -1,
			e = -1
		};
		GC.KeepAlive(this);
		return result2;
	}

	public string GenerateItemListHtml(List<vITEMPOS> Items, string Title, List<string> ExtraValues, [MarshalAs(UnmanagedType.U1)] bool bMany, [MarshalAs(UnmanagedType.U1)] bool bMargin, [MarshalAs(UnmanagedType.U1)] bool bViewList, HighlightInfo Highlighting, List<int> lists)
	{
		if (Items != null && (Items.Count != 0 || lists == null || lists.Count != 0))
		{
			string text = "";
			if (Title != null)
			{
				text += "<span style='font-weight: bold'>";
				text += Title;
				text += "</span>";
				Title = Regex.Replace(Title, "<.*?>", "");
				string text2 = ((!Title.EndsWith(":")) ? Title : Title.Substring(0, Title.Length - 1));
				string text3 = "' -->";
				text = string.Concat(text, string.Concat("<!-- title:'" + text2, text3));
			}
			if (lists != null && lists.Count > 0)
			{
				text += "<span style='font-weight: bold'>";
				Color gold = Color.Gold;
				string text4 = TextStorage.TEXTS._GetText(951, 0, null);
				string text5 = "\n<br/>";
				text = string.Concat(text, text5 + HTML_HELPER.EchoTextColored(gold, bBold: true, text4));
				text += "</span>";
				int num = 0;
				if (0 < lists.Count)
				{
					do
					{
						int num2 = lists[num];
						HTML_HELPER hTML_HELPER = new HTML_HELPER();
						eList eList2 = Lists[num2];
						string listName = (global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES ? eList2.uListName : eList2.ListName);
						hTML_HELPER.ListName = listName;
						hTML_HELPER.bMargin = bMargin;
						hTML_HELPER.bViewListIndex = true;
						hTML_HELPER.bViewListName = true;
						hTML_HELPER.bListBold = true;
						hTML_HELPER.bViewID = false;
						hTML_HELPER.ListIndex = num2;
						hTML_HELPER.bHtmlEncode = false;
						if (Highlighting != null && CommonStorage.AParams.HighlightLiveSearchMatches)
						{
							hTML_HELPER.ListName = HTML_HELPER.HighlightText(hTML_HELPER.ListName = HttpUtility.HtmlEncode(hTML_HELPER.ListName), Highlighting.highlight_text);
						}
						int num3 = num;
						byte b = (byte)((num3 - num3 / 3 * 3 != 0) ? 1u : 0u);
						string text6 = "&nbsp;&nbsp;";
						text = string.Concat(text, EchoItem(hTML_HELPER, b != 0) + text6);
						num++;
					}
					while (num < lists.Count);
				}
			}
			if (Items.Count > 0)
			{
				if (lists != null)
				{
					if (lists.Count > 0)
					{
						text += "\n<br/>—";
					}
					string text7 = Items.Count.ToString();
					if (bMany)
					{
						text7 += "+";
					}
					text += "<span style='font-weight: bold'>";
					object[] vars = new object[1] { text7 };
					Color gold2 = Color.Gold;
					string text8 = TextStorage.TEXTS._GetText(951, 1, vars);
					string text9 = "\n<br/>";
					text = string.Concat(text, text9 + HTML_HELPER.EchoTextColored(gold2, bBold: true, text8));
					text += "</span>";
				}
				text += "<span style='font-weight: normal'>";
				int num4 = 0;
				if (0 < Items.Count)
				{
					do
					{
						vITEMPOS vITEMPOS2 = Items[num4];
						HTML_HELPER hTML_HELPER2 = new HTML_HELPER(new ITEMPOS(vITEMPOS2.l, vITEMPOS2.e));
						if (!IsItemExist(hTML_HELPER2.LinkItem))
						{
							goto IL_04cb;
						}
						hTML_HELPER2.bIconNecessarily = true;
						hTML_HELPER2.bMargin = bMargin;
						hTML_HELPER2.bViewReferences = true;
						if (bViewList)
						{
							hTML_HELPER2.bViewListIndex = true;
							hTML_HELPER2.bViewListName = true;
							hTML_HELPER2.bListInTheEnd = true;
						}
						hTML_HELPER2.bHtmlEncode = false;
						if (ExtraValues != null && ExtraValues.Count > 0)
						{
							hTML_HELPER2.extra1 = HttpUtility.HtmlEncode(ExtraValues[num4]);
						}
						if (Highlighting != null && CommonStorage.AParams.HighlightLiveSearchMatches)
						{
							if (Highlighting.highlight_id > 0)
							{
								int num5 = Lists[vITEMPOS2.l].IDs[vITEMPOS2.e];
								if (Highlighting.highlight_id == num5)
								{
									ref Color iDColor = ref hTML_HELPER2.IDColor;
									iDColor = Highlighting.color;
									goto IL_04b5;
								}
							}
							string s = (hTML_HELPER2.Name = HttpUtility.HtmlEncode(GetParsedItemName(hTML_HELPER2.LinkItem)));
							string[] splitted_text = Highlighting.splitted_text;
							if (splitted_text != null)
							{
								hTML_HELPER2.Name = HTML_HELPER.HighlightText(s, splitted_text);
							}
							else
							{
								hTML_HELPER2.Name = HTML_HELPER.HighlightText(s, Highlighting.highlight_text);
							}
						}
						goto IL_04b5;
						IL_04b5:
						text += EchoItem(hTML_HELPER2, text == null);
						goto IL_04cb;
						IL_04cb:
						num4++;
					}
					while (num4 < Items.Count);
				}
				text += "</span>";
			}
			if (bMany)
			{
				text += "\n<br/>&nbsp;&nbsp;...";
			}
			GC.KeepAlive(this);
			return text;
		}
		GC.KeepAlive(this);
		return null;
	}

	public void MakeFieldCategories()
	{
		FieldCategories = new Dictionary<string, string>();
		string value = TextStorage.TEXTS._GetText(780, 1, null);
		FieldCategories.Add("drop_matters_\\d+_id", value);
		string value2 = TextStorage.TEXTS._GetText(780, 2, null);
		FieldCategories.Add("materials_\\d+_id", value2);
		string value3 = TextStorage.TEXTS._GetText(780, 4, null);
		FieldCategories.Add("targets_\\d+_id_to_make", value3);
		string value4 = TextStorage.TEXTS._GetText(780, 6, null);
		FieldCategories.Add("skill_hp75_\\d_id_skill", value4);
		string value5 = TextStorage.TEXTS._GetText(780, 7, null);
		FieldCategories.Add("skill_hp50_\\d_id_skill", value5);
		string value6 = TextStorage.TEXTS._GetText(780, 8, null);
		FieldCategories.Add("skill_hp25_\\d_id_skill", value6);
		GC.KeepAlive(this);
	}

	public Bitmap GetListIcon(int l, int size)
	{
		Bitmap bitmap = ICONS.FreeItemIcon18 ?? ICONS.GetFallbackIcon();
		if (Icons == null || Lists == null || l < 0 || l >= Lists.Length || Lists[l] == null)
		{
			return bitmap;
		}
		string uListName = Lists[l].uListName ?? string.Empty;
		string text = null;
		bool isTga = false;
		if (uListName == "MONSTER_ESSENCE")
		{
			text = "__monster";
		}
		else if (uListName == "NPC_ESSENCE")
		{
			text = "__npc";
		}
		else if (Game == GAMES.PW && uListName == "PET_EGG_ESSENCE")
		{
			text = "宠物蛋.dds";
		}
		else if (IsIconsExist(l) && Lists[l].ItemCount > 0)
		{
			int num;
			int num2;
			if (50 < GetItemsCount(l))
			{
				num = 50;
				num2 = 0;
			}
			else
			{
				num = GetItemsCount(l);
				num2 = 0;
				if (0 >= num)
				{
					goto IL_013e;
				}
			}
			do
			{
				try
				{
					string iconName = GetIconName(l, num2, ref isTga);
					if (Icons.TryGetIcon(iconName, isTga, size, ref bitmap))
					{
						break;
					}
				}
				catch
				{
					// Um item malformado não pode impedir a lista de ser selecionada.
				}
				num2++;
			}
			while (num2 < num);
		}
		else if (l == 0 || uListName.EndsWith("CONFIG"))
		{
			text = "__config";
		}
		goto IL_013e;
		IL_013e:
		if (text != null)
		{
			bitmap = Icons.GetIcon(text, isTga, size);
		}
		GC.KeepAlive(this);
		return bitmap;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsEqualFieldSuites(int l, int f1, int f2)
	{
		eList eList2 = Lists[l];
		string[] elementFields = eList2.elementFields;
		string text = elementFields[f1];
		string text2 = elementFields[f2];
		if (eList2.uListName == "MINE_ESSENCE" && (text.StartsWith("num") || text2.StartsWith("probability")))
		{
			text = "award_" + text;
			text2 = "award_" + text2;
		}
		char[] separator = new char[1] { '_' };
		char[] separator2 = new char[1] { '_' };
		string text3 = text2.Split(separator)[0];
		if (text.Split(separator2)[0] != text3)
		{
			GC.KeepAlive(this);
			return false;
		}
		MatchCollection matchCollection = Regex.Matches(text, "\\d+");
		MatchCollection matchCollection2 = Regex.Matches(text2, "\\d+");
		if (matchCollection.Count != matchCollection2.Count)
		{
			GC.KeepAlive(this);
			return false;
		}
		int num = 0;
		if (0 < matchCollection.Count)
		{
			do
			{
				if (!(matchCollection[num].Value != matchCollection2[num].Value))
				{
					num++;
					continue;
				}
				return false;
			}
			while (num < matchCollection.Count);
		}
		GC.KeepAlive(this);
		return true;
	}

	public string GetOnlyFieldCaption(int l, int f)
	{
		string fieldName = GetFieldName(l, f);
		string[] array = Regex.Split(fieldName, "\\d+");
		int num = (int)((nint)array.LongLength - 1);
		fieldName = ((array[num].Length <= 3) ? RAE.RSGlobal.WithCapitalLetter(NamesConverter.RemoveIndices(fieldName)) : RAE.RSGlobal.WithCapitalLetter(array[(nint)array.LongLength - 1].Trim()));
		GC.KeepAlive(this);
		return fieldName;
	}

	public string GetFieldNameWithoutIndices(int l, int f)
	{
		string result = RAE.RSGlobal.WithCapitalLetter(NamesConverter.RemoveIndices(GetFieldName(l, f)));
		GC.KeepAlive(this);
		return result;
	}

	public void CreateProbFieldsAutomatically()
	{
		List<int> list = null;
		int num = 0;
		if (0 < ListCount)
		{
			do
			{
				if (num != ConversationListIndex && Lists[num].ItemCount != 0)
				{
					list = new List<int>();
					int num2 = 2;
					if (2 < (nint)Lists[num].elementTypes.LongLength)
					{
						do
						{
							if (IsProbField(num, num2))
							{
								list.Clear();
								TryGetSimilarFields(num, num2, ref list, bCheckFieldType: true);
								if (list.Count > 1)
								{
									float num3 = 0f;
									List<int>.Enumerator enumerator = list.GetEnumerator();
									if (enumerator.MoveNext())
									{
										do
										{
											int current = enumerator.Current;
											if (IsProbField(num, current))
											{
												float valueF = Lists[num].GetValueF(0, current);
												GC.KeepAlive(this);
												num3 = (float)((double)valueF + (double)num3);
												continue;
											}
											num3 = 0f;
											break;
										}
										while (enumerator.MoveNext());
									}
									if ((double)Math.Abs((float)(1.0 - (double)num3)) < 0.01)
									{
										int[] fields = list.ToArray();
										AddProbFields(num, fields, 0, 0);
									}
									int index = list.Count - 1;
									num2 = list[index];
								}
							}
							num2++;
						}
						while (num2 < (nint)Lists[num].elementTypes.LongLength);
					}
					if (ProbFieldsSuites.ContainsKey(num))
					{
						ProbFieldsSuites[num].Reverse();
						ProbSuitesNames[num].Reverse();
					}
				}
				num++;
			}
			while (num < ListCount);
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryGetSimilarFields(int l, int f, string fname, ref List<int> fields, [MarshalAs(UnmanagedType.U1)] bool bCheckFieldType)
	{
		string text = Lists[l].elementTypes[f];
		string text2 = "\\d+";
		string text3 = Regex.Replace(fname, text2, text2);
		bool flag = false;
		if (fname == text3)
		{
			if (Game != GAMES.Chibi)
			{
				return false;
			}
			flag = true;
		}
		if (fields == null)
		{
			fields = new List<int>();
		}
		int num = 1;
		string[] elementTypes = Lists[l].elementTypes;
		if (1 < (nint)elementTypes.LongLength)
		{
			do
			{
				if (!bCheckFieldType || text == elementTypes[num])
				{
					string text4 = Lists[l].elementFields[num];
					if ((!flag) ? Regex.IsMatch(text4, text3) : (text4 == fname))
					{
						fields.Add(num);
					}
				}
				num++;
				elementTypes = Lists[l].elementTypes;
			}
			while (num < (nint)elementTypes.LongLength);
		}
		bool result = fields.Count < 0;
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryGetSimilarFields(int l, int f, ref List<int> fields, [MarshalAs(UnmanagedType.U1)] bool bCheckFieldType)
	{
		string fname = Lists[l].elementFields[f];
		return TryGetSimilarFields(l, f, fname, ref fields, bCheckFieldType);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryGetSimilarFields(int l, string fname, ref List<int> fields)
	{
		int num = Lists[l].get_fields(fname);
		bool result = false;
		if (num > -1)
		{
			result = TryGetSimilarFields(l, num, fname, ref fields, bCheckFieldType: true);
		}
		return result;
	}

	public void ConvertItems(int l, ref List<object[]> Items, string[] SourceFields, string[] SourceTypes, [MarshalAs(UnmanagedType.U1)] bool IsDifferentList)
	{
		List<object[]> list = new List<object[]>(ItemCount);
		List<object[]>.Enumerator enumerator = Items.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				object[] current = enumerator.Current;
				eList destList = Lists[l];
				list.Add(ConvertItem(destList, SourceFields, SourceTypes, current, IsDifferentList, Lists[0].IDsHashSet));
			}
			while (enumerator.MoveNext());
		}
		Items = list;
		GC.KeepAlive(this);
	}

	public unsafe int ImportElementsRAE(RAE_DATA_LIST rlist, int* l, ref IMPORT_RESULT ImportResult, [MarshalAs(UnmanagedType.U1)] bool bDetailed, int* firstnewid, int intoExactList)
	{
		List<object[]> list = null;
		int num = 0;
		if (intoExactList > -1)
		{
			*l = intoExactList;
		}
		else
		{
			int num2 = ((Game != GAMES.FW) ? get_LI(rlist.ListName) : rlist.ListIndex);
			if (num2 == -1 || num2 >= ListCount)
			{
				return -1;
			}
			if (num2 == 0 && Game == GAMES.PW && TextStorage.TEXTS.ShowQuestionMessage(805) == DialogResult.No)
			{
				GC.KeepAlive(this);
				return 0;
			}
			*l = num2;
		}
		bool isDifferentList;
		int num3 = (((isDifferentList = rlist.ListName != Lists[*l].uListName) || !RAE.RSGlobal.IsArraysEquals(rlist.elementTypes, Lists[*l].elementTypes)) ? 1 : 0);
		bool flag = (byte)num3 != 0;
		ITEM_REPLACE_MODE iTEM_REPLACE_MODE = (CommonStorage.AParams.PasteAutoSetUniqueID ? ((ITEM_REPLACE_MODE)4) : ITEM_REPLACE_MODE.Merge);
		ITEM_REPLACE_MODE iTEM_REPLACE_MODE2 = iTEM_REPLACE_MODE;
		if (rlist.IsSubitems)
		{
			switch (CommonStorage.AParams.PasteDependenciesMode)
			{
			case DEPENDENCIES_PASTE_MODE.REPLACE_EXISTED_DEPENDENCIES:
				iTEM_REPLACE_MODE2 = ITEM_REPLACE_MODE.ReplaceExisting;
				break;
			case DEPENDENCIES_PASTE_MODE.SKIP_EXISTED_DEPENDENCIES:
				iTEM_REPLACE_MODE2 = ITEM_REPLACE_MODE.SkipExisting;
				break;
			}
		}
		list = rlist.elementValues;
		if (flag)
		{
			ConvertItems(*l, ref list, rlist.elementFields, rlist.elementTypes, isDifferentList);
		}
		int num4 = Lists[*l].ItemCount;
		HashSet<int> hashSet = null;
		HashSet<int> hashSet2 = new HashSet<int>();
		if (iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)4 || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)5 || iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting || iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
		{
			if (rlist.ItemCount > 500)
			{
				hashSet = GetCachedIDs(*l);
			}
			int num5 = 0;
			if (0 < rlist.ItemCount)
			{
				do
				{
					int num6 = rlist.IDs[num5];
					bool flag2;
					if (hashSet == null)
					{
						int current_l = *l;
						flag2 = !IsFreeID(current_l, -1, num6, null, bInAllLists: false);
					}
					else
					{
						flag2 = hashSet.Contains(num6);
					}
					if (flag2 || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)5)
					{
						hashSet2.Add(num5);
						int num7 = (((iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)4 || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)5) && !rlist.ListName.EndsWith("_TYPE")) ? 1 : 0);
						if ((byte)num7 != 0)
						{
							if (hashSet != null)
							{
								if (hashSet.Contains(*firstnewid))
								{
									int item;
									do
									{
										(*firstnewid)++;
										item = *firstnewid;
									}
									while (hashSet.Contains(item));
								}
								hashSet.Add(*firstnewid);
							}
							else
							{
								*firstnewid = GetFreeID(*l, ref *firstnewid);
							}
							list[num5][0] = *firstnewid;
							(*firstnewid)++;
						}
					}
					num5++;
				}
				while (num5 < rlist.ItemCount);
			}
		}
		if (bDetailed)
		{
			ImportResult.ResultList = new IMPORT_RESULT_LIST(*l);
		}
		bool flag3 = false;
		switch (iTEM_REPLACE_MODE2)
		{
		case ITEM_REPLACE_MODE.ReplaceExisting:
		case ITEM_REPLACE_MODE.SkipExisting:
		{
			if (rlist.ItemCount > 500 && (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting || rlist.ItemCount - hashSet2.Count > 500))
			{
				object[] vars = new object[1] { Lists[*l].ListName };
				int[] listsIndices = new int[1] { *l };
				ActionsHistory.stChangeLists(listsIndices, 807, vars);
				flag3 = true;
			}
			int num9 = 0;
			if (0 < rlist.ItemCount)
			{
				do
				{
					int num10;
					if (!hashSet2.Contains(num9))
					{
						num10 = 1;
					}
					else
					{
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting)
						{
							int id = rlist.IDs[num9];
							id = FindItemIndexByID(*l, id);
							if (id <= -1)
							{
								goto IL_04ba;
							}
							if (!flag3)
							{
								int[] itemsindices2 = new int[1] { id };
								ActionsHistory.stChangeItems(*l, itemsindices2, null, null, -1);
							}
							Lists[*l].elementValues[id] = list[num9];
							if (!flag3)
							{
								ActionsHistory.Complete();
							}
							ImportResult.iReplacedItems++;
							if (bDetailed)
							{
								ImportResult.ResultList.ReplacedItems.Add(id);
							}
							goto IL_0585;
						}
						num10 = 0;
					}
					if ((byte)num10 != 0)
					{
						goto IL_04ba;
					}
					goto IL_0585;
					IL_0585:
					ImportResult.iSkippedItems++;
					goto IL_04ae;
					IL_04ba:
					if (!flag3)
					{
						int[] selecteditems_before = new int[1] { num4 - 1 };
						int[] itemsindices3 = new int[1] { num4 };
						ActionsHistory.stAddItems(*l, itemsindices3, selecteditems_before, -1);
					}
					int item2 = Lists[*l].AddItem(list[num9]);
					if (!flag3)
					{
						ActionsHistory.Complete();
					}
					if (rlist.IsSubitems)
					{
						ImportResult.iAddedSubitems++;
					}
					else
					{
						ImportResult.iAddedItems++;
					}
					if (bDetailed)
					{
						ImportResult.ResultList.AddedItems.Add(item2);
					}
					num++;
					num4++;
					goto IL_04ae;
					IL_04ae:
					num9++;
				}
				while (num9 < rlist.ItemCount);
			}
			if (flag3)
			{
				ActionsHistory.Complete();
			}
			break;
		}
		case ITEM_REPLACE_MODE.Merge:
		case (ITEM_REPLACE_MODE)4:
		case (ITEM_REPLACE_MODE)5:
		{
			int[] array = new int[1];
			int num8 = (array[0] = num4 - 1);
			int endval = rlist.ItemCount + num8;
			int[] itemsindices = global::RSGlobal.RSGlobal.IntArray(num4, endval, 1);
			ActionsHistory.stAddItems(*l, itemsindices, array, -1);
			int endval2 = Lists[*l].AddItems(list);
			ActionsHistory.Complete();
			if (rlist.IsSubitems)
			{
				ImportResult.iAddedSubitems += rlist.ItemCount;
			}
			else
			{
				ImportResult.iAddedItems += rlist.ItemCount;
			}
			if (bDetailed)
			{
				int[] collection = global::RSGlobal.RSGlobal.IntArray(num4, endval2, 1);
				ImportResult.ResultList.AddedItems.AddRange(collection);
			}
			num = rlist.ItemCount;
			break;
		}
		}
		if (CommonStorage.AParams.PasteWithDesc)
		{
			if (Descriptions != null && rlist.Descriptions.Count > 0)
			{
				int[] iDs = global::RSGlobal.RSGlobal.IntCollectionToArray(rlist.Descriptions.Keys);
				if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.Merge || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)4 || iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting)
				{
					ActionsHistory.stDesc(iDs);
				}
				int num11 = 0;
				Dictionary<int, string>.Enumerator enumerator = rlist.Descriptions.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						ValueType valueType = enumerator.Current;
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
						{
							byte b = (byte)(hashSet2.Contains(num11) ? 1 : 0);
							num11++;
							if (b != 0)
							{
								continue;
							}
						}
						int key = ((KeyValuePair<int, string>)(object)valueType).Key;
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
						{
							ActionsHistory.stDesc(key);
						}
						Descriptions.SetClean(key, ((KeyValuePair<int, string>)(object)valueType).Value);
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
						{
							ActionsHistory.Complete();
						}
					}
					while (enumerator.MoveNext());
				}
				if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.Merge || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)4 || iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting)
				{
					ActionsHistory.Complete();
				}
			}
			if (Colors != null && rlist.Colors.Count > 0)
			{
				int[] iDs2 = global::RSGlobal.RSGlobal.IntCollectionToArray(rlist.Colors.Keys);
				if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.Merge || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)4 || iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting)
				{
					ActionsHistory.stColor(iDs2);
				}
				int num12 = 0;
				Dictionary<int, int>.Enumerator enumerator2 = rlist.Colors.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					do
					{
						ValueType valueType2 = enumerator2.Current;
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
						{
							byte b2 = (byte)(hashSet2.Contains(num12) ? 1 : 0);
							num12++;
							if (b2 != 0)
							{
								continue;
							}
						}
						int key2 = ((KeyValuePair<int, int>)(object)valueType2).Key;
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
						{
							ActionsHistory.stColor(key2);
						}
						Colors.Change(((KeyValuePair<int, int>)(object)valueType2).Key, ((KeyValuePair<int, int>)(object)valueType2).Value);
						if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.SkipExisting)
						{
							ActionsHistory.Complete();
						}
					}
					while (enumerator2.MoveNext());
				}
				if (iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.Merge || iTEM_REPLACE_MODE2 == (ITEM_REPLACE_MODE)4 || iTEM_REPLACE_MODE2 == ITEM_REPLACE_MODE.ReplaceExisting)
				{
					ActionsHistory.Complete();
				}
			}
		}
		FileChanged = true;
		return num;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsDescsLoaded()
	{
		ITEM_EXT_DESC descriptions = Descriptions;
		int num = ((descriptions != null && descriptions.FileLoaded) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsColorsLoaded()
	{
		ITEM_EXT_COLOR colors = Colors;
		int num = ((colors != null && colors.FileLoaded) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsColorExist(int id)
	{
		int num = ((IsColorsLoaded() && Colors.Colors.ContainsKey(id)) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsDescExist(int id)
	{
		string value = null;
		if (IsDescsLoaded())
		{
			Descriptions.Descriptions.TryGetValue(id, out value);
		}
		bool result = !string.IsNullOrWhiteSpace(value);
		GC.KeepAlive(this);
		return result;
	}

	public string GetItemDesc(int id)
	{
		string value = null;
		if (IsDescsLoaded())
		{
			Descriptions.Descriptions.TryGetValue(id, out value);
		}
		GC.KeepAlive(this);
		return value;
	}

	public void ResetCachedItems(int l, int[] items)
	{
		if (ItemsCache[l] != null)
		{
			int num = 0;
			if (0 < (nint)items.LongLength)
			{
				do
				{
					ItemsCache[l].Remove(items[num]);
					num++;
				}
				while (num < (nint)items.LongLength);
			}
		}
		GC.KeepAlive(this);
	}

	public string[] GetCleanFieldNames(int l, int[] fields)
	{
		if (fields != null)
		{
			int num = fields.Length;
			if (num != 0)
			{
				string[] array = new string[num];
				int num2 = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						array[num2] = Lists[l].elementFields[fields[num2]];
						num2++;
					}
					while (num2 < (nint)array.LongLength);
				}
				return array;
			}
		}
		return null;
	}

	public ITEMPOS FindReferenceParentItem(int parent_id, REFERENCE_TYPE_EX RefType, REFERENCE_ENTRY reference)
	{
		ITEMPOS result = null;
		if (RefType.DataFileType == DATA_FILES_ENUM.ELEMENTS)
		{
			int f = reference.FieldPos.f;
			int e = reference.FieldPos.e;
			result = FindItemPos(GetFieldLists(reference.FieldPos.l, e, f), parent_id);
		}
		else
		{
			ItemType item_type;
			switch (RefType.SectionType)
			{
			case ReferenceType.GSHOP_NPCS:
			case ReferenceType.GSHOP1_NPCS:
			case ReferenceType.GSHOP2_NPCS:
			case ReferenceType.TASKS_NPCS:
			case ReferenceType.GSHOP3_NPCS:
				item_type = ItemType.PW_NPC_ESSENCE;
				goto IL_00e6;
			case ReferenceType.TASKS_TITLES:
				item_type = ItemType.PW_TITLE_CONFIG;
				goto IL_00e6;
			case ReferenceType.TASKS_HOME_ITEMS:
				item_type = ItemType.PW_HOME_ITEM_ENTITY;
				goto IL_00e6;
			case ReferenceType.NPCGEN_NPCS:
			case ReferenceType.NPCGEN_MONSTERS:
				item_type = ItemType.NpcOrMobOrMine;
				goto IL_00e6;
			case ReferenceType.TASKS_MINES:
			case ReferenceType.NPCGEN_MINES:
				item_type = ItemType.PW_MINE_ESSENCE;
				goto IL_00e6;
			case ReferenceType.TASKS_MONSTERS:
			case ReferenceType.EXTRA_DROPS_MONSTERS:
				item_type = ItemType.PW_MONSTER_ESSENCE;
				goto IL_00e6;
			case ReferenceType.GSHOP_MATTERS:
			case ReferenceType.GSHOP1_MATTERS:
			case ReferenceType.GSHOP2_MATTERS:
			case ReferenceType.TASKS_MATTERS:
			case ReferenceType.EXTRA_DROPS_MATTERS:
			case ReferenceType.GSHOP3_MATTERS:
				{
					item_type = ItemType.Matter;
					goto IL_00e6;
				}
				IL_00e6:
				result = FindItemPos(GetLists(item_type), parent_id);
				break;
			}
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckItemErrors(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bFast, ref List<string> details)
	{
		bool flag = false;
		if (!IsItemExist(ItemPos))
		{
			details?.Add("Item not found!");
			GC.KeepAlive(this);
			return false;
		}
		int l = ItemPos.l;
		int e = ItemPos.e;
		int idFast = GetIdFast(l, e);
		if (Game == GAMES.PW)
		{
			ItemType listType = Lists[l].ListType;
			if (idFast > 65534 && Version < 233)
			{
				bool flag2 = MattersListsFast.Contains(l);
				GC.KeepAlive(this);
				if ((flag2 || listType == ItemType.PW_MONSTER_ESSENCE) && !CommonStorage.AParams.DisableTooHighIdErrors)
				{
					flag = (byte)(AddItemError(820, bFast, ref details) ? 1 : 0) != 0;
				}
			}
			bool flag3 = MattersListsFast.Contains(l);
			GC.KeepAlive(this);
			if (flag3)
			{
				int num = Lists[l].get_fields("shop_price");
				if (num > 0)
				{
					int valueIFast = Lists[l].GetValueIFast(e, num);
					GC.KeepAlive(this);
					int gamePricePW = CStorage.GetGamePricePW(valueIFast);
					gamePricePW = ((gamePricePW >= 0) ? gamePricePW : 0);
					int valueI = GetValueI(l, e, "price");
					if (gamePricePW < valueI)
					{
						if (valueI == 1 && (gamePricePW == 1 || gamePricePW == 0))
						{
							goto IL_01e5;
						}
						int num2 = ((AddItemError(962, bFast, ref details) || flag) ? 1 : 0);
						flag = (byte)num2 != 0;
					}
					if (valueI > 195000000)
					{
						int num3 = ((AddItemError(963, bFast, ref details) || flag) ? 1 : 0);
						flag = (byte)num3 != 0;
					}
				}
			}
		}
		goto IL_01e5;
		IL_01e5:
		return flag;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckItemErrors(ITEMPOS ItemPos)
	{
		List<string> details = null;
		return CheckItemErrors(ItemPos, bFast: true, ref details);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool AddItemError(int str_id, [MarshalAs(UnmanagedType.U1)] bool bFast, ref List<string> details)
	{
		if (!bFast)
		{
			if (details == null)
			{
				details = new List<string>();
			}
			string item = TextStorage.TEXTS._GetText(str_id, 0, null);
			details.Add(item);
		}
		GC.KeepAlive(this);
		return true;
	}

	public Color GetItemCategoryColor(LISTandID item)
	{
		ObservableCollection<ITEMS_CATEGORY> itemsCategories = CommonStorage.AParams.ItemsCategories;
		if (itemsCategories != null)
		{
			foreach (ITEMS_CATEGORY item2 in itemsCategories)
			{
				if (item2.Contains(item))
				{
					Color iDBackColor = item2.IDBackColor;
					GC.KeepAlive(this);
					return iDBackColor;
				}
			}
		}
		GC.KeepAlive(this);
		return SpecialColors.ItemDark;
	}

	public int ReplaceTaskID(int oldid, int newid)
	{
		int num = 0;
		object[] vars = new object[2] { oldid, newid };
		ActionsHistory.SubStagesBegin(-1, null, 828, vars);
		int num2 = 1;
		if (1 < ListCount)
		{
			do
			{
				if (num2 != ConversationListIndex)
				{
					int num3 = 2;
					if (2 < (nint)Lists[num2].elementTypes.LongLength)
					{
						do
						{
							if (GetFieldType(num2, num3) == (FIELDTYPE)88)
							{
								int num4 = 0;
								if (0 < Lists[num2].ItemCount)
								{
									do
									{
										int valueIFast = Lists[num2].GetValueIFast(num4, num3);
										GC.KeepAlive(this);
										if (valueIFast == oldid)
										{
											int[] fieldsindices = new int[1] { num3 };
											int[] itemsindices = new int[1] { num4 };
											ActionsHistory.stChangeFields(num2, itemsindices, fieldsindices, -1, null);
											decimal dvalue = newid;
											Lists[num2].SetValue(num4, num3, dvalue);
											ActionsHistory.Complete();
											num++;
										}
										num4++;
									}
									while (num4 < Lists[num2].ItemCount);
								}
							}
							num3++;
						}
						while (num3 < (nint)Lists[num2].elementTypes.LongLength);
					}
				}
				num2++;
			}
			while (num2 < ListCount);
		}
		ActionsHistory.SubStagesComplete(-1, null);
		GC.KeepAlive(this);
		return num;
	}

	public void SaveListsOrdering()
	{
		List<string> list = new List<string>(ListCount);
		int num = 0;
		if (0 < ListCount)
		{
			do
			{
				eList eList2 = Lists[num];
				string text = eList2.uListName;
				byte[] listOffsetData = eList2.listOffsetData;
				if (listOffsetData != null && (nint)listOffsetData.LongLength > 0)
				{
					if (num == Get_NPC_TALK_ListIndex())
					{
						text += ":NPC_TALK_OFFSET";
					}
					else if (num == Get_talk_proc_ListIndex())
					{
						text += ":talk_proc_OFFSET";
					}
					else
					{
						int num2 = Lists[num].listOffsetData.Length;
						string text2 = ":";
						text = string.Concat(text, text2 + num2);
					}
				}
				list.Add(text);
				num++;
			}
			while (num < ListCount);
		}
		global::RSGlobal.RSGlobal.OpenInNotepad(list);
		GC.KeepAlive(this);
	}

	public ELEMENTS_ITEM GetElementsItem(ITEMPOS ItemPos, Size IconSize)
	{
		if (ItemPos == null)
		{
			return null;
		}
		ITEMINFO itemInfo = GetItemInfo(ItemPos, bUseCache: false, bCheckIsFreeID: true, bCheckHasReferences: true);
		ELEMENTS_ITEM eLEMENTS_ITEM = new ELEMENTS_ITEM();
		eLEMENTS_ITEM.ID = itemInfo.id;
		eLEMENTS_ITEM.Name = itemInfo.name;
		ref Color itemColor = ref eLEMENTS_ITEM.ItemColor;
		itemColor = itemInfo.color;
		if (IconSize.Height > 0)
		{
			bool isTgaIcon = itemInfo.IsTgaIcon;
			string iconName = itemInfo.IconName;
			ICONS icons = Icons;
			eLEMENTS_ITEM.ItemIcon = icons.GetIcon(iconName, isTgaIcon, IconSize.Height);
		}
		eLEMENTS_ITEM.RefCount = itemInfo.RefCount;
		eLEMENTS_ITEM.bOcupiedID = itemInfo.bOcupiedID;
		eLEMENTS_ITEM.bHasErrors = itemInfo.bHasErrors;
		eLEMENTS_ITEM.CategoryName = itemInfo.CatName;
		ref Color categoryColor = ref eLEMENTS_ITEM.CategoryColor;
		categoryColor = itemInfo.CatColor;
		eLEMENTS_ITEM.bCustomItem = itemInfo.bCustomItem;
		GC.KeepAlive(this);
		return eLEMENTS_ITEM;
	}

	public ELEMENTS_ITEM GetElementsItem(ItemType item_type, int id, Size IconSize)
	{
		ITEMPOS itemPos = FindItemPos(GetLists(item_type), id);
		return GetElementsItem(itemPos, IconSize);
	}

	public string[] GetDecodedValuesArray(int l, int e, int f)
	{
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		int num;
		switch (fieldType)
		{
		default:
			num = (int)fieldType;
			break;
		case (FIELDTYPE)55:
			num = 4005;
			break;
		case (FIELDTYPE)18:
		case (FIELDTYPE)58:
			num = GetExtraType(l, e, f);
			break;
		}
		int ftype = num;
		string[] decodedValuesArray = DecodedValues.GetDecodedValuesArray(ftype);
		GC.KeepAlive(this);
		return decodedValuesArray;
	}

	public int GetExtraType(int l, int e, int f)
	{
		int value = 0;
		Lists[l].fieldtypes_extra?.TryGetValue(f, out value);
		GC.KeepAlive(this);
		return value;
	}

	public int GetFieldTypeEx(int l, int e, int f, FIELDTYPE ftype)
	{
		if (ftype != (FIELDTYPE)18 && ftype != (FIELDTYPE)58)
		{
			return (int)((ftype == (FIELDTYPE)55) ? ((FIELDTYPE)4005) : ftype);
		}
		return GetExtraType(l, e, f);
	}

	public int GetFieldTypeEx(int l, int e, int f)
	{
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		if (fieldType != (FIELDTYPE)18 && fieldType != (FIELDTYPE)58)
		{
			return (int)((fieldType == (FIELDTYPE)55) ? ((FIELDTYPE)4005) : fieldType);
		}
		return GetExtraType(l, e, f);
	}

	public void ParseFieldSets(StreamReader sr, [MarshalAs(UnmanagedType.U1)] bool bUser)
	{
		while (true)
		{
			switch (sr.BaseStream.ReadByte())
			{
			case 35:
			{
				Stream baseStream = sr.BaseStream;
				long position = baseStream.Position - 1;
				baseStream.Position = position;
				eList eList2 = null;
				bool bNotInterrelated = false;
				string text = sr.ReadLine();
				if (text != null)
				{
					do
					{
						if (!string.IsNullOrWhiteSpace(text))
						{
							if (text[0] == '#')
							{
								int num = text.IndexOf(":");
								string text2 = ((num <= -1) ? text.Substring(1) : text.Substring(num + 1, text.Length - num - 1));
								string text3 = text2;
								bool flag = text3[text3.Length - 1] == '~';
								bNotInterrelated = flag;
								if (flag)
								{
									text2 = text2.Substring(0, text2.Length - 1);
								}
								int num2 = get_LI(text2);
								eList2 = ((num2 == -1) ? null : Lists[num2]);
							}
							else
							{
								eList2?.AddFieldSets(text, bNotInterrelated);
							}
						}
						text = sr.ReadLine();
					}
					while (text != null);
				}
				sr.Close();
				GC.KeepAlive(this);
				return;
			}
			case -1:
				sr.Close();
				GC.KeepAlive(this);
				return;
			}
		}
	}

	public static string DecodePriceJD(uint price)
	{
		if (price == 0)
		{
			return 0u.ToString();
		}
		uint num = price / 10000;
		price = (uint)((int)num * -10000) + price;
		uint num2 = price / 100;
		uint num3 = price - num2 * 100;
		string text = "";
		if (num != 0)
		{
			object[] vars = new object[1] { num };
			string text2 = TextStorage.TEXTS._GetText(857, 0, vars);
			text += text2;
		}
		if (num2 != 0)
		{
			if (text != "")
			{
				text += ", ";
			}
			object[] vars2 = new object[1] { num2 };
			string text3 = TextStorage.TEXTS._GetText(857, 1, vars2);
			text += text3;
		}
		if (num3 != 0)
		{
			if (text != "")
			{
				text += ", ";
			}
			object[] vars3 = new object[1] { num3 };
			string text4 = TextStorage.TEXTS._GetText(857, 2, vars3);
			text += text4;
		}
		return text;
	}

	public void UpdateFastIDs(int[] lists)
	{
		int num = 0;
		if (0 < (nint)lists.LongLength)
		{
			do
			{
				Lists[lists[num]].UpdateFastIDs();
				num++;
			}
			while (num < (nint)lists.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void UpdateFastIDs(ItemType item_type)
	{
		int[] lists = GetLists(item_type);
		UpdateFastIDs(lists);
	}

	public List<IdAndNameManaged> GetIdAndNameArray(ItemType item_type, int[] IDs)
	{
		int[] lists = GetLists(item_type);
		UpdateFastIDs(lists);
		List<IdAndNameManaged> list = new List<IdAndNameManaged>(IDs.Length);
		int num = 0;
		if (0 < (nint)IDs.LongLength)
		{
			IdAndNameManaged item = default(IdAndNameManaged);
			do
			{
				int num2 = IDs[num];
				int num3 = 0;
				if (0 < (nint)lists.LongLength)
				{
					do
					{
						int num4 = lists[num3];
						int num5 = FindItemFast(num4, num2);
						if (num5 <= -1)
						{
							num3++;
							continue;
						}
						eList eList2 = Lists[num4];
						int nameFieldIndex = eList2.NameFieldIndex;
						byte[] name = (byte[])eList2.elementValues[num5][nameFieldIndex];
						item.item_id = num2;
						item.name = name;
						list.Add(item);
						break;
					}
					while (num3 < (nint)lists.LongLength);
				}
				num++;
			}
			while (num < (nint)IDs.LongLength);
		}
		GC.KeepAlive(this);
		return list;
	}

	public int FindItemFast(int l, int id)
	{
		int value = -1;
		if (!Lists[l].IDsFast.TryGetValue(id, out value))
		{
			value = -1;
		}
		GC.KeepAlive(this);
		return value;
	}

	public void ParseSpacesId()
	{
		List<int> list = null;
		List<int> list2 = null;
		Spaces = new Dictionary<ID_SPACE, List<int>>();
		string text = "_hashmap_lists.txt";
		string gamePrefix = GamePrefix;
		string text2 = "\\Data\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text2, gamePrefix), text);
		if (File.Exists(path))
		{
			StreamReader streamReader = File.OpenText(path);
			string text3 = streamReader.ReadLine();
			if (text3 != null)
			{
				do
				{
					if (!string.IsNullOrWhiteSpace(text3))
					{
						int num = text3.IndexOf("|");
						string lIST_NAME = text3.Substring(0, num);
						int num2 = get_LI(lIST_NAME);
						if (num2 > -1)
						{
							string value = text3.Substring(num + 1);
							ID_SPACE iD_SPACE = (ID_SPACE)Enum.Parse(typeof(ID_SPACE), value);
							list = null;
							if (!Spaces.TryGetValue(iD_SPACE, out list))
							{
								Spaces.Add(iD_SPACE, new List<int>(num2));
							}
							else
							{
								list.Add(num2);
							}
							Lists[num2].SpaceId = iD_SPACE;
						}
					}
					text3 = streamReader.ReadLine();
				}
				while (text3 != null);
			}
			streamReader.Close();
		}
		int num3 = 0;
		if (0 < ListCount)
		{
			do
			{
				if (num3 != ConversationListIndex)
				{
					eList eList2 = Lists[num3];
					if (eList2.SpaceId == ID_SPACE.invalid)
					{
						ID_SPACE unknownListSpaceId = GetUnknownListSpaceId(eList2.uListName);
						if (unknownListSpaceId != ID_SPACE.invalid)
						{
							Lists[num3].SpaceId = unknownListSpaceId;
							list2 = null;
							if (!Spaces.TryGetValue(Lists[num3].SpaceId, out list2))
							{
								Spaces.Add(unknownListSpaceId, new List<int>(num3));
							}
							else
							{
								list2.Add(num3);
							}
						}
					}
				}
				num3++;
			}
			while (num3 < ListCount);
		}
		GC.KeepAlive(this);
	}

	public static ID_SPACE GetUnknownListSpaceId(string ListName)
	{
		ID_SPACE result = ID_SPACE.invalid;
		if (ListName.EndsWith("_RECIPE") || ListName.StartsWith("RECIPE_"))
		{
			result = ID_SPACE.recipe_id_index_map;
		}
		else if (ListName.Contains("FACE"))
		{
			result = ID_SPACE.face_id_index_map;
		}
		else if (ListName.EndsWith("_CONFIG"))
		{
			result = ID_SPACE.config_id_index_map;
		}
		else if (ListName.StartsWith("HOME_"))
		{
			result = ID_SPACE.home_id_index_map;
		}
		else if (ListName.EndsWith("_ESSENCE") || ListName.EndsWith("_SERVICE") || ListName.EndsWith("_TYPE"))
		{
			result = ID_SPACE.essence_id_index_map;
		}
		return result;
	}

	public void FillListsArrays()
	{
		if (ListCount != ListIndices.Count)
		{
			ListIndices = new Dictionary<string, int>(Lists.Length);
			int num = 0;
			if (0 < (nint)Lists.LongLength)
			{
				do
				{
					ListIndices.Add(Lists[num].uListName, num);
					num++;
				}
				while (num < (nint)Lists.LongLength);
			}
			CROSS_LISTS = ListIndices;
		}
		if (Game != GAMES.Chibi)
		{
			addons_l = get_LI("EQUIPMENT_ADDON");
		}
		int listCount = ListCount;
		int num2 = listCount;
		int conversationListIndex = ConversationListIndex;
		if (conversationListIndex != -1 && conversationListIndex < listCount)
		{
			num2--;
		}
		AllLists = new int[num2];
		AllListsAndCoversations = new int[listCount];
		List<int> list = new List<int>();
		int num3 = 0;
		int num4 = 0;
		if (0 < ListCount)
		{
			do
			{
				AllListsAndCoversations[num4] = num4;
				if (num4 != ConversationListIndex)
				{
					AllLists[num3] = num4;
					num3++;
					string name = "proc_type";
					if (Lists[num4].get_fields(name) > -1 && Lists[num4].uListName != "RECIPE_ESSENCE")
					{
						global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, num4);
					}
					else if (Lists[num4].uListName.StartsWith("NPC") && Lists[num4].uListName.EndsWith("SERVICE"))
					{
						list.Add(num4);
					}
				}
				num4++;
			}
			while (num4 < ListCount);
		}
		NPCServicesLists = list.ToArray();
		string lIST_NAME = "MINE_ESSENCE";
		string lIST_NAME2 = "NPC_ESSENCE";
		string lIST_NAME3 = "MONSTER_ESSENCE";
		NpcMobMineLists = RAE.RSGlobal.iarr(get_LI(lIST_NAME3), get_LI(lIST_NAME2), get_LI(lIST_NAME));
		switch (Game)
		{
		case GAMES.PW:
		{
			global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, get_LI("QUIVER_ESSENCE"));
			string lIST_NAME4 = "FASHION_SUITE_ESSENCE";
			if (get_LI(lIST_NAME4) != -1)
			{
				global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, get_LI("FASHION_SUITE_ESSENCE"));
			}
			break;
		}
		case GAMES.FW:
			global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, get_LI("DROPTABLE_ESSENCE"));
			break;
		case GAMES.SW:
			global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, get_LI("DROPTABLE_ESSENCE"));
			global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, get_LI("LOOTTABLE_ESSENCE"));
			global::RSGlobal.RSGlobal.AddElementToArray(ref MattersLists, get_LI("PRODUCT_GROUP_ESSENCE"));
			break;
		}
		List<int> list2 = new List<int>();
		list2.AddRange(new int[4]
		{
			get_LI("WEAPON_ESSENCE"),
			get_LI("ARMOR_ESSENCE"),
			get_LI("DECORATION_ESSENCE"),
			get_LI("PROJECTILE_ESSENCE")
		});
		int num5 = get_LI("FLYSWORD_ESSENCE");
		if (num5 > 0)
		{
			list2.Add(num5);
		}
		int num6 = get_LI("SPEAKER_ESSENCE");
		if (num6 > 0)
		{
			list2.Add(num6);
		}
		int num7 = get_LI("AUTOHP_ESSENCE");
		if (num7 > 0)
		{
			list2.Add(num7);
		}
		int num8 = get_LI("AUTOMP_ESSENCE");
		if (num8 > 0)
		{
			list2.Add(num8);
		}
		int num9 = get_LI("FORCE_TOKEN_ESSENCE");
		if (num9 > 0)
		{
			list2.Add(num9);
		}
		int num10 = get_LI("DYNSKILLEQUIP_ESSENCE");
		if (num10 > 0)
		{
			list2.Add(num10);
		}
		int num11 = get_LI("ASTROLABE_ESSENCE");
		if (num11 > 0)
		{
			list2.Add(num11);
		}
		int num12 = get_LI("NEW_ARMOR_ESSENCE");
		if (num12 > 0)
		{
			list2.Add(num12);
		}
		EquipmentLists = list2.ToArray();
		if (RAE.RSGlobal.debug_show_listindex)
		{
			MattersLists = AllLists;
		}
		HashSet<int> hashSet = (MattersListsFast = new HashSet<int>());
		int[] mattersLists = MattersLists;
		if (mattersLists != null)
		{
			hashSet.UnionWith(mattersLists);
		}
		GC.KeepAlive(this);
	}

	public List<ATaskTempl> TryGetQuests(ITEMPOS ItemPos, [MarshalAs(UnmanagedType.U1)] bool bScanSubitems)
	{
		TASKS tasks = Tasks;
		if (tasks != null && tasks.FileLoaded)
		{
			List<ATaskTempl> list = null;
			int num = 1;
			int l = ItemPos.l;
			if (1 < (nint)Lists[l].elementTypes.LongLength)
			{
				do
				{
					if (GetFieldType(l, ItemPos.e, num) == (FIELDTYPE)88)
					{
						int e = ItemPos.e;
						int l2 = ItemPos.l;
						int valueIFast = Lists[l2].GetValueIFast(e, num);
						GC.KeepAlive(this);
						if (valueIFast > 0)
						{
							ATaskTempl quest = Tasks.GetQuest(valueIFast);
							if (quest != null)
							{
								if (list == null)
								{
									list = new List<ATaskTempl>();
								}
								list.Add(quest);
							}
						}
					}
					num++;
					l = ItemPos.l;
				}
				while (num < (nint)Lists[l].elementTypes.LongLength);
			}
			if (list == null && bScanSubitems)
			{
				int num2 = 1;
				int l3 = ItemPos.l;
				if (1 < (nint)Lists[l3].elementTypes.LongLength)
				{
					do
					{
						if (GetFieldType(l3, ItemPos.e, num2) >= (FIELDTYPE)96)
						{
							ITEMPOS iTEMPOS = FindItemPos(ItemPos.l, ItemPos.e, num2);
							if (iTEMPOS != null)
							{
								list = TryGetQuests(iTEMPOS, bScanSubitems: false);
								if (list != null)
								{
									break;
								}
							}
						}
						num2++;
						l3 = ItemPos.l;
					}
					while (num2 < (nint)Lists[l3].elementTypes.LongLength);
				}
			}
			return list;
		}
		return null;
	}

	public List<string> GetGiftItemNames(ITEMPOS ItemPos)
	{
		List<string> list = new List<string>();
		new HashSet<ITEMPOS>();
		List<ATaskTempl> list2 = TryGetQuests(ItemPos, bScanSubitems: false);
		if (list2 != null)
		{
			List<ATaskTempl>.Enumerator enumerator = list2.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					ATaskTempl current = enumerator.Current;
					if (current.m_Award_S == null)
					{
						continue;
					}
					if (current.m_Award_S.m_CandItems != null)
					{
						AWARD_ITEMS_CAND[] candItems = current.m_Award_S.m_CandItems;
						int num = 0;
						if (0 < (nint)candItems.LongLength)
						{
							do
							{
								AWARD_ITEMS_CAND aWARD_ITEMS_CAND = candItems[num];
								if (aWARD_ITEMS_CAND != null && aWARD_ITEMS_CAND.m_AwardItems != null)
								{
									ITEM_WANTED[] awardItems = aWARD_ITEMS_CAND.m_AwardItems;
									int num2 = 0;
									if (0 < (nint)awardItems.LongLength)
									{
										do
										{
											ITEM_WANTED iTEM_WANTED = awardItems[num2];
											if (iTEM_WANTED != null)
											{
												int ulItemTemplId = iTEM_WANTED.m_ulItemTemplId;
												ITEMPOS iTEMPOS = FindItemPos(MattersLists, ulItemTemplId);
												if (iTEMPOS != null)
												{
													string text = GetParsedItemName(iTEMPOS);
													if (iTEM_WANTED.m_ulItemNum > 1)
													{
														string text2 = " - ";
														text = string.Concat(text, text2 + CommonStorage.GetPieces(iTEM_WANTED.m_ulItemNum));
													}
													list.Add(text);
												}
											}
											num2++;
										}
										while (num2 < (nint)awardItems.LongLength);
									}
								}
								num++;
							}
							while (num < (nint)candItems.LongLength);
						}
					}
					if (current.m_Award_S.m_pTitleAward == null || (nint)current.m_Award_S.m_pTitleAward.LongLength <= 0)
					{
						continue;
					}
					TITLE_AWARD[] pTitleAward = current.m_Award_S.m_pTitleAward;
					int num3 = 0;
					if (0 >= (nint)pTitleAward.LongLength)
					{
						continue;
					}
					do
					{
						TITLE_AWARD tITLE_AWARD = pTitleAward[num3];
						if (tITLE_AWARD != null)
						{
							string lIST_NAME = "COMPLEX_TITLE_CONFIG";
							string lIST_NAME2 = "TITLE_CONFIG";
							ITEMPOS iTEMPOS2 = FindItemPos(RAE.RSGlobal.iarr(get_LI(lIST_NAME2), get_LI(lIST_NAME)), tITLE_AWARD.m_ulTitleID);
							if (iTEMPOS2 != null)
							{
								string parsedItemName = GetParsedItemName(iTEMPOS2);
								list.Add(TextStorage.TEXTS.GetText(874, parsedItemName));
							}
						}
						num3++;
					}
					while (num3 < (nint)pTitleAward.LongLength);
				}
				while (enumerator.MoveNext());
			}
		}
		GC.KeepAlive(this);
		return list;
	}

	public int ParseList(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			GC.KeepAlive(this);
			return -1;
		}
		name = name.Trim();
		int num = get_LI(name);
		if (num == -1)
		{
			int num2 = 0;
			if (0 < ListCount)
			{
				do
				{
					if (!(Lists[num2].ListName == name))
					{
						num2++;
						continue;
					}
					num = num2;
					break;
				}
				while (num2 < ListCount);
			}
		}
		GC.KeepAlive(this);
		return num;
	}

	public int[] ParseLists(string[] NameList)
	{
		if (NameList != null)
		{
			int num = NameList.Length;
			if (num != 0)
			{
				List<int> list = new List<int>(num);
				int num2 = 0;
				if (0 < (nint)NameList.LongLength)
				{
					do
					{
						ref string reference = ref NameList[num2];
						int num3;
						if (!global::RSGlobal.RSGlobal.IsUIntFast(reference = reference.Trim()))
						{
							num3 = get_LI(reference);
							if (num3 == -1)
							{
								int num4 = 0;
								if (0 >= ListCount)
								{
									goto IL_0111;
								}
								while (!(Lists[num4].ListName == reference))
								{
									num4++;
									if (num4 < ListCount)
									{
										continue;
									}
									goto IL_0111;
								}
								num3 = num4;
							}
						}
						else
						{
							num3 = global::RSGlobal.RSGlobal.UIntParseFast(reference);
							if (num3 >= ListCount)
							{
								goto IL_0111;
							}
						}
						if (num3 > -1)
						{
							list.Add(num3);
						}
						goto IL_0111;
						IL_0111:
						num2++;
					}
					while (num2 < (nint)NameList.LongLength);
				}
				int[] result = list.ToArray();
				GC.KeepAlive(this);
				return result;
			}
		}
		return null;
	}

	public int[] ParseLists(string NameList)
	{
		if (string.IsNullOrWhiteSpace(NameList))
		{
			GC.KeepAlive(this);
			return null;
		}
		int[] array = null;
		if (!NameList.Contains(" ") && NameList.Contains("-"))
		{
			string[] array2 = NameList.Split('-');
			int num = get_LI(array2[0]);
			int num2 = get_LI(array2[1]);
			if (num > -1 && num2 > -1 && num2 > num)
			{
				array = global::RSGlobal.RSGlobal.IntArray(num, num2, 1);
			}
		}
		if (array == null)
		{
			string[] nameList = NameList.Split(';');
			array = ParseLists(nameList);
		}
		return array;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsSkillField(int l, int e, int f)
	{
		FIELDTYPE fieldType = GetFieldType(l, e, f);
		int num = ((fieldType == (FIELDTYPE)85 || fieldType == (FIELDTYPE)81 || fieldType == (FIELDTYPE)82 || fieldType == (FIELDTYPE)83 || fieldType == (FIELDTYPE)84 || fieldType == (FIELDTYPE)80) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsListWithSkills(int l)
	{
		int num = 2;
		if (2 < (nint)Lists[l].elementTypes.LongLength)
		{
			do
			{
				FIELDTYPE fieldType = GetFieldType(l, -1, num);
				int num2 = ((fieldType == (FIELDTYPE)85 || fieldType == (FIELDTYPE)81 || fieldType == (FIELDTYPE)82 || fieldType == (FIELDTYPE)83 || fieldType == (FIELDTYPE)84 || fieldType == (FIELDTYPE)80) ? 1 : 0);
				if ((byte)num2 == 0)
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < (nint)Lists[l].elementTypes.LongLength);
		}
		return false;
	}

	public List<int> GetFieldsWithSkills(int l)
	{
		List<int> list = new List<int>();
		int num = 2;
		if (2 < (nint)Lists[l].elementTypes.LongLength)
		{
			do
			{
				FIELDTYPE fieldType = GetFieldType(l, -1, num);
				int num2 = ((fieldType == (FIELDTYPE)85 || fieldType == (FIELDTYPE)81 || fieldType == (FIELDTYPE)82 || fieldType == (FIELDTYPE)83 || fieldType == (FIELDTYPE)84 || fieldType == (FIELDTYPE)80) ? 1 : 0);
				if ((byte)num2 != 0)
				{
					list.Add(num);
				}
				num++;
			}
			while (num < (nint)Lists[l].elementTypes.LongLength);
		}
		GC.KeepAlive(this);
		return list;
	}

	public List<int> GetSkillsFromList(int l, List<int> fileds)
	{
		if (fileds != null && fileds.Count != 0)
		{
			HashSet<int> hashSet = new HashSet<int>();
			int num = Lists[l].elementValues.Length;
			int num2 = 0;
			if (0 < num)
			{
				do
				{
					List<int>.Enumerator enumerator = fileds.GetEnumerator();
					if (enumerator.MoveNext())
					{
						do
						{
							int current = enumerator.Current;
							if (l == 0)
							{
								FIELDTYPE fieldType = GetFieldType(0, num2, current);
								int num3 = ((fieldType == (FIELDTYPE)85 || fieldType == (FIELDTYPE)81 || fieldType == (FIELDTYPE)82 || fieldType == (FIELDTYPE)83 || fieldType == (FIELDTYPE)84 || fieldType == (FIELDTYPE)80) ? 1 : 0);
								if ((byte)num3 == 0)
								{
									continue;
								}
							}
							int valueIFast = Lists[l].GetValueIFast(num2, current);
							if (valueIFast > 0 && !hashSet.Contains(valueIFast))
							{
								hashSet.Add(valueIFast);
							}
						}
						while (enumerator.MoveNext());
					}
					num2++;
				}
				while (num2 < num);
			}
			GC.KeepAlive(this);
			return new List<int>(hashSet);
		}
		GC.KeepAlive(this);
		return null;
	}

	public List<int> GetSkillsFromList(int l)
	{
		return GetSkillsFromList(l, GetFieldsWithSkills(l));
	}

	public List<int> GetFields(int l, int e, params FIELDTYPE[] FieldTypes)
	{
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		if (0 < (nint)FieldTypes.LongLength)
		{
			do
			{
				hashSet.Add((int)FieldTypes[num]);
				num++;
			}
			while (num < (nint)FieldTypes.LongLength);
		}
		List<int> list = new List<int>();
		int num2 = 0;
		if (0 < (nint)Lists[l].elementTypes.LongLength)
		{
			do
			{
				if (hashSet.Contains((int)GetFieldType(l, e, num2)))
				{
					list.Add(num2);
				}
				num2++;
			}
			while (num2 < (nint)Lists[l].elementTypes.LongLength);
		}
		GC.KeepAlive(this);
		return list;
	}

	public string GetFieldNameRegex(int l, int f)
	{
		string input = Lists[l].elementFields[f];
		string text = "\\d+";
		string result = Regex.Replace(input, text, text);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldMatch(int l, int f, string reg_ex)
	{
		bool result = Regex.IsMatch(Lists[l].elementFields[f], reg_ex);
		GC.KeepAlive(this);
		return result;
	}

	public void Close([MarshalAs(UnmanagedType.U1)] bool bCollectGarbage, [MarshalAs(UnmanagedType.U1)] bool bSafetyCleaning)
	{
		if (!bSafetyCleaning)
		{
			eList[] lists = Lists;
			int num = 0;
			if (0 < (nint)lists.LongLength)
			{
				do
				{
					lists[num].Close();
					num++;
				}
				while (num < (nint)lists.LongLength);
			}
		}
		Array lists2 = Lists;
		if (lists2 != null)
		{
			Array.Clear(lists2, 0, lists2.Length);
		}
		Lists = null;
		AddonsCollection addons = Addons;
		if (addons != null)
		{
			addons.RefineAddons?.Clear();
			Addons.EquipAddons?.Clear();
			AddonsParts otherAddons = Addons.OtherAddons;
			if (otherAddons != null)
			{
				otherAddons.captions = null;
			}
			Addons = null;
		}
		Skills?.Close();
		FieldCategories?.Clear();
		ShortcutItems?.Clear();
		RecentItems?.Clear();
		ListIndices?.Clear();
		ListTranslation?.Clear();
		if (Localization_sr != null)
		{
			Localization_sr = null;
		}
		FIELDS_TRANSLATER translatedFieldsGlobal = TranslatedFieldsGlobal;
		if (translatedFieldsGlobal != null)
		{
			translatedFieldsGlobal.TranslatedFields.Clear();
			((IDisposable)TranslatedFieldsGlobal.TranslatedFieldsRegEx)?.Dispose();
		}
		Dictionary<int, int[]> similarListsCache = SimilarListsCache;
		if (similarListsCache != null)
		{
			Dictionary<int, int[]>.ValueCollection.Enumerator enumerator = similarListsCache.Values.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					int[] current = enumerator.Current;
					if (current != null)
					{
						Array.Clear(current, 0, current.Length);
					}
				}
				while (enumerator.MoveNext());
			}
			SimilarListsCache.Clear();
			SimilarListsCache = null;
		}
		Dictionary<int, List<int[]>> probFieldsSuites = ProbFieldsSuites;
		if (probFieldsSuites != null)
		{
			Dictionary<int, List<int[]>>.ValueCollection.Enumerator enumerator2 = probFieldsSuites.Values.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				do
				{
					List<int[]> current2 = enumerator2.Current;
					List<int[]>.Enumerator enumerator3 = current2.GetEnumerator();
					if (enumerator3.MoveNext())
					{
						do
						{
							int[] current3 = enumerator3.Current;
							if (current3 != null)
							{
								Array.Clear(current3, 0, current3.Length);
							}
						}
						while (enumerator3.MoveNext());
					}
					current2.Clear();
				}
				while (enumerator2.MoveNext());
			}
			ProbFieldsSuites.Clear();
			ProbFieldsSuites = null;
		}
		Dictionary<int, List<PROB_SUITE_EXTENDED>> probFieldsSuitesEx = ProbFieldsSuitesEx;
		if (probFieldsSuitesEx != null)
		{
			probFieldsSuitesEx.Clear();
			ProbFieldsSuitesEx = null;
		}
		Dictionary<int, int[]> fieldsToEncrypt = FieldsToEncrypt;
		if (fieldsToEncrypt != null)
		{
			Dictionary<int, int[]>.ValueCollection.Enumerator enumerator4 = fieldsToEncrypt.Values.GetEnumerator();
			if (enumerator4.MoveNext())
			{
				do
				{
					_ = enumerator4.Current;
				}
				while (enumerator4.MoveNext());
			}
			FieldsToEncrypt.Clear();
			FieldsToEncrypt = null;
		}
		Dictionary<int, ITEMINFO>[] itemsCache = ItemsCache;
		if (itemsCache != null)
		{
			Dictionary<int, ITEMINFO>[] array = itemsCache;
			int num2 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					ref Dictionary<int, ITEMINFO> reference = ref array[num2];
					reference?.Clear();
					reference = null;
					num2++;
				}
				while (num2 < (nint)array.LongLength);
			}
			Array itemsCache2 = ItemsCache;
			if (itemsCache2 != null)
			{
				Array.Clear(itemsCache2, 0, itemsCache2.Length);
			}
		}
		List<int>[] iDsCache = IDsCache;
		if (iDsCache != null)
		{
			List<int>[] array2 = iDsCache;
			int num3 = 0;
			if (0 < (nint)array2.LongLength)
			{
				do
				{
					array2[num3].Clear();
					num3++;
				}
				while (num3 < (nint)array2.LongLength);
			}
			Array iDsCache2 = IDsCache;
			if (iDsCache2 != null)
			{
				Array.Clear(iDsCache2, 0, iDsCache2.Length);
			}
			IDsCache = null;
		}
		LastAddons?.Clear();
		DecodedValues?.Close();
		MattersListsFast?.Clear();
		StructChangedLists?.Clear();
		Dictionary<ID_SPACE, List<int>> spaces = Spaces;
		if (spaces != null)
		{
			Dictionary<ID_SPACE, List<int>>.ValueCollection.Enumerator enumerator5 = spaces.Values.GetEnumerator();
			if (enumerator5.MoveNext())
			{
				do
				{
					enumerator5.Current.Clear();
				}
				while (enumerator5.MoveNext());
			}
			Spaces.Clear();
		}
		if (bCollectGarbage)
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
		GC.KeepAlive(this);
	}

	public int GetItemSubItemsCount(ITEMPOS ParentItem)
	{
		int item_count = 0;
		GetItemSubItems(ParentItem, ref item_count, bOnlyCount: true, bAllPossibleItems: false, bOnlyItemsAllowed: true);
		if (item_count == -1)
		{
			GetItemSubItems(ParentItem, ref item_count, bOnlyCount: true, bAllPossibleItems: false, bOnlyItemsAllowed: false);
		}
		return (item_count > -1) ? item_count : 0;
	}

	public List<ITEMPOS> GetItemSubItems(ITEMPOS ParentItem, ref int item_count, [MarshalAs(UnmanagedType.U1)] bool bOnlyCount, [MarshalAs(UnmanagedType.U1)] bool bAllPossibleItems, [MarshalAs(UnmanagedType.U1)] bool bOnlyItemsAllowed)
	{
		item_count = 0;
		List<ITEMPOS> list = null;
		bool flag = false;
		string text = null;
		int num = 1;
		int l = ParentItem.l;
		eList[] lists = Lists;
		ref eList reference = ref lists[l];
		switch (lists[l].ListType)
		{
		case ItemType.PW_ENGRAVE_ESSENCE:
		{
			string name6 = "addons_1_id";
			num = reference.get_fields(name6);
			bAllPossibleItems = false;
			bOnlyItemsAllowed = true;
			break;
		}
		case ItemType.PW_RECIPE_ESSENCE:
		{
			string name5 = "materials_1_id";
			num = reference.get_fields(name5);
			break;
		}
		case ItemType.PW_NPC_ESSENCE:
		{
			string name4 = "id_to_discover";
			num = reference.get_fields(name4);
			bAllPossibleItems = true;
			bOnlyItemsAllowed = true;
			break;
		}
		case ItemType.JD_NPC_ESSENCE:
		{
			string name3 = "war_role_config";
			num = reference.get_fields(name3);
			bAllPossibleItems = true;
			bOnlyItemsAllowed = true;
			break;
		}
		case ItemType.ESO_NPC_ESSENCE:
		{
			string name2 = "id_talk_service";
			num = reference.get_fields(name2);
			bAllPossibleItems = true;
			bOnlyItemsAllowed = true;
			break;
		}
		case ItemType.FW_NPC_ESSENCE:
		{
			string name = "id_kingdom_activity_service";
			num = reference.get_fields(name);
			bAllPossibleItems = true;
			bOnlyItemsAllowed = true;
			break;
		}
		}
		int num2 = num;
		int l2 = ParentItem.l;
		if (num < (nint)Lists[l2].elementTypes.LongLength)
		{
			do
			{
				FIELDTYPE fieldType = GetFieldType(l2, num2);
				bool flag2;
				if (!bOnlyItemsAllowed)
				{
					flag2 = fieldType >= (FIELDTYPE)79;
				}
				else
				{
					int num3 = ((fieldType >= (FIELDTYPE)96 || fieldType == (FIELDTYPE)86 || fieldType == (FIELDTYPE)87 || fieldType == (FIELDTYPE)88) ? 1 : 0);
					flag2 = (byte)num3 != 0;
				}
				if (flag2)
				{
					string input = Lists[ParentItem.l].elementFields[num2];
					if (!bAllPossibleItems)
					{
						if (text == null)
						{
							if (!Regex.IsMatch(input, "_\\d+"))
							{
								goto IL_0218;
							}
							string text2 = "\\d+";
							text = Regex.Replace(input, text2, text2);
						}
						else if (!Regex.IsMatch(input, text))
						{
							goto IL_0218;
						}
					}
					flag = true;
					int e = ParentItem.e;
					int l3 = ParentItem.l;
					int valueIFast = Lists[l3].GetValueIFast(e, num2);
					GC.KeepAlive(this);
					if (valueIFast != 0)
					{
						item_count++;
						if (!bOnlyCount && (fieldType >= (FIELDTYPE)96 || fieldType == (FIELDTYPE)86 || fieldType == (FIELDTYPE)87))
						{
							ITEMPOS iTEMPOS = FindItemPos(GetFieldLists(fieldType), valueIFast);
							if (iTEMPOS != null)
							{
								if (list == null)
								{
									list = new List<ITEMPOS>();
								}
								list.Add(iTEMPOS);
							}
						}
					}
				}
				goto IL_0218;
				IL_0218:
				num2++;
				l2 = ParentItem.l;
			}
			while (num2 < (nint)Lists[l2].elementTypes.LongLength);
			if (flag)
			{
				goto IL_0301;
			}
		}
		item_count = -1;
		goto IL_0301;
		IL_0301:
		GC.KeepAlive(this);
		return list;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsListContainSubItems(int l)
	{
		if (!CommonStorage.AParams.ShowSubitemsCountInListView)
		{
			GC.KeepAlive(this);
			return false;
		}
		if (IsListWithPages(l))
		{
			return true;
		}
		if (ListsWithItemsSet == null)
		{
			string[] array = new string[36]
			{
				"NPC_ESSENCE", "NPC_TASK_IN_SERVICE", "NPC_TASK_OUT_SERVICE", "NPC_TASK_MATTER_SERVICE", "NPC_SKILL_SERVICE", "NPC_TRANSMIT_SERVICE", "RECIPE_ESSENCE", "MINE_ESSENCE", "SUITE_ESSENCE", "BIBLE_ESSENCE",
				"TARGET_ITEM_ESSENCE", "ENGRAVE_ESSENCE", "NPC_ENGRAVE_SERVICE", "RANDPROP_ESSENCE", "DYNSKILLEQUIP_ESSENCE", "COMPLEX_TITLE_CONFIG", "POKER_SUITE_ESSENCE", "POKER_ESSENCE", "GOD_EVIL_CONVERT_CONFIG", "STONE_CHANGE_RECIPE",
				"PET_EVOLVED_SKILL_RAND_CONFIG", "POKER_DICE_ESSENCE", "FASHION_SUITE_ESSENCE", "FASHION_BEST_COLOR_CONFIG", "SIGN_AWARD_CONFIG", "ASTROLABE_ESSENCE", "ITEM_PACKAGE_BY_PROFESSION_ESSENCE", "SOLO_TOWER_CHALLENGE_AWARD_PAGE_CONFIG", "SOLO_TOWER_CHALLENGE_AWARD_LIST_CONFIG", "HOME_PRODUCTS_CONFIG",
				"RUNE_ITEM_ESSENCE", "RUNE_SKILL_CONFIG", "PRODUCTION_LINE_CONFIG", "INSTANCE_STAGE_CONFIG", "CAPTURE_ITEM_ESSENCE", "DRIFT_BOTTLE_DROP_CONFIG"
			};
			ListsWithItemsSet = new HashSet<int>();
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					int num2 = get_LI(array[num]);
					if (num2 > -1)
					{
						ListsWithItemsSet.Add(num2);
					}
					num++;
				}
				while (num < (nint)array.LongLength);
			}
		}
		bool result = ListsWithItemsSet.Contains(l);
		GC.KeepAlive(this);
		return result;
	}

	public List<vITEMPOS> GetListItems(int l, [MarshalAs(UnmanagedType.U1)] bool bFromEnd)
	{
		int itemCount = Lists[l].ItemCount;
		List<vITEMPOS> list = new List<vITEMPOS>(itemCount);
		if (bFromEnd)
		{
			int num = itemCount - 1;
			if (num >= 0)
			{
				vITEMPOS item = default(vITEMPOS);
				do
				{
					item.l = l;
					item.e = num;
					list.Add(item);
					num--;
				}
				while (num >= 0);
			}
		}
		else
		{
			int num2 = 0;
			if (0 < itemCount)
			{
				vITEMPOS item2 = default(vITEMPOS);
				do
				{
					item2.l = l;
					item2.e = num2;
					list.Add(item2);
					num2++;
				}
				while (num2 < itemCount);
			}
		}
		GC.KeepAlive(this);
		return list;
	}

	public void stChangeItems(ITEMS_COLLECTION Items, [MarshalAs(UnmanagedType.U1)] bool bChangeDesc)
	{
		List<LISTandID> itemsListAndId = GetItemsListAndId(Items.GetListOfItems());
		(Items.ListAndIdHashes = new HashSet<LISTandID>()).UnionWith(itemsListAndId);
		Items.bChangeDesc = true;
		ActionsHistory.stChangeItems(Items);
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldEmpty(int l, int e, int f)
	{
		eList eList2 = Lists[l];
		ref object reference = ref eList2.elementValues[e][f];
		bool result;
		switch (eList2.FieldDataTypes[f].data_type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
			result = reference.Equals(eList.i0);
			break;
		case FIELD_DATA_TYPE_ENUM.Int16:
			result = (short)reference == 0;
			break;
		case FIELD_DATA_TYPE_ENUM.UInt:
			result = (uint)reference == 0;
			break;
		case FIELD_DATA_TYPE_ENUM.Int64:
			result = (long)reference == 0;
			break;
		case FIELD_DATA_TYPE_ENUM.UInt64:
			result = (ulong)reference == 0;
			break;
		case FIELD_DATA_TYPE_ENUM.Float:
			result = reference.Equals(eList.f0);
			break;
		case FIELD_DATA_TYPE_ENUM.Double:
			result = (double)reference == 0.0;
			break;
		default:
		{
			string text = "";
			result = GetValue(l, e, f) == text;
			break;
		}
		case FIELD_DATA_TYPE_ENUM.Bool:
		{
			result = true;
			byte[] array = (byte[])reference;
			int num = 0;
			int num2 = array.Length;
			if (0 >= num2)
			{
				break;
			}
			do
			{
				if (array[num] == 0)
				{
					num++;
					continue;
				}
				result = false;
				break;
			}
			while (num < num2);
			break;
		}
		}
		GC.KeepAlive(this);
		return result;
	}

	public List<PROB_SUITE_EXTENDED> ProbSuitesGetAllItemValues(ITEMPOS ItemPos)
	{
		if (ProbFieldsSuitesEx == null)
		{
			ProbFieldsSuitesEx = new Dictionary<int, List<PROB_SUITE_EXTENDED>>();
		}
		List<PROB_SUITE_EXTENDED> probFieldsSuitesEx = GetProbFieldsSuitesEx(ItemPos.l);
		List<PROB_SUITE_EXTENDED>.Enumerator enumerator = probFieldsSuitesEx.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				PROB_SUITE_EXTENDED current = enumerator.Current;
				current.ValuesList = new List<PROB_VALUES>(current.fields.Length);
				int num = 0;
				if (0 < (nint)current.fields.LongLength)
				{
					do
					{
						current.TryAddValues(ItemPos, num);
						num++;
					}
					while (num < (nint)current.fields.LongLength);
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
		return probFieldsSuitesEx;
	}

	public PROB_ONE_FIELD_SET GetSuiteByProb(ITEMPOS ItemPos, int f)
	{
		PROB_ONE_FIELD_SET result = null;
		if (ProbFieldsSuitesEx == null)
		{
			ProbFieldsSuitesEx = new Dictionary<int, List<PROB_SUITE_EXTENDED>>();
		}
		List<PROB_SUITE_EXTENDED> probFieldsSuitesEx = GetProbFieldsSuitesEx(ItemPos.l);
		if (probFieldsSuitesEx != null)
		{
			List<PROB_SUITE_EXTENDED>.Enumerator enumerator = probFieldsSuitesEx.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					PROB_SUITE_EXTENDED current = enumerator.Current;
					current.ValuesList = new List<PROB_VALUES>(current.fields.Length);
					int num = Array.IndexOf(current.fields, f);
					if (num > -1)
					{
						result = new PROB_ONE_FIELD_SET(current.FieldList[num], current.GetValues(ItemPos, num));
						break;
					}
				}
				while (enumerator.MoveNext());
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public List<PROB_SUITE_EXTENDED> GetProbFieldsSuitesEx(int l)
	{
		List<PROB_SUITE_EXTENDED> list = null;
		if (ProbFieldsSuitesEx == null)
		{
			ProbFieldsSuitesEx = new Dictionary<int, List<PROB_SUITE_EXTENDED>>();
		}
		list = null;
		if (ProbFieldsSuitesEx.TryGetValue(l, out list))
		{
			GC.KeepAlive(this);
			return list;
		}
		if (!GetProbFieldsSuites().ContainsKey(l))
		{
			GC.KeepAlive(this);
			return null;
		}
		list = new List<PROB_SUITE_EXTENDED>(ProbFieldsSuites[l].Count);
		List<int[]>.Enumerator enumerator = ProbFieldsSuites[l].GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				int[] current = enumerator.Current;
				PROB_SUITE_EXTENDED pROB_SUITE_EXTENDED = new PROB_SUITE_EXTENDED(Lists[l]);
				pROB_SUITE_EXTENDED.fields = current;
				int id_offset = 0;
				int num = 0;
				int val2_offset = 0;
				if ((uint)((pROB_SUITE_EXTENDED.field_count = current[1] - current[0]) - 2) > 2u)
				{
					pROB_SUITE_EXTENDED.IsFixedSize = true;
				}
				else
				{
					bool flag = false;
					int num2 = current[1] - 1;
					if (num2 > current[0])
					{
						do
						{
							int num3 = current[1];
							int num4 = num2 - num3;
							if (!flag)
							{
								flag = !IsEqualFieldSuites(l, num2, num3);
							}
							FIELDTYPE fieldType = GetFieldType(l, -1, num2);
							if (!pROB_SUITE_EXTENDED.IsItemPresent && (fieldType >= (FIELDTYPE)96 || fieldType == (FIELDTYPE)87))
							{
								pROB_SUITE_EXTENDED.AvailableLists = GetFieldLists(l, -1, num2);
								pROB_SUITE_EXTENDED.IsItemPresent = true;
								id_offset = num4;
							}
							else
							{
								if (flag)
								{
									num4 = pROB_SUITE_EXTENDED.field_count + num4;
								}
								if (num == 0)
								{
									num = num4;
								}
								else
								{
									val2_offset = num4;
								}
							}
							num2--;
						}
						while (num2 > current[0]);
					}
				}
				int num5 = 0;
				if (0 < (nint)current.LongLength)
				{
					do
					{
						PROB_FIELDS item = new PROB_FIELDS(pROB_SUITE_EXTENDED.field_count, current[num5], id_offset, num, val2_offset);
						pROB_SUITE_EXTENDED.FieldList.Add(item);
						num5++;
					}
					while (num5 < (nint)current.LongLength);
				}
				list.Add(pROB_SUITE_EXTENDED);
			}
			while (enumerator.MoveNext());
		}
		ProbFieldsSuitesEx.Add(l, list);
		GC.KeepAlive(this);
		return list;
	}

	public void CalculateMaxFieldsValues(int l)
	{
	}

	[SpecialName]
	protected void raise_OnStatusChanged(string value0)
	{
		_003Cbacking_store_003EOnStatusChanged?.Invoke(value0);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryCreateNewStructureSmart(string KnownFileName, string sExcludedLists)
	{
		eListCollection eListCollection2 = new eListCollection(KnownFileName, bMultithread: true);
		List<string> list = new List<string>();
		BinaryReader binaryReader = new BinaryReader(File.OpenRead(FileName));
		int[] array = ParseLists(sExcludedLists);
		int[] allLists = AllLists;
		int num = 0;
		if (0 < (nint)allLists.LongLength)
		{
			do
			{
				int num2 = allLists[num];
				if (array == null || array.Length == 0 || Array.IndexOf(array, num2) <= -1)
				{
					string uListName = Lists[num2].uListName;
					eList eList2 = eListCollection2[uListName];
					if (eList2 != null && Lists[num2].item_size != eList2.item_size)
					{
						int num3 = 0;
						num3 = ((!(uListName == "SPECIAL_ID_CONFIG")) ? num3 : 0);
						int listItemSize = eList.GetListItemSize(Lists[num2], skipStrings: false);
						int num4 = -1;
						eList eList3 = null;
						FalseOrTrueOrNotSet falseOrTrueOrNotSet = FalseOrTrueOrNotSet.NotSet;
						bool flag = false;
						while ((falseOrTrueOrNotSet == FalseOrTrueOrNotSet.NotSet || flag) && num3 < eList2.ItemCount)
						{
							falseOrTrueOrNotSet = FalseOrTrueOrNotSet.NotSet;
							flag = false;
							int id = eList2.getid(num3);
							int num5 = FindItemIndexByID(num2, id);
							if (num5 == -1)
							{
								num3++;
								continue;
							}
							eList eList4 = new eList();
							eList4.elementTypes = global::RSGlobal.RSGlobal.CloneArray(eList2.elementTypes);
							eList4.elementFields = global::RSGlobal.RSGlobal.CloneArray(eList2.elementFields);
							eList4._elementTypes = global::RSGlobal.RSGlobal.CloneArray(eList2._elementTypes);
							eList4._elementFields = global::RSGlobal.RSGlobal.CloneArray(eList2._elementFields);
							(eList4.elementValues = new object[1][])[0] = new object[(nint)eList4.elementTypes.LongLength + 1];
							long offset = Lists[num2].d_elementOffsets[num5];
							binaryReader.BaseStream.Seek(offset, SeekOrigin.Begin);
							_ = binaryReader.BaseStream.Position;
							int num6 = 0;
							int num7 = 0;
							int num8 = 0;
							while (true)
							{
								long num9 = binaryReader.BaseStream.Position;
								if (num8 >= (nint)eList2.elementTypes.LongLength || flag)
								{
									break;
								}
								object obj_val = eList.readValue(binaryReader, eList4.elementTypes[num7]);
								if (num8 > eList2.NameFieldIndex && !((num8 <= -1) ? "" : eList2.elementTypes[num8]).StartsWith("wstring"))
								{
									string value = eList.GetValue(obj_val, eList4.elementTypes[num7], roundTrip: false);
									string value2 = eList2.GetValue(0, num8, roundTrip: false);
									eList eList5 = null;
									bool flag2;
									if (flag2 = value != value2)
									{
										eList5 = new eList();
										eList5.elementTypes = global::RSGlobal.RSGlobal.CloneArray(eList4.elementTypes);
										eList5.elementFields = global::RSGlobal.RSGlobal.CloneArray(eList4.elementFields);
										eList5._elementTypes = global::RSGlobal.RSGlobal.CloneArray(eList4._elementTypes);
										eList5._elementFields = global::RSGlobal.RSGlobal.CloneArray(eList4._elementFields);
									}
									if (value != value2)
									{
										string value4;
										do
										{
											binaryReader.BaseStream.Position = num9;
											int value3 = binaryReader.ReadInt32();
											AddField(eList4, value3, num7);
											num9 += 4;
											num7++;
											value4 = eList.GetValue(eList.readValue(binaryReader, eList4.elementTypes[num7]), eList4.elementTypes[num7], roundTrip: false);
											if (eList.GetListItemSize(eList4, skipStrings: false) > listItemSize)
											{
												flag = true;
												eList4.elementTypes = eList5.elementTypes;
												eList4.elementFields = eList5.elementFields;
												eList4._elementTypes = eList5._elementTypes;
												eList4._elementFields = eList5._elementFields;
												break;
											}
										}
										while (value4 != value2);
									}
									if (flag2 && !flag)
									{
										num6++;
									}
								}
								num7++;
								num8++;
							}
							int listItemSize2 = eList.GetListItemSize(eList4, skipStrings: false);
							int num10 = eList.GetListItemSize(Lists[num2], skipStrings: false) - listItemSize2;
							if (num10 != 0)
							{
								int num11 = num10 % 4;
								if (num11 > 0)
								{
									num10 -= num11;
								}
								int num12 = num10 / 4;
								if (num12 > 0)
								{
									int num13 = num12;
									do
									{
										AddField(eList4, "int", eList4.elementTypes.Length);
										num13--;
									}
									while (num13 != 0);
								}
								else if (num12 != 0)
								{
									uint num14 = (uint)(-num12);
									do
									{
										RAE.RSGlobal.RemoveArrayLastElement(ref eList4.elementTypes);
										RAE.RSGlobal.RemoveArrayLastElement(ref eList4.elementFields);
										RAE.RSGlobal.RemoveArrayLastElement(ref eList4._elementTypes);
										RAE.RSGlobal.RemoveArrayLastElement(ref eList4._elementFields);
										num14--;
									}
									while (num14 != 0);
								}
								if (num11 > 0)
								{
									string type = "byte:" + num11;
									AddField(eList4, type, eList4.elementTypes.Length);
								}
							}
							falseOrTrueOrNotSet = FalseOrTrueOrNotSet.True;
							if (num6 > num4)
							{
								eList3 = eList4;
								num4 = num6;
							}
							num3++;
						}
						if (falseOrTrueOrNotSet == FalseOrTrueOrNotSet.True)
						{
							Lists[num2].elementTypes = eList3.elementTypes;
							Lists[num2].elementFields = eList3.elementFields;
							Lists[num2]._elementTypes = eList3._elementTypes;
							Lists[num2]._elementFields = eList3._elementFields;
							long listOffset = Lists[num2].listOffset;
							binaryReader.BaseStream.Position = listOffset;
							ReadList(binaryReader, Game, Version, num2, ref Lists, ConversationListIndex, bReadOffset: true, domesticPW);
							bool flag3 = !flag;
							string text = "]";
							string text2 = "::[";
							list.Add(string.Concat(string.Concat(string.Concat(flag3 + text2, num2), text), uListName));
						}
						else
						{
							list.Add("false::" + uListName);
						}
						string a_ = $"{num2}/{ListCount}";
						_003Cbacking_store_003EOnStatusChanged?.Invoke(a_);
					}
				}
				num++;
			}
			while (num < (nint)allLists.LongLength);
		}
		MattersReferencesBase = new Dictionary<int, List<int>>();
		int[] allLists2 = AllLists;
		int num15 = 0;
		if (0 < (nint)allLists2.LongLength)
		{
			do
			{
				int num16 = allLists2[num15];
				Lists[num16].References = null;
				Lists[num16].FieldsBindedLists = null;
				Lists[num16].CreateFastDataTypes();
				Lists[num16].UpdateIDs();
				eList eList6 = Lists[num16];
				eList6.fieldtypes = new FIELDTYPE[(nint)eList6.elementFields.LongLength];
				SetFieldsTypes(num16, bSetSpecilaTypes: true);
				num15++;
			}
			while (num15 < (nint)allLists2.LongLength);
		}
		binaryReader.Close();
		ResetCachedLists();
		UpdateElementsReferences();
		global::RSGlobal.RSGlobal.OpenInNotepad(list);
		GC.KeepAlive(this);
		return true;
	}

	public string GetClassNameJD(int ClassID)
	{
		string text = null;
		ITEMPOS classItemPos = GetClassItemPos(ClassID);
		if (classItemPos != null)
		{
			text = GetParsedItemName(classItemPos);
		}
		if (text == null)
		{
			text = TextStorage.TEXTS._GetText(151, 0, null);
		}
		GC.KeepAlive(this);
		return text;
	}

	public int GetClassItemIdByClassId(int ClassID)
	{
		int result = 0;
		ITEMPOS classItemPos = GetClassItemPos(ClassID);
		if (classItemPos != null)
		{
			result = getid(classItemPos);
		}
		return result;
	}

	public ITEMPOS GetClassItemPos(int ClassID)
	{
		int num = get_LI("CHARACTER_CLASS_CONFIG");
		ITEMPOS result = null;
		int num2 = 0;
		if (0 < Lists[num].ItemCount)
		{
			do
			{
				if (GetValueI(num, num2, "character_class_id") != ClassID)
				{
					num2++;
					continue;
				}
				result = new ITEMPOS(num, num2);
				break;
			}
			while (num2 < Lists[num].ItemCount);
		}
		return result;
	}

	public int GetClassIdByClassItem(int ItemID)
	{
		int num = get_LI("CHARACTER_CLASS_CONFIG");
		int result = 0;
		ITEMPOS iTEMPOS = null;
		int num2 = FindItemIndexByID(num, ItemID);
		if (num2 > -1)
		{
			iTEMPOS = new ITEMPOS(num, num2);
		}
		if (iTEMPOS != null)
		{
			result = GetValueI(iTEMPOS, "character_class_id");
		}
		return result;
	}

	public List<EnumEntry> ParseEnumsFile()
	{
		List<EnumEntry> list = new List<EnumEntry>();
		string text = ".c";
		short version = Version;
		string text2 = "_enums_v";
		string gamePrefix = GamePrefix;
		string text3 = "\\";
		string text4 = "\\Configs\\";
		string path = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text4, gamePrefix), text3), gamePrefix), text2), version), text);
		if (!File.Exists(path))
		{
			GC.KeepAlive(this);
			return null;
		}
		StreamReader streamReader = File.OpenText(path);
		string input = streamReader.ReadToEnd();
		input = RSCommon.RemoveComments(input);
		MatchCollection matchCollection = Regex.Matches(input, "enum[ \\t]+([A-Z0-9_]+)[\\s\\S]+?{([\\s\\S]+?)}", RegexOptions.Multiline);
		streamReader.Close();
		EnumToStrId = new Dictionary<string, int>(matchCollection.Count);
		string[] searchedStrings = new string[3] { "_INT=", "_COUNT", "_NUM" };
		foreach (Match item in matchCollection)
		{
			string value = item.Groups[1].Value;
			char[] trimChars = new char[4] { ' ', '\r', '\n', '\t' };
			string text5 = item.Groups[2].Value.Trim(trimChars);
			text5 = text5.Replace(" ", "");
			string[] array = text5.Split(',');
			if (array.Length == 0)
			{
				continue;
			}
			bool flag;
			if (!(flag = value.Contains("MASK")) && (nint)array.LongLength >= 3 && !value.Contains("ENUM"))
			{
				int num = (((array[0].EndsWith("=1") && array[2].EndsWith("=4")) || (array[0].EndsWith("=0x1") && array[2].EndsWith("=0x4"))) ? 1 : 0);
				flag = (byte)num != 0;
			}
			int num2 = array.Length;
			if (num2 > 1)
			{
				num2 = (string.IsNullOrWhiteSpace(array[num2 - 1]) ? (num2 - 1) : num2);
				for (int i = Math.Max((int)((nint)array.LongLength - 3), 0); i < (nint)array.LongLength; i++)
				{
					if (global::RSGlobal.RSGlobal.IsStringContainsAnyStringInArray(array[i], searchedStrings))
					{
						num2--;
					}
				}
			}
			if (num2 == 0)
			{
				continue;
			}
			EnumEntry enumEntry = new EnumEntry();
			enumEntry.EnumName = value;
			enumEntry.Members = new EnumMember[num2];
			decimal num3 = default(decimal);
			for (int j = 0; j < num2; j++)
			{
				string text6 = array[j].Trim();
				if (text6.Contains("="))
				{
					string[] array2 = text6.Split('=');
					text6 = array2[0].Trim();
					string text7 = array2[1].Trim();
					num3 = ((!text7.StartsWith("0x")) ? decimal.Parse(text7) : ((decimal)(int)new Int32Converter().ConvertFromString(text7)));
					if (!flag && j > 0)
					{
						decimal num4 = 4m;
						if (enumEntry.Members[j - 1].Value == num4)
						{
							decimal num5 = 8m;
							flag = num3 == num5 || flag;
						}
					}
				}
				enumEntry.Members[j] = new EnumMember();
				enumEntry.Members[j].Name = text6;
				enumEntry.Members[j].Value = num3;
				++num3;
			}
			enumEntry.IsMask = flag;
			list.Add(enumEntry);
		}
		GC.KeepAlive(this);
		return list;
	}

	public void CreateTranslationForEnumsAndMasks([MarshalAs(UnmanagedType.U1)] bool autoTranslate)
	{
		UniversalTranslator.SwitchTranslator(bUseYandex: true);
		UniversalTranslator.Init();
		List<EnumEntry> list = ParseEnumsFile();
		EnumsTranslations = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>(list.Count);
		TextInfo textInfo = Application.CurrentCulture.TextInfo;
		List<EnumEntry>.Enumerator enumerator = list.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				EnumEntry current = enumerator.Current;
				string text = current.EnumName.ToLowerInvariant();
				string text2 = null;
				string text3 = null;
				string text4 = null;
				int num = text.LastIndexOf("_");
				if (num > -1)
				{
					text2 = text.Substring(0, num);
					text3 = text.Replace("_", "");
					text4 = text2.Replace("_", "");
				}
				List<string> list2 = new List<string>(current.Members.Length);
				EnumMember[] members = current.Members;
				int num2 = 0;
				if (0 < (nint)members.LongLength)
				{
					do
					{
						list2.Add(members[num2].Name);
						num2++;
					}
					while (num2 < (nint)members.LongLength);
				}
				string text5 = null;
				if (list2.Count > 1)
				{
					text5 = RSCommon.GetCommonPrefix(list2.ToArray(), list2.Count);
				}
				Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
				int num3 = 0;
				EnumMember[] members2 = current.Members;
				if (0 < (nint)members2.LongLength)
				{
					do
					{
						string name = members2[num3].Name;
						string text6 = name;
						if (text5 == null)
						{
							if (name.StartsWith(text))
							{
								text6 = name.Substring(text.Length + 1);
							}
							else if (text3 != null && name.StartsWith(text3))
							{
								text6 = name.Substring(text3.Length + 1);
							}
							else if (text2 != null && name.StartsWith(text2))
							{
								text6 = name.Substring(text2.Length + 1);
							}
							else if (text4 != null && name.StartsWith(text4))
							{
								text6 = name.Substring(text4.Length + 1);
							}
						}
						else
						{
							text6 = name.Substring(text5.Length);
						}
						if (text6.ToUpperInvariant() == text6)
						{
							text6 = text6.ToLowerInvariant();
							string newValue = "";
							string oldValue = "mask_";
							text6 = text6.Replace("enum_", newValue).Replace(oldValue, newValue);
							string newValue2 = "";
							string oldValue2 = "mask";
							text6 = text6.Replace("enum", newValue2).Replace(oldValue2, newValue2);
							text6 = textInfo.ToTitleCase(text6.Replace("_", " "));
						}
						else
						{
							string newValue3 = "";
							string oldValue3 = "mask_";
							text6 = text6.Replace("enum_", newValue3).Replace(oldValue3, newValue3);
							string newValue4 = "";
							string oldValue4 = "mask";
							text6 = text6.Replace("enum", newValue4).Replace(oldValue4, newValue4);
							text6 = global::RSGlobal.RSGlobal.ConvertTitleCasedPropToNormalEnglish(text6);
						}
						Dictionary<string, string> dictionary2 = new Dictionary<string, string>(CommonStorage.Texts.Languages.Count);
						LANG_INFO[] languages = CommonStorage.Texts.Languages.Languages;
						int num4 = 0;
						if (0 < (nint)languages.LongLength)
						{
							do
							{
								string prefix = languages[num4].Prefix;
								string value = "";
								if (!(prefix == "en"))
								{
									if (autoTranslate)
									{
										int to = UniversalTranslator.ru_index;
										if (prefix == "ch")
										{
											to = UniversalTranslator.cn_index;
										}
										else if (prefix == "pt")
										{
											to = UniversalTranslator.pt_index;
										}
										value = UniversalTranslator.Translate(text6, UniversalTranslator.en_index, to);
									}
								}
								else
								{
									value = text6;
								}
								dictionary2.Add(prefix, value);
								num4++;
							}
							while (num4 < (nint)languages.LongLength);
						}
						dictionary.Add(name, dictionary2);
						num3++;
						members2 = current.Members;
					}
					while (num3 < (nint)members2.LongLength);
				}
				EnumsTranslations.Add(current.EnumName, dictionary);
			}
			while (enumerator.MoveNext());
		}
		string text7 = "_enums.json";
		string gamePrefix = GamePrefix;
		string text8 = "\\";
		string text9 = "\\Configs\\";
		File.WriteAllText(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text9, gamePrefix), text8), gamePrefix), text7), EnumsTranslations.ToJsonIndented());
		GC.KeepAlive(this);
	}

	public void LoadEnumsAndMasks()
	{
		Dictionary<string, Dictionary<string, string>> dictionary = null;
		Dictionary<string, string> dictionary2 = null;
		string text = null;
		List<EnumEntry> list = ParseEnumsFile();
		if (list == null)
		{
			return;
		}
		string text2 = "_enums.json";
		string gamePrefix = GamePrefix;
		string text3 = "\\UserData\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text3, gamePrefix), text2);
		if (!File.Exists(path))
		{
			string text4 = "_enums.json";
			string gamePrefix2 = GamePrefix;
			string text5 = "\\";
			string text6 = "\\Configs\\";
			path = string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text6, gamePrefix2), text5), gamePrefix2), text4);
		}
		if (File.Exists(path))
		{
			string text7 = File.ReadAllText(path, Encoding.UTF8);
			EnumsTranslations = text7.FromJson<Dictionary<string, Dictionary<string, Dictionary<string, string>>>>();
		}
		EnumToStrId = new Dictionary<string, int>(list.Count);
		int num = 1;
		List<EnumEntry>.Enumerator enumerator = list.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				EnumEntry current = enumerator.Current;
				dictionary = null;
				EnumsTranslations?.TryGetValue(current.EnumName, out dictionary);
				VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = new VALUES_ARRAY_PAIR(current.Members.Length);
				int num2 = 0;
				EnumMember[] members = current.Members;
				if (0 < (nint)members.LongLength)
				{
					do
					{
						EnumMember enumMember = members[num2];
						string text8 = enumMember.Name;
						dictionary2 = null;
						if (dictionary != null && dictionary.TryGetValue(enumMember.Name, out dictionary2))
						{
							text = null;
							string key = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
							if (!dictionary2.TryGetValue(key, out text) || string.IsNullOrWhiteSpace(text))
							{
								dictionary2.TryGetValue("en", out text);
							}
							if (!string.IsNullOrWhiteSpace(text))
							{
								text8 = text;
							}
						}
						vALUES_ARRAY_PAIR.decodedvalues[num2] = text8;
						ref decimal reference = ref vALUES_ARRAY_PAIR.realvalues[num2];
						reference = enumMember.Value;
						num2++;
						members = current.Members;
					}
					while (num2 < (nint)members.LongLength);
				}
				int num3 = (current.IsMask ? 200000 : 100000) + num;
				DecodedValues.AddValues(num3, vALUES_ARRAY_PAIR);
				EnumToStrId.Add(current.EnumName, num3);
				StrIdToEnum.Add(num3, current.EnumName);
				num++;
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
	}

	public string GetListNameFullString(int l)
	{
		eList eList2 = Lists[l];
		string result = $"[{l}] {eList2.uListName} ({eList2.ListName})";
		GC.KeepAlive(this);
		return result;
	}

	public void LoadGameLuaScriptsDb([MarshalAs(UnmanagedType.U1)] bool fromPck)
	{
		GAMES game = Game;
		if (game != GAMES.FW && game != GAMES.SW)
		{
			return;
		}
		string text = null;
		switch (game)
		{
		case GAMES.FW:
			text = "global_string";
			break;
		case GAMES.SW:
			text = "desc_text";
			break;
		}
		string text2 = null;
		if (fromPck)
		{
			string text3 = ".lua";
			string text4 = "script\\";
			byte[] fileB = PCKs.GetFileB(string.Concat(text4 + text, text3));
			if (fileB != null)
			{
				if (fileB[0] == 27)
				{
					LoadGameLuaScriptsDb(fromPck: false);
				}
				else
				{
					text2 = Encoding.UTF8.GetString(fileB);
				}
			}
		}
		else
		{
			string text5 = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			string text6 = ".lua";
			string text7 = "_";
			string gamePrefix = GamePrefix;
			string text8 = "\\Database\\";
			string path = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text8, gamePrefix), text7), text), text7), text5), text6);
			if (!File.Exists(path))
			{
				string text9 = ".lua";
				string text10 = "en";
				text7 = "_";
				string gamePrefix2 = GamePrefix;
				string text11 = "\\Database\\";
				path = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text11, gamePrefix2), text7), text), text7), text10), text9);
			}
			if (File.Exists(path))
			{
				text2 = File.ReadAllText(path);
			}
		}
		if (string.IsNullOrWhiteSpace(text2))
		{
			GC.KeepAlive(this);
			return;
		}
		bLuaEnumsLoaded = true;
		Dictionary<string, List<vFIELDPOS>>.Enumerator enumerator = LuaEnums.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				string key = ((KeyValuePair<string, List<vFIELDPOS>>)(object)valueType).Key;
				List<vFIELDPOS> value = ((KeyValuePair<string, List<vFIELDPOS>>)(object)valueType).Value;
				if (!AddEnumFromLua(text2, key, bMask: false))
				{
					continue;
				}
				List<vFIELDPOS>.Enumerator enumerator2 = value.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					do
					{
						vFIELDPOS current = enumerator2.Current;
						SetFieldType(current.l, current.f, "-" + key, bShowErrorMessage: false, FIELDTYPE_TYPE.EnumOrMaskLua);
					}
					while (enumerator2.MoveNext());
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool AddEnumFromLua(string content, string enumName, [MarshalAs(UnmanagedType.U1)] bool bMask)
	{
		string text = enumName;
		if (enumName[0] == '^')
		{
			text = enumName.Substring(1);
		}
		else if (Game == GAMES.SW)
		{
			text = enumName + "\\[";
		}
		string text2 = ").*?(?'value'\\d+).*?\"(?'caption'.*?)\"";
		MatchCollection matchCollection = Regex.Matches(content, string.Concat("\\s*(?'name'-*" + text, text2));
		bool flag = false;
		if (matchCollection.Count == 0)
		{
			string text3 = ")\\s*=\\s*{(?'scope'[\\s\\S]*?)}";
			Match match = Regex.Match(content, string.Concat("\\s*(?'name'-*" + text, text3), RegexOptions.Multiline);
			if (match.Success)
			{
				string value = "--";
				string groupname = "name";
				if (!match.Groups[groupname].Value.StartsWith(value))
				{
					string groupname2 = "scope";
					matchCollection = Regex.Matches(match.Groups[groupname2].Value, "\\s*\\[(?'value'\\d+)\\].*?\"(?'caption'.*?)\"");
					flag = true;
				}
			}
		}
		if (matchCollection.Count == 0)
		{
			GC.KeepAlive(this);
			return false;
		}
		bool flag2 = false;
		SortedDictionary<decimal, string> sortedDictionary = new SortedDictionary<decimal, string>();
		int num = 0;
		foreach (Match item in matchCollection)
		{
			if (!flag)
			{
				string groupname3 = "name";
				if (item.Groups[groupname3].Value[0] == '-')
				{
					continue;
				}
			}
			uint result = 0u;
			string groupname4 = "value";
			if (!uint.TryParse(item.Groups[groupname4].Value, out result))
			{
				continue;
			}
			if (num == 0 && result != 0 && (Game != GAMES.FW || !(enumName == "ITEMDESC_EQUIPADDON")) && (Game != GAMES.SW || !(enumName == "EQUIP_ESSENCE_TYPE")))
			{
				flag2 = true;
			}
			else if (!flag2)
			{
				goto IL_0212;
			}
			result--;
			goto IL_0212;
			IL_0212:
			string groupname5 = "caption";
			string value2 = item.Groups[groupname5].Value;
			if (string.IsNullOrEmpty(value2))
			{
				object[] vars = new object[1] { result };
				value2 = TextStorage.TEXTS._GetText(949, 0, vars);
			}
			decimal key = result;
			sortedDictionary.Add(key, value2);
			num++;
		}
		VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = new VALUES_ARRAY_PAIR(sortedDictionary.Count);
		num = 0;
		SortedDictionary<decimal, string>.Enumerator enumerator2 = sortedDictionary.GetEnumerator();
		if (enumerator2.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator2.Current;
				decimal key2 = ((KeyValuePair<decimal, string>)(object)valueType).Key;
				vALUES_ARRAY_PAIR.realvalues[num] = key2;
				vALUES_ARRAY_PAIR.decodedvalues[num] = ((KeyValuePair<decimal, string>)(object)valueType).Value;
				num++;
			}
			while (enumerator2.MoveNext());
		}
		int num2 = (bMask ? 200000 : 100000) + StrIdToEnum.Count + 1;
		DecodedValues.AddValues(num2, vALUES_ARRAY_PAIR);
		if (EnumToStrId.ContainsKey(enumName))
		{
			EnumToStrId[enumName] = num2;
		}
		else
		{
			EnumToStrId.Add(enumName, num2);
		}
		StrIdToEnum.Add(num2, enumName);
		GC.KeepAlive(this);
		return true;
	}

	public List<int> FindLists(string text, int selected_list, List<int> PriorityLists)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			GC.KeepAlive(this);
			return new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		if (PriorityLists != null)
		{
			hashSet.UnionWith(PriorityLists);
		}
		hashSet.UnionWith(AllLists);
		if (selected_list > -1 && hashSet.Contains(selected_list))
		{
			hashSet.Remove(selected_list);
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		hashSet2.UnionWith(ParseLists(text));
		HashSet<int>.Enumerator enumerator = hashSet.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				int current = enumerator.Current;
				if (current > -1 && current < ListCount && (RAE.RSGlobal.ContainsIgnoreCase(Lists[current].ListName, text) || RAE.RSGlobal.ContainsIgnoreCase(Lists[current].uListName, text)) && !hashSet2.Contains(current))
				{
					hashSet2.Add(current);
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
		return new List<int>(hashSet2);
	}

	public List<int> GetPageAllFields(int l, int pageIndex)
	{
		pageIndex++;
		int num = Lists[l].get_fields($"pages_{pageIndex}_page_title");
		int num2 = Lists[l].get_fields($"pages_{pageIndex + 1}_page_title") - 1;
		if (num2 < 1)
		{
			eList eList2 = Lists[l];
			num2 = (num << 1) - eList2.get_fields($"pages_{pageIndex - 1}_page_title") - 1;
		}
		List<int> result = new List<int>(Enumerable.Range(num, num2 - num + 1));
		GC.KeepAlive(this);
		return result;
	}

	public int GetPageFieldCount(int l)
	{
		int num = Lists[l].get_fields("pages_1_page_title");
		int num2 = Lists[l].get_fields("pages_2_page_title");
		GC.KeepAlive(this);
		return num2 - num - 1;
	}

	[SpecialName]
	protected void raise_OnExportProgress(int value0, int value1)
	{
		_003Cbacking_store_003EOnExportProgress?.Invoke(value0, value1);
	}

	public ExportedDb GetDb([MarshalAs(UnmanagedType.U1)] bool skipZero)
	{
		List<ExportedList> list = new List<ExportedList>(ListCount);
		bool disableRAEwatemark = CommonStorage.AParams.DisableRAEwatemark;
		CommonStorage.AParams.DisableRAEwatemark = true;
		int num = 0;
		int listCount = ListCount;
		if (0 < listCount)
		{
			do
			{
				_003Cbacking_store_003EOnExportProgress?.Invoke(num + 1, listCount);
				if (num != ConversationListIndex)
				{
					ExportedList dbList = GetDbList(num, skipZero);
					list.Add(dbList);
				}
				num++;
				listCount = ListCount;
			}
			while (num < listCount);
		}
		CommonStorage.AParams.DisableRAEwatemark = disableRAEwatemark;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(ListCount);
		int num2 = 0;
		if (0 < ListCount)
		{
			do
			{
				eList eList2 = Lists[num2];
				dictionary.Add(eList2.uListName, eList2.ListName);
				num2++;
			}
			while (num2 < ListCount);
		}
		ExportedDb result = new ExportedDb(list, dictionary);
		GC.KeepAlive(this);
		return result;
	}

	public unsafe ExportedList GetDbList(int l, [MarshalAs(UnmanagedType.U1)] bool skipZero)
	{
		Dictionary<int, List<ELEMENTS_REFERENCES_SUITE>> dictionary = null;
		object obj = null;
		string text = null;
		string text2 = null;
		List<REFERENCE_ENTRY> list = null;
		string text3 = null;
		DESC_EX dESC_EX = null;
		eList eList2 = Lists[l];
		List<ExportedItem> list2 = new List<ExportedItem>(eList2.ItemCount);
		int num = 0;
		string[] extraField;
		string parsedItemName;
		string areaName;
		int num5;
		bool flag;
		if (0 < eList2.ItemCount)
		{
			int num6 = default(int);
			FIELDTYPE fIELDTYPE = default(FIELDTYPE);
			ITEMDATA source = default(ITEMDATA);
			do
			{
				int num2 = Lists[l].getid(num);
				GC.KeepAlive(this);
				Dictionary<string, object[]> dictionary2 = new Dictionary<string, object[]>();
				Dictionary<string, object[]> dictionary3 = null;
				int num3 = 1;
				if (1 < (nint)eList2.elementTypes.LongLength)
				{
					do
					{
						if (num3 != Lists[l].NameFieldIndex)
						{
							object[] valueAndDecoded = GetValueAndDecoded(l, num, num3, skipZero);
							if (valueAndDecoded != null)
							{
								ref string reference = ref eList2.elementFields[num3];
								if (!dictionary2.ContainsKey(reference))
								{
									dictionary2.Add(reference, valueAndDecoded);
								}
								else
								{
									string text4 = "'";
									Console.WriteLine(string.Concat("Error: field is already added '" + reference, text4));
								}
							}
						}
						num3++;
					}
					while (num3 < (nint)eList2.elementTypes.LongLength);
				}
				List<ExportedItemUsage.Elements> list3 = new List<ExportedItemUsage.Elements>();
				List<ExportedItemUsage.Shop> list4 = new List<ExportedItemUsage.Shop>();
				List<ExportedItemUsage.Shop> list5 = new List<ExportedItemUsage.Shop>();
				List<ExportedItemUsage.Shop> list6 = new List<ExportedItemUsage.Shop>();
				List<ExportedItemUsage.Npcgen> list7 = new List<ExportedItemUsage.Npcgen>();
				List<ExportedItemUsage.Tasks> list8 = new List<ExportedItemUsage.Tasks>();
				List<ExportedItemUsage.ExtraDrops> list9 = new List<ExportedItemUsage.ExtraDrops>();
				List<ExportedItem.Monster.DropItem> list10 = null;
				List<ExportedItemUsage.Shop> list11 = new List<ExportedItemUsage.Shop>();
				dictionary = null;
				num3 = GetReferences(ref dictionary, l, new List<int>(new int[1] { num2 }));
				Dictionary<int, List<ELEMENTS_REFERENCES_SUITE>>.Enumerator enumerator = dictionary.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						ValueType valueType = enumerator.Current;
						_ = ((KeyValuePair<int, List<ELEMENTS_REFERENCES_SUITE>>)(object)valueType).Key;
						List<ELEMENTS_REFERENCES_SUITE> value = ((KeyValuePair<int, List<ELEMENTS_REFERENCES_SUITE>>)(object)valueType).Value;
						ELEMENTS_REFERENCES_SUITE eLEMENTS_REFERENCES_SUITE = value[0];
						List<ELEMENTS_REFERENCES_SUITE>.Enumerator enumerator2 = value.GetEnumerator();
						if (enumerator2.MoveNext())
						{
							do
							{
								_ = enumerator2.Current.Count;
							}
							while (enumerator2.MoveNext());
						}
						switch (eLEMENTS_REFERENCES_SUITE.RefType.DataFileType)
						{
						case DATA_FILES_ENUM.ELEMENTS:
						{
							List<ExportedItemUsage.Elements.UsageEntry> list17 = new List<ExportedItemUsage.Elements.UsageEntry>(eLEMENTS_REFERENCES_SUITE.refs.Count);
							List<REFERENCE_ENTRY>.Enumerator enumerator10 = eLEMENTS_REFERENCES_SUITE.refs.GetEnumerator();
							if (enumerator10.MoveNext())
							{
								do
								{
									REFERENCE_ENTRY current8 = enumerator10.Current;
									obj = null;
									text = null;
									text2 = null;
									TryGetRefExtraVal(current8.FieldPos, ref obj, ref text2, ref text, &num6, &fIELDTYPE);
									int e = current8.FieldPos.e;
									Color itemColor2 = GetItemColor(current8.FieldPos.l, e);
									string[] array2 = new string[2];
									e = current8.FieldPos.f;
									int l2 = current8.FieldPos.l;
									array2[0] = Lists[l2].elementFields[e];
									l2 = current8.FieldPos.f;
									e = current8.FieldPos.l;
									string text5 = RAE.RSGlobal.WithCapitalLetter(NamesConverter.RemoveIndices(GetFieldName(e, l2)));
									GC.KeepAlive(this);
									array2[1] = text5;
									extraField = ((num6 > -1) ? new string[2] : null);
									if (num6 > -1)
									{
										l2 = num6;
										e = current8.FieldPos.l;
										array2[0] = Lists[e].elementFields[l2];
										array2[1] = text;
									}
									object[] extraVal = ((obj == null) ? null : CreateValueAndDecoded(obj, text2));
									Color white2 = Color.White;
									text5 = ((!(itemColor2 != white2)) ? null : RAE.RSGlobal.Color2HTML(itemColor2));
									l2 = current8.FieldPos.e;
									e = current8.FieldPos.l;
									areaName = GetParsedItemName(e, l2, bRealAddonName: true);
									list17.Add(new ExportedItemUsage.Elements.UsageEntry(current8.id, areaName, text5, array2, extraField, extraVal));
								}
								while (enumerator10.MoveNext());
							}
							eList eList3 = Lists[eLEMENTS_REFERENCES_SUITE.ListIndex];
							eList eList4 = eList3;
							list3.Add(new ExportedItemUsage.Elements(caption: (!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList4.ListName : eList4.uListName, type: eLEMENTS_REFERENCES_SUITE.RefType.SectionType, listName: eList3.uListName, entries: list17));
							break;
						}
						case DATA_FILES_ENUM.GSHOP:
						case DATA_FILES_ENUM.GSHOP1:
						case DATA_FILES_ENUM.GSHOP2:
						case DATA_FILES_ENUM.GSHOP3:
						{
							List<ExportedItemUsage.Shop.UsageEntry> list15 = new List<ExportedItemUsage.Shop.UsageEntry>(eLEMENTS_REFERENCES_SUITE.refs.Count);
							List<REFERENCE_ENTRY>.Enumerator enumerator9 = eLEMENTS_REFERENCES_SUITE.refs.GetEnumerator();
							if (enumerator9.MoveNext())
							{
								do
								{
									REFERENCE_ENTRY current7 = enumerator9.Current;
									if (!current7.IsValuePresented(2))
									{
										list15.Add(new ExportedItemUsage.Shop.UsageEntry(count: (!current7.IsValuePresented(1)) ? 1 : ((int)current7.extra_value1), id: current7.id, name: current7.Name));
									}
									else
									{
										list15.Add(new ExportedItemUsage.Shop.UsageEntry(price: (double)current7.extra_value2, id: current7.id, name: current7.Name, count: (int)current7.extra_value1));
									}
								}
								while (enumerator9.MoveNext());
							}
							List<ExportedItemUsage.Shop> list16 = list4;
							switch (eLEMENTS_REFERENCES_SUITE.RefType.DataFileType)
							{
							case DATA_FILES_ENUM.GSHOP1:
								list16 = list5;
								break;
							case DATA_FILES_ENUM.GSHOP2:
								list16 = list6;
								break;
							case DATA_FILES_ENUM.GSHOP3:
								list16 = list11;
								break;
							}
							ReferenceSubType subType = eLEMENTS_REFERENCES_SUITE.RefType.SubType;
							ReferenceType sectionType = eLEMENTS_REFERENCES_SUITE.RefType.SectionType;
							list16.Add(new ExportedItemUsage.Shop(eLEMENTS_REFERENCES_SUITE.GetRefCaption(), sectionType, subType, list15));
							break;
						}
						case DATA_FILES_ENUM.TASKS:
						{
							List<ExportedItemUsage.Tasks.UsageEntry> list18 = new List<ExportedItemUsage.Tasks.UsageEntry>(eLEMENTS_REFERENCES_SUITE.refs.Count);
							List<REFERENCE_ENTRY>.Enumerator enumerator11 = eLEMENTS_REFERENCES_SUITE.refs.GetEnumerator();
							if (enumerator11.MoveNext())
							{
								do
								{
									REFERENCE_ENTRY current9 = enumerator11.Current;
									QUEST_INFO qUEST_INFO = (QUEST_INFO)current9.oSpecial;
									if (!current9.IsValuePresented(2))
									{
										if (current9.IsValuePresented(1))
										{
											Color white3 = Color.White;
											list18.Add(new ExportedItemUsage.Tasks.UsageEntry(color: (!(qUEST_INFO.color != white3)) ? null : RAE.RSGlobal.Color2HTML(qUEST_INFO.color), id: qUEST_INFO.id, name: qUEST_INFO.name, image: qUEST_INFO.ImageIndex, count: (int)current9.extra_value1));
										}
										else
										{
											Color white4 = Color.White;
											list18.Add(new ExportedItemUsage.Tasks.UsageEntry(color: (!(qUEST_INFO.color != white4)) ? null : RAE.RSGlobal.Color2HTML(qUEST_INFO.color), id: qUEST_INFO.id, name: qUEST_INFO.name, image: qUEST_INFO.ImageIndex));
										}
									}
									else
									{
										float? prob = (float)current9.extra_value2;
										Color white5 = Color.White;
										list18.Add(new ExportedItemUsage.Tasks.UsageEntry(color: (!(qUEST_INFO.color != white5)) ? null : RAE.RSGlobal.Color2HTML(qUEST_INFO.color), id: qUEST_INFO.id, name: qUEST_INFO.name, image: qUEST_INFO.ImageIndex, count: (int)current9.extra_value1, prob: prob));
									}
								}
								while (enumerator11.MoveNext());
							}
							ReferenceSubType subType2 = eLEMENTS_REFERENCES_SUITE.RefType.SubType;
							ReferenceType sectionType2 = eLEMENTS_REFERENCES_SUITE.RefType.SectionType;
							list8.Add(new ExportedItemUsage.Tasks(eLEMENTS_REFERENCES_SUITE.GetRefCaption(), sectionType2, subType2, list18));
							break;
						}
						case DATA_FILES_ENUM.NPCGEN:
						{
							Dictionary<string, List<REFERENCE_ENTRY>> dictionary4 = new Dictionary<string, List<REFERENCE_ENTRY>>();
							int param = eLEMENTS_REFERENCES_SUITE.RefType.param1;
							List<REFERENCE_ENTRY>.Enumerator enumerator6 = eLEMENTS_REFERENCES_SUITE.refs.GetEnumerator();
							if (enumerator6.MoveNext())
							{
								do
								{
									REFERENCE_ENTRY current4 = enumerator6.Current;
									areaName = NpcGenList.GetAreaName(param, eLEMENTS_REFERENCES_SUITE.RefType.param2, current4);
									list = null;
									if (!dictionary4.TryGetValue(areaName, out list))
									{
										list = new List<REFERENCE_ENTRY>();
										dictionary4.Add(areaName, list);
									}
									list.Add(current4);
								}
								while (enumerator6.MoveNext());
							}
							List<ExportedItemUsage.Npcgen.Area> list13 = new List<ExportedItemUsage.Npcgen.Area>();
							Dictionary<string, List<REFERENCE_ENTRY>>.Enumerator enumerator7 = dictionary4.GetEnumerator();
							if (enumerator7.MoveNext())
							{
								do
								{
									KeyValuePair<string, List<REFERENCE_ENTRY>> current5 = enumerator7.Current;
									List<ExportedItemUsage.Npcgen.Area.UsageEntry> list14 = new List<ExportedItemUsage.Npcgen.Area.UsageEntry>();
									List<REFERENCE_ENTRY>.Enumerator enumerator8 = current5.Value.GetEnumerator();
									if (enumerator8.MoveNext())
									{
										do
										{
											REFERENCE_ENTRY current6 = enumerator8.Current;
											float[] array = (float[])current6.oSpecial;
											int respawnSec = (current6.IsValuePresented(2) ? ((int)current6.extra_value2) : 0);
											byte b = ((eLEMENTS_REFERENCES_SUITE.RefType.SectionType == ReferenceType.NPCGEN_NPCS) ? ((byte)1) : ((byte)0));
											list14.Add(new ExportedItemUsage.Npcgen.Area.UsageEntry(b != 0, (int)current6.extra_value1, respawnSec, array[0], array[1], array[2]));
										}
										while (enumerator8.MoveNext());
									}
									ExportedItemUsage.Npcgen.Area item = new ExportedItemUsage.Npcgen.Area(current5.Key, list14);
									list13.Add(item);
								}
								while (enumerator7.MoveNext());
							}
							list7.Add(new ExportedItemUsage.Npcgen(NPCGEN_LIST.GetInstanceName(param), INSTANCE_LIST.GetClientTagByID(param), param, list13));
							break;
						}
						case DATA_FILES_ENUM.EXTRA_DROPS:
						{
							if (eLEMENTS_REFERENCES_SUITE.RefType.SectionType == ReferenceType.EXTRA_DROPS_MONSTERS)
							{
								list10 = new List<ExportedItem.Monster.DropItem>();
							}
							List<ExportedItemUsage.ExtraDrops.UsageEntry> list12 = new List<ExportedItemUsage.ExtraDrops.UsageEntry>(eLEMENTS_REFERENCES_SUITE.refs.Count);
							List<REFERENCE_ENTRY>.Enumerator enumerator3 = eLEMENTS_REFERENCES_SUITE.refs.GetEnumerator();
							if (enumerator3.MoveNext())
							{
								do
								{
									REFERENCE_ENTRY current = enumerator3.Current;
									EXTRADROPTABLE eXTRADROPTABLE = (EXTRADROPTABLE)current.oSpecial;
									if (eLEMENTS_REFERENCES_SUITE.RefType.SectionType != ReferenceType.EXTRA_DROPS_MONSTERS)
									{
										List<int>.Enumerator enumerator4 = eXTRADROPTABLE.id_monsters.GetEnumerator();
										if (!enumerator4.MoveNext())
										{
											continue;
										}
										do
										{
											int current2 = enumerator4.Current;
											if (current2 > 0)
											{
												int num4 = get_LI("MONSTER_ESSENCE");
												object obj2 = null;
												num5 = FindItemIndexByID(num4, current2);
												if (num5 > -1)
												{
													obj2 = new ITEMPOS(num4, num5);
												}
												if (obj2 != null)
												{
													list12.Add(new ExportedItemUsage.ExtraDrops.UsageEntry(current2, (float)current.extra_value1));
												}
											}
										}
										while (enumerator4.MoveNext());
										continue;
									}
									List<DROP_ITEMS>.Enumerator enumerator5 = eXTRADROPTABLE.SortedDrop.GetEnumerator();
									if (!enumerator5.MoveNext())
									{
										continue;
									}
									do
									{
										DROP_ITEMS current3 = enumerator5.Current;
										int id = current3.id;
										if (id <= 0)
										{
											continue;
										}
										float probability = current3.probability;
										if (probability > 0f)
										{
											ITEMPOS iTEMPOS = FindItemPos(MattersLists, id);
											if (iTEMPOS != null)
											{
												Color itemColor = GetItemColor(l, num);
												Color white = Color.White;
												list10.Add(new ExportedItem.Monster.DropItem(color: (!(itemColor != white)) ? null : RAE.RSGlobal.Color2HTML(itemColor), id: id, name: GetParsedItemName(iTEMPOS), prob: probability));
											}
										}
									}
									while (enumerator5.MoveNext());
								}
								while (enumerator3.MoveNext());
							}
							if (eLEMENTS_REFERENCES_SUITE.RefType.SectionType == ReferenceType.EXTRA_DROPS_MATTERS)
							{
								list9.Add(new ExportedItemUsage.ExtraDrops(eLEMENTS_REFERENCES_SUITE.GetRefCaption(), list12));
							}
							break;
						}
						}
					}
					while (enumerator.MoveNext());
				}
				areaName = null;
				ExportedItemUsages usages = new ExportedItemUsages(num3, list3, list4, list5, list6, list7, list8, list9);
				flag = MattersListsFast.Contains(l);
				GC.KeepAlive(this);
				if (flag)
				{
					RAE.RSGlobal.ITEMDATA(&source);
					ITEMPOS itemPos = new ITEMPOS(l, num);
					text3 = null;
					GenerateXML(itemPos, 1, "", &source, ref text3);
					dESC_EX = new DESC_EX(bBuild: true);
					areaName = GenerateHTMLPreview(itemPos, source, "", IsShopPrice: false, IsCleanHtml: true, bUnlimited: false, bViewIcon: false, ref dESC_EX);
					if (Game == GAMES.PW && eList2.uListName == "WEAPON_ESSENCE")
					{
						dictionary3 = new Dictionary<string, object[]>();
						float num7 = Unsafe.As<ITEMDATA, float>(ref Unsafe.AddByteOffset(ref source, new IntPtr(44)));
						string key = "attack_speed";
						dictionary3.Add(key, CreateValueAndDecoded(Unsafe.As<ITEMDATA, float>(ref Unsafe.AddByteOffset(ref source, new IntPtr(44))), num7.ToString("F2")));
					}
				}
				Color itemColor3 = GetItemColor(l, num);
				int? typeIdOrNull = GetTypeIdOrNull(l, num);
				int? subTypeIdOrNull = GetSubTypeIdOrNull(l, num);
				ExportedItem item2;
				if (l == get_LI("MONSTER_ESSENCE"))
				{
					Color white6 = Color.White;
					string color = ((!(itemColor3 != white6)) ? null : RAE.RSGlobal.Color2HTML(itemColor3));
					parsedItemName = GetParsedItemName(l, num, bRealAddonName: true);
					item2 = new ExportedItem.Monster(num2, parsedItemName, color, typeIdOrNull.Value, dictionary2, areaName, usages, list10);
				}
				else
				{
					Color white7 = Color.White;
					parsedItemName = ((!(itemColor3 != white7)) ? null : RAE.RSGlobal.Color2HTML(itemColor3));
					string parsedItemName2 = GetParsedItemName(l, num, bRealAddonName: true);
					item2 = new ExportedItem(num2, parsedItemName2, parsedItemName, GetItemDesc(num2), typeIdOrNull, subTypeIdOrNull, dictionary2, dictionary3, areaName, usages);
				}
				list2.Add(item2);
				num++;
			}
			while (num < eList2.ItemCount);
		}
		Dictionary<string, string> dictionary5 = new Dictionary<string, string>(eList2.elementTypes.Length);
		num5 = 0;
		extraField = eList2.elementFields;
		if (0 < (nint)extraField.LongLength)
		{
			do
			{
				if (!dictionary5.ContainsKey(extraField[num5]))
				{
					bool bTranslationExist = false;
					parsedItemName = eList2.GetFieldName(num5, ref bTranslationExist);
					dictionary5.Add(eList2.elementFields[num5], parsedItemName);
				}
				num5++;
				extraField = eList2.elementFields;
			}
			while (num5 < (nint)extraField.LongLength);
		}
		parsedItemName = null;
		areaName = null;
		num5 = eList2.TypeFieldIndex;
		if (num5 > 0)
		{
			Dictionary<int, int[]> fieldsBindedLists = eList2.FieldsBindedLists;
			if (fieldsBindedLists != null)
			{
				num5 = fieldsBindedLists[num5][0];
				parsedItemName = Lists[num5].uListName;
			}
		}
		num5 = eList2.SubTypeFieldIndex;
		if (num5 > 0)
		{
			num5 = eList2.FieldsBindedLists[num5][0];
			areaName = Lists[num5].uListName;
		}
		flag = MattersListsFast.Contains(l);
		GC.KeepAlive(this);
		return new ExportedList(eList2.uListName, l, flag, parsedItemName, areaName, list2, dictionary5);
	}

	public object[] GetValueAndDecoded(int l, int e, int f, [MarshalAs(UnmanagedType.U1)] bool returnNullIfZero)
	{
		string text = DecodeValue(l, f, e, GetValue(l, e, f));
		ref FIELD_DATA_TYPE_ENUM data_type = ref Lists[l].FieldDataTypes[f].data_type;
		int num = (int)data_type;
		if (num != 9 && num != 8 && GetFieldType(l, e, f) != (FIELDTYPE)90)
		{
			object value;
			switch ((int)data_type)
			{
			case 6:
			{
				float valueF = Lists[l].GetValueF(e, f);
				GC.KeepAlive(this);
				if (valueF == 0f && returnNullIfZero)
				{
					return null;
				}
				value = valueF;
				break;
			}
			case 1:
			{
				int valueIFast = Lists[l].GetValueIFast(e, f);
				GC.KeepAlive(this);
				if (valueIFast == 0 && returnNullIfZero)
				{
					return null;
				}
				value = valueIFast;
				break;
			}
			default:
				value = GetValueO(l, e, f, bConvertString: false, bConvertShopPrice: false, bConvertHexColor: false, bConvertFloatAddon: false);
				break;
			}
			object[] result = CreateValueAndDecoded(value, text);
			GC.KeepAlive(this);
			return result;
		}
		return new object[1] { text };
	}

	private static object[] CreateValueAndDecoded(object value, string decoded)
	{
		string newValue = "";
		string oldValue = ".";
		string oldValue2 = ",";
		return (!(value.ToString() == decoded.Replace(oldValue2, newValue).Replace(oldValue, newValue))) ? new object[2] { value, decoded } : new object[1] { value };
	}

	static eListCollection()
	{
		HintExcludedFields = new string[6] { "id_major_type", "id_sub_type", "file_matter", "file_icon", "has_guid", "realname" };
		HintItemListFields = new string[6] { "drop_matters_\\d+_id", "materials_\\d+_id", "targets_\\d+_id_to_make", "skill_hp75_\\d_id_skill", "skill_hp50_\\d_id_skill", "skill_hp25_\\d_id_skill" };
		string text = "\\Pictures\\app.png";
		DefaultRAEImage = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text);
	}
}
