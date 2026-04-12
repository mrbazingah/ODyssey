using UnityEngine;
using UnityEditor;

public class AddImportObjectScript : MonoBehaviour
{
    public static void AddComponent(GameObject go)
    {
        go.AddComponent<ImportToolObject>();

    }

}
