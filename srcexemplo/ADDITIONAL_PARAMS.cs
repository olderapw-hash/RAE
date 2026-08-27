using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using RAE;
using RSGlobal;

[Serializable]
public class ADDITIONAL_PARAMS
{
	public Color[] colors;

	public Dictionary<int, int> CustomAddonsTypes;

	public Dictionary<LISTandID, int> ElementsFavoriteItems;

	public Dictionary<int, int[]> ElementsRecentItems;

	public vITEMPOS[] ElementsRecentItemsGlobal;

	[NonSerialized]
	public ObservableCollection<ITEMS_CATEGORY> ItemsCategories;

	public vFIELDPOS LatestFieldPos;

	public ADDITIONAL_PARAMS PrevParams;

	private bool _AllowToEditAddonsId;

	private int _AppVersion;

	private bool _AutoDownloadUpdates;

	private bool _AutoSaveFieldTypes;

	private bool _AutoSetUniqueID;

	private bool _BackupItemColor;

	private string _BackupItemColorDir;

	private bool _BackupItemDesc;

	private string _BackupItemDescDir;

	private bool _bShowItemIdOnHint;

	private bool _ConvertVersion12To7WhenSendToServer_PW;

	private bool _ConvertVersion29To27WhenSendToServer_PW;

	private uint _CurrentGShopSaleOption;

	private string _DialogInitialDirectory;

	private bool _DisableAllHints;

	private bool _DisableIconsDictCache;

	private bool _DisableNewIconsWindow;

	private bool _DisableParallelElementsLoading;

	private bool _DisableRAEwatemark;

	private bool _DisableShopPriceTaxCalculation;

	private bool _DisableTooHighIdErrors;

	private int _Domain2TimeBetweenMaps;

	private bool _DontLoadLuaFromPck;

	private bool _DontOpenFieldTypesAfterSaving;

	private bool _DontRandomizeNpcTalk;

	private bool _DontUpdateRealTimestamp;

	private int _EditorSplitterDistance;

	private string _ElementsFileName2;

	private string _ElementsFileName3;

	private vITEMPOS[] _ElementsShortcuts;

	private bool _EnableFieldNameChange;

	private bool _EnableFieldsTabs;

	private bool _EnableSimpleProtection;

	private bool _ExperimentalIcons;

	private int _FavoriteItemsLimit;

	private Font _FieldsFont;

	private bool _HighlightLiveSearchMatches;

	private int _HintIdDuplicatesLimit;

	private bool _IgnoreItemCountOnLoading;

	private bool _IncludeQuestFromSubitems;

	private bool _IncludeQuestIntoItemHint;

	private Font _ItemsFont;

	private bool _ItemsImportCompatibilityUdE;

	private int _ItemsListIdColumnWidth;

	private int _ItemsListNameColumnWidth;

	private int _ItemsListRefCountColumnWidth;

	private int _LineIconsCount;

	private int _ListHintItemsLimit;

	private int _LiveSearchMatchesLimit;

	private bool _LoadFieldPos;

	private bool _LockFieldsScales;

	private string _ModelsPath;

	private string _ModelsPckBaseName;

	private string _MoneyFields;

	private string _NewTitleGiftIcon;

	private string[] _NpcGenPaths;

	private bool _PasteAutoSetUniqueID;

	private DEPENDENCIES_PASTE_MODE _PasteDependenciesMode;

	private bool _PasteWithDependencies;

	private bool _PasteWithDesc;

	private string[] _PreinctPaths;

	private string _ProjectName;

	private string _PWDBLang;

	private PW_GSHOP_VERSION _PWGShopDefaultVersion;

	private int _RecentElementsLimit;

	private int _RecentItemsLimit;

	private int _RecentProfilesLimit;

	private string _RestoredElementsFN;

	private bool _SaveGshopSevIntoCurrentDir;

	private string _Server7zCommand;

	private string _ServerPath;

	private bool _ShowHintsInPinnedHint;

	private bool _ShowItemAmountInGshop;

	private bool _ShowItemCountInTabTitle;

	private bool _ShowLicenseEmailInsteadOfName;

	private bool _ShowOriginalFieldsToo;

	private bool _ShowPercentageInMainWindow;

	private bool _ShowRefCountInItemList;

	private bool _ShowSubitemsCountInListView;

	private int _TasksHintItemsLimit;

	private int _ToolTipReferencesNumLimit;

	private bool _UpdateElementsTimeStamp;

	private bool _UseAutoSizeForNewIconsWindow;

	private bool _UseBetaUpdateChannel;

	private bool _UseInvariantCulture;

	private bool _UseNewLineWhenCopyFields;

	private bool _UseSimpleFolderPicker;

	private bool _UseSmartUniqueID;

	private bool _ViewOnlyUniqueReferences;

	private bool _WaitBeforeLoadIcons;

	private string _WorldTargetsPath;

	private string _YandexApiKey;

	[LCategory("CatMisc", -1)]
	[LDisplayName("AllowToEditAddonsId")]
	[LDescription("AllowToEditAddonsId")]
	public bool AllowToEditAddonsId
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _AllowToEditAddonsId;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_AllowToEditAddonsId = value;
		}
	}

	[Browsable(false)]
	public int AppVersion
	{
		get
		{
			return _AppVersion;
		}
		set
		{
			_AppVersion = value;
		}
	}

	[LDisplayName("AutoDownloadUpdates")]
	[LCategory("CatMain", 1)]
	[LDescription("AutoDownloadUpdates")]
	public bool AutoDownloadUpdates
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _AutoDownloadUpdates;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_AutoDownloadUpdates = value;
		}
	}

	[LCategory("CatDevelopment", -2)]
	[LDisplayName("AutoSaveFieldTypes")]
	[LDescription("AutoSaveFieldTypes")]
	[Browsable(false)]
	public bool AutoSaveFieldTypes
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _AutoSaveFieldTypes;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_AutoSaveFieldTypes = value;
		}
	}

	[LDescription("AutoSetUniqueID")]
	[LCategory("CatElementsEditor")]
	[LDisplayName("AutoSetUniqueID")]
	public bool AutoSetUniqueID
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _AutoSetUniqueID;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_AutoSetUniqueID = value;
		}
	}

	[LDisplayName("BackupItemColor")]
	[LDescription("BackupItemColor")]
	[LCategory("CatFiles")]
	public bool BackupItemColor
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _BackupItemColor;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_BackupItemColor = value;
		}
	}

	[LDisplayName("BackupItemColorDir")]
	[LCategory("CatFiles")]
	[LDescription("BackupItemColorDir")]
	public string BackupItemColorDir
	{
		get
		{
			return _BackupItemColorDir;
		}
		set
		{
			_BackupItemColorDir = value;
		}
	}

	[LDisplayName("BackupItemDesc")]
	[LDescription("BackupItemDesc")]
	[LCategory("CatFiles")]
	public bool BackupItemDesc
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _BackupItemDesc;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_BackupItemDesc = value;
		}
	}

	[LDisplayName("BackupItemDescDir")]
	[LDescription("BackupItemDescDir")]
	[LCategory("CatFiles")]
	public string BackupItemDescDir
	{
		get
		{
			return _BackupItemDescDir;
		}
		set
		{
			_BackupItemDescDir = value;
		}
	}

	[LDisplayName("bShowItemIdOnHint")]
	[LCategory("CatHints")]
	[LDescription("bShowItemIdOnHint")]
	public bool bShowItemIdOnHint
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _bShowItemIdOnHint;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_bShowItemIdOnHint = value;
		}
	}

	[LDisplayName("ItemColors")]
	[LCategory("CatMisc", -1)]
	[LDescription("ItemColors")]
	public Color[] Colors
	{
		get
		{
			return colors;
		}
		set
		{
			colors = value;
		}
	}

	[LDescription("ConvertVersion12To7WhenSendToServer_PW")]
	[LDisplayName("ConvertVersion12To7WhenSendToServer_PW")]
	[LCategory("CatPW")]
	public bool ConvertVersion12To7WhenSendToServer_PW
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ConvertVersion12To7WhenSendToServer_PW;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ConvertVersion12To7WhenSendToServer_PW = value;
		}
	}

	[LDisplayName("ConvertVersion29To27WhenSendToServer_PW")]
	[LCategory("CatPW")]
	[LDescription("ConvertVersion29To27WhenSendToServer_PW")]
	public bool ConvertVersion29To27WhenSendToServer_PW
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ConvertVersion29To27WhenSendToServer_PW;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ConvertVersion29To27WhenSendToServer_PW = value;
		}
	}

	[LCategory("CatPW")]
	[LDisplayName("CurrentGShopSaleOption")]
	[LDescription("CurrentGShopSaleOption")]
	public uint CurrentGShopSaleOption
	{
		get
		{
			return _CurrentGShopSaleOption;
		}
		set
		{
			_CurrentGShopSaleOption = value;
		}
	}

	[Browsable(false)]
	public string DialogInitialDirectory
	{
		get
		{
			return _DialogInitialDirectory;
		}
		set
		{
			_DialogInitialDirectory = value;
		}
	}

	[LDisplayName("DisableAllHints")]
	[LCategory("CatHints")]
	[LDescription("DisableAllHints")]
	public bool DisableAllHints
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableAllHints;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableAllHints = value;
		}
	}

	[LCategory("CatSystem", -2)]
	[LDescription("DisableIconsDictCache")]
	[LDisplayName("DisableIconsDictCache")]
	public bool DisableIconsDictCache
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableIconsDictCache;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableIconsDictCache = value;
		}
	}

	[LCategory("CatElementsEditor")]
	[LDisplayName("DisableNewIconsWindow")]
	[LDescription("DisableNewIconsWindow")]
	public bool DisableNewIconsWindow
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableNewIconsWindow;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableNewIconsWindow = value;
		}
	}

	[LDisplayName("DisableParallelElementsLoading")]
	[LCategory("CatSystem", -2)]
	[LDescription("DisableParallelElementsLoading")]
	public bool DisableParallelElementsLoading
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableParallelElementsLoading;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableParallelElementsLoading = value;
		}
	}

	[LCategory("CatMisc", -1)]
	[LDescription("DisableRAEwatemark")]
	[LDisplayName("DisableRAEwatemark")]
	public bool DisableRAEwatemark
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableRAEwatemark;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableRAEwatemark = value;
		}
	}

	[LDescription("DisableShopPriceTaxCalculation")]
	[LCategory("CatMisc", -1)]
	[LDisplayName("DisableShopPriceTaxCalculation")]
	public bool DisableShopPriceTaxCalculation
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableShopPriceTaxCalculation;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableShopPriceTaxCalculation = value;
		}
	}

	[LDescription("DisableTooHighIdErrors")]
	[LDisplayName("DisableTooHighIdErrors")]
	[LCategory("CatElementsEditor")]
	public bool DisableTooHighIdErrors
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DisableTooHighIdErrors;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DisableTooHighIdErrors = value;
		}
	}

	[LDisplayName("Domain2TimeBetweenMaps")]
	[LCategory("CatMisc", -1)]
	[Browsable(false)]
	[LDescription("Domain2TimeBetweenMaps")]
	public int Domain2TimeBetweenMaps
	{
		get
		{
			return _Domain2TimeBetweenMaps;
		}
		set
		{
			_Domain2TimeBetweenMaps = value;
		}
	}

	[LCategory("CatMisc", -1)]
	[LDescription("DontLoadLuaFromPck")]
	[LDisplayName("DontLoadLuaFromPck")]
	public bool DontLoadLuaFromPck
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DontLoadLuaFromPck;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DontLoadLuaFromPck = value;
		}
	}

	[LDescription("DontRandomizeNpcTalk")]
	[LDisplayName("DontOpenFieldTypesAfterSaving")]
	[LCategory("CatDevelopment", -2)]
	public bool DontOpenFieldTypesAfterSaving
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DontOpenFieldTypesAfterSaving;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DontOpenFieldTypesAfterSaving = value;
		}
	}

	[LDisplayName("DontRandomizeNpcTalk")]
	[LDescription("DontRandomizeNpcTalk")]
	[LCategory("CatSystem", -2)]
	[Browsable(false)]
	public bool DontRandomizeNpcTalk
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DontRandomizeNpcTalk;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DontRandomizeNpcTalk = value;
		}
	}

	[LDescription("DontUpdateRealTimestamp")]
	[LDisplayName("DontUpdateRealTimestamp")]
	[LCategory("CatSystem", -2)]
	public bool DontUpdateRealTimestamp
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _DontUpdateRealTimestamp;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_DontUpdateRealTimestamp = value;
		}
	}

	[LDisplayName("EditorLeftPartWidth")]
	[Browsable(false)]
	[LCategory("CatElementsEditor")]
	[LDescription("EditorLeftPartWidth")]
	public int EditorSplitterDistance
	{
		get
		{
			return _EditorSplitterDistance;
		}
		set
		{
			_EditorSplitterDistance = value;
		}
	}

	[LDescription("ElementsFileName2")]
	[Browsable(false)]
	[LDisplayName("ElementsFileName2")]
	[LCategory("CatMain", 1)]
	public string ElementsFileName2
	{
		get
		{
			return _ElementsFileName2;
		}
		set
		{
			_ElementsFileName2 = value;
		}
	}

	[LDescription("ElementsFileName3")]
	[LDisplayName("ElementsFileName3")]
	[Browsable(false)]
	[LCategory("CatMain", 1)]
	public string ElementsFileName3
	{
		get
		{
			return _ElementsFileName3;
		}
		set
		{
			_ElementsFileName3 = value;
		}
	}

	[Browsable(false)]
	public vITEMPOS[] ElementsShortcuts
	{
		get
		{
			return _ElementsShortcuts;
		}
		set
		{
			_ElementsShortcuts = value;
		}
	}

	[LCategory("CatDevelopment", -2)]
	[LDisplayName("EnableFieldNameChange")]
	[LDescription("EnableFieldNameChange")]
	public bool EnableFieldNameChange
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _EnableFieldNameChange;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_EnableFieldNameChange = value;
		}
	}

	[LDescription("EnableFieldsTabs")]
	[LCategory("CatElementsEditor")]
	[LDisplayName("EnableFieldsTabs")]
	public bool EnableFieldsTabs
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _EnableFieldsTabs;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_EnableFieldsTabs = value;
		}
	}

	[LDisplayName("_simple-prot")]
	[Browsable(false)]
	[LCategory("CatSystem", -2)]
	[LDescription("_simple-prot")]
	public bool EnableSimpleProtection
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _EnableSimpleProtection;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_EnableSimpleProtection = value;
		}
	}

	[LDisplayName("ExperimentalIcons")]
	[LDescription("ExperimentalIcons")]
	[LCategory("CatElementsEditor")]
	public bool ExperimentalIcons
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ExperimentalIcons;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ExperimentalIcons = value;
		}
	}

	[LCategory("CatLimits")]
	[LDisplayName("FavoriteItemsLimit")]
	[LDescription("FavoriteItemsLimit")]
	public int FavoriteItemsLimit
	{
		get
		{
			return _FavoriteItemsLimit;
		}
		set
		{
			_FavoriteItemsLimit = value;
		}
	}

	[Browsable(false)]
	[LDescription("FieldsFont")]
	[LDisplayName("FieldsFont")]
	[LCategory("CatElementsEditor")]
	public Font FieldsFont
	{
		get
		{
			return _FieldsFont;
		}
		set
		{
			_FieldsFont = value;
		}
	}

	[LCategory("CatLiveSearch")]
	[LDisplayName("HighlightLiveSearchMatches")]
	[LDescription("HighlightLiveSearchMatches")]
	public bool HighlightLiveSearchMatches
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _HighlightLiveSearchMatches;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_HighlightLiveSearchMatches = value;
		}
	}

	[LCategory("CatHints")]
	[LDescription("HintDuplicatesLimit")]
	[LDisplayName("HintIdDuplicatesLimit")]
	public int HintIdDuplicatesLimit
	{
		get
		{
			return _HintIdDuplicatesLimit;
		}
		set
		{
			_HintIdDuplicatesLimit = value;
		}
	}

	[LCategory("CatSystem", -2)]
	[LDisplayName("IgnoreItemCountOnLoading")]
	[LDescription("IgnoreItemCountOnLoading")]
	public bool IgnoreItemCountOnLoading
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _IgnoreItemCountOnLoading;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_IgnoreItemCountOnLoading = value;
		}
	}

	[LCategory("CatHints")]
	[LDescription("IncludeQuestFromSubitems")]
	[LDisplayName("IncludeQuestFromSubitems")]
	public bool IncludeQuestFromSubitems
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _IncludeQuestFromSubitems;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_IncludeQuestFromSubitems = value;
		}
	}

	[LDescription("IncludeQuestIntoItemHint")]
	[LDisplayName("IncludeQuestIntoItemHint")]
	[LCategory("CatHints")]
	public bool IncludeQuestIntoItemHint
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _IncludeQuestIntoItemHint;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_IncludeQuestIntoItemHint = value;
		}
	}

	[LDescription("ItemsFont")]
	[LDisplayName("ItemsFont")]
	[LCategory("CatElementsEditor")]
	public Font ItemsFont
	{
		get
		{
			return _ItemsFont;
		}
		set
		{
			_ItemsFont = value;
		}
	}

	[LDisplayName("ItemsImportCompatibilityUdE")]
	[LDescription("ItemsImportCompatibilityUdE")]
	[LCategory("CatMisc", -1)]
	public bool ItemsImportCompatibilityUdE
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ItemsImportCompatibilityUdE;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ItemsImportCompatibilityUdE = value;
		}
	}

	[LCategory("CatElementsEditor")]
	[LDescription("ItemsListIdColumnWidth")]
	[Browsable(false)]
	[LDisplayName("ItemsListIdColumnWidth")]
	public int ItemsListIdColumnWidth
	{
		get
		{
			return _ItemsListIdColumnWidth;
		}
		set
		{
			_ItemsListIdColumnWidth = value;
		}
	}

	[LDisplayName("ItemsListNameColumnWidth")]
	[LCategory("CatElementsEditor")]
	[Browsable(false)]
	[LDescription("ItemsListNameColumnWidth")]
	public int ItemsListNameColumnWidth
	{
		get
		{
			return _ItemsListNameColumnWidth;
		}
		set
		{
			_ItemsListNameColumnWidth = value;
		}
	}

	[LDescription("ItemsListRefCountColumnWidth")]
	[LCategory("CatElementsEditor")]
	[LDisplayName("ItemsListRefCountColumnWidth")]
	[Browsable(false)]
	public int ItemsListRefCountColumnWidth
	{
		get
		{
			return _ItemsListRefCountColumnWidth;
		}
		set
		{
			_ItemsListRefCountColumnWidth = value;
		}
	}

	[LDisplayName("LineIconsCount")]
	[LCategory("CatMisc", -1)]
	[LDescription("LineIconsCount")]
	public int LineIconsCount
	{
		get
		{
			return _LineIconsCount;
		}
		set
		{
			_LineIconsCount = value;
		}
	}

	[LDisplayName("ListHintItemsLimit")]
	[LCategory("CatHints")]
	[LDescription("ListHintItemsLimit")]
	public int ListHintItemsLimit
	{
		get
		{
			return _ListHintItemsLimit;
		}
		set
		{
			_ListHintItemsLimit = value;
		}
	}

	[LCategory("CatLiveSearch")]
	[LDescription("LiveSearchMatchesLimit")]
	[LDisplayName("LiveSearchMatchesLimit")]
	public int LiveSearchMatchesLimit
	{
		get
		{
			return _LiveSearchMatchesLimit;
		}
		set
		{
			_LiveSearchMatchesLimit = value;
		}
	}

	[LDisplayName("LoadFieldPos")]
	[LCategory("CatMain", 1)]
	[LDescription("LoadFieldPos")]
	public bool LoadFieldPos
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _LoadFieldPos;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_LoadFieldPos = value;
		}
	}

	[LCategory("CatMisc", -1)]
	[LDisplayName("LockScales")]
	[LDescription("LockScales")]
	[Browsable(false)]
	public bool LockFieldsScales
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _LockFieldsScales;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_LockFieldsScales = value;
		}
	}

	[LDescription("ModelsPath")]
	[LCategory("CatFiles")]
	[LDisplayName("ModelsPath")]
	public string ModelsPath
	{
		get
		{
			return _ModelsPath;
		}
		set
		{
			_ModelsPath = value;
		}
	}

	[LCategory("CatFiles")]
	[LDescription("ModelsPckBaseName")]
	[LDisplayName("ModelsPckBaseName")]
	public string ModelsPckBaseName
	{
		get
		{
			return _ModelsPckBaseName;
		}
		set
		{
			_ModelsPckBaseName = value;
		}
	}

	[LCategory("CatMisc", -1)]
	[LDisplayName("MoneyFields")]
	[LDescription("MoneyFields")]
	public string MoneyFields
	{
		get
		{
			return _MoneyFields;
		}
		set
		{
			_MoneyFields = value;
		}
	}

	[LDescription("NewTitleGiftIcon")]
	[LDisplayName("NewTitleGiftIcon")]
	[LCategory("CatElementsEditor")]
	public string NewTitleGiftIcon
	{
		get
		{
			return _NewTitleGiftIcon;
		}
		set
		{
			_NewTitleGiftIcon = value;
		}
	}

	[LDisplayName("NpcGenPaths")]
	[LCategory("CatFiles")]
	[LDescription("NpcGenPaths")]
	[Browsable(false)]
	public string[] NpcGenPaths
	{
		get
		{
			return _NpcGenPaths;
		}
		set
		{
			_NpcGenPaths = value;
		}
	}

	[LDescription("PasteAutoSetUniqueID")]
	[LCategory("CatCopyPaste")]
	[LDisplayName("PasteAutoSetUniqueID")]
	public bool PasteAutoSetUniqueID
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _PasteAutoSetUniqueID;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_PasteAutoSetUniqueID = value;
		}
	}

	[LCategory("CatCopyPaste")]
	[LDescription("PasteDependenciesModeDesc")]
	[LDisplayName("PasteDependenciesMode")]
	public DEPENDENCIES_PASTE_MODE PasteDependenciesMode
	{
		get
		{
			return _PasteDependenciesMode;
		}
		set
		{
			_PasteDependenciesMode = value;
		}
	}

	[LDescription("PasteWithDependencies")]
	[LCategory("CatCopyPaste")]
	[LDisplayName("PasteWithDependencies")]
	public bool PasteWithDependencies
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _PasteWithDependencies;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_PasteWithDependencies = value;
		}
	}

	[LDescription("PasteWithDesc")]
	[LCategory("CatCopyPaste")]
	[LDisplayName("PasteWithDesc")]
	public bool PasteWithDesc
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _PasteWithDesc;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_PasteWithDesc = value;
		}
	}

	[LDisplayName("PreinctPaths")]
	[Browsable(false)]
	[LCategory("CatFiles")]
	[LDescription("PreinctPaths")]
	public string[] PreinctPaths
	{
		get
		{
			return _PreinctPaths;
		}
		set
		{
			_PreinctPaths = value;
		}
	}

	[LDescription("ProjectName")]
	[LCategory("CatMain", 1)]
	[LDisplayName("ProjectName")]
	public string ProjectName
	{
		get
		{
			return _ProjectName;
		}
		set
		{
			_ProjectName = value;
		}
	}

	[Browsable(false)]
	[LDescription("PWDBLang")]
	[LDisplayName("PWDBLang")]
	[LCategory("CatMisc", -1)]
	public string PWDBLang
	{
		get
		{
			return _PWDBLang;
		}
		set
		{
			_PWDBLang = value;
		}
	}

	[LDescription("PWGShopDefaultVersion")]
	[LCategory("CatPW")]
	[LDisplayName("PWGShopDefaultVersion")]
	public PW_GSHOP_VERSION PWGShopDefaultVersion
	{
		get
		{
			return _PWGShopDefaultVersion;
		}
		set
		{
			_PWGShopDefaultVersion = value;
		}
	}

	[LDescription("RecentElementsLimit")]
	[LCategory("CatLimits")]
	[LDisplayName("RecentElementsLimit")]
	public int RecentElementsLimit
	{
		get
		{
			return _RecentElementsLimit;
		}
		set
		{
			_RecentElementsLimit = value;
		}
	}

	[LCategory("CatLimits")]
	[LDisplayName("RecentItemsLimit")]
	[LDescription("RecentItemsLimit")]
	public int RecentItemsLimit
	{
		get
		{
			return _RecentItemsLimit;
		}
		set
		{
			_RecentItemsLimit = value;
		}
	}

	[LDisplayName("RecentProfilesLimit")]
	[LCategory("CatLimits")]
	[LDescription("RecentProfilesLimit")]
	public int RecentProfilesLimit
	{
		get
		{
			return _RecentProfilesLimit;
		}
		set
		{
			_RecentProfilesLimit = value;
		}
	}

	[Browsable(false)]
	public string RestoredElementsFN
	{
		get
		{
			return _RestoredElementsFN;
		}
		set
		{
			_RestoredElementsFN = value;
		}
	}

	[LCategory("CatPW")]
	[LDescription("SaveGshopSevIntoCurrentDir")]
	[LDisplayName("SaveGshopSevIntoCurrentDir")]
	public bool SaveGshopSevIntoCurrentDir
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _SaveGshopSevIntoCurrentDir;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_SaveGshopSevIntoCurrentDir = value;
		}
	}

	[LDisplayName("Server7zCommand")]
	[LCategory("SSH")]
	[LDescription("Server7zCommand")]
	public string Server7zCommand
	{
		get
		{
			return _Server7zCommand;
		}
		set
		{
			_Server7zCommand = value;
		}
	}

	[LCategory("CatFiles")]
	[LDescription("ServerPath")]
	[LDisplayName("ServerPath")]
	public string ServerPath
	{
		get
		{
			return _ServerPath;
		}
		set
		{
			_ServerPath = value;
		}
	}

	[LDisplayName("ShowHintsInPinnedHint")]
	[LDescription("ShowHintsInPinnedHint")]
	[LCategory("CatHints")]
	public bool ShowHintsInPinnedHint
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowHintsInPinnedHint;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowHintsInPinnedHint = value;
		}
	}

	[Browsable(false)]
	public bool ShowItemAmountInGshop
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowItemAmountInGshop;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowItemAmountInGshop = value;
		}
	}

	[LDescription("ShowItemCountInTabTitle")]
	[LCategory("CatElementsEditor")]
	[LDisplayName("ShowItemCountInTabTitle")]
	public bool ShowItemCountInTabTitle
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowItemCountInTabTitle;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowItemCountInTabTitle = value;
		}
	}

	[LDisplayName("ShowLicenseEmailInsteadOfName")]
	[LCategory("CatMain", 1)]
	[LDescription("ShowLicenseEmailInsteadOfName")]
	public bool ShowLicenseEmailInsteadOfName
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowLicenseEmailInsteadOfName;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowLicenseEmailInsteadOfName = value;
		}
	}

	[LCategory("CatMisc", -1)]
	[LDescription("ShowOriginalFieldsToo")]
	[LDisplayName("ShowOriginalFieldsToo")]
	public bool ShowOriginalFieldsToo
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowOriginalFieldsToo;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowOriginalFieldsToo = value;
		}
	}

	[Browsable(false)]
	[LDisplayName("ShowPercentageInMainWindow")]
	[LDescription("ShowPercentsInMainWindow")]
	[LCategory("CatMisc", -1)]
	public bool ShowPercentageInMainWindow
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowPercentageInMainWindow;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowPercentageInMainWindow = value;
		}
	}

	[Browsable(false)]
	[LDescription("ShowRefCountInItemList")]
	[LCategory("CatElementsEditor")]
	[LDisplayName("ShowRefCountInItemList")]
	public bool ShowRefCountInItemList
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowRefCountInItemList;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowRefCountInItemList = value;
		}
	}

	[LDescription("ShowSubitemsCountInListView")]
	[LDisplayName("ShowSubitemsCountInListView")]
	[LCategory("CatElementsEditor")]
	public bool ShowSubitemsCountInListView
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ShowSubitemsCountInListView;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ShowSubitemsCountInListView = value;
		}
	}

	[LDescription("TasksHintItemsLimit")]
	[LCategory("CatHints")]
	[LDisplayName("TasksHintItemsLimit")]
	public int TasksHintItemsLimit
	{
		get
		{
			return _TasksHintItemsLimit;
		}
		set
		{
			_TasksHintItemsLimit = value;
		}
	}

	[LDisplayName("ToolTipReferencesNumLimit")]
	[LDescription("ToolTipReferencesNumLimit")]
	[LCategory("CatHints")]
	public int ToolTipReferencesNumLimit
	{
		get
		{
			return _ToolTipReferencesNumLimit;
		}
		set
		{
			_ToolTipReferencesNumLimit = value;
		}
	}

	[LCategory("CatMisc", -1)]
	[LDescription("UpdateElementsTimeStamp")]
	[LDisplayName("UpdateElementsTimeStamp")]
	public bool UpdateElementsTimeStamp
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UpdateElementsTimeStamp;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UpdateElementsTimeStamp = value;
		}
	}

	[LDescription("UseAutoSizeForNewIconsWindow")]
	[LCategory("CatMain", 1)]
	[LDisplayName("UseAutoSizeForNewIconsWindow")]
	public bool UseAutoSizeForNewIconsWindow
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UseAutoSizeForNewIconsWindow;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UseAutoSizeForNewIconsWindow = value;
		}
	}

	[LDisplayName("UseBetaUpdateChannel")]
	[LDescription("UseBetaUpdateChannel")]
	[LCategory("CatMain", 1)]
	public bool UseBetaUpdateChannel
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UseBetaUpdateChannel;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UseBetaUpdateChannel = value;
		}
	}

	[LDescription("UseInvariantCulture")]
	[LCategory("CatSystem", -2)]
	[LDisplayName("UseInvariantCulture")]
	public bool UseInvariantCulture
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UseInvariantCulture;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UseInvariantCulture = value;
		}
	}

	[LDescription("UseNewLineWhenCopyFields")]
	[LCategory("CatCopyPaste")]
	[LDisplayName("UseNewLineWhenCopyFields")]
	public bool UseNewLineWhenCopyFields
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UseNewLineWhenCopyFields;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UseNewLineWhenCopyFields = value;
		}
	}

	[LCategory("CatSystem", -2)]
	[LDescription("UseSimpleFolderPicker")]
	[LDisplayName("UseSimpleFolderPicker")]
	public bool UseSimpleFolderPicker
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UseSimpleFolderPicker;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UseSimpleFolderPicker = value;
		}
	}

	[LDisplayName("UseSmartUniqueID")]
	[LCategory("CatElementsEditor")]
	[LDescription("UseSmartUniqueID")]
	public bool UseSmartUniqueID
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _UseSmartUniqueID;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_UseSmartUniqueID = value;
		}
	}

	[LDescription("ViewOnlyUniqueReferences")]
	[LDisplayName("ViewOnlyUniqueReferences")]
	[LCategory("CatElementsEditor")]
	public bool ViewOnlyUniqueReferences
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _ViewOnlyUniqueReferences;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_ViewOnlyUniqueReferences = value;
		}
	}

	[LDisplayName("WaitBeforeLoadIcons")]
	[LDescription("WaitBeforeLoadIcons")]
	[LCategory("CatSystem", -2)]
	public bool WaitBeforeLoadIcons
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _WaitBeforeLoadIcons;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_WaitBeforeLoadIcons = value;
		}
	}

	[LCategory("CatFiles")]
	[LDisplayName("WorldTargetsPath")]
	[LDescription("WorldTargetsPath")]
	public string WorldTargetsPath
	{
		get
		{
			return _WorldTargetsPath;
		}
		set
		{
			_WorldTargetsPath = value;
		}
	}

	[LDisplayName("YandexApiKey")]
	[LDescription("YandexApiKey")]
	[LCategory("CatMisc", -1)]
	public string YandexApiKey
	{
		get
		{
			return _YandexApiKey;
		}
		set
		{
			_YandexApiKey = value;
		}
	}

	public ADDITIONAL_PARAMS()
	{
		RestoreByDefault();
	}

	public static ADDITIONAL_PARAMS LoadFromBase64(string sBase64)
	{
		ADDITIONAL_PARAMS aDDITIONAL_PARAMS = null;
		if (!string.IsNullOrWhiteSpace(sBase64) && sBase64.Length > 1500)
		{
			MemoryStream memoryStream = null;
			try
			{
				memoryStream = new MemoryStream(Convert.FromBase64String(sBase64));
				aDDITIONAL_PARAMS = new BinaryFormatter().Deserialize(memoryStream) as ADDITIONAL_PARAMS;
			}
			catch (Exception ex)
			{
				string title = "Additional params is corrupted!";
				string text = "\nDefault params are restored.";
				global::RSGlobal.RSGlobal.msgbox_err(string.Concat("Error: " + ex.Message, text), title);
			}
			finally
			{
				memoryStream?.Close();
			}
		}
		if (aDDITIONAL_PARAMS == null)
		{
			aDDITIONAL_PARAMS = new ADDITIONAL_PARAMS();
		}
		if (string.IsNullOrWhiteSpace(aDDITIONAL_PARAMS._ModelsPckBaseName))
		{
			aDDITIONAL_PARAMS._ModelsPckBaseName = "models";
		}
		return aDDITIONAL_PARAMS;
	}

	public static string SerializeToBase64(ADDITIONAL_PARAMS p)
	{
		MemoryStream memoryStream = new MemoryStream();
		new BinaryFormatter().Serialize(memoryStream, p);
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public ADDITIONAL_PARAMS GetClone()
	{
		ADDITIONAL_PARAMS result = LoadFromBase64(SerializeToBase64(this));
		GC.KeepAlive(this);
		return result;
	}

	public Color GetColor(int color_id)
	{
		Color[] array = colors;
		if (array != null && color_id < (nint)array.LongLength)
		{
			return array[color_id];
		}
		Color white = Color.White;
		GC.KeepAlive(this);
		return white;
	}

	public FIELD_DATA_TYPE_ENUM GetCustomAddonType(int id)
	{
		int value = 0;
		Dictionary<int, int> customAddonsTypes = CustomAddonsTypes;
		if (customAddonsTypes != null && !customAddonsTypes.TryGetValue(id, out value))
		{
			value = 0;
		}
		GC.KeepAlive(this);
		return (FIELD_DATA_TYPE_ENUM)value;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsPropertyChanged(string propName)
	{
		PropertyInfo[] properties = PrevParams.GetType().GetProperties();
		int num = 0;
		if (0 < (nint)properties.LongLength)
		{
			do
			{
				PropertyInfo propertyInfo = properties[num];
				if (!(propertyInfo.Name == propName) || propertyInfo.GetValue(PrevParams, null) == propertyInfo.GetValue(this, null))
				{
					num++;
					continue;
				}
				GC.KeepAlive(this);
				return true;
			}
			while (num < (nint)properties.LongLength);
		}
		return false;
	}

	public void RestoreByDefault()
	{
		_AppVersion = 202502;
		_DisableIconsDictCache = false;
		_BackupItemDesc = true;
		_BackupItemColor = true;
		_AutoSetUniqueID = true;
		_PWGShopDefaultVersion = PW_GSHOP_VERSION.PW_1_7_6;
		_ConvertVersion29To27WhenSendToServer_PW = true;
		_ConvertVersion12To7WhenSendToServer_PW = true;
		Color[] array = new Color[15];
		Color white = Color.White;
		array[0] = white;
		colors = array;
		Color color = Color.FromArgb(140, 140, 239);
		colors[1] = color;
		Color gold = Color.Gold;
		colors[2] = gold;
		Color color2 = Color.FromArgb(170, 50, 255);
		colors[3] = color2;
		ref Color reference = ref colors[4];
		reference = SpecialColors.OrangeColorPW;
		Color white2 = Color.White;
		colors[5] = white2;
		Color darkGray = Color.DarkGray;
		colors[6] = darkGray;
		Color mediumSpringGreen = Color.MediumSpringGreen;
		colors[7] = mediumSpringGreen;
		Color red = Color.Red;
		colors[8] = red;
		int num = 9;
		do
		{
			Color white3 = Color.White;
			colors[num] = white3;
			num++;
		}
		while (num < 15);
		SetDefaults(201740);
		SetDefaults(201750);
		int num2 = 201790;
		do
		{
			SetDefaults(num2);
			num2++;
		}
		while (num2 <= 202502);
	}

	public void SetDefaults(int app_version)
	{
		switch (app_version)
		{
		case 201740:
			_LineIconsCount = 30;
			_ShowRefCountInItemList = true;
			break;
		case 201750:
			_TasksHintItemsLimit = 40;
			_AutoDownloadUpdates = true;
			_LoadFieldPos = true;
			break;
		case 201790:
			_ToolTipReferencesNumLimit = 5;
			_PWDBLang = "en";
			break;
		case 201792:
			_ShowHintsInPinnedHint = true;
			_LiveSearchMatchesLimit = 20;
			_ShowOriginalFieldsToo = false;
			break;
		case 201793:
			_WaitBeforeLoadIcons = false;
			break;
		case 201795:
		{
			string text = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			_DontRandomizeNpcTalk = text == "ch";
			break;
		}
		case 201800:
			_FavoriteItemsLimit = 30;
			_ModelsPckBaseName = "models";
			break;
		case 201801:
			_RecentItemsLimit = 30;
			break;
		case 201805:
			_DisableShopPriceTaxCalculation = false;
			_UpdateElementsTimeStamp = false;
			_UseBetaUpdateChannel = false;
			RAE.RSGlobal.KeepOnlyUniqueValues(ref ElementsRecentItemsGlobal);
			break;
		case 201809:
			_bShowItemIdOnHint = true;
			_PasteDependenciesMode = DEPENDENCIES_PASTE_MODE.SKIP_EXISTED_DEPENDENCIES;
			_PasteWithDependencies = true;
			_PasteWithDesc = false;
			_PasteAutoSetUniqueID = false;
			break;
		case 201821:
			_NewTitleGiftIcon = "执子之手.dds";
			_RecentElementsLimit = 30;
			_RecentProfilesLimit = 20;
			break;
		case 201825:
			_UseSimpleFolderPicker = false;
			_UseSmartUniqueID = false;
			_IncludeQuestIntoItemHint = true;
			_IncludeQuestFromSubitems = true;
			break;
		case 201831:
			_UseNewLineWhenCopyFields = false;
			_MoneyFields = "shop_price;price;money_average;money_var;repairfee;decompose_price;install_price;uninstall_price;first_buy_price;first_buy_price;money_hatched;money_restored;money;join_money_cost;sign_up_money_cost;produce_consume_money;money_min;money_max;produce_consume_money;faction_money;page_\\d+_item_\\d+_price;level_list_\\d+_hole_list_\\d+_price;level_\\d+_upgrade_consume_money;level_\\d+_faction_money_cost;pages_\\d+_goods_\\d+_faction_money_cost";
			break;
		case 201836:
			_ShowItemAmountInGshop = true;
			break;
		case 201837:
			_CurrentGShopSaleOption = 0u;
			_HighlightLiveSearchMatches = true;
			break;
		case 201839:
			_HintIdDuplicatesLimit = 10;
			_ShowSubitemsCountInListView = true;
			_ListHintItemsLimit = 20;
			break;
		case 201842:
			_SaveGshopSevIntoCurrentDir = false;
			_DisableAllHints = false;
			break;
		case 201850:
			_AllowToEditAddonsId = false;
			_ShowPercentageInMainWindow = true;
			_UseInvariantCulture = false;
			break;
		case 201851:
			_LockFieldsScales = false;
			break;
		case 201874:
			_ShowLicenseEmailInsteadOfName = false;
			_Domain2TimeBetweenMaps = 20;
			break;
		case 201881:
			_ExperimentalIcons = false;
			_EnableSimpleProtection = false;
			break;
		case 201901:
			_ItemsImportCompatibilityUdE = false;
			_ShowItemCountInTabTitle = true;
			_DontOpenFieldTypesAfterSaving = false;
			_DisableParallelElementsLoading = false;
			_AutoSaveFieldTypes = true;
			_EnableFieldNameChange = true;
			_ItemsListNameColumnWidth = 232;
			_ItemsListIdColumnWidth = 57;
			_ItemsListRefCountColumnWidth = 36;
			_EditorSplitterDistance = 363;
			_IgnoreItemCountOnLoading = false;
			_DontUpdateRealTimestamp = false;
			break;
		case 201903:
			_FieldsFont = new Font("Arial Unicode MS", 9.5f);
			break;
		case 201904:
			_Server7zCommand = "7z";
			break;
		case 201910:
			_ItemsFont = new Font("Arial Unicode MS", 9.5f);
			break;
		case 201940:
			_ViewOnlyUniqueReferences = false;
			_DontLoadLuaFromPck = false;
			break;
		case 201960:
			_ShowPercentageInMainWindow = false;
			break;
		case 202000:
			_EnableFieldsTabs = true;
			break;
		case 202400:
			_UseAutoSizeForNewIconsWindow = true;
			break;
		case 202300:
			_ModelsPath = "players\\装备";
			_DisableNewIconsWindow = false;
			break;
		case 202133:
			_DisableTooHighIdErrors = false;
			break;
		}
	}
}
