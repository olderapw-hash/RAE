using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RSGlobal;

public class ElipseFormAngles
{
	private int x;

	private int y;

	private GraphicsPath gp;

	private Form form;

	public ElipseFormAngles(Form form)
	{
		this.form = form;
		gp = new GraphicsPath();
		Rectangle rect = new Rectangle(0, 0, form.Width, form.Height);
		gp.AddRectangle(rect);
		CutLines("left_up", 6, 5, 4, 3, 2, 1);
		CutLines("left_down", 7, 6, 5, 4, 3, 2, 1);
		CutLines("right_up", 6, 5, 4, 3, 2, 1);
		CutLines("right_down", 7, 6, 5, 4, 3, 2, 1);
		form.Region = new Region(gp);
		GC.KeepAlive(this);
	}

	public void CutLine(string Angle, int pix_count)
	{
		if (0 < pix_count)
		{
			int num = pix_count;
			do
			{
				Rectangle rect = new Rectangle(x, y, 1, 1);
				gp.AddRectangle(rect);
				if (Angle == "left_up")
				{
					x++;
				}
				if (Angle == "left_down")
				{
					x++;
				}
				if (Angle == "right_up")
				{
					x--;
				}
				if (Angle == "right_down")
				{
					x--;
				}
				num--;
			}
			while (num != 0);
		}
		if (Angle == "left_up")
		{
			x = 0;
			y++;
		}
		if (Angle == "left_down")
		{
			x = 0;
			y--;
		}
		if (Angle == "right_up")
		{
			x = form.Width;
			y++;
		}
		if (Angle == "right_down")
		{
			x = form.Width;
			y--;
		}
	}

	public void CutLines(string Angle, params int[] pix_counts)
	{
		if (Angle == "left_up")
		{
			x = 0;
			y = 0;
		}
		if (Angle == "left_down")
		{
			x = 0;
			y = form.Height;
		}
		if (Angle == "right_up")
		{
			x = form.Width;
			y = 0;
		}
		if (Angle == "right_down")
		{
			x = form.Width;
			y = form.Height;
		}
		int num = 0;
		if (0 < (nint)pix_counts.LongLength)
		{
			do
			{
				CutLine(Angle, pix_counts[num]);
				num++;
			}
			while (num < (nint)pix_counts.LongLength);
		}
	}
}
