using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Ionic.Zlib;
using PCKManager;
using RAE;
using RSGlobal;
using UdE;

public class PCK
{
	[StructLayout(LayoutKind.Sequential, Size = 288)]
	public struct PCK_FILE_TABLE_ENTRY
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
		public byte[] file_path;

		public int v3p1;

		public long Position;

		public uint OriginalSize;

		public uint CompressedSize;

		public int v3p3;

		public uint Unknown;

		public static Encoding GB2312;

		public string FilePath
		{
			get
			{
				byte[] bytes = file_path;
				string text = GB2312.GetString(bytes);
				int num = text.IndexOf('\0');
				return ((num >= 0) ? text.Substring(0, num) : text).Replace("/", "\\");
			}
			set
			{
				file_path = global::RSGlobal.RSGlobal.ToBytesGBK(value, 260);
			}
		}

		public PCK_FILE_TABLE_ENTRY(byte[] bytes, uint _version)
		{
			v3p1 = 0;
			v3p3 = 0;
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
			file_path = binaryReader.ReadBytes(260);
			Position = binaryReader.ReadUInt32();
			OriginalSize = binaryReader.ReadUInt32();
			CompressedSize = binaryReader.ReadUInt32();
			if ((nint)bytes.LongLength > 272)
			{
				Unknown = binaryReader.ReadUInt32();
			}
			else
			{
				Unknown = 0u;
			}
			binaryReader.Close();
		}

		public PCK_FILE_TABLE_ENTRY(string FilePath)
		{
			v3p1 = 0;
			Position = 0L;
			OriginalSize = 0u;
			CompressedSize = 0u;
			v3p3 = 0;
			Unknown = 0u;
			file_path = global::RSGlobal.RSGlobal.ToBytesGBK(FilePath, 260);
		}

		public static PCK_FILE_TABLE_ENTRY Read(byte[] buffer, int compressed_size, uint _version)
		{
			int num = ((_version == 131075) ? 288 : 276);
			if (compressed_size < num)
			{
				buffer = PCKManager.Help.ZlibDecompress(buffer, (uint)num);
			}
			if (_version == 131075)
			{
				return RAE.RSGlobal.ReadStructPckTable(buffer);
			}
			return new PCK_FILE_TABLE_ENTRY(buffer, _version);
		}

		public byte[] GetBytes([MarshalAs(UnmanagedType.U1)] bool bCompress, int level, uint _version)
		{
			byte[] array;
			if (_version == 131075)
			{
				array = global::RSGlobal.RSGlobal.GetStructBytes(this);
			}
			else
			{
				MemoryStream memoryStream = new MemoryStream();
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(file_path);
				binaryWriter.Write((uint)Position);
				binaryWriter.Write(OriginalSize);
				binaryWriter.Write(CompressedSize);
				binaryWriter.Write(Unknown);
				binaryWriter.Close();
				memoryStream.Close();
				array = memoryStream.ToArray();
			}
			if (bCompress)
			{
				array = PCKManager.Help.ZlibCompress(array, (CompressionLevel)level);
			}
			return array;
		}

		static PCK_FILE_TABLE_ENTRY()
		{
			GB2312 = Encoding.GetEncoding("GB2312");
		}
	}

	public class PCK_STRUCT
	{
		[StructLayout(LayoutKind.Sequential, Size = 280)]
		public struct PCK_METADATA
		{
			public uint ASIG_1;

			public uint ASIG_3_1;

			public long FileTableOffset;

			public uint AngeEncryptionFlag;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 252)]
			public byte[] AngelicaSign;

			public uint ASIG_2;

			public uint unk2;

			public static PCK_METADATA FromBytes(byte[] bytes, uint _version)
			{
				PCK_METADATA result = default(PCK_METADATA);
				if (_version == 131075)
				{
					return RAE.RSGlobal.ReadStructPckMetaData(bytes);
				}
				BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
				result.ASIG_1 = binaryReader.ReadUInt32();
				result.ASIG_3_1 = binaryReader.ReadUInt32();
				result.FileTableOffset = binaryReader.ReadUInt32();
				result.AngeEncryptionFlag = binaryReader.ReadUInt32();
				result.AngelicaSign = binaryReader.ReadBytes(252);
				result.ASIG_2 = binaryReader.ReadUInt32();
				binaryReader.Close();
				return result;
			}

			public byte[] GetBytes(uint _version)
			{
				if (_version == 131075)
				{
					return global::RSGlobal.RSGlobal.GetStructBytes(this);
				}
				MemoryStream memoryStream = new MemoryStream();
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(ASIG_1);
				binaryWriter.Write(ASIG_3_1);
				binaryWriter.Write((uint)FileTableOffset);
				binaryWriter.Write(AngeEncryptionFlag);
				binaryWriter.Write(AngelicaSign);
				binaryWriter.Write(ASIG_2);
				binaryWriter.Close();
				memoryStream.Close();
				return memoryStream.ToArray();
			}

			public void XorFileTable(int FTO_KEY, uint _version)
			{
				long fileTableOffset = FileTableOffset;
				fileTableOffset = ((_version != 131075) ? ((uint)((int)fileTableOffset ^ FTO_KEY)) : (fileTableOffset ^ FTO_KEY));
				FileTableOffset = fileTableOffset;
			}
		}

		public uint FSIG_1;

		public long FileSize;

		public uint FSIG_2;

		public PCK_FILE_TABLE_ENTRY[] FileTable;

		public PCK_METADATA MetaData;

		public int EntryCount;

		public uint PCK_VERSION;

		public int MetaDataSize;

		public string FileName;

		public string FileName_pkx;

		public long PckSize;

		public static long PCK_MAX_SIZE = 2147483392L;

		public static long PCK_MAX_SIZE_131075 = 4294967040L;

		public FileStream fs_pck;

		public List<FileStream> fs_pkx_list;

		public BinaryReader br_pck;

		public List<BinaryReader> br_pkx_list;

		public BinaryWriter bw_pck;

		public List<BinaryWriter> bw_pkx_list;

		public int current_pkx_index = 0;

		public long Position = 0L;

		public long MaxFilePosition = 0L;

		public int LastFilePositionIndex = 0;

		public bool IsOpenedRead = false;

		public bool IsOpenedWrite = false;

		public bool bReadingSuccess = false;

		public PCK_PROTECTION_SETTINGS settings;

		public FileStream fs_pkx => (fs_pkx_list?.Count > current_pkx_index) ? fs_pkx_list[current_pkx_index] : null;

		public BinaryReader br_pkx => (br_pkx_list?.Count > current_pkx_index) ? br_pkx_list[current_pkx_index] : null;

		public BinaryWriter bw_pkx => (bw_pkx_list?.Count > current_pkx_index) ? bw_pkx_list[current_pkx_index] : null;

		public long PckMaxSize
		{
			get
			{
				if (fs_pkx != null && FileSize > 2147483392)
				{
					long length = fs_pck.Length;
					GC.KeepAlive(this);
					return length;
				}
				GC.KeepAlive(this);
				return (PCK_VERSION < 131075) ? 2147483392 : 4294967040u;
			}
		}

		public PCK_STRUCT(string FileName, [MarshalAs(UnmanagedType.U1)] bool bReadFileTable, PCK_PROTECTION_SETTINGS settings)
		{
			this.settings = new PCK_PROTECTION_SETTINGS
			{
				MetaDataShift = 280
			};
			Load(FileName, bReadFileTable, settings);
		}

		public PCK_STRUCT(string FileName)
		{
			settings = new PCK_PROTECTION_SETTINGS
			{
				MetaDataShift = 280
			};
			Load(FileName, bReadFileTable: false, settings);
		}

		public void Load(string FileName, [MarshalAs(UnmanagedType.U1)] bool bReadFileTable, PCK_PROTECTION_SETTINGS settings)
		{
			this.FileName = FileName;
			this.settings = settings;
			FileName_pkx = GetPkxName(FileName, 0);
			if (!OpenRead())
			{
				return;
			}
			try
			{
				SetPosition(FileSize - 8);
				uint num = (uint)(EntryCount = (int)ReadUInt32());
				if ((int)num < 0 || (int)num > 10000000)
				{
					object[] vars = new object[1] { FileName };
					TextStorage.TEXTS.ThrowEcxeptionT(863, vars);
				}
				uint num2 = (PCK_VERSION = ReadUInt32());
				MetaDataSize = 272;
				if (num2 == 131075)
				{
					MetaDataSize = 280;
					if (settings.MetaDataShift == 280)
					{
						settings.MetaDataShift = 288;
					}
				}
				long fileSize = FileSize;
				long num3 = fileSize - settings.MetaDataShift;
				if (fileSize - num3 < 280 || num3 < 50)
				{
					object[] vars2 = new object[1] { FileName };
					TextStorage.TEXTS.ThrowEcxeptionT(609, vars2);
				}
				SetPosition(num3);
				PCK_METADATA metaData = PCK_METADATA.FromBytes(ReadBytes((uint)MetaDataSize), PCK_VERSION);
				MetaData = metaData;
				if (bReadFileTable)
				{
					MetaData.XorFileTable(settings.FTO_KEY, PCK_VERSION);
					bReadingSuccess = ReadFileTable();
				}
			}
			catch (Exception ex)
			{
				if (ex.GetType() == typeof(ApplicationException))
				{
					object[] vars3 = new object[1] { ex.Message };
					TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars3);
				}
				else
				{
					object[] vars4 = new object[3] { FileName, Position, ex.Message };
					TextStorage.TEXTS.ShowMessage(610, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars4);
				}
			}
			GC.KeepAlive(this);
		}

		public static string GetPkxName(string pckFileName, int index)
		{
			if (index == 0)
			{
				string text = ".pkx";
				string text2 = "\\";
				return string.Concat(string.Concat(Path.GetDirectoryName(pckFileName) + text2, Path.GetFileNameWithoutExtension(pckFileName)), text);
			}
			string text3 = ".pkx";
			string text4 = "\\";
			return string.Concat(string.Concat(string.Concat(Path.GetDirectoryName(pckFileName) + text4, Path.GetFileNameWithoutExtension(pckFileName)), text3), index);
		}

		public static string GetPkxName(string pckFileName)
		{
			return GetPkxName(pckFileName, 0);
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool OpenRead()
		{
			try
			{
				if (!IsOpenedRead)
				{
					if (IsOpenedWrite)
					{
						CloseWrite();
					}
					FSIG_1 = (br_pck = new BinaryReader(fs_pck = new FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))).ReadUInt32();
					FileSize = br_pck.ReadUInt32();
					if ((FSIG_2 = br_pck.ReadUInt32()) != 1453361591)
					{
						fs_pck.Seek(4L, SeekOrigin.Begin);
						FileSize = br_pck.ReadInt64();
						FSIG_2 = 0u;
					}
					PckSize = fs_pck.Length;
					if (FileSize > PckSize || File.Exists(FileName_pkx))
					{
						fs_pkx_list = new List<FileStream>();
						br_pkx_list = new List<BinaryReader>();
						current_pkx_index = 0;
						int num = 0;
						string pkxName;
						while (true)
						{
							pkxName = GetPkxName(FileName, num);
							if (!File.Exists(pkxName))
							{
								break;
							}
							FileStream fileStream = new FileStream(pkxName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
							BinaryReader item = new BinaryReader(fileStream);
							fs_pkx_list.Add(fileStream);
							br_pkx_list.Add(item);
							num++;
						}
						if (num == 0)
						{
							object[] vars = new object[1] { pkxName };
							TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
							return false;
						}
					}
					IsOpenedRead = true;
					IsOpenedWrite = false;
				}
				return true;
			}
			catch (Exception ex)
			{
				object[] vars2 = new object[2] { ex.Message, FileName };
				if (TextStorage.TEXTS.ShowMessage(598, MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation, vars2) == DialogResult.Retry)
				{
					return OpenRead();
				}
				return false;
			}
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool OpenWrite()
		{
			try
			{
				if (!IsOpenedWrite)
				{
					if (IsOpenedRead)
					{
						CloseRead();
					}
					bw_pck = new BinaryWriter(fs_pck = File.OpenWrite(FileName));
					bw_pkx_list = new List<BinaryWriter>();
					fs_pkx_list = new List<FileStream>();
					current_pkx_index = 0;
					int num = 0;
					while (true)
					{
						string pkxName = GetPkxName(FileName, num);
						if (!File.Exists(pkxName))
						{
							break;
						}
						FileStream fileStream = File.OpenWrite(pkxName);
						BinaryWriter item = new BinaryWriter(fileStream);
						fs_pkx_list.Add(fileStream);
						bw_pkx_list.Add(item);
						num++;
					}
					IsOpenedWrite = true;
					IsOpenedRead = false;
				}
				return true;
			}
			catch (Exception ex)
			{
				object[] vars = new object[2] { ex.Message, FileName };
				if (TextStorage.TEXTS.ShowMessage(598, MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation, vars) == DialogResult.Retry)
				{
					return OpenWrite();
				}
				return false;
			}
		}

		public void CreateAndOpenPkx()
		{
			if (bw_pkx_list == null)
			{
				bw_pkx_list = new List<BinaryWriter>();
				fs_pkx_list = new List<FileStream>();
				current_pkx_index = 0;
			}
			string pkxName = GetPkxName(FileName, current_pkx_index);
			File.WriteAllBytes(pkxName, new byte[4]);
			FileStream fileStream = File.OpenWrite(pkxName);
			BinaryWriter item = new BinaryWriter(fileStream);
			fs_pkx_list.Add(fileStream);
			bw_pkx_list.Add(item);
		}

		public void CloseRead()
		{
			if (!IsOpenedRead)
			{
				return;
			}
			br_pck.Close();
			fs_pck.Close();
			if (br_pkx_list != null)
			{
				foreach (BinaryReader item in br_pkx_list)
				{
					item?.Close();
				}
				br_pkx_list.Clear();
			}
			if (fs_pkx_list != null)
			{
				foreach (FileStream item2 in fs_pkx_list)
				{
					item2?.Close();
				}
				fs_pkx_list.Clear();
			}
			current_pkx_index = 0;
			IsOpenedRead = false;
			IsOpenedWrite = false;
		}

		public void CloseWrite()
		{
			if (!IsOpenedWrite)
			{
				return;
			}
			bw_pck.Close();
			fs_pck.Close();
			if (bw_pkx_list != null)
			{
				foreach (BinaryWriter item in bw_pkx_list)
				{
					item?.Close();
				}
				bw_pkx_list.Clear();
			}
			if (fs_pkx_list != null)
			{
				foreach (FileStream item2 in fs_pkx_list)
				{
					item2?.Close();
				}
				fs_pkx_list.Clear();
			}
			current_pkx_index = 0;
			IsOpenedWrite = false;
			IsOpenedRead = false;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool ReadFileTable()
		{
			bool result = false;
			try
			{
				if (EntryCount > 0)
				{
					long fileTableOffset = MetaData.FileTableOffset;
					if (FileSize - fileTableOffset < 50 || fileTableOffset < 12)
					{
						object[] vars = new object[1] { FileName };
						TextStorage.TEXTS.ThrowEcxeptionT(606, vars);
					}
					FileTable = new PCK_FILE_TABLE_ENTRY[EntryCount];
					SetPosition(MetaData.FileTableOffset);
					MaxFilePosition = 0L;
					LastFilePositionIndex = -1;
					for (int i = 0; i < EntryCount; i++)
					{
						int num = (int)ReadUInt32();
						int kEY_ = settings.KEY_2;
						num = (int)ReadUInt32() ^ kEY_;
						PCK_FILE_TABLE_ENTRY pCK_FILE_TABLE_ENTRY = PCK_FILE_TABLE_ENTRY.Read(ReadBytes((uint)num), num, PCK_VERSION);
						FileTable[i] = pCK_FILE_TABLE_ENTRY;
						long position = FileTable[i].Position;
						if (position > MaxFilePosition)
						{
							MaxFilePosition = position;
							LastFilePositionIndex = i;
						}
					}
					MaxFilePosition = FileTable[LastFilePositionIndex].CompressedSize + MaxFilePosition;
				}
				else
				{
					MaxFilePosition = 12L;
				}
				result = true;
			}
			catch (Exception ex)
			{
				if (ex.GetType() != typeof(ApplicationException))
				{
					object[] vars2 = new object[3] { FileName, Position, ex.Message };
					string text = TextStorage.TEXTS._GetText(607, 0, vars2);
					string key = "message";
					ex.Data.Add(key, text);
					string fileName = FileName;
					string key2 = "FileName";
					ex.Data.Add(key2, fileName);
					long position2 = Position;
					string key3 = "Position";
					ex.Data.Add(key3, position2);
					API.ShowBackgroundMessage(text, IsAlert: true, 3000);
				}
				else
				{
					object[] vars3 = new object[1] { FileName };
					TextStorage.TEXTS.ShowMessage(606, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars3);
				}
			}
			GC.KeepAlive(this);
			return result;
		}

		public void SetPosition(long Position)
		{
			if (!IsOpenedWrite && !IsOpenedRead)
			{
				OpenRead();
			}
			this.Position = Position;
			if (Position < PckMaxSize)
			{
				fs_pck.Position = Position;
				FileStream fileStream = fs_pkx;
				if (fileStream != null)
				{
					fileStream.Position = 0L;
				}
			}
			else
			{
				if (fs_pkx == null)
				{
					CreateAndOpenPkx();
				}
				long position = Position - PckMaxSize;
				fs_pkx.Position = position;
			}
			GC.KeepAlive(this);
		}

		public uint ReadUInt32()
		{
			long num = PckSize - Position;
			uint result;
			if (num >= 4)
			{
				result = br_pck.ReadUInt32();
				if (Position == PckSize)
				{
					FileStream fileStream = fs_pkx;
					if (fileStream != null)
					{
						fileStream.Position = 0L;
					}
				}
			}
			else if (num <= 0)
			{
				if (fs_pkx_list == null || br_pkx_list == null || fs_pkx_list.Count == 0 || br_pkx_list.Count == 0)
				{
					throw new EndOfStreamException("Attempted to read beyond PCK size, but no PKX files are loaded.");
				}
				long num2 = Position - PckSize;
				long num3 = 0L;
				int num4 = 0;
				for (int i = 0; i < fs_pkx_list.Count; i++)
				{
					long length = fs_pkx_list[i].Length;
					if (num2 < num3 + length)
					{
						num4 = i;
						break;
					}
					num3 += length;
				}
				if (current_pkx_index != num4)
				{
					current_pkx_index = num4;
				}
				long num5 = num2 - num3;
				fs_pkx_list[current_pkx_index].Position = num5;
				long num6 = fs_pkx_list[current_pkx_index].Length - num5;
				if (num6 >= 4)
				{
					result = br_pkx_list[current_pkx_index].ReadUInt32();
				}
				else if (num6 <= 0)
				{
					if (current_pkx_index + 1 >= br_pkx_list.Count)
					{
						throw new EndOfStreamException("No more PKX files available to read from.");
					}
					current_pkx_index++;
					fs_pkx_list[current_pkx_index].Position = 0L;
					result = br_pkx_list[current_pkx_index].ReadUInt32();
				}
				else
				{
					byte[] array = new byte[4];
					int num7 = (int)num6;
					br_pkx_list[current_pkx_index].ReadBytes(num7).CopyTo(array, 0);
					if (current_pkx_index + 1 >= br_pkx_list.Count)
					{
						throw new EndOfStreamException("No more PKX files available to read remaining bytes.");
					}
					current_pkx_index++;
					fs_pkx_list[current_pkx_index].Position = 0L;
					br_pkx_list[current_pkx_index].ReadBytes(4 - num7).CopyTo(array, num7);
					result = BitConverter.ToUInt32(array, 0);
				}
			}
			else
			{
				if (fs_pkx_list == null || br_pkx_list == null || fs_pkx_list.Count == 0 || br_pkx_list.Count == 0)
				{
					throw new EndOfStreamException("Attempted to read past end of PCK (partial uint32), but no PKX files are loaded.");
				}
				byte[] array2 = new byte[4];
				int num8 = (int)num;
				br_pck.ReadBytes(num8).CopyTo(array2, 0);
				current_pkx_index = 0;
				fs_pkx_list[current_pkx_index].Position = 0L;
				br_pkx_list[current_pkx_index].ReadBytes(4 - num8).CopyTo(array2, num8);
				result = BitConverter.ToUInt32(array2, 0);
			}
			Position += 4L;
			return result;
		}

		public byte[] ReadBytes(uint count)
		{
			long num = PckSize - Position;
			long num2 = count;
			byte[] result;
			if (num >= num2)
			{
				result = br_pck.ReadBytes((int)count);
				long pckSize = PckSize;
				if (fs_pck.Position == pckSize)
				{
					FileStream fileStream = fs_pkx;
					if (fileStream != null)
					{
						fileStream.Position = 0L;
					}
				}
			}
			else if (num <= 0)
			{
				if (fs_pkx_list == null || br_pkx_list == null || fs_pkx_list.Count == 0 || br_pkx_list.Count == 0)
				{
					throw new EndOfStreamException("Attempted to read beyond PCK size, but no PKX files are loaded.");
				}
				long num3 = Position - PckSize;
				long num4 = 0L;
				int num5 = 0;
				for (int i = 0; i < fs_pkx_list.Count; i++)
				{
					long length = fs_pkx_list[i].Length;
					if (num3 < num4 + length)
					{
						num5 = i;
						break;
					}
					num4 += length;
				}
				if (current_pkx_index != num5)
				{
					current_pkx_index = num5;
				}
				long num6 = num3 - num4;
				fs_pkx_list[current_pkx_index].Position = num6;
				result = ReadBytesFromPkxFiles((int)count, num6);
			}
			else
			{
				if (fs_pkx_list == null || br_pkx_list == null || fs_pkx_list.Count == 0 || br_pkx_list.Count == 0)
				{
					throw new EndOfStreamException("Attempted to read across PCK boundary, but no PKX files are loaded.");
				}
				byte[] array = new byte[count];
				int num7 = (int)num;
				br_pck.ReadBytes(num7).CopyTo(array, 0);
				current_pkx_index = 0;
				fs_pkx_list[current_pkx_index].Position = 0L;
				int count2 = (int)count - num7;
				byte[] array2 = ReadBytesFromPkxFiles(count2, 0L);
				array2.CopyTo(array, num7);
				result = array;
			}
			Position += num2;
			return result;
		}

		private byte[] ReadBytesFromPkxFiles(int count, long startPositionInCurrentPkx)
		{
			if (fs_pkx_list == null || br_pkx_list == null || fs_pkx_list.Count == 0 || br_pkx_list.Count == 0)
			{
				throw new EndOfStreamException("Attempted to read PKX data, but PKX streams are not initialized.");
			}
			byte[] array = new byte[count];
			int num = 0;
			while (num < count && current_pkx_index < fs_pkx_list.Count)
			{
				long num2 = fs_pkx_list[current_pkx_index].Length - startPositionInCurrentPkx;
				int num3 = Math.Min(count - num, (int)num2);
				if (num3 > 0)
				{
					byte[] array2 = br_pkx_list[current_pkx_index].ReadBytes(num3);
					array2.CopyTo(array, num);
					num += array2.Length;
				}
				if (num < count)
				{
					current_pkx_index++;
					if (current_pkx_index < fs_pkx_list.Count)
					{
						fs_pkx_list[current_pkx_index].Position = 0L;
						startPositionInCurrentPkx = 0L;
					}
				}
			}
			if (num < count)
			{
				throw new EndOfStreamException($"Could not read {count} bytes. Only read {num} bytes from PKX files.");
			}
			return array;
		}

		public void WriteBytes(byte[] bytes)
		{
			long position = Position;
			if (PckMaxSize - position >= bytes.LongLength)
			{
				bw_pck.Write(bytes);
				PckSize = (uint)fs_pck.Length;
				if (fs_pck.Position == PckMaxSize)
				{
					FileStream fileStream = fs_pkx;
					if (fileStream != null)
					{
						fileStream.Position = 0L;
					}
				}
			}
			else
			{
				long position2 = Position;
				if (PckMaxSize - position2 <= 0)
				{
					if (fs_pkx == null)
					{
						CreateAndOpenPkx();
					}
					bw_pkx.Write(bytes);
				}
				else
				{
					long position3 = Position;
					int num = (int)(PckMaxSize - position3);
					byte[] array = new byte[num];
					Array.Copy(bytes, 0, array, 0, num);
					bw_pck.Write(array);
					PckSize = PckMaxSize;
					if (fs_pkx == null)
					{
						CreateAndOpenPkx();
					}
					bw_pkx.BaseStream.Position = 0L;
					int num2 = (int)((nint)bytes.LongLength - num);
					array = new byte[num2];
					Array.Copy(bytes, num, array, 0, num2);
					bw_pkx.Write(array);
				}
			}
			Position += bytes.LongLength;
		}

		public void WriteUInt32(uint value)
		{
			long position = Position;
			if (PckMaxSize - position >= 4)
			{
				bw_pck.Write(value);
				if (fs_pck.Position == PckMaxSize)
				{
					FileStream fileStream = fs_pkx;
					if (fileStream != null)
					{
						fileStream.Position = 0L;
					}
				}
			}
			else
			{
				long position2 = Position;
				if (PckMaxSize - position2 <= 0)
				{
					if (fs_pkx == null)
					{
						CreateAndOpenPkx();
					}
					bw_pkx.Write(value);
				}
				else
				{
					byte[] bytes = BitConverter.GetBytes(value);
					long position3 = Position;
					int num = (int)(PckMaxSize - position3);
					byte[] array = new byte[num];
					Array.Copy(bytes, 0, array, 0, num);
					bw_pck.Write(array);
					if (fs_pkx == null)
					{
						CreateAndOpenPkx();
					}
					bw_pkx.BaseStream.Position = 0L;
					int num2 = 4 - num;
					array = new byte[num2];
					Array.Copy(bytes, num, array, 0, num2);
					bw_pkx.Write(array);
				}
			}
			Position += 4L;
		}

		public void RandomizeFileTable()
		{
			List<int> list = new List<int>(EntryCount);
			int num = 0;
			if (0 < EntryCount)
			{
				do
				{
					list.Add(num);
					num++;
				}
				while (num < EntryCount);
			}
			int entryCount = EntryCount;
			PCK_FILE_TABLE_ENTRY[] array = new PCK_FILE_TABLE_ENTRY[entryCount];
			int num2 = 0;
			if (0 < entryCount)
			{
				do
				{
					int index = RND.GenerateRnd(0, list.Count - 1);
					ref PCK_FILE_TABLE_ENTRY reference = ref FileTable[list[index]];
					ref PCK_FILE_TABLE_ENTRY reference2 = ref array[num2];
					reference2 = reference;
					list.RemoveAt(index);
					num2++;
				}
				while (num2 < EntryCount);
			}
			FileTable = array;
		}

		public byte[] GetFileContent(PCK_FILE_TABLE_ENTRY entry)
		{
			if (bReadingSuccess && OpenRead())
			{
				try
				{
					if (entry.CompressedSize + entry.Position >= FileSize)
					{
						TextStorage.TEXTS.ThrowEcxeptionT(612, null);
					}
					SetPosition(entry.Position);
					byte[] array = ReadBytes(entry.CompressedSize);
					uint originalSize = entry.OriginalSize;
					if (entry.CompressedSize < originalSize)
					{
						array = PCKManager.Help.ZlibDecompress(array, originalSize);
					}
					return array;
				}
				catch (Exception ex)
				{
					object[] vars = new object[5] { FileName, entry.FilePath, entry.Position, entry.CompressedSize, ex.Message };
					TextStorage.TEXTS.ShowMessage(611, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
					return null;
				}
			}
			return null;
		}

		public byte[] GetFileContent(int EntryIndex)
		{
			PCK_FILE_TABLE_ENTRY entry = FileTable[EntryIndex];
			return GetFileContent(entry);
		}

		public int WriteFile(int EntryIndex, byte[] bytes)
		{
			if (!OpenWrite())
			{
				return -1;
			}
			PCK_FILE_TABLE_ENTRY pCK_FILE_TABLE_ENTRY = FileTable[EntryIndex];
			pCK_FILE_TABLE_ENTRY.OriginalSize = (uint)bytes.Length;
			bytes = PCKManager.Help.ZlibCompress(bytes);
			if ((nint)bytes.LongLength > (int)pCK_FILE_TABLE_ENTRY.CompressedSize && EntryIndex != LastFilePositionIndex)
			{
				SetPosition(pCK_FILE_TABLE_ENTRY.Position = MaxFilePosition);
				WriteBytes(bytes);
				MaxFilePosition = Position;
				LastFilePositionIndex = EntryIndex;
			}
			else
			{
				SetPosition(pCK_FILE_TABLE_ENTRY.Position);
				WriteBytes(bytes);
				if (EntryIndex == LastFilePositionIndex)
				{
					MaxFilePosition = Position;
				}
			}
			pCK_FILE_TABLE_ENTRY.CompressedSize = (uint)bytes.Length;
			FileTable[EntryIndex] = pCK_FILE_TABLE_ENTRY;
			return EntryIndex;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool IsProtectionActivated()
		{
			return settings.ProtectionLevel > 0;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool WriteFileTable([MarshalAs(UnmanagedType.U1)] bool bRandCompression)
		{
			if (!OpenWrite())
			{
				return false;
			}
			if (EntryCount > 0)
			{
				if (IsProtectionActivated())
				{
					long maxFilePosition = MaxFilePosition;
					long fileTableOffset = MetaData.FileTableOffset;
					long fileTableOffset2 = ((maxFilePosition <= fileTableOffset) ? fileTableOffset : maxFilePosition);
					MetaData.FileTableOffset = fileTableOffset2;
				}
				else
				{
					MetaData.FileTableOffset = MaxFilePosition;
				}
				SetPosition(MetaData.FileTableOffset);
				int num = 0;
				if (0 < EntryCount)
				{
					do
					{
						int level = ((!bRandCompression) ? 1 : RND.GenerateRnd(3, 7));
						byte[] bytes = FileTable[num].GetBytes(bCompress: true, level, PCK_VERSION);
						int num2 = bytes.Length;
						WriteUInt32((uint)(settings.KEY_1 ^ num2));
						WriteUInt32((uint)(settings.KEY_2 ^ num2));
						WriteBytes(bytes);
						num++;
					}
					while (num < EntryCount);
				}
			}
			return true;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool WriteFileTable()
		{
			return WriteFileTable(bRandCompression: false);
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool WriteFakeFileTables()
		{
			if (!OpenWrite())
			{
				return false;
			}
			int entryCount = EntryCount;
			int num = RND.GenerateRnd(entryCount << 1, entryCount * 5);
			FileStream fileStream = fs_pkx;
			if (fileStream != null)
			{
				if (fileStream.Length > 1709872960)
				{
					num /= 2;
				}
				if (fs_pkx.Length > 1809872960)
				{
					num /= 2;
				}
				if (fs_pkx.Length > 1909872960)
				{
					num /= 10;
				}
			}
			int num2 = RND.GenerateRnd(int.MinValue, int.MaxValue);
			int num3 = RND.GenerateRnd(int.MinValue, int.MaxValue);
			int num4 = num / 50 + 1;
			int num5 = num - EntryCount - 1;
			int max = ((num5 > num - 1) ? num5 : (num - 1));
			int num6 = RND.GenerateRnd(0, max);
			int num7 = 0;
			if (0 < num)
			{
				do
				{
					entryCount = EntryCount;
					int num8 = num7 % entryCount;
					int num9 = RND.GenerateRnd(0, entryCount - 1);
					PCK_FILE_TABLE_ENTRY[] fileTable = FileTable;
					byte[] file_path = fileTable[num8].file_path;
					fileTable[num8].file_path = fileTable[num9].file_path;
					uint pCK_VERSION = PCK_VERSION;
					byte[] bytes = FileTable[num8].GetBytes(bCompress: true, RND.GenerateRnd(3, 7), pCK_VERSION);
					int num10 = bytes.Length;
					WriteUInt32((uint)(num10 ^ num2));
					WriteUInt32((uint)(num10 ^ num3));
					WriteBytes(bytes);
					FileTable[num8].file_path = file_path;
					if (Position > 3900000000u)
					{
						break;
					}
					if (num7 <= num6 || num7 > EntryCount + num6)
					{
						if (num7 == num6)
						{
							num2 = settings.KEY_1;
							num3 = settings.KEY_2;
							Application.DoEvents();
						}
						else if (num7 % num4 == 0)
						{
							num2 = RND.GenerateRnd(int.MinValue, int.MaxValue);
							num3 = RND.GenerateRnd(int.MinValue, int.MaxValue);
							Application.DoEvents();
						}
					}
					num7++;
				}
				while (num7 < num);
			}
			GC.KeepAlive(this);
			return true;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool Save([MarshalAs(UnmanagedType.U1)] bool bSetPhysicalSize)
		{
			if (!OpenWrite())
			{
				return false;
			}
			if (!WriteFileTable(bRandCompression: false))
			{
				CloseWrite();
				return false;
			}
			MetaData.XorFileTable(settings.FTO_KEY, PCK_VERSION);
			WriteBytes(MetaData.GetBytes(PCK_VERSION));
			MetaData.XorFileTable(settings.FTO_KEY, PCK_VERSION);
			if (settings.ProtectionLevel >= 4)
			{
				ushort metaDataShift = settings.MetaDataShift;
				int metaDataSize = MetaDataSize;
				if (metaDataShift > metaDataSize + 8)
				{
					WriteBytes(global::RSGlobal.RSGlobal.GenerateTrash(metaDataShift - metaDataSize - 8));
				}
			}
			WriteUInt32((uint)EntryCount);
			WriteUInt32(PCK_VERSION);
			FileSize = Position;
			fs_pck.Position = 4L;
			if (FSIG_2 == 0)
			{
				bw_pck.Write(FileSize);
			}
			else
			{
				bw_pck.Write((uint)FileSize);
			}
			if (bSetPhysicalSize)
			{
				SetPhysicalSize(FileSize);
			}
			CloseWrite();
			return true;
		}

		public void Close()
		{
			if (IsOpenedRead)
			{
				CloseRead();
			}
			else if (IsOpenedWrite)
			{
				CloseWrite();
			}
		}

		public void SetPhysicalSize(long newFileSize)
		{
			if (newFileSize <= PckMaxSize)
			{
				if (br_pkx_list != null)
				{
					foreach (BinaryReader item in br_pkx_list)
					{
						item?.Close();
					}
					br_pkx_list.Clear();
				}
				if (fs_pkx_list != null)
				{
					foreach (FileStream item2 in fs_pkx_list)
					{
						item2?.Close();
					}
					fs_pkx_list.Clear();
				}
				current_pkx_index = 0;
				int num = 0;
				while (true)
				{
					string pkxName = GetPkxName(FileName, num);
					if (File.Exists(pkxName))
					{
						File.Delete(pkxName);
						num++;
						continue;
					}
					break;
				}
				fs_pck.SetLength(newFileSize);
			}
			else
			{
				long length = newFileSize - PckMaxSize;
				if (fs_pkx_list != null && fs_pkx_list.Count > 0)
				{
					fs_pkx_list[fs_pkx_list.Count - 1].SetLength(length);
				}
			}
			FileSize = newFileSize;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool AddFile(string FilePath, byte[] bytes)
		{
			PCK_FILE_TABLE_ENTRY pCK_FILE_TABLE_ENTRY = new PCK_FILE_TABLE_ENTRY(FilePath);
			PCK_FILE_TABLE_ENTRY value = pCK_FILE_TABLE_ENTRY;
			value.OriginalSize = (uint)bytes.Length;
			bytes = PCKManager.Help.ZlibCompress(bytes);
			if (!OpenWrite())
			{
				return false;
			}
			SetPosition(value.Position = MaxFilePosition);
			WriteBytes(bytes);
			MaxFilePosition = Position;
			value.CompressedSize = (uint)bytes.Length;
			RAE.RSGlobal.AddElementToArray(ref FileTable, value, bToBegin: false);
			EntryCount++;
			return true;
		}

		public long GetPhysicalSize()
		{
			if (!IsOpenedWrite && !IsOpenedRead)
			{
				OpenRead();
			}
			if (bReadingSuccess)
			{
				long num = fs_pkx?.Length ?? 0;
				long result = fs_pck.Length + num;
				GC.KeepAlive(this);
				return result;
			}
			GC.KeepAlive(this);
			return -1L;
		}
	}

	public Hashtable ExtraFiles;

	public static CommonStorage CStorage;

	public string FileName;

	public string BaseName;

	public PCK_STRUCT Pck;

	public GAMES Game;

	public PCK_PROTECTION_OPTIONS options;

	public PCK_PROTECTION_SETTINGS settings;

	public bool FileChanged = false;

	public bool FileLoaded = false;

	public IDictionary<string, int> FileTableIndices;

	public List<string> SkiPaths;

	public List<string> EcmPaths;

	public List<string> MalePaths;

	public List<string> FemalePaths;

	public List<string> SkiAndEcmPaths;

	public string[] Paths;

	private static byte[] RS_PCK_COPYRIGHT;

	public int LastFileIndex = 0;

	public long OriginalSize
	{
		get
		{
			long num = 0L;
			PCK_FILE_TABLE_ENTRY[] fileTable = Pck.FileTable;
			int num2 = 0;
			int num3 = fileTable.Length;
			if (0 < num3)
			{
				do
				{
					PCK_FILE_TABLE_ENTRY pCK_FILE_TABLE_ENTRY = fileTable[num2];
					num += pCK_FILE_TABLE_ENTRY.OriginalSize;
					num2++;
				}
				while (num2 < num3);
			}
			return num;
		}
	}

	public long CompressedSize
	{
		get
		{
			long num = 0L;
			PCK_FILE_TABLE_ENTRY[] fileTable = Pck.FileTable;
			int num2 = 0;
			int num3 = fileTable.Length;
			if (0 < num3)
			{
				do
				{
					PCK_FILE_TABLE_ENTRY pCK_FILE_TABLE_ENTRY = fileTable[num2];
					num += pCK_FILE_TABLE_ENTRY.CompressedSize;
					num2++;
				}
				while (num2 < num3);
			}
			return num;
		}
	}

	public int FileCount => Pck.FileTable.Length;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool Defragment(string PckFileName)
	{
		GAMES game = CommonStorage.Params.Game;
		PCK pCK = new PCK(PckFileName, game, PCK_PROTECTION_OPTIONS.ImportFromParams(CommonStorage.Params));
		bool result = pCK.Pck.Save(bSetPhysicalSize: true);
		GC.KeepAlive(pCK);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsSizeBroken()
	{
		int num = ((Pck.FileSize != Pck.GetPhysicalSize()) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	public void AddExtraFile(string FileKey, string ExtraFileName, string PathInArchive)
	{
		if (PathInArchive == null)
		{
			return;
		}
		if (!File.Exists(ExtraFileName))
		{
			object[] vars = new object[1] { ExtraFileName };
			TextStorage.TEXTS.ThrowEcxeptionT(641, vars);
		}
		string text = (string)ExtraFiles[FileKey];
		if ((!text.Contains("\\")) ? (Path.GetFileName(FileName) == text) : FileName.EndsWith(text))
		{
			PathInArchive = ((Game == GAMES.UNKNOWN_GAME) ? "" : (BaseName + "\\")) + PathInArchive;
			if (!AddFile(PathInArchive, ExtraFileName))
			{
				object[] vars2 = new object[1] { ExtraFileName };
				TextStorage.TEXTS.ThrowEcxeptionT(642, vars2);
			}
		}
		GC.KeepAlive(this);
	}

	public PCK(string FileName, GAMES Game, PCK_PROTECTION_OPTIONS options)
	{
		this.FileName = FileName;
		BaseName = Path.GetFileNameWithoutExtension(FileName);
		if (options != null)
		{
			Game = options.Game;
			this.options = options;
		}
		this.Game = Game;
		if (File.Exists(FileName))
		{
			if (Game <= GAMES.UNKNOWN_GAME)
			{
				if (DetectGame())
				{
					Pck.bReadingSuccess = Pck.ReadFileTable();
				}
				else
				{
					TextStorage.TEXTS.ShowErrorMessage(566);
				}
			}
			else
			{
				SetKeys();
				Pck = new PCK_STRUCT(FileName, bReadFileTable: true, settings);
			}
			PCK_STRUCT pck = Pck;
			if (FileLoaded = pck.bReadingSuccess)
			{
				CreateFileTableDictionary();
			}
			else
			{
				pck.CloseRead();
			}
		}
		GC.KeepAlive(this);
	}

	public void CreateFileTableDictionary()
	{
		FileTableIndices = new Dictionary<string, int>(Pck.EntryCount);
		bool flag = false;
		int entryCount = Pck.EntryCount;
		int num = 0;
		if (0 < entryCount)
		{
			do
			{
				string text = Pck.FileTable[num].FilePath.ToLowerInvariant();
				if (FileTableIndices.ContainsKey(text))
				{
					if (!flag)
					{
						object[] vars = new object[3] { num, text, FileName };
						TextStorage.TEXTS.ShowMessage(686, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
						flag = true;
					}
				}
				else
				{
					FileTableIndices.Add(text, num);
				}
				num++;
			}
			while (num < entryCount);
		}
		GC.KeepAlive(this);
	}

	public void CreatePathsArray()
	{
		IDictionary<string, int> fileTableIndices = FileTableIndices;
		if (fileTableIndices != null)
		{
			string[] array = (Paths = new string[fileTableIndices.Keys.Count]);
			FileTableIndices.Keys.CopyTo(array, 0);
			Array.Reverse(Paths);
		}
		else
		{
			Paths = new string[0];
		}
	}

	public string GetFileU(string FilePath)
	{
		byte[] fileB = GetFileB(FilePath);
		if (fileB != null)
		{
			string result = Encoding.Unicode.GetString(fileB);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return null;
	}

	public string GetFileGBK(string FilePath)
	{
		byte[] fileB = GetFileB(FilePath);
		if (fileB != null)
		{
			string result = Encoding.GetEncoding("GBK").GetString(fileB);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return null;
	}

	public static string FixPath(string path)
	{
		int num = path.IndexOf('\0');
		string text = ((num >= 0) ? path.Substring(0, num) : path).Trim();
		text = text.ToLowerInvariant();
		text = text.Replace("/", "\\");
		if (text.Contains("\\\\"))
		{
			do
			{
				text = text.Replace("\\\\", "\\");
			}
			while (text.Contains("\\\\"));
		}
		return text;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool TryGetFileIndex(ref string FilePath, int* FileIndex)
	{
		string text = FilePath;
		if (text != null && FileTableIndices != null)
		{
			string key = (FilePath = FixPath(text));
			if (!FileTableIndices.TryGetValue(key, out *FileIndex))
			{
				*FileIndex = -1;
				int num = FilePath.IndexOf("\\");
				if (num > -1)
				{
					int num2 = num + 1;
					if (num2 < FilePath.Length)
					{
						string text2 = FilePath.Substring(num2);
						if (FileTableIndices.TryGetValue(text2, out *FileIndex))
						{
							FilePath = text2;
						}
						else
						{
							*FileIndex = -1;
						}
					}
				}
			}
			LastFileIndex = *FileIndex;
			return *FileIndex > -1;
		}
		return false;
	}

	public byte[] GetFileB(int FileIndex)
	{
		byte[] fileContent = Pck.GetFileContent(FileIndex);
		GC.KeepAlive(this);
		return fileContent;
	}

	public unsafe byte[] GetFileB(string FilePath)
	{
		int entryIndex = -1;
		if (TryGetFileIndex(ref FilePath, &entryIndex))
		{
			byte[] fileContent = Pck.GetFileContent(entryIndex);
			GC.KeepAlive(this);
			return fileContent;
		}
		return null;
	}

	public uint GetFileSize(int FileIndex, [MarshalAs(UnmanagedType.U1)] bool bCompressed)
	{
		if (bCompressed)
		{
			return Pck.FileTable[FileIndex].CompressedSize;
		}
		return Pck.FileTable[FileIndex].OriginalSize;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ExtractDir(string PathInPck, string PathOnDisc)
	{
		if (PathInPck != null && FileTableIndices != null)
		{
			PathInPck = FixPath(PathInPck);
			if (Directory.Exists(PathOnDisc))
			{
				Directory.Delete(PathOnDisc, recursive: true);
			}
			Directory.CreateDirectory(PathOnDisc);
			if (!PathInPck.EndsWith("\\"))
			{
				PathInPck += "\\";
			}
			foreach (KeyValuePair<string, int> fileTableIndex in FileTableIndices)
			{
				ValueType valueType = fileTableIndex;
				string key = ((KeyValuePair<string, int>)(object)valueType).Key;
				if (!key.StartsWith(PathInPck))
				{
					continue;
				}
				string text = key.Substring(PathInPck.Length);
				string[] array = text.Split('\\');
				if ((nint)array.LongLength > 1)
				{
					string text2 = PathOnDisc;
					for (int i = 0; i < (nint)array.LongLength - 1; i++)
					{
						string text3 = array[i];
						text2 = string.Concat(text2, "\\" + text3);
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
					}
				}
				text = string.Concat(PathOnDisc + "\\", text);
				byte[] fileContent = Pck.GetFileContent(((KeyValuePair<string, int>)(object)valueType).Value);
				File.WriteAllBytes(text, fileContent);
			}
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	public List<string> GetTexturesPaths(string DirPath, string name, [MarshalAs(UnmanagedType.U1)] bool bFromBegining)
	{
		if (DirPath != null && FileTableIndices != null)
		{
			List<string> list = new List<string>();
			DirPath = FixPath(DirPath);
			int lastFileIndex = LastFileIndex;
			int num = ((lastFileIndex - 1000 > 0) ? (lastFileIndex - 1000) : 0);
			int num2 = Paths.Length;
			int num3 = ((lastFileIndex + 1000 < num2 - 1) ? (lastFileIndex + 1000) : (num2 - 1));
			if (bFromBegining)
			{
				num = 0;
				num3 = num2;
			}
			string text = DirPath + "\\tex";
			int num4 = num;
			if (num < num3)
			{
				do
				{
					if (Paths[num4].StartsWith(text) && (Paths[num4].StartsWith(string.Concat(text + "_", name)) || Paths[num4].StartsWith(text + "tures")))
					{
						list.Add(Paths[num4]);
					}
					num4++;
				}
				while (num4 < num3);
			}
			if (list.Count == 0 && !bFromBegining)
			{
				list = GetTexturesPaths(DirPath, name, bFromBegining: true);
			}
			return list;
		}
		return null;
	}

	public string GetTexturesDir(string DirPath, string name, [MarshalAs(UnmanagedType.U1)] bool bFromBegining)
	{
		if (DirPath != null && FileTableIndices != null)
		{
			string text = null;
			DirPath = FixPath(DirPath);
			int lastFileIndex = LastFileIndex;
			int num = ((lastFileIndex - 50 > 0) ? (lastFileIndex - 50) : 0);
			int num2 = Paths.Length;
			int num3 = ((lastFileIndex + 50 < num2 - 1) ? (lastFileIndex + 50) : (num2 - 1));
			if (bFromBegining)
			{
				num = 0;
				num3 = num2;
			}
			string text2 = DirPath + "\\tex";
			int num4 = num;
			if (num < num3)
			{
				do
				{
					if (Paths[num4].StartsWith(text2))
					{
						if (Paths[num4].StartsWith(string.Concat(text2 + "_", name)))
						{
							text = string.Concat(text2 + "_", name);
							break;
						}
						if (Paths[num4].StartsWith(text2 + "tures"))
						{
							text = text2 + "tures";
						}
					}
					num4++;
				}
				while (num4 < num3);
			}
			if (text == null && bFromBegining)
			{
				text = GetTexturesDir(DirPath, name, bFromBegining: true);
			}
			return text;
		}
		return null;
	}

	public List<string> GetFilesList(string DirPath)
	{
		if (DirPath != null && FileTableIndices != null)
		{
			DirPath = FixPath(DirPath);
			DirPath += "\\";
			List<string> list = new List<string>();
			int lastFileIndex = LastFileIndex;
			int num = lastFileIndex - 50;
			int num2 = ((num > 0) ? num : 0);
			int num3 = (int)((nint)Paths.LongLength - 1);
			int num4 = lastFileIndex + 50;
			int num5 = ((num4 < num3) ? num4 : num3);
			int num6 = num2;
			if (num2 < num5)
			{
				do
				{
					if (Paths[num6].StartsWith(DirPath))
					{
						list.Add(Paths[num6]);
					}
					num6++;
				}
				while (num6 < num5);
			}
			List<string> result = ((list.Count <= 0) ? null : list);
			GC.KeepAlive(this);
			return result;
		}
		return null;
	}

	public List<byte[]> GetFilesB(string DirPath)
	{
		List<byte[]> list = null;
		List<string> filesList = GetFilesList(DirPath);
		if (filesList != null)
		{
			filesList.Sort();
			list = new List<byte[]>();
			List<string>.Enumerator enumerator = filesList.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					string current = enumerator.Current;
					byte[] fileContent = Pck.GetFileContent(FileTableIndices[current]);
					list.Add(fileContent);
				}
				while (enumerator.MoveNext());
			}
		}
		GC.KeepAlive(this);
		return list;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool WriteFile(string FilePath, byte[] Content)
	{
		int entryIndex = -1;
		if (TryGetFileIndex(ref FilePath, &entryIndex))
		{
			int num = Pck.WriteFile(entryIndex, Content);
			if (num > -1)
			{
				FileTableIndices[FilePath] = num;
				GC.KeepAlive(this);
				return true;
			}
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool WriteFile(string FilePath, string Content)
	{
		bool result = WriteFile(FilePath, Encoding.UTF8.GetBytes(Content));
		GC.KeepAlive(this);
		return result;
	}

	public void Close()
	{
		Pck?.Close();
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Save([MarshalAs(UnmanagedType.U1)] bool bSetPhysicalSize)
	{
		bool result = Pck.Save(bSetPhysicalSize);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool DetectGame()
	{
		Pck = new PCK_STRUCT(FileName);
		int num = 1;
		do
		{
			Game = (GAMES)num;
			SetKeys();
			int kEY_ = settings.KEY_1;
			PCK_STRUCT pck = Pck;
			long fileTableOffset = pck.MetaData.FileTableOffset;
			fileTableOffset = ((pck.PCK_VERSION == 131075) ? (fileTableOffset ^ kEY_) : ((uint)((int)fileTableOffset ^ kEY_)));
			if (pck.FileSize - fileTableOffset >= 50)
			{
				pck.SetPosition(fileTableOffset);
				int kEY_2 = settings.KEY_1;
				uint num2 = Pck.ReadUInt32() ^ (uint)kEY_2;
				PCK_STRUCT pck2 = Pck;
				int num3 = ((pck2.PCK_VERSION == 131075) ? 276 : 288);
				if (num2 <= (uint)num3)
				{
					int kEY_3 = settings.KEY_2;
					if (num2 == (pck2.ReadUInt32() ^ (uint)kEY_3))
					{
						ref PCK_PROTECTION_SETTINGS reference = ref Pck.settings;
						reference = settings;
						Pck.MetaData.FileTableOffset = fileTableOffset;
						return true;
					}
				}
			}
			num++;
		}
		while (num <= 8);
		return false;
	}

	public void SetKeys()
	{
		PCK_PROTECTION_OPTIONS pCK_PROTECTION_OPTIONS = options;
		if (pCK_PROTECTION_OPTIONS != null && pCK_PROTECTION_OPTIONS.IsProtected && pCK_PROTECTION_OPTIONS.KeysChanged)
		{
			PCK_PROTECTION_SETTINGS pCK_PROTECTION_SETTINGS = new PCK_PROTECTION_SETTINGS(pCK_PROTECTION_OPTIONS.KEY_1, pCK_PROTECTION_OPTIONS.KEY_2);
			settings = pCK_PROTECTION_SETTINGS;
			PCK_PROTECTION_OPTIONS pCK_PROTECTION_OPTIONS2 = options;
			if (pCK_PROTECTION_OPTIONS2.FTO_KEY_Changed)
			{
				settings.FTO_KEY = pCK_PROTECTION_OPTIONS2.FTO_KEY;
			}
			if (pCK_PROTECTION_OPTIONS2.MetaDataShifted)
			{
				settings.MetaDataShift = (ushort)pCK_PROTECTION_OPTIONS2.MetaDataShift;
			}
		}
		else
		{
			PCK_PROTECTION_SETTINGS defaultKeys = GetDefaultKeys(Game);
			settings = defaultKeys;
		}
		GC.KeepAlive(this);
	}

	public static PCK_PROTECTION_SETTINGS GetDefaultKeys(GAMES Game)
	{
		return Game switch
		{
			GAMES.FW => new PCK_PROTECTION_SETTINGS(566434367, 408690725), 
			GAMES.ESO => new PCK_PROTECTION_SETTINGS(-1228069623, 1822409141), 
			GAMES.RWPD => new PCK_PROTECTION_SETTINGS(711164174, 839959661), 
			_ => new PCK_PROTECTION_SETTINGS(-1466731422, -240896429), 
		};
	}

	public unsafe static PCK_PROTECTION_SETTINGS GetDefaultSettings(string FileName, GAMES* Game)
	{
		int num = (int)(*Game);
		if (num > 0)
		{
			return GetDefaultKeys((GAMES)num);
		}
		PCK pCK = new PCK(FileName, GAMES.UNKNOWN_GAME, null);
		pCK.Close();
		*Game = pCK.Game;
		return pCK.settings;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool Protect(string FileName, GAMES Game, PCK_PROTECTION_SETTINGS settings, PCK_PROTECTION_OPTIONS options, Hashtable ExtraFiles, string ClientDir, string CustomFile, string CustomFile2)
	{
		bool result = false;
		PCK pCK = null;
		try
		{
			pCK = new PCK(FileName, Game, null);
			if (!pCK.FileLoaded)
			{
				return false;
			}
			ref PCK_STRUCT pck = ref pCK.Pck;
			bool flag = false;
			if (GetPckProtectionLevel(pck, null, null, &flag) > 0)
			{
				object[] vars = new object[1] { FileName };
				TextStorage.TEXTS.ThrowEcxeptionT(633, vars);
			}
			pck.settings = settings;
			pck.settings.ProtectionLevel = 0;
			if (!pck.OpenWrite())
			{
				return false;
			}
			if (settings.ExtraFilesMask != 0)
			{
				pCK.ExtraFiles = ExtraFiles;
				string serverlistPath = options.ServerlistPath;
				string fileKey = "serverlist";
				pCK.AddExtraFile(fileKey, ClientDir + "userdata\\server\\serverlist.txt", serverlistPath);
				string elementsPath = options.ElementsPath;
				string fileKey2 = "elements";
				pCK.AddExtraFile(fileKey2, ClientDir + "data\\elements.data", elementsPath);
				string gShopPath = options.GShopPath;
				string fileKey3 = "gshop";
				pCK.AddExtraFile(fileKey3, ClientDir + "data\\gshop.data", gShopPath);
				string tasksPath = options.TasksPath;
				string fileKey4 = "tasks";
				pCK.AddExtraFile(fileKey4, ClientDir + "data\\tasks.data", tasksPath);
				string customFilePath = options.CustomFilePath;
				string fileKey5 = "custom_file";
				pCK.AddExtraFile(fileKey5, ClientDir + CustomFile, customFilePath);
				string customFile2Path = options.CustomFile2Path;
				string fileKey6 = "custom_file2";
				pCK.AddExtraFile(fileKey6, ClientDir + CustomFile2, customFile2Path);
				string pathDataPath = options.PathDataPath;
				string fileKey7 = "path";
				pCK.AddExtraFile(fileKey7, ClientDir + "data\\path.data", pathDataPath);
			}
			pck.RandomizeFileTable();
			Application.DoEvents();
			PCK_STRUCT pCK_STRUCT = pck;
			pCK_STRUCT.SetPosition(pCK_STRUCT.MaxFilePosition);
			if (options.TrashBeforeFileTableOffset)
			{
				byte[] bytes = global::RSGlobal.RSGlobal.GenerateTrash(RND.GenerateRnd(10, 1024));
				pck.WriteBytes(bytes);
				PCK_STRUCT pCK_STRUCT2 = pck;
				pCK_STRUCT2.MaxFilePosition = pCK_STRUCT2.Position;
			}
			if (options.RandomizedFileTableAdded)
			{
				pck.WriteFakeFileTables();
			}
			Application.DoEvents();
			PCK_STRUCT pCK_STRUCT3 = pck;
			pCK_STRUCT3.MaxFilePosition = pCK_STRUCT3.Position;
			pck.WriteFileTable(bRandCompression: true);
			Application.DoEvents();
			PCK_STRUCT pCK_STRUCT4 = pck;
			if (pCK_STRUCT4.Position < 3800000000u)
			{
				if (options.RandomizedFileTableAdded)
				{
					pCK_STRUCT4.WriteFakeFileTables();
				}
				Application.DoEvents();
			}
			int fTO_KEY = options.KEY_1;
			if (options.FTO_KEY_Changed)
			{
				fTO_KEY = options.FTO_KEY;
			}
			PCK_STRUCT pCK_STRUCT5 = pck;
			uint angeEncryptionFlag = pCK_STRUCT5.MetaData.AngeEncryptionFlag;
			byte[] angelicaSign = pCK_STRUCT5.MetaData.AngelicaSign;
			if (options.AngelicaSignChanged)
			{
				pCK_STRUCT5.MetaData.AngeEncryptionFlag = 0u;
				pck.MetaData.AngelicaSign = global::RSGlobal.RSGlobal.GenerateTrash(252);
			}
			else
			{
				byte[] angelicaSign2 = RAE.RSGlobal.ToBytesA("Angelica File Package", 252);
				pck.MetaData.AngelicaSign = angelicaSign2;
			}
			PCK_STRUCT pCK_STRUCT6 = pck;
			pCK_STRUCT6.MetaData.XorFileTable(fTO_KEY, pCK_STRUCT6.PCK_VERSION);
			PCK_STRUCT pCK_STRUCT7 = pck;
			pck.WriteBytes(pCK_STRUCT7.MetaData.GetBytes(pCK_STRUCT7.PCK_VERSION));
			PCK_STRUCT pCK_STRUCT8 = pck;
			pCK_STRUCT8.MetaData.XorFileTable(fTO_KEY, pCK_STRUCT8.PCK_VERSION);
			if (options.MetaDataShifted)
			{
				pck.WriteBytes(global::RSGlobal.RSGlobal.GenerateTrash((int)options.MetaDataTrashLen));
			}
			PCK_STRUCT pCK_STRUCT9 = pck;
			pCK_STRUCT9.WriteUInt32((uint)pCK_STRUCT9.EntryCount);
			PCK_STRUCT pCK_STRUCT10 = pck;
			pCK_STRUCT10.WriteUInt32(pCK_STRUCT10.PCK_VERSION);
			PCK_STRUCT pCK_STRUCT11 = pck;
			pCK_STRUCT11.MaxFilePosition = pCK_STRUCT11.Position;
			PCK_STRUCT pCK_STRUCT12 = pck;
			pCK_STRUCT12.FileSize = pCK_STRUCT12.Position;
			pck.fs_pck.Position = 4L;
			PCK_STRUCT pCK_STRUCT13 = pck;
			if (pCK_STRUCT13.FSIG_2 == 0)
			{
				pCK_STRUCT13.bw_pck.Write(pCK_STRUCT13.FileSize);
			}
			else
			{
				pCK_STRUCT13.bw_pck.Write((uint)pCK_STRUCT13.FileSize);
			}
			if (options.TrashInTheEOF)
			{
				PCK_STRUCT pCK_STRUCT14 = pck;
				pCK_STRUCT14.SetPosition(pCK_STRUCT14.MaxFilePosition);
				byte[] bytes2 = global::RSGlobal.RSGlobal.GenerateTrash(RND.GenerateRnd(10240, 102400));
				pck.WriteBytes(bytes2);
				pck.WriteBytes(new byte[128]);
				pck.WriteBytes(RS_PCK_COPYRIGHT);
				pck.WriteBytes(new byte[128]);
				pck.WriteBytes(options.ProjectUnique);
				byte[] bytes3 = new byte[1] { (byte)settings.ProtectionLevel };
				pck.WriteBytes(bytes3);
				ulong fileTableOffset = (ulong)RND.GenerateRnd(1073741823.5, 4294967294.0);
				pck.MetaData.FileTableOffset = (long)fileTableOffset;
				pck.MetaData.AngeEncryptionFlag = angeEncryptionFlag;
				pck.MetaData.AngelicaSign = angelicaSign;
				PCK_STRUCT pCK_STRUCT15 = pck;
				pck.WriteBytes(pCK_STRUCT15.MetaData.GetBytes(pCK_STRUCT15.PCK_VERSION));
				double num = pck.EntryCount;
				int value = (int)RND.GenerateRnd(num / 1.2, num * 1.2);
				pck.WriteUInt32((uint)value);
				PCK_STRUCT pCK_STRUCT16 = pck;
				pCK_STRUCT16.WriteUInt32(pCK_STRUCT16.PCK_VERSION);
			}
			result = true;
		}
		catch (Exception ex)
		{
			if (ex.GetType() == typeof(ApplicationException))
			{
				object[] vars2 = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars2);
			}
			else
			{
				object[] array = new object[3] { FileName, null, null };
				string text;
				if (pCK != null)
				{
					long position = pCK.Pck.Position;
					text = position.ToString();
				}
				else
				{
					text = "[NOT LOADED]";
				}
				array[1] = text;
				array[2] = ex.Message;
				TextStorage.TEXTS.ShowMessage(646, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, array);
			}
			result = false;
		}
		finally
		{
			if (pCK != null && pCK.FileLoaded)
			{
				pCK.Close();
			}
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool UnProtect(string FileName, GAMES Game, PCK_PROTECTION_SETTINGS settings, PCK_PROTECTION_OPTIONS options, [MarshalAs(UnmanagedType.U1)] bool ignoreSignChecking)
	{
		bool result = false;
		PCK pCK = null;
		try
		{
			bool flag = !TextStorage.TEXTS.DontShowExceptions;
			TextStorage.TEXTS.DontShowExceptions = true;
			pCK = new PCK(FileName, Game, options);
			string lastErrorText = CommonStorage.Texts.LastErrorText;
			if (!pCK.FileLoaded)
			{
				pCK = new PCK(FileName, Game, null);
				if (flag)
				{
					TextStorage.TEXTS.DontShowExceptions = false;
				}
				if (!pCK.FileLoaded)
				{
					CommonStorage.Texts.LastErrorText = lastErrorText;
					CommonStorage.Texts.ShowLastError();
					return false;
				}
				if (pCK.Pck.FileSize == pCK.Pck.GetPhysicalSize())
				{
					pCK.Close();
					return true;
				}
			}
			if (flag)
			{
				TextStorage.TEXTS.DontShowExceptions = false;
			}
			PCK_STRUCT pck = pCK.Pck;
			if (!ignoreSignChecking)
			{
				bool flag2 = false;
				int pckProtectionLevel = GetPckProtectionLevel(pck, options.ProjectName, options.ProjectUnique, &flag2);
				if (pckProtectionLevel < 1)
				{
					string text = "Bad sign! Package: " + pck.FileName;
					string caption = "Error";
					MessageBox.Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					pCK.Close();
					return false;
				}
				if (!flag2)
				{
					TextStorage.TEXTS.ShowErrorMessage(632);
					pCK.Close();
					return false;
				}
				if (pckProtectionLevel != settings.ProtectionLevel)
				{
					object[] vars = new object[2] { FileName, pckProtectionLevel };
					TextStorage.TEXTS.ShowMessage(634, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
					pCK.Close();
					return false;
				}
			}
			PCK_PROTECTION_SETTINGS defaultKeys = GetDefaultKeys(Game);
			pck.settings = defaultKeys;
			pck.MetaData.AngeEncryptionFlag = 0u;
			byte[] angelicaSign = RAE.RSGlobal.ToBytesA("Angelica File Package", 252);
			pck.MetaData.AngelicaSign = angelicaSign;
			if (!pck.OpenWrite())
			{
				return false;
			}
			result = pCK.Save(bSetPhysicalSize: true);
			pck.OpenWrite();
		}
		catch (Exception ex)
		{
			if (ex.GetType() == typeof(ApplicationException))
			{
				object[] vars2 = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars2);
			}
			else
			{
				object[] array = new object[3] { FileName, null, null };
				string text2;
				if (pCK != null)
				{
					long position = pCK.Pck.Position;
					text2 = position.ToString();
				}
				else
				{
					text2 = "[NOT LOADED]";
				}
				array[1] = text2;
				array[2] = ex.Message;
				TextStorage.TEXTS.ShowMessage(608, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, array);
			}
			result = false;
		}
		finally
		{
			pCK?.Close();
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsArchiveProtected(string FileName, GAMES Game)
	{
		bool flag = true;
		PCK pCK = null;
		try
		{
			bool flag2 = !TextStorage.TEXTS.DontShowExceptions;
			TextStorage.TEXTS.DontShowExceptions = true;
			pCK = new PCK(FileName, Game, null);
			if (pCK.FileLoaded)
			{
				flag = pCK.Pck.IsProtectionActivated() && flag;
			}
			if (flag2)
			{
				TextStorage.TEXTS.DontShowExceptions = false;
			}
		}
		catch (Exception)
		{
			MessageBox.Show("Error reading archive: " + FileName, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		if (pCK.FileLoaded)
		{
			pCK.Close();
		}
		return flag;
	}

	public unsafe static sbyte GetPckProtectionLevel(PCK_STRUCT Pck, string ProjectName, byte[] projUnique, bool* bProjectAccepted)
	{
		sbyte b = 0;
		int num = (int)((nint)RS_PCK_COPYRIGHT.LongLength + 256);
		long num2 = num + 297;
		if (Pck.FileSize > num2)
		{
			Pck.SetPosition(Pck.GetPhysicalSize() - num2);
			byte[] array = Pck.ReadBytes((uint)num);
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(new byte[128], 0, 128);
			memoryStream.Write(count: RS_PCK_COPYRIGHT.Length, buffer: RS_PCK_COPYRIGHT, offset: 0);
			memoryStream.Write(new byte[128], 0, 128);
			bool flag = RAE.RSGlobal.IsArraysEquals(array, memoryStream.ToArray());
			memoryStream.Close();
			if (flag)
			{
				byte[] array2 = Pck.ReadBytes(16u);
				b = (sbyte)Pck.ReadBytes(1u)[0];
				if (b > 15)
				{
					b -= 15;
					byte[] bytes = Encoding.GetEncoding(1251).GetBytes(ProjectName);
					byte[] array3 = RSMD5._md5.ComputeHash(bytes);
					*bProjectAccepted = RAE.RSGlobal.IsArraysEquals(array3, array2);
				}
				else
				{
					*bProjectAccepted = RAE.RSGlobal.IsArraysEquals(projUnique, array2);
				}
			}
		}
		return b;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool AddFile(string FilePath, string FileNameOnDisk)
	{
		FilePath = FixPath(FilePath);
		if (FileTableIndices.ContainsKey(FilePath))
		{
			RAE.RSGlobal.RemoveArrayElement(ref Pck.FileTable, FileTableIndices[FilePath]);
			FileTableIndices.Remove(FilePath);
			Pck.EntryCount--;
		}
		if (Pck.AddFile(FilePath, File.ReadAllBytes(FileNameOnDisk)))
		{
			FileTableIndices.Add(FilePath, (int)((nint)Pck.FileTable.LongLength - 1));
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool IsFileExist(string FilePath)
	{
		int num = -1;
		return TryGetFileIndex(ref FilePath, &num);
	}

	static PCK()
	{
		string s = "THIS ARCHIVE PROTECTED";
		RS_PCK_COPYRIGHT = Encoding.ASCII.GetBytes(s);
	}
}
