using System.Drawing;
using System.Windows.Forms;

namespace InfoBoardStudio.UI
{
    // Валери Стоянов F116382
    // Simple About dialog containing student placeholder data.
    public sealed partial class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About";
            Width = 520;
            Height = 260;
            StartPosition = FormStartPosition.CenterParent;

            var label = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11f),
                Text =
                    "InfoBoard Studio\r\n\r\n" +
                    "Student: Валери Стоянов\r\n\r\n " +
                    "Faculty Number: F116382\r\n\r\n " +
                    "WinForms project demonstrating menus, graphics, localization, and animation."
            };

            Controls.Add(label);
        }
    }
}
