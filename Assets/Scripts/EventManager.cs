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
        player = playerManager.gameObject;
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
        //player.GetComponentInChildren<weapon>().gameObject.SetActive(false);
        playerWeapon.ammoDisplay.enabled=false;
        playerWeapon.reloadDisplay.enabled=false;

        WinMenu.gameObject.SetActive(true);
        Time.timeScale = 0;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void StartNewGame()
    {
        /*if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }*/
        
        //player.GetComponentInChildren<weapon>().gameObject.SetActive(true);
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        WinMenu.gameObject.SetActive(false);
        playerWeapon.ammoDisplay.enabled=true;
        playerWeapon.reloadDisplay.enabled=true;
        playerManager.keyCollected = 0;
        playerManager.ResetPowerUps();
        playerManager.ResetPlayer();
        foreach (var enemyManager in enemyManagerList) enemyManager?.ResetEnemy();
    }
}
