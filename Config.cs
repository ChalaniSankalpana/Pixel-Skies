using System;

namespace PixelSkies
{
    public static class Config
    {
        public const int ScreenW = 960;
        public const int ScreenH = 600;

        public const float PlayerSpeed = 6f;

        public const float EnemyMinSpeed = 2.8f;
        public const float EnemyMaxSpeed = 5.5f;

        public const float CoinFallSpeed = 2.5f;

        public const int MaxEnemies = 6;
        public const int MaxCoins = 4;

        public const int InvincibleFrames = 60; // ~1s at 60fps
    }
}
