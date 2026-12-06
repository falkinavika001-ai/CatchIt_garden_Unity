using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class CatchItSceneBuilder : EditorWindow
{
    private static Font uiFont;

    private static readonly Color SkyColor =
        new Color(0.25f, 0.30f, 0.55f);

    [MenuItem("Catch It/Создать игровую сцену")]
    public static void CreateGameScene()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Сначала остановите Play Mode!");
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "Создание Catch It",
            "Создать новую игровую сцену? Текущая сцена будет заменена.",
            "Создать",
            "Отмена"))
            return;

        EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        CreateCamera();
        CreateBackground();
        CreateOrchard();

        CatchItGameManager manager = CreateGameManager();

        GameObject player1 = CreatePlayer(1, -3.5f, -7.5f, 0f);
        GameObject player2 = CreatePlayer(2, 3.5f, 0f, 7.5f);

        manager.player1 = player1.GetComponent<CatchItPlayer>();
        manager.player2 = player2.GetComponent<CatchItPlayer>();

        manager.fallingItemPrefab = CreateFallingItemTemplate();

        CreateCanvas(manager);
        CreateEventSystem();

        if (!Directory.Exists("Assets/Scenes"))
            Directory.CreateDirectory("Assets/Scenes");

        EditorSceneManager.SaveScene(
            SceneManager.GetActiveScene(),
            "Assets/Scenes/CatchIt.unity"
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Сцена Catch It создана.");
        EditorUtility.DisplayDialog(
            "Готово",
            "Сцена сохранена в Assets/Scenes/CatchIt.unity",
            "OK"
        );
    }

    // КАМЕРА

    private static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");

        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);

        Camera camera = cameraObject.AddComponent<Camera>();

        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = SkyColor;
        camera.clearFlags = CameraClearFlags.SolidColor;

        cameraObject.AddComponent<AudioListener>();
    }

    // ФОН

    private static void CreateBackground()
    {
        CreateSpriteObject(
            "Magic Sunset Sky",
            CreateGradientSprite(),
            new Vector3(0, 0, 5),
            new Vector3(30, 20, 1),
            -100
        );

        CreateCircle(
            "Magic Sunset Sun",
            new Vector3(5.8f, 1.7f, 0),
            new Vector3(1.7f, 1.7f, 1),
            new Color(1f, 0.78f, 0.48f),
            -90
        );

        CreateCircle(
            "Sun Glow",
            new Vector3(5.8f, 1.7f, 0.1f),
            new Vector3(2.2f, 2.2f, 1),
            new Color(1f, 0.65f, 0.4f, 0.22f),
            -91
        );

        for (int i = 0; i < 4; i++)
        {
            float x = -6f + i * 4f;
            float y = 2.8f + Mathf.Sin(i * 2f) * 0.5f;

            Color cloudColor =
                new Color(1f, 0.78f, 0.82f, 0.65f);

            CreateCircle(
                "Magic Cloud " + i,
                new Vector3(x, y, 0),
                new Vector3(2.2f, 0.55f, 1),
                cloudColor,
                -85
            );

            CreateCircle(
                "Magic Cloud Part " + i,
                new Vector3(x + 0.6f, y + 0.2f, 0),
                new Vector3(1.2f, 0.7f, 1),
                cloudColor,
                -84
            );
        }

        CreateRectangle(
            "Main Meadow",
            new Vector3(0, -4.15f, 0),
            new Vector3(30, 3f, 1),
            new Color(0.25f, 0.48f, 0.28f),
            -60
        );

        for (int i = 0; i < 35; i++)
        {
            float x = -9f + i * 0.53f;
            float y = -3.1f + Mathf.Sin(i * 1.7f) * 0.18f;

            Color grassColor = i % 2 == 0
                ? new Color(0.35f, 0.65f, 0.30f)
                : new Color(0.55f, 0.72f, 0.30f);

            CreateRectangle(
                "Grass Detail " + i,
                new Vector3(x, y, 0),
                new Vector3(0.08f, 0.25f, 1),
                grassColor,
                -58
            );
        }
    }

    private static Sprite CreateGradientSprite()
    {
        int width = 256;
        int height = 512;

        Texture2D texture = new Texture2D(width, height);

        Color bottom = new Color(1f, 0.55f, 0.42f);
        Color middle = new Color(0.88f, 0.43f, 0.65f);
        Color upper = new Color(0.40f, 0.35f, 0.68f);
        Color top = new Color(0.16f, 0.25f, 0.52f);

        for (int y = 0; y < height; y++)
        {
            float t = y / (float)(height - 1);

            Color current;

            if (t < 0.35f)
                current = Color.Lerp(bottom, middle, t / 0.35f);
            else if (t < 0.70f)
                current = Color.Lerp(
                    middle, upper, (t - 0.35f) / 0.35f
                );
            else
                current = Color.Lerp(
                    upper, top, (t - 0.70f) / 0.30f
                );

            for (int x = 0; x < width; x++)
                texture.SetPixel(x, y, current);
        }

        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            100
        );
    }

    // САД

    private static void CreateOrchard()
    {
        float[] positions =
        {
            -9.0f, -7.0f, -4.8f, -2.5f, 0f,
            2.5f, 4.8f, 7.0f, 9.0f
        };

        float[] sizes =
        {
            0.72f, 0.95f, 0.78f, 1.05f, 0.82f,
            1.00f, 0.76f, 0.96f, 0.72f
        };

        for (int i = 0; i < positions.Length; i++)
            CreateTree(positions[i], sizes[i], i);
    }

    // ДЕРЕВЬЯ

    private static void CreateTree(float x, float size, int index)
    {
        float groundY = -3.75f;

        Color[] darkColors =
        {
            new Color(0.08f, 0.38f, 0.20f),
            new Color(0.10f, 0.43f, 0.28f),
            new Color(0.12f, 0.35f, 0.22f),
            new Color(0.08f, 0.40f, 0.30f),
            new Color(0.16f, 0.40f, 0.18f)
        };

        Color[] lightColors =
        {
            new Color(0.38f, 0.72f, 0.25f),
            new Color(0.55f, 0.78f, 0.30f),
            new Color(0.22f, 0.65f, 0.38f),
            new Color(0.30f, 0.70f, 0.48f),
            new Color(0.48f, 0.75f, 0.22f)
        };

        Color dark = darkColors[index % darkColors.Length];
        Color light = lightColors[index % lightColors.Length];

        float width = index % 2 == 0 ? 1f : 0.88f;
        float trunkHeight = 4.1f * size;

        CreateRectangle(
            "Tree " + index + " Trunk",
            new Vector3(x, groundY + trunkHeight / 2f, 0),
            new Vector3(0.65f * size, trunkHeight, 1),
            new Color(0.38f, 0.20f, 0.10f),
            -40
        );

        CreateRectangle(
            "Tree " + index + " Trunk Highlight",
            new Vector3(x - 0.13f * size,
                groundY + trunkHeight / 2f, 0),
            new Vector3(0.13f * size, trunkHeight * 0.95f, 1),
            new Color(0.57f, 0.34f, 0.19f),
            -39
        );

        CreateCircle(
            "Tree " + index + " Crown Center",
            new Vector3(x, groundY + 5.0f * size, 0),
            new Vector3(2.9f * size * width, 2.8f * size, 1),
            dark,
            -35
        );

        CreateCircle(
            "Tree " + index + " Crown Left",
            new Vector3(x - 0.95f * size,
                groundY + 4.75f * size, 0),
            new Vector3(2.1f * size, 2.5f * size, 1),
            light,
            -34
        );

        CreateCircle(
            "Tree " + index + " Crown Right",
            new Vector3(x + 0.95f * size,
                groundY + 4.75f * size, 0),
            new Vector3(2.1f * size, 2.5f * size, 1),
            dark,
            -33
        );

        CreateCircle(
            "Tree " + index + " Crown Top",
            new Vector3(x, groundY + 6.1f * size, 0),
            new Vector3(2.3f * size, 2.2f * size, 1),
            light,
            -32
        );

        for (int i = 0; i < 7; i++)
        {
            float leafX = x + (i - 3f) * 0.43f * size;
            float leafY = groundY + (4.4f + (i % 3) * 0.65f) * size;
            float leafSize = (0.65f + (i % 2) * 0.18f) * size;

            CreateCircle(
                "Tree " + index + " Leaf " + i,
                new Vector3(leafX, leafY, 0),
                new Vector3(leafSize, leafSize, 1),
                i % 2 == 0 ? light : dark,
                -31
            );
        }

        CreateRectangle(
            "Tree " + index + " Left Branch",
            new Vector3(x - 0.48f * size,
                groundY + 3.4f * size, 0),
            new Vector3(1.2f * size, 0.20f * size, 1),
            new Color(0.38f, 0.20f, 0.10f),
            -29
        );

        CreateRectangle(
            "Tree " + index + " Right Branch",
            new Vector3(x + 0.48f * size,
                groundY + 3.7f * size, 0),
            new Vector3(1.2f * size, 0.20f * size, 1),
            new Color(0.38f, 0.20f, 0.10f),
            -29
        );

        CreateRectangle(
            "Tree " + index + " Root Left",
            new Vector3(x - 0.3f * size,
                groundY + 0.08f * size, 0),
            new Vector3(0.75f * size, 0.2f * size, 1),
            new Color(0.32f, 0.17f, 0.09f),
            -28
        );

        CreateRectangle(
            "Tree " + index + " Root Right",
            new Vector3(x + 0.3f * size,
                groundY + 0.08f * size, 0),
            new Vector3(0.75f * size, 0.2f * size, 1),
            new Color(0.32f, 0.17f, 0.09f),
            -28
        );
    }

    // МЕНЕДЖЕР

    private static CatchItGameManager CreateGameManager()
    {
        GameObject managerObject = new GameObject("GameManager");
        return managerObject.AddComponent<CatchItGameManager>();
    }

    // ИГРОКИ

    private static GameObject CreatePlayer(
        int playerNumber,
        float startX,
        float minX,
        float maxX)
    {
        GameObject player = CreateSpriteObject(
            "Player " + playerNumber + " Basket",
            CreateBasketSprite(),
            new Vector3(startX, -3.5f, 0),
            new Vector3(1.5f, 1f, 1),
            20 + playerNumber
        );

        BoxCollider2D collider = player.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(0.95f, 0.7f);

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;

        CatchItPlayer controller = player.AddComponent<CatchItPlayer>();
        controller.playerNumber = playerNumber;
        controller.minX = minX;
        controller.maxX = maxX;

        return player;
    }

    // ШАБЛОН ПАДАЮЩЕГО ПРЕДМЕТА

    private static GameObject CreateFallingItemTemplate()
    {
        GameObject item = CreateSpriteObject(
            "Falling Apple Template",
            CreateAppleSprite(),
            Vector3.zero,
            new Vector3(0.65f, 0.65f, 1),
            10
        );

        CircleCollider2D collider = item.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.45f;

        Rigidbody2D rb = item.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;

        item.AddComponent<CatchItFallingItem>();
        item.SetActive(false);

        return item;
    }

    // ИНТЕРФЕЙС

    private static void CreateCanvas(CatchItGameManager manager)
    {
        GameObject canvasObject = new GameObject("Canvas");

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        manager.scoreText1 = CreateText(
            "Player 1 Score", canvasObject.transform,
            "ИГРОК 1: 0", 34, TextAnchor.MiddleLeft
        );

        SetRect(manager.scoreText1.rectTransform,
            new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(45, -35), new Vector2(350, 65));

        manager.livesText1 = CreateText(
            "Player 1 Lives", canvasObject.transform,
            "ЖИЗНИ: 5", 28, TextAnchor.MiddleLeft
        );

        SetRect(manager.livesText1.rectTransform,
            new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(45, -85), new Vector2(350, 55));

        manager.scoreText2 = CreateText(
            "Player 2 Score", canvasObject.transform,
            "ИГРОК 2: 0", 34, TextAnchor.MiddleRight
        );

        SetRect(manager.scoreText2.rectTransform,
            Vector2.one, Vector2.one,
            new Vector2(-45, -35), new Vector2(350, 65));

        manager.livesText2 = CreateText(
            "Player 2 Lives", canvasObject.transform,
            "ЖИЗНИ: 5", 28, TextAnchor.MiddleRight
        );

        SetRect(manager.livesText2.rectTransform,
            Vector2.one, Vector2.one,
            new Vector2(-45, -85), new Vector2(350, 55));

        manager.timerText = CreateText(
            "Timer", canvasObject.transform,
            "ВРЕМЯ: 100", 38, TextAnchor.MiddleCenter
        );

        SetRect(manager.timerText.rectTransform,
            new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(0, -35), new Vector2(350, 70));

        GameObject panel = new GameObject(
            "Start Panel",
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(canvasObject.transform, false);

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.08f, 0.13f, 0.12f, 0.90f);

        RectTransform panelRect = panel.GetComponent<RectTransform>();

        SetRect(panelRect,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(650, 380));

        manager.startPanel = panel;

        manager.panelTitle = CreateText(
            "Panel Title", panel.transform,
            "CATCH IT: MAGIC GARDEN\n\nДва игрока — один сад!",
            38, TextAnchor.MiddleCenter
        );

        SetRect(manager.panelTitle.rectTransform,
            new Vector2(0.5f, 0.72f),
            new Vector2(0.5f, 0.72f),
            new Vector2(0, 25),
            new Vector2(580, 180));

        manager.panelTitle.color = new Color(1f, 0.86f, 0.55f);

        GameObject buttonObject = new GameObject(
            "Start Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        buttonObject.transform.SetParent(panel.transform, false);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.25f, 0.58f, 0.30f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;

        SetRect(buttonObject.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.25f),
            new Vector2(0.5f, 0.25f),
            Vector2.zero,
            new Vector2(380, 80));

        manager.startButtonText = CreateText(
            "Start Button Text", buttonObject.transform,
            "НАЧАТЬ ИГРУ", 34, TextAnchor.MiddleCenter
        );

        SetRect(manager.startButtonText.rectTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(360, 70));

        manager.startButtonText.color = Color.white;
        manager.startButton = button;

        // Обработчик кнопки добавляется в CatchItGameManager.Start().
    }

    // EVENT SYSTEM

    private static void CreateEventSystem()
    {
        EventSystem[] oldSystems =
            Object.FindObjectsByType<EventSystem>();

        foreach (EventSystem oldSystem in oldSystems)
            Object.DestroyImmediate(oldSystem.gameObject);

        GameObject eventSystemObject = new GameObject("EventSystem");

        eventSystemObject.AddComponent<EventSystem>();

        InputSystemUIInputModule inputModule =
            eventSystemObject.AddComponent<InputSystemUIInputModule>();

        inputModule.AssignDefaultActions();
    }

    // СОЗДАНИЕ ТЕКСТА

    private static Text CreateText(
        string objectName,
        Transform parent,
        string content,
        int fontSize,
        TextAnchor alignment)
    {
        GameObject textObject = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(parent, false);

        Text text = textObject.GetComponent<Text>();

        text.text = content;
        text.font = uiFont;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private static void SetRect(
        RectTransform rect,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPosition,
        Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.pivot = new Vector2(
            (anchorMin.x + anchorMax.x) * 0.5f,
            (anchorMin.y + anchorMax.y) * 0.5f
        );

        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    // СПРАЙТЫ

    private static GameObject CreateSpriteObject(
        string objectName,
        Sprite sprite,
        Vector3 position,
        Vector3 scale,
        int sortingOrder)
    {
        GameObject obj = new GameObject(objectName);

        obj.transform.position = position;
        obj.transform.localScale = scale;

        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;

        return obj;
    }

    private static GameObject CreateRectangle(
        string objectName,
        Vector3 position,
        Vector3 scale,
        Color color,
        int sortingOrder)
    {
        return CreateSpriteObject(
            objectName,
            CreateSquareSprite(color),
            position,
            scale,
            sortingOrder
        );
    }

    private static GameObject CreateCircle(
        string objectName,
        Vector3 position,
        Vector3 scale,
        Color color,
        int sortingOrder)
    {
        return CreateSpriteObject(
            objectName,
            CreateEllipseSprite(color),
            position,
            scale,
            sortingOrder
        );
    }

    // КВАДРАТ

    private static Sprite CreateSquareSprite(Color color)
    {
        Texture2D texture = new Texture2D(2, 2);

        texture.SetPixels(new Color[]
        {
            color, color, color, color
        });

        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 2, 2),
            new Vector2(0.5f, 0.5f),
            2
        );
    }

    // КРУГ

    private static Sprite CreateEllipseSprite(Color color)
    {
        int size = 128;

        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - size / 2f) / (size / 2f);
                float dy = (y - size / 2f) / (size / 2f);

                pixels[y * size + x] =
                    dx * dx + dy * dy <= 1f
                    ? color
                    : Color.clear;
            }
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100
        );
    }

    // ЯБЛОКО

    private static Sprite CreateAppleSprite()
    {
        int size = 128;

        Texture2D texture = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - 64f) / 48f;
                float dy = (y - 58f) / 48f;

                float distance = dx * dx + dy * dy;

                Color color = distance <= 1f
                    ? new Color(0.88f, 0.10f, 0.10f)
                    : Color.clear;

                pixels[y * size + x] = color;
            }
        }

        for (int y = 100; y < 119; y++)
        {
            for (int x = 62; x < 68; x++)
                pixels[y * size + x] =
                    new Color(0.30f, 0.16f, 0.07f);
        }

        for (int y = 103; y < 116; y++)
        {
            for (int x = 66; x < 88; x++)
            {
                float dx = (x - 77f) / 12f;
                float dy = (y - 110f) / 6f;

                if (dx * dx + dy * dy <= 1f)
                    pixels[y * size + x] =
                        new Color(0.20f, 0.55f, 0.20f);
            }
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100
        );
    }

    // КОРЗИНА

    private static Sprite CreateBasketSprite()
    {
        int width = 160;
        int height = 110;

        Texture2D texture = new Texture2D(width, height);
        Color[] pixels = new Color[width * height];

        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.clear;

        for (int y = 20; y < 85; y++)
        {
            for (int x = 18; x < 142; x++)
            {
                float side = Mathf.Abs(x - 80f) / 62f;

                if (side <= 1f)
                {
                    Color basketColor =
                        new Color(0.55f, 0.30f, 0.12f);

                    if (y % 12 < 3)
                        basketColor =
                            new Color(0.72f, 0.43f, 0.20f);

                    pixels[y * width + x] = basketColor;
                }
            }
        }

        for (int y = 78; y < 91; y++)
        {
            for (int x = 12; x < 148; x++)
                pixels[y * width + x] =
                    new Color(0.35f, 0.18f, 0.08f);
        }

        for (int y = 86; y < 91; y++)
        {
            for (int x = 16; x < 144; x++)
                pixels[y * width + x] =
                    new Color(0.78f, 0.53f, 0.28f);
        }

        for (int x = 25; x < 140; x += 18)
        {
            for (int y = 25; y < 78; y++)
                pixels[y * width + x] =
                    new Color(0.35f, 0.18f, 0.08f);
        }

        for (int y = 92; y < 101; y++)
        {
            for (int x = 25; x < 135; x++)
                pixels[y * width + x] =
                    new Color(0.92f, 0.88f, 0.73f);
        }

        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            100
        );
    }
}