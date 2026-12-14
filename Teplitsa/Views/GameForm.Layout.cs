using System.Drawing;
using System.Windows.Forms;
using Teplitsa.Models;

namespace Teplitsa.Views
{
    public partial class GameForm
    {
        private void CreateMenu()
        {
            menuPanel = ViewHelper.CreateTable(42, 58);
            ViewHelper.AddRows(menuPanel, SizeType.Percent, 100);
            Controls.Add(menuPanel);

            var left = ViewHelper.CreateTable(100);
            left.BackColor = ViewHelper.Green;
            left.ForeColor = ViewHelper.Cream;
            left.Padding = new Padding(26);
            ViewHelper.AddRows(left, SizeType.Percent, 12, 28, 15, 12, 12, 12, 9);
            left.Controls.Add(ViewHelper.CreateLabel("Теплица\nс характером", 29, true), 0, 1);
            var menuDescription = ViewHelper.CreateLabel(
                "Немного света. Немного воды.\nИ ваша теплица оживает.", 12, false);
            left.Controls.Add(menuDescription, 0, 2);
            var play = ViewHelper.CreateButton("Играть", false, HandlePlayButtonClick);
            play.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            left.Controls.Add(play, 0, 3);
            left.Controls.Add(ViewHelper.CreateButton("Правила", false, HandleRulesButtonClick), 0, 4);
            left.Controls.Add(ViewHelper.CreateButton("Выход", false, HandleExitButtonClick), 0, 5);
            menuPanel.Controls.Add(left, 0, 0);

            var right = ViewHelper.CreateTable(100);
            right.BackColor = ViewHelper.PaleGreen;
            right.Padding = new Padding(22);
            ViewHelper.AddRows(right, SizeType.Percent, 14, 74, 12);
            right.Controls.Add(ViewHelper.CreateLabel("Ваша маленькая теплица", 19, true), 0, 0);
            right.Controls.Add(CreatePlantGrid(false), 0, 1);
            right.Controls.Add(ViewHelper.CreateLabel("Шесть растений. У каждого свой характер.", 11, false), 0, 2);
            menuPanel.Controls.Add(right, 1, 0);
        }

        private TableLayoutPanel CreatePlantGrid(bool isInteractive)
        {
            var plants = GameModel.CreatePlants();
            var grid = ViewHelper.CreateTable(100f / 3, 100f / 3, 100f / 3);
            ViewHelper.AddRows(grid, SizeType.Percent, 50, 50);
            for (var i = 0; i < plants.Count; i++)
            {
                Control item;
                if (isInteractive)
                {
                    plantCards[i] = new PlantCard(plants[i], plantImages[i], i, HandleWaterButtonClick);
                    item = plantCards[i];
                }
                else
                {
                    item = new PlantPicture(plantImages[i]);
                    item.Dock = DockStyle.Fill;
                    item.Margin = new Padding(8, 16, 8, 20);
                    item.BackColor = ViewHelper.CardBackground;
                    item.AccessibleName = plants[i].Name;
                    item.Cursor = Cursors.Default;
                }
                grid.Controls.Add(item, i % 3, i / 3);
            }
            return grid;
        }

        private void CreateGameScreen()
        {
            gamePanel = ViewHelper.CreateTable(100);
            Controls.Add(gamePanel);
            gamePanel.Padding = new Padding(24, 12, 24, 12);
            ViewHelper.AddRows(gamePanel, SizeType.Absolute, 88);
            ViewHelper.AddRows(gamePanel, SizeType.Percent, 100);
            ViewHelper.AddRows(gamePanel, SizeType.Absolute, 76);

            var header = ViewHelper.CreateTable(42, 38, 20);
            header.Margin = new Padding(3);
            ViewHelper.AddRows(header, SizeType.Percent, 100);
            var titleBlock = ViewHelper.CreateTable(100);
            ViewHelper.AddRows(titleBlock, SizeType.Percent, 55, 45);
            var title = ViewHelper.CreateLabel("Теплица с характером", 18, true);
            title.TextAlign = ContentAlignment.MiddleLeft;
            titleBlock.Controls.Add(title, 0, 0);
            progressLabel = ViewHelper.CreateLabel("Выращено: 0 из 4   Погибло: 0 из 3", 11, false);
            progressLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleBlock.Controls.Add(progressLabel, 0, 1);
            header.Controls.Add(titleBlock, 0, 0);
            timeLabel = ViewHelper.CreateLabel("Осталось времени\n03:00", 18, true);
            header.Controls.Add(timeLabel, 1, 0);
            header.Controls.Add(ViewHelper.CreateButton("В меню", false, HandleMenuButtonClick), 2, 0);
            gamePanel.Controls.Add(header, 0, 0);
            gamePanel.Controls.Add(CreatePlantGrid(true), 0, 1);

            var footer = ViewHelper.CreateTable(65, 35);
            footer.Margin = new Padding(3);
            ViewHelper.AddRows(footer, SizeType.Percent, 100);
            var tip = ViewHelper.CreateLabel(
                "Вырастите 4 растения. Нажмите на растение, чтобы полить.\nВода расходуется раз в 3 секунды. Пробел — сменить свет.",
                11, false);
            tip.TextAlign = ContentAlignment.MiddleLeft;
            footer.Controls.Add(tip, 0, 0);
            lightButton = ViewHelper.CreateButton("Сменить освещение", true);
            lightButton.Click += HandleLightButtonClick;
            footer.Controls.Add(lightButton, 1, 0);
            gamePanel.Controls.Add(footer, 0, 2);
        }

        private void CreateResultScreen()
        {
            resultPanel = ViewHelper.CreateTable(20, 60, 20);
            ViewHelper.AddRows(resultPanel, SizeType.Percent, 100);
            resultPanel.BackColor = ViewHelper.PaleGreen;
            Controls.Add(resultPanel);
            var content = ViewHelper.CreateTable(100);
            content.Padding = new Padding(20);
            ViewHelper.AddRows(content, SizeType.Percent, 12, 20, 30, 12, 12, 14);
            resultPanel.Controls.Add(content, 1, 0);
            resultTitle = ViewHelper.CreateLabel("", 32, true);
            content.Controls.Add(resultTitle, 0, 1);
            resultInfo = ViewHelper.CreateLabel("", 15, false);
            content.Controls.Add(resultInfo, 0, 2);
            content.Controls.Add(ViewHelper.CreateButton("Сыграть ещё раз", true, HandlePlayButtonClick), 0, 3);
            content.Controls.Add(ViewHelper.CreateButton("В меню", false, HandleMenuButtonClick), 0, 4);
        }
    }
}
