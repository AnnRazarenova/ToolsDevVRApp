using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public PlayerController player;

    [Header("UI Elements")]
    [SerializeField] private Image _staminaBar;
    [SerializeField] private Image _healthBar;
    [SerializeField] private GameObject _interactionPanel; // Панель с подсказкой E
    [SerializeField] private TextMeshProUGUI _interactionText; // Текст подсказки

    public float maxHealth = 100f;
    private float _currentHealth;

    void Start()
    {
        _currentHealth = maxHealth;
        if (player == null) player = FindObjectOfType<PlayerController>();
        if (_interactionPanel != null) _interactionPanel.SetActive(false);
    }

    void Update()
    {
        if (player == null) return;

        // Полоски
        if (_staminaBar != null)
            _staminaBar.fillAmount = player.CurrentStamina / 100f;
        if (_healthBar != null)
            _healthBar.fillAmount = _currentHealth / maxHealth;

        // Логика подсказки взаимодействия
        HandleInteractionUI();
    }

    private void HandleInteractionUI()
    {
        if (_interactionPanel == null || _interactionText == null) return;

        // Если игрок смотрит на что-то интерактивное
        if (player.CurrentInteractable != null)
        {
            _interactionPanel.SetActive(true);
            _interactionText.text = player.CurrentInteractable.GetPrompt();
        }
        else
        {
            // Если нет — скрываем панель
            _interactionPanel.SetActive(false);
        }
    }
}