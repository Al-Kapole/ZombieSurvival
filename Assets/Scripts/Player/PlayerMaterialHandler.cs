using UnityEngine;

public class PlayerMaterialHandler : MonoBehaviour
{
    private Material mainMaterial;

    public void SetColor(Color color)
    {
        SkinnedMeshRenderer smr = GetComponentInChildren<SkinnedMeshRenderer>();
        mainMaterial = new Material(smr.sharedMaterial);
        smr.material = mainMaterial;
        mainMaterial.color = color;
    }
}
