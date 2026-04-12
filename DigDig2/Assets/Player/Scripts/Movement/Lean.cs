using UnityEngine;
using UnityEngine.InputSystem;

public class Lean : MonoBehaviour
{
    [SerializeField] Animator camAnimator;
    [SerializeField] Transform raycastTransfrom;
    [SerializeField] LayerMask layers;
    [Space]
    [SerializeField] float range = 1f;
    [SerializeField] float speedChange = 2.5f;

    RaycastHit hit;
    // 0 = no lean, 1 = leaning right, -1 = leaning left
    int leanDirection = 0;

    void Update()
    {
        SetLeanSpeed();

        // If currently leaning, check if there's a wall in the direction of lean.
        if (leanDirection != 0)
        {
            Vector3 direction = (leanDirection == 1) ? raycastTransfrom.right : -raycastTransfrom.right;
            if (Physics.Raycast(raycastTransfrom.position, direction, out hit, range, layers))
            {
                ResetLean();
            }
        }
    }

    void ResetLean()
    {
        camAnimator.SetTrigger("idle");
        camAnimator.ResetTrigger("leanRight");
        camAnimator.ResetTrigger("leanLeft");
        leanDirection = 0;
    }

    public void OnLeanRight(InputAction.CallbackContext context)
    {
        if (context.performed && leanDirection == 0)
        {
            // Only lean right if there's no wall immediately on the right.
            if (!Physics.Raycast(raycastTransfrom.position, raycastTransfrom.right, out hit, range, layers))
            {
                camAnimator.ResetTrigger("idle");
                camAnimator.SetTrigger("leanRight");
                camAnimator.ResetTrigger("leanLeft");
                leanDirection = 1;
            }
        }
        else if (context.canceled)
        {
            ResetLean();
        }
    }

    public void OnLeanLeft(InputAction.CallbackContext context)
    {
        if (context.performed && leanDirection == 0)
        {
            // Only lean left if there's no wall immediately on the left.
            if (!Physics.Raycast(raycastTransfrom.position, -raycastTransfrom.right, out hit, range, layers))
            {
                camAnimator.ResetTrigger("idle");
                camAnimator.ResetTrigger("leanRight");
                camAnimator.SetTrigger("leanLeft");
                leanDirection = -1;
            }
        }
        else if (context.canceled)
        {
            ResetLean();
        }
    }

    void SetLeanSpeed()
    {
        // Adjust the animator speed when a wall is detected in the direction of the lean.
        if (leanDirection == 1 && Physics.Raycast(raycastTransfrom.position, raycastTransfrom.right, out hit, range, layers))
        {
            camAnimator.speed = speedChange;
        }
        else if (leanDirection == -1 && Physics.Raycast(raycastTransfrom.position, -raycastTransfrom.right, out hit, range, layers))
        {
            camAnimator.speed = speedChange;
        }
        else
        {
            camAnimator.speed = 1;
        }
    }
}
