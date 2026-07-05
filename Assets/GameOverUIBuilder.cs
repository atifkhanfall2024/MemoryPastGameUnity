using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// This script builds the missing "You Win" popup panel automatically,
// and attaches your existing GameOverController script to it.
// Attach this script to ONE empty GameObject in your scene (e.g. "GameOverUI"),
// and it will create everything needed the moment the game starts.
public class GameOverUIBuilder : MonoBehaviour
{
    void Awake()
    {
        // Find (or create) a Canvas to put the popup on
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGO = new GameObject("GeneratedCanvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        // Full-screen dark background panel
        GameObject panel = new GameObject("GameOverPanel");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform panelRt = panel.AddComponent<RectTransform>();
        panelRt.anchorMin = Vector2.zero;
        panelRt.anchorMax = Vector2.one;
        panelRt.offsetMin = Vector2.zero;
        panelRt.offsetMax = Vector2.zero;
        Image bg = panel.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.85f);

        // "You Win" text
        Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject textGO = new GameObject("WinText");
        textGO.transform.SetParent(panel.transform, false);
        Text txt = textGO.AddComponent<Text>();
        txt.text = "You Win!\nAll pairs matched!";
        txt.font = uiFont;
        txt.fontSize = 48;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        RectTransform textRt = textGO.GetComponent<RectTransform>();
        textRt.anchorMin = new Vector2(0.5f, 0.6f);
        textRt.anchorMax = new Vector2(0.5f, 0.6f);
        textRt.sizeDelta = new Vector2(900, 200);

        // "Play Again" button (restarts the scene)
        GameObject btnGO = new GameObject("PlayAgainButton");
        btnGO.transform.SetParent(panel.transform, false);
        RectTransform btnRt = btnGO.AddComponent<RectTransform>();
        btnRt.anchorMin = new Vector2(0.5f, 0.35f);
        btnRt.anchorMax = new Vector2(0.5f, 0.35f);
        btnRt.sizeDelta = new Vector2(240, 60);
        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.6f, 0.3f);
        Button btn = btnGO.AddComponent<Button>();
        btn.onClick.AddListener(RestartGame);

        GameObject btnTextGO = new GameObject("Text");
        btnTextGO.transform.SetParent(btnGO.transform, false);
        Text btnTxt = btnTextGO.AddComponent<Text>();
        btnTxt.text = "Play Again";
        btnTxt.font = uiFont;
        btnTxt.fontSize = 24;
        btnTxt.alignment = TextAnchor.MiddleCenter;
        btnTxt.color = Color.white;
        RectTransform btnTextRt = btnTextGO.GetComponent<RectTransform>();
        btnTextRt.anchorMin = Vector2.zero;
        btnTextRt.anchorMax = Vector2.one;
        btnTextRt.offsetMin = Vector2.zero;
        btnTextRt.offsetMax = Vector2.zero;

        // Attach your existing GameOverController script to this panel
        panel.AddComponent<GameOverController>();

        // Hide it until the game is actually won
        panel.SetActive(false);
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
