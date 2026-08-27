using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MppcLibrary;
using RAE;
using RSGlobal;
using UdE;

public class eList
{
	public sealed class FieldIndexer
	{
		private readonly eList owner;

		private readonly bool useUnderscoreArrays;

		public FieldIndexer(eList owner, bool useUnderscoreArrays)
		{
			this.owner = owner;
			this.useUnderscoreArrays = useUnderscoreArrays;
		}

		public int get(string name)
		{
			if (string.Equals(name, "ID", StringComparison.OrdinalIgnoreCase))
			{
				return 0;
			}
			string[] array = (useUnderscoreArrays ? owner._elementFields : owner.elementFields);
			return (array == null) ? (-1) : Array.IndexOf(array, name);
		}
	}

	public static Encoding GBK = Encoding.GetEncoding("GBK");

	private int f;

	private string field_name;

	private readonly FieldIndexer _fieldsAccessor;

	private readonly FieldIndexer _underscoreFieldsAccessor;

	public static CommonStorage CStorage;

	public static ELEMENTS_CRYPTER ElementsCrypter;

	public GAMES Game;

	public FIELDS_TRANSLATER TranslationGlobal;

	public FIELDS_TRANSLATER FieldsTranslation;

	public int ListIndex;

	public ItemType ListType;

	public int _list_type;

	public int _idSpace;

	public int item_size;

	public ID_SPACE SpaceId = ID_SPACE.invalid;

	public bool bMatters = false;

	public bool bItemsOrderingChanged = false;

	public bool bListStructChanged = false;

	public string[] NamesCache;

	public bool IdsMakingNow = false;

	public List<int> IDs;

	private HashSet<int> _IDsHashSet;

	private Dictionary<int, int> _IDsFast;

	public FIELD_TYPES_DB FieldTypesDB;

	public List<FIELD_SET> FieldSets;

	public List<string> HintFields;

	public Dictionary<int, FIELD_LIMITS> FieldLimits;

	public EL_COMPUTER_DATA NPC_TALK;

	public object[] SourceItemStruct;

	public string sAutoOffset;

	public string ListName;

	public string uListName;

	public long listOffset;

	public byte[] listOffsetData;

	public string[] elementFields;

	public string[] elementTypes;

	public object[][] elementValues;

	public FIELD_DATA_TYPE[] FieldDataTypes;

	public string[] _elementFields;

	public string[] _elementTypes;

	public long d_ListOffset;

	public byte[][] d_elementBytes;

	public long[] d_elementOffsets;

	public int NameFieldIndex;

	public int TypeFieldIndex;

	public int SubTypeFieldIndex;

	public int ColorFieldIndex;

	public int IconFieldIndex;

	public int ModelFieldIndex;

	public bool IsTgaIcon = false;

	public FIELDTYPE[] fieldtypes;

	public Dictionary<int, int> fieldtypes_extra;

	public Dictionary<int, int[]> FieldsBindedLists;

	public Dictionary<int, List<int>> References;

	public static List<byte> saveValidator;

	public static object i0 = 0;

	public static object f0 = 0f;

	private const int CachedIntMin = -1;

	private const int CachedIntMax = 4096;

	private static readonly object[] CachedInts = CreateCachedInts();

	private static readonly object[] CachedUInts = CreateCachedUInts();

	private static readonly Dictionary<int, byte[]> EmptyByteArrays = new Dictionary<int, byte[]>();

	private static object[] CreateCachedInts()
	{
		object[] values = new object[CachedIntMax - CachedIntMin + 1];
		for (int value = CachedIntMin; value <= CachedIntMax; value++)
		{
			values[value - CachedIntMin] = value;
		}
		return values;
	}

	private static object[] CreateCachedUInts()
	{
		object[] values = new object[CachedIntMax + 1];
		for (uint value = 0; value <= CachedIntMax; value++)
		{
			values[value] = value;
		}
		return values;
	}

	private static byte[] ReadFixedBytes(BinaryReader br, int length)
	{
		byte[] value = br.ReadBytes(length);
		bool empty = value.Length == length;
		for (int i = 0; empty && i < value.Length; i++)
		{
			empty = value[i] == 0;
		}
		if (!empty)
		{
			return value;
		}
		lock (EmptyByteArrays)
		{
			if (!EmptyByteArrays.TryGetValue(length, out byte[] shared))
			{
				shared = value;
				EmptyByteArrays[length] = shared;
			}
			return shared;
		}
	}

	public pw_mppc mppc_unmanaged = new pw_mppc_unmanaged();

	public pw_mppc mppc_managed = new pw_mppc_managed();

	public int LastFieldIndex => (int)((nint)elementTypes.LongLength - 1);

	public int FieldCount => elementTypes.Length;

	public int ItemCount
	{
		get
		{
			object[][] array = elementValues;
			return (int)((array != null) ? array.LongLength : 0);
		}
	}

	public string FriendlyFields
	{
		get
		{
			string result = null;
			if (f < elementTypes.Length)
			{
				result = NamesConverter.GetFieldFriendlyName(elementFields[f]);
			}
			GC.KeepAlive(this);
			return result;
		}
	}

	public string Name
	{
		get
		{
			if (global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES)
			{
				return uListName;
			}
			return ListName;
		}
	}

	public FIELD_DATA_TYPE_ENUM dtype
	{
		get
		{
			if (field_name == "ID" || field_name == "id")
			{
				GC.KeepAlive(this);
				return FIELD_DATA_TYPE_ENUM.Int;
			}
			int num = Array.IndexOf(elementFields, field_name);
			if (num > -1)
			{
				GC.KeepAlive(this);
				return FieldDataTypes[num].data_type;
			}
			return FIELD_DATA_TYPE_ENUM.Unknown;
		}
	}

	public FieldIndexer _fields => _underscoreFieldsAccessor;

	public FieldIndexer fields => _fieldsAccessor;

	public string this[string field_name, string type]
	{
		get
		{
			string result = null;
			string[] array = elementFields;
			if (array != null)
			{
				int num = Array.IndexOf(array, field_name);
				if (num > -1)
				{
					if (type == "type")
					{
						result = elementTypes[num];
					}
					else if (type == "name")
					{
						result = elementFields[num];
					}
				}
			}
			return result;
		}
		set
		{
			string[] array = elementFields;
			if (array == null)
			{
				return;
			}
			int num = Array.IndexOf(array, field_name);
			if (num > -1)
			{
				if (type == "type")
				{
					elementTypes[num] = value;
				}
				else if (type == "name")
				{
					elementFields[num] = value;
				}
			}
		}
	}

	public object this[int e, string field_name]
	{
		get
		{
			object result = null;
			if (elementValues != null)
			{
				int num = Array.IndexOf(elementFields, field_name);
				if (num > -1)
				{
					result = elementValues[e][num];
				}
			}
			return result;
		}
		set
		{
			string[] array = elementFields;
			if (array != null)
			{
				int num = Array.IndexOf(array, field_name);
				if (num > -1)
				{
					elementValues[e][num] = value;
				}
			}
		}
	}

	public int this[string field_name] => get_fields(field_name);

	public Dictionary<int, int> IDsFast
	{
		get
		{
			if (_IDsFast == null)
			{
				UpdateFastIDs();
			}
			return _IDsFast;
		}
	}

	public HashSet<int> IDsHashSet
	{
		get
		{
			if (_IDsHashSet == null)
			{
				UpdateIDsHashSet();
			}
			return _IDsHashSet;
		}
	}

	public int get_fields(string name)
	{
		return fields.get(name);
	}

	public eList()
	{
		_fieldsAccessor = new FieldIndexer(this, useUnderscoreArrays: false);
		_underscoreFieldsAccessor = new FieldIndexer(this, useUnderscoreArrays: true);
		NameFieldIndex = -1;
		TypeFieldIndex = -1;
		SubTypeFieldIndex = -1;
		IconFieldIndex = -1;
		ColorFieldIndex = -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldExist(string field)
	{
		return get_fields(field) > -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Exists(string field)
	{
		return get_fields(field) > -1;
	}

	public void AddFieldSets(string line, [MarshalAs(UnmanagedType.U1)] bool bNotInterrelated)
	{
		if (FieldSets == null)
		{
			FieldSets = new List<FIELD_SET>();
		}
		string[] array = line.Split(';');
		int num = 0;
		int nameID = 854;
		if (global::RSGlobal.RSGlobal.IsUIntFast(array[0]))
		{
			nameID = global::RSGlobal.RSGlobal.UIntParseFast(array[0]);
			num = 1;
		}
		FIELD_SET fIELD_SET = new FIELD_SET(nameID, array.Length - num);
		int num2 = num;
		if (num < array.Length)
		{
			do
			{
				char[] separator = new char[1] { '=' };
				string[] array2 = array[num2].Split(separator);
				int num3 = get_fields(array2[0]);
				if (num3 > 0)
				{
					fIELD_SET.Fields.Add(num3, global::RSGlobal.RSGlobal.UIntParseFast(array2[1]));
				}
				num2++;
			}
			while (num2 < array.Length);
		}
		if (fIELD_SET.Fields.Count > 0)
		{
			FieldSets.Add(fIELD_SET);
		}
		GC.KeepAlive(this);
	}

	public static string GetFieldName(ref FIELDS_TRANSLATER GlobalTranslation, ref FIELDS_TRANSLATER FieldsTranslation, ref string[] elementFields, int f, ref bool bTranslationExist)
	{
		string text = null;
		string text2 = elementFields[f];
		if (global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES)
		{
			return text2;
		}
		if (GlobalTranslation != null)
		{
			text = null;
			FIELDS_TRANSLATER fIELDS_TRANSLATER = FieldsTranslation;
			if (fIELDS_TRANSLATER == null)
			{
				goto IL_006c;
			}
			if (!fIELDS_TRANSLATER.TryGetTranslation(text2, ref text))
			{
				FIELDS_TRANSLATER fIELDS_TRANSLATER2 = FieldsTranslation;
				if (fIELDS_TRANSLATER2 == null || !fIELDS_TRANSLATER2.TryGetTranslationRegEx(text2, ref text))
				{
					goto IL_006c;
				}
			}
			goto IL_0097;
		}
		text2 = NamesConverter.GetFieldFriendlyName(text2);
		goto IL_00e1;
		IL_00e1:
		return text2;
		IL_006c:
		if (!GlobalTranslation.TryGetTranslation(text2, ref text) && !GlobalTranslation.TryGetTranslationRegEx(text2, ref text))
		{
			text2 = NamesConverter.GetFieldFriendlyName(text2);
		}
		goto IL_0097;
		IL_0097:
		if (text != null)
		{
			text2 = text;
			if (CommonStorage.AParams.ShowOriginalFieldsToo)
			{
				string text3 = "]";
				text2 = text + " [" + elementFields[f] + text3;
			}
			bTranslationExist = true;
		}
		goto IL_00e1;
	}

	public string GetFieldName(int f, ref bool bTranslationExist)
	{
		string fieldName = GetFieldName(ref TranslationGlobal, ref FieldsTranslation, ref elementFields, f, ref bTranslationExist);
		GC.KeepAlive(this);
		return fieldName;
	}

	public string GetFieldName(int f)
	{
		bool bTranslationExist = false;
		return GetFieldName(f, ref bTranslationExist);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFieldTranslationExist(int f)
	{
		bool bTranslationExist = false;
		GetFieldName(f, ref bTranslationExist);
		return bTranslationExist;
	}

	public static string GetValue(object obj_val, string type, [MarshalAs(UnmanagedType.U1)] bool roundTrip)
	{
		switch (type)
		{
		case "int":
			return ((int)obj_val).ToString();
		case "uint":
			return Convert.ToString((uint)obj_val);
		case "int64":
			return Convert.ToString((long)obj_val);
		case "uint64":
			return Convert.ToString((ulong)obj_val);
		case "float":
		{
			float num6 = (float)obj_val;
			if (roundTrip)
			{
				float num7 = num6;
				return num7.ToString("G9");
			}
			float num8 = num6;
			return num8.ToString("F9");
		}
		case "double":
		{
			double num3 = (double)obj_val;
			if (roundTrip)
			{
				double num4 = num3;
				return num4.ToString("G17");
			}
			double num5 = num3;
			return num5.ToString("F17");
		}
		default:
			if (type[0] == 'w')
			{
				string text = Encoding.Unicode.GetString((byte[])obj_val);
				int num = text.IndexOf('\0');
				return (num >= 0) ? text.Substring(0, num) : text;
			}
			if (type[0] == 's')
			{
				string text2 = GBK.GetString((byte[])obj_val);
				int num2 = text2.IndexOf('\0');
				return (num2 >= 0) ? text2.Substring(0, num2) : text2;
			}
			if (type[0] == 'b')
			{
				return BitConverter.ToString((byte[])obj_val);
			}
			if (type == "int16")
			{
				return Convert.ToString((short)obj_val);
			}
			if (type == "uint16")
			{
				return Convert.ToString((short)obj_val);
			}
			return "";
		}
	}

	public double GetValueDouble(int e, int f)
	{
		// Listas 1.7.4 podem referenciar campos ausentes em certos registros.
		// Uma prévia/tooltip inválida não deve encerrar o editor.
		if (elementValues == null || e < 0 || e >= elementValues.Length ||
			elementValues[e] == null || f < 0 || f >= elementValues[e].Length ||
			FieldDataTypes == null || f >= FieldDataTypes.Length)
		{
			return 0.0;
		}
		ref object reference = ref elementValues[e][f];
		double result = 0.0;
		switch (FieldDataTypes[f].data_type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
			result = (int)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Int16:
			result = (short)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.UInt:
			result = (uint)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Int64:
			result = (long)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.UInt64:
			result = (ulong)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Float:
			result = (float)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Double:
			result = (double)reference;
			break;
		}
		return result;
	}

	public float GetValueFloat(int e, int f)
	{
		ref object reference = ref elementValues[e][f];
		float result = 0f;
		switch (FieldDataTypes[f].data_type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
			result = (int)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Int16:
			result = (short)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.UInt:
			result = (uint)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Int64:
			result = (long)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.UInt64:
			result = (ulong)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Float:
			result = (float)reference;
			break;
		case FIELD_DATA_TYPE_ENUM.Double:
			result = (float)(double)reference;
			break;
		}
		return result;
	}

	public string GetValue(int ElementIndex, int FieldIndex, [MarshalAs(UnmanagedType.U1)] bool roundTrip)
	{
		if (ElementIndex < 0 || FieldIndex < 0)
		{
			return "";
		}
		object[][] array = elementValues;
		if (array == null || ElementIndex >= array.Length)
		{
			return "";
		}
		object[] array2 = array[ElementIndex];
		if (array2 == null || FieldIndex >= array2.Length)
		{
			return "";
		}
		string[] array3 = elementTypes;
		if (array3 == null || FieldIndex >= array3.Length)
		{
			return "";
		}
		string value = GetValue(array2[FieldIndex], array3[FieldIndex], roundTrip);
		GC.KeepAlive(this);
		return value;
	}

	public string GetValue(int ElementIndex, int FieldIndex)
	{
		string value = GetValue(ElementIndex, FieldIndex, roundTrip: false);
		GC.KeepAlive(this);
		return value;
	}

	public float GetValueF(int ElementIndex, int FieldIndex)
	{
		return GetValueFloat(ElementIndex, FieldIndex);
	}

	public decimal GetValueDecimal(int e, int f)
	{
		decimal num = default(decimal);
		ref object reference = ref elementValues[e][f];
		num = FieldDataTypes[f].data_type switch
		{
			FIELD_DATA_TYPE_ENUM.Int => (int)reference, 
			FIELD_DATA_TYPE_ENUM.Int16 => (short)reference, 
			FIELD_DATA_TYPE_ENUM.UInt => (uint)reference, 
			FIELD_DATA_TYPE_ENUM.Int64 => (long)reference, 
			FIELD_DATA_TYPE_ENUM.UInt64 => (ulong)reference, 
			FIELD_DATA_TYPE_ENUM.Float => RAE.RSGlobal.ToDecimalSafe((float)reference), 
			FIELD_DATA_TYPE_ENUM.Double => RAE.RSGlobal.ToDecimalSafe((double)reference), 
			_ => default(decimal), 
		};
		GC.KeepAlive(this);
		return num;
	}

	public double GetValueD(int ElementIndex, int FieldIndex)
	{
		return GetValueDouble(ElementIndex, FieldIndex);
	}

	public void CheckFieldLimits(int f, ref double value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			double num = minimum;
			long maximum = fIELD_LIMITS.maximum;
			double num2 = maximum;
			double num3 = value;
			if (num3 < num || num3 > num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				num3 = value;
				if (num3 < num)
				{
					value = num;
				}
				else if (num3 < num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void CheckFieldLimits(int f, ref int value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			int num = (int)minimum;
			long maximum = fIELD_LIMITS.maximum;
			int num2 = (int)maximum;
			int num3 = value;
			if (num3 < num || num3 > num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				int num4 = value;
				if (num4 < num)
				{
					value = num;
				}
				else if (num4 < num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void CheckFieldLimits(int f, ref float value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			float num = minimum;
			long maximum = fIELD_LIMITS.maximum;
			float num2 = maximum;
			float num3 = value;
			if ((double)num3 < (double)num || (double)num3 > (double)num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				num3 = value;
				if ((double)num3 < (double)num)
				{
					value = num;
				}
				else if ((double)num3 < (double)num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void CheckFieldLimits(int f, ref short value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			short num = (short)minimum;
			long maximum = fIELD_LIMITS.maximum;
			short num2 = (short)maximum;
			short num3 = value;
			if (num3 < num || num3 > num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				short num4 = value;
				if (num4 < num)
				{
					value = num;
				}
				else if (num4 < num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void CheckFieldLimits(int f, ref uint value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			uint num = (uint)minimum;
			long maximum = fIELD_LIMITS.maximum;
			uint num2 = (uint)maximum;
			uint num3 = value;
			if (num3 < num || num3 > num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				uint num4 = value;
				if (num4 < num)
				{
					value = num;
				}
				else if (num4 < num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void CheckFieldLimits(int f, ref long value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			long num = minimum;
			long maximum = fIELD_LIMITS.maximum;
			long num2 = maximum;
			long num3 = value;
			if (num3 < num || num3 > num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				long num4 = value;
				if (num4 < num)
				{
					value = num;
				}
				else if (num4 < num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void CheckFieldLimits(int f, ref ulong value)
	{
		Dictionary<int, FIELD_LIMITS> fieldLimits = FieldLimits;
		if (fieldLimits != null && fieldLimits.ContainsKey(f))
		{
			FIELD_LIMITS fIELD_LIMITS = FieldLimits[f];
			long minimum = fIELD_LIMITS.minimum;
			ulong num = (ulong)minimum;
			long maximum = fIELD_LIMITS.maximum;
			ulong num2 = (ulong)maximum;
			ulong num3 = value;
			if (num3 < num || num3 > num2)
			{
				object[] array = new object[3];
				bool bTranslationExist = false;
				string fieldName = GetFieldName(f, ref bTranslationExist);
				array[0] = fieldName;
				array[1] = minimum;
				array[2] = maximum;
				CStorage.Alert(945, array);
				ulong num4 = value;
				if (num4 < num)
				{
					value = num;
				}
				else if (num4 < num2)
				{
					value = num2;
				}
			}
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(int ElementIndex, int FieldIndex, decimal dvalue)
	{
		switch (FieldDataTypes[FieldIndex].data_type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
		{
			decimal num2 = 2147483647m;
			if (dvalue > num2)
			{
				dvalue = 2147483647m;
			}
			int num3 = (int)dvalue;
			object[] array = elementValues[ElementIndex];
			if (num3 == (int)array[FieldIndex])
			{
				return false;
			}
			array[FieldIndex] = num3;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.Int16:
		{
			decimal num8 = 32767m;
			if (dvalue > num8)
			{
				dvalue = 32767m;
			}
			short num9 = Convert.ToInt16(dvalue);
			object[] array5 = elementValues[ElementIndex];
			if (num9 == (short)array5[FieldIndex])
			{
				return false;
			}
			array5[FieldIndex] = num9;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.UInt:
		{
			decimal num4 = 4294967295m;
			_ = dvalue > num4;
			uint num5 = (uint)dvalue;
			object[] array2 = elementValues[ElementIndex];
			if (num5 == (uint)array2[FieldIndex])
			{
				return false;
			}
			array2[FieldIndex] = num5;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.Int64:
		{
			long num7 = (long)dvalue;
			object[] array4 = elementValues[ElementIndex];
			if (num7 == (long)array4[FieldIndex])
			{
				return false;
			}
			array4[FieldIndex] = num7;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.UInt64:
		{
			ulong num10 = (ulong)dvalue;
			object[] array6 = elementValues[ElementIndex];
			if (num10 == (ulong)array6[FieldIndex])
			{
				return false;
			}
			array6[FieldIndex] = num10;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.Float:
		{
			float num6 = (float)dvalue;
			object[] array3 = elementValues[ElementIndex];
			if ((double)num6 == (double)(float)array3[FieldIndex])
			{
				return false;
			}
			array3[FieldIndex] = num6;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.Double:
		{
			double num = (double)elementValues[ElementIndex][FieldIndex];
			if ((double)dvalue == num)
			{
				return false;
			}
			elementValues[ElementIndex][FieldIndex] = (double)dvalue;
			return true;
		}
		default:
			GC.KeepAlive(this);
			return false;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValue(int e, int f, string Value)
	{
		FIELD_DATA_TYPE[] fieldDataTypes = FieldDataTypes;
		switch (fieldDataTypes[f].data_type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
			return SetValueInt(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.Int16:
			return SetValueShort(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.UInt:
			return SetValueUInt(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.Int64:
			return SetValueLong(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.UInt64:
			return SetValueULong(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.Float:
			return SetValueFloat(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.Double:
			return SetValueDouble(e, f, Value);
		case FIELD_DATA_TYPE_ENUM.String:
		{
			byte[] array4 = new byte[fieldDataTypes[f].size];
			byte[] bytes2 = Encoding.GetEncoding("GBK").GetBytes(Value);
			int num4 = bytes2.Length;
			int num5 = array4.Length;
			if (num4 >= num5)
			{
				num4 = num5 - 1;
			}
			Array.Copy(bytes2, array4, num4);
			elementValues[e][f] = array4;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.WString:
		{
			byte[] array3 = new byte[fieldDataTypes[f].size];
			byte[] bytes = Encoding.Unicode.GetBytes(Value);
			int num2 = bytes.Length;
			int num3 = array3.Length;
			if (num2 >= num3)
			{
				num2 = num3 - 2;
			}
			Array.Copy(bytes, array3, num2);
			elementValues[e][f] = array3;
			return true;
		}
		case FIELD_DATA_TYPE_ENUM.Bool:
		{
			string[] array = Value.Split('-');
			byte[] array2 = new byte[FieldDataTypes[f].size];
			int num = 0;
			if (array.Length != 0)
			{
				do
				{
					array2[num] = Convert.ToByte(array[num], 16);
					num++;
				}
				while (num < array.Length);
			}
			elementValues[e][f] = array2;
			return true;
		}
		default:
			return false;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueDouble(int e, int f, string Value)
	{
		if (!double.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if (result == (double)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueInt(int e, int f, string Value)
	{
		if (!int.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if (result == (int)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueFloat(int e, int f, string Value)
	{
		if (!float.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if ((double)result == (double)(float)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueShort(int e, int f, string Value)
	{
		if (!short.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if (result == (short)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueUInt(int e, int f, string Value)
	{
		if (!uint.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if (result == (uint)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueLong(int e, int f, string Value)
	{
		if (!long.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if (result == (long)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SetValueULong(int e, int f, string Value)
	{
		if (!ulong.TryParse(Value, out var result))
		{
			GC.KeepAlive(this);
			return false;
		}
		object[] array = elementValues[e];
		if (result == (ulong)array[f])
		{
			return false;
		}
		array[f] = result;
		return true;
	}

	public string GetType(int FieldIndex)
	{
		if (FieldIndex > -1)
		{
			return elementTypes[FieldIndex];
		}
		return "";
	}

	public void RemoveItem(int itemIndex)
	{
		object[][] array = elementValues;
		object[][] array2 = new object[array.Length - 1][];
		Array.Copy(array, 0, array2, 0, itemIndex);
		Array.Copy(elementValues, itemIndex + 1, array2, itemIndex, array2.Length - itemIndex);
		elementValues = array2;
		IDs.RemoveAt(itemIndex);
		GC.KeepAlive(this);
	}

	public int AddItems(List<object[]> newItems)
	{
		int num = elementValues.Length;
		int num2 = elementValues.Length;
		Array.Resize(ref elementValues, newItems.Count + num2);
		int num3 = elementValues.Length;
		int num4 = 0;
		int num5 = num;
		if (num < num3)
		{
			do
			{
				elementValues[num5] = newItems[num4];
				num4++;
				IDs.Add((int)elementValues[num5][0]);
				num5++;
			}
			while (num5 < num3);
		}
		GC.KeepAlive(this);
		return num3 - 1;
	}

	public void AddItem(int e, object[] itemValues)
	{
		object[][] array = elementValues;
		object[][] array2 = new object[array.Length + 1][];
		Array.Copy(array, 0, array2, 0, e);
		array2[e] = itemValues;
		Array.Copy(elementValues, e, array2, e + 1, array2.Length - e - 1);
		elementValues = array2;
		UpdateIDs();
	}

	public int AddItem(object[] itemValues)
	{
		Array.Resize(ref elementValues, elementValues.Length + 1);
		object[][] array = elementValues;
		array[array.Length - 1] = itemValues;
		IDs.Add((int)itemValues[0]);
		GC.KeepAlive(this);
		return elementValues.Length - 1;
	}

	public void MoveItem(int src_e, int dest_e)
	{
		object[][] array = elementValues;
		object[][] array2 = new object[array.Length][];
		object[] array3 = array[src_e];
		object[] array4 = new object[array3.Length];
		array3.CopyTo(array4, 0);
		if (src_e > dest_e)
		{
			Array.Copy(elementValues, 0, array2, 0, dest_e);
			array2[dest_e] = array4;
			Array.Copy(elementValues, dest_e, array2, dest_e + 1, src_e - dest_e);
			object[][] array5 = elementValues;
			Array.Copy(array5, src_e + 1, array2, src_e + 1, array5.Length - src_e - 1);
		}
		else
		{
			Array.Copy(elementValues, 0, array2, 0, src_e);
			Array.Copy(elementValues, src_e + 1, array2, src_e, dest_e - src_e);
			array2[dest_e] = array4;
			object[][] array6 = elementValues;
			int num = dest_e + 1;
			Array.Copy(array6, num, array2, num, array6.Length - dest_e - 1);
		}
		elementValues = array2;
		bItemsOrderingChanged = true;
		UpdateIDs();
	}

	public string GetParsedItemName(int e)
	{
		string parsedItemName = RSCommon.GetParsedItemName(GetValue(e, NameFieldIndex));
		GC.KeepAlive(this);
		return parsedItemName;
	}

	public unsafe static void WriteList(BinaryWriter bw, int l, eList[] Lists, int ConversationListIndex, ToolStripProgressBar progress, long* PrevPos, int* e, int* f, int[] fields_encrypt, ELEMENTS_SAVE_TYPE SaveType, int adding_key, GAMES Game, int Version, [MarshalAs(UnmanagedType.U1)] bool skipStrings, [MarshalAs(UnmanagedType.U1)] bool isRealm)
	{
		eList eList2 = Lists[l];
		bool flag = IsElementsPacked(Game, Version);
		int num = ((Game == GAMES.ROG || Game == GAMES.TOS) ? 1 : 0);
		int listItemSize;
		if (l != ConversationListIndex && !isRealm)
		{
			if ((byte)num != 0)
			{
				bw.Write(eList2._idSpace);
				bw.Write(eList2._list_type);
				bw.Write(eList2.item_size);
			}
			else if (Game == GAMES.PW && Version - 191 <= 158 && !skipStrings)
			{
				bw.Write(eList2._list_type);
			}
			int num2 = eList2.elementValues.Length;
			if (SaveType == ELEMENTS_SAVE_TYPE.PROTECT_WITH_LOGIN && l <= 40)
			{
				num2 -= Convert.ToInt32(Math.Floor(global::RSGlobal.RSGlobal.GetSecretNumber_unmanaged(adding_key, l)));
			}
			if (l < 20)
			{
				bw.Write(CommonStorage.ValidateValue(num2));
			}
			else
			{
				bw.Write(num2);
			}
			if (Game != GAMES.PW || Version < 191 || Version >= 350)
			{
				if (!skipStrings)
				{
					goto IL_016d;
				}
			}
			else if (!skipStrings)
			{
				listItemSize = eList2.item_size;
				goto IL_0162;
			}
			listItemSize = GetListItemSize(eList2, skipStrings);
			goto IL_0162;
		}
		goto IL_016d;
		IL_016d:
		if (eList2.elementValues.Length != 0)
		{
			if (flag && l != ConversationListIndex && !isRealm)
			{
				WriteItemsPacked(bw, l, Lists, ConversationListIndex, PrevPos, e, f, fields_encrypt, Game, Version, skipStrings);
			}
			else
			{
				WriteItems(bw, l, ref Lists, ConversationListIndex, PrevPos, e, f, fields_encrypt, Game, Version, skipStrings);
			}
		}
		return;
		IL_0162:
		bw.Write(listItemSize);
		goto IL_016d;
	}

	public unsafe static void WriteList(BinaryWriter bw, int l, eList[] Lists, int ConversationListIndex, GAMES Game, int Version, [MarshalAs(UnmanagedType.U1)] bool skipStrings, [MarshalAs(UnmanagedType.U1)] bool isRealm)
	{
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		WriteList(bw, l, Lists, ConversationListIndex, null, &num, &num2, &num3, null, ELEMENTS_SAVE_TYPE.FULL_SIGNATURE, 0, Game, Version, skipStrings, isRealm);
	}

	public unsafe static void WriteList(BinaryWriter bw, int l, ref eList[] Lists, int ConversationListIndex, GAMES Game, int Version)
	{
		long num = 0L;
		int num2 = 0;
		int num3 = 0;
		WriteList(bw, l, Lists, ConversationListIndex, null, &num, &num2, &num3, null, ELEMENTS_SAVE_TYPE.FULL_SIGNATURE, 0, Game, Version, skipStrings: false, isRealm: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsElementsPacked(GAMES Game, int Version)
	{
		if (Game == GAMES.ROG || Game == GAMES.TOS || Game == GAMES.SW)
		{
			goto IL_0062;
		}
		if (Game == GAMES.PW && Version >= 350)
		{
			int num = ((Version == 1488 || Version >= 30000) ? 1 : 0);
			if ((byte)num == 0)
			{
				goto IL_0062;
			}
		}
		int num2 = 0;
		goto IL_0058;
		IL_0058:
		return (byte)num2 != 0;
		IL_0062:
		num2 = 1;
		goto IL_0058;
	}

	public unsafe static void WriteItems(BinaryWriter bw, int l, ref eList[] Lists, int ConversationListIndex, long* PrevPos, int* e, int* f, int[] fields_encrypt, GAMES Game, int Version, [MarshalAs(UnmanagedType.U1)] bool skipStrings)
	{
		eList eList2 = Lists[l];
		*e = 0;
		if (0 >= (nint)eList2.elementValues.LongLength)
		{
			return;
		}
		do
		{
			*f = 0;
			if (0 < (nint)eList2.elementTypes.LongLength)
			{
				do
				{
					if (skipStrings)
					{
						FIELD_DATA_TYPE_ENUM data_type = eList2.FieldDataTypes[*f].data_type;
						if (data_type == FIELD_DATA_TYPE_ENUM.WString || data_type == FIELD_DATA_TYPE_ENUM.String)
						{
							goto IL_00a2;
						}
					}
					int num = *f;
					writeValue(bw, eList2.elementValues[*e][num], eList2.FieldDataTypes[num].data_type, num, fields_encrypt);
					goto IL_00a2;
					IL_00a2:
					(*f)++;
				}
				while (*f < (nint)eList2.elementTypes.LongLength);
			}
			if (l != ConversationListIndex)
			{
				eList2.elementValues[*e][(nint)eList2.elementTypes.LongLength] = null;
			}
			(*e)++;
		}
		while (*e < (nint)eList2.elementValues.LongLength);
	}

	public unsafe static void WriteItemsPacked(BinaryWriter bw, int l, eList[] Lists, int ConversationListIndex, long* PrevPos, int* e, int* f, int[] fields_encrypt, GAMES Game, int Version, [MarshalAs(UnmanagedType.U1)] bool skipStrings)
	{
		eList eList2 = Lists[l];
		int listItemSize = GetListItemSize(eList2, skipStrings: false);
		uint num = 0u;
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		int num2 = ((Game == GAMES.ROG || Game == GAMES.TOS) ? 1 : 0);
		bool flag = (byte)num2 != 0;
		*e = 0;
		if (0 < (nint)eList2.elementValues.LongLength)
		{
			do
			{
				MemoryStream memoryStream2 = new MemoryStream();
				BinaryWriter binaryWriter2 = new BinaryWriter(memoryStream2);
				BinaryReader binaryReader2 = new BinaryReader(memoryStream2);
				int num3 = 0;
				if (0 < (nint)eList2.elementTypes.LongLength)
				{
					do
					{
						writeValue(binaryWriter2, eList2.elementValues[*e][num3], eList2.FieldDataTypes[num3].data_type, num3, null);
						num3++;
					}
					while (num3 < (nint)eList2.elementTypes.LongLength);
				}
				memoryStream2.Position = 0L;
				byte[] array = binaryReader2.ReadBytes(listItemSize);
				byte[] array2 = ((!flag) ? RAE.RSGlobal.MPPCCompress(array) : ZlibHelpers.CompressDataZlib(array));
				binaryWriter2.Close();
				binaryReader2.Close();
				binaryWriter.Write(array2);
				short num4 = (short)array2.Length;
				bw.Write((int)eList2.elementValues[*e][0]);
				bw.Write(num4);
				num = (uint)num4 + num;
				eList2.elementValues[*e][(nint)eList2.elementTypes.LongLength] = null;
				(*e)++;
			}
			while (*e < (nint)eList2.elementValues.LongLength);
		}
		memoryStream.Position = 0L;
		bw.Write(num);
		bw.Write(binaryReader.ReadBytes((int)num));
		binaryWriter.Close();
		binaryReader.Close();
	}

	public static byte[] GetValueBytes(object value, FIELD_DATA_TYPE_ENUM type)
	{
		switch (type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
			return BitConverter.GetBytes((int)value);
		case FIELD_DATA_TYPE_ENUM.Int16:
			return BitConverter.GetBytes((short)value);
		case FIELD_DATA_TYPE_ENUM.UInt:
			return BitConverter.GetBytes((uint)value);
		case FIELD_DATA_TYPE_ENUM.Int64:
			return BitConverter.GetBytes((long)value);
		case FIELD_DATA_TYPE_ENUM.UInt64:
			return BitConverter.GetBytes((ulong)value);
		case FIELD_DATA_TYPE_ENUM.Float:
			return BitConverter.GetBytes((float)value);
		case FIELD_DATA_TYPE_ENUM.Double:
			return BitConverter.GetBytes((double)value);
		case FIELD_DATA_TYPE_ENUM.String:
		case FIELD_DATA_TYPE_ENUM.WString:
		case FIELD_DATA_TYPE_ENUM.Bool:
			return (byte[])value;
		default:
			return null;
		}
	}

	public static void writeValue(BinaryWriter bw, object value, FIELD_DATA_TYPE_ENUM type, int f, int[] fields_encrypt)
	{
		switch (type)
		{
		case FIELD_DATA_TYPE_ENUM.Int:
			bw.Write((int)value);
			break;
		case FIELD_DATA_TYPE_ENUM.Int16:
			bw.Write((short)value);
			break;
		case FIELD_DATA_TYPE_ENUM.UInt:
			bw.Write((uint)value);
			break;
		case FIELD_DATA_TYPE_ENUM.Int64:
			bw.Write((long)value);
			break;
		case FIELD_DATA_TYPE_ENUM.UInt64:
			bw.Write((ulong)value);
			break;
		case FIELD_DATA_TYPE_ENUM.Float:
			bw.Write((float)value);
			break;
		case FIELD_DATA_TYPE_ENUM.Double:
			bw.Write((double)value);
			break;
		case FIELD_DATA_TYPE_ENUM.String:
		case FIELD_DATA_TYPE_ENUM.WString:
		case FIELD_DATA_TYPE_ENUM.Bool:
			bw.Write((byte[])value);
			break;
		case FIELD_DATA_TYPE_ENUM.UInt16:
			break;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ReadList(BinaryReader br, int l, ref eList[] Lists, int ConversationListIndex, GAMES Game, int Version)
	{
		eList eList2 = Lists[l];
		eList2.Game = Game;
		if (l == ConversationListIndex)
		{
			int conversationListLength = GetConversationListLength(br);
			eList2.elementTypes[0] = "byte:" + conversationListLength;
			(eList2.elementValues = new object[1][])[0] = new object[(nint)eList2.elementTypes.LongLength];
			eList2.elementValues[0][0] = readValue(br, eList2.elementTypes[0]);
		}
		else
		{
			bool flag = ((Game == GAMES.PW && (uint)(Version - 191) <= 158u) ? true : false);
			if (IsElementsPacked(Game, Version))
			{
				eList2._idSpace = br.ReadInt32();
				eList2._list_type = br.ReadInt32();
				eList2.item_size = br.ReadInt32();
			}
			else if (flag)
			{
				eList2._list_type = br.ReadInt32();
			}
			uint num = br.ReadUInt32();
			if (num >= 100000 && !CommonStorage.AParams.IgnoreItemCountOnLoading)
			{
				throw new ApplicationException("elements read error: Item count cannot be greater than 100_000!");
			}
			if (flag)
			{
				eList2.item_size = (int)br.ReadUInt32();
			}
			eList2.elementValues = new object[num][];
			int num2 = 0;
			if (0 < (int)num)
			{
				do
				{
					eList2.elementValues[num2] = new object[(nint)eList2.elementTypes.LongLength + 1];
					int num3 = 0;
					if (0 < (nint)eList2.elementTypes.LongLength)
					{
						do
						{
							eList2.elementValues[num2][num3] = readValue(br, eList2.elementTypes[num3]);
							num3++;
						}
						while (num3 < (nint)eList2.elementTypes.LongLength);
					}
					num2++;
				}
				while (num2 < (int)num);
			}
		}
		if (l != ConversationListIndex)
		{
			eList2.UpdateIDs();
		}
		return true;
	}

	public static object readValue(BinaryReader br, string type)
	{
		switch (type)
		{
		case "int":
		{
			int num2 = br.ReadInt32();
			if (num2 >= CachedIntMin && num2 <= CachedIntMax)
			{
				return CachedInts[num2 - CachedIntMin];
			}
			return num2;
		}
		case "float":
		{
			float num = br.ReadSingle();
			if (num == 0f)
			{
				return f0;
			}
			return num;
		}
		case "uint":
		{
			uint value = br.ReadUInt32();
			return value <= CachedIntMax ? CachedUInts[value] : (object)value;
		}
		case "int64":
			return br.ReadInt64();
		case "uint64":
			return br.ReadUInt64();
		case "double":
			return br.ReadDouble();
		default:
		{
			string text = "byte:";
			if (type.Substring(0, 5) == text)
			{
				return ReadFixedBytes(br, global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(5)));
			}
			string text2 = "wstring:";
			if (type.Substring(0, 8) == text2)
			{
				return ReadFixedBytes(br, global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(8)));
			}
			string text3 = "string:";
			if (type.Substring(0, 7) == text3)
			{
				return ReadFixedBytes(br, global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(7)));
			}
			return null;
		}
		}
	}

	public static int GetConversationListLength(BinaryReader br)
	{
		long position = br.BaseStream.Position;
		int num = br.ReadInt32();
		if (0 < num)
		{
			int num2 = num;
			do
			{
				br.ReadBytes(132);
				int num3 = br.ReadInt32();
				if (0 < num3)
				{
					int num4 = num3;
					do
					{
						br.ReadBytes(8);
						int num5 = br.ReadInt32();
						br.ReadBytes(num5 << 1);
						int num6 = br.ReadInt32();
						br.ReadBytes(num6 * 136);
						num4--;
					}
					while (num4 != 0);
				}
				num2--;
			}
			while (num2 != 0);
		}
		int result = (int)(br.BaseStream.Position - position);
		br.BaseStream.Position = position;
		return result;
	}

	public static int GetListItemSize(eList list, [MarshalAs(UnmanagedType.U1)] bool skipStrings)
	{
		int num = 0;
		int num2 = 0;
		string[] array = list.elementTypes;
		if (array.Length != 0)
		{
			do
			{
				string text = array[num2];
				if (!skipStrings || (text[0] != 's' && text[0] != 'w'))
				{
					num = GetFieldSize(text) + num;
				}
				num2++;
				array = list.elementTypes;
			}
			while (num2 < array.Length);
		}
		return num;
	}

	public static int GetListItemSize(eList list)
	{
		return GetListItemSize(list, skipStrings: false);
	}

	public int GetListItemSize([MarshalAs(UnmanagedType.U1)] bool skipStrings)
	{
		return GetListItemSize(this, skipStrings);
	}

	public int GetListItemSize()
	{
		return GetListItemSize(this, skipStrings: false);
	}

	public static int GetListFieldOffset(eList List, int f)
	{
		int num = 0;
		int num2 = 0;
		if (0 < f)
		{
			do
			{
				num = GetFieldSize(List.elementTypes[num2]) + num;
				num2++;
			}
			while (num2 < f);
		}
		return num;
	}

	public int GetListFieldOffset(int f)
	{
		return GetListFieldOffset(this, f);
	}

	public static int GetFieldSize(string type)
	{
		if (type == "int" || type == "float" || type == "uint")
		{
			return 4;
		}
		switch (type)
		{
		case "wstring:64":
			return 64;
		case "string:128":
			return 128;
		default:
			if (!(type == "double"))
			{
				if (type == "int16" || type == "uint16")
				{
					return 2;
				}
				return type[0] switch
				{
					'w' => global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(8)), 
					's' => global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(7)), 
					'b' => global::RSGlobal.RSGlobal.String2Int_ext(type.Substring(5)), 
					_ => 0, 
				};
			}
			goto case "int64";
		case "int64":
		case "uint64":
			return 8;
		}
	}

	public void UpdateIDs()
	{
		IdsMakingNow = true;
		object[][] array = elementValues;
		if (array != null)
		{
			int num = array.Length;
			IDs = new List<int>(num);
			int num2 = 0;
			if (0 < num)
			{
				do
				{
					IDs.Add((int)elementValues[num2][0]);
					num2++;
				}
				while (num2 < num);
			}
		}
		IdsMakingNow = false;
	}

	public void UpdateFastIDs()
	{
		if (IDs == null)
		{
			UpdateIDs();
		}
		_IDsFast = new Dictionary<int, int>(IDs.Count);
		int num = 0;
		if (0 < IDs.Count)
		{
			do
			{
				if (!_IDsFast.ContainsKey(IDs[num]))
				{
					_IDsFast.Add(IDs[num], num);
				}
				num++;
			}
			while (num < IDs.Count);
		}
		GC.KeepAlive(this);
	}

	public void UpdateIDsHashSet()
	{
		_IDsHashSet = new HashSet<int>();
		int num = 0;
		if (0 < IDs.Count)
		{
			do
			{
				if (!_IDsHashSet.Contains(IDs[num]))
				{
					_IDsHashSet.Add(IDs[num]);
				}
				num++;
			}
			while (num < IDs.Count);
		}
		GC.KeepAlive(this);
	}

	public void UpdateNamesCache()
	{
		if (elementValues != null)
		{
			string[] namesCache = NamesCache;
			if (namesCache != null)
			{
				Array array = namesCache;
				Array.Clear(array, 0, array.Length);
			}
			int num = elementValues.Length;
			NamesCache = new string[num];
			if (NameFieldIndex > 0)
			{
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						string text = RAE.RSGlobal.Bytes2StringW((byte[])elementValues[num2][NameFieldIndex]);
						NamesCache[num2] = text.ToLowerInvariant();
						num2++;
					}
					while (num2 < num);
				}
			}
		}
		GC.KeepAlive(this);
	}

	public int GetValueIFast(int e, int f)
	{
		int result = 0;
		if (e < 0 || e >= elementValues.Length || f < 0 || f >= elementValues[e].Length)
		{
			return result;
		}
		if (elementValues[e][f] != i0)
		{
			switch (FieldDataTypes[f].data_type)
			{
			case FIELD_DATA_TYPE_ENUM.Int:
				result = (int)elementValues[e][f];
				break;
			case FIELD_DATA_TYPE_ENUM.UInt:
				result = (int)(uint)elementValues[e][f];
				break;
			case FIELD_DATA_TYPE_ENUM.String:
			case FIELD_DATA_TYPE_ENUM.WString:
				result = global::RSGlobal.RSGlobal.UIntParseFast(GetValue(e, f).Split(',')[0]);
				break;
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	public int GetValueI(int e, int f)
	{
		return GetValueIFast(e, f);
	}

	public void Close()
	{
		FIELDS_TRANSLATER fieldsTranslation = FieldsTranslation;
		if (fieldsTranslation != null)
		{
			fieldsTranslation.TranslatedFields.Clear();
			((IDisposable)FieldsTranslation.TranslatedFieldsRegEx).Dispose();
		}
		string[] namesCache = NamesCache;
		if (namesCache != null)
		{
			Array array = namesCache;
			Array.Clear(array, 0, array.Length);
		}
		NamesCache = null;
		_IDsFast?.Clear();
		_IDsHashSet?.Clear();
		IDs?.Clear();
		FIELD_TYPES_DB fieldTypesDB = FieldTypesDB;
		if (fieldTypesDB != null)
		{
			fieldTypesDB.Fields.Clear();
			FieldTypesDB = null;
		}
		List<FIELD_SET> fieldSets = FieldSets;
		if (fieldSets != null)
		{
			List<FIELD_SET>.Enumerator enumerator = fieldSets.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					enumerator.Current.Fields.Clear();
				}
				while (enumerator.MoveNext());
			}
			FieldSets.Clear();
			FieldSets = null;
		}
		List<string> hintFields = HintFields;
		if (hintFields != null)
		{
			hintFields.Clear();
			HintFields = null;
		}
		Array sourceItemStruct = SourceItemStruct;
		if (sourceItemStruct != null)
		{
			Array.Clear(sourceItemStruct, 0, sourceItemStruct.Length);
		}
		Array array2 = elementFields;
		if (array2 != null)
		{
			Array.Clear(array2, 0, array2.Length);
		}
		Array array3 = elementTypes;
		if (array3 != null)
		{
			Array.Clear(array3, 0, array3.Length);
		}
		object[][] array4 = elementValues;
		if (array4 != null)
		{
			object[][] array5 = array4;
			int num = 0;
			if (array5.Length != 0)
			{
				do
				{
					ref object[] reference = ref array5[num];
					Array array6 = reference;
					if (array6 != null)
					{
						Array.Clear(array6, 0, array6.Length);
					}
					reference = null;
					num++;
				}
				while (num < array5.Length);
			}
		}
		Array array7 = elementValues;
		if (array7 != null)
		{
			Array.Clear(array7, 0, array7.Length);
		}
		elementValues = null;
		Array array8 = _elementFields;
		if (array8 != null)
		{
			Array.Clear(array8, 0, array8.Length);
		}
		Array array9 = _elementTypes;
		if (array9 != null)
		{
			Array.Clear(array9, 0, array9.Length);
		}
		byte[][] array10 = d_elementBytes;
		if (array10 != null)
		{
			byte[][] array11 = array10;
			int num2 = 0;
			if (array11.Length != 0)
			{
				do
				{
					byte[] array12 = array11[num2];
					if (array12 != null)
					{
						Array.Clear(array12, 0, array12.Length);
					}
					num2++;
				}
				while (num2 < array11.Length);
			}
			Array array13 = d_elementBytes;
			if (array13 != null)
			{
				Array.Clear(array13, 0, array13.Length);
			}
		}
		d_elementOffsets = null;
		fieldtypes = null;
		fieldtypes_extra?.Clear();
		fieldtypes_extra = null;
		FieldsBindedLists?.Clear();
		FieldsBindedLists = null;
		Dictionary<int, List<int>> references = References;
		if (references != null)
		{
			Dictionary<int, List<int>>.ValueCollection.Enumerator enumerator2 = references.Values.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				do
				{
					enumerator2.Current?.Clear();
				}
				while (enumerator2.MoveNext());
			}
			References.Clear();
			References = null;
		}
		FieldDataTypes = null;
	}

	public void CreateFastDataTypes()
	{
		string[] array = elementTypes;
		if (array == null)
		{
			return;
		}
		FieldDataTypes = new FIELD_DATA_TYPE[array.Length];
		int num = 0;
		if (array.Length != 0)
		{
			FIELD_DATA_TYPE fIELD_DATA_TYPE = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE2 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE3 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE4 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE5 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE6 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE7 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE8 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE9 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE10 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE11 = default(FIELD_DATA_TYPE);
			FIELD_DATA_TYPE fIELD_DATA_TYPE12 = default(FIELD_DATA_TYPE);
			do
			{
				ref string reference = ref elementTypes[num];
				ref FIELD_DATA_TYPE reference2 = ref FieldDataTypes[num];
				if (reference == "int")
				{
					fIELD_DATA_TYPE.data_type = FIELD_DATA_TYPE_ENUM.Int;
					fIELD_DATA_TYPE.size = 4;
					reference2 = fIELD_DATA_TYPE;
				}
				else if (reference == "uint")
				{
					fIELD_DATA_TYPE2.data_type = FIELD_DATA_TYPE_ENUM.UInt;
					fIELD_DATA_TYPE2.size = 4;
					reference2 = fIELD_DATA_TYPE2;
				}
				else if (reference == "int64")
				{
					fIELD_DATA_TYPE3.data_type = FIELD_DATA_TYPE_ENUM.Int64;
					fIELD_DATA_TYPE3.size = 8;
					reference2 = fIELD_DATA_TYPE3;
				}
				else if (reference == "uint64")
				{
					fIELD_DATA_TYPE4.data_type = FIELD_DATA_TYPE_ENUM.UInt64;
					fIELD_DATA_TYPE4.size = 8;
					reference2 = fIELD_DATA_TYPE4;
				}
				else if (reference == "float")
				{
					fIELD_DATA_TYPE5.data_type = FIELD_DATA_TYPE_ENUM.Float;
					fIELD_DATA_TYPE5.size = 4;
					reference2 = fIELD_DATA_TYPE5;
				}
				else if (reference == "double")
				{
					fIELD_DATA_TYPE6.data_type = FIELD_DATA_TYPE_ENUM.Double;
					fIELD_DATA_TYPE6.size = 8;
					reference2 = fIELD_DATA_TYPE6;
				}
				else if (reference[0] == 's')
				{
					fIELD_DATA_TYPE7.data_type = FIELD_DATA_TYPE_ENUM.String;
					fIELD_DATA_TYPE7.size = global::RSGlobal.RSGlobal.String2Int_ext(reference.Substring(7));
					reference2 = fIELD_DATA_TYPE7;
				}
				else if (reference[0] == 'w')
				{
					fIELD_DATA_TYPE8.data_type = FIELD_DATA_TYPE_ENUM.WString;
					fIELD_DATA_TYPE8.size = global::RSGlobal.RSGlobal.String2Int_ext(reference.Substring(8));
					reference2 = fIELD_DATA_TYPE8;
				}
				else if (reference[0] == 'b')
				{
					fIELD_DATA_TYPE9.data_type = FIELD_DATA_TYPE_ENUM.Bool;
					fIELD_DATA_TYPE9.size = global::RSGlobal.RSGlobal.String2Int_ext(reference.Substring(5));
					reference2 = fIELD_DATA_TYPE9;
				}
				else if (reference == "int16")
				{
					fIELD_DATA_TYPE10.data_type = FIELD_DATA_TYPE_ENUM.Int16;
					fIELD_DATA_TYPE10.size = 2;
					reference2 = fIELD_DATA_TYPE10;
				}
				else if (reference == "uint16")
				{
					fIELD_DATA_TYPE11.data_type = FIELD_DATA_TYPE_ENUM.UInt16;
					fIELD_DATA_TYPE11.size = 2;
					reference2 = fIELD_DATA_TYPE11;
				}
				else
				{
					fIELD_DATA_TYPE12.data_type = FIELD_DATA_TYPE_ENUM.Unknown;
					fIELD_DATA_TYPE12.size = 4;
					reference2 = fIELD_DATA_TYPE12;
				}
				num++;
			}
			while (num < elementTypes.Length);
		}
		GC.KeepAlive(this);
	}

	public int getid(int e)
	{
		if (e < 0)
		{
			return -1;
		}
		if (!IdsMakingNow && e < IDs.Count)
		{
			int result = IDs[e];
			GC.KeepAlive(this);
			return result;
		}
		object[][] array = elementValues;
		if (e < array.Length)
		{
			return (int)array[e][0];
		}
		return -1;
	}

	public int GetFieldMaxTextLength(int f)
	{
		FIELD_DATA_TYPE[] fieldDataTypes = FieldDataTypes;
		int num = fieldDataTypes[f].size;
		switch (fieldDataTypes[f].data_type)
		{
		case FIELD_DATA_TYPE_ENUM.Bool:
			return num * 3;
		case FIELD_DATA_TYPE_ENUM.WString:
			num /= 2;
			break;
		}
		return num - 1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsCountField(int f)
	{
		ref string reference = ref elementFields[f];
		int num = ((reference.EndsWith("_num") || reference.Contains("count") || reference.Contains("amount")) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public List<int> GetFields(string pattern, [MarshalAs(UnmanagedType.U1)] bool IsRegex)
	{
		List<int> list = new List<int>();
		if (IsRegex)
		{
			pattern = pattern.Replace("$", "\\d+");
			string text = "$";
			pattern = "^" + pattern + text;
			int num = 0;
			if (elementTypes.Length != 0)
			{
				do
				{
					if (Regex.IsMatch(elementFields[num], pattern))
					{
						list.Add(num);
					}
					num++;
				}
				while (num < elementTypes.Length);
			}
		}
		else
		{
			int num2 = get_fields(pattern);
			if (num2 > -1)
			{
				list.Add(num2);
			}
		}
		GC.KeepAlive(this);
		return list;
	}

	public FIELDTYPE GetFieldType(int f)
	{
		if (f >= 0)
		{
			FIELDTYPE[] array = fieldtypes;
			if (array != null)
			{
				return array[f];
			}
		}
		return FIELDTYPE.Auto;
	}
}
