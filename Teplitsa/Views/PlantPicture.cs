using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Teplitsa.Views
{
    // Отдельная PNG-картинка. Масштаб сохраняет пропорции растения.
    public class PlantPicture : Control
    {
        private Image image;

        public PlantPicture(Image plantImage)
        {
            image = plantImage;
            DoubleBuffered = true;
            ResizeRedraw = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 20 || Height < 20)
                return;
            // Увеличиваем целым масштабом, а в маленьком окне
            // при необходимости уменьшаем, чтобы картинка не обрезалась.
            var scale = System.Math.Min((Width - 12) / (float)image.Width,
                (Height - 12) / (float)image.Height);
            if (scale >= 1)
                scale = System.Math.Min((int)scale, 6);

            var width = System.Math.Max(1, (int)(image.Width * scale));
            var height = System.Math.Max(1, (int)(image.Height * scale));
            var destination = new Rectangle((Width - width) / 2,
                (Height - height) / 2, width, height);
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.DrawImage(image, destination, 0, 0, image.Width, image.Height,
                GraphicsUnit.Pixel);
        }
    }
}
