using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }
    [Header("Player status")]
    public float Health;
    public float maxHealth = 300f;
    public int keyCollected;
    public bool isPowerUp1 = false, isPowerUp2 = false, isPowerUp3 = false;
    [SerializeField] private HPcontroller _hp;
    [SerializeField] private TextMeshProUGUI _hpNumber;
    [Header("Respawn")]
    public Vector3 initPos;
    [SerializeField]private WeaponManager weaponManager;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    private EventManager eventManager;
    private bool isDead;
    private bool isResetting;
    public TextMeshProUGUI DeadMenu;
    private Button[] deadMenuButtons;
    void Awake()
    {
        Instance = this;
        Health = maxHealth;
        UpdateHP();
    }
    void Start()
    {
        initPos = transform.position;

        weaponManager = GetComponentInChildren<WeaponManager>();
        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
        eventManager = FindObjectOfType<EventManager>();

        deadMenuButtons = DeadMenu.gameObject.GetComponentsInChildren<Button>(true);

        if (deadMenuButtons.Length >= 2)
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
    public void UpdateHP()
    {
        _hp.UpdateHP(maxHealth, Health);
        _hpNumber.text = Health + "/" + maxHealth;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key") && !isDead)
        {
            keyCollected += 1;
            other.gameObject.SetActive(false);
            eventManager?.UpdateKeyText(keyCollected);
        }
        else if (other.CompareTag("PowerUp"))
        {
            if (other.gameObject.name == "PowerUp1" && !isPowerUp1) {
                isPowerUp1 = true;
                maxHealth = 500;
                Health = Mathf.Min(Health+200, maxHealth);
                Debug.Log("Max HP Up!");
                UpdateHP();
                Destroy(other.gameObject);
            }
            if (other.gameObject.name == "PowerUp2" && !isPowerUp2) {
                isPowerUp2 = true;
                weaponManager.magazineSize += 10;
                weaponManager.normalFireCd = 0.4f;
                Debug.Log("Weapon Upgrade!");
                Destroy(other.gameObject);
            }
            if (other.gameObject.name == "PowerUp3" && !isPowerUp3) {
                isPowerUp3 = true;
                Debug.Log("Damage UP!");
                Destroy(other.gameObject);
            }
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
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    
    public void TakeDamage(float damage)
    {
        Health -= damage;
        UpdateHP();
    }

    public void ResetPlayer()
    {
        Debug.Log("Reset Player");
        // dont reset key collections and powerups
        Health = maxHealth;
        UpdateHP();
        isDead = false;
        isResetting = false;
        transform.position = initPos;
        weaponManager.ResetWeapon();
        foreach (var enemyManager in enemyManagerList) enemyManager?.ResetEnemy();
        DeadMenu.gameObject.SetActive(false);
        Time.timeScale = 1;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    public void ResetPowerUps()
    {
        isPowerUp1 = false;
        isPowerUp2 = false;
        isPowerUp3 = false;

        maxHealth = 300;
        weaponManager.magazineSize = 10;
        weaponManager.normalFireCd = 0.7f;
    }
}
