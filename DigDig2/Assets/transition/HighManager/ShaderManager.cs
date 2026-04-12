using UnityEngine;
using System.Collections.Generic;

public class ShaderManager : MonoBehaviour
{
    static ShaderManager instance;

    [SerializeField] AnimationCurve bulge;
    [SerializeField] AnimationCurve color;
    [SerializeField] AnimationCurve texture;

    [SerializeField] List<Material> Materials = new List<Material>();

    private void Awake()
    {
        if(instance == null) instance = this;
        else Destroy(this);
    }

    public static void AddMaterial(Material mat)
    {
        instance.Materials.Add(mat);

    }

    private void Update()
    { 
        foreach(var mat in Materials)
        {
            mat.SetFloat("_Bulge", bulge.Evaluate(HighManager.high));
            mat.SetFloat("_Color", color.Evaluate(HighManager.high));
            mat.SetFloat("_Texture", texture.Evaluate(HighManager.high));
        }   
    }
}
