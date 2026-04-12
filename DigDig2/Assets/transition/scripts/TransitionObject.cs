using UnityEngine;

public class TransitionObject : MonoBehaviour
{
    [HideInInspector] public string savePath = "";

    public float transitionThreshold;
    public Vector3 transitionContainerCenter;
    public float transitionContainerRadius;
    public bool showSphere;

    float timer = -1;
    float transitionTime;
    int coverId;
    GameObject cover;
    Material mat;
    bool isTransitioned;
    bool isBecomingReal;

    public GameObject realObject;
    public GameObject fakeObject;

    private void Awake()
    {
        if(HighManager.high < transitionThreshold)
        {
            realObject.SetActive(true);
            fakeObject.SetActive(false);
        }
        else
        {
            realObject.SetActive(false);
            fakeObject.SetActive(true);
        }
    }
    public void Start()
    {
        transitionTime = TransitionManager.instance.transitionTime;
    }
    private void Update()
    {
        if(HighManager.high < transitionThreshold && timer < 0 && !isBecomingReal)
        {
            isBecomingReal = true;
            timer = transitionTime;
        }
        else if(HighManager.high > transitionThreshold && timer < 0 && isBecomingReal)
        {
            isBecomingReal = false;
            timer = transitionTime;
        }

        if(timer < 0)
        {
            if(cover != null)
            {
                //Removes things when transition is done
                cover = null;
                TransitionManager.instance.DisableCover(coverId);
            }
            return;
        }

        if(cover == null && timer > 0f)
        {
            //Gets the things it needs to transition and initializes
            cover = TransitionManager.instance.GetCover(out coverId);
            cover.transform.localScale = Vector3.one * transitionContainerRadius * 2;
            mat = cover.GetComponent<MeshRenderer>().sharedMaterial;
            isTransitioned = false;
        }

        mat.SetFloat("_intensity", TransitionManager.instance.transitionAnimation.Evaluate(timer / transitionTime));

        
        //Rotates the cover to cover the transition
        Vector3 coverDirection = -(transform.position + transitionContainerCenter - PlayerMovement.instance.transform.position).normalized;
        coverDirection *= transitionContainerRadius;
        Vector3 coverPosition = coverDirection + transform.position;
        cover.transform.position = coverPosition;
        cover.transform.LookAt(PlayerMovement.instance.transform);

        if(timer < transitionTime * 0.5f && !isTransitioned)
        {
            //Could change so that the objects scale up and down to make the switch more hidden, if people complain
            realObject.SetActive(isBecomingReal);
            fakeObject.SetActive(!isBecomingReal);

            isTransitioned = true;
        }

        timer -= Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        if(!showSphere) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transitionContainerCenter + transform.position, transitionContainerRadius);
    }
}
