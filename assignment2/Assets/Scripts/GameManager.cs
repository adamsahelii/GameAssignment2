using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;   // <-- the whole panel
    private int totalTargets;

    void Start()
    {
        // disable the entire panel
        gameOverPanel.SetActive(false);

        // count all targets
        totalTargets = GameObject.FindGameObjectsWithTag("Target").Length;
    }

    public void TargetDestroyed()
    {
        totalTargets--;

        if (totalTargets <= 0)
        {
            // show the panel with the text inside
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
