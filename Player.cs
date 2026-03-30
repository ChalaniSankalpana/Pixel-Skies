using System;
using SplashKitSDK;

namespace PixelSkies
{
    public class Player : Sprite2D
    {
        private readonly Window _win;
        public int Lives { get; private set; } = 3;
        public int Score { get; private set; } = 0;
        public int InvFrames { get; private set; } = 0;

        public Player(Bitmap bmp, Window win)
            : base(bmp, win.Width / 2.0, win.Height - 140)
        {
            _win = win;
        }

        public void Update()
        {
            float speed = Config.PlayerSpeed;
            if (SplashKit.KeyDown(KeyCode.LeftKey))  X -= speed;
            if (SplashKit.KeyDown(KeyCode.RightKey)) X += speed;
            if (SplashKit.KeyDown(KeyCode.UpKey))    Y -= speed;
            if (SplashKit.KeyDown(KeyCode.DownKey))  Y += speed;

            X = Math.Clamp(X, 0, _win.Width - W);
            Y = Math.Clamp(Y, 0, _win.Height - H);

            if (InvFrames > 0) InvFrames--;
        }

        public override void Draw()
        {
            // Blink while invincible
            if (InvFrames > 0 && (InvFrames / 5) % 2 == 0) return;
            base.Draw();
        }

        public void AddScore(int amount) => Score += amount;

        public void Hit()
        {
            if (InvFrames > 0) return;
            Lives = Math.Max(0, Lives - 1);
            InvFrames = Config.InvincibleFrames;
        }
    }
}
