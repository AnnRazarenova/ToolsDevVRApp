using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [Header("Рычаги")]
    [SerializeField] private InteractableLever _lever1;
    [SerializeField] private InteractableLever _lever2;

    [Header("Двери")]
    [SerializeField] private DoorController _doorLeft;
    [SerializeField] private DoorController _doorRight;

    [Header("Лампочки на двери")]
    [SerializeField] private Light _doorLight1;
    [SerializeField] private Light _doorLight2;

    private bool _isSolved = false;

    private void Start()
    {
        // При старте лампочки горят красным (рычаги не нажаты)
        UpdateDoorLight(_doorLight1, false);
        UpdateDoorLight(_doorLight2, false);
    }

    public void CheckLevers()
    {
        // Обновляем лампочки: красный если не нажат, зелёный если нажат
        UpdateDoorLight(_doorLight1, _lever1.IsActivated);
        UpdateDoorLight(_doorLight2, _lever2.IsActivated);

        bool bothActive = _lever1.IsActivated && _lever2.IsActivated;

        if (bothActive && !_isSolved)
        {
            _isSolved = true;
            if (_doorLeft != null) _doorLeft.UnlockDoor();
            if (_doorRight != null) _doorRight.UnlockDoor();
        }
        else if (!bothActive && _isSolved)
        {
            _isSolved = false;
        }
    }

    // Вспомогательный метод: включает лампочку и меняет цвет
    private void UpdateDoorLight(Light light, bool isActive)
    {
        if (light == null) return;

        light.enabled = true; // Лампочка всегда горит (красным или зелёным)
        light.color = isActive ? Color.green : Color.red;
    }
}