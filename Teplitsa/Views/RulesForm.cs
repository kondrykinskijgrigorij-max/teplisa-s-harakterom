using System.Drawing;
using System.Windows.Forms;
using Teplitsa.Models;

namespace Teplitsa.Views
{
    public class RulesForm : Form
    {
        public RulesForm(Font font)
        {
            var rulesText =
                "ЦЕЛЬ И УПРАВЛЕНИЕ\r\n"
                + "Вырастите минимум 4 растения из 6 за 3 минуты.\r\n"
                + "Поражение: погибли минимум 3 растения или закончилось время.\r\n"
                + "Картинка растения или кнопка «Полить» — полив.\r\n"
                + "Кнопка освещения или пробел — смена солнца и тени.\r\n\r\n"
                + "УХОД\r\n"
                + "Полив добавляет 20 влажности, максимум — 100.\r\n"
                + "Вода расходуется раз в 3 секунды. Расход у каждого растения свой.\r\n"
                + "На солнце вода расходуется быстрее, чем в тени.\r\n"
                + "Рост идёт каждую секунду при подходящем свете и влажности 30–70.\r\n"
                + "При неподходящих условиях накопленный рост сохраняется.\r\n"
                + "При влажности ниже 30 или выше 70 здоровье падает на 4 в секунду.\r\n"
                + "Неподходящий свет сам по себе не наносит урон.\r\n"
                + "Здоровье не восстанавливается. При здоровье 0 растение погибает.\r\n"
                + "При росте 100 растение больше не требует ухода.\r\n\r\n"
                + "РАСТЕНИЯ И ИХ ОСОБЕННОСТИ\r\n"
                + "Быстрые растения требуют больше воды, медленные — меньше.\r\n"
                + "Выбирайте, какие четыре растения будете выращивать.\r\n\r\n";

            var number = 1;
            foreach (var plant in GameModel.CreatePlants())
            {
                var light = "любит тень";
                if (plant.Type == PlantType.LightLoving)
                    light = "любит солнце";
                rulesText = rulesText + number + ". " + plant.Name + " — " + light + "\r\n"
                    + ViewHelper.GetPlantDescription(plant) + ".\r\n"
                    + "Рост: +" + plant.GrowthPerSecond + " в секунду при подходящих условиях.\r\n"
                    + "Расход воды раз в 3 секунды: солнце −" + plant.WaterUseSun
                    + ", тень −" + plant.WaterUseShade + ".\r\n\r\n";
                number = number + 1;
            }

            rulesText = rulesText
                + "ПОДСКАЗКИ\r\n"
                + "Красная рамка: влажность ниже 30 или здоровье 30 и меньше.\r\n"
                + "Одно растение показывает реплику: самое слабое, затем самое сухое.\r\n"
                + "При равных показателях выбирается первое по порядку.\r\n"
                + "Кнопка «Играть» всегда начинает новую партию. Сохранений нет.";

            Text = "Правила и особенности растений";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(820, 620);
            MinimumSize = new Size(650, 450);
            Font = font;
            BackColor = ViewHelper.Cream;
            Padding = new Padding(16);
            MinimizeBox = false;
            ShowInTaskbar = false;
            var rulesLayout = ViewHelper.CreateTable(100);
            ViewHelper.AddRows(rulesLayout, SizeType.Percent, 100);
            ViewHelper.AddRows(rulesLayout, SizeType.Absolute, 48);
            Controls.Add(rulesLayout);
            var rulesTextBox = new TextBox();
            rulesTextBox.Multiline = true;
            rulesTextBox.ReadOnly = true;
            rulesTextBox.ScrollBars = ScrollBars.Vertical;
            rulesTextBox.Dock = DockStyle.Fill;
            rulesTextBox.BorderStyle = BorderStyle.None;
            rulesTextBox.BackColor = ViewHelper.Cream;
            rulesTextBox.ForeColor = ViewHelper.Green;
            rulesTextBox.Text = rulesText;
            rulesLayout.Controls.Add(rulesTextBox, 0, 0);
            var closeButton = ViewHelper.CreateButton("Понятно", true);
            closeButton.DialogResult = DialogResult.OK;
            rulesLayout.Controls.Add(closeButton, 0, 1);
            AcceptButton = closeButton;
        }
    }
}
