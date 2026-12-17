using System;
using UnityEngine;

// Modelos de los datos exportados desde la version web (web/export/*.json).
// Los nombres de los campos coinciden con las claves del JSON (JsonUtility los usa tal cual).
// No edites los .json de Resources/Data a mano: se regeneran con `npm run sync-unity` en la carpeta web.
namespace Cantina.Data
{
    [Serializable]
    public class IngredientDef
    {
        public string id;
        public string @short;   // letras para no depender del color (accesibilidad)
        public string name;
        public string color;    // "#rrggbb"
        public string dark;
        public string icon;     // emoji en la web; en Unity pasara a ser un Sprite
        public float x;         // posicion en la estanteria, en pixeles del canvas web
        public float y;
        public float pitch;     // tono del sonido al tomar la botella
        public int level;       // noche en que se desbloquea

        public Color Color => ColorUtil.Parse(color);
        public Color DarkColor => ColorUtil.Parse(dark);
        public Vector2 ShelfPosition => CanvasSpace.ToWorld(x, y);
    }

    [Serializable]
    public class RecipeDef
    {
        public string id;
        public int level;               // noche en que se desbloquea
        public string name;
        public string[] ingredients;    // ids de IngredientDef; el orden no importa
        public int price;
        public string icon;
        public string desc;
    }

    [Serializable]
    public class NightDef
    {
        public string name;
        public float time;          // segundos de la noche
        public float quota;         // oro necesario para superarla
        public float patience;      // segundos base de paciencia de un cliente
        public float spawn;         // segundos entre llegadas
        public int maxCustomers;
        public int maxGroup;
        public float stoolPenalty;  // reputacion que se pierde si se va un cliente de la barra
        public float brawlPenalty;  // reputacion que se pierde en una pelea de mesa
        public bool showHints;
        public string tip;

        public NightDef Clone() => (NightDef)MemberwiseClone();
    }

    [Serializable]
    public class UpgradeDef
    {
        public string id;
        public string icon;
        public string title;
        public string desc;
        public string tag;
        // El efecto (logica) no se exporta: ver docs/UNITY.md, seccion "Efectos de las mejoras".
    }

    [Serializable]
    public class CustomerTypeDef
    {
        public string id;
        public int level;           // noche en que aparece
        public string icon;
        public string label;
        public string[] names;
        public string blurb;
        public float patience;      // multiplicador de la paciencia de la noche
        public float tip;           // multiplicador de la propina
        public float voice;         // tono de su "voz"
        public string[] greet;
        public string[] thanks;
        public string[] angry;

        // Aspecto (en la web se dibuja con primitivas; en Unity lo sustituyen sprites/animaciones)
        public string skin;
        public string body;
        public string hair;
        public string hat;
        public string hatColor;
        public string beard;
        public bool glasses;
        public bool plaid;
        public bool longHair;
        public bool patch;
    }

    [Serializable]
    public class CustomerTypesFile
    {
        public string[] colors;     // colores de camisa al azar
        public CustomerTypeDef[] types;
    }

    // ---- Escenario (layout.json) ----
    [Serializable] public class CanvasDef { public float width; public float height; public string note; }
    [Serializable] public class PointDef { public float x; public float y; }
    [Serializable] public class CircleDef { public float x; public float y; public float radius; }
    [Serializable] public class RectDef { public float x; public float y; public float w; public float h; }
    [Serializable] public class StoolDef { public string id; public float x; public float y; }
    [Serializable] public class TableDef { public string id; public float x; public float y; public float radius; public int seats; }

    [Serializable]
    public class LayoutDef
    {
        public CanvasDef canvas;
        public float wallBottom;
        public StoolDef[] stools;
        public TableDef[] tables;
        public CircleDef trashCan;
        public RectDef fireplace;
        public PointDef cat;
        public CircleDef mixingGlass;
    }
}
