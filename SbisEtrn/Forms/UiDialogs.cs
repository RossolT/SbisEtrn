using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SbisEtrn.Forms
{
    /// <summary>
    /// Тёмное модальное окно сообщения в стиле приложения
    /// (замена стандартного светлого MessageBox).
    /// </summary>
    internal static class UiMessageBox
    {
        public static DialogResult Show(string text, string title)
        {
            return Show(null, text, title, MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        public static DialogResult Show(string text, string title,
            MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return Show(null, text, title, buttons, icon);
        }

        public static DialogResult Show(IWin32Window owner, string text, string title,
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None)
        {
            using (var form = new Form())
            {
                form.Text = string.IsNullOrEmpty(title) ? "SbisEtrn" : title;
                form.BackColor = UiTheme.Card;
                form.ForeColor = UiTheme.Text;
                form.Font = UiTheme.BodyFont;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.ShowInTaskbar = false;
                form.StartPosition = FormStartPosition.CenterParent;
                form.AutoScaleMode = AutoScaleMode.None;
                UiTheme.EnableDarkTitleBar(form);

                const int padding = 24;
                const int buttonH = 36;
                const int gap = 10;

                string message = text ?? string.Empty;
                var measured = TextRenderer.MeasureText(message, UiTheme.BodyFont,
                    new Size(460, 1400),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPadding |
                    TextFormatFlags.TextBoxControl);
                int textWidth = Math.Max(220, Math.Min(480, measured.Width + 8));
                int textHeight = measured.Height + 8;

                int iconBox = icon == MessageBoxIcon.None ? 0 : 44;
                int iconGap = iconBox > 0 ? 16 : 0;
                int contentWidth = textWidth + iconBox + iconGap;
                int clientWidth = Math.Max(340, contentWidth + padding * 2);
                int buttonsTop = padding + Math.Max(textHeight, iconBox) + 24;
                int clientHeight = buttonsTop + buttonH + padding - 4;

                form.ClientSize = new Size(clientWidth, clientHeight);

                if (iconBox > 0)
                {
                    Color iconColor = UiTheme.Info;
                    string glyph = UiTheme.GlyphInfo;
                    if (icon == MessageBoxIcon.Warning)
                    {
                        iconColor = UiTheme.Warning;
                        glyph = UiTheme.GlyphWarning;
                    }
                    else if (icon == MessageBoxIcon.Error || icon == MessageBoxIcon.Stop)
                    {
                        iconColor = UiTheme.Danger;
                        glyph = UiTheme.GlyphError;
                    }

                    var lblIcon = new Label
                    {
                        Text = glyph,
                        Font = new Font("Segoe MDL2 Assets", 21f),
                        ForeColor = iconColor,
                        BackColor = UiTheme.Card,
                        AutoSize = false,
                        Size = new Size(iconBox, iconBox),
                        Location = new Point(padding, padding - 2),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    form.Controls.Add(lblIcon);
                }

                var lblText = new Label
                {
                    Text = message,
                    ForeColor = UiTheme.Text,
                    BackColor = UiTheme.Card,
                    Font = UiTheme.BodyFont,
                    AutoSize = false,
                    Location = new Point(padding + iconBox + iconGap, padding),
                    Size = new Size(textWidth, textHeight),
                    UseMnemonic = false
                };
                form.Controls.Add(lblText);

                var specs = new List<Tuple<string, DialogResult, UiButtonKind>>();
                switch (buttons)
                {
                    case MessageBoxButtons.YesNo:
                        specs.Add(Tuple.Create("Да", DialogResult.Yes, UiButtonKind.Primary));
                        specs.Add(Tuple.Create("Нет", DialogResult.No, UiButtonKind.Secondary));
                        break;
                    case MessageBoxButtons.OKCancel:
                        specs.Add(Tuple.Create("OK", DialogResult.OK, UiButtonKind.Primary));
                        specs.Add(Tuple.Create("Отмена", DialogResult.Cancel, UiButtonKind.Secondary));
                        break;
                    case MessageBoxButtons.YesNoCancel:
                        specs.Add(Tuple.Create("Да", DialogResult.Yes, UiButtonKind.Primary));
                        specs.Add(Tuple.Create("Нет", DialogResult.No, UiButtonKind.Secondary));
                        specs.Add(Tuple.Create("Отмена", DialogResult.Cancel, UiButtonKind.Secondary));
                        break;
                    default:
                        specs.Add(Tuple.Create("OK", DialogResult.OK, UiButtonKind.Primary));
                        break;
                }

                int buttonW = 104;
                int x = clientWidth - padding - buttonW;
                Button primaryButton = null;
                Button cancelButton = null;

                foreach (var spec in specs)
                {
                    var button = new UiButton
                    {
                        Text = spec.Item1,
                        Kind = spec.Item3,
                        DialogResult = spec.Item2,
                        Size = new Size(buttonW, buttonH),
                        Location = new Point(x, buttonsTop)
                    };
                    form.Controls.Add(button);
                    if (spec.Item2 == DialogResult.OK ||
                        spec.Item2 == DialogResult.Yes)
                        primaryButton = button;
                    if (spec.Item2 == DialogResult.Cancel ||
                        spec.Item2 == DialogResult.No)
                        cancelButton = button;
                    x -= buttonW + gap;
                }

                if (primaryButton != null) form.AcceptButton = primaryButton;
                if (cancelButton != null) form.CancelButton = cancelButton;
                else if (specs.Count == 1) form.CancelButton = primaryButton;

                return owner != null ? form.ShowDialog(owner) : form.ShowDialog();
            }
        }
    }
}
