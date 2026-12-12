using UnityEngine;

public class InteractableLever : MonoBehaviour, IInteractable
{
    public bool isActivated = false;
    //public PuzzleManager puzzleManager;
    public Light indicatorLight;
    private AudioSource audioSource;

    void Start() => audioSource = GetComponent<AudioSource>();

    public void Interact()
    {
        isActivated = !isActivated;
        if (indicatorLight != null) indicatorLight.enabled = isActivated;
        if (audioSource) audioSource.Play();
        //puzzleManager.CheckLevers();
    }

    public string GetPrompt() => "E";
}