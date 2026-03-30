using System;
using System.Collections.Generic;
using SplashKitSDK;

namespace PixelSkies
{
    public class Game
    {
        private readonly Window _win = new Window("Pixel Skies", Config.ScreenW, Config.ScreenH);

        // Visuals
        private Bitmap _bg, _playerBmp, _enemyBmp, _coinBmp;

        // Entities
        private Player _player;
        private readonly List<Enemy> _enemies = new();
        private readonly List<Coin> _coins = new();

        // Audio via constructors (SFX + BGM as SoundEffect)
        private SoundEffect _sfxCoin, _sfxHit, _bgmSfx;
        private bool _coinSfxOk, _hitSfxOk, _bgmOk, _bgmLoop = true;

        // Font for HUD
        private Font _uiFont;

        private bool _gameOver;

        public void Run()
        {
            // Ensure audio system is ready
            try { SplashKit.OpenAudio(); } catch { }

            LoadContent();

            while (!_win.CloseRequested)
            {
                SplashKit.ProcessEvents();

                if (!_gameOver)
                {
                    Update();
                    Draw();
                }
                else
                {
                    DrawGameOver();
                    if (SplashKit.KeyTyped(KeyCode.SpaceKey)) Reset();
                }

                _win.Refresh(60);
            }

            // Stop/close audio
            if (_bgmOk && SplashKit.SoundEffectPlaying(_bgmSfx)) SplashKit.StopSoundEffect(_bgmSfx);
            try { SplashKit.CloseAudio(); } catch { }
        }

        private void LoadContent()
        {
            Console.WriteLine("[CWD] " + AppContext.BaseDirectory);

            // --- Bitmaps via constructors ---
            _bg        = new Bitmap("Bg",     "Bg.png");
            _playerBmp = new Bitmap("Player", "Player.png");
            _enemyBmp  = new Bitmap("Enemy",  "Enemy.png");
            _coinBmp   = new Bitmap("Coin",   "Coin.png");

            // --- Sounds via constructors ---
            try { _sfxCoin = new SoundEffect("coin", "coin.wav"); _coinSfxOk = true; }
            catch (Exception ex) { Console.Error.WriteLine("[ASSET] coin.wav missing: " + ex.Message); _coinSfxOk = false; }

            try { _sfxHit  = new SoundEffect("hit",  "hit.wav");  _hitSfxOk  = true; }
            catch (Exception ex) { Console.Error.WriteLine("[ASSET] hit.wav missing: " + ex.Message);  _hitSfxOk  = false; }

            // --- BGM via SoundEffect (constructor style) ---
            try
            {
                _bgmSfx = new SoundEffect("bgm", "bgm.wav"); // change to "bgm.mp3"
                _bgmOk = true;
                _bgmSfx.Play(); // start once; loop will be handled in Update()
                Console.WriteLine("[OK] BGM started");
            }
            catch (Exception ex)
            {
                _bgmOk = false;
                Console.Error.WriteLine("[ASSET] bgm.wav not found/unsupported: " + ex.Message);
            }

            // --- UI Font (optional; falls back to default if missing) ---
            try
            {
                _uiFont = SplashKit.LoadFont("ui", "Ui.ttf"); // include Ui.ttf next to executable
                Console.WriteLine("[OK] UI font loaded");
            }
            catch (Exception ex)
            {
                _uiFont = null;
                Console.Error.WriteLine("[ASSET] Ui.ttf not found (using default font): " + ex.Message);
            }

            // --- Player ---
            _player = new Player(_playerBmp, _win);

            // --- Enemies ---
            for (int i = 0; i < Config.MaxEnemies; i++)
            {
                double speed = SplashKit.Rnd((int)Config.EnemyMinSpeed, (int)Config.EnemyMaxSpeed);
                var e = new Enemy(
                    _enemyBmp, _win,
                    SplashKit.Rnd(0, _win.Width - _enemyBmp.Width),
                    SplashKit.Rnd(-300, -50),
                    speed);
                _enemies.Add(e);
            }

            // --- Coins ---
            for (int i = 0; i < Config.MaxCoins; i++)
            {
                var c = new Coin(
                    _coinBmp, _win,
                    SplashKit.Rnd(0, _win.Width - _coinBmp.Width),
                    SplashKit.Rnd(-200, -50));
                _coins.Add(c);
            }
        }

        private void Reset()
        {
            _player = new Player(_playerBmp, _win);
            foreach (var e in _enemies) e.RespawnTop();
            foreach (var c in _coins)  c.RespawnTop();
            _gameOver = false;

            // restart bgm after reset if looping is enabled
            if (_bgmOk && _bgmLoop && !SplashKit.SoundEffectPlaying(_bgmSfx)) _bgmSfx.Play();
        }

        private void Update()
        {
            if (SplashKit.KeyTyped(KeyCode.EscapeKey)) _win.Close();

            // Toggle/loop BGM with M
            if (_bgmOk)
            {
                if (SplashKit.KeyTyped(KeyCode.MKey))
                {
                    _bgmLoop = !_bgmLoop;
                    if (_bgmLoop)
                    {
                        if (!SplashKit.SoundEffectPlaying(_bgmSfx)) _bgmSfx.Play();
                    }
                    else
                    {
                        if (SplashKit.SoundEffectPlaying(_bgmSfx)) SplashKit.StopSoundEffect(_bgmSfx);
                    }
                }

                // Auto-loop only when loop flag is on
                if (_bgmLoop && !SplashKit.SoundEffectPlaying(_bgmSfx))
                    _bgmSfx.Play();
            }

            _player.Update();

            foreach (var e in _enemies) e.Update();
            foreach (var c in _coins)  c.Update();

            // Coins
            foreach (var c in _coins)
            {
                if (_player.Collides(c))
                {
                    _player.AddScore(10);
                    if (_coinSfxOk) _sfxCoin.Play();
                    c.RespawnTop();
                }
            }

            // Enemies
            foreach (var e in _enemies)
            {
                if (_player.Collides(e) && _player.InvFrames == 0)
                {
                    _player.Hit();
                    if (_hitSfxOk) _sfxHit.Play();
                    e.RespawnTop();
                    if (_player.Lives <= 0) _gameOver = true;
                }
            }
        }

        private void Draw()
        {
            // Tiled background
            for (int y = 0; y < _win.Height; y += _bg.Height)
                for (int x = 0; x < _win.Width; x += _bg.Width)
                    SplashKit.DrawBitmap(_bg, x, y);

            foreach (var c in _coins)   c.Draw();
            foreach (var e in _enemies) e.Draw();
            _player.Draw();

            // ---------- HUD: TOP BAR ----------
            int topBarH = 56;
            SplashKit.FillRectangle(Color.RGBAColor(0, 0, 0, 160), 0, 0, _win.Width, topBarH);

            string musicState = _bgmOk ? (_bgmLoop ? "On" : "Off") : "N/A";
            DrawTextShadowed($"[M] music: {musicState}  |  Score: {_player.Score}", Color.White, 16, 12, 24);
            DrawTextShadowed($"Lives: {_player.Lives}", Color.Yellow, 16, 12 + 26, 22);

            // ---------- HUD: BOTTOM BAR ----------
            int botBarH = 40;
            SplashKit.FillRectangle(Color.RGBAColor(0, 0, 0, 160), 0, _win.Height - botBarH, _win.Width, botBarH);

            DrawTextShadowed(
                "Arrows: move    ESC: quit    SPACE on Game Over: restart",
                Color.RGBAColor(230, 230, 230, 255),
                16,
                _win.Height - botBarH + 10,
                20
            );
        }

      private void DrawGameOver()
{
    // Draw the scene first so it's visible behind the overlay
    Draw();

    // Dim the screen
    SplashKit.FillRectangle(Color.RGBAColor(0, 0, 0, 180), 0, 0, _win.Width, _win.Height);

    // Centered panel (box)
    double panelW = 520, panelH = 240;
    double px = (_win.Width  - panelW) / 2.0;
    double py = (_win.Height - panelH) / 2.0;

    // Soft shadow
    SplashKit.FillRectangle(Color.RGBAColor(0, 0, 0, 120), px + 6, py + 6, panelW, panelH);

    // Panel background + border
    SplashKit.FillRectangle(Color.RGBAColor(20, 24, 40, 230), px, py, panelW, panelH);
    SplashKit.DrawRectangle(Color.RGBAColor(230, 230, 240, 220), px, py, panelW, panelH);

    // Title + details (left-aligned inside the panel)
    DrawTextShadowed("GAME OVER", Color.Yellow, px + 24, py + 20, 36);
    DrawTextShadowed($"Final Score: {_player.Score}", Color.White, px + 24, py + 80, 26);
    DrawTextShadowed("Press SPACE to restart", Color.White, px + 24, py + 120, 22);
    DrawTextShadowed("Press ESC to quit", Color.RGBAColor(220, 220, 220, 255), px + 24, py + 154, 20);
}


        // ---------- helper: shadowed text for readability ----------
        private void DrawTextShadowed(string text, Color color, double x, double y, int size = 22)
        {
            var shadow = Color.RGBAColor(0, 0, 0, 220);

            if (_uiFont != null)
            {
                SplashKit.DrawText(text, shadow, _uiFont, size, x + 2, y + 2);
                SplashKit.DrawText(text, color,  _uiFont, size, x, y);
            }
            else
            {
                SplashKit.DrawText(text, shadow, x + 2, y + 2);
                SplashKit.DrawText(text, color,  x,     y);
            }
        }
    }
}
