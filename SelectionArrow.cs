using UnityEngine;
using UnityEngine.UI;

public class SelectionArrow : MonoBehaviour
{
    [SerializeField] private RectTransform[] buttons;
    [SerializeField] private AudioClip changeSound;
    [SerializeField] private AudioClip interactSound;

    private RectTransform arrow;
    private int currentPosition;
    private AudioSource audioSource;

    private void Awake()
    {
        arrow = GetComponent<RectTransform>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnEnable()
    {
        currentPosition = 0;
        ChangePosition(0);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            ChangePosition(-1);

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            ChangePosition(1);


        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }

    private void ChangePosition(int _change)
    {
        currentPosition += _change;

        if (_change != 0 && changeSound != null)
            audioSource.PlayOneShot(changeSound);

        if (currentPosition < 0)
            currentPosition = buttons.Length - 1;
        else if (currentPosition >= buttons.Length)
            currentPosition = 0;

        AssignPosition();
    }

    private void AssignPosition()
    {
        arrow.localPosition = new Vector3(
            arrow.localPosition.x,
            buttons[currentPosition].localPosition.y,
            arrow.localPosition.z
        );
    }

    private void Interact()
    {

        if (interactSound != null)
            audioSource.PlayOneShot(interactSound);

        RectTransform target = buttons[currentPosition];
        Button btn = target.GetComponent<Button>();
        if (btn == null)
            btn = target.GetComponentInParent<Button>();

        if (btn != null)
            btn.onClick.Invoke();
        else
            Debug.LogWarning("SelectionArrow: No Button component found on " + target.name);
    }
}
