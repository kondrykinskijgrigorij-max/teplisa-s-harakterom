using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Teplitsa.Models;
using Teplitsa.Controllers;

namespace Teplitsa.Views
{
    public partial class GameForm : Form
    {
        private GameModel model;
        private GameController controller;
        private TableLayoutPanel menuPanel;
        private TableLayoutPanel gamePanel;
        private TableLayoutPanel resultPanel;
        private Label resultTitle;
        private Label resultInfo;
        private Label timeLabel;
        private Label progressLabel;
        private Button lightButton;
        private readonly Timer gameTimer = new Timer();
        private readonly PlantCard[] plantCards = new PlantCard[6];
        private readonly Image[] plantImages = new Image[6];
        private Color plantBackground;

        public GameForm()
        {
            InitializeComponent();
            MinimumSize = new Size(1000, 650);
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 11);
            BackColor = ViewHelper.Cream;
            ForeColor = ViewHelper.Green;
            DoubleBuffered = true;
            for (var i = 0; i < plantImages.Length; i++)
            {
                var path = Path.Combine(Application.StartupPath, "Assets", "plant" + (i + 1) + ".png");
                plantImages[i] = Image.FromFile(path);
            }
            CreateMenu();
            CreateGameScreen();
            CreateResultScreen();
            gameTimer.Interval = 1000;
            gameTimer.Tick += HandleTimerTick;
            ShowScreen(menuPanel);
        }

        public void SetGame(GameModel gameModel, GameController gameController)
        {
            if (model != null)
                model.StateChanged -= HandleStateChanged;
            model = gameModel;
            controller = gameController;
            model.StateChanged += HandleStateChanged;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (gamePanel.Visible && keyData == Keys.Space)
            {
                controller.SwitchLight();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            gameTimer.Dispose();
            if (model != null)
                model.StateChanged -= HandleStateChanged;
            foreach (var image in plantImages)
                image.Dispose();
            base.OnFormClosed(e);
        }

        private void ShowScreen(Panel screen)
        {
            menuPanel.Visible = screen == menuPanel;
            gamePanel.Visible = screen == gamePanel;
            resultPanel.Visible = screen == resultPanel;
            gameTimer.Enabled = screen == gamePanel;
        }

        private void HandlePlayButtonClick(object sender, EventArgs e)
        {
            controller.StartGame();
            ShowScreen(gamePanel);
        }

        private void HandleTimerTick(object sender, EventArgs e)
        {
            controller.Update(1);
        }

        private void HandleWaterButtonClick(object sender, EventArgs e)
        {
            var clickedControl = (Control)sender;
            var index = (int)clickedControl.Tag;
            controller.WaterPlant(index);
        }

        private void HandleLightButtonClick(object sender, EventArgs e)
        {
            controller.SwitchLight();
        }

        private void HandleStateChanged()
        {
            if (model.Status != GameStatus.Playing)
            {
                ShowResult();
                return;
            }

            timeLabel.Text = "Осталось времени\n" + GetTimeText();
            progressLabel.Text = $"Выращено: {model.GrownCount} из 4   Погибло: {model.DeadCount} из 3";
            UpdateLighting();
            var speakerIndex = model.UpdatePlantHint();
            for (var i = 0; i < model.Plants.Count; i++)
                plantCards[i].UpdatePlant(model.Plants[i], i == speakerIndex, plantBackground);
            Invalidate();
        }

        private string GetTimeText()
        {
            var minutes = model.TimeLeft / 60;
            var seconds = model.TimeLeft % 60;
            return $"{minutes:00}:{seconds:00}";
        }

        private void ShowResult()
        {
            string reason;
            if (model.Status == GameStatus.Won)
            {
                resultTitle.Text = "Победа!";
                resultTitle.ForeColor = ViewHelper.Green;
                reason = "Вы вырастили не меньше четырёх растений.";
            }
            else
            {
                resultTitle.Text = "Поражение";
                resultTitle.ForeColor = ViewHelper.DangerText;
                if (model.EndReason == GameEndReason.PlantsDied)
                    reason = "Погибли три или больше растений.";
                else
                    reason = "Время закончилось.";
            }
            resultInfo.Text = $"{reason}\n\nВыросло: {model.GrownCount} из 6"
                + $"\nПогибло: {model.DeadCount}\nОсталось времени: {GetTimeText()}";
            ShowScreen(resultPanel);
        }

        private void UpdateLighting()
        {
            if (model.Light == LightMode.Sun)
            {
                gamePanel.BackColor = Color.FromArgb(250, 239, 209);
                plantBackground = Color.FromArgb(255, 250, 231);
                lightButton.BackColor = ViewHelper.Green;
                lightButton.Text = "Сейчас: солнце\nПереключить на тень";
            }
            else
            {
                gamePanel.BackColor = Color.FromArgb(197, 215, 228);
                plantBackground = Color.FromArgb(222, 233, 242);
                lightButton.BackColor = Color.FromArgb(53, 79, 107);
                lightButton.Text = "Сейчас: тень\nПереключить на солнце";
            }
        }

        private void HandleRulesButtonClick(object sender, EventArgs e)
        {
            using var rulesForm = new RulesForm(Font);
            rulesForm.ShowDialog(this);
        }

        private void HandleMenuButtonClick(object sender, EventArgs e)
        {
            ShowScreen(menuPanel);
        }

        private void HandleExitButtonClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
