using UnityEngine;

public class Entfernen_Step_1_Script : MonoBehaviour
{
    GameObject[] formen;
    GameObject[] richtige;
    GameObject[] auswählbar;

    private int size;
    private Color shapeColor;

    public byte difficulty;

    void Start()
    {
        difficulty = 2;
        size = Random.Range(96, 129);
        shapeColor = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
        SpriteRenderer sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(size, shapeColor);

    }

    Sprite CreateCircleSprite(int resolution, Color color)
    {
        Texture2D tex = new Texture2D(resolution, resolution);
        tex.filterMode = FilterMode.Bilinear;

        float radius = resolution / 2f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Prüfen, ob der Pixel innerhalb des Radius liegt
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= radius ? color : Color.clear);
            }
        }

        tex.Apply();
        // Texture2D in ein Sprite umwandeln (Pivot in der Mitte)
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f));
    }

    Sprite CreateSquareSprite(int resolution, Color color)
    {
        Texture2D tex = new Texture2D(resolution, resolution);
        tex.filterMode = FilterMode.Bilinear;

        float radius = resolution / 2f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Prüfen, ob der Pixel innerhalb des Radius liegt
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= radius ? color : Color.clear);
            }
        }

        tex.Apply();
        // Texture2D in ein Sprite umwandeln (Pivot in der Mitte)
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f));
    }
    Sprite CreateTriangleSprite(int resolution, Color color)
    {
        Texture2D tex = new Texture2D(resolution, resolution);
        tex.filterMode = FilterMode.Bilinear;

        float radius = resolution / 2f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Prüfen, ob der Pixel innerhalb des Radius liegt
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= radius ? color : Color.clear);
            }
        }

        tex.Apply();
        // Texture2D in ein Sprite umwandeln (Pivot in der Mitte)
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f));
    }

    Sprite CreateCrossSprite(int resolution, Color color)
    {
        Texture2D tex = new Texture2D(resolution, resolution);
        tex.filterMode = FilterMode.Bilinear;

        float radius = resolution / 2f;
        Vector2 center = new Vector2(radius, radius);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // Prüfen, ob der Pixel innerhalb des Radius liegt
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= radius ? color : Color.clear);
            }
        }

        tex.Apply();
        // Texture2D in ein Sprite umwandeln (Pivot in der Mitte)
        return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f));
    }
}
