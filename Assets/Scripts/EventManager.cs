using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
public class EventManager : MonoBehaviour
{
    public static EventManager instance { get; private set;}
    public Vector3 SharedPlayerPosition;
    public GameObject player;
    private PlayerManager playerManager;
    private PlayerWeapon playerWeapon;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    public TextMeshProUGUI Task, WinMenu;
    private Button winButton;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        playerManager = FindObjectOfType<PlayerManager>();
        playerWeapon = player.GetComponentInChildren<PlayerWeapon>();
        winButton = WinMenu.gameObject.GetComponentInChildren<Button>();

        InitGame();

        winButton.onClick.AddListener(() =>
            {
                StartNewGame();
            });
    }
    void Update()
    {
        if (playerManager.keyCollected == 3)
        {
            Win();
        }
    }
    public void RegisterEnemy(EnemyManager enemy)
    {
        if (!enemyManagerList.Contains(enemy))
        {
            enemyManagerList.Add(enemy);
            Debug.Log($"Registered enemy: {enemy.name}");
        }
    }
    public void OnPlayerDetectedBy(EnemyManager enemy)
    {
        SharedPlayerPosition = enemy.player.transform.position;

        List<EnemyManager> fellows = new List<EnemyManager>(enemyManagerList);
        fellows.Remove(enemy);

        fellows.Sort((a, b) =>
            Vector3.Distance(a.transform.position, SharedPlayerPosition).CompareTo(
            Vector3.Distance(b.transform.position, SharedPlayerPosition)));
        
        int count = Mathf.Min(2, fellows.Count);
        for (int i = 0; i < count; i++)
        {
            fellows[i].ReceiveSignal(SharedPlayerPosition);
        }
    }
    public void UpdateKeyText(int keyCollected)
    {
        Task.text = $"Task:\n\n Key Collected {keyCollected}/3";

        if (keyCollected >= 2) Task.text = "Task:\n\n Defeat the Boss";
        if (keyCollected == 0) Task.text = "Task:\n\n Find a way out";
    }
    public void Win()
    {
        Task.gameObject.SetActive(false);
        playerManager._hp.gameObject.SetActive(false);
        playerWeapon._SpecCd.enabled = false;
        playerWeapon.ammoDisplay.enabled = false;
        playerWeapon.reloadDisplay.enabled = false;

        WinMenu.gameObject.SetActive(true);
        Time.timeScale = 0;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    private void InitGame()
    {
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        
        WinMenu.gameObject.SetActive(false);
        Task.gameObject.SetActive(true);

        playerManager.keyCollected = 0;
        UpdateKeyText(0);
    }
    public void StartNewGame()
    {
        Time.timeScale = 1;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("MainScene");
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        playerManager = FindObjectOfType<PlayerManager>();
        playerWeapon = playerManager.GetComponentInChildren<PlayerWeapon>();

        InitGame();
    }
    public void CleanupAllBullets()
    {
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
        foreach (GameObject bullet in bullets)
        {
            DestroyImmediate(bullet);
        }
    
        GameObject[] specBullets = GameObject.FindGameObjectsWithTag("SpecialBullet");
        foreach (GameObject bullet in specBullets)
        {
            DestroyImmediate(bullet);
        }
    }
}
