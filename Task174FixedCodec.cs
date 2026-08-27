using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using tasks;

internal static class Task174FixedCodec
{
	private sealed class Slot { public string Name; public int Offset; public int Size; }
	private static readonly List<Slot> Slots = LoadLayout();
	private static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>
	{
		["x_IDSpace"] = "m_usIDSpace",
		["x_TMBindCarrierId"] = "m_ulBindOnCarrierId"
	};

	public static void Read(byte[] data, ATaskTempl task)
	{
		foreach (Slot slot in Slots)
		{
			if (slot.Name == "m_szName" || slot.Name == "x_CombinedSwitches") continue;
			MemberInfo member = Find(task, slot.Name);
			if (member != null) Set(member, task, ReadValue(GetType(member), data, slot.Offset, slot.Size));
		}
		byte[] switches = new byte[20];
		Buffer.BlockCopy(data, 1601, switches, 0, 20);
		task.ApplyNativeCombinedSwitches(189, switches);
	}

	public static void Write(byte[] data, ATaskTempl task)
	{
		foreach (Slot slot in Slots)
		{
			if (slot.Name == "m_szName" || slot.Name == "x_CombinedSwitches") continue;
			MemberInfo member = Find(task, slot.Name);
			if (member != null) WriteValue(Get(member, task), GetType(member), data, slot.Offset, slot.Size);
		}
		EncodeName(data, 6, task.Name, task.m_ID);
		byte[] switches = task.BuildNativeCombinedSwitches(189);
		if (switches.Length >= 20) Buffer.BlockCopy(switches, 0, data, 1601, 20);
	}

	private static MemberInfo Find(object target, string nativeName)
	{
		string name;
		if (!Aliases.TryGetValue(nativeName, out name)) name = nativeName;
		Type type = target.GetType();
		return (MemberInfo)type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public) ?? type.GetField(name, BindingFlags.Instance | BindingFlags.Public);
	}

	private static Type GetType(MemberInfo member) => member is PropertyInfo p ? p.PropertyType : ((FieldInfo)member).FieldType;
	private static object Get(MemberInfo member, object target) => member is PropertyInfo p ? p.GetValue(target) : ((FieldInfo)member).GetValue(target);
	private static void Set(MemberInfo member, object target, object value)
	{
		if (value == null) return;
		if (member is PropertyInfo p && p.CanWrite) p.SetValue(target, value);
		else if (member is FieldInfo f) f.SetValue(target, value);
	}

	private static object ReadValue(Type type, byte[] data, int offset, int size)
	{
		if (type == typeof(bool)) return data[offset] != 0;
		if (type == typeof(byte)) return data[offset];
		if (type == typeof(sbyte)) return unchecked((sbyte)data[offset]);
		if (type == typeof(short)) return BitConverter.ToInt16(data, offset);
		if (type == typeof(ushort)) return BitConverter.ToUInt16(data, offset);
		if (type == typeof(int)) return BitConverter.ToInt32(data, offset);
		if (type == typeof(uint)) return BitConverter.ToUInt32(data, offset);
		if (type == typeof(float)) return BitConverter.ToSingle(data, offset);
		if (type.IsArray)
		{
			Type element = type.GetElementType(); int width = PrimitiveSize(element);
			if (width == 0) return null;
			Array array = Array.CreateInstance(element, size / width);
			for (int i = 0; i < array.Length; i++) array.SetValue(ReadValue(element, data, offset + i * width, width), i);
			return array;
		}
		if (type == typeof(task_tm))
			return new task_tm { year=BitConverter.ToInt32(data,offset), month=BitConverter.ToInt32(data,offset+4), day=BitConverter.ToInt32(data,offset+8), hour=BitConverter.ToInt32(data,offset+12), min=BitConverter.ToInt32(data,offset+16), wday=BitConverter.ToInt32(data,offset+20) };
		if (type == typeof(ZONE_VERT))
			return new ZONE_VERT { v = new[] { BitConverter.ToSingle(data,offset), BitConverter.ToSingle(data,offset+4), BitConverter.ToSingle(data,offset+8) } };
		if (type == typeof(COMPARE_KEY_VALUE))
			return new COMPARE_KEY_VALUE { nLeftType=BitConverter.ToInt32(data,offset), lLeftNum=BitConverter.ToInt32(data,offset+4), nCompOper=BitConverter.ToInt32(data,offset+8), nRightType=BitConverter.ToInt32(data,offset+12), lRightNum=BitConverter.ToInt32(data,offset+16) };
		return null;
	}

	private static void WriteValue(object value, Type type, byte[] data, int offset, int size)
	{
		if (value == null) return;
		if (type.IsArray)
		{
			Array array=(Array)value; int width=PrimitiveSize(type.GetElementType()); if(width==0) return;
			for(int i=0;i<array.Length && (i+1)*width<=size;i++) WriteValue(array.GetValue(i),type.GetElementType(),data,offset+i*width,width);
			return;
		}
		byte[] bytes=null;
		if(type==typeof(bool)||type==typeof(byte)||type==typeof(sbyte)) data[offset]=Convert.ToByte(value,CultureInfo.InvariantCulture);
		else if(type==typeof(short)) bytes=BitConverter.GetBytes((short)value);
		else if(type==typeof(ushort)) bytes=BitConverter.GetBytes((ushort)value);
		else if(type==typeof(int)) bytes=BitConverter.GetBytes((int)value);
		else if(type==typeof(uint)) bytes=BitConverter.GetBytes((uint)value);
		else if(type==typeof(float)) bytes=BitConverter.GetBytes((float)value);
		else if(type==typeof(task_tm)){var v=(task_tm)value; bytes=Join(v.year,v.month,v.day,v.hour,v.min,v.wday);}
		else if(type==typeof(ZONE_VERT)){var v=(ZONE_VERT)value; bytes=Join(v.v);}
		else if(type==typeof(COMPARE_KEY_VALUE)){var v=(COMPARE_KEY_VALUE)value; bytes=Join(v.nLeftType,v.lLeftNum,v.nCompOper,v.nRightType,v.lRightNum);}
		if(bytes!=null) Buffer.BlockCopy(bytes,0,data,offset,Math.Min(size,bytes.Length));
	}

	private static int PrimitiveSize(Type t) => t==typeof(byte)||t==typeof(sbyte)||t==typeof(bool)?1:t==typeof(short)||t==typeof(ushort)?2:t==typeof(int)||t==typeof(uint)||t==typeof(float)?4:0;
	private static byte[] Join(params int[] values){byte[] b=new byte[values.Length*4];for(int i=0;i<values.Length;i++)Buffer.BlockCopy(BitConverter.GetBytes(values[i]),0,b,i*4,4);return b;}
	private static byte[] Join(params float[] values){byte[] b=new byte[values.Length*4];for(int i=0;i<values.Length;i++)Buffer.BlockCopy(BitConverter.GetBytes(values[i]),0,b,i*4,4);return b;}
	private static void EncodeName(byte[] data,int offset,string name,int id){name=name??"";for(int i=0;i<30;i++){ushort c=(ushort)((i<name.Length?name[i]:0)^(ushort)id);Buffer.BlockCopy(BitConverter.GetBytes(c),0,data,offset+i*2,2);}}

	private static List<Slot> LoadLayout()
	{
		var result=new List<Slot>();
		using(Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Task174FixedLayout.txt"))
		using(var reader=new StreamReader(stream))
		{
			string line; while((line=reader.ReadLine())!=null){if(line.StartsWith("__"))continue;string[] a=line.Split('=',',');if(a.Length==3)result.Add(new Slot{Name=a[0],Offset=int.Parse(a[1]),Size=int.Parse(a[2])});}
		}
		return result;
	}
}
