using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }
    // Plants growing
    private List<PlantOb> plantObs = new List<PlantOb>();
    public void RegisterPlantOb(PlantOb plantOb)
    {
        if(!plantObs.Contains(plantOb))
        {
            plantObs.Add(plantOb);
        }
    }
    public void UnregisterPlantOb(PlantOb plantOb)
    {
        if(plantObs.Contains(plantOb))
        {
            plantObs.Remove(plantOb);
        }
    }
    // Skyboxes for different times of day
    [SerializeField] private Cubemap skybox_Night;
    [SerializeField] private Cubemap skybox_Sunrise;
    [SerializeField] private Cubemap skybox_Day;
    [SerializeField] private Cubemap skybox_Sunset;

    [SerializeField] private Gradient NightToSunrise;
    [SerializeField] private Gradient SunriseToDay;
    [SerializeField] private Gradient DayToSunset;
    [SerializeField] private Gradient SunsetToNight;

    private Light globalLight;
    [SerializeField] private Material skyboxMaterial;
    private int minutes;
    public int Minutes { get{ return minutes; } set{ minutes = value; OnMinuteChanged(value); }}
    private int hours;
    public int Hours { get{ return hours; } set{ hours = value; OnHourChanged(value); }}
    private int days;
    public int Days { get{ return days; } set{ days = value; }}

    private float tempSecond;
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializePersistentObjects();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        InitializePersistentObjects();
        skyboxMaterial = Instantiate(skyboxMaterial);
        RenderSettings.skybox = skyboxMaterial;
    }
    public void Update()
    {
        tempSecond += Time.deltaTime * 10f;
        if(tempSecond >= 1f)
        {
            tempSecond = 0f;
            Minutes++;
        }

        foreach(PlantOb plantOb in plantObs)
        {
            plantOb.CheckPlant(Time.deltaTime);
        }
    }
    private void InitializePersistentObjects()
    {
        globalLight = GameObject.FindGameObjectWithTag("GlobalLight")?.GetComponent<Light>();
        DontDestroyOnLoad(globalLight.gameObject);
    }
    private void OnMinuteChanged(int value)
    {
        // 1440 minutes in a day, 4 phases, each phase is 360/4 degrees
        globalLight.transform.Rotate(Vector3.up, 1f / (1440f / 4f) * 360f, Space.World); 
        if(value >= 60)
        {
            Minutes = 0;
            Hours++;
        }
        if(Hours >= 24)
        {
            Hours = 0;
            Days++;
        }
    }

    private void OnHourChanged(int value)
    {
        if (value == 6)
        {
            StartCoroutine(LerpSkybox(skybox_Night, skybox_Sunrise, 10f));
            StartCoroutine(LerpLight(NightToSunrise, 10f));
        }
        else if (value == 10)
        {
            StartCoroutine(LerpSkybox(skybox_Sunrise, skybox_Day, 10f));
            StartCoroutine(LerpLight(SunriseToDay, 10f));
        }
        else if (value == 18)
        {
            StartCoroutine(LerpSkybox(skybox_Day, skybox_Sunset, 10f));
            StartCoroutine(LerpLight(DayToSunset, 10f));
        }
        else if (value == 22)
        {
            StartCoroutine(LerpSkybox(skybox_Sunset, skybox_Night, 10f));
            StartCoroutine(LerpLight(SunsetToNight, 10f));
        }
    }
    private IEnumerator LerpSkybox(Cubemap from, Cubemap to, float duration)
    {
        skyboxMaterial.SetTexture("_MainTex", from);
        skyboxMaterial.SetTexture("_Tex2", to);
        skyboxMaterial.SetFloat("_Blend", 0f);

        RenderSettings.skybox = skyboxMaterial;

        for (float i = 0; i <= duration; i += Time.deltaTime)
        {
            float blend = Mathf.Clamp01(i / duration);
            skyboxMaterial.SetFloat("_Blend", blend);
            yield return null;
        }

        skyboxMaterial.SetFloat("_Blend", 1f);
    }
    private IEnumerator LerpLight(Gradient gradient, float duration)
    {
        for (float i = 0; i <= duration; i += Time.deltaTime)
        {
            globalLight.color = gradient.Evaluate(i / duration);
            RenderSettings.fogColor = globalLight.color;
            yield return null;
        }
    }
}

