
using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactDistance = 3f;
    public Camera playerCamera;

    [Header("Interaction UI")]
    public GameObject interactionPrompt;
    public TextMeshProUGUI interactionText;

    private IInteractable currentInteractable;

    void Start()
    {
        interactionPrompt.SetActive(false);
    }

    void Update()
    {
        CheckForInteractable();

        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    void CheckForInteractable()
    {
        currentInteractable = null;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            currentInteractable =
                hit.collider.GetComponentInParent<IInteractable>();
        }

        if (currentInteractable != null)
        {
            interactionPrompt.SetActive(true);
            interactionText.text = "E - Interact";
        }
        else
        {
            interactionPrompt.SetActive(false);
        }
    }
}
