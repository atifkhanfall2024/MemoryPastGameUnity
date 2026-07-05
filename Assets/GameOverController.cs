using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    // Call this instead of the old ShowGameOver() with no arguments.
    // isWin = true  -> shows "You Win!"
    // isWin = false -> shows "Time's Up! Game Over"
    public void ShowGameOver(bool isWin)
    {
        gameObject.SetActive(true);

        // Find the "WinText" object created by GameOverUIBuilder and update its message
        Transform textTransform = transform.Find("WinText");
        if (textTransform != null)
        {
            Text txt = textTransform.GetComponent<Text>();
            if (txt != null)
            {
                txt.text = isWin
                    ? "You Win!\nAll pairs matched!"
                    : "Time's Up!\nGame Over - Try Again";
                txt.color = isWin ? Color.white : new Color(1f, 0.4f, 0.4f);
            }
        }
    }

    // Kept for backward-compatibility in case anything still calls the old version
    public void ShowGameOver()
    {
        ShowGameOver(true);
    }
}