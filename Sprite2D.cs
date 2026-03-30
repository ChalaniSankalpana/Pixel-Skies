using SplashKitSDK;

namespace PixelSkies
{
    public class Sprite2D
    {
        public Bitmap Bmp { get; }
        public double X, Y;
        public double W => Bmp.Width;
        public double H => Bmp.Height;

        public Sprite2D(Bitmap bmp, double x = 0, double y = 0)
        {
            Bmp = bmp; X = x; Y = y;
        }

        public virtual void Draw() => SplashKit.DrawBitmap(Bmp, X, Y);

        public bool Collides(Sprite2D other) =>
            SplashKit.BitmapCollision(Bmp, X, Y, other.Bmp, other.X, other.Y);
    }
}
