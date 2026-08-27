using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

internal enum OrpheaTheme
{
	Light,
	Dark
}

internal sealed class OrpheaThemeManager
{
	private sealed class ControlColors
	{
		public Color BackColor;
		public Color ForeColor;
	}

	private readonly Dictionary<Control, ControlColors> original = new Dictionary<Control, ControlColors>();
	private readonly Dictionary<DataGridView, DataGridViewCellStyle[]> gridStyles = new Dictionary<DataGridView, DataGridViewCellStyle[]>();
	private readonly Dictionary<DataGridView, DataGridViewCellStyle[]> columnStyles = new Dictionary<DataGridView, DataGridViewCellStyle[]>();
	private readonly Dictionary<ToolStripItem, Color> itemColors = new Dictionary<ToolStripItem, Color>();
	private readonly Dictionary<ToolStripDropDownItem, ControlColors> dropDownColors = new Dictionary<ToolStripDropDownItem, ControlColors>();
	private readonly HashSet<DataGridView> themedGrids = new HashSet<DataGridView>();
	private readonly HashSet<WebBrowser> themedBrowsers = new HashSet<WebBrowser>();
	private readonly Dictionary<TabPage, bool> tabPageVisualStyles = new Dictionary<TabPage, bool>();
	private readonly Dictionary<TabControl, TabDrawMode> tabDrawModes = new Dictionary<TabControl, TabDrawMode>();
	private readonly HashSet<TabControl> themedTabs = new HashSet<TabControl>();
	private readonly Dictionary<TabControl, DarkTabHeaderWindow> tabHeaderWindows = new Dictionary<TabControl, DarkTabHeaderWindow>();
	private readonly string settingsFile = Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"OrpheaCore", "theme.txt");

	public OrpheaTheme Current { get; private set; }

	public OrpheaThemeManager(Control root)
	{
		Capture(root);
		Current = Load();
	}

	public void Apply(Control root, OrpheaTheme theme, bool save)
	{
		Current = theme;
		if (theme == OrpheaTheme.Light)
			Restore(root);
		else
			ApplyDark(root);

		if (save)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(settingsFile));
			File.WriteAllText(settingsFile, theme.ToString());
		}
		root.Invalidate(true);
	}

	private OrpheaTheme Load()
	{
		try
		{
			OrpheaTheme value;
			if (Enum.TryParse(File.ReadAllText(settingsFile).Trim(), true, out value)) return value;
		}
		catch { }
		return OrpheaTheme.Light;
	}

	private void Capture(Control control)
	{
		if (!original.ContainsKey(control))
			original.Add(control, new ControlColors { BackColor = control.BackColor, ForeColor = control.ForeColor });
		var grid = control as DataGridView;
		if (grid != null && !gridStyles.ContainsKey(grid))
		{
			gridStyles.Add(grid, new[] { grid.DefaultCellStyle.Clone(), grid.ColumnHeadersDefaultCellStyle.Clone(), grid.RowHeadersDefaultCellStyle.Clone() });
			var columns = new DataGridViewCellStyle[grid.Columns.Count];
			for (int i = 0; i < grid.Columns.Count; i++) columns[i] = grid.Columns[i].DefaultCellStyle.Clone();
			columnStyles.Add(grid, columns);
		}
		var strip = control as ToolStrip;
		if (strip != null)
			foreach (ToolStripItem item in strip.Items)
				CaptureToolItem(item);
		var tabPage = control as TabPage;
		if (tabPage != null && !tabPageVisualStyles.ContainsKey(tabPage)) tabPageVisualStyles.Add(tabPage, tabPage.UseVisualStyleBackColor);
		var tabs = control as TabControl;
		if (tabs != null && !tabDrawModes.ContainsKey(tabs)) tabDrawModes.Add(tabs, tabs.DrawMode);
		foreach (Control child in control.Controls) Capture(child);
	}

	private void Restore(Control control)
	{
		ControlColors colors;
		if (original.TryGetValue(control, out colors))
		{
			control.BackColor = colors.BackColor;
			control.ForeColor = colors.ForeColor;
		}
		if (control is ToolStrip strip)
		{
			strip.RenderMode = ToolStripRenderMode.ManagerRenderMode;
			foreach (ToolStripItem item in strip.Items) RestoreToolItem(item);
		}
		var grid = control as DataGridView;
		DataGridViewCellStyle[] styles;
		if (grid != null && gridStyles.TryGetValue(grid, out styles))
		{
			grid.EnableHeadersVisualStyles = true;
			grid.DefaultCellStyle = styles[0].Clone();
			grid.ColumnHeadersDefaultCellStyle = styles[1].Clone();
			grid.RowHeadersDefaultCellStyle = styles[2].Clone();
			DataGridViewCellStyle[] columns;
			if (columnStyles.TryGetValue(grid, out columns))
				for (int i = 0; i < columns.Length && i < grid.Columns.Count; i++) grid.Columns[i].DefaultCellStyle = columns[i].Clone();
		}
		if (grid != null && themedGrids.Remove(grid)) grid.CellFormatting -= Grid_CellFormatting;
		var tabPage = control as TabPage;
		bool useVisualStyle;
		if (tabPage != null && tabPageVisualStyles.TryGetValue(tabPage, out useVisualStyle)) tabPage.UseVisualStyleBackColor = useVisualStyle;
		var tabs = control as TabControl;
		TabDrawMode drawMode;
		if (tabs != null && tabDrawModes.TryGetValue(tabs, out drawMode)) tabs.DrawMode = drawMode;
		if (tabs != null && themedTabs.Remove(tabs)) tabs.DrawItem -= Tabs_DrawItem;
		DarkTabHeaderWindow headerWindow;
		if (tabs != null && tabHeaderWindows.TryGetValue(tabs, out headerWindow))
		{
			headerWindow.ReleaseHandle();
			tabHeaderWindows.Remove(tabs);
		}
		foreach (Control child in control.Controls) Restore(child);
	}

	private void ApplyDark(Control control)
	{
		Color surface = Color.FromArgb(24, 27, 34);
		Color panel = Color.FromArgb(31, 35, 44);
		Color input = Color.FromArgb(18, 20, 26);
		Color text = Color.FromArgb(232, 235, 242);

		if (control is Form || control is UserControl || control is Panel || control is SplitContainer || control is TabControl || control is TabPage || control is GroupBox || control is TableLayoutPanel)
		{
			control.BackColor = surface;
			control.ForeColor = text;
		}
		var darkTabPage = control as TabPage;
		if (darkTabPage != null) darkTabPage.UseVisualStyleBackColor = false;
		var darkTabs = control as TabControl;
		if (darkTabs != null)
		{
			darkTabs.DrawMode = TabDrawMode.OwnerDrawFixed;
			if (themedTabs.Add(darkTabs)) darkTabs.DrawItem += Tabs_DrawItem;
			if (!tabHeaderWindows.ContainsKey(darkTabs))
			{
				var headerWindow = new DarkTabHeaderWindow(darkTabs);
				headerWindow.AssignHandle(darkTabs.Handle);
				tabHeaderWindows.Add(darkTabs, headerWindow);
			}
		}
		else if (control is TextBoxBase || control is ListBox || control is TreeView || control is ComboBox || control is NumericUpDown || control is CheckedListBox)
		{
			control.BackColor = input;
			control.ForeColor = text;
		}
		else if (control is Button || control is CheckBox || control is RadioButton || control is Label)
		{
			control.BackColor = panel;
			control.ForeColor = text;
		}

		var grid = control as DataGridView;
		if (grid != null)
		{
			grid.BackgroundColor = surface;
			grid.GridColor = Color.FromArgb(65, 70, 82);
			grid.EnableHeadersVisualStyles = false;
			grid.ColumnHeadersDefaultCellStyle.BackColor = panel;
			grid.ColumnHeadersDefaultCellStyle.ForeColor = text;
			grid.RowHeadersDefaultCellStyle.BackColor = panel;
			grid.RowHeadersDefaultCellStyle.ForeColor = text;
			grid.DefaultCellStyle.BackColor = input;
			grid.DefaultCellStyle.ForeColor = text;
			grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 88, 178);
			grid.DefaultCellStyle.SelectionForeColor = Color.White;
			foreach (DataGridViewColumn column in grid.Columns)
			{
				column.DefaultCellStyle.BackColor = input;
				column.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 88, 178);
			}
			if (themedGrids.Add(grid)) grid.CellFormatting += Grid_CellFormatting;
		}

		var browser = control as WebBrowser;
		if (browser != null)
		{
			ApplyBrowserDark(browser);
			if (themedBrowsers.Add(browser)) browser.DocumentCompleted += delegate { if (Current == OrpheaTheme.Dark) ApplyBrowserDark(browser); };
		}

		var strip = control as ToolStrip;
		if (strip != null)
		{
			strip.BackColor = panel;
			strip.ForeColor = text;
			strip.Renderer = new ToolStripProfessionalRenderer(new OrpheaDarkColorTable());
			foreach (ToolStripItem item in strip.Items) ApplyDarkToolItem(item, text, panel);
		}

		foreach (Control child in control.Controls) ApplyDark(child);
	}

	private void CaptureToolItem(ToolStripItem item)
	{
		if (!itemColors.ContainsKey(item)) itemColors.Add(item, item.ForeColor);
		var menu = item as ToolStripDropDownItem;
		if (menu != null)
		{
			if (!dropDownColors.ContainsKey(menu))
				dropDownColors.Add(menu, new ControlColors { BackColor = menu.DropDown.BackColor, ForeColor = menu.DropDown.ForeColor });
			foreach (ToolStripItem child in menu.DropDownItems) CaptureToolItem(child);
		}
	}

	private void RestoreToolItem(ToolStripItem item)
	{
		Color color;
		if (itemColors.TryGetValue(item, out color)) item.ForeColor = color;
		var menu = item as ToolStripDropDownItem;
		if (menu != null)
		{
			ControlColors colors;
			if (dropDownColors.TryGetValue(menu, out colors))
			{
				menu.DropDown.BackColor = colors.BackColor;
				menu.DropDown.ForeColor = colors.ForeColor;
			}
			menu.DropDown.RenderMode = ToolStripRenderMode.ManagerRenderMode;
			foreach (ToolStripItem child in menu.DropDownItems) RestoreToolItem(child);
		}
	}

	private void ApplyDarkToolItem(ToolStripItem item, Color text, Color panel)
	{
		if (!(item.Tag is string tag) || tag != "orphea-accent") item.ForeColor = text;
		var menu = item as ToolStripDropDownItem;
		if (menu == null) return;
		menu.DropDown.BackColor = panel;
		menu.DropDown.ForeColor = text;
		menu.DropDown.Renderer = new ToolStripProfessionalRenderer(new OrpheaDarkColorTable());
		foreach (ToolStripItem child in menu.DropDownItems) ApplyDarkToolItem(child, text, panel);
	}

	private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
	{
		if (Current != OrpheaTheme.Dark || e.CellStyle == null) return;
		if (e.CellStyle.SelectionBackColor.IsEmpty) e.CellStyle.SelectionBackColor = Color.FromArgb(52, 88, 178);
		if (e.CellStyle.BackColor.GetBrightness() > 0.42f) e.CellStyle.BackColor = Color.FromArgb(18, 20, 26);
		Color foreground = e.CellStyle.ForeColor;
		// Mantém cores vivas de itens/referências; clareia somente preto e cinza sem contraste.
		if (foreground.GetBrightness() < 0.38f && foreground.GetSaturation() < 0.35f)
			e.CellStyle.ForeColor = Color.FromArgb(232, 235, 242);
	}

	private static void ApplyBrowserDark(WebBrowser browser)
	{
		try
		{
			if (browser.Document == null) return;
			browser.Document.BackColor = Color.FromArgb(18, 20, 26);
			browser.Document.ForeColor = Color.FromArgb(232, 235, 242);
			if (browser.Document.Body != null)
				browser.Document.Body.Style = "background:#12141a;color:#e8ebf2;margin:6px;";
		}
		catch { }
	}

	private void Tabs_DrawItem(object sender, DrawItemEventArgs e)
	{
		var tabs = sender as TabControl;
		if (tabs == null || e.Index < 0 || e.Index >= tabs.TabPages.Count) return;
		bool selected = e.Index == tabs.SelectedIndex;
		Color background = selected ? Color.FromArgb(48, 55, 70) : Color.FromArgb(25, 29, 37);
		using (var brush = new SolidBrush(background)) e.Graphics.FillRectangle(brush, e.Bounds);
		TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, e.Bounds,
			Color.FromArgb(238, 241, 247), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
	}

	private sealed class DarkTabHeaderWindow : NativeWindow
	{
		private readonly TabControl tabs;
		internal DarkTabHeaderWindow(TabControl tabs) { this.tabs = tabs; }

		protected override void WndProc(ref Message m)
		{
			base.WndProc(ref m);
			if (m.Msg != 0x000F || tabs.IsDisposed || tabs.TabCount == 0) return;
			try
			{
				Rectangle last = tabs.GetTabRect(tabs.TabCount - 1);
				int headerBottom = Math.Max(last.Bottom + 2, tabs.DisplayRectangle.Top);
				Rectangle emptyHeader = new Rectangle(last.Right, 0, Math.Max(0, tabs.ClientSize.Width - last.Right), headerBottom);
				using (Graphics graphics = Graphics.FromHwnd(tabs.Handle))
				using (var brush = new SolidBrush(Color.FromArgb(24, 27, 34)))
					graphics.FillRectangle(brush, emptyHeader);
			}
			catch { }
		}
	}

	private sealed class OrpheaDarkColorTable : ProfessionalColorTable
	{
		private static readonly Color Surface = Color.FromArgb(31, 35, 44);
		private static readonly Color Hover = Color.FromArgb(50, 56, 70);
		public override Color ToolStripGradientBegin => Surface;
		public override Color ToolStripGradientMiddle => Surface;
		public override Color ToolStripGradientEnd => Surface;
		public override Color MenuStripGradientBegin => Surface;
		public override Color MenuStripGradientEnd => Surface;
		public override Color ImageMarginGradientBegin => Surface;
		public override Color ImageMarginGradientMiddle => Surface;
		public override Color ImageMarginGradientEnd => Surface;
		public override Color MenuItemSelected => Hover;
		public override Color MenuItemBorder => Color.FromArgb(70, 78, 95);
		public override Color MenuBorder => Color.FromArgb(70, 78, 95);
		public override Color ToolStripDropDownBackground => Surface;
	}
}
