using UnityEngine;

public class DoorTriggerZone : MonoBehaviour
{
    [Header("Двери")]
    [SerializeField] private DoorController[] _doors;

    [Header("Настройки слоя")]
    [SerializeField] private LayerMask _playerLayer;

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & _playerLayer) != 0)
        {
            foreach (var door in _doors)
            {
                if (door != null)
                    door.OpenDoor();
            }
        }
    }
}