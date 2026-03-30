using SplashKitSDK;

namespace PixelSkies
{
    public class Enemy : Sprite2D
    {
        private readonly Window _win;
        private readonly double _speed;

        public Enemy(Bitmap bmp, Window win, double x, double y, double fallSpeed)
            : base(bmp, x, y)
        {
            _win = win;
            _speed = fallSpeed;
        }

        public void Update()
        {
            Y += _speed;
            if (Y > _win.Height + 20) RespawnTop();
        }

        public void RespawnTop()
        {
            X = SplashKit.Rnd(0, (int)(_win.Width - (float)W));
            Y = -H - SplashKit.Rnd(20, 120);
        }
    }
}
