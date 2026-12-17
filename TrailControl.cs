using System;
using System.Collections.Generic;
using Blish_HUD;
using Blish_HUD.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CursorTrail
{
    internal class TrailControl : Control
    {
        private struct Particle
        {
            public Vector2 Pos, Vel;
            public float Age, Life, Size, Hue, Gravity, Alpha;
            public Texture2D Tex;
        }

        private const int TexSize = 64;
        private const int MaxParticles = 2500;

        private readonly CursorTrailModule _m;
        private readonly List<Particle> _particles = new List<Particle>();
        private readonly Random _rng = new Random();
        private readonly Texture2D _glow, _ring, _star;

        private Vector2 _cursor, _last;
        private bool _hasLast;
        private float _time, _carry, _locate, _extreme, _swingStart;
        private int _swingDir = 1;
        private bool _trailOn;
        private readonly Queue<float> _swings = new Queue<float>();

        public TrailControl(CursorTrailModule module)
        {
            _m = module;
            ZIndex = int.MaxValue - 10;
            _glow = MakeTexture((x, y) => Sq((1f - (float)Math.Sqrt(x * x + y * y)) * 1.6f));
            _ring = MakeTexture((x, y) => Sq(1f - Math.Abs((float)Math.Sqrt(x * x + y * y) - 0.75f) * 6f));
            _star = MakeTexture((x, y) => Sq(1f - (float)(Math.Sqrt(Math.Abs(x)) + Math.Sqrt(Math.Abs(y)))));
        }

        // Los clics atraviesan el control y llegan al juego
        protected override CaptureType CapturesInput() => CaptureType.None;

        private static float Sq(float v) => v <= 0 ? 0 : v * v;

        private static Texture2D MakeTexture(Func<float, float, float> alpha)
        {
            var data = new Color[TexSize * TexSize];
            for (int j = 0; j < TexSize; j++)
                for (int i = 0; i < TexSize; i++)
                {
                    float x = (i + 0.5f) / TexSize * 2 - 1;
                    float y = (j + 0.5f) / TexSize * 2 - 1;
                    float a = MathHelper.Clamp(alpha(x, y), 0, 1);
                    data[j * TexSize + i] = new Color(a, a, a, a); // alfa premultiplicado
                }

            var ctx = GameService.Graphics.LendGraphicsDeviceContext();
            try
            {
                var tex = new Texture2D(ctx.GraphicsDevice, TexSize, TexSize);
                tex.SetData(data);
                return tex;
            }
            finally { ctx.Dispose(); }
        }

        public static Texture2D MakeIcon() => MakeTexture((x, y) =>
        {
            float best = Sq(1f - (float)Math.Sqrt((x - .45f) * (x - .45f) + (y + .45f) * (y + .45f)) * 2.2f) * 2f;
            for (int i = 1; i <= 24; i++)
            {
                float t = i / 24f;
                float px = .45f - 1.2f * t, py = -.45f + 1.2f * t * t;
                float d = (float)Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py));
                best = Math.Max(best, MathHelper.Clamp((.22f * (1 - t) + .04f - d) * 12f, 0, 1));
            }
            return best;
        });

        public void Step(float dt)
        {
            Size = GameService.Graphics.SpriteScreen.Size;
            _time += dt;

            var mouse = GameService.Input.Mouse;
            bool looking = mouse.State.RightButton == ButtonState.Pressed;
            var position = mouse.Position.ToVector2();
            bool playing = _m.Enabled.Value
                     && GameService.GameIntegration.Gw2Instance.IsInGame
                     && GameService.GameIntegration.Gw2Instance.Gw2HasFocus;

            _locate = Math.Max(0, _locate - dt);
            if (playing && _m.Locate.Value && !looking) DetectShake(position.X);
            else { _swings.Clear(); _extreme = _swingStart = position.X; }

            bool show = playing
                     && GameService.GameIntegration.Gw2Instance.IsInGame
                     && GameService.GameIntegration.Gw2Instance.Gw2HasFocus
                     && (!_m.CombatOnly.Value || GameService.Gw2Mumble.PlayerCharacter.IsInCombat)
                     && (!_m.HideOnMap.Value || !GameService.Gw2Mumble.UI.IsMapOpen)
                     && (_m.MouseLook.Value || !looking);

            _trailOn = show;
            Visible = show || (playing && _locate > 0);
            if (!Visible)
            {
                _particles.Clear();
                _hasLast = false;
                return;
            }

            _cursor = position;
            if (!show) _particles.Clear();

            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                var p = _particles[i];
                p.Age += dt;
                p.Vel.Y += p.Gravity * dt;
                p.Pos += p.Vel * dt;
                if (p.Age >= p.Life) _particles.RemoveAt(i);
                else _particles[i] = p;
            }

            float moved = _hasLast ? Vector2.Distance(_last, _cursor) : 0;
            if (show && moved > 0.5f && moved < 800) Emit(moved);

            if (_particles.Count > MaxParticles)
                _particles.RemoveRange(0, _particles.Count - MaxParticles);

            _last = _cursor;
            _hasLast = true;
        }

        // Agitar = muchos cambios de sentido amplios en menos de dos segundos
        private void DetectShake(float x)
        {
            if ((x - _extreme) * _swingDir > 0) _extreme = x;
            else if ((_extreme - x) * _swingDir > 40)
            {
                if (Math.Abs(_extreme - _swingStart) > 150)
                {
                    _swings.Enqueue(_time);
                    while (_swings.Count > 0 && _time - _swings.Peek() > 2.5f) _swings.Dequeue();
                    // 10 cambios de sentido para activarlo; con 3 se mantiene si ya está visible
                    if (_swings.Count >= (_locate > 0 ? 3 : 10)) _locate = _m.AlertTime.Value / 10f;
                }
                _swingStart = _extreme;
                _swingDir = -_swingDir;
                _extreme = x;
            }
        }

        public void Preview() => _locate = _m.AlertTime.Value / 10f;

        // Punto del aviso, relativo al cursor y escalado con el tamaño elegido
        private void Mark(SpriteBatch sb, Texture2D tex, double angle, float radius, float size, Color color, float rotation = 0)
        {
            float k = _m.AlertSize.Value / 100f;
            var offset = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius * k;
            Draw(sb, tex, _cursor + offset, size * k, color, rotation);
        }

        // Chispa con núcleo blanco y halo oscuro para que contraste
        private void Spark(SpriteBatch sb, double angle, float radius, float size, Color color, float alpha)
        {
            Mark(sb, _glow, angle, radius, size * 2.6f, Tone(Color.Black, 0.45f * alpha));
            Mark(sb, _star, angle, radius, size * 3.4f, Tone(color, alpha), _time * 3);
            Mark(sb, _glow, angle, radius, size, Tone(Color.White, alpha));
        }

        private void DrawLocator(SpriteBatch sb)
        {
            float fade = Math.Min(1f, _locate * 3f);
            var main = Pick(_time * 0.5f, 1);
            double turn = Math.PI * 2;
            Mark(sb, _glow, 0, 0, 210, Tone(Color.Black, 0.35f * fade));

            switch (_m.AlertStyle.Value)
            {
                case Alert.Remolino:
                case Alert.Explosion:
                    bool burst = _m.AlertStyle.Value == Alert.Explosion;
                    for (int i = 0; i < 48; i++)
                    {
                        float seed = i * 0.618034f % 1f;
                        float phase = (_time * 0.85f + (burst ? (i % 3) / 3f : i / 48f)) % 1f;
                        var color = Pick(_time * 0.5f + seed, 1);
                        for (int k = 6; k >= 0; k--)
                        {
                            float t = phase - k * 0.022f;
                            if (t < 0) continue;
                            float radius = burst
                                ? (float)Math.Sqrt(t) * (120 + 130 * seed)
                                : MathHelper.Lerp(150 + 110 * seed, 6, (float)Math.Pow(t, 0.8));
                            double angle = seed * turn + (burst ? 0 : t * 4.5 + _time * 1.2);
                            float alpha = fade * (1f - k / 7f) * Math.Min(1f, (burst ? 1f - t : t) * 4f);
                            float size = (9 + 11 * seed) * (1f - k * 0.09f);
                            if (k == 0) Spark(sb, angle, radius, size, color, alpha);
                            else Mark(sb, _glow, angle, radius, size * 1.3f, Tone(color, alpha));
                        }
                    }
                    break;

                case Alert.Flechas:
                    float near = 55 + 45 * Math.Abs((float)Math.Sin(_time * 6));
                    for (int side = 0; side < 4; side++)
                    {
                        double angle = side * turn / 4 + turn / 8;
                        // Asta y dos alas de la punta
                        for (int i = 0; i < 9; i++)
                            Spark(sb, angle, near + i * 12, 10, main, fade);
                        for (int i = 1; i < 5; i++)
                        {
                            float along = near + i * 10, across = i * 10;
                            float radius = (float)Math.Sqrt(along * along + across * across);
                            double spread = Math.Atan2(across, along);
                            Spark(sb, angle + spread, radius, 10, main, fade);
                            Spark(sb, angle - spread, radius, 10, main, fade);
                        }
                    }
                    break;

                case Alert.Estrella:
                    float beat = 1f + 0.25f * (float)Math.Sin(_time * 9);
                    Mark(sb, _glow, 0, 0, 260 * beat, Tone(main, 0.6f * fade));
                    Mark(sb, _star, 0, 0, 520 * beat, Tone(main, fade), _time);
                    Mark(sb, _star, 0, 0, 340 * beat, Tone(Color.White, fade), -_time * 1.5f);
                    break;

                case Alert.Orbita:
                    for (int ring = 0; ring < 2; ring++)
                        for (int i = 0; i < 10; i++)
                        {
                            float direction = ring == 0 ? 1 : -1;
                            var color = Pick(_time * 0.5f + i / 10f, 1);
                            for (int k = 5; k >= 0; k--)
                            {
                                double angle = i * turn / 10 + direction * (_time * 3 - k * 0.07);
                                float radius = 60 + ring * 55;
                                float alpha = fade * (1f - k / 6f);
                                if (k == 0) Spark(sb, angle, radius, 13, color, alpha);
                                else Mark(sb, _glow, angle, radius, 17 - k * 2, Tone(color, alpha));
                            }
                        }
                    break;
            }

            Mark(sb, _glow, 0, 0, 55, Tone(main, 0.8f * fade));
            Mark(sb, _star, 0, 0, 110, Tone(Color.White, fade), _time * 2);
        }

        private float Rnd(float min, float max) => min + (float)_rng.NextDouble() * (max - min);

        private void Add(Texture2D tex, Vector2 pos, float size, float life, float alpha,
                         float vx = 0, float vy = 0, float gravity = 0, float hueShift = 0)
        {
            _particles.Add(new Particle
            {
                Tex = tex, Pos = pos, Size = size, Life = life, Alpha = alpha,
                Vel = new Vector2(vx, vy), Gravity = gravity, Hue = _time * 0.5f + hueShift
            });
        }

        // Reparte las partículas a distancias iguales a lo largo del recorrido
        private void Emit(float moved)
        {
            var design = _m.Design.Value;
            float size = _m.Thickness.Value;
            float life = _m.Length.Value / 100f;
            float spacing =
                design == Design.Estrellas ? size * 0.55f :
                design == Design.Burbujas ? size * 0.6f :
                design == Design.PolvoDeHadas ? 5f :
                design == Design.Fuego ? 4f : 2.5f;

            var dir = (_cursor - _last) / moved;
            var normal = new Vector2(-dir.Y, dir.X);

            float d = spacing - _carry;
            for (; d <= moved; d += spacing)
            {
                var pos = _last + dir * d;
                switch (design)
                {
                    case Design.Cometa:
                        Add(_glow, pos, size, life, 0.6f);
                        Add(_glow, pos, size * 0.45f, life * 0.6f, 0.9f);
                        break;
                    case Design.Laser:
                        Add(_glow, pos, size * 0.75f, life * 0.7f, 0.5f);
                        Add(_glow, pos, size * 0.25f, life * 0.7f, 1f);
                        break;
                    case Design.PolvoDeHadas:
                        Add(_star, pos + new Vector2(Rnd(-6, 6), Rnd(-6, 6)), size * Rnd(0.5f, 1.3f),
                            life * Rnd(0.8f, 2f), 1f, Rnd(-30, 30), Rnd(-30, 20), 90, Rnd(0, 0.2f));
                        Add(_glow, pos, size * 0.5f, life * 0.5f, 0.35f);
                        break;
                    case Design.Estrellas:
                        Add(_star, pos, size * 2f, life * 1.3f, 1f, Rnd(-12, 12), Rnd(-12, 12), 0, Rnd(0, 0.3f));
                        break;
                    case Design.Burbujas:
                        Add(_ring, pos + normal * Rnd(-10, 10), size * Rnd(0.4f, 1f),
                            life * Rnd(1f, 2f), 0.9f, Rnd(-15, 15), Rnd(-30, -5), -25);
                        break;
                    case Design.Fuego:
                        Add(_glow, pos + new Vector2(Rnd(-4, 4), Rnd(-4, 4)), size * Rnd(0.7f, 1.3f),
                            life * Rnd(0.6f, 1.3f), 0.55f, Rnd(-15, 15), Rnd(-50, -10), -120);
                        break;
                    case Design.DobleHelice:
                        float wave = (float)Math.Sin(_time * 14 - (moved - d) * 0.03f) * size * 0.45f;
                        Add(_glow, pos + normal * wave, size * 0.45f, life, 0.9f);
                        Add(_glow, pos - normal * wave, size * 0.45f, life, 0.9f, hueShift: 0.5f);
                        break;
                }
            }
            _carry = moved - (d - spacing);
        }

        protected override void Paint(SpriteBatch spriteBatch, Rectangle bounds)
        {
            if (!_hasLast) return;

            float opacity = _m.Opacity.Value / 100f;

            foreach (var p in _particles)
            {
                float left = 1 - p.Age / p.Life;
                if (left <= 0) continue;
                Draw(spriteBatch, p.Tex, p.Pos, p.Size * (0.2f + 0.8f * left),
                     Tone(Pick(p.Hue, left), Math.Min(1f, left * 1.5f) * p.Alpha * opacity), 0);
            }

            var shape = _trailOn ? _m.Shape.Value : Shape.Ninguna;
            if (_locate > 0) DrawLocator(spriteBatch);

            if (shape != Shape.Ninguna)
            {
                var tex = shape == Shape.Anillo ? _ring : shape == Shape.Estrella ? _star : _glow;
                Draw(spriteBatch, tex, _cursor, shape == Shape.Estrella ? 90 : 56,
                     Tone(Pick(_time * 0.5f, 1), opacity), shape == Shape.Estrella ? _time : 0);
            }
        }

        private Color Pick(float hue, float left)
        {
            var tint = _m.Tint.Value;
            if (tint == Tint.Automatico)
            {
                switch (_m.Design.Value)
                {
                    case Design.Laser: tint = Tint.Rojo; break;
                    case Design.PolvoDeHadas: tint = Tint.Dorado; break;
                    case Design.Estrellas: tint = Tint.Arcoiris; break;
                    case Design.Fuego: return Color.Lerp(new Color(220, 30, 0), new Color(255, 190, 40), left * left);
                    case Design.DobleHelice:
                        return hue - _time * 0.5f > 0.25f ? new Color(255, 60, 200) : new Color(0, 220, 255);
                    default: tint = Tint.Cian; break;
                }
            }

            switch (tint)
            {
                case Tint.Cian: return new Color(0, 220, 255);
                case Tint.Azul: return new Color(50, 100, 255);
                case Tint.Verde: return new Color(60, 255, 90);
                case Tint.Dorado: return new Color(255, 200, 50);
                case Tint.Naranja: return new Color(255, 120, 20);
                case Tint.Rojo: return new Color(255, 40, 40);
                case Tint.Rosa: return new Color(255, 80, 190);
                case Tint.Morado: return new Color(160, 70, 255);
                case Tint.Arcoiris:
                    float h = (hue - (float)Math.Floor(hue)) * 6;
                    return new Color(
                        MathHelper.Clamp(Math.Abs(h - 3) - 1, 0, 1),
                        MathHelper.Clamp(2 - Math.Abs(h - 2), 0, 1),
                        MathHelper.Clamp(2 - Math.Abs(h - 4), 0, 1));
                default: return Color.White;
            }
        }

        // Color premultiplicado CON alfa: la ventana de Blish HUD es transparente,
        // y lo que se pinta con alfa 0 apenas se ve sobre el juego
        private static Color Tone(Color c, float a) => c * MathHelper.Clamp(a, 0f, 1f);

        private void Draw(SpriteBatch sb, Texture2D tex, Vector2 pos, float size, Color color, float rotation)
        {
            var dest = new Rectangle((int)Math.Round(pos.X), (int)Math.Round(pos.Y), (int)size, (int)size);
            sb.DrawOnCtrl(this, tex, dest, null, color, rotation, new Vector2(TexSize / 2f));
        }

        protected override void DisposeControl()
        {
            _glow.Dispose();
            _ring.Dispose();
            _star.Dispose();
            base.DisposeControl();
        }
    }
}
