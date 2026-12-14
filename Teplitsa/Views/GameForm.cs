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
        private Panel menuPanel;
        private Panel gamePanel;
        private Panel resultPanel;
        private Label resultTitle;
        private Label resultInfo;
        private Label timeLabel;
        private Label progressLabel;
        private Button lightButton;
        private TableLayoutPanel plantGrid;
        private Timer gameTimer = new Timer();
        private PlantCard[] plantCards = new PlantCard[6];
        private Image[] plantImages = new Image[6];
        private Color plantBackground;

        public GameForm()
        {
            InitializeComponent();
            MinimumSize = new Size(1000, 650);
            ClientSize = new Size(1200, 760);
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
            ShowMenu();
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
                if (model.Status == GameStatus.Playing)
                    HandleLightButtonClick(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            gameTimer.Stop();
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
            screen.BringToFront();
        }

        private void ShowMenu()
        {
            gameTimer.Stop();
            ShowScreen(menuPanel);
        }

        private void HandlePlayButtonClick(object sender, EventArgs e)
        {
            gameTimer.Stop();
            controller.StartGame();
            plantGrid.Enabled = true;
            lightButton.Enabled = true;
            ShowScreen(gamePanel);
            gameTimer.Start();
        }

        private void HandleTimerTick(object sender, EventArgs e)
        {
            if (!gameTimer.Enabled || !gamePanel.Visible)
                return;
            controller.Update(1);
        }

        private void HandleStateChanged()
        {
            UpdateTimeLabel();
            UpdateLighting();
            UpdatePlantLabels();
            Invalidate();
            if (model.Status != GameStatus.Playing)
            {
                plantGrid.Enabled = false;
                lightButton.Enabled = false;
                ShowResult();
            }
        }

        private string GetTimeText()
        {
            return (model.TimeLeft / 60).ToString("00") + ":"
                + (model.TimeLeft % 60).ToString("00");
        }

        private void UpdateTimeLabel()
        {
            timeLabel.Text = "Осталось времени\n" + GetTimeText();
            if (model.EndReason == GameEndReason.TimeExpired)
                timeLabel.Text = "Время вышло\n" + GetTimeText();
        }

        private void ShowResult()
        {
            gameTimer.Stop();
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
            resultInfo.Text = reason + "\n\nВыросло: " + model.GrownCount
                + " из 6\nПогибло: " + model.DeadCount
                + "\nОсталось времени: " + GetTimeText();
            ShowScreen(resultPanel);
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

        private void UpdatePlantLabels()
        {
            for (var i = 0; i < model.Plants.Count; i++)
                plantCards[i].UpdatePlant(model.Plants[i], model.Status == GameStatus.Playing, plantBackground);
            progressLabel.Text = "Выращено: " + model.GrownCount
                + " из 4   Погибло: " + model.DeadCount + " из 3";
            UpdatePlantHint();
        }

        private void UpdatePlantHint()
        {
            if (model.Status != GameStatus.Playing)
                return;
            var thirstiestIndex = -1;
            var weakestIndex = -1;
            for (var i = 0; i < model.Plants.Count; i++)
            {
                var plant = model.Plants[i];
                if (plant.Health <= 0 || plant.Growth >= 100)
                    continue;
                if (plant.Health <= 30)
                {
                    if (weakestIndex == -1 || plant.Health < model.Plants[weakestIndex].Health)
                        weakestIndex = i;
                }
                if (plant.Moisture < 30)
                {
                    if (thirstiestIndex == -1 || plant.Moisture < model.Plants[thirstiestIndex].Moisture)
                        thirstiestIndex = i;
                }
            }
            if (weakestIndex != -1)
                plantCards[weakestIndex].ShowHint("Я умираю!");
            else if (thirstiestIndex != -1)
                plantCards[thirstiestIndex].ShowHint("Я хочу пить!");
        }

        private void HandleRulesButtonClick(object sender, EventArgs e)
        {
            var rulesForm = new RulesForm(Font);
            rulesForm.ShowDialog(this);
            rulesForm.Dispose();
        }

        private void HandleMenuButtonClick(object sender, EventArgs e)
        {
            ShowMenu();
        }

        private void HandleExitButtonClick(object sender, EventArgs e)
        {
            Close();
        }
    }
}
