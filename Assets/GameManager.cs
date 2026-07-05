using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    GameObject mainCard;
    GameObject gameStatus;
    public bool gameOver = false;
    List<int> cartoon_faces_indexes = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 0, 1, 2, 3, 4, 5, 6, 7 };
    public static System.Random random = new System.Random();
    public int shuffle = 0;
    GameObject tempCard;
    int[] visibleCartoonFace = { -1, -2 };

    // ---- Win tracking ----
    private int matchedPairs = 0;
    private const int totalPairs = 8;

    // ---- Lose condition: countdown timer ----
    public float timeLimit = 60f; // change this number to make it easier/harder
    private float timeRemaining;
    private bool timerRunning = false;
    private Text timerText;

    // ---- Sound effects (generated in code, no audio files needed) ----
    private AudioSource sfxSource;
    private AudioClip matchClip, mismatchClip, winClip, loseClip;

    // ---- Background music (generated in code, no audio files needed) ----
    private AudioSource musicSource;

    void Start()
    {
        int original_length = cartoon_faces_indexes.Count;
        float xPosition = -6.48f;
        float yPosition = 3.18f;
        for (int i = 0; i < 15; i++)
        {
            shuffle = random.Next(1, (cartoon_faces_indexes.Count));
            tempCard = Instantiate(mainCard, new Vector3(
                xPosition, yPosition, 0),
                Quaternion.identity);
            tempCard.GetComponent<Card>().cartoon_index = cartoon_faces_indexes[shuffle];
            cartoon_faces_indexes.Remove(cartoon_faces_indexes[shuffle]);
            xPosition = xPosition + 4;
            if (i == 2)
            {
                xPosition = -10.48f;
                yPosition = 0.82f;
            }
            if (i == 6)
            {
                xPosition = -10.48f;
                yPosition = -1.53f;
            }
            if (i == 10)
            {
                xPosition = -10.48f;
                yPosition = -3.9f;
            }
        }
        mainCard.GetComponent<Card>().cartoon_index = cartoon_faces_indexes[0];

        // ---- Start the countdown timer ----
        timeRemaining = timeLimit;
        timerRunning = true;
        BuildTimerUI();
        StartCoroutine(TimerRoutine());

        // ---- Start background music ----
        musicSource.Play();
    }

    public bool checkTwoVisibleCards()
    {
        bool twocardsVisible = false;
        if (visibleCartoonFace[0] >= 0 && visibleCartoonFace[1] >= 0)
        {
            twocardsVisible = true;
        }
        return twocardsVisible;
    }

    public void GetVisibleCardIndex(int index)
    {
        if (visibleCartoonFace[0] == -1)
        {
            visibleCartoonFace[0] = index;
        }
        else if (visibleCartoonFace[1] == -2)
        {
            visibleCartoonFace[1] = index;
        }
    }

    public void RemoveVisibleCardIndex(int index)
    {
        if (visibleCartoonFace[0] == index)
        {
            visibleCartoonFace[0] = -1;
        }
        else if (visibleCartoonFace[1] == index)
        {
            visibleCartoonFace[1] = -2;
        }
    }

    public bool CheckCardMatch()
    {
        bool success = false;
        if (visibleCartoonFace[0] == visibleCartoonFace[1])
        {
            visibleCartoonFace[0] = -1;
            visibleCartoonFace[1] = -2;
            success = true;

            matchedPairs++;
            Debug.Log("Matched pairs: " + matchedPairs + " / " + totalPairs);
            PlaySfx(matchClip);

            if (matchedPairs >= totalPairs)
            {
                timerRunning = false;
                gameOverState(true); // WIN
            }
        }
        else
        {
            PlaySfx(mismatchClip);
        }
        return success;
    }

    public void gameOverState(bool isGameOver)
    {
        gameOver = true;
        timerRunning = false;
        musicSource.Stop();

        if (gameStatus == null)
        {
            GameOverController controller = FindAnyObjectByType<GameOverController>(FindObjectsInactive.Include);
            if (controller != null)
            {
                gameStatus = controller.gameObject;
            }
        }

        if (gameStatus != null)
        {
            gameStatus.SetActive(true);
            gameStatus.GetComponent<GameOverController>().ShowGameOver(isGameOver);
        }
        else
        {
            Debug.LogError("GameManager: Could not find a GameOverController in the scene.");
        }

        PlaySfx(isGameOver ? winClip : loseClip);
    }

    // ---------------- TIMER (LOSE CONDITION) ----------------
    void BuildTimerUI()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject textGO = new GameObject("TimerText");
        textGO.transform.SetParent(canvas.transform, false);
        timerText = textGO.AddComponent<Text>();
        timerText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        timerText.fontSize = 36;
        timerText.color = Color.white;
        timerText.alignment = TextAnchor.UpperCenter;

        RectTransform rt = textGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, -20);
        rt.sizeDelta = new Vector2(400, 60);
    }

    IEnumerator TimerRoutine()
    {
        while (timerRunning && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            if (timerText != null)
                timerText.text = "Time: " + Mathf.CeilToInt(Mathf.Max(timeRemaining, 0));
            yield return null;
        }

        if (timerRunning && timeRemaining <= 0 && !gameOver)
        {
            timerRunning = false;
            gameOverState(false); // LOSE — ran out of time
        }
    }

    // ---------------- SOUND EFFECTS ----------------
    void GenerateSfx()
    {
        matchClip = MakeTone(660f, 0.15f);
        mismatchClip = MakeTone(180f, 0.15f);
        winClip = MakeTone(880f, 0.4f);
        loseClip = MakeTone(120f, 0.5f);
    }

    AudioClip MakeTone(float frequency, float duration)
    {
        int sampleRate = 44100;
        int sampleLength = Mathf.CeilToInt(sampleRate * duration);
        AudioClip clip = AudioClip.Create("tone_" + frequency, sampleLength, 1, sampleRate, false);
        float[] samples = new float[sampleLength];
        for (int i = 0; i < sampleLength; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - ((float)i / sampleLength);
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.4f;
        }
        clip.SetData(samples, 0);
        return clip;
    }

    void PlaySfx(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    // ---------------- BACKGROUND MUSIC ----------------
    // Builds a short, gentle looping melody entirely in code (no audio files needed).
    AudioClip MakeBackgroundLoop()
    {
        // A simple, calm 4-note repeating pattern (like a soft music-box loop)
        float[] noteFrequencies = { 261.6f, 329.6f, 392.0f, 329.6f }; // C4, E4, G4, E4
        float noteDuration = 0.5f;
        int sampleRate = 44100;
        int samplesPerNote = Mathf.CeilToInt(sampleRate * noteDuration);
        int totalSamples = samplesPerNote * noteFrequencies.Length;

        AudioClip clip = AudioClip.Create("bgm_loop", totalSamples, 1, sampleRate, false);
        float[] samples = new float[totalSamples];

        for (int n = 0; n < noteFrequencies.Length; n++)
        {
            float freq = noteFrequencies[n];
            for (int i = 0; i < samplesPerNote; i++)
            {
                float t = (float)i / sampleRate;
                // small fade in/out per note so notes don't click against each other
                float fade = Mathf.Min(i / 200f, (samplesPerNote - i) / 200f, 1f);
                float sample = Mathf.Sin(2f * Mathf.PI * freq * t) * fade * 0.15f;
                samples[n * samplesPerNote + i] = sample;
            }
        }

        clip.SetData(samples, 0);
        return clip;
    }

    void Awake()
    {
        mainCard = GameObject.Find("mainCard");

        GameOverController controller = FindAnyObjectByType<GameOverController>(FindObjectsInactive.Include);
        if (controller != null)
        {
            gameStatus = controller.gameObject;
        }

        if (FindAnyObjectByType<AudioListener>() == null)
        {
            gameObject.AddComponent<AudioListener>();
        }

        // Sound effects source
        sfxSource = gameObject.AddComponent<AudioSource>();
        GenerateSfx();

        // Background music source (separate, so it can loop independently at low volume)
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = MakeBackgroundLoop();
        musicSource.loop = true;
        musicSource.volume = 0.5f;
    }
}