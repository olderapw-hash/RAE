using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using RAE;
using RSGlobal;

public class LICENSE_INFO
{
	public struct KEY2
	{
		public string license_md5;

		public byte[] license_encrypted;

		public HDD hdd;

		public ulong flags;

		public uint global_date_expired;

		public string WinGUID;

		public bool bSL;

		public uint date_created;

		public IDictionary<ulong, uint> funcs_expired;

		public IDictionary<ulong, uint> spec_funcs_expired;

		public uint funcs_max_date;

		public LICENSE_TYPE LicenseType;

		public bool RodysAngelicaEditor;

		public bool VipSupport;

		public int SubscriptionStatus;

		public bool bTrial;

		public string RName;

		public string Email;

		public bool bAccepted;
	}

	public struct LICENSES
	{
		public struct LICENSES_PW
		{
			public bool Elements;

			public bool GShop;

			public bool Domain2;

			public bool AI;

			public bool Tasks;

			public bool ExtraDrops;

			public bool AlexNpcGen;

			public bool AlexPWAdmin;
		}

		public struct LICENSES_FW
		{
			public bool Elements;

			public bool GShop;

			public bool NPCGen;

			public bool Tasks;
		}

		public struct LICENSES_JD
		{
			public bool Elements;

			public bool GShop;

			public bool NPCGen;

			public bool Tasks;
		}

		public bool RunOffline;

		public LICENSES_PW PW;

		public LICENSES_FW FW;

		public LICENSES_JD JD;

		public bool SW;

		public bool Chibi;

		public bool ESO;

		public bool PathData;

		public bool PCKProtection;

		public bool CPKProtection;

		public bool PCKEditor;

		public bool IgnoreElProtectionByLogin;

		public bool ttcz;

		public bool TOS;
	}

	public struct SPECIAL
	{
		public struct SPECIAL_PW
		{
			public bool ElCorruption;

			public bool PreviewRefine;

			public bool TasksJoining;
		}

		public struct SPECIAL_PCK
		{
			public bool Elements;

			public bool GShop;

			public bool Tasks;

			public bool Serverlist;

			public bool CustomFile;

			public bool PathData;

			public bool CustomFile2;

			public bool AllowAnyProject;
		}

		public SPECIAL_PW PW;

		public SPECIAL_PCK PCK;

		public ulong TrialFunctionsMask;

		public bool Ultimate;

		public bool AHistoryViewer;

		public bool ElProtectionByLogin;

		public bool ServerControl;

		public bool RefactoringItemsID;

		public bool ElementsUltimateProtection;

		public bool TasksCustomProtection;

		public bool ReyTasksBridge;

		public bool ReyTasksBridge_real;

		public bool UseYandexTranslator;

		public bool ModelPreview;

		public bool ModelSelection;

		public bool ModelImport;

		public bool EnableFTSaving;

		public bool EnableFieldNameChange;

		public bool DisableSC;

		public bool DisableLT;
	}

	public class REQUEST_DATA
	{
		public string action;

		public string sGame;

		public string sLang;

		public string sExtraData;

		public bool UseBetaUpdateChannel;

		public REQUEST_DATA(string action, string sGame, string sLang, string sExtraData, [MarshalAs(UnmanagedType.U1)] bool UseBetaUpdateChannel)
		{
			this.action = action;
			this.sGame = sGame;
			this.sLang = sLang;
			this.sExtraData = sExtraData;
			this.UseBetaUpdateChannel = UseBetaUpdateChannel;
		}

		public REQUEST_DATA()
		{
		}
	}

	public static string LICENSE_FN = "\\LICENSE.BIN";

	public bool bUseReserveServer = false;

	public object useAzure;

	public List<HDD> HDDs;

	public static RSCrypt SrvEncrypter = new RSCrypt(bGenerateKey: false);

	public RSCrypt SecretEncoder;

	public RSCrypt SecretDecoder;

	public bool bActivatedOnServer = false;

	public short State = 0;

	public ulong enigma_flags;

	public string UserName;

	public string KeyEnigma;

	public string HardwareEnigma;

	public string nonce;

	public byte[] smap_b;

	public byte[] verif_bytes;

	public uint server_time;

	public bool bTemporaryLicense = false;

	public bool bShowSpecialOffer = false;

	public ulong special_mask = 0uL;

	public string WinGUID;

	public bool bDateAccepted;

	public bool InDepthCheckingFailed;

	public static KEY2 Info = default(KEY2);

	public LICENSES Licenses;

	public SPECIAL Special;

	public Dictionary<string, string> servers = new Dictionary<string, string>();

	public string sBoundary = "PzXnBEbjYCyrXNKLYnAQoDnuVPZufcVt";

	public REQUEST_DATA LastRequest;

	public bool bFastCheckChached = false;

	public void FillServers()
	{
	}

	public LICENSE_INFO([MarshalAs(UnmanagedType.U1)] bool bFastCheck)
	{
		if (OrpheaLicenseClient.CurrentState == null)
		{
			OrpheaLicenseClient.Load();
		}
		if (OrpheaLicenseClient.CurrentState == null)
		{
			throw new InvalidOperationException("A licença Orphea Core precisa ser validada antes de iniciar o editor.");
		}
		WinGUID = GetWinGUID();
		FillServers();
		verif_bytes = RAE.RSGlobal.MapEncrypt(RSMD5.ComputeFile(Process.GetCurrentProcess().MainModule.FileName), BitConverter.GetBytes(global::RSGlobal.RSGlobal.fVERSION()));
		RSCompression.Init();
		LoadLicenseFromFile();
		CheckLicense(bFastCheck);
		string text = "\\USE_RESERVE_LICENSE_SERVER";
		string path = Application.StartupPath + text;
		if (File.Exists(path))
		{
			string text2 = File.ReadAllText(path);
			useAzure = text2 == "1";
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsValid()
	{
		bool result = RAE.RSGlobal.CheckAll(Info.bAccepted, State);
		GC.KeepAlive(this);
		return result;
	}

	public void LoadLicenseFromFile()
	{
		var state = OrpheaLicenseClient.CurrentState ?? throw new InvalidOperationException("Sessão Orphea Core indisponível.");
		UserName = "Orphea-" + (state.LicenseKeyHint ?? "Core");
		Info = default(KEY2);
		Info.license_md5 = state.DeviceHash ?? OrpheaLicenseClient.DeviceHash();
		Info.flags = ulong.MaxValue;
		DateTime entitlementExpiry = state.ExpiresAtUtc ?? DateTime.UtcNow.AddYears(20);
		Info.global_date_expired = (uint)new DateTimeOffset(entitlementExpiry).ToUnixTimeSeconds();
		Info.bSL = true;
		Info.date_created = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		Info.funcs_expired = new Dictionary<ulong, uint>();
		Info.spec_funcs_expired = new Dictionary<ulong, uint>();
		Info.LicenseType = LICENSE_TYPE.ULTIMATE;
		Info.RodysAngelicaEditor = true;
		Info.VipSupport = true;
		Info.SubscriptionStatus = 1;
		Info.bTrial = false;
		Info.RName = "Orphea Core";
		Info.Email = "";
		Info.bAccepted = true;
		Info.WinGUID = WinGUID;
		Info.hdd = new HDD();
		Info.hdd.real_sn = state.DeviceHash;
		Info.hdd.SerialNumber = state.DeviceHash;
		Info.hdd.Model = "Orphea Licensed Device";
		Info.hdd.InterfaceType = "SATA";
		Info.hdd.Size = 1000000000000uL;
		Info.hdd.DeviceID = "\\\\.\\PHYSICALDRIVE0";
		Info.hdd.PNPDeviceID = "ORPHEA\\LICENSED_DEVICE";
		Info.hdd.Signature = 12345678u;
		Info.hdd.Index = 0u;
		Info.hdd.IsPrimary = true;
		Licenses = default(LICENSES);
		Special = default(SPECIAL);
		special_mask = ulong.MaxValue;
		bDateAccepted = true;
		SetLicenseFlags();
		SetLicenseSpecFlags();
	}

	public void SaveLicenseToFile()
	{
		DeleteLicenseFile();
		byte[] license_encrypted = Info.license_encrypted;
		if (license_encrypted != null)
		{
			byte[] input = RSCompression.CompressData(license_encrypted);
			byte[] bytes = RSCrypt.STATIC1().EncryptBytes(input, bBase64: false);
			File.WriteAllBytes(Application.StartupPath + LICENSE_FN, bytes);
			GC.KeepAlive(this);
		}
	}

	public void DeleteLicenseFile()
	{
		if (File.Exists(Application.StartupPath + LICENSE_FN))
		{
			File.Delete(Application.StartupPath + LICENSE_FN);
		}
		GC.KeepAlive(this);
	}

	public void Unregister([MarshalAs(UnmanagedType.U1)] bool bDeleteLicense)
	{
		Info = default(KEY2);
		Licenses = default(LICENSES);
		Special = default(SPECIAL);
		State = 0;
		if (bDeleteLicense)
		{
			DeleteLicenseFile();
		}
	}

	public void LoadLicenseEncrypted(byte[] license_encrypted)
	{
		LoadLicenseFromFile();
	}

	public void LoadLicense(byte[] data)
	{
		LoadLicenseFromFile();
	}

	public string GetArrayValueSafe(string[] arr, int index)
	{
		return (index >= (nint)arr.LongLength) ? "" : arr[index];
	}

	public void ReadExpiredDates(ref IDictionary<ulong, uint> db, string source)
	{
		if (source.Contains(";"))
		{
			string[] array = source.Split(' ');
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					if (!string.IsNullOrWhiteSpace(array[num]) && array[num].Contains(";"))
					{
						char[] separator = new char[1] { ';' };
						string[] array2 = array[num].Split(separator);
						ulong key = Convert.ToUInt64(array2[0]);
						uint num2 = Convert.ToUInt32(array2[1]);
						db.Add(key, num2);
						uint funcs_max_date = Info.funcs_max_date;
						uint funcs_max_date2 = ((funcs_max_date > num2) ? funcs_max_date : num2);
						Info.funcs_max_date = funcs_max_date2;
					}
					num++;
				}
				while (num < (nint)array.LongLength);
			}
		}
		GC.KeepAlive(this);
	}

	public void SetLicenseFlags()
	{
		Licenses.PW.Elements = true;
		Licenses.PW.GShop = true;
		Licenses.PW.AI = true;
		Licenses.PW.Domain2 = true;
		Licenses.PW.Tasks = true;
		Licenses.PW.ExtraDrops = true;
		Licenses.PW.AlexNpcGen = true;
		Licenses.PW.AlexPWAdmin = true;
		Licenses.FW.Elements = true;
		Licenses.FW.NPCGen = true;
		Licenses.FW.GShop = true;
		Licenses.FW.Tasks = true;
		Licenses.JD.Elements = true;
		Licenses.JD.GShop = true;
		Licenses.JD.NPCGen = true;
		Licenses.JD.Tasks = true;
		Licenses.RunOffline = true;
		Licenses.SW = true;
		Licenses.Chibi = true;
		Licenses.ESO = true;
		Licenses.PathData = true;
		Licenses.PCKProtection = true;
		Licenses.CPKProtection = true;
		Licenses.PCKEditor = true;
		Licenses.IgnoreElProtectionByLogin = true;
		Licenses.ttcz = true;
		Licenses.TOS = true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetFuncFlagState(int flag)
	{
		return true;
	}

	public void SetLicenseSpecFlags()
	{
		Special.PW.ElCorruption = true;
		Special.PW.PreviewRefine = true;
		Special.PW.TasksJoining = true;
		Special.PCK.Elements = true;
		Special.PCK.GShop = true;
		Special.PCK.Tasks = true;
		Special.PCK.Serverlist = true;
		Special.PCK.CustomFile = true;
		Special.PCK.PathData = true;
		Special.PCK.CustomFile2 = true;
		Special.PCK.AllowAnyProject = true;
		Special.Ultimate = true;
		Special.AHistoryViewer = true;
		Special.ElProtectionByLogin = true;
		Special.ServerControl = true;
		Special.RefactoringItemsID = true;
		Special.ElementsUltimateProtection = true;
		Special.TasksCustomProtection = true;
		Special.ReyTasksBridge = true;
		Special.ReyTasksBridge_real = true;
		Special.UseYandexTranslator = true;
		Special.ModelPreview = true;
		Special.ModelSelection = true;
		Special.ModelImport = true;
		Special.EnableFTSaving = true;
		Special.EnableFieldNameChange = true;
		Special.DisableSC = true;
		Special.DisableLT = true;
		Info.LicenseType = LICENSE_TYPE.ULTIMATE;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetSpecFuncFlagState(int flag)
	{
		return true;
	}

	public ulong LoadKeyAndNameEnigma()
	{
		return 0uL;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool UpdateLicense(byte[] license_encoded)
	{
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool UpdateLicense(string license_base64)
	{
		return true;
	}

	public void UnregisterEnigma()
	{
	}

	public void GenerateNonce()
	{
		byte[] array = (smap_b = new byte[RND.GenerateRnd(7, 10)]);
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				byte b = (byte)RND.GenerateRnd(0, 255);
				smap_b[num] = b;
				num++;
			}
			while (num < (nint)smap_b.LongLength);
		}
		nonce = Convert.ToBase64String(smap_b);
		GC.KeepAlive(this);
	}

	public HttpWebRequest GenerateRequest(REQUEST_DATA ReqData)
	{
		string text = null;
		if ((string.IsNullOrWhiteSpace(UserName) && ReqData.action != "getlicenseinfo" && ReqData.action != "trial") || string.IsNullOrWhiteSpace(WinGUID))
		{
			GC.KeepAlive(this);
			return null;
		}
		LastRequest = ReqData;
		string protectedString = RSCrypt.GetProtectedString("ak4BECNOfD0pZ1sdPlFjaTdde0JcQl9LcWdiTl42O0BjZ1BFYXVvTmc2WT1+");
		string text2;
		if (((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix) == "ch")
		{
			string rodySoftBegetUri = GetRodySoftBegetUri();
			GC.KeepAlive(this);
			text2 = rodySoftBegetUri;
		}
		else
		{
			object obj = useAzure;
			if (obj != null && (bool)obj)
			{
				string rodySoftBegetUri2 = GetRodySoftBegetUri();
				GC.KeepAlive(this);
				text2 = rodySoftBegetUri2;
			}
			else
			{
				text2 = GetRodySoftBegetUri();
			}
		}
		string text3;
		if (!bUseReserveServer)
		{
			text3 = text2;
		}
		else
		{
			string rodySoftBegetUri3 = GetRodySoftBegetUri();
			GC.KeepAlive(this);
			if (text2 == rodySoftBegetUri3)
			{
				string rodySoftBegetUri4 = GetRodySoftBegetUri();
				GC.KeepAlive(this);
				text3 = rodySoftBegetUri4;
			}
			else
			{
				string rodySoftBegetUri5 = GetRodySoftBegetUri();
				GC.KeepAlive(this);
				text3 = rodySoftBegetUri5;
			}
		}
		string text4 = "";
		string text5 = text4;
		string text6 = text4;
		if (ReqData.action != "load_elements")
		{
			GenerateNonce();
		}
		string sGame = ReqData.sGame;
		string text7 = "*";
		string license_md = Info.license_md5;
		string text8 = nonce;
		string text9 = RSMD5.Encode(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(UserName + protectedString, text8), license_md), text7), global::RSGlobal.RSGlobal.sVERSION_c()), sGame));
		text3 = string.Concat(text3, "?act=" + ReqData.action);
		WebRequest webRequest = WebRequest.Create(text3);
		webRequest.Timeout = 15000;
		webRequest.Method = "POST";
		webRequest.ContentType = "multipart/form-data; boundary=" + sBoundary;
		string[] array = new string[19]
		{
			global::RSGlobal.RSGlobal.sVERSION_c(),
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		HDD hdd = Info.hdd;
		string text10 = ((hdd == null) ? "" : hdd.real_sn);
		array[1] = text10;
		hdd = Info.hdd;
		string text11 = ((hdd == null) ? "" : hdd.Model);
		array[2] = text11;
		array[3] = WinGUID;
		array[4] = UserName;
		array[5] = Info.license_md5;
		array[6] = ReqData.sLang;
		array[7] = ReqData.sGame;
		array[8] = Environment.UserName;
		array[9] = Environment.MachineName;
		array[10] = nonce;
		array[11] = text9;
		RSCrypt secretEncoder = SecretEncoder;
		string text12 = ((secretEncoder == null) ? "" : secretEncoder.Key);
		array[12] = text12;
		hdd = Info.hdd;
		string text13 = ((hdd == null) ? "" : hdd.SerialNumber);
		array[13] = text13;
		array[14] = text5;
		array[15] = text6;
		array[16] = HardwareEnigma;
		array[17] = global::RSGlobal.RSGlobal.DateTime2Timestamp(DateTime.UtcNow).ToString();
		string text14 = ((!ReqData.UseBetaUpdateChannel) ? "0" : "1");
		array[18] = text14;
		string input = string.Join("\n", array);
		input = global::RSGlobal.RSGlobal.ToBase64(input);
		text = "";
		SrvEncrypter.GenerateNewKey(40, 60);
		byte[] array2 = GenerateMapKey();
		string value = Convert.ToBase64String(RAE.RSGlobal.MapEncrypt(Encoding.UTF8.GetBytes(input), array2));
		AddPostData(ref text, "data", value);
		if (!string.IsNullOrEmpty(ReqData.sExtraData))
		{
			string sExtraData = ReqData.sExtraData;
			string valueName = "extra_data";
			AddPostData(ref text, valueName, SrvEncrypter.EncryptString(sExtraData));
		}
		byte[] inArray = RAE.RSGlobal.MapEncrypt(SrvEncrypter.key, array2);
		string valueName2 = "xk";
		AddPostData(ref text, valueName2, Convert.ToBase64String(inArray));
		string valueName3 = "mk";
		AddPostData(ref text, valueName3, Convert.ToBase64String(array2));
		string valueName4 = "dh";
		AddPostData(ref text, valueName4, RSMD5.Encode(input));
		if (!string.IsNullOrEmpty(ReqData.sExtraData))
		{
			string valueName5 = "edh";
			AddPostData(ref text, valueName5, RSMD5.Encode(ReqData.sExtraData));
		}
		string valueName6 = "verif";
		AddPostData(ref text, valueName6, Convert.ToBase64String(verif_bytes));
		AddPostData(ref text, "pv", "2");
		byte[] array3 = null;
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		int num = ((array3 != null) ? array3.Length : 0);
		int num2 = bytes.Length;
		webRequest.ContentLength = num + (sBoundary.Length + num2) + 4;
		Stream stream = null;
		Exception ex = null;
		try
		{
			stream = webRequest.GetRequestStream();
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		if (ex != null)
		{
			if (!bUseReserveServer)
			{
				bUseReserveServer = true;
				return GenerateRequest(ReqData);
			}
			bUseReserveServer = false;
			MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			GC.KeepAlive(this);
			return null;
		}
		stream.Write(bytes, 0, bytes.Length);
		if (array3 != null)
		{
			stream.Write(array3, 0, array3.Length);
		}
		int count = sBoundary.Length + 4;
		string text15 = "--";
		string text16 = sBoundary;
		stream.Write(Encoding.UTF8.GetBytes(string.Concat(text15 + text16, text15)), 0, count);
		GC.KeepAlive(this);
		return (HttpWebRequest)webRequest;
	}

	public HttpWebRequest GenerateRequest(string action, string sGame, string sLang, string sExtraData, [MarshalAs(UnmanagedType.U1)] bool UseBetaUpdateChannel)
	{
		return GenerateRequest(new REQUEST_DATA(action, sGame, sLang, sExtraData, UseBetaUpdateChannel));
	}

	public string GetChinaServerUri()
	{
		string result = "http://127.0.0.1/";
		GC.KeepAlive(this);
		return result;
	}

	public string GetRodySoftBegetUri()
	{
		string result = "http://127.0.0.1/";
		GC.KeepAlive(this);
		return result;
	}

	public string GetAzureServerUri()
	{
		string result = "http://127.0.0.1/";
		GC.KeepAlive(this);
		return result;
	}

	public void AddPostData(ref string Content, string ValueName, string Value)
	{
		string text = "\n";
		string text2 = "\"\n\n";
		string text3 = "Content-Disposition: form-data;name=\"";
		string text4 = Content;
		Content = string.Concat(text4, string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("--" + sBoundary, text), text3), ValueName), text2), Value), text));
		GC.KeepAlive(this);
	}

	public byte[] GenerateMapKey()
	{
		byte[] array = new byte[RND.GenerateRnd(8, 20)];
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				byte b = (byte)RND.GenerateRnd(1, 254);
				array[num] = b;
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		GC.KeepAlive(this);
		return array;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckReceivedLicense(string[] @params, ref bool bLicenseUpdated, ref string errorMessage)
	{
		if (@params != null && (nint)@params.LongLength >= 9)
		{
			string text = @params[1].Substring(0, 32);
			string text2 = @params[1].Substring(64, 32);
			string text3 = @params[1].Substring(32, 32);
			string text4 = @params[2];
			string text5 = "Response";
			if (RSMD5.Encode(string.Concat(text + text2, text5)) != text3)
			{
				errorMessage = "[1] hash != pair3";
				GC.KeepAlive(this);
				return false;
			}
			string protectedString = RSCrypt.GetProtectedString("ak4BECNOfD0pZ1sdPlFjaTdde0JcQl9LcWdiTl42O0BjZ1BFYXVvTmc2WT1+");
			string protectedString2 = RSCrypt.GetProtectedString("bDtYDBJMOGQ2ZWkddndLXD58X2dvaHNvbnx3Z0ZvVF9uflc2VD5BbWJaW2hY");
			string text6 = nonce;
			string license_md = Info.license_md5;
			string text7 = "+";
			string data = string.Concat(string.Concat(string.Concat(string.Concat(protectedString + UserName, text7), license_md), text4), text6);
			data = RSMD5.Encode(data);
			if (data != text)
			{
				errorMessage = "[2] hash != pair1";
				GC.KeepAlive(this);
				return false;
			}
			string winGUID = WinGUID;
			string text8 = nonce;
			if (RSMD5.Encode(string.Concat(string.Concat(string.Concat("P01" + UserName, protectedString2), text8), winGUID)) != text2)
			{
				errorMessage = "[3] hash != pair2";
				GC.KeepAlive(this);
				return false;
			}
			string s = @params[3];
			server_time = Convert.ToUInt32(@params[4]);
			bool flag = UpdateLicense(Convert.FromBase64String(s));
			GC.KeepAlive(this);
			bLicenseUpdated = flag;
			byte b = (byte)((server_time < Info.global_date_expired) ? 1 : 0);
			bDateAccepted = b != 0;
			if (b != 0 && CheckLicense(bFastCheck: false))
			{
				State = 4;
				bActivatedOnServer = true;
				special_mask = 0uL;
				ulong.TryParse(@params[5], out special_mask);
				SetLicenseSpecFlags();
				SecretDecoder?.SetKey(@params[6]);
				ulong result = 0uL;
				if (ulong.TryParse(@params[7], out result))
				{
					Special.TrialFunctionsMask = result;
					if (!Special.ReyTasksBridge)
					{
						int num = ((result == 4) ? 1 : 0);
						Special.ReyTasksBridge = (byte)num != 0;
					}
					if (result == 5)
					{
						Special.ModelPreview = true;
						Special.ModelSelection = true;
					}
				}
				bTemporaryLicense = @params[8] != "0";
				bShowSpecialOffer = @params[9] != "0";
				GC.KeepAlive(this);
				return bActivatedOnServer;
			}
			bActivatedOnServer = false;
			string text9 = ((!InDepthCheckingFailed) ? "[4] Check License Failed" : "[4] In depth checking failed");
			errorMessage = text9;
			return false;
		}
		errorMessage = "[0]";
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckReceivedLicense(string sParams)
	{
		string errorMessage = null;
		bool value = false;
		bool result = CheckReceivedLicense(sParams.Split(';'), ref value, ref errorMessage);
		GC.KeepAlive(this);
		return result;
	}

	public HttpWebResponse GetWebResponseOrNull(ref HttpWebRequest HttpWReq, ref string error, [MarshalAs(UnmanagedType.U1)] bool autoRetry)
	{
		if (HttpWReq == null)
		{
			error = "HttpWebRequest é nulo.";
			return null;
		}
		bool flag = false;
		HttpWebResponse httpWebResponse = null;
		try
		{
			httpWebResponse = HttpWReq.GetResponse() as HttpWebResponse;
			if (httpWebResponse == null)
			{
				error = "Falha ao converter a resposta para HttpWebResponse.";
				return null;
			}
		}
		catch (Exception ex)
		{
			flag = true;
			error = ex.Message;
			MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		if (flag || httpWebResponse.StatusCode != HttpStatusCode.OK || httpWebResponse.ContentLength == 0)
		{
			if (!bUseReserveServer)
			{
				bUseReserveServer = true;
				HttpWReq = GenerateRequest(LastRequest);
				if (HttpWReq == null)
				{
					error = "Falha ao gerar nova solicitação.";
					return null;
				}
				httpWebResponse = GetWebResponseOrNull(ref HttpWReq, ref error, autoRetry: false);
			}
			else
			{
				if (httpWebResponse != null && httpWebResponse.StatusCode != HttpStatusCode.OK)
				{
					error = "response->StatusCode != HttpStatusCode::OK";
				}
				else if (httpWebResponse != null && httpWebResponse.ContentLength == 0)
				{
					error = "response->ContentLength == 0";
				}
				httpWebResponse = null;
			}
		}
		GC.KeepAlive(this);
		return httpWebResponse;
	}

	public HttpWebResponse GetWebResponseOrNull(ref HttpWebRequest HttpWReq, ref string error)
	{
		return GetWebResponseOrNull(ref HttpWReq, ref error, autoRetry: false);
	}

	public string GetAndDecodeResponse(ref HttpWebRequest HttpWReq)
	{
		if (HttpWReq == null)
		{
			return null;
		}
		string error = null;
		HttpWebResponse webResponseOrNull = GetWebResponseOrNull(ref HttpWReq, ref error, autoRetry: false);
		string result = null;
		if (webResponseOrNull != null)
		{
			Stream responseStream = webResponseOrNull.GetResponseStream();
			byte[] array = new byte[(int)webResponseOrNull.ContentLength];
			responseStream.Read(array, 0, array.Length);
			result = SrvEncrypter.DecryptString(array);
			webResponseOrNull.Close();
		}
		else if (error != null)
		{
			MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		GC.KeepAlive(this);
		return result;
	}

	public static string GetStaticUserName(string UserName)
	{
		if (UserName.Length > 4)
		{
			string text = "_";
			string text2 = UserName;
			if (text2.Substring(text2.Length - 2, 1) == text)
			{
				string text3 = UserName;
				if (global::RSGlobal.RSGlobal.IsUIntFast(text3.Substring(text3.Length - 1)))
				{
					UserName = UserName.Substring(0, UserName.Length - 2);
				}
			}
			if (UserName.EndsWith("RAE") || (UserName.EndsWith("UDE") && UserName.Length > 4))
			{
				return UserName.Substring(0, UserName.Length - 4);
			}
		}
		return UserName;
	}

	public string GetStaticUserName()
	{
		string staticUserName = GetStaticUserName(UserName);
		GC.KeepAlive(this);
		return staticUserName;
	}

	public void ScanDisks([MarshalAs(UnmanagedType.U1)] bool bUpdate)
	{
		try
		{
			if (HDDs != null && !bUpdate)
			{
				return;
			}
			HDDs = new List<HDD>();
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
			ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)enumerator.Current;
					if (managementObject != null)
					{
						HDD hDD = new HDD();
						string interfaceType = ((managementObject["InterfaceType"] == null) ? "" : ((string)managementObject["InterfaceType"]));
						hDD.InterfaceType = interfaceType;
						string model = ((managementObject["Model"] == null) ? "" : ((string)managementObject["Model"]));
						hDD.Model = model;
						ulong size = ((managementObject["Size"] == null) ? 0 : ((ulong)managementObject["Size"]));
						hDD.Size = size;
						string serialNumber_DiskDrive = ((managementObject["SerialNumber"] == null) ? "" : global::RSGlobal.RSGlobal.GetUniversalSN((string)managementObject["SerialNumber"]));
						hDD.SerialNumber_DiskDrive = serialNumber_DiskDrive;
						string deviceID = ((managementObject["DeviceID"] == null) ? "" : ((string)managementObject["DeviceID"]));
						hDD.DeviceID = deviceID;
						string pNPDeviceID = ((managementObject["PNPDeviceID"] == null) ? "" : ((string)managementObject["PNPDeviceID"]));
						hDD.PNPDeviceID = pNPDeviceID;
						uint signature = ((managementObject["Signature"] != null) ? ((uint)managementObject["Signature"]) : 0u);
						hDD.Signature = signature;
						uint index = ((managementObject["Index"] != null) ? ((uint)managementObject["Index"]) : 0u);
						hDD.Index = index;
						HDDs.Add(hDD);
					}
				}
			}
			finally
			{
				ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = enumerator;
				((IDisposable)enumerator)?.Dispose();
			}
			managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");
			ManagementObjectCollection.ManagementObjectEnumerator enumerator2 = managementObjectSearcher.Get().GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					ManagementObject managementObject2 = (ManagementObject)enumerator2.Current;
					if (managementObject2 == null)
					{
						continue;
					}
					List<HDD>.Enumerator enumerator3 = HDDs.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						HDD current = enumerator3.Current;
						string text = ((managementObject2["Tag"] == null) ? "" : ((string)managementObject2["Tag"]));
						string text2 = text;
						if (current.DeviceID == text)
						{
							if (string.IsNullOrWhiteSpace(current.real_sn = ((managementObject2["SerialNumber"] == null) ? "" : ((string)managementObject2["SerialNumber"]))))
							{
								current.real_sn = current.SerialNumber;
							}
							else
							{
								current.SerialNumber = global::RSGlobal.RSGlobal.GetUniversalSN(current.real_sn = HDD.GetRealSN(current.real_sn));
							}
						}
					}
				}
			}
			finally
			{
				ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator2 = enumerator2;
				((IDisposable)enumerator2)?.Dispose();
			}
			List<string> list = new List<string>();
			for (int num = HDDs.Count - 1; num >= 0; num--)
			{
				HDD hDD2 = HDDs[num];
				list.Add($"Model {hDD2.Model}\r\nSerialNumber {hDD2.SerialNumber}\r\nInterfaceType {hDD2.InterfaceType}\r\nDeviceID {hDD2.DeviceID}\r\nPNPDeviceID {hDD2.PNPDeviceID}\r\nSize {hDD2.Size}\r\n\r\n");
				int num2 = ((RAE.RSGlobal.ContainsIgnoreCase(hDD2.Model, "virt", "vbox") || RAE.RSGlobal.ContainsIgnoreCase(hDD2.PNPDeviceID, "virt", "vbox")) ? 1 : 0);
				bool flag = (byte)num2 != 0;
				if (string.IsNullOrWhiteSpace(hDD2.SerialNumber) || string.IsNullOrWhiteSpace(hDD2.Model) || string.IsNullOrWhiteSpace(hDD2.InterfaceType) || string.IsNullOrWhiteSpace(hDD2.DeviceID) || string.IsNullOrWhiteSpace(hDD2.PNPDeviceID) || hDD2.Size < 1073741823 || flag)
				{
					HDDs.RemoveAt(num);
				}
			}
			if (RAE.RSGlobal.IsControlPressed() && RAE.RSGlobal.IsShiftPressed() && RAE.RSGlobal.IsAltPressed())
			{
				global::RSGlobal.RSGlobal.OpenInNotepad(list);
			}
		}
		catch (Exception ex)
		{
			string text3 = "Cannot retrieve storage devices!\n" + ex.Message;
			string caption = "Error";
			MessageBox.Show(text3, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			RAE.RSGlobal.End("Cannot retrieve storage devices!", null);
		}
		GC.KeepAlive(this);
	}

	public string[] GetDisksSerialNumbers([MarshalAs(UnmanagedType.U1)] bool bSkipRemovable)
	{
		ScanDisks(bUpdate: false);
		if (HDDs.Count == 0)
		{
			string[] result = new string[0];
			GC.KeepAlive(this);
			return result;
		}
		if (HDDs.Count == 1)
		{
			string[] array = new string[1];
			string real_sn = HDDs[0].real_sn;
			array[0] = real_sn;
			GC.KeepAlive(this);
			return array;
		}
		List<string> list = new List<string>(HDDs.Count);
		List<HDD>.Enumerator enumerator = HDDs.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				HDD current = enumerator.Current;
				if (!bSkipRemovable || !(current.InterfaceType == "USB"))
				{
					list.Add(current.real_sn);
				}
			}
			while (enumerator.MoveNext());
		}
		if (list.Count == 0)
		{
			list.Add(HDDs[0].real_sn);
		}
		string[] result2 = list.ToArray();
		GC.KeepAlive(this);
		return result2;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckLicense([MarshalAs(UnmanagedType.U1)] bool bFastCheck)
	{
		var state = OrpheaLicenseClient.CurrentState;
		if (state == null || (state.ExpiresAtUtc.HasValue && state.ExpiresAtUtc.Value <= DateTime.UtcNow))
		{
			Info.bAccepted = false;
			bDateAccepted = false;
			bActivatedOnServer = false;
			State = 0;
			return false;
		}
		Info.bAccepted = true;
		bDateAccepted = true;
		bActivatedOnServer = true;
		State = 4;
		if (!Licenses.PW.Elements)
		{
			SetLicenseFlags();
		}
		if (!Special.Ultimate)
		{
			SetLicenseSpecFlags();
		}
		GC.KeepAlive(this);
		return true;
	}

	public string GetWinGUID()
	{
		RegistryKey registryKey = ((!Environment.Is64BitOperatingSystem) ? RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32) : RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64));
		string name = "MachineGuid";
		string result = (string)registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography").GetValue(name, null);
		GC.KeepAlive(this);
		return result;
	}

	public string GetActivationKey(string UserName)
	{
		string actKey = RSCrypt.GetActKey(UserName);
		GC.KeepAlive(this);
		return actKey;
	}

	public uint GetRealTime()
	{
		DateTime utcNow = DateTime.UtcNow;
		uint num = server_time;
		uint result = ((num <= global::RSGlobal.RSGlobal.DateTime2Timestamp(utcNow)) ? global::RSGlobal.RSGlobal.DateTime2Timestamp(DateTime.UtcNow) : num);
		GC.KeepAlive(this);
		return result;
	}

	public string GetFuncName(ulong flag)
	{
		switch (flag)
		{
		case 0uL:
		case 1uL:
		case 2uL:
		case 3uL:
		case 4uL:
		case 5uL:
		case 6uL:
		case 7uL:
		case 8uL:
		case 9uL:
		case 10uL:
		case 11uL:
			if (flag > 11)
			{
				break;
			}
			switch ((uint)flag)
			{
			case 1u:
				if (flag == 1)
				{
					return "GShop PW";
				}
				break;
			case 0u:
				return "Elements PW";
			case 2u:
				return "AI PW";
			case 4u:
				if (flag == 4)
				{
					return "Elements FW";
				}
				break;
			case 3u:
				return "Domain2 PW";
			case 5u:
				return "NPCGen FW";
			case 7u:
				if (flag == 7)
				{
					return "Elements JD";
				}
				break;
			case 6u:
				return "GShop FW";
			case 8u:
				return "SW";
			case 10u:
				return "Elements ESO";
			case 9u:
				return "Elements Chibi";
			case 11u:
				return "path.data";
			}
			break;
		case 12uL:
		case 13uL:
		case 14uL:
		case 15uL:
		case 16uL:
		case 17uL:
		{
			ulong num2 = flag - 12;
			if (num2 <= 5)
			{
				switch ((uint)num2)
				{
				case 1u:
					return "NPCGen PW";
				case 0u:
					return "IEP";
				case 2u:
					return "PWAdmin";
				case 4u:
					return "Tasks FW";
				case 3u:
					return "OFF";
				case 5u:
					return "Tasks PW";
				}
			}
			break;
		}
		default:
		{
			ulong num = flag - 18;
			if (num <= 5)
			{
				switch ((uint)num)
				{
				case 2u:
					return "Extra Drop PW";
				case 0u:
					return "PCK Protection";
				case 4u:
					return "Rise Of God - Elements";
				case 5u:
					return "Tale Of Swords - Elements";
				}
			}
			break;
		}
		}
		return "Unknown";
	}

	public DateTime GetDateExpired()
	{
		DateTime result = global::RSGlobal.RSGlobal.Timestamp2DateTime(Info.global_date_expired - 11).ToLocalTime();
		GC.KeepAlive(this);
		return result;
	}

	public HDD GetPrimaryDisc()
	{
		HDD hDD = null;
		try
		{
			if (HDDs == null)
			{
				return null;
			}
			string text = Environment.SystemDirectory.Substring(0, 2);
			ManagementObjectCollection.ManagementObjectEnumerator enumerator = new ManagementObjectSearcher("SELECT * FROM Win32_LogicalDiskToPartition").Get().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)enumerator.Current;
					if (managementObject == null)
					{
						continue;
					}
					if (global::RSGlobal.RSGlobal.RegEx_FilterValue((string)managementObject["Dependent"], "DeviceID=\"(.*)\"") == text)
					{
						string text2 = (string)managementObject["Antecedent"];
						ManagementObjectCollection.ManagementObjectEnumerator enumerator2 = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDriveToDiskPartition").Get().GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								ManagementObject managementObject2 = (ManagementObject)enumerator2.Current;
								if (managementObject2 == null)
								{
									continue;
								}
								if ((string)managementObject2["Dependent"] == text2)
								{
									string text3 = global::RSGlobal.RSGlobal.RegEx_FilterValue((string)managementObject2["Antecedent"], "DeviceID=\"(.*)\"");
									if (text3.StartsWith("\\\\\\\\"))
									{
										text3 = text3.Replace("\\\\", "\\");
									}
									List<HDD>.Enumerator enumerator3 = HDDs.GetEnumerator();
									while (enumerator3.MoveNext())
									{
										HDD current = enumerator3.Current;
										if (current.DeviceID == text3)
										{
											if (current.InterfaceType != "USB")
											{
												hDD = current;
											}
											break;
										}
									}
								}
								if (hDD == null)
								{
									continue;
								}
								break;
							}
						}
						finally
						{
							ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = enumerator2;
							((IDisposable)enumerator2)?.Dispose();
						}
					}
					if (hDD == null)
					{
						continue;
					}
					break;
				}
			}
			finally
			{
				ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator2 = enumerator;
				((IDisposable)enumerator)?.Dispose();
			}
		}
		catch (Exception)
		{
		}
		if (hDD == null)
		{
			List<HDD>.Enumerator enumerator4 = HDDs.GetEnumerator();
			if (enumerator4.MoveNext())
			{
				do
				{
					HDD current2 = enumerator4.Current;
					if (current2.InterfaceType != "USB")
					{
						hDD = current2;
						if (current2.Index == 0)
						{
							break;
						}
					}
				}
				while (enumerator4.MoveNext());
			}
			if (hDD == null)
			{
				hDD = HDDs[0];
			}
		}
		hDD.IsPrimary = true;
		GC.KeepAlive(this);
		return hDD;
	}

	public unsafe string GetEnigmaHWID()
	{
		if (HardwareEnigma == null)
		{
			HardwareEnigma = new string(RAE.RSGlobal.RegHardwareIDW());
		}
		GC.KeepAlive(this);
		return HardwareEnigma;
	}
}
