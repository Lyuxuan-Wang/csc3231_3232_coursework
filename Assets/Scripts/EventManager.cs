using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class EventManager : MonoBehaviour
{
    public GameObject player;
    private PlayerManager playerManager;
    private PlayerWeapon playerWeapon;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    public TextMeshProUGUI Task, WinMenu;
    private Button winButton;
    public NavMeshSurface navMeshSurface;
    void Start()
    {
        playerManager = FindObjectOfType<PlayerManager>();
        playerWeapon = player.GetComponentInChildren<PlayerWeapon>();
        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
        winButton = WinMenu.gameObject.GetComponentInChildren<Button>();
        StartNewGame();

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

    public void UpdateKeyText(int keyCollected)
    {
        Task.text = $"Task:\n\n Key Collected {keyCollected}/3";

        if (keyCollected >= 3) Task.text = "Unlock the Main Gate";
    }
    public void Win()
    {
        Task.enabled = false;
        playerManager._hp.gameObject.SetActive(false);
        playerWeapon._SpecCd.enabled = false;
        playerWeapon.ammoDisplay.enabled = false;
        playerWeapon.reloadDisplay.enabled = false;

        WinMenu.gameObject.SetActive(true);
        Time.timeScale = 0;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void StartNewGame()
    {
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        CleanupAllBullets();

        BoxManager[] allBoxes = FindObjectsOfType<BoxManager>();
        foreach (BoxManager box in allBoxes) box.ResetBox();

        ObstacleManager[] allObst = FindObjectsOfType<ObstacleManager>();
        foreach (ObstacleManager obstacle in allObst) obstacle.ResetObstacle();

        WinMenu.gameObject.SetActive(false);

        playerManager.keyCollected = 0;
        playerManager.ResetPowerUps();
        playerManager.ResetPlayer();
        playerWeapon.ResetWeapon();
        foreach (var enemyManager in enemyManagerList) enemyManager?.ResetEnemy();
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
