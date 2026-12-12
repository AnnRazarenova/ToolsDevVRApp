using UnityEngine;

public class LightController : MonoBehaviour
{
    private Light[] _allLights;

    void Awake()
    {
        // Ищем все компоненты Light во всех дочерних объектах (включая вложенные)
        // Параметр 'true' означает, что мы ищем и в выключенных объектах тоже
        _allLights = GetComponentsInChildren<Light>(true);

        // Отключаем весь свет при старте игры
        SetLights(false);
    }

    // Метод для включения/выключения света
    public void SetLights(bool state)
    {
        foreach (Light light in _allLights)
        {
            if (light != null)
            {
                light.enabled = state;
            }
        }
    }
}