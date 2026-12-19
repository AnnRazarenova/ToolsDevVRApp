using System.Collections;
using UnityEngine;

public enum DoorState { Locked, Ready, Open }

public class DoorController : MonoBehaviour, IInteractable
{
    [Header("Состояния")]
    [SerializeField] private DoorState _currentState = DoorState.Locked;

    [Header("Настройки движения")]
    [SerializeField] private Vector3 _openOffset = new Vector3(2f, 0f, 0f);
    [SerializeField] private float _moveSpeed = 2f;

    [Header("Ссылки")]
    [SerializeField] private AudioSource _audioSource;

    [Header("Звуки")]
    [SerializeField] private AudioClip _lockedSound;
    [SerializeField] private AudioClip _readySound;
    [SerializeField] private AudioClip _openSound;

    private Vector3 _closedPosition;
    private Vector3 _openPosition;
    private bool _isMoving = false;

    public DoorState CurrentState => _currentState;

    private void Start()
    {
        if (_audioSource == null) _audioSource = GetComponent<AudioSource>();
        _closedPosition = transform.position;
        _openPosition = _closedPosition + _openOffset;
    }

    public void UnlockDoor()
    {
        if (_currentState == DoorState.Locked)
        {
            _currentState = DoorState.Ready;
            if (_audioSource != null && _readySound != null)
                _audioSource.PlayOneShot(_readySound);
        }
    }

    public void OpenDoor()
    {
        if (_currentState == DoorState.Ready && !_isMoving)
        {
            _currentState = DoorState.Open;
            if (_audioSource != null && _openSound != null)
                _audioSource.PlayOneShot(_openSound);
            StartCoroutine(MoveDoor(_openPosition));
        }
    }

    public void Interact()
    {
        if (_currentState == DoorState.Locked && _audioSource != null && _lockedSound != null)
            _audioSource.PlayOneShot(_lockedSound);
    }

    public string GetPrompt()
    {
        if (_currentState == DoorState.Locked) return "Заперто";
        if (_currentState == DoorState.Open) return "Открыто";
        return "Подойдите ближе";
    }

    private IEnumerator MoveDoor(Vector3 targetPosition)
    {
        _isMoving = true;
        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, _moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = targetPosition;
        _isMoving = false;
    }
}