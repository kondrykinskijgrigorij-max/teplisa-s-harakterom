using System;
using System.Drawing;
using System.Windows.Forms;
using Teplitsa.Models;

namespace Teplitsa.Views
{
    // Вся отрисовка одной карточки находится рядом, в одном классе.
    public class PlantCard : TableLayoutPanel
    {
        private Label infoLabel;
        private Label hintLabel;
        private Button waterButton;
        private Panel pictureFrame;
        private PlantPicture plantPicture;

        public PlantCard(Plant plant, Image image, int index, EventHandler waterClickHandler)
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(8);
            BackColor = ViewHelper.CardBackground;
            ColumnCount = 1;
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ViewHelper.AddRows(this, SizeType.Absolute, 40, 28);
            ViewHelper.AddRows(this, SizeType.Percent, 100);
            ViewHelper.AddRows(this, SizeType.Absolute, 44, 40);

            var light = "тень";
            if (plant.Type == PlantType.LightLoving)
                light = "солнце";
            var caption = ViewHelper.CreateLabel((index + 1) + ". " + plant.Name
                + " · " + light + "\n" + ViewHelper.GetPlantDescription(plant), 10, true);
            caption.Margin = new Padding(4, 2, 4, 2);
            if (plant.Type == PlantType.LightLoving)
                caption.ForeColor = Color.FromArgb(147, 100, 44);
            Controls.Add(caption, 0, 0);

            hintLabel = ViewHelper.CreateLabel("", 11, true);
            hintLabel.Margin = new Padding(12, 0, 12, 0);
            hintLabel.BorderStyle = BorderStyle.FixedSingle;
            hintLabel.AccessibleName = "Реплика растения " + (index + 1);
            hintLabel.Visible = false;
            Controls.Add(hintLabel, 0, 1);

            plantPicture = new PlantPicture(image);
            plantPicture.Dock = DockStyle.Fill;
            plantPicture.BackColor = BackColor;
            plantPicture.AccessibleName = plant.Name;
            plantPicture.Tag = index;
            plantPicture.Click += waterClickHandler;
            pictureFrame = new Panel();
            pictureFrame.Dock = DockStyle.Fill;
            pictureFrame.Margin = new Padding(4, 0, 4, 0);
            pictureFrame.Padding = new Padding(3);
            pictureFrame.BackColor = BackColor;
            pictureFrame.Controls.Add(plantPicture);
            Controls.Add(pictureFrame, 0, 2);

            infoLabel = ViewHelper.CreateLabel("", 10, false);
            infoLabel.Margin = new Padding(2);
            Controls.Add(infoLabel, 0, 3);
            waterButton = ViewHelper.CreateButton("Полить", false);
            waterButton.Tag = index;
            waterButton.Click += waterClickHandler;
            Controls.Add(waterButton, 0, 4);
        }

        public void UpdatePlant(Plant plant, bool isPlaying, Color background)
        {
            BackColor = background;
            plantPicture.BackColor = background;
            pictureFrame.BackColor = background;
            hintLabel.Text = "";
            hintLabel.Visible = false;
            infoLabel.Text = "Влажность: " + plant.Moisture + "   Здоровье: "
                + plant.Health + "\nРост: " + plant.Growth + "%";
            infoLabel.ForeColor = ViewHelper.Green;
            waterButton.Text = "Полить";
            waterButton.Enabled = isPlaying && plant.Growth < 100 && plant.Health > 0;
            if (plant.Health > 0 && plant.Growth < 100)
            {
                if (plant.Health <= 30)
                    infoLabel.ForeColor = ViewHelper.DangerText;
                else if (plant.Moisture < 30)
                    infoLabel.ForeColor = Color.FromArgb(142, 83, 25);
                else if (plant.Moisture > 70)
                    infoLabel.ForeColor = Color.FromArgb(38, 80, 119);
                if (plant.Moisture < 30 || plant.Health <= 30)
                    pictureFrame.BackColor = ViewHelper.WarningRed;
            }
            if (plant.Growth >= 100)
                waterButton.Text = "Выросло";
            if (plant.Health <= 0)
            {
                waterButton.Text = "Погибло";
                infoLabel.ForeColor = ViewHelper.DangerText;
            }
        }

        public void ShowHint(string message)
        {
            hintLabel.Text = message;
            hintLabel.ForeColor = ViewHelper.WarningRed;
            hintLabel.BackColor = Color.FromArgb(255, 230, 225);
            hintLabel.Visible = true;
        }
    }
}
