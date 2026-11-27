using UnityEngine;

public class HouseDoor : MonoBehaviour, IInteractable
{
    [Header("Door")]
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float swingSpeed = 240f;
    [SerializeField] private bool startOpen;

    private bool isOpen;
    private Quaternion closedRotation;

    public string Prompt
    {
        get
        {
            GameSettings settings = GameSettings.Current;
            if (isOpen) return settings.doorClosePrompt;
            return settings.doorOpenPrompt;
        }
    }

    public bool CanInteract
    {
        get { return hinge != null; }
    }

    private void Awake()
    {
        if (hinge == null) hinge = transform;
        closedRotation = hinge.localRotation;
        isOpen = startOpen;
        if (isOpen) hinge.localRotation = TargetRotation();

        GameEvents.PreparationEnded += CloseForEvacuation;
    }

    private void OnDestroy()
    {
        GameEvents.PreparationEnded -= CloseForEvacuation;
    }

    // The player leaves the house during the transition screen, so shut the door
    // instantly. Otherwise a door left open is still open when they look back.
    private void CloseForEvacuation()
    {
        isOpen = false;
        if (hinge != null) hinge.localRotation = closedRotation;
    }

    public void Interact()
    {
        if (!CanInteract) return;
        isOpen = !isOpen;

        SoundLibrary sounds = SoundLibrary.Current;
        AudioManager.PlaySfx(isOpen ? sounds.doorOpen : sounds.doorClose);
    }

    private void Update()
    {
        if (hinge == null) return;
        hinge.localRotation = Quaternion.RotateTowards(hinge.localRotation, TargetRotation(), swingSpeed * Time.deltaTime);
    }

    private Quaternion TargetRotation()
    {
        if (!isOpen) return closedRotation;
        return closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }
}
