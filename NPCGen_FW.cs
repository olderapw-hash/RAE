using System;
using System.Drawing;
using System.IO;
using RAE;
using RSGlobal;

public class NPCGen_FW
{
	public string fn;

	public bool FileLoaded;

	public int version;

	public int iNumAIGen;

	public int iNumResArea;

	public int iNumDynObj;

	public int iNumNPCCtrl;

	public int iNumFlyArea;

	public int iNumMineralCube;

	public int iNumMineralSphere;

	public int export_time;

	public short export_vss_name;

	public short export_computer_name;

	public byte[] unknown1;

	public ExportInfo exportInfo;

	public NpcsArea[] AIGens;

	public ResArea[] ResAreas;

	public DynObj[] DynObjs;

	public NPCCtrl[] Triggers;

	public FlyArea[] FlyAreas;

	public uint m_nCopy = 0u;

	public uint m_nFlyCopy = 0u;

	public byte[] BytesAfterEndOfFile;

	public NPCGen_FW(string fn)
	{
		FileLoaded = false;
		Load(fn);
	}

	public NPCGen_FW()
	{
		FileLoaded = false;
	}

	public void Save()
	{
		File.Copy(fn, fn + ".bak", overwrite: true);
		FileStream fileStream = new FileStream(fn, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		binaryWriter.Write(CommonStorage.ValidateValue(version));
		binaryWriter.Write(CommonStorage.ValidateValue(AIGens.Length));
		binaryWriter.Write(ResAreas.Length);
		if (version >= 6)
		{
			binaryWriter.Write(DynObjs.Length);
		}
		if (version >= 7)
		{
			binaryWriter.Write(Triggers.Length);
		}
		if (version >= 16)
		{
			binaryWriter.Write(FlyAreas.Length);
		}
		if (version == 16)
		{
			binaryWriter.Write(iNumMineralCube);
			binaryWriter.Write(iNumMineralSphere);
		}
		int num = version;
		if (num == 22)
		{
			global::RSGlobal.RSGlobal.WriteStruct(binaryWriter, exportInfo);
		}
		else if (num >= 23)
		{
			global::RSGlobal.RSGlobal.WriteStruct(binaryWriter, exportInfo);
			global::RSGlobal.RSGlobal.WriteStruct(binaryWriter, exportInfo);
		}
		if (version >= 20)
		{
			binaryWriter.Write(m_nCopy);
			binaryWriter.Write(m_nFlyCopy);
		}
		WriteNpcsAndMonsters(binaryWriter);
		WriteResourses(binaryWriter);
		WriteDynobjects(binaryWriter);
		WriteControllers(binaryWriter);
		WriteFlyAreas(binaryWriter);
		byte[] bytesAfterEndOfFile = BytesAfterEndOfFile;
		if (bytesAfterEndOfFile != null)
		{
			binaryWriter.Write(bytesAfterEndOfFile);
		}
		binaryWriter.Close();
		fileStream.Close();
		GC.KeepAlive(this);
	}

	public void WriteFlyAreas(BinaryWriter bw)
	{
		FlyArea[] flyAreas = FlyAreas;
		int num = 0;
		if (0 < (nint)flyAreas.LongLength)
		{
			do
			{
				flyAreas[num].Write(bw);
				num++;
			}
			while (num < (nint)flyAreas.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void WriteControllers(BinaryWriter bw)
	{
		int num = 0;
		NPCCtrl[] triggers = Triggers;
		if (0 < (nint)triggers.LongLength)
		{
			do
			{
				triggers[num].Write(bw, version);
				num++;
				triggers = Triggers;
			}
			while (num < (nint)triggers.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void WriteDynobjects(BinaryWriter bw)
	{
		int num = 0;
		DynObj[] dynObjs = DynObjs;
		if (0 < (nint)dynObjs.LongLength)
		{
			do
			{
				dynObjs[num].Write(bw, version);
				num++;
				dynObjs = DynObjs;
			}
			while (num < (nint)dynObjs.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void WriteResourses(BinaryWriter bw)
	{
		int num = 0;
		ResArea[] resAreas = ResAreas;
		if (0 < (nint)resAreas.LongLength)
		{
			do
			{
				resAreas[num].Write(bw, version);
				num++;
				resAreas = ResAreas;
			}
			while (num < (nint)resAreas.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void WriteNpcsAndMonsters(BinaryWriter bw)
	{
		int num = 0;
		NpcsArea[] aIGens = AIGens;
		if (0 < (nint)aIGens.LongLength)
		{
			do
			{
				bw.Write(aIGens[num].iType);
				bw.Write(CommonStorage.ValidateValue(AIGens[num].Gens.Length));
				global::RSGlobal.RSGlobal.WriteFloat3(bw, AIGens[num].vPos);
				global::RSGlobal.RSGlobal.WriteFloat3(bw, AIGens[num].vDir);
				global::RSGlobal.RSGlobal.WriteFloat3(bw, AIGens[num].vExts);
				bw.Write(AIGens[num].iNPCType);
				bw.Write(AIGens[num].iGroupType);
				bw.Write(AIGens[num].bInitGen);
				bw.Write(AIGens[num].bAutoRevive);
				bw.Write(AIGens[num].bValidOnce);
				bw.Write(AIGens[num].dwGenID);
				if (version >= 7)
				{
					bw.Write(AIGens[num].idCtrl);
					bw.Write(AIGens[num].iLifeTime);
					bw.Write(AIGens[num].iMaxNum);
				}
				if (version >= 12)
				{
					bw.Write(AIGens[num].dwExportID);
					bw.Write(AIGens[num].iAttachNum);
				}
				if (version >= 13)
				{
					bw.Write(AIGens[num].idBufRegion);
				}
				WriteGens(bw, AIGens[num].Gens);
				int num2 = 0;
				NpcsArea npcsArea = AIGens[num];
				if (0 < npcsArea.iAttachNum)
				{
					do
					{
						bw.Write(npcsArea.Attach[num2]);
						num2++;
						npcsArea = AIGens[num];
					}
					while (num2 < npcsArea.iAttachNum);
				}
				num++;
				aIGens = AIGens;
			}
			while (num < (nint)aIGens.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void WriteGens(BinaryWriter bw, NpcGenEntry[] Gens)
	{
		int num = 0;
		if (0 < (nint)Gens.LongLength)
		{
			do
			{
				bw.Write(Gens[num].dwID);
				bw.Write(Gens[num].dwNum);
				bw.Write(Gens[num].dwRefresh);
				bw.Write(Gens[num].dwDiedTimes);
				bw.Write(Gens[num].dwAggressive);
				bw.Write(Gens[num].fOffsetWater);
				bw.Write(Gens[num].fOffsetTrn);
				bw.Write(Gens[num].dwFaction);
				bw.Write(Gens[num].dwFacHelper);
				bw.Write(Gens[num].dwFacAccept);
				bw.Write(Gens[num].bNeedHelp);
				bw.Write(Gens[num].bDefFaction);
				bw.Write(Gens[num].bDefFacHelper);
				bw.Write(Gens[num].bDefFacAccept);
				bw.Write(Gens[num].iPathID);
				bw.Write(Gens[num].iLoopType);
				bw.Write(Gens[num].iSpeedFlag);
				bw.Write(Gens[num].iDeadTime);
				num++;
			}
			while (num < (nint)Gens.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void Load(string fn)
	{
		if (!File.Exists(fn))
		{
			GC.KeepAlive(this);
			return;
		}
		this.fn = fn;
		FileStream fileStream = File.OpenRead(fn);
		BinaryReader binaryReader = new BinaryReader(fileStream);
		version = binaryReader.ReadInt32();
		iNumAIGen = binaryReader.ReadInt32();
		iNumResArea = binaryReader.ReadInt32();
		if (version >= 6)
		{
			iNumDynObj = binaryReader.ReadInt32();
		}
		if (version >= 7)
		{
			iNumNPCCtrl = binaryReader.ReadInt32();
		}
		if (version >= 16)
		{
			iNumFlyArea = binaryReader.ReadInt32();
		}
		if (version == 16)
		{
			iNumMineralCube = binaryReader.ReadInt32();
			iNumMineralSphere = binaryReader.ReadInt32();
		}
		int num = version;
		if (num == 22)
		{
			exportInfo = RAE.RSGlobal.ReadStructExport(binaryReader);
		}
		else if (num >= 23)
		{
			exportInfo = RAE.RSGlobal.ReadStructExport(binaryReader);
			exportInfo = RAE.RSGlobal.ReadStructExport(binaryReader);
		}
		if (version >= 20)
		{
			m_nCopy = binaryReader.ReadUInt32();
			m_nFlyCopy = binaryReader.ReadUInt32();
		}
		int num2 = iNumAIGen;
		AIGens = new NpcsArea[num2];
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				AIGens[num3] = ReadAIGen(binaryReader);
				num3++;
			}
			while (num3 < iNumAIGen);
		}
		int num4 = iNumResArea;
		ResAreas = new ResArea[num4];
		int num5 = 0;
		if (0 < num4)
		{
			do
			{
				ResAreas[num5] = ReadResArea(binaryReader);
				num5++;
			}
			while (num5 < iNumResArea);
		}
		int num6 = iNumDynObj;
		DynObjs = new DynObj[num6];
		int num7 = 0;
		if (0 < num6)
		{
			do
			{
				DynObjs[num7] = ReadDynObj(binaryReader);
				num7++;
			}
			while (num7 < iNumDynObj);
		}
		int num8 = iNumNPCCtrl;
		Triggers = new NPCCtrl[num8];
		int num9 = 0;
		if (0 < num8)
		{
			do
			{
				Triggers[num9] = ReadNPCCtrl(binaryReader);
				num9++;
			}
			while (num9 < iNumNPCCtrl);
		}
		int num10 = iNumFlyArea;
		FlyAreas = new FlyArea[num10];
		int num11 = 0;
		if (0 < num10)
		{
			do
			{
				FlyAreas[num11] = ReadFlyArea(binaryReader);
				num11++;
			}
			while (num11 < iNumFlyArea);
		}
		if (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
		{
			BytesAfterEndOfFile = binaryReader.ReadBytes((int)(binaryReader.BaseStream.Length - binaryReader.BaseStream.Position));
		}
		binaryReader.Close();
		fileStream.Close();
		FileLoaded = true;
	}

	public void AddAIGen(int SourceIndex)
	{
		Array.Resize(ref AIGens, (int)((nint)AIGens.LongLength + 1));
		NpcsArea[] aIGens = AIGens;
		int num = (int)((nint)aIGens.LongLength - 1);
		aIGens[num] = AIGens[SourceIndex].Clone();
		GC.KeepAlive(this);
	}

	public void AddAIGen()
	{
		Array.Resize(ref AIGens, (int)((nint)AIGens.LongLength + 1));
		NpcsArea[] aIGens = AIGens;
		int num = (int)((nint)aIGens.LongLength - 1);
		aIGens[num] = new NpcsArea();
		NpcsArea[] aIGens2 = AIGens;
		aIGens2[(nint)aIGens2.LongLength - 1].vPos = new float[3];
		NpcsArea[] aIGens3 = AIGens;
		aIGens3[(nint)aIGens3.LongLength - 1].vDir = new float[3];
		NpcsArea[] aIGens4 = AIGens;
		aIGens4[(nint)aIGens4.LongLength - 1].vExts = new float[3];
		NpcsArea[] aIGens5 = AIGens;
		aIGens5[(nint)aIGens5.LongLength - 1].Attach = new int[0];
		NpcsArea[] aIGens6 = AIGens;
		aIGens6[(nint)aIGens6.LongLength - 1].Gens = new NpcGenEntry[1];
		NpcsArea[] aIGens7 = AIGens;
		aIGens7[(nint)aIGens7.LongLength - 1].Gens[0] = new NpcGenEntry();
	}

	public void DeleteAIGen(int Index)
	{
		NpcsArea[] aIGens = AIGens;
		NpcsArea[] array = new NpcsArea[(nint)aIGens.LongLength - 1];
		Array.Copy(aIGens, 0, array, 0, Index);
		NpcsArea[] aIGens2 = AIGens;
		Array.Copy(aIGens2, Index + 1, array, Index, (int)((nint)aIGens2.LongLength - Index - 1));
		AIGens = array;
	}

	public NpcsArea ReadAIGen(BinaryReader br)
	{
		NpcsArea npcsArea = new NpcsArea();
		npcsArea.iType = br.ReadInt32();
		npcsArea.iNumGen = br.ReadInt32();
		npcsArea.vPos = global::RSGlobal.RSGlobal.ReadFloat3(br);
		npcsArea.vDir = global::RSGlobal.RSGlobal.ReadFloat3(br);
		npcsArea.vExts = global::RSGlobal.RSGlobal.ReadFloat3(br);
		npcsArea.iNPCType = br.ReadInt32();
		npcsArea.iGroupType = br.ReadInt32();
		npcsArea.bInitGen = br.ReadByte();
		npcsArea.bAutoRevive = br.ReadByte();
		npcsArea.bValidOnce = br.ReadByte();
		npcsArea.dwGenID = br.ReadInt32();
		if (version >= 7)
		{
			npcsArea.idCtrl = br.ReadInt32();
			npcsArea.iLifeTime = br.ReadInt32();
			npcsArea.iMaxNum = br.ReadInt32();
		}
		if (version >= 12)
		{
			npcsArea.dwExportID = br.ReadInt32();
			npcsArea.iAttachNum = br.ReadInt32();
		}
		if (version >= 13)
		{
			npcsArea.idBufRegion = br.ReadInt32();
		}
		int iNumGen = npcsArea.iNumGen;
		npcsArea.Gens = new NpcGenEntry[iNumGen];
		int num = 0;
		if (0 < iNumGen)
		{
			do
			{
				npcsArea.Gens[num] = ReadGen(br);
				num++;
			}
			while (num < npcsArea.iNumGen);
		}
		int iAttachNum = npcsArea.iAttachNum;
		int num2 = ((iAttachNum > -1) ? iAttachNum : 0);
		npcsArea.Attach = new int[num2];
		int num3 = 0;
		if (0 < iAttachNum)
		{
			do
			{
				npcsArea.Attach[num3] = br.ReadInt32();
				num3++;
			}
			while (num3 < npcsArea.iAttachNum);
		}
		GC.KeepAlive(this);
		return npcsArea;
	}

	public NpcGenEntry ReadGen(BinaryReader br)
	{
		NpcGenEntry npcGenEntry = new NpcGenEntry();
		npcGenEntry.dwID = br.ReadInt32();
		npcGenEntry.dwNum = br.ReadInt32();
		npcGenEntry.dwRefresh = br.ReadInt32();
		npcGenEntry.dwDiedTimes = br.ReadInt32();
		npcGenEntry.dwAggressive = br.ReadInt32();
		npcGenEntry.fOffsetWater = br.ReadSingle();
		npcGenEntry.fOffsetTrn = br.ReadSingle();
		npcGenEntry.dwFaction = br.ReadInt32();
		npcGenEntry.dwFacHelper = br.ReadInt32();
		npcGenEntry.dwFacAccept = br.ReadInt32();
		npcGenEntry.bNeedHelp = br.ReadByte();
		npcGenEntry.bDefFaction = br.ReadByte();
		npcGenEntry.bDefFacHelper = br.ReadByte();
		npcGenEntry.bDefFacAccept = br.ReadByte();
		npcGenEntry.iPathID = br.ReadInt32();
		npcGenEntry.iLoopType = br.ReadInt32();
		npcGenEntry.iSpeedFlag = br.ReadInt32();
		npcGenEntry.iDeadTime = br.ReadInt32();
		GC.KeepAlive(this);
		return npcGenEntry;
	}

	public ResArea ReadResArea(BinaryReader br)
	{
		ResArea resArea = new ResArea();
		resArea.vPos = global::RSGlobal.RSGlobal.ReadFloat3(br);
		resArea.fExtX = br.ReadSingle();
		resArea.fExtZ = br.ReadSingle();
		resArea.iNumRes = br.ReadInt32();
		resArea.bInitGen = br.ReadByte();
		resArea.bAutoRevive = br.ReadByte();
		resArea.bValidOnce = br.ReadByte();
		resArea.dwGenID = br.ReadInt32();
		if (version >= 6)
		{
			resArea.dir = br.ReadBytes(2);
			resArea.rad = br.ReadByte();
		}
		if (version >= 7)
		{
			resArea.idCtrl = br.ReadInt32();
			resArea.iMaxNum = br.ReadInt32();
		}
		if (version >= 12)
		{
			resArea.dwExportID = br.ReadInt32();
			resArea.iAttachNum = br.ReadInt32();
		}
		if (version >= 17)
		{
			resArea.iType = br.ReadInt32();
			resArea.fExtY = br.ReadSingle();
			resArea.fRadius = br.ReadSingle();
		}
		int iNumRes = resArea.iNumRes;
		resArea.Reses = new ResEntry[iNumRes];
		int num = 0;
		if (0 < iNumRes)
		{
			do
			{
				resArea.Reses[num] = ReadRes(br);
				num++;
			}
			while (num < resArea.iNumRes);
		}
		int iAttachNum = resArea.iAttachNum;
		int num2 = ((iAttachNum > -1) ? iAttachNum : 0);
		resArea.Attach = new int[num2];
		int num3 = 0;
		if (0 < iAttachNum)
		{
			do
			{
				resArea.Attach[num3] = br.ReadInt32();
				num3++;
			}
			while (num3 < resArea.iAttachNum);
		}
		GC.KeepAlive(this);
		return resArea;
	}

	public ResEntry ReadRes(BinaryReader br)
	{
		ResEntry resEntry = new ResEntry();
		resEntry.iResType = br.ReadInt32();
		resEntry.idTemplate = br.ReadInt32();
		resEntry.dwRefreshTime = br.ReadInt32();
		resEntry.dwNumber = br.ReadInt32();
		resEntry.fHeiOff = br.ReadSingle();
		GC.KeepAlive(this);
		return resEntry;
	}

	public DynObj ReadDynObj(BinaryReader br)
	{
		DynObj dynObj = new DynObj();
		dynObj.dwDynObjID = br.ReadInt32();
		dynObj.vPos = global::RSGlobal.RSGlobal.ReadFloat3(br);
		dynObj.dir = br.ReadBytes(2);
		dynObj.rad = br.ReadByte();
		if (version >= 9)
		{
			dynObj.scale = br.ReadByte();
		}
		if (version >= 10)
		{
			dynObj.idController = br.ReadUInt32();
		}
		if (version >= 14)
		{
			dynObj.bBroadcast = br.ReadByte();
		}
		if (version >= 24)
		{
			dynObj.export_id = br.ReadUInt32();
		}
		GC.KeepAlive(this);
		return dynObj;
	}

	public NPCCtrl ReadNPCCtrl(BinaryReader br)
	{
		NPCCtrl nPCCtrl = new NPCCtrl();
		nPCCtrl.id = br.ReadInt32();
		nPCCtrl.iControllerID = br.ReadInt32();
		nPCCtrl.name = br.ReadBytes(128);
		byte b = (byte)((br.ReadByte() != 0) ? 1u : 0u);
		nPCCtrl.bActived = b != 0;
		nPCCtrl.iWaitTime = br.ReadInt32();
		nPCCtrl.iStopTime = br.ReadInt32();
		byte b2 = (byte)((br.ReadByte() != 0) ? 1u : 0u);
		nPCCtrl.bActiveTimeInvalid = b2 != 0;
		byte b3 = (byte)((br.ReadByte() != 0) ? 1u : 0u);
		nPCCtrl.bStopTimeInvalid = b3 != 0;
		nPCCtrl.Time1 = new Time(br);
		nPCCtrl.Time2 = new Time(br);
		if (version >= 8)
		{
			nPCCtrl.iActiveTimeRange = br.ReadInt32();
		}
		if (version >= 11)
		{
			byte b4 = (byte)((br.ReadByte() != 0) ? 1u : 0u);
			nPCCtrl.bRepeatActived = b4 != 0;
		}
		if (version >= 15)
		{
			nPCCtrl.mZoneMask = br.ReadInt64();
		}
		GC.KeepAlive(this);
		return nPCCtrl;
	}

	public FlyArea ReadFlyArea(BinaryReader br)
	{
		FlyArea flyArea = new FlyArea();
		int num = (flyArea.iPointNum = br.ReadInt32());
		flyArea.Points = new PointF[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				flyArea.Points[num2].X = br.ReadSingle();
				flyArea.Points[num2].Y = br.ReadSingle();
				num2++;
			}
			while (num2 < flyArea.iPointNum);
		}
		flyArea.fHeight = br.ReadSingle();
		flyArea.iRequireLevel = br.ReadInt32();
		GC.KeepAlive(this);
		return flyArea;
	}

	public int AddTrigger(int SourceIndex)
	{
		NPCCtrl[] triggers = Triggers;
		int num = triggers[(nint)triggers.LongLength - 1].id;
		while (true)
		{
			num++;
			NPCCtrl[] triggers2 = Triggers;
			int num2 = 0;
			if (0 >= (nint)triggers2.LongLength)
			{
				break;
			}
			while (triggers2[num2].id != num)
			{
				num2++;
				if (num2 >= (nint)triggers2.LongLength)
				{
					goto end_IL_007b;
				}
			}
			continue;
			end_IL_007b:
			break;
		}
		Array.Resize(ref Triggers, (int)((nint)Triggers.LongLength + 1));
		NPCCtrl[] triggers3 = Triggers;
		int num3 = (int)((nint)triggers3.LongLength - 1);
		Triggers[num3] = triggers3[SourceIndex].Clone();
		Triggers[num3].id = num;
		GC.KeepAlive(this);
		return num3;
	}

	public void DeleteTrigger(int Index)
	{
		NPCCtrl[] triggers = Triggers;
		NPCCtrl[] array = new NPCCtrl[(nint)triggers.LongLength - 1];
		Array.Copy(triggers, 0, array, 0, Index);
		NPCCtrl[] triggers2 = Triggers;
		Array.Copy(triggers2, Index + 1, array, Index, (int)((nint)triggers2.LongLength - Index - 1));
		Triggers = array;
	}
}
