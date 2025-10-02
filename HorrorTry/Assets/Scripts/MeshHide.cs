using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshHide : MonoBehaviour
{
    [Header("Materials")]
    public Material opaqueMaterial;
    public Material transparentMaterial;

    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (opaqueMaterial == null)
            opaqueMaterial = rend.material; // fallback
    }

    // Call to make wall transparent
    public void ShowTransparent()
    {
        if (transparentMaterial != null)
            rend.material = transparentMaterial;
    }

    // Call to revert back
    public void ShowOpaque()
    {
        if (opaqueMaterial != null)
            rend.material = opaqueMaterial;
    }
}
