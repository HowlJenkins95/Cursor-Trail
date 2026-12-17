using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using Blish_HUD;
using Blish_HUD.Controls;
using Blish_HUD.Modules;
using Blish_HUD.Settings;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CursorTrail
{
    public enum Design { Cometa, Laser, PolvoDeHadas, Estrellas, Burbujas, Fuego, DobleHelice }
    public enum Tint { Automatico, Cian, Azul, Verde, Dorado, Naranja, Rojo, Rosa, Morado, Blanco, Arcoiris }
    public enum Alert { Remolino, Explosion, Flechas, Estrella, Orbita }
    public enum Shape { Ninguna, Brillo, Anillo, Estrella }

    [Export(typeof(Module))]
    public class CursorTrailModule : Module
    {
        internal SettingEntry<bool> Enabled, Locate, CombatOnly, MouseLook, HideOnMap;
        internal SettingEntry<Design> Design;
        internal SettingEntry<Tint> Tint;
        internal SettingEntry<Shape> Shape;
        internal SettingEntry<int> Thickness, Length, Opacity;

        internal SettingEntry<Alert> AlertStyle;
        internal SettingEntry<int> AlertSize, AlertTime;
        private SettingEntry<Language> _language;

        // Cada control del panel registra aquí cómo se (re)traduce
        private readonly List<Action> _translators = new List<Action>();
        private bool _syncing, _retranslatePending;
        private int _x, _y;

        private const int RowHeight = 34, ColumnWidth = 400, ControlOffset = 190, ControlWidth = 200;

        private TrailControl _trail;
        private CornerIcon _icon;
        private StandardWindow _window;
        private Texture2D _iconTexture;

        [ImportingConstructor]
        public CursorTrailModule([Import("ModuleParameters")] ModuleParameters parameters) : base(parameters) { }

        protected override void DefineSettings(SettingCollection settings)
        {
            // Subcolección oculta: se guarda, pero no aparece en el panel de Blish HUD
            var s = settings.AddSubCollection("menu");
            Enabled = s.DefineSetting("enabled", true);
            _language = s.DefineSetting("language", Language.Ingles);
            AlertStyle = s.DefineSetting("alertStyle", Alert.Estrella);
            AlertSize = s.DefineSetting("alertSize", 100);
            AlertTime = s.DefineSetting("alertTime", 10);
            Locate = s.DefineSetting("locate", true);
            Design = s.DefineSetting("design", CursorTrail.Design.PolvoDeHadas);
            Tint = s.DefineSetting("tint", CursorTrail.Tint.Automatico);
            Shape = s.DefineSetting("shape", CursorTrail.Shape.Ninguna);
            Thickness = s.DefineSetting("thickness", 34);
            Length = s.DefineSetting("length", 50);
            Opacity = s.DefineSetting("opacity", 100);
            CombatOnly = s.DefineSetting("combatOnly", false);
            MouseLook = s.DefineSetting("mouseLook", false);
            HideOnMap = s.DefineSetting("hideOnMap", false);
        }

        private static readonly Logger Log = Logger.GetLogger<CursorTrailModule>();
        private float _retryIn;
        private bool _updateErrorShown;

        // Cada paso va por separado: si uno falla, se avisa y los demás siguen
        protected override void OnModuleLoaded(EventArgs e)
        {
            bool ok = Try("estela", () =>
                _trail = new TrailControl(this) { Parent = GameService.Graphics.SpriteScreen });
            ok &= Try("menú", BuildMenu);
            ok &= Try("icono", () =>
            {
                _iconTexture = TrailControl.MakeIcon();
                _icon = new CornerIcon
                {
                    Icon = _iconTexture,
                    BasicTooltipText = "Cursor Trail",
                    Parent = GameService.Graphics.SpriteScreen
                };
                _icon.Click += (o, a) =>
                {
                    if (_window == null) return;
                    if (_window.Visible) _window.Hide(); else _window.Show();
                };
            });
            if (ok) ScreenNotification.ShowNotification("Cursor Trail 2.8.0 " + L("cargado"), ScreenNotification.NotificationType.Info);
            base.OnModuleLoaded(e);
        }

        private string L(string es) => Strings.Get(_language.Value, es);

        private bool Try(string step, Action action)
        {
            try { action(); return true; }
            catch (Exception ex)
            {
                Log.Warn(ex, "Cursor Trail: fallo en " + step);
                ScreenNotification.ShowNotification("Cursor Trail, " + L("fallo en") + " " + L(step) + ": " + ex.Message,
                    ScreenNotification.NotificationType.Error, null, 15);
                return false;
            }
        }

        // Ventana estándar de Blish HUD (mismo aspecto que el resto de ventanas del programa).
        // No es un ContextMenuStrip: ese control se cierra solo al hacer clic en una opción.
        private void BuildMenu()
        {
            _window = new StandardWindow(
                GameService.Content.DatAssetCache.GetTextureFromAssetId(155985),
                new Rectangle(40, 26, 913, 691),
                new Rectangle(70, 71, 839, 605))
            {
                Parent = GameService.Graphics.SpriteScreen,
                Title = "Cursor Trail",
                SavesPosition = true,
                Id = "CursorTrail_Settings_v1",
                Location = new Point(100, 80)
            };
            _window.Hide(); // empieza oculta; se abre desde el icono

            // Columna izquierda: aspecto de la estela
            _x = 20; _y = 20;
            Choice("Idioma", _language, new[] { "Español", "Inglés", "Alemán", "Francés" },
                (Language[])Enum.GetValues(typeof(Language)), () => _retranslatePending = true);
            Choice("Diseño", Design,
                new[] { "Cometa", "Láser", "Polvo de hadas", "Estrellas", "Burbujas", "Fuego", "Doble hélice" },
                (Design[])Enum.GetValues(typeof(Design)));
            Choice("Color", Tint,
                new[] { "Automático (según diseño)", "Cian", "Azul", "Verde", "Dorado", "Naranja", "Rojo", "Rosa", "Morado", "Blanco", "Arcoíris" },
                (Tint[])Enum.GetValues(typeof(Tint)));
            Choice("Grosor", Thickness, new[] { "Muy fino", "Fino", "Medio", "Grueso", "Muy grueso" }, new[] { 16, 24, 34, 48, 66 });
            Choice("Duración", Length, new[] { "Corta", "Media", "Larga", "Muy larga" }, new[] { 25, 50, 90, 140 });
            Choice("Opacidad", Opacity, new[] { "10 %", "20 %", "30 %", "40 %", "50 %", "60 %", "70 %", "80 %", "90 %", "100 %" },
                new[] { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 });
            Choice("Adorno en el cursor", Shape, new[] { "Ninguno", "Brillo", "Anillo", "Estrella" },
                (Shape[])Enum.GetValues(typeof(Shape)));

            // Columna derecha: comportamiento y aviso
            _x = 440; _y = 20;
            Toggle("Activado", Enabled);
            Toggle("Localizar al agitar el ratón", Locate);
            Heading("Aviso al localizar");
            Choice("Diseño", AlertStyle, new[] { "Remolino", "Explosión", "Flechas", "Estrella gigante", "Órbita" },
                (Alert[])Enum.GetValues(typeof(Alert)), () => _trail?.Preview(), 20);
            Choice("Tamaño", AlertSize, new[] { "Pequeño", "Mediano", "Grande", "Enorme" },
                new[] { 60, 100, 150, 220 }, () => _trail?.Preview(), 20);
            Choice("Duración", AlertTime, new[] { "1 s", "2 s", "3 s", "5 s" },
                new[] { 10, 20, 30, 50 }, () => _trail?.Preview(), 20);
            Button("Probar aviso", () => _trail?.Preview());
            Toggle("Solo en combate", CombatOnly);
            Toggle("Mostrar al girar la cámara", MouseLook);
            Toggle("Ocultar con el mapa abierto", HideOnMap);

            Retranslate();
        }

        private void Heading(string key)
        {
            var label = new Label
            {
                Parent = _window,
                AutoSizeWidth = true,
                AutoSizeHeight = true,
                TextColor = Color.Gold,
                Location = new Point(_x, _y + 4)
            };
            _translators.Add(() => label.Text = L(key));
            _y += RowHeight;
        }

        private void Button(string key, Action click)
        {
            var button = new StandardButton { Parent = _window, Width = 160, Location = new Point(_x, _y) };
            button.Click += (o, a) => click();
            _translators.Add(() => button.Text = L(key));
            _y += RowHeight + 4;
        }

        private void Toggle(string key, SettingEntry<bool> setting)
        {
            var box = new Checkbox { Parent = _window, Location = new Point(_x, _y), Checked = setting.Value };
            box.CheckedChanged += (o, a) => { if (!_syncing) setting.Value = box.Checked; };
            _translators.Add(() => box.Text = L(key));
            _y += RowHeight;
        }

        private void Choice<T>(string title, SettingEntry<T> setting, string[] names, T[] values, Action changed = null, int indent = 0)
        {
            var label = new Label
            {
                Parent = _window,
                AutoSizeWidth = true,
                AutoSizeHeight = true,
                Location = new Point(_x + indent, _y + 4)
            };
            var drop = new Dropdown { Parent = _window, Width = ControlWidth, Location = new Point(_x + ControlOffset, _y) };

            drop.ValueChanged += (o, a) =>
            {
                if (_syncing) return;
                int i = drop.Items.IndexOf(drop.SelectedItem);
                if (i < 0 || i >= values.Length) return;
                setting.Value = values[i];
                changed?.Invoke();
            };

            // Rellena la lista en el idioma actual y deja marcado el valor guardado
            _translators.Add(() =>
            {
                _syncing = true;
                try
                {
                    label.Text = L(title);
                    drop.Items.Clear();
                    foreach (var n in names) drop.Items.Add(L(n));
                    int sel = Array.FindIndex(values, v => Equals(v, setting.Value));
                    if (sel >= 0) drop.SelectedItem = drop.Items[sel];
                }
                finally { _syncing = false; }
            });
            _y += RowHeight;
        }

        private void Retranslate()
        {
            foreach (var t in _translators) t();
        }

        protected override void Update(GameTime gameTime)
        {
            if (_retranslatePending)
            {
                _retranslatePending = false;
                Try("traducción", Retranslate);
            }

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_retryIn > 0)
            {
                _retryIn -= dt;
                if (_retryIn > 0) return;
            }

            // Un fallo puntual no apaga la estela: se avisa una sola vez y se reintenta a los 3 s
            try { _trail?.Step(dt); }
            catch (Exception ex)
            {
                _retryIn = 3f;
                Log.Warn(ex, "Cursor Trail: fallo en actualización (se reintentará)");
                if (!_updateErrorShown)
                {
                    _updateErrorShown = true;
                    ScreenNotification.ShowNotification("Cursor Trail, " + L("fallo en") + " " + L("actualización") + ": " + ex.Message,
                        ScreenNotification.NotificationType.Error, null, 15);
                }
            }
        }

        protected override void Unload()
        {
            _icon?.Dispose();
            _window?.Dispose();
            _trail?.Dispose();
            _iconTexture?.Dispose();
        }
    }
}
