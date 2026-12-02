using UnityEngine;
using UnityEditor;
using System.IO;

public class GeneradorFondosEditor : EditorWindow
{
    [MenuItem("NeoTenochtitlan/Generar Fondo Exclusivo Nivel 2 (Zona de Fuego)")]
    public static void GenerarFondoNivel2()
    {
        if (!Directory.Exists("Assets/Sprites"))
            Directory.CreateDirectory("Assets/Sprites");

        int w = 512, h = 256;
        Texture2D tex = new Texture2D(w, h);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < h; y++)
        {
            float t = (float)y / h;
            // Gradiente volcánico: rojo carmesí abajo hacia cielo nocturno rojizo arriba
            Color cielo = Color.Lerp(new Color(0.48f, 0.11f, 0.03f), new Color(0.08f, 0.01f, 0.02f), t);

            for (int x = 0; x < w; x++)
            {
                Color pixel = cielo;

                // Estrellas/cenizas brillantes en la parte alta del cielo
                if (y > 140 && (x * 17 + y * 31) % 397 == 0)
                    pixel = new Color(1f, 0.75f, 0.25f);

                // Volcán cibernético al centro-fondo
                int distVolcan = Mathf.Abs(x - 256);
                int alturaVolcan = 160 - (int)(distVolcan * 0.75f);
                if (y < alturaVolcan && distVolcan > 18)
                {
                    pixel = new Color(0.14f, 0.04f, 0.05f);
                    // Vetas de magma bajando por el volcán
                    if ((x + y / 2) % 29 == 0 && y < alturaVolcan - 10)
                        pixel = new Color(1f, 0.35f, 0.05f);
                }

                // Pirámide escalonada de basalto a la izquierda
                int distPir = Mathf.Abs(x - 95);
                int alturaPir = 128 - (distPir / 10) * 12;
                if (distPir < 85 && y < alturaPir)
                {
                    pixel = new Color(0.11f, 0.03f, 0.04f);
                    if (y % 12 == 0) pixel = new Color(1f, 0.48f, 0.1f); // Líneas neón fuego
                }

                // Templo con cascada de magma a la derecha
                int distTemplo = Mathf.Abs(x - 420);
                if (distTemplo < 60 && y < 138)
                {
                    pixel = new Color(0.12f, 0.03f, 0.04f);
                    // Cascada central de lava
                    if (distTemplo < 12 && y < 118)
                        pixel = (x + y) % 5 == 0 ? new Color(1f, 0.85f, 0.2f) : new Color(1f, 0.28f, 0.05f);
                }

                // Río de magma brillante en el horizonte inferior
                if (y < 22)
                    pixel = (x * 3 + y) % 7 == 0 ? new Color(1f, 0.82f, 0.15f) : new Color(0.95f, 0.22f, 0.04f);

                tex.SetPixel(x, y, pixel);
            }
        }

        tex.Apply();
        string ruta = "Assets/Sprites/FondoZonaFuego.png";
        File.WriteAllBytes(ruta, tex.EncodeToPNG());
        AssetDatabase.Refresh();

        TextureImporter imp = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 32;
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();
        }
        Debug.Log("¡FondoZonaFuego.png generado con éxito en Assets/Sprites/!");
    }
}