using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthUI : MonoBehaviour
{
    [Header("Character References")]
    public PlayerHealth playerHealth;
    public EnemyHealth bossHealth;

    [Header("Player UI")]
    public Image playerFill;
    public TMP_Text playerHPText;

    [Header("Boss UI")]
    public Image bossFill;
    public TMP_Text bossHPText;
    public TMP_Text bossNameText;

    [Header("Phase UI")]
    public TMP_Text phaseText;

    void Update()
    {
        UpdatePlayerHealth();
        UpdateBossHealth();
        UpdatePhase();
    }

    public void UpdatePlayerHealth()
    {
        float healthPercentage =
            (float)playerHealth.currentHealth /
            Mathf.Max(1, playerHealth.maxHealth);

        playerFill.fillAmount =
            Mathf.Clamp01(healthPercentage);

        playerHPText.text =
            playerHealth.currentHealth +
            " / " +
            playerHealth.maxHealth;

        if (healthPercentage > 0.5f)
        {
            playerFill.color =
                new Color32(67, 184, 106, 255);
        }
        else if (healthPercentage > 0.25f)
        {
            playerFill.color =
                new Color32(255, 175, 40, 255);
        }
        else
        {
            playerFill.color =
                new Color32(220, 45, 45, 255);
        }
    }

    public void UpdateBossHealth()
    {
        float healthPercentage =
            (float)bossHealth.currentHealth /
            Mathf.Max(1, bossHealth.maxHealth);

        bossFill.fillAmount =
            Mathf.Clamp01(healthPercentage);

        bossHPText.text =
            bossHealth.currentHealth +
            " / " +
            bossHealth.maxHealth;

        if (bossHealth.isPhase2)
        {
            bossFill.color =
                new Color32(255, 75, 15, 255);
        }
        else
        {
            bossFill.color =
                new Color32(197, 48, 48, 255);
        }
    }

    public void UpdatePhase()
    {
        if (bossHealth.isDead)
        {
            phaseText.text = "DEFEATED";

            phaseText.color =
                new Color32(160, 160, 160, 255);

            return;
        }

        if (bossHealth.isTransforming)
        {
            phaseText.text = "ENRAGED!";

            phaseText.color =
                new Color32(255, 70, 30, 255);
        }
        else if (bossHealth.isPhase2)
        {
            phaseText.text = "PHASE II";

            phaseText.color =
                new Color32(255, 90, 30, 255);

            bossNameText.text =
                "IGNAR, THE ENRAGED";

            bossNameText.color =
                new Color32(255, 120, 60, 255);
        }
        else
        {
            phaseText.text = "PHASE I";

            phaseText.color =
                new Color32(255, 211, 138, 255);

            bossNameText.text =
                "IGNAR, LORD OF ASHES";

            bossNameText.color =
                new Color32(255, 211, 138, 255);
        }
    }
}