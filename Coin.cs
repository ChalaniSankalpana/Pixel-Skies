using SplashKitSDK;

namespace PixelSkies
{
    public class Coin : Sprite2D
    {
        private readonly Window _win;

        public Coin(Bitmap bmp, Window win, double x, double y)
            : base(bmp, x, y)
        {
            _win = win;
        }

        public void Update()
        {
            Y += Config.CoinFallSpeed;
            if (Y > _win.Height + 20) RespawnTop();
        }

        public void RespawnTop()
        {
            X = SplashKit.Rnd(0, (int)(_win.Width - (float)W));
            Y = -H - SplashKit.Rnd(20, 120);
        }
    }
}
