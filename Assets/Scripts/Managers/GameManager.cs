using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Character References")]
    public PlayerHealth playerHealth;
    public EnemyHealth bossHealth;
    public MinionManager minionManager;

    [Header("Player References")]
    public PlayerMovement playerMovement;
    public PlayerCombat playerCombat;

    [Header("UI References")]
    public GameObject gameOverPanel;
    public GameObject healthBars;
    public TMP_Text gameOverText;

    [Header("Game Settings")]
    public float gameOverDelay = 2.3f;

    [Header("Game Status")]
    public bool isGameOver = false;

    void Awake()
    {
        Time.timeScale = 1f;
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        healthBars.SetActive(true);
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        if (playerHealth.isDead)
        {
            StartCoroutine(EndGame(false));
        }
        else if (bossHealth.isDead &&
                 minionManager.AllMinionsDefeated())
        {
            StartCoroutine(EndGame(true));
        }
    }

    IEnumerator EndGame(bool playerWon)
    {
        isGameOver = true;

        playerCombat.StopAllCoroutines();
        playerCombat.enabled = false;

        playerMovement.canMove = false;

        playerHealth.isInvincible = true;

        if (playerWon)
        {
            playerCombat.animator.SetBool(
                "IsBlocking", false
            );
        }

        yield return new WaitForSecondsRealtime(
            gameOverDelay
        );

        healthBars.SetActive(false);

        if (playerWon)
        {
            gameOverText.text = "YOU WIN!";

            gameOverText.color =
                new Color32(100, 230, 130, 255);

            Debug.Log("PLAYER WON!");
        }
        else
        {
            gameOverText.text = "YOU LOSE!";

            gameOverText.color =
                new Color32(255, 85, 85, 255);

            Debug.Log("PLAYER LOST!");
        }

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}