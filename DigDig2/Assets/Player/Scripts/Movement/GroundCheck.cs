using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] float crouchRadius;
    [SerializeField] float crouchHeight;

    float startRadius;
    float startHeight;

    bool isGrounded = false;

    CapsuleCollider myCollider;

    void Start()
    {
        myCollider = GetComponent<CapsuleCollider>();   

        startRadius = myCollider.radius;
        startHeight = myCollider.height;
    }

    void Update()
    {
        UpdateCollider();
    }

    void UpdateCollider()
    {
        if (PlayerMovement.instance.GetIsCrouching())
        {
            myCollider.radius = crouchRadius;
            myCollider.height = crouchHeight;
        }
        else
        {
            myCollider.radius = startRadius;
            myCollider.height = startHeight;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            isGrounded = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            isGrounded = false;
        }
    }

    public bool GetIsGrounded()
    {
        return isGrounded;
    }
}
