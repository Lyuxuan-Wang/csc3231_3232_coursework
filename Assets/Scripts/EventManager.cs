using UnityEngine;
using Unity.AI.Navigation;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class EventManager : MonoBehaviour
{
    public GameObject player;
    private PlayerManager playerManager;
    private WeaponManager weaponManager;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    public TextMeshProUGUI Task,WinMenu;
    public NavMeshSurface navMeshSurface;
    void Start()
    {
        playerManager = FindObjectOfType<PlayerManager>();
        player = playerManager.gameObject;
        weaponManager = player.GetComponentInChildren<WeaponManager>();
        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
        StartNewGame();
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
        Task.enabled=false;
        weaponManager.ammoDisplay.enabled=false;
        weaponManager.reloadDisplay.enabled=false;

        WinMenu.enabled=true;
    }
    public void StartNewGame()
    {
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }
        playerManager.keyCollected = 0;
        playerManager.ResetPlayer();
        weaponManager.ResetWeapon();
        foreach (var enemyManager in enemyManagerList) enemyManager?.ResetEnemy();
    }
}
