using UnityEngine;
using System.Collections.Generic;

public enum CubeType
    {
        Dirt,
        Grass,
        Stone,
        Iron,
        Gold,
        Wood
    }

public class CubeTypeManager : MonoBehaviour
{
    public CubeType type = CubeType.Stone;
    MeshRenderer meshRenderer;
    MeshFilter meshFilter;
    public Material dirtMaterial;
    public Material grassMaterialSides;
    public Material grassMaterialTop;
    public Material grassMaterialBottom;
    public Material stoneMaterial;
    public Material ironMaterial;
    public Material goldMaterial;
    public Material woodMaterial;
    public Mesh topAndBottomCubeMesh;
    public Mesh oneTextureCubeMesh;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshFilter = GetComponent<MeshFilter>();
    }

    void Start()
    {
        setCubeType(type);
    }

    // Update is called once per frame
    public void setCubeType(CubeType _type)
    {
        type = _type;
        List<Material> materials = new List<Material>();
        switch (type)
        {
            case CubeType.Dirt:
                meshFilter.mesh = oneTextureCubeMesh;
                materials.Add(dirtMaterial);
                break;
            case CubeType.Grass:
                meshFilter.mesh = topAndBottomCubeMesh;
                materials.Add(grassMaterialSides);
                materials.Add(grassMaterialTop);
                materials.Add(grassMaterialBottom);
                break;
            case CubeType.Stone:
                meshFilter.mesh = oneTextureCubeMesh;
                materials.Add(stoneMaterial);
                break;
            case CubeType.Iron:
                meshFilter.mesh = oneTextureCubeMesh;
                materials.Add(ironMaterial);
                break;
            case CubeType.Gold:
                meshFilter.mesh = oneTextureCubeMesh;
                materials.Add(goldMaterial);
                break;
            case CubeType.Wood:
                meshFilter.mesh = oneTextureCubeMesh;
                materials.Add(woodMaterial);
                break;
        }
        
        
        // if (!meshRenderer)
        // {
        //     meshRenderer = GetComponent<MeshRenderer>();
        // }
        meshRenderer.SetMaterials(materials);
    }
}
