using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform backgroundFar;
    public Transform lavaLayer;

    [Header("Parallax Settings")]
    public float farSpeed = 0.12f;
    public float lavaSpeed = 0.28f;

    [Header("Movement Limits")]
    public float maxOffset = 7.5f;

    private Vector3 farStartPosition;
    private Vector3 lavaStartPosition;

    private float playerStartX;

    private void Start()
    {
        if (player == null ||
            backgroundFar == null ||
            lavaLayer == null)
        {
            Debug.LogError(
                "Parallax references are missing!"
            );

            enabled = false;
            return;
        }

        playerStartX = player.position.x;

        farStartPosition = backgroundFar.position;
        lavaStartPosition = lavaLayer.position;
    }

    private void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        float playerDistance =
            player.position.x - playerStartX;

        float farOffset = Mathf.Clamp(
            -playerDistance * farSpeed,
            -maxOffset,
            maxOffset
        );

        float lavaOffset = Mathf.Clamp(
            -playerDistance * lavaSpeed,
            -maxOffset,
            maxOffset
        );

        backgroundFar.position = new Vector3(
            farStartPosition.x + farOffset,
            farStartPosition.y,
            farStartPosition.z
        );

        lavaLayer.position = new Vector3(
            lavaStartPosition.x + lavaOffset,
            lavaStartPosition.y,
            lavaStartPosition.z
        );
    }
}