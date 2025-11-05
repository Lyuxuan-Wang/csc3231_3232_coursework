using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class PlayerManager : MonoBehaviour
{
    [Header("Player status")]
    public float Health;
    public float maxHealth = 300f;
    public int keyCollected;

    [Header("Respawn")]
    public Vector3 initPos;
    [SerializeField]private WeaponManager weaponManager;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    private EventManager eventManager;
    private bool isDead;
    private bool isResetting;
    public TextMeshProUGUI DeadMenu;
    private Button[] deadMenuButtons;
    void Start()
    {
        initPos = transform.position;
        
        weaponManager = GetComponentInChildren<WeaponManager>();
        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
        eventManager = FindObjectOfType<EventManager>();

        deadMenuButtons = DeadMenu.gameObject.GetComponentsInChildren<Button>(true);

        if(deadMenuButtons.Length >= 2)
        {
            deadMenuButtons[0].onClick.AddListener(() => { ResetPlayer(); });
            deadMenuButtons[1].onClick.AddListener(() =>
            {
                eventManager?.StartNewGame();
                Time.timeScale = 1;
            });
        }

        ResetPlayer();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key") && !isDead)
        {
            keyCollected += 1;
            other.gameObject.SetActive(false);
            eventManager?.UpdateKeyText(keyCollected);
        }
    }
    void Update()
    {
        if (Health <= 0 && !isDead && !isResetting)
        {
            isDead = true;
            DeadMenuDis();
        }
    }
    
    void DeadMenuDis()
    {
        DeadMenu.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    
    public void ResetPlayer()
    {
        Debug.Log("Reset Player");
        // dont reset key collections and powerups
        Health = maxHealth;
        isDead = false;
        isResetting = false;
        transform.position = initPos;
        weaponManager.ResetWeapon();
        foreach (var enemyManager in enemyManagerList) enemyManager?.ResetEnemy();
        DeadMenu.gameObject.SetActive(false);
        Time.timeScale = 1;
        
    }
}
