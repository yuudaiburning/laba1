public static class CaptchaGenerator
{
    public static Bitmap Generate(string text)
    {
        Bitmap bmp = new Bitmap(180, 60);
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.White);
            Random rnd = new Random();
            Font font = new Font("Arial", 24, FontStyle.Bold);

            for (int i = 0; i < text.Length; i++)
            {
                float x = 20 + i * 35 + rnd.Next(-10, 10);
                float y = 10 + rnd.Next(-10, 10);
                float angle = rnd.Next(-30, 30);

                g.TranslateTransform(x, y);
                g.RotateTransform(angle);
                g.DrawString(text[i].ToString(), font, Brushes.DarkBlue, 0, 0);
                g.RotateTransform(-angle);
                g.TranslateTransform(-x, -y);
            }

            // Шум
            for (int i = 0; i < 30; i++)
            {
                int x1 = rnd.Next(bmp.Width);
                int y1 = rnd.Next(bmp.Height);
                int x2 = rnd.Next(bmp.Width);
                int y2 = rnd.Next(bmp.Height);
                g.DrawLine(Pens.Gray, x1, y1, x2, y2);
            }
        }
        return bmp;
    }
}