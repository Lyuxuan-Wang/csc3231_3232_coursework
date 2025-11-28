using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PlantGrowing", menuName = "Scriptable Objects/PlantGrowing")]
public class PlantGrowing : ScriptableObject
{
    public string plantName;
    public List<GameObject> plantPrefabs;
    public float timePerStage = 10f;
    public int MaxStage {get { return plantPrefabs.Count; } }

    public GameObject GetPlantPrefab(int stage)
    {
        if (stage < 0 || stage >= plantPrefabs.Count)
        {
            Debug.LogError("Stage out of range");
            return null;
        }
        return plantPrefabs[stage];
    }
}
