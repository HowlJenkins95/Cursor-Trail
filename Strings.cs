using System.Collections.Generic;

namespace CursorTrail
{
    public enum Language { Espanol, Ingles, Aleman, Frances }

    // La clave es el texto en español; el orden es inglés, alemán, francés
    internal static class Strings
    {
        private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>();

        private static void A(string es, string en, string de, string fr) => Table[es] = new[] { en, de, fr };

        static Strings()
        {
            A("Activado", "Enabled", "Aktiviert", "Activé");
            A("Idioma", "Language", "Sprache", "Langue");
            A("Español", "Spanish", "Spanisch", "Espagnol");
            A("Inglés", "English", "Englisch", "Anglais");
            A("Alemán", "German", "Deutsch", "Allemand");
            A("Francés", "French", "Französisch", "Français");
            A("Diseño", "Design", "Design", "Style");
            A("Cometa", "Comet", "Komet", "Comète");
            A("Láser", "Laser", "Laser", "Laser");
            A("Polvo de hadas", "Fairy dust", "Feenstaub", "Poussière de fée");
            A("Estrellas", "Stars", "Sterne", "Étoiles");
            A("Burbujas", "Bubbles", "Blasen", "Bulles");
            A("Fuego", "Fire", "Feuer", "Feu");
            A("Doble hélice", "Double helix", "Doppelhelix", "Double hélice");
            A("Color", "Colour", "Farbe", "Couleur");
            A("Automático (según diseño)", "Automatic (by design)", "Automatisch (je nach Design)", "Automatique (selon le style)");
            A("Cian", "Cyan", "Cyan", "Cyan");
            A("Azul", "Blue", "Blau", "Bleu");
            A("Verde", "Green", "Grün", "Vert");
            A("Dorado", "Gold", "Gold", "Doré");
            A("Naranja", "Orange", "Orange", "Orange");
            A("Rojo", "Red", "Rot", "Rouge");
            A("Rosa", "Pink", "Pink", "Rose");
            A("Morado", "Purple", "Violett", "Violet");
            A("Blanco", "White", "Weiß", "Blanc");
            A("Arcoíris", "Rainbow", "Regenbogen", "Arc-en-ciel");
            A("Grosor", "Thickness", "Dicke", "Épaisseur");
            A("Muy fino", "Very thin", "Sehr dünn", "Très fin");
            A("Fino", "Thin", "Dünn", "Fin");
            A("Medio", "Medium", "Mittel", "Moyen");
            A("Grueso", "Thick", "Dick", "Épais");
            A("Muy grueso", "Very thick", "Sehr dick", "Très épais");
            A("Duración", "Length", "Dauer", "Durée");
            A("Corta", "Short", "Kurz", "Courte");
            A("Media", "Medium", "Mittel", "Moyenne");
            A("Larga", "Long", "Lang", "Longue");
            A("Muy larga", "Very long", "Sehr lang", "Très longue");
            A("Opacidad", "Opacity", "Deckkraft", "Opacité");
            A("Adorno en el cursor", "Cursor ornament", "Cursor-Verzierung", "Ornement du curseur");
            A("Ninguno", "None", "Keine", "Aucun");
            A("Brillo", "Glow", "Leuchten", "Halo");
            A("Anillo", "Ring", "Ring", "Anneau");
            A("Estrella", "Star", "Stern", "Étoile");
            A("Localizar al agitar el ratón", "Find cursor by shaking the mouse", "Cursor durch Schütteln finden", "Localiser en secouant la souris");
            A("Solo en combate", "Only in combat", "Nur im Kampf", "Seulement en combat");
            A("Mostrar al girar la cámara", "Show while turning the camera", "Beim Kameradrehen anzeigen", "Afficher en tournant la caméra");
            A("Ocultar con el mapa abierto", "Hide while the map is open", "Bei offener Karte ausblenden", "Masquer quand la carte est ouverte");
            A("Aviso al localizar", "Cursor finder alert", "Cursor-Suchhinweis", "Alerte de localisation");
            A("Remolino", "Vortex", "Wirbel", "Tourbillon");
            A("Explosión", "Burst", "Explosion", "Explosion");
            A("Flechas", "Arrows", "Pfeile", "Flèches");
            A("Estrella gigante", "Giant star", "Riesenstern", "Étoile géante");
            A("Órbita", "Orbit", "Umlaufbahn", "Orbite");
            A("Tamaño", "Size", "Größe", "Taille");
            A("Pequeño", "Small", "Klein", "Petit");
            A("Mediano", "Medium", "Mittel", "Moyen");
            A("Grande", "Large", "Groß", "Grand");
            A("Enorme", "Huge", "Riesig", "Énorme");
            A("Probar aviso", "Test alert", "Hinweis testen", "Tester l'alerte");
            A("cargado", "loaded", "geladen", "chargé");
            A("fallo en", "error in", "Fehler bei", "erreur dans");
            A("estela", "trail", "Spur", "traînée");
            A("menú", "menu", "Menü", "menu");
            A("icono", "icon", "Symbol", "icône");
            A("Cerrar", "Close", "Schließen", "Fermer");
            A("traducción", "translation", "Übersetzung", "traduction");
            A("actualización", "update", "Aktualisierung", "mise à jour");
        }

        public static string Get(Language language, string es) =>
            language != Language.Espanol && Table.TryGetValue(es, out var t) ? t[(int)language - 1] : es;
    }
}
