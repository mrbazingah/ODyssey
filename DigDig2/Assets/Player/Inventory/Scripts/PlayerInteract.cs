using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] float interacatingRaycastRange = 1;

    Transform mainCamera;

    void Start()
    {
        mainCamera = Camera.main.transform;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        Ray raycast = new Ray(mainCamera.position, mainCamera.forward);
        if (Physics.Raycast(raycast, out RaycastHit hitInfo, interacatingRaycastRange))
        {
            if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObject))
            {
                interactObject.Interact();
            }
        }
        
    }
}