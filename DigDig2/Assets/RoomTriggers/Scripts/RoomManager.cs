using UnityEngine;
using System.Collections.Generic;

public class RoomManager : MonoBehaviour
{
    [SerializeField] List<GameObject> enemiesInRoom = new List<GameObject>();

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player")) // Triggered when the player enters the room.
        {
            Debug.Log("EnterRoom");

            foreach (GameObject enemy in enemiesInRoom)
            {
                enemy.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) // Triggered when the player leaves the room.
        {
            Debug.Log("ExitRoom");

            foreach(GameObject enemy in enemiesInRoom)
            {
                enemy.SetActive(false);
            }
        }
    }
}