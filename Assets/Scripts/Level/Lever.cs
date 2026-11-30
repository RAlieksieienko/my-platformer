using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject target; // платформа, двері, міст

    [Header("Вигляд (необовʼязково)")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    private bool isOn;

    public void Interact()
    {
        isOn = !isOn;
        target.SetActive(isOn);

        // Важіль показує свій стан сам — гравець про це нічого не знає
        if (spriteRenderer != null)
            spriteRenderer.sprite = isOn ? onSprite : offSprite;
    }
}
