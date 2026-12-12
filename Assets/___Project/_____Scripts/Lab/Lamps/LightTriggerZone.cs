using UnityEngine;

public class LightTriggerZone : MonoBehaviour
{
    [Header("Ссылки")]
    [Tooltip("Перетащите сюда объект Lamps со скриптом LightController")]
    [SerializeField] private LightController lightController;

    [Header("Настройки слоя")]
    [Tooltip("Слой, на котором находится игрок (например, Player)")]
    [SerializeField] private LayerMask playerLayer;

    [Header("Поведение")]
    [Tooltip("Оставлять свет включенным после выхода игрока из зоны?")]
    [SerializeField] private bool keepLightsOnAfterExit = true;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что слой объекта входит в playerLayer
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            if (lightController != null)
                lightController.SetLights(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (((1 << other.gameObject.layer) & playerLayer) != 0)
        {
            if (!keepLightsOnAfterExit && lightController != null)
                lightController.SetLights(false);
        }
    }
}