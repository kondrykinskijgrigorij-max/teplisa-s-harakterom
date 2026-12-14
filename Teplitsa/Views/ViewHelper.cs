using System.Drawing;
using System.Windows.Forms;
using Teplitsa.Models;

namespace Teplitsa.Views
{
    // Общие настройки элементов, чтобы не повторять их в каждом окне.
    public static class ViewHelper
    {
        public static Color Green => Color.FromArgb(44, 76, 58);
        public static Color Cream => Color.FromArgb(248, 245, 235);
        public static Color PaleGreen => Color.FromArgb(232, 239, 222);
        public static Color WarningRed => Color.FromArgb(190, 49, 42);
        public static Color DangerText => Color.FromArgb(153, 65, 56);
        public static Color CardBackground => Color.FromArgb(253, 251, 244);

        public static Label CreateLabel(string text, float size, bool isBold)
        {
            var label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Margin = new Padding(8);
            var style = FontStyle.Regular;
            if (isBold)
                style = FontStyle.Bold;
            label.Font = new Font("Segoe UI", size, style);
            return label;
        }

        public static Button CreateButton(string text, bool isPrimary)
        {
            var button = new Button();
            button.Text = text;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(12, 6, 12, 6);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(172, 193, 160);
            button.Cursor = Cursors.Hand;
            button.BackColor = Cream;
            button.ForeColor = Green;
            if (isPrimary)
            {
                button.BackColor = Green;
                button.ForeColor = Color.White;
            }
            return button;
        }

        // Ширины столбцов задаются в процентах.
        public static TableLayoutPanel CreateTable(params float[] widths)
        {
            var table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.Margin = new Padding(0);
            table.ColumnCount = widths.Length;
            foreach (var width in widths)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            return table;
        }

        public static void AddRows(TableLayoutPanel table, SizeType type, params float[] sizes)
        {
            foreach (var size in sizes)
                table.RowStyles.Add(new RowStyle(type, size));
            table.RowCount = table.RowStyles.Count;
        }

        public static string GetPlantDescription(Plant plant)
        {
            if (plant.GrowthPerSecond >= 3)
                return "Быстрый рост, частый полив";
            if (plant.GrowthPerSecond == 2)
                return "Средний рост, умеренный полив";
            return "Медленный рост, редкий полив";
        }
    }
}
