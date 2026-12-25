using UnityEngine;

public class PlayerAttackFX : MonoBehaviour
{
    [Header("Sword Particle Effects")]
    public ParticleSystem swordFX;

    public void PlaySwordFX()
    {
        if (swordFX != null)
        {
            swordFX.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            swordFX.Play();
        }
    }
}