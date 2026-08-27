using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class ClientModifier
{
	public static CommonStorage CStorage;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool PatchTasksLoading(string FileName, GAMES Game, string sVersion, int adding_key)
	{
		bool result = false;
		if (Game <= GAMES.UNKNOWN_GAME)
		{
			TextStorage.TEXTS.ShowErrorMessage(636);
			return false;
		}
		if (!(sVersion == "Auto"))
		{
			_ = sVersion == "Auto";
		}
		RSExeModifier rSExeModifier = new RSExeModifier(FileName);
		if (!rSExeModifier.FileLoaded)
		{
			return false;
		}
		try
		{
			switch (Game)
			{
			case GAMES.PW:
			{
				byte[] pW_TASKS_CHECKING_1_5_ = CLIENT_OFFSETS_MARKERS.PW_TASKS_CHECKING_1_5_3;
				if (rSExeModifier.SeekToMarker(pW_TASKS_CHECKING_1_5_, 0, IsMask: false, 0))
				{
					int value = Convert.ToInt32(Math.Floor(global::RSGlobal.RSGlobal.GetSecretNumber_unmanaged(adding_key, 71)));
					rSExeModifier.bw.Write(GetTasksCheckingInjectionPW(value));
				}
				else
				{
					TextStorage.TEXTS.ThrowEcxeptionT(663, null);
				}
				break;
			}
			case GAMES.JD:
				global::RSGlobal.RSGlobal.ThrowExceptionG("Tasks for the railway must be patched manually!");
				break;
			}
			result = true;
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
				RAE.RSGlobal.ShowHandledException(ex);
			}
			result = false;
		}
		finally
		{
			rSExeModifier.Close();
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool PatchElementsLoading(string FileName, GAMES Game, string sVersion, int adding_key)
	{
		bool result = false;
		if (Game <= GAMES.UNKNOWN_GAME)
		{
			TextStorage.TEXTS.ShowErrorMessage(636);
			return false;
		}
		RSExeModifier rSExeModifier = new RSExeModifier(FileName);
		if (!rSExeModifier.FileLoaded)
		{
			return false;
		}
		try
		{
			if (sVersion == "Auto" || sVersion == "Auto")
			{
				sVersion = null;
			}
			int position;
			byte[] pW_ELEMENTS_COUNT_1_5_3_FULL;
			switch (Game)
			{
			case GAMES.PW:
			{
				byte[] pW_ELEMENTS_SIGNATURE_UNIVERSAL = CLIENT_OFFSETS_MARKERS.PW_ELEMENTS_SIGNATURE_UNIVERSAL;
				if (!rSExeModifier.SeekToMarker(pW_ELEMENTS_SIGNATURE_UNIVERSAL, 0, IsMask: true, 173))
				{
					byte[] pW_ELEMENTS_SIGNATURE_UNIVERSAL_1_5_5_plus = CLIENT_OFFSETS_MARKERS.PW_ELEMENTS_SIGNATURE_UNIVERSAL_1_5_5_plus;
					if (!rSExeModifier.SeekToMarker(pW_ELEMENTS_SIGNATURE_UNIVERSAL_1_5_5_plus, 0, IsMask: true, 173))
					{
						TextStorage.TEXTS.ThrowEcxeptionT(661, null);
						goto IL_0246;
					}
				}
				byte[] buffer2 = new byte[4];
				rSExeModifier.bw.Write(buffer2);
				rSExeModifier.bw.Write((byte)117);
				goto IL_0246;
			}
			case GAMES.JD:
			{
				byte[] jD_ELEMENTS_SIGNATURE_158_ = CLIENT_OFFSETS_MARKERS.JD_ELEMENTS_SIGNATURE_158_1;
				if (rSExeModifier.SeekToMarker(jD_ELEMENTS_SIGNATURE_158_, 0, IsMask: false, 0))
				{
					byte[] buffer3 = new byte[4];
					rSExeModifier.bw.Write(buffer3);
					byte b = rSExeModifier.ReadBytes(1)[0];
					if (b == 15)
					{
						byte[] buffer4 = new byte[2] { 15, 132 };
						rSExeModifier.bw.Write(buffer4);
					}
					else
					{
						rSExeModifier.bw.Write((byte)116);
					}
				}
				else
				{
					byte[] jD_ELEMENTS_SIGNATURE_ = CLIENT_OFFSETS_MARKERS.JD_ELEMENTS_SIGNATURE_150;
					if (rSExeModifier.SeekToMarker(jD_ELEMENTS_SIGNATURE_, 0, IsMask: false, 0))
					{
						byte[] buffer5 = new byte[4];
						rSExeModifier.bw.Write(buffer5);
						rSExeModifier.bw.Write((byte)117);
					}
					else
					{
						TextStorage.TEXTS.ThrowEcxeptionT(661, null);
					}
				}
				break;
			}
			case GAMES.FW:
				{
					byte[] fW_ELEMENTS_SIGNATURE_UNIVERSAL = CLIENT_OFFSETS_MARKERS.FW_ELEMENTS_SIGNATURE_UNIVERSAL;
					if (rSExeModifier.SeekToMarker(fW_ELEMENTS_SIGNATURE_UNIVERSAL, 0, IsMask: true, 173))
					{
						byte[] buffer = new byte[4];
						rSExeModifier.bw.Write(buffer);
						rSExeModifier.bw.Write((byte)117);
					}
					else
					{
						TextStorage.TEXTS.ThrowEcxeptionT(661, null);
					}
					break;
				}
				IL_0246:
				position = (int)rSExeModifier.fs.Position;
				pW_ELEMENTS_COUNT_1_5_3_FULL = CLIENT_OFFSETS_MARKERS.PW_ELEMENTS_COUNT_1_5_3_FULL;
				if (rSExeModifier.SeekToMarker(pW_ELEMENTS_COUNT_1_5_3_FULL, position, IsMask: false, 0))
				{
					rSExeModifier.bw.Write(GetElementsCountInjection(global::RSGlobal.RSGlobal.GetElementsSecretNumber(adding_key, 0)));
					for (int i = 1; i <= 40; i++)
					{
						bool flag = false;
						int num = 0;
						int num2 = 0;
						while (true)
						{
							if (!flag)
							{
								int position2 = (int)rSExeModifier.fs.Position;
								byte[] pW_ELEMENTS_COUNT_NEXT_1_5_ = CLIENT_OFFSETS_MARKERS.PW_ELEMENTS_COUNT_NEXT_1_5_3;
								if (rSExeModifier.SeekToMarker(pW_ELEMENTS_COUNT_NEXT_1_5_, position2, IsMask: false, 0))
								{
									num2 = (int)rSExeModifier.fs.Position;
									long position3 = rSExeModifier.fs.Position + 9;
									rSExeModifier.fs.Position = position3;
									byte[] array = rSExeModifier.ReadBytes(4);
									byte[] array2 = new byte[4] { 139, 68, 36, 16 };
									byte[] array3 = new byte[4] { 137, 68, 228, 16 };
									int num3 = ((RAE.RSGlobal.IsArraysEquals(array2, array) || RAE.RSGlobal.IsArraysEquals(array3, array)) ? 1 : 0);
									flag = (byte)num3 != 0;
									num++;
									if (num <= 5)
									{
										continue;
									}
									if (flag)
									{
										goto IL_03a6;
									}
								}
								object[] vars = new object[1] { 1 };
								TextStorage.TEXTS.ThrowEcxeptionT(658, vars);
								break;
							}
							goto IL_03a6;
							IL_03a6:
							rSExeModifier.fs.Position = num2;
							rSExeModifier.bw.Write(GetElementsCountInjection(global::RSGlobal.RSGlobal.GetElementsSecretNumber(adding_key, i)));
							break;
						}
					}
				}
				else
				{
					object[] vars2 = new object[1] { 0 };
					TextStorage.TEXTS.ThrowEcxeptionT(658, vars2);
				}
				break;
			}
			result = true;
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
				RAE.RSGlobal.ShowHandledException(ex);
			}
			result = false;
		}
		finally
		{
			rSExeModifier.Close();
		}
		return result;
	}

	public static byte[] GetFileTableXorInjectionPW(int FTO_KEY, [MarshalAs(UnmanagedType.U1)] bool bWithEnigmaMarkers, string sVer, int inject_len)
	{
		byte[] array = new byte[10] { 235, 8, 86, 77, 66, 69, 71, 73, 78, 49 };
		byte[] buffer = new byte[10] { 235, 8, 86, 77, 69, 78, 68, 49, 0, 0 };
		MemoryStream memoryStream = new MemoryStream();
		if (bWithEnigmaMarkers)
		{
			memoryStream.Write(array, 0, array.Length);
		}
		memoryStream.WriteByte(104);
		memoryStream.Write(BitConverter.GetBytes(FTO_KEY), 0, 4);
		byte value = (byte)((sVer == "1.3.4" || sVer == "1.4.8 v85") ? 88u : 89u);
		memoryStream.WriteByte(value);
		if (bWithEnigmaMarkers)
		{
			memoryStream.Write(buffer, 0, array.Length);
		}
		byte[] array2 = new byte[inject_len - (int)memoryStream.Length];
		int num = 0;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				array2[num] = 144;
				num++;
			}
			while (num < (nint)array2.LongLength);
		}
		memoryStream.Write(array2, 0, array2.Length);
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ApplyClientPckPatch(string FileName, GAMES Game, string sVersion, PCK_PROTECTION_OPTIONS options, Hashtable ExtraFiles, string CustomFile, string CustomFile2, [MarshalAs(UnmanagedType.U1)] bool bUnprotect)
	{
		if (Game <= GAMES.UNKNOWN_GAME)
		{
			TextStorage.TEXTS.ShowErrorMessage(636);
			return false;
		}
		RSExeModifier rSExeModifier = new RSExeModifier(FileName);
		if (!rSExeModifier.FileLoaded)
		{
			return false;
		}
		bool result = false;
		try
		{
			switch (sVersion)
			{
			case "1.5.5":
				sVersion = "1.5.3";
				break;
			case "Auto":
			case "Авто":
				sVersion = null;
				break;
			}
			if (bUnprotect)
			{
				PCK_PROTECTION_SETTINGS defaultKeys = PCK.GetDefaultKeys(Game);
				options.KEY_1 = defaultKeys.KEY_1;
				options.KEY_2 = defaultKeys.KEY_2;
				options.FTO_KEY = defaultKeys.FTO_KEY;
				options.MetaDataShift = defaultKeys.MetaDataShift;
			}
			if (options.KeysChanged)
			{
				int kEY_ = options.KEY_1;
				if (rSExeModifier.Write(CLIENT_OFFSETS_MARKERS.PCK_KEY1_UNIVERSAL, kEY_))
				{
					int value = options.KEY_2 ^ options.KEY_1;
					rSExeModifier.bw.Write(value);
				}
				else
				{
					TextStorage.TEXTS.ThrowEcxeptionT(637, null);
				}
			}
			string text3;
			int num;
			int num2;
			if (Game == GAMES.PW)
			{
				if (options.MetaDataShifted)
				{
					int value2 = (int)(0 - options.MetaDataShift);
					switch (sVersion)
					{
					case null:
					case "1.5.3":
					case "1.5.5":
					{
						byte[] pW_PCK_METADATA_1_5_ = CLIENT_OFFSETS_MARKERS.PW_PCK_METADATA_1_5_3;
						if (rSExeModifier.SeekToMarker(pW_PCK_METADATA_1_5_, 0, IsMask: false, 0))
						{
							rSExeModifier.bw.Write(value2);
							break;
						}
						goto default;
					}
					default:
						if (sVersion == null || sVersion == "1.4.8 v85")
						{
							byte[] pW_PCK_METADATA_1_4_8_v = CLIENT_OFFSETS_MARKERS.PW_PCK_METADATA_1_4_8_v85;
							if (rSExeModifier.SeekToMarker(pW_PCK_METADATA_1_4_8_v, 0, IsMask: false, 0))
							{
								rSExeModifier.bw.Write(value2);
								break;
							}
						}
						if (sVersion == null || sVersion == "1.5.1")
						{
							byte[] pW_PCK_METADATA_1_5_2 = CLIENT_OFFSETS_MARKERS.PW_PCK_METADATA_1_5_1;
							if (rSExeModifier.SeekToMarker(pW_PCK_METADATA_1_5_2, 0, IsMask: false, 0))
							{
								rSExeModifier.bw.Write(value2);
								break;
							}
						}
						if (sVersion == null || sVersion == "1.3.4")
						{
							byte[] pW_PCK_METADATA_1_3_ = CLIENT_OFFSETS_MARKERS.PW_PCK_METADATA_1_3_4;
							if (rSExeModifier.SeekToMarker(pW_PCK_METADATA_1_3_, 0, IsMask: false, 0))
							{
								rSExeModifier.bw.Write(value2);
								break;
							}
						}
						if (sVersion == null || sVersion == "1.3.4-2")
						{
							byte[] pW_PCK_METADATA_1_3_4_ = CLIENT_OFFSETS_MARKERS.PW_PCK_METADATA_1_3_4_2;
							if (rSExeModifier.SeekToMarker(pW_PCK_METADATA_1_3_4_, 0, IsMask: false, 0))
							{
								rSExeModifier.bw.Write(value2);
								break;
							}
						}
						if (sVersion == null || sVersion == "1.4.5 v69")
						{
							byte[] pW_PCK_METADATA_1_4_5_v = CLIENT_OFFSETS_MARKERS.PW_PCK_METADATA_1_4_5_v69;
							if (rSExeModifier.SeekToMarker(pW_PCK_METADATA_1_4_5_v, 0, IsMask: false, 0))
							{
								rSExeModifier.bw.Write(value2);
								break;
							}
						}
						TextStorage.TEXTS.ThrowEcxeptionT(638, null);
						break;
					}
				}
				if (options.FTO_KEY_Changed)
				{
					if (sVersion == "1.3.4-2")
					{
						global::RSGlobal.RSGlobal.ThrowExceptionG("Level 5+ is not supported for a client version 1.3.4-2");
					}
					string text = ".restore";
					string text2 = "\\";
					text3 = string.Concat(string.Concat(Path.GetDirectoryName(FileName) + text2, Path.GetFileNameWithoutExtension(FileName)), text);
					num = 0;
					if (File.Exists(text3) && new FileInfo(text3).Length > 70)
					{
						FileStream fileStream = File.OpenRead(text3);
						BinaryReader binaryReader = new BinaryReader(fileStream);
						fileStream.Position = 8L;
						long position = binaryReader.ReadInt32();
						rSExeModifier.fs.Position = position;
						num = binaryReader.ReadInt32();
						if (bUnprotect)
						{
							byte[] buffer = binaryReader.ReadBytes(num);
							rSExeModifier.bw.Write(buffer);
						}
						binaryReader.Close();
						fileStream.Close();
						goto IL_08b1;
					}
					switch (sVersion)
					{
					case null:
					case "1.5.1":
					case "1.5.3":
					case "1.5.5":
						break;
					default:
						goto IL_05de;
					}
					byte[] pW_FILETABLE_1_5_3_Plus = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_5_3_Plus;
					if (!rSExeModifier.SeekToMarker(pW_FILETABLE_1_5_3_Plus, 0, IsMask: false, 0))
					{
						goto IL_05de;
					}
					num = 103;
					num2 = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_5_3_Plus.Length;
					sVersion = "1.5.3";
					goto IL_0554;
				}
			}
			else
			{
				switch (Game)
				{
				case GAMES.JD:
					if (options.MetaDataShifted)
					{
						int value4 = (int)(0 - options.MetaDataShift);
						byte[] jD_PCK_METADATA_ = CLIENT_OFFSETS_MARKERS.JD_PCK_METADATA_422;
						if (rSExeModifier.SeekToMarker(jD_PCK_METADATA_, 0, IsMask: false, 0))
						{
							rSExeModifier.bw.Write(value4);
						}
						else
						{
							TextStorage.TEXTS.ThrowEcxeptionT(638, null);
						}
					}
					break;
				case GAMES.FW:
					if (options.MetaDataShifted)
					{
						int value3 = (int)(0 - options.MetaDataShift);
						byte[] fW_PCK_METADATA = CLIENT_OFFSETS_MARKERS.FW_PCK_METADATA;
						if (rSExeModifier.SeekToMarker(fW_PCK_METADATA, 0, IsMask: false, 0))
						{
							rSExeModifier.bw.Write(value3);
						}
						else
						{
							TextStorage.TEXTS.ThrowEcxeptionT(638, null);
						}
					}
					break;
				}
			}
			goto IL_0cdd;
			IL_06cf:
			string gShopPath = options.GShopPath;
			if (gShopPath != null)
			{
				string newValue = "Data\\gshop.data";
				string text4 = "\\";
				if (!rSExeModifier.ReplaceASCII(string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["gshop"]) + text4, gShopPath), newValue))
				{
					object[] vars = new object[1] { "gshop" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars);
				}
			}
			string customFilePath = options.CustomFilePath;
			if (customFilePath != null)
			{
				string text5 = "\\";
				if (!rSExeModifier.ReplaceASCII(string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["custom_file"]) + text5, customFilePath), CustomFile))
				{
					object[] vars2 = new object[1] { CustomFile };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars2);
				}
			}
			string customFile2Path = options.CustomFile2Path;
			if (customFile2Path != null)
			{
				string text6 = "\\";
				if (!rSExeModifier.ReplaceASCII(string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["custom_file2"]) + text6, customFile2Path), CustomFile2))
				{
					object[] vars3 = new object[1] { CustomFile2 };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars3);
				}
			}
			string pathDataPath = options.PathDataPath;
			if (pathDataPath != null)
			{
				string newValue2 = "data\\path.data";
				string text7 = "\\";
				if (!rSExeModifier.ReplaceASCII(string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["path"]) + text7, pathDataPath), newValue2))
				{
					object[] vars4 = new object[1] { "path" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars4);
				}
			}
			goto IL_0cd8;
			IL_0cdd:
			if (bUnprotect)
			{
				goto IL_06cf;
			}
			goto IL_08f6;
			IL_0cd8:
			result = true;
			goto end_IL_0044;
			IL_0554:
			long position2 = rSExeModifier.fs.Position - (num2 + num);
			rSExeModifier.fs.Position = position2;
			FileStream fileStream2 = File.OpenWrite(text3);
			BinaryWriter binaryWriter = new BinaryWriter(fileStream2);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write((int)rSExeModifier.fs.Position);
			binaryWriter.Write(num);
			binaryWriter.Write(rSExeModifier.ReadBytes(num));
			binaryWriter.Close();
			fileStream2.Close();
			goto IL_08b1;
			IL_08b1:
			if (num <= 0)
			{
				goto IL_0cdd;
			}
			if (bUnprotect)
			{
				goto IL_06cf;
			}
			rSExeModifier.bw.Write(GetFileTableXorInjectionPW(options.FTO_KEY, options.IsEnigmaEnabled, sVersion, num));
			goto IL_08f6;
			IL_08f6:
			string serverlistPath = options.ServerlistPath;
			if (serverlistPath != null)
			{
				string text8 = "\\";
				string oldValue = "userdata\\server\\serverlist.txt";
				if (!rSExeModifier.ReplaceASCII(oldValue, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["serverlist"]) + text8, serverlistPath)))
				{
					object[] vars5 = new object[1] { "serverlist" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars5);
				}
				if (Game == GAMES.PW && !sVersion.StartsWith("1.3.4"))
				{
					string serverlistPath2 = options.ServerlistPath;
					string text9 = "\\";
					string oldValue2 = "..\\patcher\\server\\serverlist.txt";
					if (!rSExeModifier.ReplaceASCII(oldValue2, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["serverlist"]) + text9, serverlistPath2)))
					{
						object[] vars6 = new object[1] { "serverlist (patcher)" };
						TextStorage.TEXTS.ThrowEcxeptionT(643, vars6);
					}
				}
			}
			string gShopPath2 = options.GShopPath;
			if (gShopPath2 != null)
			{
				string text10 = "\\";
				string oldValue3 = "Data\\gshop.data";
				if (!rSExeModifier.ReplaceASCII(oldValue3, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["gshop"]) + text10, gShopPath2)))
				{
					object[] vars7 = new object[1] { "gshop" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars7);
				}
			}
			string customFilePath2 = options.CustomFilePath;
			if (customFilePath2 != null)
			{
				string text11 = "\\";
				if (!rSExeModifier.ReplaceASCII(CustomFile, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["custom_file"]) + text11, customFilePath2)))
				{
					object[] vars8 = new object[1] { CustomFile };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars8);
				}
			}
			string customFile2Path2 = options.CustomFile2Path;
			if (customFile2Path2 != null)
			{
				string text12 = "\\";
				if (!rSExeModifier.ReplaceASCII(CustomFile2, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["custom_file2"]) + text12, customFile2Path2)))
				{
					object[] vars9 = new object[1] { CustomFile2 };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars9);
				}
			}
			string pathDataPath2 = options.PathDataPath;
			if (pathDataPath2 != null)
			{
				string text13 = "\\";
				string oldValue4 = "data\\path.data";
				if (!rSExeModifier.ReplaceASCII(oldValue4, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["path"]) + text13, pathDataPath2)))
				{
					object[] vars10 = new object[1] { "path" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars10);
				}
			}
			string elementsPath = options.ElementsPath;
			if (elementsPath != null)
			{
				string text14 = "\\";
				string oldValue5 = "data\\elements.data";
				if (!rSExeModifier.ReplaceASCII(oldValue5, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["elements"]) + text14, elementsPath)))
				{
					object[] vars11 = new object[1] { "elements" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars11);
				}
			}
			string tasksPath = options.TasksPath;
			if (tasksPath != null)
			{
				string text15 = "\\";
				string oldValue6 = "data\\tasks.data";
				if (!rSExeModifier.ReplaceASCII(oldValue6, string.Concat(global::RSGlobal.RSGlobal.GetFileBaseName((string)ExtraFiles["tasks"]) + text15, tasksPath)))
				{
					object[] vars12 = new object[1] { "tasks" };
					TextStorage.TEXTS.ThrowEcxeptionT(643, vars12);
				}
			}
			goto IL_0cd8;
			IL_05de:
			if (sVersion == null || sVersion == "1.3.4")
			{
				byte[] pW_FILETABLE_1_3_ = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_3_4;
				if (rSExeModifier.SeekToMarker(pW_FILETABLE_1_3_, 0, IsMask: false, 0))
				{
					num = 69;
					num2 = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_3_4.Length;
					sVersion = "1.3.4";
					goto IL_0554;
				}
			}
			if (sVersion == null || sVersion == "1.4.5 v69")
			{
				byte[] pW_FILETABLE_1_4_5_v = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_4_5_v69;
				if (rSExeModifier.SeekToMarker(pW_FILETABLE_1_4_5_v, 0, IsMask: false, 0))
				{
					num = 74;
					num2 = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_4_5_v69.Length;
					sVersion = "1.4.5 v69";
					goto IL_0554;
				}
			}
			if (sVersion == null || sVersion == "1.4.8 v85")
			{
				byte[] pW_FILETABLE_1_4_8_v = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_4_8_v85;
				if (rSExeModifier.SeekToMarker(pW_FILETABLE_1_4_8_v, 0, IsMask: false, 0))
				{
					num = 77;
					num2 = CLIENT_OFFSETS_MARKERS.PW_FILETABLE_1_4_8_v85.Length;
					goto IL_0554;
				}
			}
			TextStorage.TEXTS.ThrowEcxeptionT(639, null);
			goto IL_0cdd;
			end_IL_0044:;
		}
		catch (Exception ex)
		{
			if (ex.GetType() == typeof(ApplicationException))
			{
				object[] vars13 = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars13);
			}
			else
			{
				RAE.RSGlobal.ShowHandledException(ex);
			}
			result = false;
		}
		finally
		{
			rSExeModifier.Close();
		}
		return result;
	}

	public static PROTECTION_STATUS GetClientProtectionStatus(string FileName, GAMES Game, string sVersion)
	{
		if (Game <= GAMES.UNKNOWN_GAME)
		{
			return PROTECTION_STATUS.AVAILABLE;
		}
		RSExeModifier rSExeModifier = new RSExeModifier(FileName);
		if (!rSExeModifier.FileLoaded)
		{
			return PROTECTION_STATUS.AVAILABLE;
		}
		PROTECTION_STATUS result = PROTECTION_STATUS.AVAILABLE;
		try
		{
			if (sVersion == "Auto" || sVersion == "Auto")
			{
				sVersion = null;
			}
			PCK_PROTECTION_OPTIONS pCK_PROTECTION_OPTIONS = new PCK_PROTECTION_OPTIONS(PCK.GetDefaultKeys(Game), null);
			if (Game == GAMES.PW)
			{
				byte[] pCK_KEY1_UNIVERSAL = CLIENT_OFFSETS_MARKERS.PCK_KEY1_UNIVERSAL;
				if (rSExeModifier.SeekToMarker(pCK_KEY1_UNIVERSAL, 0, IsMask: false, 0))
				{
					int num = 0;
					num = BitConverter.ToInt32(rSExeModifier.ReadBytes(4), 0);
					result = ((num != pCK_PROTECTION_OPTIONS.KEY_1 && num != 9096951) ? PROTECTION_STATUS.PROTECTED : PROTECTION_STATUS.UNPROTECTED);
				}
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			rSExeModifier.Close();
		}
		return result;
	}

	private static byte[] GetTasksCheckingInjectionPW(int value)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(new byte[3] { 131, 196, 16 });
		binaryWriter.Write(new byte[4] { 139, 68, 36, 32 });
		binaryWriter.Write((byte)5);
		binaryWriter.Write(BitConverter.GetBytes(value));
		binaryWriter.Write(new byte[4] { 137, 68, 228, 32 });
		byte[] array = new byte[39 - (int)memoryStream.Length];
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				array[num] = 144;
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		memoryStream.Write(array, 0, array.Length);
		binaryWriter.Close();
		memoryStream.Close();
		return memoryStream.ToArray();
	}

	private static byte[] GetElementsCountInjection(int value)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(new byte[4] { 139, 68, 36, 16 });
		binaryWriter.Write((byte)5);
		binaryWriter.Write(BitConverter.GetBytes(value));
		binaryWriter.Write(new byte[4] { 137, 68, 228, 16 });
		binaryWriter.Close();
		memoryStream.Close();
		return memoryStream.ToArray();
	}
}
