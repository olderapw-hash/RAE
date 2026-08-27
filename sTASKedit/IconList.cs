using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using DDS;
using package;

namespace sTASKedit;

public class IconList : IDisposable
{
	public Size IconSize;

	private int RowCount;

	private int ColumnCount;

	public Dictionary<string, Image> Icons;

	[CLSCompliant(false)]
	public IconList(package.FileInfo[] FileTable, string SurfacesParh, string IconListName)
	{
		CreatIconList(FileTable, SurfacesParh, IconListName);
	}

	private void CreatIconList(package.FileInfo[] FileTable, string SurfacesParh, string IconListName)
	{
		StreamReader streamReader = new StreamReader(Functions.GetFile(FileTable, SurfacesParh, "-pw", IconListName + ".txt"), Encoding.GetEncoding("GBK"));
		List<string> list = new List<string>();
		while (!streamReader.EndOfStream)
		{
			string text = streamReader.ReadLine();
			if (text != "" && !text.StartsWith("/") && !text.StartsWith("#"))
			{
				list.Add(text.ToLower());
			}
		}
		IconSize = new Size(Convert.ToInt32(list[0]), Convert.ToInt32(list[1]));
		RowCount = Convert.ToInt32(list[2]);
		ColumnCount = Convert.ToInt32(list[3]);
		list.RemoveRange(0, 4);
		streamReader.Close();
		MemoryStream file = Functions.GetFile(FileTable, SurfacesParh, "-pw", IconListName + ".dds");
		BinaryReader binaryReader = new BinaryReader(file);
		byte[] array = new byte[file.Length];
		array = binaryReader.ReadBytes(array.Length);
		using DDSImage dDSImage = new DDSImage(array);
		Bitmap bitmapImage = dDSImage.BitmapImage;
		array = null;
		file.Close();
		binaryReader.Close();
		int num = 0;
		Icons = new Dictionary<string, Image>();
		for (int i = 0; i <= RowCount; i++)
		{
			if (num >= list.Count)
			{
				break;
			}
			for (int j = 0; j < ColumnCount; j++)
			{
				if (num >= list.Count)
				{
					break;
				}
				using Image image = bitmapImage.Clone(new Rectangle(IconSize.Width * j, IconSize.Height * i, IconSize.Width, IconSize.Height), bitmapImage.PixelFormat);
				Image image2 = new Bitmap(GlobalProgramData.ElementIconWidth, GlobalProgramData.ElementIconHeight);
				using (Graphics graphics = Graphics.FromImage(image2))
				{
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics.DrawImage(image, 0, 0, GlobalProgramData.ElementIconWidth, GlobalProgramData.ElementIconHeight);
				}
				Icons.Add(list[num], image2);
				num++;
			}
		}
	}

	public void Dispose()
	{
		if (Icons == null) return;
		foreach (Image image in Icons.Values) image?.Dispose();
		Icons.Clear();
	}
}
