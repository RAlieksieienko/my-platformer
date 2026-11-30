using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour
{
    private Rigidbody2D body;
    private Vector3 checkpoint;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        checkpoint = transform.position; // перша точка — старт рівня
    }

    public void SetCheckpoint(Vector3 position) => checkpoint = position;

    public void Respawn()
    {
        transform.position = checkpoint;
        // Обов'язково: інакше персонаж з'явиться на точці з накопиченою
        // швидкістю падіння й одразу полетить униз
        body.linearVelocity = Vector2.zero;
    }
}
