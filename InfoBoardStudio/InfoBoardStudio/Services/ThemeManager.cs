using System.Drawing;
using System.Windows.Forms;

namespace InfoBoardStudio.Services
{
    /// <summary>
    /// Applies a simple light/dark theme to WinForms controls.
    /// Student: Placeholder Three Names, Faculty No: FXXXXX
    /// </summary>
    public static class ThemeManager
    {
        public static void Apply(Form form, string theme)
        {
            bool dark = theme == "Dark";

            Color formBg = dark ? Color.FromArgb(18, 18, 18) : SystemColors.Control;
            Color formFg = dark ? Color.Gainsboro : SystemColors.ControlText;

            form.BackColor = formBg;
            form.ForeColor = formFg;

            ApplyRecursive(form.Controls, dark, formBg, formFg);
        }

        private static void ApplyRecursive(Control.ControlCollection controls, bool dark, Color formBg, Color formFg)
        {
            foreach (Control c in controls)
            {
                switch (c)
                {
                    case MenuStrip ms:
                        ms.BackColor = dark ? Color.FromArgb(28, 28, 28) : SystemColors.Control;
                        ms.ForeColor = formFg;
                        break;

                    case SplitContainer sc:
                        sc.BackColor = dark ? Color.FromArgb(18, 18, 18) : SystemColors.Control;
                        sc.ForeColor = formFg;
                        break;

                    case Panel p:
                        p.BackColor = dark ? Color.FromArgb(22, 22, 22) : SystemColors.Control;
                        p.ForeColor = formFg;
                        break;

                    case RichTextBox rtb:
                        rtb.BackColor = dark ? Color.FromArgb(24, 24, 24) : Color.White;
                        rtb.ForeColor = dark ? Color.Gainsboro : Color.Black;
                        break;

                    case Button b:
                        b.BackColor = dark ? Color.FromArgb(40, 40, 40) : SystemColors.Control;
                        b.ForeColor = formFg;
                        b.FlatStyle = FlatStyle.Standard;
                        break;

                    default:
                        // Many controls look fine with default colors in Light mode,
                        // but for Dark mode we force background/foreground for readability.
                        c.BackColor = dark ? formBg : c.BackColor;
                        c.ForeColor = dark ? formFg : c.ForeColor;
                        break;
                }

                if (c.HasChildren)
                    ApplyRecursive(c.Controls, dark, formBg, formFg);
            }
        }
    }
}
