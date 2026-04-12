using System.Collections;
using UnityEngine;

public class DoorOpeningIntro : MonoBehaviour
{
    public void OpenDoor()
    {
        GetComponent<Animator>().SetTrigger("OpenDoor");
    }
}
