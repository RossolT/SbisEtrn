using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace SbisEtrn.Forms
{
    /// <summary>
    /// Панель со скруглёнными углами, заливкой и тонкой рамкой.
    /// </summary>
    public class RoundedPanel : Panel
    {
        private Color _fillColor = UiTheme.Card;
        private Color _borderColor = UiTheme.Border;
        private int _borderThickness = 1;
        private int _cornerRadius = 12;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            base.BackColor = _fillColor;
        }

        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; base.BackColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public int BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = Math.Max(0, value); Invalidate(); }
        }

        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color outside = UiTheme.ParentBackground(this);
            if (outside.A < 255) outside = UiTheme.Window;
            e.Graphics.Clear(outside);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var savedSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                if (rect.Width <= 0f || rect.Height <= 0f) return;

                using (var path = UiTheme.RoundedRect(rect, CornerRadius))
                {
                    using (var brush = new SolidBrush(FillColor))
                        g.FillPath(brush, path);

                    if (BorderThickness > 0 && BorderColor.A > 0)
                    {
                        using (var pen = new Pen(BorderColor, BorderThickness))
                            g.DrawPath(pen, path);
                    }
                }
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
            base.OnPaint(e);
        }
    }

    /// <summary>
    /// Квадратный логотип приложения (синий скруглённый квадрат с глифом документа).
    /// </summary>
    public class UiLogo : RoundedPanel
    {
        public UiLogo()
        {
            FillColor = UiTheme.Primary;
            BorderColor = Color.FromArgb(110, 180, 255);
            BorderThickness = 1;
            CornerRadius = 11;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var savedSmoothing = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                if (rect.Width <= 0f || rect.Height <= 0f) return;

                using (var path = UiTheme.RoundedRect(rect, CornerRadius))
                {
                    using (var brush = new LinearGradientBrush(
                               new RectangleF(0, 0, Width, Height),
                               Color.FromArgb(68, 150, 255),
                               Color.FromArgb(29, 102, 222),
                               LinearGradientMode.Vertical))
                        g.FillPath(brush, path);

                    if (BorderThickness > 0)
                    {
                        using (var pen = new Pen(BorderColor, BorderThickness))
                            g.DrawPath(pen, path);
                    }
                }

                TextRenderer.DrawText(g, UiTheme.GlyphTruck, UiTheme.LogoIconFont,
                    new Rectangle(0, 0, Width, Height), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }
    }

    public enum UiButtonKind
    {
        Primary,
        Secondary,
        Ghost,
        Danger
    }

    /// <summary>
    /// Кнопка с закруглёнными углами и собственной отрисовкой
    /// (Primary — синяя акцентная, Secondary — тёмная с рамкой, Ghost — без фона).
    /// </summary>
    public class UiButton : Button
    {
        private bool _hover;
        private bool _pressed;
        private UiButtonKind _kind = UiButtonKind.Secondary;
        private string _glyph;
        private bool _alignLeft;
        private int _cornerRadius = 8;

        public UiButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = UiTheme.BodyFont;
            ForeColor = UiTheme.Text;
            Cursor = Cursors.Hand;
        }

        public UiButtonKind Kind
        {
            get => _kind;
            set { _kind = value; Invalidate(); }
        }

        public string Glyph
        {
            get => _glyph;
            set { _glyph = value; Invalidate(); }
        }

        public bool AlignLeft
        {
            get => _alignLeft;
            set { _alignLeft = value; Invalidate(); }
        }

        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left) _pressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _pressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            var savedSmoothing = g.SmoothingMode;
            try
            {
                // Фон очищаем до включения AntiAlias: в режиме сглаживания
                // GDI+ смещает заливку на полпикселя и по верхнему/левому
                // краю контрола проступает тонкий контур.
                g.SmoothingMode = SmoothingMode.None;
                g.Clear(UiTheme.ParentBackground(this));
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                if (rect.Width <= 0f || rect.Height <= 0f) return;

                bool enabled = Enabled;
                Color fill, border, textColor, glyphColor;
                switch (Kind)
                {
                    case UiButtonKind.Primary:
                        fill = !enabled ? UiTheme.ButtonPrimaryDisabledFill
                            : _pressed ? UiTheme.PrimaryPressed
                            : _hover ? UiTheme.PrimaryHover : UiTheme.Primary;
                        border = !enabled ? UiTheme.ButtonPrimaryDisabledBorder
                            : UiTheme.PrimaryBorder;
                        textColor = !enabled ? UiTheme.ButtonPrimaryDisabledText : Color.White;
                        glyphColor = textColor;
                        break;
                    case UiButtonKind.Ghost:
                        fill = !enabled ? Color.Transparent
                            : _pressed ? UiTheme.ButtonGhostPressed
                            : _hover ? UiTheme.ButtonGhostHover : Color.Transparent;
                        border = Color.Transparent;
                        textColor = !enabled ? UiTheme.TextMuted : UiTheme.ButtonGhostText;
                        glyphColor = !enabled ? UiTheme.TextMuted : UiTheme.TextSecondary;
                        break;
                    case UiButtonKind.Danger:
                        fill = _pressed ? UiTheme.ButtonDangerPressed
                            : _hover ? UiTheme.ButtonDangerHover : UiTheme.ButtonDangerFill;
                        border = UiTheme.ButtonDangerBorder;
                        textColor = UiTheme.ButtonDangerText;
                        glyphColor = textColor;
                        break;
                    default:
                        fill = !enabled ? UiTheme.ButtonDisabledFill
                            : _pressed ? UiTheme.ButtonSecondaryPressed
                            : _hover ? UiTheme.ButtonSecondaryHover : UiTheme.ButtonSecondaryFill;
                        border = !enabled ? UiTheme.Border
                            : _hover ? UiTheme.BorderHover : UiTheme.BorderStrong;
                        textColor = !enabled ? UiTheme.ButtonDisabledText : UiTheme.ButtonSecondaryText;
                        glyphColor = !enabled ? UiTheme.TextMuted : UiTheme.TextSecondary;
                        break;
                }

                using (var path = UiTheme.RoundedRect(rect, CornerRadius))
                {
                    if (fill.A > 0)
                    {
                        if (Kind == UiButtonKind.Primary && enabled && !_pressed)
                        {
                            var top = _hover ? UiTheme.PrimaryLight : UiTheme.Primary;
                            var bottom = _hover ? UiTheme.Primary : UiTheme.PrimaryGradientBottom;
                            using (var brush = new LinearGradientBrush(
                                       new RectangleF(0, 0, Width, Height), top, bottom,
                                       LinearGradientMode.Vertical))
                                g.FillPath(brush, path);
                        }
                        else
                        {
                            using (var brush = new SolidBrush(fill))
                                g.FillPath(brush, path);
                        }
                    }

                    if (border.A > 0)
                    {
                        using (var pen = new Pen(border, 1f))
                            g.DrawPath(pen, path);
                    }
                }

                var font = Kind == UiButtonKind.Primary ? UiTheme.BodyBold : Font;
                string text = Text ?? string.Empty;
                bool hasGlyph = !string.IsNullOrEmpty(Glyph);
                float glyphBox = 16f;
                float gap = hasGlyph && text.Length > 0 ? 8f : 0f;

                var textSize = text.Length > 0
                    ? UiTheme.MeasureText(g, text, font)
                    : Size.Empty;
                float total = (hasGlyph ? glyphBox : 0f) + gap + textSize.Width;
                float startX = AlignLeft ? 14f : Math.Max(6f, (Width - total) / 2f);
                float cy = Height / 2f;

                if (hasGlyph)
                {
                    var glyphSize = UiTheme.MeasureText(g, Glyph, UiTheme.IconFont);
                    var glyphRect = new Rectangle(
                        (int)Math.Round(startX),
                        (int)Math.Round(cy - glyphSize.Height / 2f),
                        24, glyphSize.Height);
                    TextRenderer.DrawText(g, Glyph, UiTheme.IconFont, glyphRect, glyphColor,
                        TextFormatFlags.NoPadding | TextFormatFlags.Left |
                        TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }

                if (text.Length > 0)
                {
                    float textX = startX + (hasGlyph ? glyphBox + gap : 0f);
                    int width = Math.Max(0, (int)Math.Ceiling(
                        Width - textX - (AlignLeft ? 10f : 4f)));
                    var textRect = new Rectangle((int)Math.Round(textX), 0, width, Height);
                    TextRenderer.DrawText(g, text, font, textRect, textColor,
                        TextFormatFlags.NoPadding | TextFormatFlags.Left |
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.SingleLine);
                }
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }
    }

    /// <summary>
    /// Текстовое поле в тёмном оформлении со скруглённой рамкой.
    /// </summary>
    public class UiTextBox : RoundedPanel
    {
        private readonly TextBox _inner;

        public UiTextBox()
        {
            FillColor = UiTheme.Input;
            BorderColor = UiTheme.BorderStrong;
            CornerRadius = 8;
            Height = 32;
            Padding = new Padding(10, 6, 10, 6);
            BackColor = UiTheme.Input;

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.Input,
                ForeColor = UiTheme.Text,
                Font = UiTheme.BodyFont,
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = false
            };
            _inner.TextChanged += (s, e) => OnTextChanged(EventArgs.Empty);
            _inner.GotFocus += (s, e) =>
            {
                BorderColor = UiTheme.Primary;
                Invalidate();
            };
            _inner.LostFocus += (s, e) =>
            {
                BorderColor = UiTheme.BorderStrong;
                Invalidate();
                OnLostFocus(EventArgs.Empty);
            };
            _inner.KeyDown += (s, e) => OnKeyDown(e);
            Controls.Add(_inner);

            Click += (s, e) => _inner.Focus();
        }

        public TextBox Inner => _inner;

        public override string Text
        {
            get => _inner?.Text ?? string.Empty;
            set
            {
                if (_inner != null && _inner.Text != (value ?? string.Empty))
                    _inner.Text = value ?? string.Empty;
            }
        }

        public new event EventHandler TextChanged
        {
            add { _inner.TextChanged += value; }
            remove { _inner.TextChanged -= value; }
        }

        public bool Multiline
        {
            get => _inner.Multiline;
            set
            {
                _inner.Multiline = value;
                _inner.WordWrap = true;
                _inner.ScrollBars = ScrollBars.None;
                _inner.AcceptsReturn = value;
                Padding = value
                    ? new Padding(10, 8, 10, 8)
                    : new Padding(10, 6, 10, 6);
            }
        }

        public bool ReadOnly
        {
            get => _inner.ReadOnly;
            set
            {
                _inner.ReadOnly = value;
                _inner.ForeColor = value ? UiTheme.TextSecondary : UiTheme.Text;
            }
        }

        public bool UseSystemPasswordChar
        {
            get => _inner.UseSystemPasswordChar;
            set => _inner.UseSystemPasswordChar = value;
        }

        public HorizontalAlignment TextAlign
        {
            get => _inner.TextAlign;
            set => _inner.TextAlign = value;
        }

        public void SelectAll()
        {
            _inner.SelectAll();
        }
    }

    /// <summary>
    /// Календарь в палитре приложения для выпадающего выбора даты.
    /// </summary>
    public class UiCalendar : Control
    {
        private static readonly string[] WeekDays =
        {
            "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс"
        };

        private static readonly string[] MonthNames =
        {
            "январь", "февраль", "март", "апрель", "май", "июнь",
            "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь"
        };

        private const int Pad = 10;
        private const int HeaderH = 34;
        private const int WeekdayH = 24;
        private const int CellW = 32;
        private const int CellH = 28;
        private const int Rows = 6;

        private DateTime _selectedDate = DateTime.Today;
        private DateTime _viewMonth = new DateTime(DateTime.Today.Year,
            DateTime.Today.Month, 1);
        private DateTime? _hoverDate;
        private int _hoverNav;

        public event EventHandler DateSelected;

        public UiCalendar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            BackColor = UiTheme.Card;
            TabStop = true;
            Size = new Size(Pad * 2 + CellW * 7, Pad + HeaderH + WeekdayH + CellH * Rows + Pad);
            UiTheme.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            BackColor = UiTheme.Card;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) UiTheme.ThemeChanged -= OnThemeChanged;
            base.Dispose(disposing);
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                var d = value.Date;
                _selectedDate = d;
                _viewMonth = new DateTime(d.Year, d.Month, 1);
                Invalidate();
            }
        }

        private DateTime FirstCellDate
        {
            get
            {
                int offset = ((int)_viewMonth.DayOfWeek + 6) % 7;
                return _viewMonth.AddDays(-offset);
            }
        }

        private Rectangle PrevRect => new Rectangle(Pad, Pad + 3, 28, 28);
        private Rectangle NextRect => new Rectangle(Width - Pad - 28, Pad + 3, 28, 28);
        private int GridTop => Pad + HeaderH + WeekdayH;

        private Rectangle CellRect(int index)
        {
            int x = Pad + (index % 7) * CellW;
            int y = GridTop + (index / 7) * CellH;
            return new Rectangle(x, y, CellW, CellH);
        }

        private int NavAt(Point p)
        {
            if (PrevRect.Contains(p)) return -1;
            if (NextRect.Contains(p)) return 1;
            return 0;
        }

        private DateTime? DayAt(Point p)
        {
            if (p.X < Pad || p.X >= Pad + CellW * 7) return null;
            if (p.Y < GridTop || p.Y >= GridTop + CellH * Rows) return null;
            int col = (p.X - Pad) / CellW;
            int row = (p.Y - GridTop) / CellH;
            return FirstCellDate.AddDays(row * 7 + col);
        }

        private void ChangeMonth(int delta)
        {
            _viewMonth = _viewMonth.AddMonths(delta);
            _hoverDate = null;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int nav = NavAt(e.Location);
            DateTime? day = nav == 0 ? DayAt(e.Location) : null;
            if (nav == _hoverNav && day == _hoverDate) return;
            _hoverNav = nav;
            _hoverDate = day;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverNav != 0 || _hoverDate.HasValue)
            {
                _hoverNav = 0;
                _hoverDate = null;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || !Enabled) return;
            Focus();
            int nav = NavAt(e.Location);
            if (nav != 0)
            {
                ChangeMonth(nav);
                return;
            }

            DateTime? day = DayAt(e.Location);
            if (!day.HasValue) return;
            SelectedDate = day.Value;
            DateSelected?.Invoke(this, EventArgs.Empty);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.PageUp:
                case Keys.PageDown:
                case Keys.Enter:
                case Keys.Space:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;
            switch (e.KeyCode)
            {
                case Keys.Left:
                    SelectedDate = _selectedDate.AddDays(-1);
                    e.Handled = true;
                    break;
                case Keys.Right:
                    SelectedDate = _selectedDate.AddDays(1);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    SelectedDate = _selectedDate.AddDays(-7);
                    e.Handled = true;
                    break;
                case Keys.Down:
                    SelectedDate = _selectedDate.AddDays(7);
                    e.Handled = true;
                    break;
                case Keys.PageUp:
                    ChangeMonth(-1);
                    e.Handled = true;
                    break;
                case Keys.PageDown:
                    ChangeMonth(1);
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Space:
                    DateSelected?.Invoke(this, EventArgs.Empty);
                    e.Handled = true;
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var savedSmoothing = g.SmoothingMode;
            try
            {
                g.SmoothingMode = SmoothingMode.None;
                using (var bg = new SolidBrush(UiTheme.Card))
                    g.FillRectangle(bg, ClientRectangle);

                g.SmoothingMode = SmoothingMode.AntiAlias;

                DrawNavButton(g, PrevRect, UiTheme.GlyphChevronLeft, _hoverNav == -1);
                DrawNavButton(g, NextRect, UiTheme.GlyphChevronRight, _hoverNav == 1);

                string title = MonthNames[_viewMonth.Month - 1] + " " + _viewMonth.Year;
                title = char.ToUpperInvariant(title[0]) + title.Substring(1);
                var titleRect = new Rectangle(Pad + 34, Pad, Width - Pad * 2 - 68, HeaderH);
                TextRenderer.DrawText(g, title, UiTheme.BodyBold, titleRect, UiTheme.Text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

                for (int i = 0; i < 7; i++)
                {
                    var r = new Rectangle(Pad + i * CellW, Pad + HeaderH, CellW, WeekdayH);
                    TextRenderer.DrawText(g, WeekDays[i], UiTheme.SmallFont, r,
                        UiTheme.TextMuted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }

                DateTime first = FirstCellDate;
                DateTime today = DateTime.Today;
                for (int i = 0; i < Rows * 7; i++)
                {
                    DateTime d = first.AddDays(i);
                    var r = CellRect(i);
                    var inner = new Rectangle(r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
                    bool inMonth = d.Month == _viewMonth.Month && d.Year == _viewMonth.Year;
                    bool selected = d == _selectedDate;
                    bool isToday = d == today;
                    bool hover = _hoverDate.HasValue && _hoverDate.Value == d;

                    using (var path = UiTheme.RoundedRect(inner, 6f))
                    {
                        if (selected)
                        {
                            using (var brush = new SolidBrush(hover
                                       ? UiTheme.PrimaryHover : UiTheme.Primary))
                                g.FillPath(brush, path);
                        }
                        else if (hover)
                        {
                            using (var brush = new SolidBrush(UiTheme.RowHover))
                                g.FillPath(brush, path);
                        }
                        else if (isToday)
                        {
                            using (var pen = new Pen(UiTheme.Primary, 1f))
                                g.DrawPath(pen, path);
                        }
                    }

                    Color fg = selected
                        ? Color.White
                        : !inMonth
                            ? UiTheme.TextMuted
                            : isToday ? UiTheme.Primary : UiTheme.Text;
                    TextRenderer.DrawText(g, d.Day.ToString(), UiTheme.BodyFont, r, fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }

        private static void DrawNavButton(Graphics g, Rectangle rect, string glyph, bool hover)
        {
            if (hover)
            {
                using (var path = UiTheme.RoundedRect(rect, 6f))
                using (var brush = new SolidBrush(UiTheme.RowHover))
                    g.FillPath(brush, path);
            }
            TextRenderer.DrawText(g, glyph, UiTheme.IconFont, rect,
                hover ? UiTheme.Text : UiTheme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
    }

    /// <summary>
    /// Поле выбора даты в тёмном стиле: текст с датой и иконка календаря,
    /// по нажатию открывается тёмный календарь.
    /// </summary>
    public class UiDateField : RoundedPanel
    {
        private DateTime _value = DateTime.Today;
        private string _prefix = string.Empty;
        private Form _popup;
        private bool _hover;

        public event EventHandler ValueChanged;

        public UiDateField()
        {
            FillColor = UiTheme.Input;
            BorderColor = UiTheme.BorderStrong;
            CornerRadius = 8;
            Height = 32;
            Cursor = Cursors.Hand;
            TabStop = true;
            SetStyle(ControlStyles.Selectable, true);
        }

        public string Prefix
        {
            get => _prefix;
            set { _prefix = value ?? string.Empty; Invalidate(); }
        }

        public DateTime Value
        {
            get => _value;
            set
            {
                var d = value.Date;
                if (d.Year < 1900) d = DateTime.Today;
                if (_value == d) return;
                _value = d;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            if (_popup == null) BorderColor = UiTheme.FieldHoverBorder;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            if (_popup == null) BorderColor = UiTheme.BorderStrong;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || !Enabled) return;
            Focus();
            OpenPopup();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Space || keyData == Keys.Enter) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter ||
                (e.Alt && e.KeyCode == Keys.Down))
            {
                OpenPopup();
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;

            var iconRect = new Rectangle(Width - 28, 1, 22, Height - 2);
            TextRenderer.DrawText(g, UiTheme.GlyphCalendar, UiTheme.IconFontSmall,
                iconRect,
                Enabled ? (_hover ? UiTheme.TextSecondary : UiTheme.TextMuted) : UiTheme.Border,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            var textRect = new Rectangle(10, 1, Math.Max(0, Width - 40), Height - 2);
            string text = _prefix + _value.ToString("dd.MM.yyyy");
            TextRenderer.DrawText(g, text, UiTheme.BodyFont, textRect,
                Enabled ? UiTheme.Text : UiTheme.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine);
        }

        private void ClosePopup()
        {
            var popup = _popup;
            _popup = null;
            BorderColor = _hover ? UiTheme.FieldHoverBorder : UiTheme.BorderStrong;
            Invalidate();
            if (popup != null && !popup.IsDisposed)
            {
                try { popup.Close(); } catch { }
            }
        }

        private void OpenPopup()
        {
            if (!Enabled) return;
            ClosePopup();

            var popup = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = UiTheme.BorderStrong,
                Padding = new Padding(1),
                AutoScaleMode = AutoScaleMode.None
            };
            UiTheme.EnableDarkTitleBar(popup);

            var cal = new UiCalendar
            {
                SelectedDate = _value
            };
            popup.Controls.Add(cal);
            popup.ClientSize = new Size(cal.Width + 2, cal.Height + 2);
            cal.Dock = DockStyle.Fill;

            cal.DateSelected += (s, e) =>
            {
                Value = cal.SelectedDate.Date;
                ClosePopup();
            };
            popup.Deactivate += (s, e) => ClosePopup();
            popup.KeyPreview = true;
            popup.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    ClosePopup();
                    e.Handled = true;
                }
            };

            var location = PointToScreen(new Point(0, Height + 4));
            var screen = Screen.FromControl(this).WorkingArea;
            if (location.Y + popup.Height > screen.Bottom)
                location.Y = PointToScreen(new Point(0, 0)).Y - popup.Height - 4;
            if (location.X + popup.Width > screen.Right)
                location.X = screen.Right - popup.Width - 4;
            popup.Location = location;

            _popup = popup;
            BorderColor = UiTheme.Primary;
            Invalidate();

            var owner = FindForm();
            if (owner != null) popup.Show(owner);
            else popup.Show();
            popup.Activate();
            cal.Focus();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            ClosePopup();
            base.OnHandleDestroyed(e);
        }
    }

    /// <summary>
    /// Тёмный выпадающий список с собственной отрисовкой поля и всплывающего перечня.
    /// </summary>
    public class UiComboBox : RoundedPanel
    {
        private readonly List<object> _items = new List<object>();
        private object _dataSource;
        private string _displayMember = string.Empty;
        private string _valueMember = string.Empty;
        private int _selectedIndex = -1;
        private bool _hover;
        private bool _dropped;
        private Form _popup;
        private ListBox _listBox;
        private int _lastCloseTick;

        public event EventHandler SelectedIndexChanged;

        public UiComboBox()
        {
            FillColor = UiTheme.Input;
            BorderColor = UiTheme.BorderStrong;
            CornerRadius = 8;
            Height = 32;
            Cursor = Cursors.Hand;
            TabStop = true;
            SetStyle(ControlStyles.Selectable, true);
        }

        public object DataSource
        {
            get => _dataSource;
            set
            {
                _dataSource = value;
                _items.Clear();
                if (value != null && !(value is string) &&
                    value is System.Collections.IEnumerable enumerable)
                {
                    foreach (var item in enumerable)
                        if (item != null) _items.Add(item);
                }

                int newIndex = _items.Count > 0 ? 0 : -1;
                bool changed = newIndex != _selectedIndex;
                _selectedIndex = newIndex;
                Invalidate();
                if (changed) SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public string DisplayMember
        {
            get => _displayMember;
            set { _displayMember = value ?? string.Empty; Invalidate(); }
        }

        public string ValueMember
        {
            get => _valueMember;
            set => _valueMember = value ?? string.Empty;
        }

        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                int v = (value >= 0 && value < _items.Count) ? value : -1;
                if (v == _selectedIndex) return;
                _selectedIndex = v;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public object SelectedItem
        {
            get => (_selectedIndex >= 0 && _selectedIndex < _items.Count)
                ? _items[_selectedIndex]
                : null;
            set
            {
                if (value == null)
                {
                    SelectedIndex = -1;
                    return;
                }

                int idx = _items.IndexOf(value);
                if (idx < 0)
                {
                    string key = GetItemText(value);
                    for (int i = 0; i < _items.Count; i++)
                    {
                        if (string.Equals(GetItemText(_items[i]), key,
                                StringComparison.Ordinal))
                        {
                            idx = i;
                            break;
                        }
                    }
                }
                if (idx >= 0) SelectedIndex = idx;
            }
        }

        private static string GetMemberValue(object item, string member)
        {
            if (item == null) return string.Empty;
            if (string.IsNullOrEmpty(member)) return item.ToString();

            var type = item.GetType();
            var prop = type.GetProperty(member,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance);
            if (prop != null)
                return Convert.ToString(prop.GetValue(item, null)) ?? string.Empty;

            var field = type.GetField(member,
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance);
            if (field != null)
                return Convert.ToString(field.GetValue(item)) ?? string.Empty;

            return item.ToString();
        }

        private string GetItemText(object item)
        {
            return GetMemberValue(item, _displayMember);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            if (!_dropped) BorderColor = UiTheme.FieldHoverBorder;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            if (!_dropped) BorderColor = UiTheme.BorderStrong;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || !Enabled) return;
            if (unchecked(Environment.TickCount - _lastCloseTick) < 180) return;
            Focus();
            if (_dropped) ClosePopup();
            else OpenPopup();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Space || keyData == Keys.Enter ||
                keyData == Keys.Up || keyData == Keys.Down)
                return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;

            if (e.KeyCode == Keys.Down && e.Alt)
            {
                OpenPopup();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Space)
            {
                if (_dropped) ClosePopup(); else OpenPopup();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                if (_items.Count > 0)
                    SelectedIndex = Math.Min(_items.Count - 1, _selectedIndex + 1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                if (_items.Count > 0)
                    SelectedIndex = Math.Max(0, _selectedIndex - 1);
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;

            var arrowRect = new Rectangle(Width - 28, 1, 22, Height - 2);
            TextRenderer.DrawText(g, UiTheme.GlyphChevronDown, UiTheme.IconFontTiny,
                arrowRect,
                Enabled ? (_hover || _dropped ? UiTheme.Text : UiTheme.TextMuted)
                        : UiTheme.Border,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            string text = SelectedItem != null ? GetItemText(SelectedItem) : string.Empty;
            var textRect = new Rectangle(12, 1, Math.Max(0, Width - 42), Height - 2);
            TextRenderer.DrawText(g, text, UiTheme.BodyFont, textRect,
                Enabled ? UiTheme.Text : UiTheme.TextMuted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine);
        }

        private void ClosePopup()
        {
            if (_popup == null) return;
            var popup = _popup;
            _popup = null;
            _listBox = null;
            _dropped = false;
            _lastCloseTick = Environment.TickCount;
            BorderColor = _hover ? UiTheme.FieldHoverBorder : UiTheme.BorderStrong;
            Invalidate();
            if (!popup.IsDisposed)
            {
                try { popup.Close(); } catch { }
            }
        }

        private void OpenPopup()
        {
            if (!Enabled || _items.Count == 0) return;
            ClosePopup();

            var popup = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = UiTheme.BorderStrong,
                Padding = new Padding(1),
                AutoScaleMode = AutoScaleMode.None
            };
            UiTheme.EnableDarkTitleBar(popup);

            const int itemHeight = 28;
            var list = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.Input,
                ForeColor = UiTheme.Text,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = itemHeight,
                IntegralHeight = false,
                Font = UiTheme.BodyFont
            };
            foreach (var item in _items)
                list.Items.Add(GetItemText(item));
            if (_selectedIndex >= 0 && _selectedIndex < list.Items.Count)
                list.SelectedIndex = _selectedIndex;

            list.DrawItem += (s, args) =>
            {
                if (args.Index < 0 || args.Index >= list.Items.Count) return;
                bool selected = (args.State & DrawItemState.Selected) ==
                                DrawItemState.Selected;
                var bounds = args.Bounds;
                using (var brush = new SolidBrush(selected
                           ? UiTheme.PrimarySoft
                           : UiTheme.Input))
                    args.Graphics.FillRectangle(brush, bounds);
                var textRect = new Rectangle(bounds.X + 10, bounds.Y,
                    Math.Max(0, bounds.Width - 14), bounds.Height);
                TextRenderer.DrawText(args.Graphics,
                    Convert.ToString(list.Items[args.Index]) ?? string.Empty,
                    list.Font, textRect,
                    selected ? UiTheme.Text : UiTheme.TextSecondary,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding |
                    TextFormatFlags.SingleLine);
            };
            list.MouseDown += (s, args) =>
            {
                int index = list.IndexFromPoint(args.Location);
                if (index >= 0 && index < _items.Count)
                {
                    SelectedIndex = index;
                    ClosePopup();
                }
            };
            list.KeyDown += (s, args) =>
            {
                if (args.KeyCode == Keys.Escape)
                {
                    ClosePopup();
                    args.Handled = true;
                }
                else if (args.KeyCode == Keys.Enter)
                {
                    if (list.SelectedIndex >= 0)
                        SelectedIndex = list.SelectedIndex;
                    ClosePopup();
                    args.Handled = true;
                }
            };

            popup.Controls.Add(list);
            int visibleRows = Math.Min(_items.Count, 10);
            popup.ClientSize = new Size(Width, visibleRows * itemHeight + 2);

            var location = PointToScreen(new Point(0, Height + 2));
            var screen = Screen.FromControl(this).WorkingArea;
            if (location.Y + popup.Height > screen.Bottom)
                location.Y = PointToScreen(new Point(0, 0)).Y - popup.Height - 2;
            if (location.X + popup.Width > screen.Right)
                location.X = screen.Right - popup.Width - 4;
            popup.Location = location;

            popup.Deactivate += (s, e) => ClosePopup();

            _listBox = list;
            _popup = popup;
            _dropped = true;
            BorderColor = UiTheme.Primary;
            Invalidate();

            var owner = FindForm();
            if (owner != null) popup.Show(owner);
            else popup.Show();
            popup.Activate();
            list.Focus();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            ClosePopup();
            base.OnHandleDestroyed(e);
        }
    }
    /// <summary>
    /// Чекбокс с собственной отрисовкой в тёмной теме.
    /// </summary>
    public class UiCheckBox : CheckBox
    {
        private bool _hover;

        public UiCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = UiTheme.TextSecondary;
            Font = UiTheme.BodyFont;
            AutoSize = true;
            Cursor = Cursors.Hand;
            CheckedChanged += (s, e) => Invalidate();
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var textSize = TextRenderer.MeasureText(Text ?? string.Empty, Font);
            return new Size(24 + textSize.Width + 6, Math.Max(22, textSize.Height + 4));
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var savedSmoothing = g.SmoothingMode;
            try
            {
                // Фон заливаем без сглаживания: при AntiAlias GDI+ смещает
                // FillRectangle на полпикселя и по краям контрола остаётся
                // тёмный/светлый контур (особенно заметен при hover).
                g.SmoothingMode = SmoothingMode.None;
                if (BackColor.A == 255)
                {
                    using (var brush = new SolidBrush(BackColor))
                        g.FillRectangle(brush, ClientRectangle);
                }

                g.SmoothingMode = SmoothingMode.AntiAlias;

                int box = 16;
                var boxRect = new RectangleF(0.5f, (Height - box) / 2f, box - 1f, box - 1f);
                using (var path = UiTheme.RoundedRect(boxRect, 4f))
                {
                    using (var brush = new SolidBrush(Checked ? (_hover ? UiTheme.PrimaryHover : UiTheme.Primary) : UiTheme.Input))
                        g.FillPath(brush, path);
                    using (var pen = new Pen(Checked ? UiTheme.Primary : (_hover ? UiTheme.BorderStrong : UiTheme.Border), 1f))
                        g.DrawPath(pen, path);
                }

                if (Checked)
                {
                    var checkRect = new Rectangle(0, (Height - 14) / 2, 15, 14);
                    TextRenderer.DrawText(g, UiTheme.GlyphAccept, UiTheme.IconFontTiny, checkRect,
                        Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                }

                if (!string.IsNullOrEmpty(Text))
                {
                    var textRect = new Rectangle(24, 0, Math.Max(0, Width - 24), Height);
                    TextRenderer.DrawText(g, Text, Font, textRect,
                        Enabled ? (_hover || Checked ? UiTheme.Text : UiTheme.TextSecondary) : UiTheme.TextMuted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.SingleLine);
                }
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }
    }

    /// <summary>
    /// Радиокнопка с собственной отрисовкой в тёмной теме.
    /// </summary>
    public class UiRadioButton : RadioButton
    {
        private bool _hover;

        public UiRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = UiTheme.Text;
            Font = UiTheme.BodyFont;
            AutoSize = true;
            Cursor = Cursors.Hand;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var textSize = TextRenderer.MeasureText(Text ?? string.Empty, Font);
            return new Size(24 + textSize.Width + 6, Math.Max(24, textSize.Height + 4));
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var savedSmoothing = g.SmoothingMode;
            try
            {
                // См. комментарий в UiCheckBox: фон заливаем без сглаживания,
                // иначе по верхнему и левому краю контрола проступает контур.
                g.SmoothingMode = SmoothingMode.None;
                if (BackColor.A == 255)
                {
                    using (var brush = new SolidBrush(BackColor))
                        g.FillRectangle(brush, ClientRectangle);
                }

                g.SmoothingMode = SmoothingMode.AntiAlias;

                int d = 16;
                var circle = new RectangleF(0.5f, (Height - d) / 2f, d - 1f, d - 1f);
                using (var brush = new SolidBrush(UiTheme.Input))
                    g.FillEllipse(brush, circle);
                using (var pen = new Pen(Checked ? UiTheme.Primary : (_hover ? UiTheme.BorderStrong : UiTheme.Border), 1.5f))
                    g.DrawEllipse(pen, circle);

                if (Checked)
                {
                    var dot = new RectangleF(circle.X + 4f, circle.Y + 4f, 7f, 7f);
                    using (var brush = new SolidBrush(UiTheme.Primary))
                        g.FillEllipse(brush, dot);
                }

                if (!string.IsNullOrEmpty(Text))
                {
                    var textRect = new Rectangle(24, 0, Math.Max(0, Width - 24), Height);
                    TextRenderer.DrawText(g, Text, Font, textRect,
                        Enabled ? UiTheme.Text : UiTheme.TextMuted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.SingleLine);
                }
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }
    }

    /// <summary>
    /// Числовое поле в тёмном стиле с кнопками «вверх/вниз».
    /// </summary>
    public class UiNumberField : RoundedPanel
    {
        private readonly TextBox _inner;
        private readonly Label _up;
        private readonly Label _down;
        private decimal _value;
        private decimal _minimum;
        private decimal _maximum = 100m;
        private int _decimalPlaces;
        private bool _sync;

        public event EventHandler ValueChanged;

        public UiNumberField()
        {
            FillColor = UiTheme.Input;
            BorderColor = UiTheme.BorderStrong;
            CornerRadius = 8;
            Height = 32;
            Padding = new Padding(10, 6, 26, 6);

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.Input,
                ForeColor = UiTheme.Text,
                Font = UiTheme.BodyFont,
                Dock = DockStyle.Fill,
                Text = "0"
            };
            _inner.TextChanged += InnerOnTextChanged;
            _inner.LostFocus += (s, e) =>
            {
                BorderColor = UiTheme.BorderStrong;
                Invalidate();
                UpdateText();
            };
            _inner.GotFocus += (s, e) =>
            {
                BorderColor = UiTheme.Primary;
                Invalidate();
            };
            _inner.KeyPress += InnerOnKeyPress;

            _up = new Label
            {
                BackColor = UiTheme.Input,
                ForeColor = UiTheme.TextMuted,
                Font = UiTheme.IconFontTiny,
                Text = UiTheme.GlyphChevronUp,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _down = new Label
            {
                BackColor = UiTheme.Input,
                ForeColor = UiTheme.TextMuted,
                Font = UiTheme.IconFontTiny,
                Text = UiTheme.GlyphChevronDown,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            _up.Click += (s, e) => Step(1m);
            _down.Click += (s, e) => Step(-1m);
            _up.MouseEnter += (s, e) => { _up.ForeColor = UiTheme.Text; };
            _up.MouseLeave += (s, e) => { _up.ForeColor = UiTheme.TextMuted; };
            _down.MouseEnter += (s, e) => { _down.ForeColor = UiTheme.Text; };
            _down.MouseLeave += (s, e) => { _down.ForeColor = UiTheme.TextMuted; };

            Controls.Add(_inner);
            Controls.Add(_up);
            Controls.Add(_down);
            Click += (s, e) => _inner.Focus();
            UpdateText();
        }

        public decimal Value
        {
            get => _value;
            set
            {
                decimal v = Clamp(Round(value));
                bool changed = v != _value;
                _value = v;
                UpdateText();
                if (changed) ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public decimal Minimum
        {
            get => _minimum;
            set
            {
                _minimum = value;
                if (_maximum < _minimum) _maximum = _minimum;
                if (_value < _minimum) Value = _minimum;
                else UpdateText();
            }
        }

        public decimal Maximum
        {
            get => _maximum;
            set
            {
                _maximum = value;
                if (_minimum > _maximum) _minimum = _maximum;
                if (_value > _maximum) Value = _maximum;
                else UpdateText();
            }
        }

        public int DecimalPlaces
        {
            get => _decimalPlaces;
            set
            {
                _decimalPlaces = Math.Max(0, Math.Min(4, value));
                UpdateText();
            }
        }

        public int IntValue => (int)Math.Round(_value);

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (_up == null || _down == null) return;
            int bx = Width - 24;
            int half = Height / 2;
            _up.SetBounds(bx, 2, 20, Math.Max(8, half - 2));
            _down.SetBounds(bx, half, 20, Math.Max(8, Height - half - 2));
            _up.BringToFront();
            _down.BringToFront();
        }

        private decimal Round(decimal v)
        {
            return Math.Round(v, _decimalPlaces, MidpointRounding.AwayFromZero);
        }

        private decimal Clamp(decimal v)
        {
            if (v < _minimum) return _minimum;
            if (v > _maximum) return _maximum;
            return v;
        }

        private void UpdateText()
        {
            if (_inner == null) return;
            _sync = true;
            try
            {
                _inner.Text = _value.ToString("F" + _decimalPlaces, CultureInfo.CurrentCulture);
            }
            finally
            {
                _sync = false;
            }
        }

        private static bool TryParseNumber(string text, out decimal value)
        {
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
                return true;
            string normalized = (text ?? string.Empty).Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture,
                out value);
        }

        private void InnerOnTextChanged(object sender, EventArgs e)
        {
            if (_sync) return;
            if (!TryParseNumber(_inner.Text, out decimal parsed)) return;

            decimal v = Clamp(Round(parsed));
            if (v != _value)
            {
                _value = v;
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void InnerOnKeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == ',' || e.KeyChar == '.') return;
            if (e.KeyChar == '-' && _minimum < 0m) return;
            e.Handled = true;
        }

        private void Step(decimal delta)
        {
            Value = _value + delta;
        }
    }

    /// <summary>
    /// Небольшая анимированная полоска прогресса для статус-бара (тёмная тема).
    /// </summary>
    public class UiMarqueeBar : Control
    {
        private readonly Timer _timer;
        private int _offset;

        public UiMarqueeBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(150, 26);

            _timer = new Timer { Interval = 25 };
            _timer.Tick += (s, e) =>
            {
                _offset = (_offset + 5) % Math.Max(1, Width + 60);
                Invalidate();
            };
            VisibleChanged += (s, e) => UpdateTimer();
            HandleCreated += (s, e) => UpdateTimer();
            HandleDestroyed += (s, e) => _timer.Stop();
        }

        private void UpdateTimer()
        {
            if (Visible && IsHandleCreated)
            {
                if (!_timer.Enabled) _timer.Start();
            }
            else
            {
                _timer.Stop();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var savedSmoothing = g.SmoothingMode;
            try
            {
                // Фон заливаем без сглаживания (см. UiCheckBox).
                g.SmoothingMode = SmoothingMode.None;
                Color outside = UiTheme.ParentBackground(this);
                if (outside.A == 255)
                {
                    using (var b = new SolidBrush(outside))
                        g.FillRectangle(b, ClientRectangle);
                }

                g.SmoothingMode = SmoothingMode.AntiAlias;

                var track = new RectangleF(0.5f, (Height - 6f) / 2f, Width - 1f, 6f);
                if (track.Width <= 2f) return;

                using (var trackPath = UiTheme.RoundedRect(track, 3f))
                {
                    using (var brush = new SolidBrush(UiTheme.MarqueeTrack))
                        g.FillPath(brush, trackPath);

                    float segWidth = Math.Max(30f, track.Width * 0.32f);
                    float span = track.Width + 60f;
                    float x = -segWidth + (_offset / span) * (track.Width + segWidth);
                    var seg = new RectangleF(x, track.Y, segWidth, track.Height);

                    var state = g.Save();
                    g.SetClip(trackPath, CombineMode.Intersect);
                    using (var brush = new SolidBrush(UiTheme.Primary))
                        g.FillRectangle(brush, seg);
                    g.Restore(state);
                }
            }
            finally
            {
                g.SmoothingMode = savedSmoothing;
            }
        }
    }
}