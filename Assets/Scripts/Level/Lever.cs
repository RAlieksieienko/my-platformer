using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject target; // платформа, двері, міст

    [Header("Вигляд (необовʼязково)")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private Sprite onSprite;

    private bool isOn;
    private bool targetStartsActive;   // яким ціль була на старті рівня

    private void Awake() => targetStartsActive = target.activeSelf;

    public void Interact()
    {
        isOn = !isOn;

        // Увімкнений важіль ПЕРЕМИКАЄ ціль відносно початкового стану:
        // вимкнений міст з'являється, наявна стіна зникає — з першого натискання
        target.SetActive(isOn ? !targetStartsActive : targetStartsActive);

        // Важіль показує свій стан сам — гравець про це нічого не знає
        if (spriteRenderer != null)
            spriteRenderer.sprite = isOn ? onSprite : offSprite;
    }
}
