using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class PlantOb : MonoBehaviour
{
    [SerializeField] private PlantGrowing plantGrowing;

    private int currentStage;
    private float currentTime;
    private GameObject currentPlant;

    void Start()
    {
        TimeManager.Instance.RegisterPlantOb(this);
        currentPlant = Instantiate(plantGrowing.GetPlantPrefab(0), transform.position, Quaternion.identity, transform);
    }

    public void CheckPlant(float deltaTime)
    {
        currentTime += deltaTime;
        if (currentTime >= plantGrowing.timePerStage && currentStage < plantGrowing.MaxStage - 1)
        {
            currentStage++;
            currentTime = 0f;
            currentPlant.gameObject.SetActive(false);
            currentPlant = Instantiate(plantGrowing.GetPlantPrefab(currentStage), transform.position, Quaternion.identity, transform);
            if(currentStage == plantGrowing.MaxStage) TimeManager.Instance.UnregisterPlantOb(this);
        }
    }
}
