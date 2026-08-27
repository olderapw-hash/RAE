using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

internal sealed class OrpheaReleaseNotesForm : Form
{
	private readonly ComboBox channel = new ComboBox();
	private readonly Button refresh = new Button();
	private readonly Panel releasesViewport = new Panel();
	private readonly FlowLayoutPanel releases = new FlowLayoutPanel();
	private readonly OrpheaDarkScrollBar releasesScroll = new OrpheaDarkScrollBar();
	private readonly Label status = new Label();
	private bool loading;

	internal OrpheaReleaseNotesForm()
	{
		Text = "Orphea Core — Notas de atualização";
		StartPosition = FormStartPosition.CenterParent;
		ClientSize = new Size(860, 650);
		MinimumSize = new Size(760, 560);
		BackColor = Color.FromArgb(9, 15, 24);
		ForeColor = Color.FromArgb(242, 246, 252);
		Font = new Font("Segoe UI", 9F);
		Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		AutoScaleMode = AutoScaleMode.Dpi;

		var header = new Panel { Dock = DockStyle.Top, Height = 154, BackColor = Color.FromArgb(12, 23, 39), Padding = new Padding(32, 24, 32, 18) };
		var logo = new PictureBox { Location = new Point(32, 24), Size = new Size(58, 58), SizeMode = PictureBoxSizeMode.Zoom, Image = LoadLogo() };
		var brand = new Label { AutoSize = true, Location = new Point(106, 27), Font = new Font("Segoe UI Semibold", 18F), Text = "ORPHEA ", ForeColor = Color.White };
		var core = new Label { AutoSize = true, Location = new Point(214, 27), Font = new Font("Segoe UI Semibold", 18F), Text = "CORE", ForeColor = Color.FromArgb(52, 120, 246) };
		var heading = new Label { AutoSize = true, Location = new Point(106, 65), Font = new Font("Segoe UI Semibold", 13F), Text = "Notas de atualização" };
		var subtitle = new Label { AutoSize = true, Location = new Point(106, 96), ForeColor = Color.FromArgb(143, 157, 178), Text = "Acompanhe melhorias, correções e versões publicadas para seu canal." };
		header.Controls.AddRange(new Control[] { logo, brand, core, heading, subtitle });

		var toolbar = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Color.FromArgb(9, 15, 24), Padding = new Padding(32, 16, 32, 10) };
		var channelLabel = new Label { AutoSize = true, Location = new Point(32, 22), Text = "Canal", ForeColor = Color.FromArgb(184, 196, 214), Font = new Font("Segoe UI Semibold", 9F) };
		channel.DropDownStyle = ComboBoxStyle.DropDownList;
		channel.DrawMode = DrawMode.OwnerDrawFixed;
		channel.ItemHeight = 24;
		channel.BackColor = Color.FromArgb(17, 27, 43);
		channel.ForeColor = Color.FromArgb(229, 236, 247);
		channel.DrawItem += DrawChannelItem;
		channel.Items.AddRange(new object[] { "Estável", "Beta" });
		channel.SelectedIndex = OrpheaUpdatePreferences.IsBeta ? 1 : 0;
		channel.Location = new Point(90, 17);
		channel.Size = new Size(220, 28);
		channel.SelectedIndexChanged += async delegate { if (Visible) await LoadNotesAsync(); };
		refresh.Text = "Atualizar";
		refresh.FlatStyle = FlatStyle.Flat;
		refresh.FlatAppearance.BorderColor = Color.FromArgb(42, 62, 88);
		refresh.ForeColor = Color.FromArgb(220, 229, 241);
		refresh.BackColor = Color.FromArgb(17, 27, 43);
		refresh.Cursor = Cursors.Hand;
		refresh.Location = new Point(322, 16);
		refresh.Size = new Size(105, 31);
		refresh.Click += async delegate { await LoadNotesAsync(); };
		status.AutoSize = false;
		status.TextAlign = ContentAlignment.MiddleRight;
		status.ForeColor = Color.FromArgb(120, 139, 164);
		status.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		status.Location = new Point(535, 16);
		status.Size = new Size(290, 31);
		toolbar.Controls.AddRange(new Control[] { channelLabel, channel, refresh, status });

		releasesViewport.Dock = DockStyle.Fill;
		releasesViewport.BackColor = Color.FromArgb(9, 15, 24);
		releasesViewport.Padding = new Padding(0);
		releasesViewport.MouseWheel += ReleasesMouseWheel;

		releases.AutoScroll = false;
		releases.AutoSize = true;
		releases.AutoSizeMode = AutoSizeMode.GrowAndShrink;
		releases.FlowDirection = FlowDirection.TopDown;
		releases.WrapContents = false;
		releases.Padding = new Padding(32, 10, 24, 28);
		releases.BackColor = Color.FromArgb(9, 15, 24);
		releases.Location = Point.Empty;
		releases.MouseWheel += ReleasesMouseWheel;
		releasesScroll.Dock = DockStyle.Right;
		releasesScroll.Width = 12;
		releasesScroll.ValueChanged += delegate { releases.Top = -releasesScroll.Value; };
		releasesViewport.Controls.Add(releases);
		releasesViewport.Controls.Add(releasesScroll);
		releasesViewport.Resize += delegate { ResizeCards(); };

		Controls.Add(releasesViewport);
		Controls.Add(toolbar);
		Controls.Add(header);
		Shown += async delegate { await LoadNotesAsync(); };
	}

	private async Task LoadNotesAsync()
	{
		if (loading) return;
		loading = true;
		refresh.Enabled = false;
		status.Text = "Carregando notas...";
		releases.Controls.Clear();
		try
		{
			string selected = channel.SelectedIndex == 1 ? "beta" : "stable";
			List<OrpheaReleaseNotesClient.ReleaseNote> notes = await Task.Run(() => OrpheaReleaseNotesClient.Load(selected));
			if (notes.Count == 0)
			{
				releases.Controls.Add(CreateEmptyState("Nenhuma nota publicada neste canal."));
			}
			else
			{
				for (int index = 0; index < notes.Count; index++) releases.Controls.Add(CreateReleaseCard(notes[index], index == 0));
			}
			status.Text = notes.Count + (notes.Count == 1 ? " versão publicada" : " versões publicadas");
		}
		catch (Exception ex)
		{
			releases.Controls.Add(CreateEmptyState(ex.Message));
			status.Text = "Falha ao carregar";
		}
		finally
		{
			loading = false;
			refresh.Enabled = true;
			ResizeCards();
		}
	}

	private void DrawChannelItem(object sender, DrawItemEventArgs e)
	{
		if (e.Index < 0) return;
		bool selected = (e.State & DrawItemState.Selected) != 0;
		using (var background = new SolidBrush(selected ? Color.FromArgb(40, 103, 210) : Color.FromArgb(17, 27, 43)))
		using (var foreground = new SolidBrush(Color.FromArgb(229, 236, 247)))
		{
			e.Graphics.FillRectangle(background, e.Bounds);
			e.Graphics.DrawString(channel.Items[e.Index].ToString(), channel.Font, foreground, e.Bounds.Left + 8, e.Bounds.Top + 4);
		}
	}

	private void ReleasesMouseWheel(object sender, MouseEventArgs e)
	{
		releasesScroll.Value -= Math.Sign(e.Delta) * 72;
	}

	private Control CreateReleaseCard(OrpheaReleaseNotesClient.ReleaseNote note, bool latest)
	{
		var card = new Panel { Height = 150, Margin = new Padding(0, 0, 0, 14), Padding = new Padding(22), BackColor = Color.FromArgb(16, 26, 42), Tag = "release-card" };
		var version = new Label { AutoSize = true, Location = new Point(22, 18), Font = new Font("Segoe UI Semibold", 14F), ForeColor = Color.White, Text = "Versão " + note.version };
		var badge = new Label { AutoSize = false, Size = new Size(104, 26), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Semibold", 8F), Text = latest ? "MAIS RECENTE" : (note.mandatory ? "OBRIGATÓRIA" : "PUBLICADA"), BackColor = latest ? Color.FromArgb(35, 92, 190) : Color.FromArgb(29, 48, 72), ForeColor = Color.FromArgb(224, 235, 252) };
		DateTime date;
		string dateText = DateTime.TryParse(note.created_at, out date) ? date.ToLocalTime().ToString("dd/MM/yyyy 'às' HH:mm") : note.created_at;
		var meta = new Label { AutoSize = true, Location = new Point(22, 53), ForeColor = Color.FromArgb(116, 137, 164), Text = (note.channel == "beta" ? "Canal Beta" : "Canal Estável") + "  •  " + dateText + (note.mandatory ? "  •  Atualização obrigatória" : "") };
		var text = new Label { Location = new Point(22, 82), Size = new Size(730, 48), AutoEllipsis = true, ForeColor = Color.FromArgb(211, 220, 233), Font = new Font("Segoe UI", 9.5F), Text = string.IsNullOrWhiteSpace(note.changelog) ? "Aprimoramentos de estabilidade e segurança." : note.changelog.Trim() };
		card.Controls.AddRange(new Control[] { version, badge, meta, text });
		card.Resize += delegate
		{
			badge.Location = new Point(Math.Min(version.Right + 14, card.ClientSize.Width - badge.Width - 22), 18);
			text.Width = Math.Max(180, card.ClientSize.Width - 44);
			meta.MaximumSize = new Size(Math.Max(180, card.ClientSize.Width - 44), 0);
		};
		return card;
	}

	private Control CreateEmptyState(string message)
	{
		return new Label { Height = 150, Margin = new Padding(0), Padding = new Padding(24), TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(143, 157, 178), BackColor = Color.FromArgb(16, 26, 42), Font = new Font("Segoe UI", 10F), Text = message, Tag = "release-card" };
	}

	private void ResizeCards()
	{
		int viewportWidth = Math.Max(320, releasesViewport.ClientSize.Width - releasesScroll.Width);
		releases.Width = viewportWidth;
		int width = Math.Max(300, viewportWidth - releases.Padding.Horizontal);
		foreach (Control control in releases.Controls) control.Width = width;
		releases.PerformLayout();
		int contentHeight = releases.PreferredSize.Height;
		releasesScroll.Maximum = Math.Max(0, contentHeight - releasesViewport.ClientSize.Height);
		releasesScroll.LargeChange = Math.Max(80, releasesViewport.ClientSize.Height);
		if (releasesScroll.Value > releasesScroll.Maximum) releasesScroll.Value = releasesScroll.Maximum;
		releasesScroll.Visible = releasesScroll.Maximum > 0;
	}

	private static Image LoadLogo()
	{
		try
		{
			Assembly assembly = Assembly.GetExecutingAssembly();
			foreach (string name in assembly.GetManifestResourceNames())
			{
				if (!name.EndsWith("orphea-core-logo.png", StringComparison.OrdinalIgnoreCase)) continue;
				using (Stream stream = assembly.GetManifestResourceStream(name))
				using (var source = stream == null ? null : new Bitmap(stream)) return source == null ? null : new Bitmap(source);
			}
		}
		catch { }
		return SystemIcons.Application.ToBitmap();
	}
}

internal sealed class OrpheaDarkScrollBar : Control
{
	private int maximum;
	private int currentValue;
	private bool dragging;
	private int dragOffset;

	internal event EventHandler ValueChanged;
	internal int LargeChange { get; set; } = 100;
	internal int Maximum { get { return maximum; } set { maximum = Math.Max(0, value); Value = currentValue; Invalidate(); } }
	internal int Value
	{
		get { return currentValue; }
		set
		{
			int next = Math.Max(0, Math.Min(maximum, value));
			if (next == currentValue) return;
			currentValue = next;
			Invalidate();
			ValueChanged?.Invoke(this, EventArgs.Empty);
		}
	}

	internal OrpheaDarkScrollBar()
	{
		SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
		BackColor = Color.FromArgb(9, 15, 24);
		Cursor = Cursors.Hand;
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		if (maximum <= 0) return;
		Rectangle thumb = ThumbRectangle();
		using (var brush = new SolidBrush(Color.FromArgb(66, 85, 112))) e.Graphics.FillRectangle(brush, thumb);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		Rectangle thumb = ThumbRectangle();
		if (thumb.Contains(e.Location)) { dragging = true; dragOffset = e.Y - thumb.Top; Capture = true; }
		else Value = e.Y < thumb.Top ? Value - LargeChange : Value + LargeChange;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (!dragging || maximum <= 0) return;
		int thumbHeight = ThumbRectangle().Height;
		int travel = Math.Max(1, ClientSize.Height - thumbHeight);
		Value = (int)Math.Round(Math.Max(0, Math.Min(travel, e.Y - dragOffset)) * maximum / (double)travel);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		dragging = false;
		Capture = false;
	}

	private Rectangle ThumbRectangle()
	{
		int total = maximum + Math.Max(1, LargeChange);
		int height = Math.Max(38, ClientSize.Height * LargeChange / total);
		height = Math.Min(ClientSize.Height, height);
		int travel = Math.Max(0, ClientSize.Height - height);
		int top = maximum == 0 ? 0 : (int)Math.Round(travel * currentValue / (double)maximum);
		return new Rectangle(3, top, Math.Max(4, Width - 6), height);
	}
}
