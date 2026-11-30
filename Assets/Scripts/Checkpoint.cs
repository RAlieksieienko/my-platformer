using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Вигляд (необовʼязково)")]
    [SerializeField] private SpriteRenderer flag;
    [SerializeField] private Sprite activeSprite;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Не перевіряємо тег — перевіряємо наявність компонента.
        // Так точка працює з будь-ким, у кого є респавн
        if (!other.TryGetComponent<PlayerRespawn>(out var respawn)) return;

        respawn.SetCheckpoint(transform.position);
        if (flag != null && activeSprite != null) flag.sprite = activeSprite;
    }
}
