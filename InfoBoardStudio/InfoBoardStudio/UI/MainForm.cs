using System;
using System.Windows.Forms;
using InfoBoardStudio.Models;
using InfoBoardStudio.Services;
using InfoBoardStudio.UI.Controls;
using InfoBoardStudio.Resources; // <-- Resources: Strings.resx / Strings.bg.resx

namespace InfoBoardStudio.UI
{
    // Валери Стоянов F116382
    // Main application window.
    // Demonstrates menus, timers, custom graphics, and runtime localization via .resx resources.
    public sealed partial class MainForm : Form
    {
        private readonly CardModel _card = new();
        private readonly SlideshowService _slideshow = new();
        private readonly System.Windows.Forms.Timer _timer = new();

        private readonly CardPreviewControl _preview = new();

        private readonly CardStorageService _storage = new();


        // Menu items stored as fields so we can update their text on language change.
        private MenuStrip _menu = null!;

        private ToolStripMenuItem _mFile = null!;
        private ToolStripMenuItem _mOpenFolder = null!;
        private ToolStripMenuItem _mExit = null!;

        private ToolStripMenuItem _mAnim = null!;
        private ToolStripMenuItem _mStart = null!;
        private ToolStripMenuItem _mStop = null!;
        private ToolStripMenuItem _mSpeed = null!;
        private ToolStripMenuItem _mSlow = null!;
        private ToolStripMenuItem _mNormal = null!;
        private ToolStripMenuItem _mFast = null!;

        private ToolStripMenuItem _mLang = null!;
        private ToolStripMenuItem _mEn = null!;
        private ToolStripMenuItem _mBg = null!;

        private ToolStripMenuItem _mHelp = null!;
        private ToolStripMenuItem _mAbout = null!;

        private RichTextBox _editor = null!;
        private ToolStrip _textTools = null!;
        private SplitContainer _split = null!;

        private ToolStripMenuItem _mSaveCard = null!;
        private ToolStripMenuItem _mLoadCard = null!;

        private Panel _toolbarPanel = null!;
        private Button _btnBold = null!;
        private Button _btnItalic = null!;
        private Button _btnUnderline = null!;
        private Button _btnColor = null!;
        private ComboBox _cmbSize = null!;

        private ToolStripMenuItem _mView = null!;
        private ToolStripMenuItem _mTheme = null!;
        private ToolStripMenuItem _mThemeLight = null!;
        private ToolStripMenuItem _mThemeDark = null!;


        public MainForm()
        {
            // Default language at startup:
            LocalizationService.SetLanguage("en");

            Width = 1100;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            BuildMenu();
            BuildLayout();
            ApplyLocalization();

            SetTheme(_card.Theme);

            _preview.SetModel(_card);

            // Timer drives the animation (slideshow + subtle pan).
            _timer.Interval = _card.Animation.IntervalMs;
            _timer.Tick += (_, __) =>
            {
                if (_card.Animation.Enabled)
                {
                    var next = _slideshow.Next();
                    _preview.SetImagePath(next);
                }

                _preview.TickPan();
            };
        }

        private void BuildLayout()
        {
            _split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = (int)(Width * 0.7)
            };

            // LEFT: Preview
            _preview.Dock = DockStyle.Fill;
            _split.Panel1.Controls.Add(_preview);

            // RIGHT: create editor FIRST
            var editorWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 80, 10, 80),
                BackColor = System.Drawing.Color.White
            };

            _editor = new RichTextBox
            {
                Dock = DockStyle.Fill,
                DetectUrls = true,
                BorderStyle = BorderStyle.None
            };

            try { _editor.Rtf = _card.BodyRtf; }
            catch { _editor.Text = "Invalid RTF format."; }

            _editor.TextChanged += (_, __) =>
            {
                _card.BodyRtf = _editor.Rtf;
                _preview.SetModel(_card);
                _preview.Invalidate();
            };

            var toolbar = BuildTextToolbarPanel();
            editorWrapper.Controls.Add(_editor);
            _split.Panel2.Controls.Add(editorWrapper);
            _split.Panel2.Controls.Add(toolbar);
            toolbar.BringToFront();

            Controls.Add(_split);
            _split.BringToFront();
            _menu.BringToFront();
        }

        private Control BuildTextToolbarPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 70,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10, 20, 10, 6)
            };

            _btnBold = new Button { Text = "B", Width = 40, Height = 28 };
            _btnBold.Font = new System.Drawing.Font(_btnBold.Font, System.Drawing.FontStyle.Bold);
            _btnBold.Click += (_, __) => ToggleStyle(System.Drawing.FontStyle.Bold);

            _btnItalic = new Button { Text = "I", Width = 40, Height = 28 };
            _btnItalic.Font = new System.Drawing.Font(_btnItalic.Font, System.Drawing.FontStyle.Italic);
            _btnItalic.Click += (_, __) => ToggleStyle(System.Drawing.FontStyle.Italic);

            _btnUnderline = new Button { Text = "U", Width = 40, Height = 28 };
            _btnUnderline.Font = new System.Drawing.Font(_btnUnderline.Font, System.Drawing.FontStyle.Underline);
            _btnUnderline.Click += (_, __) => ToggleStyle(System.Drawing.FontStyle.Underline);

            _btnColor = new Button { Text = "Color", Width = 70, Height = 28 };
            _btnColor.Click += (_, __) =>
            {
                using var dlg = new ColorDialog();
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _editor.SelectionColor = dlg.Color;
                    _editor.Focus();
                }
            };

            _cmbSize = new ComboBox
            {
                Height = 28,
                Width = 70,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cmbSize.Items.AddRange(new object[] { "10", "12", "14", "16", "18", "20", "24", "28" });
            _cmbSize.SelectedIndexChanged += (_, __) =>
            {
                if (float.TryParse(_cmbSize.SelectedItem?.ToString(), out float size))
                    ChangeFontSize(size);
            };
            _cmbSize.SelectedItem = "12";

            panel.Controls.Add(_btnBold);
            panel.Controls.Add(_btnItalic);
            panel.Controls.Add(_btnUnderline);
            panel.Controls.Add(_btnColor);
            panel.Controls.Add(_cmbSize);

            return panel;
        }

        private void ToggleStyle(System.Drawing.FontStyle style)
        {
            if (_editor.SelectionFont == null)
                return;

            var currentStyle = _editor.SelectionFont.Style;

            // Toggle the requested style on/off
            var newStyle = currentStyle.HasFlag(style)
                ? currentStyle & ~style
                : currentStyle | style;

            _editor.SelectionFont = new System.Drawing.Font(
                _editor.SelectionFont.FontFamily,
                _editor.SelectionFont.Size,
                newStyle);

            _editor.Focus();
        }

        private void ChangeFontSize(float newSize)
        {
            if (_editor.SelectionFont == null)
                return;

            _editor.SelectionFont = new System.Drawing.Font(
                _editor.SelectionFont.FontFamily,
                newSize,
                _editor.SelectionFont.Style);

            _editor.Focus();
        }


        private void BuildMenu()
        {
            _menu = new MenuStrip();
            _menu.Dock = DockStyle.Top;

            // FILE
            _mFile = new ToolStripMenuItem();
            _mOpenFolder = new ToolStripMenuItem();
            _mOpenFolder.Click += (_, __) => LoadImagesFolder();

            _mExit = new ToolStripMenuItem();
            _mExit.Click += (_, __) => Close();

            _mSaveCard = new ToolStripMenuItem();
            _mSaveCard.Click += (_, __) => SaveCard();

            _mLoadCard = new ToolStripMenuItem();
            _mLoadCard.Click += (_, __) => LoadCard();

            _mFile.DropDownItems.Add(_mOpenFolder);
            _mFile.DropDownItems.Add(new ToolStripSeparator());
            _mFile.DropDownItems.Add(_mSaveCard);
            _mFile.DropDownItems.Add(_mLoadCard);
            _mFile.DropDownItems.Add(new ToolStripSeparator());
            _mFile.DropDownItems.Add(_mExit);

            // ANIMATION
            _mAnim = new ToolStripMenuItem();
            _mStart = new ToolStripMenuItem();
            _mStart.Click += (_, __) => StartAnimation();

            _mStop = new ToolStripMenuItem();
            _mStop.Click += (_, __) => StopAnimation();

            _mSpeed = new ToolStripMenuItem();
            _mSlow = new ToolStripMenuItem();
            _mSlow.Click += (_, __) => SetSpeed(3000);

            _mNormal = new ToolStripMenuItem();
            _mNormal.Click += (_, __) => SetSpeed(2000);

            _mFast = new ToolStripMenuItem();
            _mFast.Click += (_, __) => SetSpeed(1000);

            _mSpeed.DropDownItems.Add(_mSlow);
            _mSpeed.DropDownItems.Add(_mNormal);
            _mSpeed.DropDownItems.Add(_mFast);

            _mAnim.DropDownItems.Add(_mStart);
            _mAnim.DropDownItems.Add(_mStop);
            _mAnim.DropDownItems.Add(new ToolStripSeparator());
            _mAnim.DropDownItems.Add(_mSpeed);

            // LANGUAGE
            _mLang = new ToolStripMenuItem();
            _mEn = new ToolStripMenuItem();
            _mEn.Click += (_, __) => ChangeLanguage("en");

            _mBg = new ToolStripMenuItem();
            _mBg.Click += (_, __) => ChangeLanguage("bg");

            _mLang.DropDownItems.Add(_mEn);
            _mLang.DropDownItems.Add(_mBg);

            // HELP
            _mHelp = new ToolStripMenuItem();
            _mAbout = new ToolStripMenuItem();
            _mAbout.Click += (_, __) => new AboutForm().ShowDialog(this);

            _mHelp.DropDownItems.Add(_mAbout);

            // THEME
            _mView = new ToolStripMenuItem();

            _mTheme = new ToolStripMenuItem();
            _mThemeLight = new ToolStripMenuItem();
            _mThemeDark = new ToolStripMenuItem();

            _mThemeLight.Click += (_, __) => SetTheme("Light");
            _mThemeDark.Click += (_, __) => SetTheme("Dark");

            _mTheme.DropDownItems.Add(_mThemeLight);
            _mTheme.DropDownItems.Add(_mThemeDark);

            _mView.DropDownItems.Add(_mTheme);

            _menu.Items.Add(_mFile);
            _menu.Items.Add(_mView);
            _menu.Items.Add(_mAnim);
            _menu.Items.Add(_mLang);
            _menu.Items.Add(_mHelp);

            MainMenuStrip = _menu;
            Controls.Add(_menu);
        }

    
        // Updates all UI text by reading the currently selected resource file.
        // This must be called after changing the culture.

        private void ApplyLocalization()
        {
            Text = Strings.AppTitle;

            _mFile.Text = Strings.MenuFile;
            _mOpenFolder.Text = Strings.MenuOpenFolder;
            _mExit.Text = Strings.MenuExit;

            _mAnim.Text = Strings.MenuAnimation;
            _mStart.Text = Strings.MenuStart;
            _mStop.Text = Strings.MenuStop;
            _mSpeed.Text = Strings.MenuSpeed;
            _mSlow.Text = Strings.SpeedSlow;
            _mNormal.Text = Strings.SpeedNormal;
            _mFast.Text = Strings.SpeedFast;

            _mLang.Text = Strings.MenuLanguage;
            _mEn.Text = Strings.LangEnglish;
            _mBg.Text = Strings.LangBulgarian;

            _mHelp.Text = Strings.MenuHelp;
            _mAbout.Text = Strings.MenuAbout;

            _mSaveCard.Text = Strings.MenuSaveCard;
            _mLoadCard.Text = Strings.MenuLoadCard;

            _mView.Text = Strings.MenuView;
            _mTheme.Text = Strings.MenuTheme;
            _mThemeLight.Text = Strings.ThemeLight;
            _mThemeDark.Text = Strings.ThemeDark;
        }

    
        // Switches the language at runtime and refreshes the UI.

        private void ChangeLanguage(string cultureName)
        {
            LocalizationService.SetLanguage(cultureName);
            _card.Language = cultureName;
            ApplyLocalization();
        }

        private void LoadImagesFolder()
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = Strings.DlgSelectFolderTitle
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            _card.ImagesFolder = dlg.SelectedPath;
            try
            {
                _slideshow.LoadFolder(dlg.SelectedPath);

                // Immediately show the first image (if any).
                _preview.SetImagePath(_slideshow.Current);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Strings.ErrorTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartAnimation()
        {
            _card.Animation.Enabled = true;
            if (!_timer.Enabled) _timer.Start();
        }

        private void StopAnimation()
        {
            _card.Animation.Enabled = false;
            _timer.Stop();
        }

        private void SetSpeed(int intervalMs)
        {
            _card.Animation.IntervalMs = intervalMs;
            _timer.Interval = intervalMs;
        }

        private void SaveCard()
        {
            using var dlg = new SaveFileDialog
            {
                Title = Strings.DlgSaveCardTitle,
                Filter = "JSON files (*.json)|*.json",
                DefaultExt = "json",
                FileName = "card.json"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                // Ensure we save the latest RTF from editor.
                _card.BodyRtf = _editor.Rtf;

                _storage.Save(dlg.FileName, _card);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Strings.ErrorTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCard()
        {
            using var dlg = new OpenFileDialog
            {
                Title = Strings.DlgLoadCardTitle,
                Filter = "JSON files (*.json)|*.json"
            };

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var loaded = _storage.Load(dlg.FileName);

                // Copy loaded card data into current model (simple approach).
                _card.Title = loaded.Title;
                _card.BodyRtf = loaded.BodyRtf;
                _card.Theme = loaded.Theme;

                _card.Animation.Enabled = loaded.Animation?.Enabled ?? true;
                _card.Animation.IntervalMs = loaded.Animation?.IntervalMs ?? 2000;
                _card.Animation.PanEffectEnabled = loaded.Animation?.PanEffectEnabled ?? true;

                _card.ImagePaths = loaded.ImagePaths ?? new System.Collections.Generic.List<string>();

                if (!string.IsNullOrWhiteSpace(_card.Language))
                {
                    LocalizationService.SetLanguage(_card.Language);
                    ApplyLocalization();
                }
                SetTheme(_card.Theme);

                // Update editor + preview
                _editor.Rtf = _card.BodyRtf;
                _preview.SetModel(_card);
                _preview.Invalidate();

                if (!string.IsNullOrWhiteSpace(_card.ImagesFolder) && System.IO.Directory.Exists(_card.ImagesFolder))
                {
                    _slideshow.LoadFolder(_card.ImagesFolder);
                    _preview.SetImagePath(_slideshow.Current);
                }
                else if (_card.ImagePaths != null && _card.ImagePaths.Count > 0)
                {
                    // fallback: show first saved path (if it still exists)
                    _preview.SetImagePath(_card.ImagePaths[0]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Strings.ErrorTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetTheme(string theme)
        {
            _card.Theme = theme;
            ThemeManager.Apply(this, theme);

            // Optional: make sure MenuStrip stays on top (prevents overlap glitches)
            _menu.BringToFront();

            _preview.Invalidate();
        }


    }
}
