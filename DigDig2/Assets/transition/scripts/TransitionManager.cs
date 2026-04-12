using System.Collections.Generic;
using UnityEngine;

struct TransitionCoverData
{
    public GameObject cover;
    public bool isBeingUsed;
}

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager instance { get; private set; }

    [SerializeField] GameObject transitionCover;
    [field: SerializeField] public AnimationCurve transitionAnimation {  get; private set; }
    [field: SerializeField] public float transitionTime { get; private set; }


    List<TransitionCoverData> transitionCovers = new List<TransitionCoverData>();

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }
    public GameObject GetCover(out int listSpot)
    {
        GameObject transitionCover;
        for (int i = 0; i < transitionCovers.Count; i++)
        {
            if (!transitionCovers[i].isBeingUsed)
            {
                transitionCover = transitionCovers[i].cover;
                listSpot = i;
                transitionCover.SetActive(true);
                return transitionCover;
            }
        }

        transitionCover = Instantiate(this.transitionCover);
        
        Material mat = new Material(this.transitionCover.GetComponent<MeshRenderer>().sharedMaterial.shader);
        transitionCover.GetComponent<MeshRenderer>().sharedMaterial = mat;

        TransitionCoverData info = new TransitionCoverData();
        info.cover = transitionCover;
        info.isBeingUsed = true;
        transitionCovers.Add(info);
        listSpot = transitionCovers.Count - 1;
        transitionCover.SetActive(true);
        return transitionCover;
    }

    public void DisableCover(int id)
    {
        TransitionCoverData data = new TransitionCoverData();
        data.isBeingUsed = false;
        data.cover = transitionCovers[id].cover;

        data.cover.SetActive(false);

        transitionCovers[id] = data;
    }
}
