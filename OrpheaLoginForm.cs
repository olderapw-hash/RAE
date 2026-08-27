using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class OrpheaLoginForm : Form
{
	private const int EmSetCueBanner = 0x1501;
	private readonly TextBox username = new TextBox();
	private readonly TextBox password = new TextBox();
	private readonly StatusDisplay status = new StatusDisplay();
	private readonly RoundedButton enter = new RoundedButton();
	private readonly VectorIcon passwordEye = new VectorIcon(VectorIcon.Kind.Eye);
	private OrpheaUserSessionClient.UserSession validatedSession;
	private bool passwordVisible;
	internal bool LoginAllowed { get; private set; }

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom, int width, int height);
	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr handle);

	internal OrpheaLoginForm()
	{
		SuspendLayout();
		Text = "Orphea Core — Login";
		StartPosition = FormStartPosition.CenterScreen;
		FormBorderStyle = FormBorderStyle.None;
		ClientSize = new Size(600, 600);
		BackColor = Color.FromArgb(9, 15, 24);
		ForeColor = Color.FromArgb(245, 247, 251);
		Font = new Font("Segoe UI", 10F);
		// The reference dimensions are physical pixels, so this form owns its layout
		// and is not enlarged again by Windows DPI autoscaling.
		AutoScaleMode = AutoScaleMode.None;
		DoubleBuffered = true;
		ShowInTaskbar = true;
		Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

		var close = new CloseButton { Location = new Point(552, 12), Size = new Size(34, 34), Cursor = Cursors.Hand, TabStop = false };
		close.Click += delegate { Close(); };

		var logo = new PictureBox { Location = new Point(154, 27), Size = new Size(54, 54), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent, Image = LoadLogo() };
		var brand = new Label { Text = "ORPHEA", AutoSize = true, Location = new Point(220, 37), Font = new Font("Segoe UI Semibold", 16.5F), ForeColor = Color.FromArgb(244, 246, 250), BackColor = Color.Transparent };
		var core = new Label { Text = "CORE", AutoSize = true, Location = new Point(329, 37), Font = new Font("Segoe UI Semibold", 16.5F), ForeColor = Color.FromArgb(52, 120, 246), BackColor = Color.Transparent };

		var title = CenteredLabel("Bem-vindo de volta", new Font("Segoe UI Semibold", 18.5F), Color.FromArgb(245, 247, 251), 105, 39);
		var subtitle = CenteredLabel("Entre com sua conta para continuar.", new Font("Segoe UI", 10F), Color.FromArgb(143, 157, 178), 144, 26);

		const int contentLeft = 55;
		const int contentWidth = 490;
		var userLabel = FieldLabel("Usuário", contentLeft, 188);
		var userHost = new RoundedInputHost { Location = new Point(contentLeft, 212), Size = new Size(contentWidth, 54) };
		var userIcon = new VectorIcon(VectorIcon.Kind.User) { Location = new Point(contentLeft + 16, 223), Size = new Size(32, 32) };
		ConfigureTextBox(username, contentLeft + 61, 228, contentWidth - 81);
		SendMessage(username.Handle, EmSetCueBanner, IntPtr.Zero, "Digite seu usuário");

		var passwordLabel = FieldLabel("Senha", contentLeft, 282);
		var passwordHost = new RoundedInputHost { Location = new Point(contentLeft, 306), Size = new Size(contentWidth, 54) };
		var passwordIcon = new VectorIcon(VectorIcon.Kind.Lock) { Location = new Point(contentLeft + 16, 317), Size = new Size(32, 32) };
		ConfigureTextBox(password, contentLeft + 61, 322, contentWidth - 123);
		password.UseSystemPasswordChar = true;
		SendMessage(password.Handle, EmSetCueBanner, IntPtr.Zero, "Digite sua senha");
		passwordEye.Location = new Point(contentLeft + contentWidth - 46, 315);
		passwordEye.Size = new Size(36, 36);
		passwordEye.Cursor = Cursors.Hand;
		passwordEye.Click += TogglePassword;

		username.Enter += delegate { userHost.IsFocused = true; };
		username.Leave += delegate { userHost.IsFocused = false; };
		password.Enter += delegate { passwordHost.IsFocused = true; };
		password.Leave += delegate { passwordHost.IsFocused = false; };

		var remember = new ModernCheckBox { Text = "Lembrar de mim", Checked = true, Location = new Point(contentLeft, 378), Size = new Size(170, 28), Cursor = Cursors.Hand };
		var forgot = new ModernLink { Text = "Esqueceu sua senha?", Location = new Point(contentLeft + contentWidth - 181, 378), Size = new Size(181, 28), Cursor = Cursors.Hand };
		forgot.Click += delegate { status.Text = "Solicite a redefinição de senha ao administrador."; status.ForeColor = Color.FromArgb(143, 157, 178); };

		enter.Text = "Abrir Orphea Core";
		enter.Location = new Point(contentLeft, 420);
		enter.Size = new Size(contentWidth, 56);
		enter.Font = new Font("Segoe UI Semibold", 11.5F);
		enter.Cursor = Cursors.Hand;
		enter.Click += Login;

		status.Location = new Point(contentLeft, 491);
		status.Size = new Size(contentWidth, 32);
		status.Font = new Font("Segoe UI", 9.5F);
		status.ForeColor = Color.FromArgb(143, 157, 178);

		var separator = new Panel { Location = new Point(contentLeft, 540), Size = new Size(contentWidth, 1), BackColor = Color.FromArgb(28, 41, 58) };
		var footer = CenteredLabel("Orphea Core © 2026  •  Ambiente protegido", new Font("Segoe UI", 8.25F), Color.FromArgb(100, 116, 141), 555, 24);

		Controls.AddRange(new Control[] { close, logo, brand, core, title, subtitle, userLabel, userHost, userIcon, username, passwordLabel, passwordHost, passwordIcon, password, passwordEye, remember, forgot, enter, status, separator, footer });
		userHost.SendToBack();
		passwordHost.SendToBack();
		userIcon.BringToFront(); username.BringToFront();
		passwordIcon.BringToFront(); password.BringToFront(); passwordEye.BringToFront();
		AcceptButton = enter;
		MouseDown += DragWindow;
		logo.MouseDown += DragWindow;
		brand.MouseDown += DragWindow;
		core.MouseDown += DragWindow;
		Resize += delegate { ApplyRoundedRegion(); };
		ResumeLayout(false);
		ApplyRoundedRegion();

		var cached = OrpheaUserSessionClient.LoadAndRefresh();
		if (cached != null) SetValidated(cached);
	}

	protected override CreateParams CreateParams
	{
		get { var parameters = base.CreateParams; parameters.ClassStyle |= 0x00020000; return parameters; }
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (var border = new Pen(Color.FromArgb(36, 107, 219), 1F))
		using (var path = RoundedPath(new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1), 16)) e.Graphics.DrawPath(border, path);
	}

	private void Login(object sender, EventArgs args)
	{
		try
		{
			enter.Enabled = false; status.Text = "Autenticando..."; Application.DoEvents();
			SetValidated(OrpheaUserSessionClient.Login(username.Text, password.Text));
		}
		catch (Exception ex)
		{
			status.Text = ex.Message; status.ForeColor = Color.FromArgb(248, 113, 113); enter.Enabled = true;
		}
	}

	private void SetValidated(OrpheaUserSessionClient.UserSession session)
	{
		validatedSession = session;
		username.Text = session.Username ?? ""; username.Enabled = false; password.Text = ""; password.Enabled = false;
		status.Text = "Conta e licença validadas com sucesso"; status.ForeColor = Color.FromArgb(50, 214, 139);
		enter.Enabled = true; enter.Text = "Abrir Orphea Core"; enter.Click -= Login; enter.Click += OpenOrphea; AcceptButton = enter;
	}

	private void OpenOrphea(object sender, EventArgs args)
	{
		if (validatedSession == null) return;
		LoginAllowed = true; DialogResult = DialogResult.OK; Close();
	}

	private void TogglePassword(object sender, EventArgs args)
	{
		passwordVisible = !passwordVisible;
		password.UseSystemPasswordChar = !passwordVisible;
		passwordEye.Selected = passwordVisible;
		password.Focus();
		password.SelectionStart = password.TextLength;
	}

	private static Label CenteredLabel(string text, Font font, Color color, int top, int height)
	{
		return new Label { Text = text, Font = font, ForeColor = color, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, top), Size = new Size(560, height) };
	}

	private static Label FieldLabel(string text, int left, int top)
	{
		return new Label { Text = text, AutoSize = true, Location = new Point(left, top), Font = new Font("Segoe UI Semibold", 9.5F), ForeColor = Color.FromArgb(228, 232, 239), BackColor = Color.Transparent };
	}

	private static void ConfigureTextBox(TextBox box, int left, int top, int width)
	{
		box.Location = new Point(left, top); box.Size = new Size(width, 27); box.BorderStyle = BorderStyle.None; box.Font = new Font("Segoe UI", 11F); box.BackColor = Color.FromArgb(13, 23, 38); box.ForeColor = Color.FromArgb(237, 242, 248);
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

	private void ApplyRoundedRegion()
	{
		IntPtr region = CreateRoundRectRgn(0, 0, Width + 1, Height + 1, 32, 32);
		try { Region = Region.FromHrgn(region); } finally { DeleteObject(region); }
	}

	private void DragWindow(object sender, MouseEventArgs e)
	{
		if (e.Button != MouseButtons.Left) return;
		Capture = false;
		Message message = Message.Create(Handle, 0xA1, new IntPtr(2), IntPtr.Zero);
		WndProc(ref message);
	}

	private static GraphicsPath RoundedPath(Rectangle rectangle, int radius)
	{
		var path = new GraphicsPath(); int diameter = radius * 2;
		path.AddArc(rectangle.Left, rectangle.Top, diameter, diameter, 180, 90); path.AddArc(rectangle.Right - diameter, rectangle.Top, diameter, diameter, 270, 90); path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90); path.AddArc(rectangle.Left, rectangle.Bottom - diameter, diameter, diameter, 90, 90); path.CloseFigure(); return path;
	}

	private sealed class RoundedInputHost : Control
	{
		private bool focused;
		internal bool IsFocused { get { return focused; } set { focused = value; Invalidate(); } }
		internal RoundedInputHost() { SetStyle(ControlStyles.SupportsTransparentBackColor, true); DoubleBuffered = true; BackColor = Color.Transparent; }
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			if (IsFocused) using (var glow = new Pen(Color.FromArgb(45, 52, 120, 246), 4F)) using (var glowPath = RoundedPath(new Rectangle(2, 2, Width - 5, Height - 5), 9)) e.Graphics.DrawPath(glow, glowPath);
			using (var fill = new SolidBrush(Color.FromArgb(13, 23, 38))) using (var border = new Pen(IsFocused ? Color.FromArgb(52, 120, 246) : Color.FromArgb(48, 66, 93), IsFocused ? 1.5F : 1F)) using (var path = RoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 8)) { e.Graphics.FillPath(fill, path); e.Graphics.DrawPath(border, path); }
		}
	}

	private sealed class RoundedButton : Button
	{
		private bool hovered;
		private bool pressed;
		internal RoundedButton() { SetStyle(ControlStyles.SupportsTransparentBackColor, true); FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; DoubleBuffered = true; BackColor = Color.Transparent; ForeColor = Color.White; }
		protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { hovered = pressed = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
		protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			Color first = pressed ? Color.FromArgb(30, 94, 213) : hovered ? Color.FromArgb(52, 126, 255) : Color.FromArgb(40, 120, 255);
			Color second = pressed ? Color.FromArgb(26, 78, 180) : hovered ? Color.FromArgb(43, 112, 238) : Color.FromArgb(36, 104, 234);
			if (!Enabled) { first = Color.FromArgb(39, 63, 100); second = Color.FromArgb(31, 52, 84); }
			using (var path = RoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), 9)) using (var gradient = new LinearGradientBrush(ClientRectangle, first, second, LinearGradientMode.Vertical)) { e.Graphics.FillPath(gradient, path); TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Enabled ? Color.White : Color.FromArgb(130, 145, 165), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter); }
		}
	}

	private sealed class ModernCheckBox : Control
	{
		private bool isChecked;
		internal bool Checked { get { return isChecked; } set { isChecked = value; Invalidate(); } }
		internal ModernCheckBox() { DoubleBuffered = true; ForeColor = Color.FromArgb(224, 230, 239); Font = new Font("Segoe UI", 11F); TabStop = true; }
		protected override void OnClick(EventArgs e) { Checked = !Checked; base.OnClick(e); }
		protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; } base.OnKeyDown(e); }
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			var box = new Rectangle(1, 3, 22, 22); using (var path = RoundedPath(box, 4)) { using (var fill = new SolidBrush(Checked ? Color.FromArgb(40, 116, 240) : Color.FromArgb(13, 23, 38))) e.Graphics.FillPath(fill, path); using (var border = new Pen(Checked ? Color.FromArgb(52, 126, 255) : Color.FromArgb(48, 66, 93))) e.Graphics.DrawPath(border, path); }
			if (Checked) using (var pen = new Pen(Color.White, 2F) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { e.Graphics.DrawLine(pen, 6, 14, 11, 19); e.Graphics.DrawLine(pen, 11, 19, 19, 8); }
			TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(34, 0, Width - 34, Height), ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
		}
	}

	private sealed class ModernLink : Control
	{
		private bool hovered;
		internal ModernLink() { DoubleBuffered = true; ForeColor = Color.FromArgb(52, 133, 255); Font = new Font("Segoe UI Semibold", 10.5F); }
		protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnPaint(PaintEventArgs e) { e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit; TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, hovered ? Color.FromArgb(100, 165, 255) : ForeColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter); }
	}

	private sealed class CloseButton : Control
	{
		private bool hovered;
		internal CloseButton() { DoubleBuffered = true; }
		protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnPaint(PaintEventArgs e) { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var pen = new Pen(hovered ? Color.FromArgb(220, 228, 240) : Color.FromArgb(143, 157, 178), 1.8F) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { e.Graphics.DrawLine(pen, 11, 11, 23, 23); e.Graphics.DrawLine(pen, 23, 11, 11, 23); } }
	}

	private sealed class VectorIcon : Control
	{
		internal enum Kind { User, Lock, Eye }
		private readonly Kind kind;
		private bool selected;
		internal bool Selected { get { return selected; } set { selected = value; Invalidate(); } }
		internal VectorIcon(Kind kind) { this.kind = kind; SetStyle(ControlStyles.SupportsTransparentBackColor, true); DoubleBuffered = true; BackColor = Color.Transparent; ForeColor = Color.FromArgb(143, 157, 178); }
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using (var pen = new Pen(Selected ? Color.FromArgb(52, 120, 246) : ForeColor, 1.8F) { StartCap = LineCap.Round, EndCap = LineCap.Round })
			{
				if (kind == Kind.User) { e.Graphics.DrawEllipse(pen, 11, 4, 10, 10); e.Graphics.DrawArc(pen, 6, 16, 20, 14, 180, 180); e.Graphics.DrawLine(pen, 6, 23, 6, 28); e.Graphics.DrawLine(pen, 26, 23, 26, 28); e.Graphics.DrawLine(pen, 6, 28, 26, 28); }
				else if (kind == Kind.Lock) { e.Graphics.DrawArc(pen, 10, 3, 12, 16, 180, 180); e.Graphics.DrawRoundedRectangle(pen, new Rectangle(6, 13, 20, 16), 3); e.Graphics.DrawLine(pen, 16, 19, 16, 23); }
				else { using (var path = new GraphicsPath()) { path.AddBezier(3, 16, 9, 6, 23, 6, 33, 16); path.AddBezier(33, 16, 23, 26, 9, 26, 3, 16); e.Graphics.DrawPath(pen, path); } e.Graphics.DrawEllipse(pen, 12, 11, 9, 9); }
			}
		}
	}

	private sealed class StatusDisplay : Control
	{
		internal StatusDisplay() { SetStyle(ControlStyles.SupportsTransparentBackColor, true); DoubleBuffered = true; BackColor = Color.Transparent; }
		protected override void OnPaint(PaintEventArgs e)
		{
			if (string.IsNullOrWhiteSpace(Text)) return; e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			Size textSize = TextRenderer.MeasureText(Text, Font); int iconSize = 24; int gap = 12; int start = Math.Max(0, (Width - textSize.Width - iconSize - gap) / 2); var icon = new Rectangle(start, (Height - iconSize) / 2, iconSize, iconSize);
			using (var pen = new Pen(ForeColor, 1.7F)) { e.Graphics.DrawEllipse(pen, icon); if (ForeColor.G > ForeColor.R) { e.Graphics.DrawLine(pen, start + 6, icon.Top + 12, start + 10, icon.Top + 16); e.Graphics.DrawLine(pen, start + 10, icon.Top + 16, start + 18, icon.Top + 8); } }
			TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(start + iconSize + gap, 0, textSize.Width + 4, Height), ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
		}
	}
}

internal static class OrpheaGraphicsExtensions
{
	internal static void DrawRoundedRectangle(this Graphics graphics, Pen pen, Rectangle rectangle, int radius)
	{
		using (var path = new GraphicsPath())
		{
			int diameter = radius * 2; path.AddArc(rectangle.Left, rectangle.Top, diameter, diameter, 180, 90); path.AddArc(rectangle.Right - diameter, rectangle.Top, diameter, diameter, 270, 90); path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90); path.AddArc(rectangle.Left, rectangle.Bottom - diameter, diameter, diameter, 90, 90); path.CloseFigure(); graphics.DrawPath(pen, path);
		}
	}
}
