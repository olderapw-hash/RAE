using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public class SMD
{
	private static Encoding enc = Encoding.GetEncoding("GBK");

	public byte[] Signature;

	public int Version;

	public int unknown;

	public byte[] zeros;

	public byte[] BonFile;

	public byte[] SkiFile;

	public byte[] PhyFile;

	public byte[] TckPath;

	private AnimatedJointAct[] AnimatedJointActs;

	public SMD(string fn)
	{
		FileStream fileStream = File.OpenRead(fn);
		Load(fileStream, bLoadAll: true);
		fileStream.Close();
	}

	public SMD()
	{
	}

	public static string GetSkiName(byte[] smd_bytes)
	{
		SMD sMD = new SMD();
		MemoryStream memoryStream = new MemoryStream(smd_bytes);
		sMD.Load(memoryStream, bLoadAll: false);
		memoryStream.Close();
		byte[] skiFile = sMD.SkiFile;
		return enc.GetString(skiFile).Trim().ToLowerInvariant();
	}

	public static string GetSkiName(string fn)
	{
		SMD sMD = new SMD();
		FileStream fileStream = File.OpenRead(fn);
		sMD.Load(fileStream, bLoadAll: false);
		fileStream.Close();
		byte[] skiFile = sMD.SkiFile;
		return enc.GetString(skiFile).Trim().ToLowerInvariant();
	}

	public void Load(Stream stream, [MarshalAs(UnmanagedType.U1)] bool bLoadAll)
	{
		BinaryReader binaryReader = new BinaryReader(stream);
		Signature = binaryReader.ReadBytes(8);
		Version = binaryReader.ReadInt32();
		unknown = binaryReader.ReadInt32();
		int num = binaryReader.ReadInt32();
		zeros = binaryReader.ReadBytes(68);
		int count = binaryReader.ReadInt32();
		BonFile = binaryReader.ReadBytes(count);
		int count2 = binaryReader.ReadInt32();
		SkiFile = binaryReader.ReadBytes(count2);
		if (bLoadAll)
		{
			if (unknown > 0)
			{
				int count3 = binaryReader.ReadInt32();
				PhyFile = binaryReader.ReadBytes(count3);
			}
			if (Version > 6)
			{
				int count4 = binaryReader.ReadInt32();
				TckPath = binaryReader.ReadBytes(count4);
			}
			AnimatedJointAct[] array = (AnimatedJointActs = new AnimatedJointAct[num]);
			int num2 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					if (Version == 5)
					{
						AnimatedJointActs[num2] = new AnimatedJointAct5();
						int count5 = binaryReader.ReadInt32();
						ref byte[] actName = ref ((AnimatedJointAct5)AnimatedJointActs[num2]).ActName;
						actName = binaryReader.ReadBytes(count5);
						ref int seperator = ref ((AnimatedJointAct5)AnimatedJointActs[num2]).seperator;
						seperator = binaryReader.ReadInt32();
						int num3 = binaryReader.ReadInt32();
						ref int reference = ref ((AnimatedJointAct5)AnimatedJointActs[num2]).unknown;
						reference = binaryReader.ReadInt32();
						((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks = new AnimatedJointAct5SubBlock[num3];
						int num4 = 0;
						if (0 < (nint)((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks.LongLength)
						{
							do
							{
								((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks[num4] = new AnimatedJointAct5SubBlock();
								((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks[num4].JointID = binaryReader.ReadInt32();
								((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks[num4].StartSample = binaryReader.ReadSingle();
								((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks[num4].EndSample = binaryReader.ReadSingle();
								((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks[num4].unknown1 = binaryReader.ReadInt32();
								((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks[num4].unknown2 = binaryReader.ReadSingle();
								num4++;
							}
							while (num4 < (nint)((AnimatedJointAct5)AnimatedJointActs[num2]).AnimatedJointActSubBlocks.LongLength);
						}
					}
					if (Version == 6)
					{
						AnimatedJointActs[num2] = new AnimatedJointAct6();
						int count6 = binaryReader.ReadInt32();
						ref byte[] actName2 = ref ((AnimatedJointAct6)AnimatedJointActs[num2]).ActName;
						actName2 = binaryReader.ReadBytes(count6);
						ref float startSample = ref ((AnimatedJointAct6)AnimatedJointActs[num2]).StartSample;
						startSample = binaryReader.ReadSingle();
						ref float endSample = ref ((AnimatedJointAct6)AnimatedJointActs[num2]).EndSample;
						endSample = binaryReader.ReadSingle();
					}
					if (Version >= 8)
					{
						AnimatedJointActs[num2] = new AnimatedJointAct8();
						int count7 = binaryReader.ReadInt32();
						ref byte[] actName3 = ref ((AnimatedJointAct8)AnimatedJointActs[num2]).ActName;
						actName3 = binaryReader.ReadBytes(count7);
						ref float startSample2 = ref ((AnimatedJointAct8)AnimatedJointActs[num2]).StartSample;
						startSample2 = binaryReader.ReadSingle();
						ref float endSample2 = ref ((AnimatedJointAct8)AnimatedJointActs[num2]).EndSample;
						endSample2 = binaryReader.ReadSingle();
						if (Version >= 9)
						{
							ref int iFrameRate = ref ((AnimatedJointAct8)AnimatedJointActs[num2]).iFrameRate;
							iFrameRate = binaryReader.ReadInt32();
						}
						int count8 = binaryReader.ReadInt32();
						ref byte[] stckFile = ref ((AnimatedJointAct8)AnimatedJointActs[num2]).StckFile;
						stckFile = binaryReader.ReadBytes(count8);
					}
					num2++;
				}
				while (num2 < (nint)AnimatedJointActs.LongLength);
			}
		}
		binaryReader.Close();
	}

	public void Load(byte[] bytes, [MarshalAs(UnmanagedType.U1)] bool bLoadAll)
	{
		MemoryStream memoryStream = new MemoryStream(bytes);
		Load(memoryStream, bLoadAll);
		memoryStream.Close();
	}

	public void Load(string File, [MarshalAs(UnmanagedType.U1)] bool bLoadAll)
	{
		FileStream fileStream = System.IO.File.OpenRead(File);
		Load(fileStream, bLoadAll);
		fileStream.Close();
	}

	public void Save(string File)
	{
		FileStream fileStream = new FileStream(File, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		binaryWriter.Write(Signature);
		binaryWriter.Write(Version);
		binaryWriter.Write(unknown);
		binaryWriter.Write(AnimatedJointActs.Length);
		binaryWriter.Write(zeros);
		binaryWriter.Write(BonFile.Length);
		binaryWriter.Write(BonFile);
		binaryWriter.Write(SkiFile.Length);
		binaryWriter.Write(SkiFile);
		if (unknown > 0)
		{
			binaryWriter.Write(PhyFile.Length);
			binaryWriter.Write(PhyFile);
		}
		if (Version > 6)
		{
			binaryWriter.Write(TckPath.Length);
			binaryWriter.Write(TckPath);
		}
		int num = 0;
		AnimatedJointAct[] animatedJointActs = AnimatedJointActs;
		if (0 < (nint)animatedJointActs.LongLength)
		{
			do
			{
				if (Version == 5)
				{
					binaryWriter.Write(((AnimatedJointAct5)animatedJointActs[num]).ActName.Length);
					binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).ActName);
					binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).seperator);
					binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).AnimatedJointActSubBlocks.Length);
					binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).unknown);
					int num2 = 0;
					AnimatedJointAct animatedJointAct = AnimatedJointActs[num];
					if (0 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength)
					{
						do
						{
							binaryWriter.Write(((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks[num2].JointID);
							binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).AnimatedJointActSubBlocks[num2].StartSample);
							binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).AnimatedJointActSubBlocks[num2].EndSample);
							binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).AnimatedJointActSubBlocks[num2].unknown1);
							binaryWriter.Write(((AnimatedJointAct5)AnimatedJointActs[num]).AnimatedJointActSubBlocks[num2].unknown2);
							num2++;
							animatedJointAct = AnimatedJointActs[num];
						}
						while (num2 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength);
					}
				}
				if (Version == 6)
				{
					binaryWriter.Write(((AnimatedJointAct6)AnimatedJointActs[num]).ActName.Length);
					binaryWriter.Write(((AnimatedJointAct6)AnimatedJointActs[num]).ActName);
					binaryWriter.Write(((AnimatedJointAct6)AnimatedJointActs[num]).StartSample);
					binaryWriter.Write(((AnimatedJointAct6)AnimatedJointActs[num]).EndSample);
				}
				if (Version >= 8)
				{
					binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).ActName.Length);
					binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).ActName);
					binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).StartSample);
					binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).EndSample);
					if (Version >= 9)
					{
						binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).iFrameRate);
					}
					binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).StckFile.Length);
					binaryWriter.Write(((AnimatedJointAct8)AnimatedJointActs[num]).StckFile);
				}
				num++;
				animatedJointActs = AnimatedJointActs;
			}
			while (num < (nint)animatedJointActs.LongLength);
		}
		binaryWriter.Close();
		fileStream.Close();
	}

	public int GetAnimatedJointActCount()
	{
		return AnimatedJointActs.Length;
	}

	public string GetActName(int ActIndex)
	{
		byte[] actName = AnimatedJointActs[ActIndex].ActName;
		string result = enc.GetString(actName);
		GC.KeepAlive(this);
		return result;
	}

	public string GetStckFile(int ActIndex)
	{
		if (Version >= 8)
		{
			byte[] stckFile = ((AnimatedJointAct8)AnimatedJointActs[ActIndex]).StckFile;
			string text = "\\";
			byte[] tckPath = TckPath;
			string result = string.Concat(enc.GetString(tckPath) + text, enc.GetString(stckFile));
			GC.KeepAlive(this);
			return result;
		}
		return "";
	}

	public float GetStartSample(int ActIndex)
	{
		int version = Version;
		if (version == 5)
		{
			float num = float.MaxValue;
			int num2 = 0;
			AnimatedJointAct animatedJointAct = AnimatedJointActs[ActIndex];
			if (0 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength)
			{
				do
				{
					if ((double)num > (double)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks[num2].StartSample)
					{
						num = ((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks[num2].StartSample;
					}
					num2++;
				}
				while (num2 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength);
			}
			return num;
		}
		if (version == 6)
		{
			return ((AnimatedJointAct6)AnimatedJointActs[ActIndex]).StartSample;
		}
		if (version >= 8)
		{
			return ((AnimatedJointAct8)AnimatedJointActs[ActIndex]).StartSample;
		}
		return -1f;
	}

	public float GetEndSample(int ActIndex)
	{
		int version = Version;
		if (version == 5)
		{
			float num = float.MinValue;
			int num2 = 0;
			AnimatedJointAct animatedJointAct = AnimatedJointActs[ActIndex];
			if (0 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength)
			{
				do
				{
					if ((double)num < (double)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks[num2].EndSample)
					{
						num = ((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks[num2].EndSample;
					}
					num2++;
				}
				while (num2 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength);
			}
			return num;
		}
		if (version == 6)
		{
			return ((AnimatedJointAct6)AnimatedJointActs[ActIndex]).EndSample;
		}
		if (version >= 8)
		{
			return ((AnimatedJointAct8)AnimatedJointActs[ActIndex]).EndSample;
		}
		return -1f;
	}

	public void SetSample(int ActIndex, float StartSample, float EndSample)
	{
		if (Version == 5)
		{
			int num = ActIndex;
			if (ActIndex < (nint)AnimatedJointActs.LongLength)
			{
				do
				{
					float num4;
					float endSample;
					if (num != ActIndex)
					{
						double num2 = GetEndSample(num);
						float num3 = (float)(num2 - (double)GetStartSample(num));
						num4 = GetEndSample(num - 1) + 1f;
						endSample = (float)((double)num3 + (double)num4);
					}
					else
					{
						num4 = GetStartSample(num);
						endSample = (float)((double)EndSample - (double)StartSample + (double)num4);
					}
					int num5 = 0;
					AnimatedJointAct animatedJointAct = AnimatedJointActs[num];
					if (0 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength)
					{
						do
						{
							((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks[num5].StartSample = num4;
							((AnimatedJointAct5)AnimatedJointActs[num]).AnimatedJointActSubBlocks[num5].EndSample = endSample;
							num5++;
							animatedJointAct = AnimatedJointActs[num];
						}
						while (num5 < (nint)((AnimatedJointAct5)animatedJointAct).AnimatedJointActSubBlocks.LongLength);
					}
					num++;
				}
				while (num < (nint)AnimatedJointActs.LongLength);
			}
		}
		if (Version == 6)
		{
			int num6 = ActIndex;
			if (ActIndex < (nint)AnimatedJointActs.LongLength)
			{
				do
				{
					if (num6 != ActIndex)
					{
						double num7 = GetEndSample(num6);
						float num8 = (float)(num7 - (double)GetStartSample(num6));
						float startSample = GetEndSample(num6 - 1) + 1f;
						((AnimatedJointAct6)AnimatedJointActs[num6]).StartSample = startSample;
						float endSample2 = (float)((double)GetStartSample(num6) + (double)num8);
						((AnimatedJointAct6)AnimatedJointActs[num6]).EndSample = endSample2;
					}
					else
					{
						float endSample3 = (float)((double)GetStartSample(num6) + ((double)EndSample - (double)StartSample));
						((AnimatedJointAct6)AnimatedJointActs[num6]).EndSample = endSample3;
					}
					num6++;
				}
				while (num6 < (nint)AnimatedJointActs.LongLength);
			}
		}
		if (Version >= 8)
		{
			((AnimatedJointAct8)AnimatedJointActs[ActIndex]).StartSample = StartSample;
			((AnimatedJointAct8)AnimatedJointActs[ActIndex]).EndSample = EndSample;
		}
	}
}
