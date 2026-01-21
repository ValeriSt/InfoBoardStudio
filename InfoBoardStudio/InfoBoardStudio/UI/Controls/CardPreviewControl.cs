using System.Drawing.Drawing2D;
using InfoBoardStudio.Models;
using System.Drawing.Imaging;

namespace InfoBoardStudio.UI.Controls
{
    //Валери Стоянов F116382
   // Custom-drawn control that previews a CardModel (image + overlay + text).
   // Demonstrates WinForms graphics through OnPaint.
    public sealed class CardPreviewControl : Control
    {
        private CardModel? _model;
        private Image? _image;
        private float _panPhase = 0f;

        public CardPreviewControl()
        {
            DoubleBuffered = true; // reduces flicker for animations
            ResizeRedraw = true;


        }
    
       // Sets the model that this control should render.
        public void SetModel(CardModel model)
        {
            _model = model;

            try
            {
                _rtfRenderer.Rtf = _model.BodyRtf ?? "";
            }
            catch
            {
                _rtfRenderer.Text = _model?.BodyRtf ?? "";
            }

            Invalidate();
        }
    
       // Loads an image from disk and redraws the control.
        public void SetImagePath(string? path)
        {
            _image?.Dispose();
            _image = null;

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                // Note: Image.FromFile keeps a lock. To avoid locks, we copy into memory.
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                using var temp = Image.FromStream(fs);
                _image = new Bitmap(temp);
            }

            Invalidate();
        }

       // Advances a tiny animation phase used to create a subtle pan effect.
       // Call this on each timer tick while animation is running.
        public void TickPan()
        {
            _panPhase += 0.05f;
            if (_panPhase > 1000f) _panPhase = 0f;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var rect = ClientRectangle;
            if (rect.Width <= 1 || rect.Height <= 1) return;

            DrawBackgroundImage(e.Graphics, rect);
            DrawOverlay(e.Graphics, rect);
            DrawTitleAndHint(e.Graphics, rect);
            DrawBodyRtf(e.Graphics, rect);
            DrawBorder(e.Graphics, rect);
        }

        private void DrawBackgroundImage(Graphics g, Rectangle rect)
        {
            if (_image == null)
            {
                // Fallback background if no image is loaded.
                using var brush = new LinearGradientBrush(rect, Color.FromArgb(40, 40, 40), Color.FromArgb(20, 20, 20), 45f);
                g.FillRectangle(brush, rect);
                return;
            }

            // "Cover" style drawing: fill the area while keeping aspect ratio.
            float scale = Math.Max((float)rect.Width / _image.Width, (float)rect.Height / _image.Height);
            int drawW = (int)(_image.Width * scale);
            int drawH = (int)(_image.Height * scale);

            // Subtle pan (dynamic) effect.
            int offsetX = 0;
            int offsetY = 0;

            bool panEnabled = _model?.Animation?.PanEffectEnabled == true;
            if (panEnabled)
            {
                offsetX = (int)(Math.Sin(_panPhase) * 12);
                offsetY = (int)(Math.Cos(_panPhase * 0.8f) * 10);
            }

            var dest = new Rectangle(
                rect.X + (rect.Width - drawW) / 2 + offsetX,
                rect.Y + (rect.Height - drawH) / 2 + offsetY,
                drawW,
                drawH
            );

            g.DrawImage(_image, dest);
        }

        private static void DrawOverlay(Graphics g, Rectangle rect)
        {
            // Dark transparent overlay at the bottom for readable text.
            var overlayRect = new Rectangle(rect.X, rect.Y + (int)(rect.Height * 0.55), rect.Width, (int)(rect.Height * 0.45));
            using var brush = new LinearGradientBrush(
                overlayRect,
                Color.FromArgb(0, 0, 0, 0),
                Color.FromArgb(180, 0, 0, 0),
                LinearGradientMode.Vertical);

            g.FillRectangle(brush, overlayRect);
        }

        private void DrawTitleAndHint(Graphics g, Rectangle rect)
        {
            string title = _model?.Title ?? "No card loaded";
            using var titleFont = new Font(Font.FontFamily, 20f, FontStyle.Bold);

            var titleRect = new Rectangle(rect.X + 16, rect.Y + rect.Height - 120, rect.Width - 32, 40);
            TextRenderer.DrawText(g, title, titleFont, titleRect, Color.White,
                TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);

            // Small hint text (useful for early demo).
            using var hintFont = new Font(Font.FontFamily, 10f, FontStyle.Regular);
            var hintRect = new Rectangle(rect.X + 16, rect.Y + rect.Height - 78, rect.Width - 32, 50);
            TextRenderer.DrawText(g,
                "Tip: Use File > Load Images Folder, then Animation > Start.",
                hintFont, hintRect, Color.Gainsboro,
                TextFormatFlags.WordBreak);
        }

        private static void DrawBorder(Graphics g, Rectangle rect)
        {
            // Rounded border for a modern "card" look.
            using var pen = new Pen(Color.FromArgb(80, 255, 255, 255), 2);
            using var path = RoundedRect(rect, 18);

            g.DrawPath(pen, path);
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private readonly RichTextBox _rtfRenderer = new RichTextBox
        {
            BorderStyle = BorderStyle.None,
            ScrollBars = RichTextBoxScrollBars.None,
            ReadOnly = true,
            BackColor = Color.Black,
            ForeColor = Color.White
        };

        private void DrawBodyRtf(Graphics g, Rectangle rect)
        {
            if (_model == null) return;

            var bodyRect = new Rectangle(
                rect.X + 16,
                rect.Y + rect.Height - 160,
                rect.Width - 32,
                55);

            if (bodyRect.Width <= 10 || bodyRect.Height <= 10) return;

            // Keep original RTF so we don't permanently overwrite user colors.
            string originalRtf = _model.BodyRtf ?? "";

            try
            {
                _rtfRenderer.Rtf = originalRtf;
            }
            catch
            {
                _rtfRenderer.Text = "";
                originalRtf = _rtfRenderer.Rtf; // safe fallback
            }

            _rtfRenderer.Width = bodyRect.Width;
            _rtfRenderer.Height = bodyRect.Height;

            // TEMPORARY: force readable preview color, but do NOT change the model/editor.
            string tempRtfBeforeColor = _rtfRenderer.Rtf;

            _rtfRenderer.SelectAll();
            _rtfRenderer.SelectionColor = System.Drawing.Color.Gainsboro;
            _rtfRenderer.DeselectAll();

            using (var bmp = new Bitmap(bodyRect.Width, bodyRect.Height))
            {
                _rtfRenderer.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                g.DrawImage(bmp, bodyRect);
            }

            // Restore renderer RTF so we don't "lock" the color for next operations.
            try
            {
                _rtfRenderer.Rtf = tempRtfBeforeColor;
            }
            catch
            {
                // ignore
            }
        }

    }
}
