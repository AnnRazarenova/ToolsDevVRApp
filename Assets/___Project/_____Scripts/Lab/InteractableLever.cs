using UnityEngine;

public class InteractableLever : MonoBehaviour, IInteractable
{
    [Header("Состояние")]
    [SerializeField] private bool _isActivated = false;
    public bool IsActivated => _isActivated; // публичное свойство для чтения

    [Header("Визуал")]
    [SerializeField] private Light _indicatorLight;
    [SerializeField] private Animator _leverAnimator; // если используете анимацию

    [Header("Связи")]
    [SerializeField] private PuzzleManager _puzzleManager;

    private AudioSource _audioSource;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        if (_indicatorLight != null)
            _indicatorLight.color = _isActivated ? Color.green : Color.red;
    }

    public void Interact()
    {
        _isActivated = !_isActivated;

        if (_indicatorLight != null)
            _indicatorLight.color = _isActivated ? Color.green : Color.red;

        if (_audioSource != null) _audioSource.Play();
        if (_leverAnimator != null) _leverAnimator.SetBool("IsActivated", _isActivated);

        if (_puzzleManager != null)
            _puzzleManager.CheckLevers();
    }

    public string GetPrompt() => _isActivated ? "E (опустить)" : "E (поднять)";
}