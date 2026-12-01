using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(fileName = "FishPrefabsDatabase", menuName = "Pecera/FishPrefabsDatabase")]
public class FishPrefabs : ScriptableObject
{
    public FishEntry[] arrayPrefabs2D;
    public FishEntry[] arrayPrefabs3D;
    public List<int> fishAmount = new List<int>();

#if UNITY_EDITOR
    private void OnValidate() // Sucede cada vez que se cambia algo en el editor.
    {
        foreach (var entry in arrayPrefabs2D)
        {
            if (entry.prefab != null)
            {
                var spriteRenderer = entry.prefab.GetComponentInChildren<SpriteRenderer>(true);

                if (spriteRenderer != null) entry.previewSprite = spriteRenderer.sprite;
                else { entry.previewSprite = null; }
            } else { entry.previewSprite = null; }
        }

        foreach (var entry in arrayPrefabs3D)
        {
            if(entry.prefab != null)
            {
                //var meshRenderer = entry.prefab.GetComponentInChildren<MeshRenderer>(true);
                var meshFilter = entry.prefab.GetComponentInChildren<MeshFilter>(true);

                if(meshFilter != null) entry.previewMesh = meshFilter.sharedMesh;
                else { entry.previewMesh = null; }
            }
            else { entry.previewMesh = null; }
        }
    }
#endif
}

public enum FISH_DIMENSION
{
    _2D, _3D
}

public enum FISH_TYPE
{
    FISH,
    BIG,
    LITTLE,
}

/// <summary>
/// Clase serializable para los peces 2D.
/// </summary>
[System.Serializable] 
public class FishEntry
{
    public FISH_TYPE label;
    public FISH_DIMENSION dimension;
    public GameObject prefab;
    public Sprite previewSprite;
    public Mesh previewMesh;
}