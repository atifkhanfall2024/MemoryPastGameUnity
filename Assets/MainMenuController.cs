using UnityEngine;
using UnityEngine.UI;

// Attach this to an empty GameObject called "MainMenuUI".
// In the Inspector, drag your "GameManager" object into the "Game Manager" slot.
// Also: select GameManager in the Hierarchy and UNCHECK the checkbox next to
// "Game Manager (Script)" in its Inspector, so it starts disabled and only
// activates when the player presses Start.
public class MainMenuController : MonoBehaviour
{
    public GameManager gameManager;

    private GameObject menuPanel;

    void Awake()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Full-screen background panel
        menuPanel = new GameObject("MainMenuPanel");
        menuPanel.transform.SetParent(canvas.transform, false);
        RectTransform rt = menuPanel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image bg = menuPanel.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.15f, 1f);

        // Title
        GameObject titleGO = new GameObject("Title");
        titleGO.transform.SetParent(menuPanel.transform, false);
        Text title = titleGO.AddComponent<Text>();
        title.text = "Memory of the Past";   // <-- change this to your game's title
        title.font = font;
        title.fontSize = 48;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;
        RectTransform titleRt = titleGO.GetComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 0.65f);
        titleRt.anchorMax = new Vector2(0.5f, 0.65f);
        titleRt.sizeDelta = new Vector2(900, 150);

        // Subtitle
        GameObject subGO = new GameObject("Subtitle");
        subGO.transform.SetParent(menuPanel.transform, false);
        Text sub = subGO.AddComponent<Text>();
        sub.text = "Match all pairs before time runs out.";  // <-- change to fit your theme
        sub.font = font;
        sub.fontSize = 22;
        sub.alignment = TextAnchor.MiddleCenter;
        sub.color = new Color(0.85f, 0.85f, 0.85f);
        RectTransform subRt = subGO.GetComponent<RectTransform>();
        subRt.anchorMin = new Vector2(0.5f, 0.52f);
        subRt.anchorMax = new Vector2(0.5f, 0.52f);
        subRt.sizeDelta = new Vector2(900, 80);

        // Start button
        GameObject btnGO = new GameObject("StartButton");
        btnGO.transform.SetParent(menuPanel.transform, false);
        RectTransform btnRt = btnGO.AddComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(0.5f, 0.38f);
        btnRt.anchorMax = new Vector2(0.5f, 0.38f);
        btnRt.sizeDelta = new Vector2(220, 60);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.6f, 0.3f);
        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(StartGame);

        GameObject btnTextGO = new GameObject("Text");
        btnTextGO.transform.SetParent(btnGO.transform, false);
        Text btnText = btnTextGO.AddComponent<Text>();
        btnText.text = "Start Game";
        btnText.font = font;
        btnText.fontSize = 24;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.white;
        RectTransform btnTextRt = btnTextGO.GetComponent<RectTransform>();
        btnTextRt.anchorMin = Vector2.zero;
        btnTextRt.anchorMax = Vector2.one;
        btnTextRt.offsetMin = Vector2.zero;
        btnTextRt.offsetMax = Vector2.zero;

        // Quit button
        GameObject quitGO = new GameObject("QuitButton");
        quitGO.transform.SetParent(menuPanel.transform, false);
        RectTransform quitRt = quitGO.AddComponent<RectTransform>();
        quitRt.anchorMin = new Vector2(0.5f, 0.26f);
        quitRt.anchorMax = new Vector2(0.5f, 0.26f);
        quitRt.sizeDelta = new Vector2(220, 60);
        Image quitImg = quitGO.AddComponent<Image>();
        quitImg.color = new Color(0.6f, 0.2f, 0.2f);
        Button quitBtn = quitGO.AddComponent<Button>();
        quitBtn.onClick.AddListener(QuitGame);

        GameObject quitTextGO = new GameObject("Text");
        quitTextGO.transform.SetParent(quitGO.transform, false);
        Text quitText = quitTextGO.AddComponent<Text>();
        quitText.text = "Quit";
        quitText.font = font;
        quitText.fontSize = 24;
        quitText.alignment = TextAnchor.MiddleCenter;
        quitText.color = Color.white;
        RectTransform quitTextRt = quitTextGO.GetComponent<RectTransform>();
        quitTextRt.anchorMin = Vector2.zero;
        quitTextRt.anchorMax = Vector2.one;
        quitTextRt.offsetMin = Vector2.zero;
        quitTextRt.offsetMax = Vector2.zero;
    }

    void StartGame()
    {
        menuPanel.SetActive(false);
        if (gameManager != null)
        {
            gameManager.enabled = true; // this triggers GameManager's Start() to finally run
        }
        else
        {
            Debug.LogError("MainMenuController: Game Manager reference not set in the Inspector!");
        }
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}