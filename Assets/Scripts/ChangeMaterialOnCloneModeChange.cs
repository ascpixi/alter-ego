using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMaterialOnCloneModeChange : MonoBehaviour
{
    public Material noCloneMaterial;
    public Material cloneMaterial;
    public SpriteRenderer rend;

    private void Update()
    {
        if (CloneBehaviour.cloneExists) {
            rend.material = cloneMaterial;
        } else {
            rend.material = noCloneMaterial;
        }
    }
}
