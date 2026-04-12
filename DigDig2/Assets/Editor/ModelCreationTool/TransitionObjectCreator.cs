using static UnityEngine.GUILayout;
using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;
public class TransitionObjectCreator : EditorWindow
{
    [MenuItem("Tools/TransitionObject")]

    public static void Open()
    {
        GetWindow(typeof(TransitionObjectCreator));
    }

    public GameObject realItem;
    public GameObject fakeItem;
    const string modelPath = "Assets/Models";

    AnimationCurve curve;

    public bool isAdvancedSettingsOpen;
    bool isWrongGameobjectMessageActive;

    private void OnGUI()
    {
        SerializedObject obj = new SerializedObject(this);

        EditorGUILayout.PropertyField(obj.FindProperty("realItem"));
        EditorGUILayout.PropertyField(obj.FindProperty("fakeItem"));
 
        if (realItem != null && fakeItem != null && IsGOPrefab(realItem) && IsGOPrefab(fakeItem))
        {
            if (Button("CreateObject"))
            {
                CreateObject();
            }
        }
        if(isWrongGameobjectMessageActive)
        {
            EditorGUILayout.HelpBox("One or both of the prefabs are instanced, select them from a folder instead", MessageType.Warning);
        }
       if (Button("Advanced"))
        {
            isAdvancedSettingsOpen = !isAdvancedSettingsOpen;
        }
        if (isAdvancedSettingsOpen)
        {
            BeginHorizontal();
            Label("Threshold Probability");
            curve = EditorGUILayout.CurveField(curve);
            EndHorizontal();
        }
        

        if (Selection.activeGameObject != null && Selection.activeGameObject.GetComponent<TransitionObject>() != null)
        {
            DrawSettings();
        }


        obj.ApplyModifiedProperties();
    }

    private void DrawSettings()
    {
        TransitionObject transObject = Selection.activeGameObject.GetComponent<TransitionObject>();

        PrefabUtility.RecordPrefabInstancePropertyModifications(transObject.gameObject);

        string name = transObject.name;
        if (name == " ") name = "";
        GUILayout.BeginHorizontal();
        GUILayout.Label("name");
        name = GUILayout.TextField(name);
        GUILayout.EndHorizontal();
        if (name == "") name = " ";
        transObject.name = name;

        if (name == "New Game Object")
        {
            EditorGUILayout.HelpBox("Change Name", MessageType.Warning);
        }

        float radius = transObject.transitionContainerRadius;
        MakeFloatField(ref radius, "radius");
        Vector3 center = transObject.transitionContainerCenter;
        center = EditorGUILayout.Vector3Field("Center", center);
        transObject.transitionThreshold = Mathf.Clamp(transObject.transitionThreshold, 0, 1);

        transObject.showSphere = Toggle(transObject.showSphere, "Show Sphere");

        MakeFloatField(ref transObject.transitionThreshold, "Transition Threshold");

        transObject.transitionContainerRadius = radius;
        transObject.transitionContainerCenter = center;

        Save();
    }

    private void Save()
    {
        GameObject go = Selection.activeGameObject;

        if (GUILayout.Button("Save") && go.name != "NewGameObject")
        {

            TransitionObject data = go.GetComponent<TransitionObject>();

            //Create ModelFolder
            if (!Directory.Exists(modelPath))
                AssetDatabase.CreateFolder("Assets", "Models");

            //Generate prefabPath
            if (data.savePath == "")
            {
                data.savePath = modelPath + "/" + go.name + ".prefab";
            }

            //Save prefab
            if (AssetDatabase.LoadAllAssetsAtPath(data.savePath).Length == 0)
            {
                PrefabUtility.SaveAsPrefabAsset(go, data.savePath);

                GameObject prefab = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath(data.savePath, typeof(GameObject)));

                prefab.transform.position = go.transform.position;
                prefab.transform.rotation = go.transform.rotation;

                Selection.activeGameObject = prefab;
                DestroyImmediate(go);
            }
            else
            {
                PrefabUtility.ApplyPrefabInstance(go, InteractionMode.UserAction);
            }
        }
    }

    private void CreateObject()
    {

        GameObject instanceRealItem = (GameObject)PrefabUtility.InstantiatePrefab(realItem);
        GameObject instanceFakeItem = (GameObject)PrefabUtility.InstantiatePrefab(fakeItem);

        if(instanceRealItem == null || instanceFakeItem == null)
        {
            isWrongGameobjectMessageActive = true;
            return;
        }
        else
        {
            isWrongGameobjectMessageActive = false;
        }

        GameObject go = new GameObject();

        float threshold = curve.Evaluate(Random.Range(0f, 1f));
        TransitionObject transObject = go.AddComponent<TransitionObject>();
        transObject.transitionThreshold = threshold;

        go.transform.position = SceneView.lastActiveSceneView.camera.transform.position +  SceneView.lastActiveSceneView.camera.transform.forward;

        instanceRealItem.transform.SetParent(go.transform, false);
        instanceFakeItem.transform.SetParent(go.transform, false);

        instanceRealItem.transform.localPosition = Vector3.zero;
        instanceFakeItem.transform.localPosition = Vector3.zero;

        transObject.realObject = instanceRealItem;
        transObject.fakeObject = instanceFakeItem;

        Selection.activeGameObject = go;
    }

    private float MakeFloatField(ref float value, string label)
    {
        StringBuilder newName = new StringBuilder(label);
        newName[0] = char.ToUpper(newName[0]);
        for (int i = 1; i < newName.Length; i++)
        {
            if (char.IsUpper(newName[i]))
            {
                newName.Insert(i, ' ');
                i++;
            }
        }
        BeginHorizontal();
        Label(newName.ToString());
        value = EditorGUILayout.FloatField(value);
        EndHorizontal();
        return value;
    }

    bool IsGOPrefab(GameObject go)
    {
        return (PrefabUtility.GetPrefabAssetType(go) == PrefabAssetType.Regular || PrefabUtility.GetPrefabAssetType(go) == PrefabAssetType.Variant);
    }
}

