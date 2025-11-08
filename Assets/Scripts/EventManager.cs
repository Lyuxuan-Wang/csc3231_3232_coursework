using UnityEngine;
using Unity.AI.Navigation;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
public class EventManager : MonoBehaviour
{
    public GameObject player;
    private PlayerManager playerManager;
    private PlayerWeapon playerWeapon;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    public TextMeshProUGUI Task, WinMenu;
    private Button winButton;
    void Start()
    {
        playerManager = FindObjectOfType<PlayerManager>();
        playerWeapon = player.GetComponentInChildren<PlayerWeapon>();
        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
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
    public void UpdateKeyText(int keyCollected)
    {
        Task.text = $"Task:\n\n Key Collected {keyCollected}/3";

        if (keyCollected >= 3) Task.text = "Unlock the Main Gate";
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
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
