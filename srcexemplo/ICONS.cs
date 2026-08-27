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

	public IDictionary<string, Bitmap> Icons = new Dictionary<string, Bitmap>();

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

	private Dictionary<string, int> IconsNamesDict = new Dictionary<string, int>();

	private IImageReader reader = new PfimImageReader();

	private IconsService iconsService = new IconsService();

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
		UnknownIcon = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text);
		string text2 = "\\Pictures\\nope.png";
		NopeIcon = global::RSGlobal.RSGlobal.LoadImageW(Application.StartupPath + text2);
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
		if (!Icons.ContainsKey(iconName))
		{
			Icons[iconName] = image;
			IconsNames.Add(iconName);
			int value = IconsNames.Count - 1;
			IconsNamesDict[iconName] = value;
			icons_count = IconsNames.Count;
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	public void Load(Stream iconsfile_fs, Stream iconlisfile_fs, int thumbsSize, AdaptedImageStrategy adaptedImageStrategy)
	{
		IconsService.IconReadResult iconReadResult = iconsService.ReadIconsAndRebuild(iconsfile_fs, iconlisfile_fs, CommonStorage.AParams.LineIconsCount, adaptedImageStrategy, OldIconsWindowIconsLimit);
		Icons = iconReadResult.Icons;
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
		int num = y / icon_height * line_icons_count + x / icon_width;
		if (num > icons_count - 1)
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
		Bitmap bitmap = null;
		if (IconsLoaded && iconName != null)
		{
			if (string.IsNullOrWhiteSpace(iconName))
			{
				GC.KeepAlive(this);
				return 1;
			}
			if (iconName == "free_item")
			{
				GC.KeepAlive(this);
				return 2;
			}
			int num = imageList.Images.IndexOfKey(iconName);
			if (num == -1)
			{
				bitmap = null;
				if (!Icons.TryGetValue(iconName, out bitmap))
				{
					return 1;
				}
				AddIconToImageListAndNotify(iconName, bitmap);
				num = Icons.Count - 1;
			}
			GC.KeepAlive(this);
			return num;
		}
		return 0;
	}

	public int GetPckIconIndex(string IconPath)
	{
		if (string.IsNullOrWhiteSpace(IconPath))
		{
			GC.KeepAlive(this);
			return 0;
		}
		int num = imageList.Images.IndexOfKey(IconPath);
		if (num == -1)
		{
			string path = IconPath;
			string pathRoot = global::RSGlobal.RSGlobal.GetPathRoot(IconPath);
			if (!PCKs.IsPckExist(pathRoot))
			{
				path = "surfaces\\" + IconPath;
			}
			byte[] fileB = PCKs.GetFileB(path);
			if (fileB != null)
			{
				Bitmap icon = ReadImageUniversal(IconPath, fileB);
				CacheIcon(IconPath, icon);
				num = Icons.Count - 1;
			}
			else
			{
				num = 0;
			}
		}
		GC.KeepAlive(this);
		return num;
	}

	public Bitmap ReadImageUniversal(string path, byte[] icon_bytes)
	{
		string extension = Path.GetExtension(path);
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
		int value = 0;
		if (IconsNamesDict.TryGetValue(IconName, out value))
		{
			GC.KeepAlive(this);
			return value;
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
		Bitmap bitmap = null;
		if (!IsGShop && !IconsLoaded)
		{
			return NopeIcon;
		}
		if (IconName == null)
		{
			return NopeIcon;
		}
		if (!string.IsNullOrWhiteSpace(IconName))
		{
			switch (IconName)
			{
			case "__monster":
				GC.KeepAlive(this);
				return MonsterIcon;
			case "__npc":
				GC.KeepAlive(this);
				return NpcIcon;
			case "__config":
				GC.KeepAlive(this);
				return ConfigIcon;
			default:
				bitmap = null;
				if (!Icons.TryGetValue(IconName, out bitmap))
				{
					if (!IsTga)
					{
						return UnknownIcon;
					}
					string path = IconName;
					string pathRoot = global::RSGlobal.RSGlobal.GetPathRoot(IconName);
					if (!PCKs.IsPckExist(pathRoot))
					{
						path = "surfaces\\" + IconName;
					}
					byte[] fileB = PCKs.GetFileB(path);
					if (fileB != null)
					{
						string extension = Path.GetExtension(IconName);
						bitmap = ((extension == ".tga") ? reader.ReadTga(new MemoryStream(fileB)) : ((!(extension == ".dds")) ? new Bitmap(new MemoryStream(fileB)) : reader.ReadDds(new MemoryStream(fileB))));
					}
					if (bitmap != null)
					{
						CacheIcon(IconName, bitmap);
					}
					else
					{
						bitmap = NopeIcon;
					}
				}
				return bitmap;
			case "0":
			case "unknown.dds":
				break;
			}
		}
		GC.KeepAlive(this);
		return UnknownIcon;
	}

	public Bitmap GetIcon(string IconName, [MarshalAs(UnmanagedType.U1)] bool IsTga, int size)
	{
		Bitmap bitmap = GetIcon(IconName, IsTga);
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
		if (IsTga)
		{
			string path = IconName;
			string pathRoot = global::RSGlobal.RSGlobal.GetPathRoot(IconName);
			if (!PCKs.IsPckExist(pathRoot))
			{
				path = "surfaces\\" + IconName;
			}
			bool result = PCKs.IsFileExist(path);
			GC.KeepAlive(this);
			return result;
		}
		bool result2 = IconsNamesDict.ContainsKey(IconName);
		GC.KeepAlive(this);
		return result2;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Exists(string IconName)
	{
		return Exists(IconName, IsTga: false);
	}

	public void CacheIcon(string IconName, Bitmap icon)
	{
		if (!Icons.ContainsKey(IconName) && IconName.EndsWith(".tga"))
		{
			Icons.Add(IconName, icon);
		}
		Size imageSize = imageList.ImageSize;
		if (icon.Width != imageSize.Width)
		{
			Size imageSize2 = imageList.ImageSize;
			icon = ResizeImage(icon, imageList.ImageSize.Width, imageSize2.Height);
		}
		AddIconToImageListAndNotify(IconName, icon);
	}

	public void AddIconToImageListAndNotify(string iconName, Bitmap icon)
	{
		if (!_disposed && !PreparedForDispose && !string.IsNullOrEmpty(iconName))
		{
			if (!imageList.Images.ContainsKey(iconName))
			{
				imageList.Images.Add(iconName, icon);
				refreshItemsDebouncer?.Schedule();
			}
			GC.KeepAlive(this);
		}
	}

	public Image GetIconByIndex(int index_in_file)
	{
		Bitmap bitmap = null;
		string key = IconsNames[index_in_file];
		bitmap = null;
		if (Icons.TryGetValue(key, out bitmap))
		{
			GC.KeepAlive(this);
			return bitmap;
		}
		return UnknownIcon;
	}

	public Point GetIconCoords(string IconName, int line_icons_count)
	{
		int value = 0;
		IconsNamesDict.TryGetValue(IconName, out value);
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
