using UnityEngine;

public class MinionManager : MonoBehaviour
{
    [Header("Boss Reference")]
    public EnemyHealth bossHealth;

    [Header("Player Reference")]
    public PlayerHealth playerHealth;

    [Header("Minion References")]
    public EnemyHealth minion1;
    public EnemyHealth minion2;

    [Header("Status")]
    public bool minionsSpawned = false;

    void Start()
    {
        minion1.gameObject.SetActive(false);
        minion2.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerHealth.isDead)
        {
            return;
        }

        if (bossHealth.isPhase2 &&
            !bossHealth.isTransforming &&
            !minionsSpawned)
        {
            SpawnMinions();
        }
    }

    public void SpawnMinions()
    {
        if (minionsSpawned)
        {
            return;
        }

        minionsSpawned = true;

        minion1.gameObject.SetActive(true);
        minion2.gameObject.SetActive(true);

        Debug.Log("MINIONS SPAWNED!");
    }

    public bool AllMinionsDefeated()
    {
        if (!bossHealth.enablePhase2)
        {
            return true;
        }

        return minionsSpawned &&
               minion1.isDead &&
               minion2.isDead;
    }
}