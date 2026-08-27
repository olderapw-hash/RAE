using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class ICONS : IDisposable
{
	public static PCK_LIST PCKs;

	public static string CachePath;

	private Debouncer refreshItemsDebouncer;

	public bool IsGShop = false;

	public string FileMD5;

	public string ImagePath;

	public string SortedImagePath;

	public string ImagePathIcons;

	public Bitmap MainImage;

	public Bitmap SortedImage;

		public IDictionary<string, Bitmap> Icons = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

	public ImageList imageList;

	public int FirstIconIndex;

	public CommonStorage CStorage;

	public static Bitmap UnknownIcon;

	public static Bitmap NopeIcon;

	public static Bitmap NopeIcon18;

	public static Bitmap FreeItemIcon;

	public static Bitmap FreeItemIcon18;

	public static Bitmap MonsterIcon;

	public static Bitmap NpcIcon;

	public static Bitmap ConfigIcon;

	public int icon_width;

	public int icon_height;

	public int lines_count;

	public int icons_per_line;

	public int icons_count;

	public static int OldIconsWindowIconsLimit;

	private List<string> IconsNames = new List<string>();

		private Dictionary<string, int> IconsNamesDict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		private readonly HashSet<string> MissingExternalIcons = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private const int MissingExternalIconsLimit = 4096;

		private readonly Dictionary<string, Bitmap> IconsByFileName = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

		private IImageReader reader = new PfimImageReader();

		private IconsService iconsService = new IconsService();

		private static Bitmap CreateFallbackBitmap(Color background, Color foreground)
		{
			Bitmap bitmap = new Bitmap(32, 32);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			using (Pen pen = new Pen(foreground, 3f))
			{
				graphics.Clear(background);
				graphics.DrawRectangle(Pens.DimGray, 0, 0, 31, 31);
				graphics.DrawLine(pen, 8, 8, 24, 24);
				graphics.DrawLine(pen, 24, 8, 8, 24);
			}
			return bitmap;
		}

		private static Bitmap EnsureBitmap(Bitmap bitmap, Color background, Color foreground)
		{
			return bitmap ?? CreateFallbackBitmap(background, foreground);
		}

		internal static Bitmap GetFallbackIcon()
		{
			if (UnknownIcon == null)
			{
				UnknownIcon = CreateFallbackBitmap(Color.FromArgb(45, 45, 48), Color.Gold);
			}
			return UnknownIcon;
		}

		private static Bitmap GetMissingIcon()
		{
			if (NopeIcon == null)
			{
				NopeIcon = CreateFallbackBitmap(Color.FromArgb(45, 45, 48), Color.IndianRed);
				NopeIcon.Tag = "nope";
			}
			return NopeIcon;
		}

		internal static string NormalizeIconName(string iconName)
		{
			if (string.IsNullOrWhiteSpace(iconName))
			{
				return string.Empty;
			}
			string text = iconName.Trim().Trim(new char[] { '\0', '"', '\'' }).Replace('/', '\\');
			while (text.IndexOf("\\\\", StringComparison.Ordinal) >= 0)
			{
				text = text.Replace("\\\\", "\\");
			}
			while (text.StartsWith(".\\", StringComparison.Ordinal))
			{
				text = text.Substring(2);
			}
			text = text.TrimStart('\\');
			return text.ToLowerInvariant();
		}

		private static List<string> GetIconCandidates(string iconName)
		{
			List<string> result = new List<string>();
			HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			Action<string> add = delegate(string value)
			{
				string normalized = NormalizeIconName(value);
				if (normalized.Length > 0 && seen.Add(normalized))
				{
					result.Add(normalized);
				}
			};

			string normalizedName = NormalizeIconName(iconName);
			add(normalizedName);
			string fileName = Path.GetFileName(normalizedName);
			add(fileName);
			if (!normalizedName.StartsWith("surfaces\\", StringComparison.OrdinalIgnoreCase))
			{
				add("surfaces\\" + normalizedName);
			}
			add("surfaces\\" + fileName);

			if (Path.GetExtension(normalizedName).Length == 0)
			{
				add(normalizedName + ".dds");
				add(normalizedName + ".tga");
				add("surfaces\\" + normalizedName + ".dds");
				add("surfaces\\" + normalizedName + ".tga");
			}
			else
			{
				string extension = Path.GetExtension(normalizedName);
				string withoutExtension = normalizedName.Substring(0, normalizedName.Length - extension.Length);
				string fileWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
				if (extension.Equals(".tga", StringComparison.OrdinalIgnoreCase))
				{
					add(withoutExtension + ".dds");
					add(fileWithoutExtension + ".dds");
					add("surfaces\\" + fileWithoutExtension + ".dds");
				}
				else if (extension.Equals(".dds", StringComparison.OrdinalIgnoreCase))
				{
					add(withoutExtension + ".tga");
					add(fileWithoutExtension + ".tga");
					add("surfaces\\" + fileWithoutExtension + ".tga");
				}
			}
			return result;
		}

		private bool TryGetAtlasIcon(string iconName, out Bitmap bitmap, out string resolvedName)
		{
			bitmap = null;
			resolvedName = string.Empty;
			if (Icons == null)
			{
				return false;
			}
			foreach (string candidate in GetIconCandidates(iconName))
			{
				if (Icons.TryGetValue(candidate, out bitmap) && bitmap != null)
				{
					resolvedName = candidate;
					return true;
				}
			}

			string wantedFileName = Path.GetFileName(NormalizeIconName(iconName));
			if (wantedFileName.Length > 0 && IconsByFileName.TryGetValue(wantedFileName, out bitmap) && bitmap != null)
			{
				resolvedName = wantedFileName;
				return true;
			}
			return false;
		}

		private void RebuildFileNameIndex()
		{
			IconsByFileName.Clear();
			if (Icons == null)
			{
				return;
			}
			foreach (KeyValuePair<string, Bitmap> entry in Icons)
			{
				IndexIconFileName(entry.Key, entry.Value);
			}
		}

		private void IndexIconFileName(string iconName, Bitmap bitmap)
		{
			if (bitmap == null)
			{
				return;
			}
			string fileName = Path.GetFileName(NormalizeIconName(iconName));
			if (fileName.Length > 0 && !IconsByFileName.ContainsKey(fileName))
			{
				IconsByFileName.Add(fileName, bitmap);
			}
		}

		private bool TryReadPckIcon(string iconName, out Bitmap bitmap, out string resolvedName)
		{
			bitmap = null;
			resolvedName = string.Empty;
			if (PCKs == null)
			{
				return false;
			}
			foreach (string candidate in GetIconCandidates(iconName))
			{
				try
				{
					byte[] bytes = PCKs.GetFileB(candidate);
					if (bytes == null || bytes.Length == 0)
					{
						continue;
					}
					bitmap = ReadImageUniversal(candidate, bytes);
					if (bitmap != null)
					{
						resolvedName = candidate;
						return true;
					}
				}
				catch
				{
				}
			}
			return false;
		}

		private static bool IsExternalIconName(string iconName)
		{
			string normalized = NormalizeIconName(iconName);
			string extension = Path.GetExtension(normalized);
			return normalized.IndexOf('\\') >= 0 || extension.Equals(".dds", StringComparison.OrdinalIgnoreCase) || extension.Equals(".tga", StringComparison.OrdinalIgnoreCase) || extension.Equals(".png", StringComparison.OrdinalIgnoreCase) || extension.Equals(".bmp", StringComparison.OrdinalIgnoreCase);
		}

	public volatile bool _disposed = false;

	public bool PreparedForDispose = false;

	public int IconNamesCount
	{
		get
		{
			int count = IconsNames.Count;
			GC.KeepAlive(this);
			return count;
		}
	}

	public bool IconsLoaded
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			IDictionary<string, Bitmap> icons = Icons;
			int num = ((icons != null && icons.Count > 20) ? 1 : 0);
			GC.KeepAlive(this);
			return (byte)num != 0;
		}
	}

	public ICONS(CommonStorage CStorage, int thumb_size, Action notifyImageListChanged)
	{
		this.CStorage = CStorage;
		if (notifyImageListChanged != null)
		{
			TimeSpan delay = TimeSpan.FromMilliseconds(500.0);
			refreshItemsDebouncer = new Debouncer(notifyImageListChanged, delay);
		}
		string text = "\\Pictures\\unknown.bmp";
		UnknownIcon = EnsureBitmap(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text), Color.FromArgb(45, 45, 48), Color.Gold);
		string text2 = "\\Pictures\\nope.png";
		NopeIcon = EnsureBitmap(global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text2), Color.FromArgb(45, 45, 48), Color.IndianRed);
		string text3 = "\\Pictures\\free.png";
		FreeItemIcon = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text3);
		string text4 = "\\Pictures\\list_icons\\monster.png";
		MonsterIcon = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text4);
		string text5 = "\\Pictures\\list_icons\\npc.png";
		NpcIcon = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text5);
		string text6 = "\\Pictures\\list_icons\\config.png";
		ConfigIcon = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text6);
		string tag = "nope";
		NopeIcon.Tag = tag;
		NopeIcon18 = ResizeImage(NopeIcon, 18, 18);
		FreeItemIcon18 = ResizeImage(FreeItemIcon, 18, 18);
		Icons.Clear();
		TryAddInitialIcons(Icons);
		imageList = new ImageList();
		InitImageList(thumb_size);
	}

	public ICONS(CommonStorage CStorage)
	{
		this.CStorage = CStorage;
		Icons.Clear();
		GC.KeepAlive(this);
	}

	public static void TryAddInitialIcons(IDictionary<string, Bitmap> icons)
	{
		if (!icons.ContainsKey(""))
		{
			string key = "";
			icons[key] = NopeIcon;
		}
		if (!icons.ContainsKey("unknown.dds"))
		{
			string key2 = "unknown.dds";
			icons[key2] = UnknownIcon;
		}
	}

	private void method_0()
	{
		_disposed = true;
		((IDisposable)MainImage)?.Dispose();
		((IDisposable)SortedImage)?.Dispose();
		MainImage = null;
		SortedImage = null;
		ImageList imageList = this.imageList;
		if (imageList != null && imageList.Images.Count > 0)
		{
			foreach (object image in imageList.Images)
			{
				if (image is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			imageList.Images.Clear();
		}
		((IDisposable)imageList)?.Dispose();
		foreach (Bitmap value in Icons.Values)
		{
			((IDisposable)value)?.Dispose();
		}
		Icons.Clear();
		Icons = null;
		MissingExternalIcons.Clear();
		IconsByFileName.Clear();
		if (reader is IDisposable disposable2)
		{
			disposable2.Dispose();
		}
		if (iconsService is IDisposable disposable3)
		{
			disposable3.Dispose();
		}
		((IDisposable)refreshItemsDebouncer)?.Dispose();
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryAddIcon(string iconName, Bitmap image)
	{
		string key = NormalizeIconName(iconName);
		if (key.Length > 0 && image != null && !Icons.ContainsKey(key))
		{
			Icons[key] = image;
			IndexIconFileName(key, image);
			IconsNames.Add(key);
			int value = IconsNames.Count - 1;
			IconsNamesDict[key] = value;
			icons_count = IconsNames.Count;
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	public void Load(Stream iconsfile_fs, Stream iconlisfile_fs, int thumbsSize, AdaptedImageStrategy adaptedImageStrategy)
	{
		MissingExternalIcons.Clear();
		IconsService.IconReadResult iconReadResult = iconsService.ReadIconsAndRebuild(iconsfile_fs, iconlisfile_fs, CommonStorage.AParams.LineIconsCount, adaptedImageStrategy, OldIconsWindowIconsLimit);
		Icons = iconReadResult.Icons;
		RebuildFileNameIndex();
		CommonStorage.AParams.LineIconsCount = iconReadResult.AdaptedIconsPerLine;
		icons_per_line = iconReadResult.AdaptedIconsPerLine;
		icon_width = iconReadResult.IconsInfo.IconWidth;
		icon_height = iconReadResult.IconsInfo.IconHeight;
		icons_count = iconReadResult.IconsInfo.IconsCount;
		lines_count = iconReadResult.IconsInfo.LinesCount;
		IconsNames = iconReadResult.IconsInfo.IconsNames;
		IconsNamesDict = iconReadResult.IconsInfo.IconsNamesDict;
		MainImage = iconReadResult.ScreenAdapted;
		SortedImage = iconReadResult.ScreenAdapted;
		TryAddInitialIcons(Icons);
		UnknownIcon = Icons[IconsNames[0]];
		InitImageList(thumbsSize);
	}

	public void InitImageList(int size)
	{
		imageList.Images.Clear();
		Size imageSize = new Size(size, size);
		imageList.ImageSize = imageSize;
		Size imageSize2 = imageList.ImageSize;
		Size imageSize3 = imageList.ImageSize;
		string key = "";
		imageList.Images.Add(key, ResizeImage(NopeIcon, imageSize3.Width, imageSize2.Height));
		Size imageSize4 = imageList.ImageSize;
		Size imageSize5 = imageList.ImageSize;
		string key2 = "unknown.dds";
		imageList.Images.Add(key2, ResizeImage(UnknownIcon, imageSize5.Width, imageSize4.Height));
		Size imageSize6 = imageList.ImageSize;
		Size imageSize7 = imageList.ImageSize;
		string key3 = "free_item";
		imageList.Images.Add(key3, ResizeImage(FreeItemIcon, imageSize7.Width, imageSize6.Height));
		Size imageSize8 = imageList.ImageSize;
		Size imageSize9 = imageList.ImageSize;
		string key4 = "__monster";
		imageList.Images.Add(key4, ResizeImage(MonsterIcon, imageSize9.Width, imageSize8.Height));
		Size imageSize10 = imageList.ImageSize;
		Size imageSize11 = imageList.ImageSize;
		string key5 = "__npc";
		imageList.Images.Add(key5, ResizeImage(NpcIcon, imageSize11.Width, imageSize10.Height));
		Size imageSize12 = imageList.ImageSize;
		Size imageSize13 = imageList.ImageSize;
		string key6 = "__config";
		imageList.Images.Add(key6, ResizeImage(ConfigIcon, imageSize13.Width, imageSize12.Height));
		FirstIconIndex = imageList.Images.Count;
		GC.KeepAlive(this);
	}

	public string GetIconName(int line_icons_count, int x, int y)
	{
		if (IconsNames == null || IconsNames.Count == 0 || icon_width <= 0 || icon_height <= 0 || line_icons_count <= 0 || x < 0 || y < 0)
		{
			return "unknown.dds";
		}
		int num = y / icon_height * line_icons_count + x / icon_width;
		if (num < 0 || num >= IconsNames.Count)
		{
			string result = IconsNames[0];
			GC.KeepAlive(this);
			return result;
		}
		string result2 = IconsNames[num];
		GC.KeepAlive(this);
		return result2;
	}

	public string GetIconName(int icon_index_in_file)
	{
		if (IconsNames == null || icon_index_in_file < 0 || icon_index_in_file >= IconsNames.Count)
		{
			return "unknown.dds";
		}
		string result = IconsNames[icon_index_in_file];
		GC.KeepAlive(this);
		return result;
	}

	public void SetThumbsSize(int size)
	{
		InitImageList(size);
	}

	public int GetIconIndex(string iconName)
	{
		if (imageList == null)
		{
			return 0;
		}
		if (!string.IsNullOrWhiteSpace(iconName))
		{
			if (iconName == "free_item")
			{
				GC.KeepAlive(this);
				return 2;
			}
			string key = NormalizeIconName(iconName);
			int num = imageList.Images.IndexOfKey(key);
			if (num == -1)
			{
				Bitmap bitmap = GetIcon(iconName, IsExternalIconName(iconName));
				AddIconToImageListAndNotify(key, bitmap);
				num = imageList.Images.IndexOfKey(key);
			}
			GC.KeepAlive(this);
			return num >= 0 ? num : 1;
		}
		return 1;
	}

	public int GetPckIconIndex(string IconPath)
	{
		if (string.IsNullOrWhiteSpace(IconPath))
		{
			GC.KeepAlive(this);
			return 0;
		}
		if (imageList == null)
		{
			return 0;
		}
		string key = NormalizeIconName(IconPath);
		int num = imageList.Images.IndexOfKey(key);
		if (num == -1)
		{
			Bitmap icon = GetIcon(IconPath, IsTga: true);
			AddIconToImageListAndNotify(key, icon);
			num = imageList.Images.IndexOfKey(key);
		}
		GC.KeepAlive(this);
		return num >= 0 ? num : 1;
	}

	public Bitmap ReadImageUniversal(string path, byte[] icon_bytes)
	{
		string extension = Path.GetExtension(path).ToLowerInvariant();
		if (extension == ".tga")
		{
			Bitmap result = null;
			try
			{
				Bitmap result2 = reader.ReadTga(new MemoryStream(icon_bytes));
				GC.KeepAlive(this);
				return result2;
			}
			catch (Exception)
			{
			}
			GC.KeepAlive(this);
			return result;
		}
		if (extension == ".dds")
		{
			Bitmap result3 = null;
			try
			{
				Bitmap result4 = reader.ReadDds(new MemoryStream(icon_bytes));
				GC.KeepAlive(this);
				return result4;
			}
			catch (Exception)
			{
			}
			GC.KeepAlive(this);
			return result3;
		}
		GC.KeepAlive(this);
		return new Bitmap(new MemoryStream(icon_bytes));
	}

	public int GetIconIndexInFile(string IconName)
	{
		int value;
		foreach (string candidate in GetIconCandidates(IconName))
		{
			if (IconsNamesDict.TryGetValue(candidate, out value))
			{
				GC.KeepAlive(this);
				return value;
			}
		}
		return -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryGetIcon(string IconName, [MarshalAs(UnmanagedType.U1)] bool IsTga, int size, ref Bitmap result)
	{
		Bitmap bitmap = GetIcon(IconName, IsTga);
		if (bitmap != NopeIcon && bitmap != UnknownIcon)
		{
			if (bitmap.Width != size)
			{
				bitmap = ResizeImage(bitmap, size, size);
			}
			result = bitmap;
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	public Bitmap GetIcon(string IconName, [MarshalAs(UnmanagedType.U1)] bool IsTga)
	{
		if (!IsGShop && !IconsLoaded)
		{
			return GetMissingIcon();
		}
		if (string.IsNullOrWhiteSpace(IconName))
		{
			return GetMissingIcon();
		}
		switch (NormalizeIconName(IconName))
		{
			case "__monster":
				return MonsterIcon ?? GetFallbackIcon();
			case "__npc":
				return NpcIcon ?? GetFallbackIcon();
			case "__config":
				return ConfigIcon ?? GetFallbackIcon();
			case "0":
			case "unknown.dds":
				return GetFallbackIcon();
		}

		Bitmap bitmap;
		string resolvedName;
		string normalizedName = NormalizeIconName(IconName);
		if (MissingExternalIcons.Contains(normalizedName))
		{
			return GetFallbackIcon();
		}
		if (TryGetAtlasIcon(IconName, out bitmap, out resolvedName))
		{
			return bitmap;
		}
		if (TryReadPckIcon(IconName, out bitmap, out resolvedName))
		{
			CacheIcon(resolvedName, bitmap);
			return bitmap;
		}
		if (MissingExternalIcons.Count < MissingExternalIconsLimit)
		{
			MissingExternalIcons.Add(normalizedName);
		}
		GC.KeepAlive(this);
		return GetFallbackIcon();
	}

	public Bitmap GetIcon(string IconName, [MarshalAs(UnmanagedType.U1)] bool IsTga, int size)
	{
		Bitmap bitmap = GetIcon(IconName, IsTga) ?? GetFallbackIcon();
		if (size > 0 && bitmap.Width != size)
		{
			bitmap = ResizeImage(bitmap, size, size);
		}
		if (IconName == null)
		{
			bitmap.Tag = "nope";
		}
		GC.KeepAlive(this);
		return bitmap;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Exists(string IconName, [MarshalAs(UnmanagedType.U1)] bool IsTga)
	{
		if (string.IsNullOrWhiteSpace(IconName))
		{
			GC.KeepAlive(this);
			return false;
		}
		Bitmap bitmap;
		string resolvedName;
		if (TryGetAtlasIcon(IconName, out bitmap, out resolvedName))
		{
			return true;
		}
		if (PCKs != null)
		{
			foreach (string candidate in GetIconCandidates(IconName))
			{
				try
				{
					if (PCKs.IsFileExist(candidate))
					{
						return true;
					}
				}
				catch
				{
				}
			}
		}
		GC.KeepAlive(this);
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Exists(string IconName)
	{
		return Exists(IconName, IsTga: false);
	}

	public void CacheIcon(string IconName, Bitmap icon)
	{
		if (icon == null || string.IsNullOrWhiteSpace(IconName))
		{
			return;
		}
		string key = NormalizeIconName(IconName);
		if (Icons != null && !Icons.ContainsKey(key))
		{
			Icons.Add(key, icon);
			IndexIconFileName(key, icon);
		}
		if (imageList == null)
		{
			return;
		}
		Size imageSize = imageList.ImageSize;
		if (icon.Width != imageSize.Width)
		{
			Size imageSize2 = imageList.ImageSize;
			icon = ResizeImage(icon, imageList.ImageSize.Width, imageSize2.Height);
		}
		AddIconToImageListAndNotify(key, icon);
	}

	public void AddIconToImageListAndNotify(string iconName, Bitmap icon)
	{
		if (!_disposed && !PreparedForDispose && imageList != null && icon != null && !string.IsNullOrEmpty(iconName))
		{
			string key = NormalizeIconName(iconName);
			if (key.Length > 0 && !imageList.Images.ContainsKey(key))
			{
				imageList.Images.Add(key, icon);
				refreshItemsDebouncer?.Schedule();
			}
			GC.KeepAlive(this);
		}
	}

	public Image GetIconByIndex(int index_in_file)
	{
		if (IconsNames == null || index_in_file < 0 || index_in_file >= IconsNames.Count)
		{
			return GetFallbackIcon();
		}
		Bitmap bitmap = null;
		string key = IconsNames[index_in_file];
		bitmap = null;
		if (Icons.TryGetValue(key, out bitmap))
		{
			GC.KeepAlive(this);
			return bitmap;
		}
		return GetFallbackIcon();
	}

	public Point GetIconCoords(string IconName, int line_icons_count)
	{
		int value = GetIconIndexInFile(IconName);
		if (value <= 0)
		{
			Point result = new Point(0, 0);
			GC.KeepAlive(this);
			return result;
		}
		Point result2 = new Point(icon_width * (value % line_icons_count), icon_height * (value / line_icons_count));
		GC.KeepAlive(this);
		return result2;
	}

	public Bitmap CreateScreenAdaptedImage(int requiredIconsPerLine)
	{
		int iconHeight = icon_height;
		int iconWidth = icon_width;
		List<string> iconsNames = IconsNames;
		Bitmap result = IconsService.CreateScreenAdaptedImageUnsafe(Icons, iconsNames, Icons.Count, iconWidth, iconHeight, requiredIconsPerLine);
		GC.KeepAlive(this);
		return result;
	}

	public static Bitmap ResizeImage(Bitmap image, int nWidth, int nHeight)
	{
		if (image.Width == nWidth && image.Height == nHeight)
		{
			return image;
		}
		return ((IImageResizer)new NativeImageResizer(image)).Resize(nWidth, nHeight);
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			method_0();
		}
	}

	public virtual void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
		GC.KeepAlive(this);
	}

	static ICONS()
	{
		string text = "\\Cache\\";
		CachePath = Application.StartupPath + text;
		OldIconsWindowIconsLimit = 30000;
	}
}
