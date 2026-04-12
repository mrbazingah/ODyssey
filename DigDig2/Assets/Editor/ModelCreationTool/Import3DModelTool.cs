using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Import3DModelTool : EditorWindow
{
    [MenuItem("Tools/3DImport")]

    public static void Open()
    {
        EditorWindow.GetWindow(typeof(Import3DModelTool));
    }

    [SerializeField] public GameObject mesh;
    public Texture[] cuteTexture;
    public Texture[] realTexture;
    bool useOneTexture;

    [SerializeField] public Shader shader;
    [SerializeField] public bool setSize;

    float testValue;

    public Vector2 scrollpos;

    //Material Settings
    public float noiseStrength = 0.003f;
    public float noiseSpeed = 0.08f;
    public float noiseScale = 8.3f;
    public float screenPosNoiseScale = 16;
    public float flatThreshold = 0.3f;

    public float emissionStrenght = 8f;
    public float colorChangeSpeed = 50f;
    public float emissionThreshold = 0.5f;
    public float colorLayerSize = 350;
    public Color baseColor = Color.red;
    public float colorthreshold = 0.3f;

    public bool isShowingReal;
    public bool useCustomNoiseScale;

    public bool advancedSettingsEnabled;
    bool isMatEditorOpen;
    SerializedObject obj;
    public GameObject lastSelected;

    const string modelPath = "Assets/Models";
    const string matPath = "Assets/Models/Materials";

    private void OnGUI()
    {

        obj = new SerializedObject(this);


        if (GUILayout.Button("Advanced"))
        {
            advancedSettingsEnabled = !advancedSettingsEnabled;
        }
        if (advancedSettingsEnabled)
        {
            ShowAdvancedSettings();
        }


        if(!EditorApplication.isPlaying)
        {
            isShowingReal = GUILayout.Toggle(isShowingReal, "showReal");

            Shader.SetGlobalFloat("_High", isShowingReal ? 0 : 1);
        }

        if (Selection.activeGameObject != null && Selection.activeGameObject.GetComponent<ImportToolObject>() != null)
        {
            if (Selection.activeGameObject != lastSelected)
            {
                GameObject go = Selection.activeGameObject;
                Material[] mats = go.GetComponentInChildren<MeshRenderer>().sharedMaterials;
                int length = mats.Length;
                realTexture = new Texture[length];
                cuteTexture = new Texture[length];
                useCustomNoiseScale = mats[0].GetFloat("_Use_Custom_Scale") == 1.1f ? true : false;

                for (int i = 0; i < length; i++)
                {
                    if (mats[i] == null || shader != mats[i].shader) continue;
                    realTexture[i] = mats[i].GetTexture("_NormalTexture");
                    cuteTexture[i] = mats[i].GetTexture("_Kawaii_Texture");
                }
            }
            DrawSettings();
        }
        else
        {
            EditorGUILayout.PropertyField(obj.FindProperty("mesh"));

            if (mesh == null)
            {
                EditorGUILayout.HelpBox("Add Mesh", MessageType.Info);
            }
            else
            {
                if (GUILayout.Button("CreateObject"))
                {
                    CreateObject();
                }
            }
        }

        if (GUILayout.Button("Edit Material"))
        {
            isMatEditorOpen = !isMatEditorOpen;


        }
        if (isMatEditorOpen)
        {
            EditMaterial();
        }

        lastSelected = Selection.activeGameObject;

        obj.ApplyModifiedProperties();

    }

    private void EditMaterial()
    {
        MakeFloatField(ref noiseStrength, nameof(noiseStrength));
        MakeFloatField(ref noiseSpeed, nameof(noiseSpeed));
        MakeFloatField(ref noiseScale, nameof(noiseScale));
        MakeFloatField(ref flatThreshold, nameof(flatThreshold));
        MakeFloatField(ref screenPosNoiseScale, nameof(screenPosNoiseScale));
        GUILayout.Space(20);
        MakeFloatField(ref emissionStrenght, nameof(emissionStrenght));
        MakeFloatField(ref colorChangeSpeed, nameof(colorChangeSpeed));
        MakeFloatField(ref emissionThreshold, nameof(emissionThreshold));
        MakeFloatField(ref colorLayerSize, nameof(colorLayerSize));
        MakeColorField(ref baseColor, nameof(baseColor));
        MakeFloatField(ref colorthreshold, nameof(colorthreshold));

        string[] GUIDs = AssetDatabase.FindAssets("* t:Material", new[] { matPath });
        List<Material> materials = new List<Material>();
        foreach (string GUID in GUIDs)
        {
            materials.Add((Material)AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(GUID), typeof(Material)));
        }


        foreach (Material mat in materials)
        {
            
            SetMaterialProperties(mat);
        }
    }

    private void SetMaterialProperties(Material mat)
    {
        mat.SetFloat("_Noise_Speed", noiseSpeed);

        if (mat.GetFloat("_Use_Custom_Scale") == 0)
        {
            mat.SetFloat("_Noise_Strength", noiseStrength);
            mat.SetFloat("_Noise_Scale", noiseScale);
        }
        mat.SetFloat("_Flat_Thershold", flatThreshold);
        mat.SetFloat("_Screen_Pos_Noise_Scale", screenPosNoiseScale);

        mat.SetFloat("_EmmisionStrencht", emissionStrenght);
        mat.SetFloat("_color_change_speed", colorChangeSpeed);
        mat.SetFloat("_Emmision_Mask_low", emissionThreshold);
        mat.SetFloat("_Kawaii_Strenght", colorLayerSize);
        mat.SetColor("_Psycadelic_Color", baseColor);
        mat.SetFloat("_Color_Mask", colorthreshold);
    }

    private float MakeFloatField(ref float value, string name)
    {
        StringBuilder newName = new StringBuilder(name);
        newName[0] = char.ToUpper(newName[0]);
        for (int i = 1; i < newName.Length; i++)
        {

            if (char.IsUpper(newName[i]))
            {
                newName.Insert(i, ' ');
                i++;
            }
        }
        GUILayout.BeginHorizontal();
        GUILayout.Label(newName.ToString());
        value = EditorGUILayout.FloatField(value);
        GUILayout.EndHorizontal();
        return value;
    }

    private void MakeColorField(ref Color value, string name)
    {
        StringBuilder newName = new StringBuilder(name);
        newName[0] = char.ToUpper(newName[0]);
        for (int i = 1; i < newName.Length; i++)
        {

            if (char.IsUpper(newName[i]))
            {
                newName.Insert(i, ' ');
                i++;
            }
        }
        GUILayout.BeginHorizontal();
        GUILayout.Label(newName.ToString());
        value = EditorGUILayout.ColorField(value);
        GUILayout.EndHorizontal();
    }

    private void DrawSettings()
    {
        GameObject go = Selection.activeGameObject;

        PrefabUtility.RecordPrefabInstancePropertyModifications(go);


        

        string name = go.name;
        if (name == " ") name = "";
        GUILayout.BeginHorizontal();
        GUILayout.Label("name");
        name = GUILayout.TextField(name);
        GUILayout.EndHorizontal();
        if (name == "") name = " ";
        go.name = name;

        if(name == "New Game Object")
        {
            EditorGUILayout.HelpBox("Change Name", MessageType.Warning);
        }

        Material[] mats = go.GetComponentInChildren<MeshRenderer>().sharedMaterials;
        ImportToolObject importObject = go.GetComponent<ImportToolObject>();

        Vector3 scale = Vector3.one;
        GameObject meshObject = go.GetComponentInChildren<MeshRenderer>().gameObject;
        bool stop = meshObject.GetComponent<ImportToolObject>() != null;

        Transform currentObject = meshObject.transform;
        do
        {
            scale.x /= currentObject.localScale.x;
            scale.y /= currentObject.localScale.y;
            scale.z /= currentObject.localScale.z;

            stop = currentObject.GetComponent<ImportToolObject>() != null;

            currentObject = currentObject.parent;
        }
        while (!stop);
        
        float intensity = mats[0].GetFloat("_Noise_Strength");
        float noiseScale = mats[0].GetFloat("_Noise_Scale");

        useCustomNoiseScale = GUILayout.Toggle(useCustomNoiseScale, "Use custom Noise Scale");

        if (useCustomNoiseScale)
        {
            MakeFloatField(ref intensity, "Bulge Strength");
            MakeFloatField(ref noiseScale, "Noise Scale");
        }

        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].shader != shader)
                break;

            mats[i].SetVector("_ObjectScale", scale);

            if (useCustomNoiseScale)
            {
                mats[i].SetFloat("_Noise_Scale", noiseScale);
                mats[i].SetFloat("_Noise_Strength", intensity);
                mats[i].SetFloat("_Use_Custom_Scale", 1.1f);
            }
            else
            {
                mats[i].SetFloat("_Use_Custom_Scale", 0.0f);
            }


        }

        GUILayout.BeginHorizontal();
        GUILayout.Label("Use One Texture");
        useOneTexture = EditorGUILayout.Toggle(useOneTexture);
        GUILayout.EndHorizontal();


        EditorGUILayout.PropertyField(obj.FindProperty("realTexture"));
        if (!useOneTexture)
        {
            EditorGUILayout.PropertyField(obj.FindProperty("cuteTexture"));
        }
        for (int i = 0; i < mats.Length; i++)
        {
            if (mats[i].shader == shader)
            {
                mats[i].SetTexture("_NormalTexture", realTexture[i]);
                mats[i].SetTexture("_Kawaii_Texture", useOneTexture ? realTexture[i] : cuteTexture[i]);
            }
        }

        if (GUILayout.Button("Save") && go.name != "NewGameObject")
        {
            ImportToolObject data = go.GetComponent<ImportToolObject>();

            //Create ModelFolder
            if (!Directory.Exists(modelPath))
                AssetDatabase.CreateFolder("Assets", "Models");
            //Create MaterialFolder
            if (!Directory.Exists(matPath))
                AssetDatabase.CreateFolder(modelPath, "Materials");

            //Generate prefabPath
            if (data.savePath == "")
            {
                data.savePath = modelPath + "/" + go.name + ".prefab";
            }

            //Generate materialPath and Folder
            if (data.savePathMaterial == "")
            {
                data.savePathMaterial = matPath + "/" + go.name + "/";
                AssetDatabase.CreateFolder(matPath, go.name);
            }
            //save materials
            for (int i = 0; i < mats.Length; ++i)
            {
                //Save material
                if (!AssetDatabase.Contains(mats[i]))
                {
                    AssetDatabase.CreateAsset(mats[i], data.savePathMaterial + go.name + " " + i.ToString() + ".mat");
                }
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

    private void ShowAdvancedSettings()
    {
        EditorGUILayout.PropertyField(obj.FindProperty("shader"));
        GUILayout.BeginHorizontal();
        GUILayout.Label("Apply Maya size");
        setSize = EditorGUILayout.Toggle(setSize);
        GUILayout.EndHorizontal();

        EditorGUILayout.Space();
    }

    private void CreateObject()
    {
        GameObject go = Instantiate(mesh);
        /*
        go.AddComponent<MeshFilter>().mesh = mesh.GetComponentInChildren<MeshFilter>().sharedMesh;

        MeshRenderer renderer = go.AddComponent<MeshRenderer>();*/
        MeshRenderer renderer = go.GetComponentInChildren<MeshRenderer>();
        int materialCount = mesh.GetComponentInChildren<MeshRenderer>().sharedMaterials.Length;

        List<Material> mats = new List<Material>();

        for (int i = 0; i < materialCount; i++)
        {
            Material mat = new Material(shader);
            SetMaterialProperties(mat);
            if (setSize)
            {
                mat.SetFloat("_Noise_Strength", mat.GetFloat("_Noise_Strength") * 0.01f);
            }
            mats.Add(mat);
        }
        renderer.SetSharedMaterials(mats);
        go.AddComponent<ImportToolObject>();

        go.transform.localScale *= (setSize ? 100 : 1);

        Selection.activeGameObject = go;
    }
}
