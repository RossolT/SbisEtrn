using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SbisEtrn.Forms
{
    /// <summary>
    /// Набор цветов одной темы (тёмной или светлой).
    /// Значения строго уникальны внутри палитры — это позволяет
    /// перекрашивать уже открытые окна простым сопоставлением цветов.
    /// </summary>
    internal sealed class UiPalette
    {
        public bool IsDark;

        public Color Window;
        public Color Sidebar;
        public Color Card;
        public Color CardAlt;
        public Color CardHover;
        public Color Input;
        public Color Border;
        public Color BorderStrong;
        public Color BorderHover;

        public Color Primary;
        public Color PrimaryLight;
        public Color PrimaryHover;
        public Color PrimaryPressed;
        public Color PrimarySoft;
        public Color PrimaryBorder;

        public Color Text;
        public Color TextSecondary;
        public Color TextMuted;

        public Color Success;
        public Color SuccessBg;
        public Color Warning;
        public Color WarningBg;
        public Color Danger;
        public Color DangerBg;
        public Color Info;
        public Color InfoBg;
        public Color NeutralBg;
        public Color NeutralText;

        public Color RowSelected;
        public Color RowHover;
        public Color GridHeaderBg;

        public Color TabPillFill;
        public Color TabPillBorder;
        public Color StatsCard;

        public Color ButtonSecondaryFill;
        public Color ButtonSecondaryHover;
        public Color ButtonSecondaryPressed;
        public Color ButtonSecondaryText;

        public Color ButtonGhostHover;
        public Color ButtonGhostPressed;
        public Color ButtonGhostText;

        public Color ButtonDangerFill;
        public Color ButtonDangerHover;
        public Color ButtonDangerPressed;
        public Color ButtonDangerBorder;
        public Color ButtonDangerText;

        public Color ButtonDisabledFill;
        public Color ButtonDisabledText;
        public Color ButtonPrimaryDisabledFill;
        public Color ButtonPrimaryDisabledBorder;
        public Color ButtonPrimaryDisabledText;
        public Color PrimaryGradientBottom;

        public Color FieldHoverBorder;
        public Color CalendarTitleBg;
        public Color MarqueeTrack;

        public static UiPalette Dark()
        {
            return new UiPalette
            {
                IsDark = true,

                Window = Color.FromArgb(10, 18, 33),
                Sidebar = Color.FromArgb(11, 20, 37),
                Card = Color.FromArgb(16, 27, 48),
                CardAlt = Color.FromArgb(12, 21, 38),
                CardHover = Color.FromArgb(22, 38, 64),
                Input = Color.FromArgb(8, 16, 31),
                Border = Color.FromArgb(30, 46, 74),
                BorderStrong = Color.FromArgb(45, 68, 107),
                BorderHover = Color.FromArgb(66, 98, 148),

                Primary = Color.FromArgb(47, 134, 246),
                PrimaryLight = Color.FromArgb(68, 150, 255),
                PrimaryHover = Color.FromArgb(74, 155, 255),
                PrimaryPressed = Color.FromArgb(30, 111, 224),
                PrimarySoft = Color.FromArgb(27, 54, 95),
                PrimaryBorder = Color.FromArgb(96, 170, 255),

                Text = Color.FromArgb(232, 238, 248),
                TextSecondary = Color.FromArgb(159, 176, 202),
                TextMuted = Color.FromArgb(111, 131, 163),

                Success = Color.FromArgb(53, 208, 127),
                SuccessBg = Color.FromArgb(18, 49, 38),
                Warning = Color.FromArgb(242, 184, 75),
                WarningBg = Color.FromArgb(58, 46, 22),
                Danger = Color.FromArgb(240, 101, 101),
                DangerBg = Color.FromArgb(58, 26, 34),
                Info = Color.FromArgb(90, 169, 255),
                InfoBg = Color.FromArgb(21, 41, 70),
                NeutralBg = Color.FromArgb(31, 47, 77),
                NeutralText = Color.FromArgb(169, 188, 218),

                RowSelected = Color.FromArgb(28, 52, 92),
                RowHover = Color.FromArgb(20, 35, 60),
                GridHeaderBg = Color.FromArgb(12, 22, 39),

                TabPillFill = Color.FromArgb(17, 31, 53),
                TabPillBorder = Color.FromArgb(44, 74, 120),
                StatsCard = Color.FromArgb(14, 25, 44),

                ButtonSecondaryFill = Color.FromArgb(20, 34, 58),
                ButtonSecondaryHover = Color.FromArgb(24, 41, 69),
                ButtonSecondaryPressed = Color.FromArgb(17, 29, 51),
                ButtonSecondaryText = Color.FromArgb(220, 230, 245),

                ButtonGhostHover = Color.FromArgb(20, 35, 61),
                ButtonGhostPressed = Color.FromArgb(17, 30, 53),
                ButtonGhostText = Color.FromArgb(201, 214, 234),

                ButtonDangerFill = Color.FromArgb(54, 24, 35),
                ButtonDangerHover = Color.FromArgb(74, 33, 44),
                ButtonDangerPressed = Color.FromArgb(58, 25, 34),
                ButtonDangerBorder = Color.FromArgb(122, 50, 64),
                ButtonDangerText = Color.FromArgb(242, 138, 138),

                ButtonDisabledFill = Color.FromArgb(15, 25, 43),
                ButtonDisabledText = Color.FromArgb(104, 124, 154),
                ButtonPrimaryDisabledFill = Color.FromArgb(29, 51, 84),
                ButtonPrimaryDisabledBorder = Color.FromArgb(38, 62, 98),
                ButtonPrimaryDisabledText = Color.FromArgb(112, 132, 162),
                PrimaryGradientBottom = Color.FromArgb(37, 116, 232),

                FieldHoverBorder = Color.FromArgb(74, 104, 152),
                CalendarTitleBg = Color.FromArgb(22, 40, 68),
                MarqueeTrack = Color.FromArgb(24, 41, 68)
            };
        }

        public static UiPalette Light()
        {
            return new UiPalette
            {
                IsDark = false,

                Window = Color.FromArgb(243, 246, 251),
                Sidebar = Color.FromArgb(250, 252, 255),
                Card = Color.FromArgb(255, 255, 255),
                CardAlt = Color.FromArgb(247, 250, 253),
                CardHover = Color.FromArgb(237, 243, 251),
                Input = Color.FromArgb(253, 254, 255),
                Border = Color.FromArgb(223, 230, 240),
                BorderStrong = Color.FromArgb(198, 209, 226),
                BorderHover = Color.FromArgb(168, 190, 222),

                Primary = Color.FromArgb(47, 134, 246),
                PrimaryLight = Color.FromArgb(72, 152, 255),
                PrimaryHover = Color.FromArgb(31, 121, 238),
                PrimaryPressed = Color.FromArgb(24, 102, 208),
                PrimarySoft = Color.FromArgb(226, 238, 254),
                PrimaryBorder = Color.FromArgb(150, 193, 250),

                Text = Color.FromArgb(22, 34, 58),
                TextSecondary = Color.FromArgb(78, 95, 125),
                TextMuted = Color.FromArgb(122, 138, 165),

                Success = Color.FromArgb(26, 148, 85),
                SuccessBg = Color.FromArgb(226, 245, 235),
                Warning = Color.FromArgb(176, 120, 26),
                WarningBg = Color.FromArgb(253, 243, 219),
                Danger = Color.FromArgb(208, 68, 68),
                DangerBg = Color.FromArgb(253, 233, 233),
                Info = Color.FromArgb(64, 136, 226),
                InfoBg = Color.FromArgb(230, 240, 254),
                NeutralBg = Color.FromArgb(234, 239, 247),
                NeutralText = Color.FromArgb(86, 104, 134),

                RowSelected = Color.FromArgb(219, 234, 253),
                RowHover = Color.FromArgb(241, 246, 253),
                GridHeaderBg = Color.FromArgb(244, 247, 252),

                TabPillFill = Color.FromArgb(234, 241, 252),
                TabPillBorder = Color.FromArgb(200, 216, 240),
                StatsCard = Color.FromArgb(249, 251, 254),

                ButtonSecondaryFill = Color.FromArgb(252, 253, 255),
                ButtonSecondaryHover = Color.FromArgb(242, 246, 252),
                ButtonSecondaryPressed = Color.FromArgb(232, 239, 249),
                ButtonSecondaryText = Color.FromArgb(34, 49, 78),

                ButtonGhostHover = Color.FromArgb(235, 242, 251),
                ButtonGhostPressed = Color.FromArgb(226, 235, 247),
                ButtonGhostText = Color.FromArgb(55, 72, 102),

                ButtonDangerFill = Color.FromArgb(253, 236, 236),
                ButtonDangerHover = Color.FromArgb(251, 224, 224),
                ButtonDangerPressed = Color.FromArgb(249, 214, 214),
                ButtonDangerBorder = Color.FromArgb(240, 190, 190),
                ButtonDangerText = Color.FromArgb(196, 60, 60),

                ButtonDisabledFill = Color.FromArgb(241, 244, 249),
                ButtonDisabledText = Color.FromArgb(162, 174, 192),
                ButtonPrimaryDisabledFill = Color.FromArgb(196, 216, 244),
                ButtonPrimaryDisabledBorder = Color.FromArgb(190, 211, 242),
                ButtonPrimaryDisabledText = Color.FromArgb(110, 130, 162),
                PrimaryGradientBottom = Color.FromArgb(33, 111, 222),

                FieldHoverBorder = Color.FromArgb(138, 170, 214),
                CalendarTitleBg = Color.FromArgb(230, 238, 250),
                MarqueeTrack = Color.FromArgb(226, 233, 243)
            };
        }
    }

    /// <summary>
    /// Единая тема приложения (тёмная или светлая) в стиле остальных
    /// внутренних приложений: карточки со скруглёнными углами,
    /// ярко-синий акцент и приглушённый вторичный текст.
    /// </summary>
    internal static class UiTheme
    {
        private static UiPalette _palette = UiPalette.Dark();

        /// <summary>Текущая палитра.</summary>
        public static UiPalette Palette => _palette;

        /// <summary>true — тёмная тема, false — светлая.</summary>
        public static bool IsDark => _palette.IsDark;

        /// <summary>Возникает после смены темы (формы уже перекрашены).</summary>
        public static event EventHandler ThemeChanged;

        // ---------- Палитра (свойства для удобства использования) ----------
        public static Color Window => _palette.Window;
        public static Color Sidebar => _palette.Sidebar;
        public static Color Card => _palette.Card;
        public static Color CardAlt => _palette.CardAlt;
        public static Color CardHover => _palette.CardHover;
        public static Color Input => _palette.Input;
        public static Color Border => _palette.Border;
        public static Color BorderStrong => _palette.BorderStrong;
        public static Color BorderHover => _palette.BorderHover;

        public static Color Primary => _palette.Primary;
        public static Color PrimaryLight => _palette.PrimaryLight;
        public static Color PrimaryHover => _palette.PrimaryHover;
        public static Color PrimaryPressed => _palette.PrimaryPressed;
        public static Color PrimarySoft => _palette.PrimarySoft;
        public static Color PrimaryBorder => _palette.PrimaryBorder;

        public static Color Text => _palette.Text;
        public static Color TextSecondary => _palette.TextSecondary;
        public static Color TextMuted => _palette.TextMuted;

        public static Color Success => _palette.Success;
        public static Color SuccessBg => _palette.SuccessBg;
        public static Color Warning => _palette.Warning;
        public static Color WarningBg => _palette.WarningBg;
        public static Color Danger => _palette.Danger;
        public static Color DangerBg => _palette.DangerBg;
        public static Color Info => _palette.Info;
        public static Color InfoBg => _palette.InfoBg;
        public static Color NeutralBg => _palette.NeutralBg;
        public static Color NeutralText => _palette.NeutralText;

        public static Color RowSelected => _palette.RowSelected;
        public static Color RowHover => _palette.RowHover;
        public static Color GridHeaderBg => _palette.GridHeaderBg;

        public static Color TabPillFill => _palette.TabPillFill;
        public static Color TabPillBorder => _palette.TabPillBorder;
        public static Color StatsCard => _palette.StatsCard;

        public static Color ButtonSecondaryFill => _palette.ButtonSecondaryFill;
        public static Color ButtonSecondaryHover => _palette.ButtonSecondaryHover;
        public static Color ButtonSecondaryPressed => _palette.ButtonSecondaryPressed;
        public static Color ButtonSecondaryText => _palette.ButtonSecondaryText;

        public static Color ButtonGhostHover => _palette.ButtonGhostHover;
        public static Color ButtonGhostPressed => _palette.ButtonGhostPressed;
        public static Color ButtonGhostText => _palette.ButtonGhostText;

        public static Color ButtonDangerFill => _palette.ButtonDangerFill;
        public static Color ButtonDangerHover => _palette.ButtonDangerHover;
        public static Color ButtonDangerPressed => _palette.ButtonDangerPressed;
        public static Color ButtonDangerBorder => _palette.ButtonDangerBorder;
        public static Color ButtonDangerText => _palette.ButtonDangerText;

        public static Color ButtonDisabledFill => _palette.ButtonDisabledFill;
        public static Color ButtonDisabledText => _palette.ButtonDisabledText;
        public static Color ButtonPrimaryDisabledFill => _palette.ButtonPrimaryDisabledFill;
        public static Color ButtonPrimaryDisabledBorder => _palette.ButtonPrimaryDisabledBorder;
        public static Color ButtonPrimaryDisabledText => _palette.ButtonPrimaryDisabledText;
        public static Color PrimaryGradientBottom => _palette.PrimaryGradientBottom;

        public static Color FieldHoverBorder => _palette.FieldHoverBorder;
        public static Color CalendarTitleBg => _palette.CalendarTitleBg;
        public static Color MarqueeTrack => _palette.MarqueeTrack;

        // ---------- Шрифты ----------
        public static readonly Font BodyFont = new Font("Segoe UI", 9.5f);
        public static readonly Font BodyBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.5f);
        public static readonly Font SmallBold = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        public static readonly Font CaptionFont = new Font("Segoe UI", 8.25f, FontStyle.Bold);
        public static readonly Font HeadingFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static readonly Font PillFont = new Font("Segoe UI", 8.25f);
        public static readonly Font HeaderGridFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        public static readonly Font MonoFont = new Font("Consolas", 9f);

        public static readonly Font IconFont = new Font("Segoe MDL2 Assets", 10f);
        public static readonly Font IconFontSmall = new Font("Segoe MDL2 Assets", 8.5f);
        public static readonly Font IconFontTiny = new Font("Segoe MDL2 Assets", 7.5f);
        public static readonly Font LogoIconFont = new Font("Segoe MDL2 Assets", 20f);

        /// <summary>Версия приложения из AssemblyVersion (например, «v2.0» или «v1.0.0.4»).</summary>
        public static readonly string AppVersion = GetAppVersion();

        private static string GetAppVersion()
        {
            try
            {
                var v = Assembly.GetExecutingAssembly().GetName().Version;
                if (v == null) return "v1.0.0.0";

                if (v.Revision > 0)
                    return $"v{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
                if (v.Build > 0)
                    return $"v{v.Major}.{v.Minor}.{v.Build}";
                return $"v{v.Major}.{v.Minor}";
            }
            catch
            {
                return "v1.0.0.0";
            }
        }

        // ---------- Глифы Segoe MDL2 Assets ----------
        public const string GlyphSearch = "\uE721";
        public const string GlyphRefresh = "\uE72C";
        public const string GlyphSettings = "\uE713";
        public const string GlyphDocument = "\uE7C3";
        public const string GlyphTruck = "\uE806";
        public const string GlyphDetails = "\uE8A1";
        public const string GlyphAccept = "\uE73E";
        public const string GlyphAdd = "\uE710";
        public const string GlyphClose = "\uE711";
        public const string GlyphSave = "\uE74E";
        public const string GlyphCalendar = "\uE787";
        public const string GlyphChevronDown = "\uE70D";
        public const string GlyphChevronUp = "\uE70E";
        public const string GlyphChevronLeft = "\uE76B";
        public const string GlyphChevronRight = "\uE76C";
        public const string GlyphDelete = "\uE74D";
        public const string GlyphInfo = "\uE946";
        public const string GlyphWarning = "\uE7BA";
        public const string GlyphError = "\uE783";
        public const string GlyphFolder = "\uE838";
        public const string GlyphSun = "\uE706";
        public const string GlyphMoon = "\uE708";

        // ---------- Иконка приложения (та же, что у главного окна) ----------
        public static readonly Icon AppIcon = LoadAppIcon();

        private static Icon LoadAppIcon()
        {
            try { return Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { return null; }
        }

        public static void ApplyAppIcon(Form form)
        {
            if (form != null && AppIcon != null) form.Icon = AppIcon;
        }

        // ================================================================
        // Переключение темы
        // ================================================================

        /// <summary>
        /// Задаёт тему без перекраски открытых окон (используется при запуске).
        /// </summary>
        public static void Initialize(bool dark)
        {
            _palette = dark ? UiPalette.Dark() : UiPalette.Light();
        }

        /// <summary>
        /// Переключает тему и сразу перекрашивает все открытые окна.
        /// </summary>
        public static void SetTheme(bool dark)
        {
            if (dark == _palette.IsDark) return;

            var previous = _palette;
            _palette = dark ? UiPalette.Dark() : UiPalette.Light();

            var map = BuildColorMap(previous, _palette);
            foreach (Form form in Application.OpenForms)
                RecolorTree(form, map);

            foreach (Form form in Application.OpenForms)
                ApplyTitleBar(form);

            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }

        private sealed class ArgbComparer : IEqualityComparer<Color>
        {
            public bool Equals(Color x, Color y) => x.ToArgb() == y.ToArgb();
            public int GetHashCode(Color obj) => obj.ToArgb();
        }

        private static Dictionary<Color, Color> BuildColorMap(UiPalette from, UiPalette to)
        {
            var map = new Dictionary<Color, Color>(new ArgbComparer());
            var fields = typeof(UiPalette).GetFields(BindingFlags.Public | BindingFlags.Instance);
            foreach (var field in fields)
            {
                if (field.FieldType != typeof(Color)) continue;
                var source = (Color)field.GetValue(from);
                var target = (Color)field.GetValue(to);
                if (source.ToArgb() == target.ToArgb()) continue;
                if (!map.ContainsKey(source)) map[source] = target;
            }
            return map;
        }

        private static Color MapColor(IDictionary<Color, Color> map, Color color)
        {
            if (map == null || map.Count == 0) return color;
            return map.TryGetValue(color, out var mapped) ? mapped : color;
        }

        /// <summary>
        /// Рекурсивно перекрашивает контрол и всех его потомков под новую палитру.
        /// </summary>
        public static void RecolorTree(Control control, IDictionary<Color, Color> map)
        {
            if (control == null) return;

            if (control is DataGridView grid)
            {
                ApplyGridTheme(grid);
            }
            else if (control is PropertyGrid propertyGrid)
            {
                ApplyPropertyGridTheme(propertyGrid);
            }
            else
            {
                control.BackColor = MapColor(map, control.BackColor);
                control.ForeColor = MapColor(map, control.ForeColor);
            }

            if (control is RoundedPanel panel)
            {
                panel.FillColor = MapColor(map, panel.FillColor);
                panel.BorderColor = MapColor(map, panel.BorderColor);
            }

            foreach (Control child in control.Controls)
                RecolorTree(child, map);

            control.Invalidate(true);
        }

        /// <summary>Применяет текущую палитру к таблице.</summary>
        public static void ApplyGridTheme(DataGridView grid)
        {
            if (grid == null) return;

            grid.BackColor = Card;
            grid.ForeColor = Text;
            grid.BackgroundColor = Card;
            grid.GridColor = Card;

            // Линии сетки не рисуем совсем: строки разделяются только
            // чередованием фона и «пилюлями».
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = RowSelected;
            grid.DefaultCellStyle.SelectionForeColor = Text;

            grid.AlternatingRowsDefaultCellStyle.BackColor = CardAlt;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelected;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Text;

            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                var style = column.DefaultCellStyle;
                if (style == null) continue;
                style.BackColor = Card;
                style.ForeColor = Text;
                style.SelectionBackColor = RowSelected;
                style.SelectionForeColor = Text;
            }

            grid.Invalidate(true);
            // DataGridView после смены палитры не всегда перерисовывает
            // границы строк до следующего полного обновления — форсируем.
            grid.Update();
        }

        /// <summary>Применяет текущую палитру к PropertyGrid.</summary>
        public static void ApplyPropertyGridTheme(PropertyGrid grid)
        {
            if (grid == null) return;

            grid.BackColor = Card;
            grid.ForeColor = Text;
            grid.ViewBackColor = Card;
            grid.ViewForeColor = Text;
            grid.ViewBorderColor = Border;
            grid.LineColor = Border;
            grid.CategorySplitterColor = Border;
            grid.HelpBackColor = CardAlt;
            grid.HelpForeColor = TextSecondary;
            grid.CommandsBackColor = Card;
            grid.CommandsForeColor = Text;
            grid.CommandsActiveLinkColor = Primary;
            grid.CommandsDisabledLinkColor = TextMuted;
            grid.DisabledItemForeColor = TextSecondary;
            grid.SelectedItemWithFocusBackColor = RowSelected;
            grid.SelectedItemWithFocusForeColor = Text;
            grid.Invalidate(true);
        }

        // ---------- Вспомогательные ----------

        public static Color ParentBackground(Control control)
        {
            for (var p = control?.Parent; p != null; p = p.Parent)
            {
                if (p is RoundedPanel rp) return rp.FillColor;
                if (p.BackColor.A == 255) return p.BackColor;
            }
            return Window;
        }

        public static GraphicsPath RoundedRect(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float r = Math.Max(0f, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f));
            if (r <= 0.5f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            float d = r * 2f;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawText(Graphics g, string text, Font font, Rectangle bounds,
            Color color, ContentAlignment alignment = ContentAlignment.MiddleLeft,
            TextFormatFlags extra = TextFormatFlags.NoPadding)
        {
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.SingleLine | extra;
            switch (alignment)
            {
                case ContentAlignment.MiddleCenter:
                    flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
                    break;
                case ContentAlignment.MiddleRight:
                    flags |= TextFormatFlags.Right | TextFormatFlags.VerticalCenter;
                    break;
                default:
                    flags |= TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
                    break;
            }
            TextRenderer.DrawText(g, text ?? string.Empty, font, bounds, color, flags);
        }

        public static Size MeasureText(Graphics g, string text, Font font)
        {
            return TextRenderer.MeasureText(g, text ?? string.Empty, font,
                new Size(10000, 100),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        // ---------- Системная рамка окна (тёмная/светлая) ----------

        private const int DwmwaUseImmersiveDarkMode = 20;
        private const int DwmwaUseImmersiveDarkModeLegacy = 19;
        private const uint RdwInvalidate = 0x0001;
        private const uint RdwFrame = 0x0004;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute,
            ref int value, int size);

        [DllImport("user32.dll", PreserveSig = true)]
        private static extern bool RedrawWindow(IntPtr hwnd, IntPtr updateRect,
            IntPtr updateRegion, uint flags);

        /// <summary>
        /// Применяет системную рамку окна в тон текущей темы.
        /// </summary>
        public static void EnableDarkTitleBar(Form form)
        {
            if (form == null) return;
            if (form.IsHandleCreated)
            {
                ApplyTitleBar(form);
            }
            else
            {
                form.HandleCreated += (s, e) => ApplyTitleBar(form);
            }
        }

        private static void ApplyTitleBar(Form form)
        {
            if (form == null || !form.IsHandleCreated) return;
            try
            {
                int enabled = IsDark ? 1 : 0;
                DwmSetWindowAttribute(form.Handle, DwmwaUseImmersiveDarkMode,
                    ref enabled, sizeof(int));
                DwmSetWindowAttribute(form.Handle, DwmwaUseImmersiveDarkModeLegacy,
                    ref enabled, sizeof(int));
                RedrawWindow(form.Handle, IntPtr.Zero, IntPtr.Zero,
                    RdwInvalidate | RdwFrame);
            }
            catch
            {
                // Старая ОС без поддержки тёмной рамки — не критично.
            }
        }

        public static Label MakeLabel(string text, Color color, Color backColor, Font font)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                ForeColor = color,
                BackColor = backColor,
                Font = font,
                UseMnemonic = false
            };
        }
    }
}
