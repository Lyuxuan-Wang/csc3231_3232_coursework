using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }
    [Header("Player status")]
    public float Health;
    public float maxHealth = 300f;
    public int keyCollected;
    public bool isPowerUp3 = false;
    private GameObject[] powerUps;
    private int indexForPowerUps=0;
    public Image _hp;
    [SerializeField] private TextMeshProUGUI _hpNumber, dialog;
    [SerializeField] private PlayerController playerController; 
    [Header("Respawn")]
    public Vector3 initPos;
    [SerializeField]private PlayerWeapon weaponManager;
    private List<EnemyManager> enemyManagerList = new List<EnemyManager>();
    private EventManager eventManager;
    private bool isDead;
    private bool isResetting;
    public TextMeshProUGUI DeadMenu;
    private Button deadMenuButtons;
    public GameObject healingEffect;
    public 
    void Awake()
    {
        Instance = this;
        Health = maxHealth;
        UpdateHP(Health, maxHealth);
        powerUps = new GameObject[20];
    }
    void Start()
    {
        initPos = transform.position;
        Health = maxHealth;
        UpdateHP(Health, maxHealth);
        keyCollected = 0;
        isDead = false;

        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
        eventManager = FindObjectOfType<EventManager>();

        deadMenuButtons = DeadMenu.gameObject.GetComponentInChildren<Button>(true);

        if (deadMenuButtons != null)
        {
            deadMenuButtons.onClick.AddListener(() =>
            {
                DeadMenu.gameObject.SetActive(false);
                Time.timeScale = 1;
                ResetPlayer();
            });
        }
    }
    public void UpdateHP(float Health, float maxHealth)
    {
        _hp.fillAmount = Health / maxHealth;
        _hpNumber.text = Health + "/" + maxHealth;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key") && !isDead)
        {
            keyCollected += 1;
            DialogueManager.Instance.ShowDialog(2f, "Key Collected!");
            other.gameObject.SetActive(false);
            eventManager?.UpdateKeyText(keyCollected);
        }
        else if (other.CompareTag("PowerUp"))
        {
            if (other.gameObject.name == "PowerUp1")
            {
                maxHealth += 200;
                Health = Mathf.Min(Health + 200, maxHealth);
                DialogueManager.Instance.ShowDialog(2f, "Max HP Up!");
                UpdateHP(Health, maxHealth);
                other.gameObject.SetActive(false);
                powerUps[indexForPowerUps] = other.gameObject;
                indexForPowerUps++;
            }
            if (other.gameObject.name == "PowerUp2")
            {
                weaponManager.magazineSize += 10;
                weaponManager.normalFireCd -= 0.1f;
                if (weaponManager.normalFireCd <= 0.1f) weaponManager.normalFireCd = 0.1f;
                DialogueManager.Instance.ShowDialog(2f, "Weapon Upgrade!");
                other.gameObject.SetActive(false);
                powerUps[indexForPowerUps] = other.gameObject;
                indexForPowerUps++;
            }
            if (other.gameObject.name == "PowerUp3" && !isPowerUp3)
            {
                isPowerUp3 = true;
                DialogueManager.Instance.ShowDialog(2f, "Damage UP!");
                other.gameObject.SetActive(false);
                powerUps[indexForPowerUps] = other.gameObject;
                indexForPowerUps++;
            }
        }
        else if (other.CompareTag("hpCapsule"))
        {
            DialogueManager.Instance.ShowDialog(2f, "HP + 50");
            GameObject healingEffectObj = Instantiate(healingEffect, other.transform.position, Quaternion.identity);
            ParticleSystem ps = healingEffectObj.GetComponent<ParticleSystem>();
            ps.Play();
            Destroy(healingEffectObj, ps.main.duration);

            Health = Mathf.Min(Health + 50, maxHealth);
            UpdateHP(Health, maxHealth);
            if(other.name == "wild_hp") other.gameObject.SetActive(false);
            else Destroy(other.gameObject);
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
        UpdateHP(Health, maxHealth);
    }

    public void ResetPlayer()
    {
        Debug.Log("Reset Player");
        Time.timeScale = 1;
        isDead = false;
        StartCoroutine(ResetPlayerCor());
    }
    
    private IEnumerator ResetPlayerCor()
    {
        isResetting = true;
        eventManager.CleanupAllBullets();

        Health = maxHealth;
        UpdateHP(Health, maxHealth);
        isDead = false;

        // Enable HP UI
        _hp.enabled = true;
        _hpNumber.enabled = true;
        DeadMenu.gameObject.SetActive(false);

        transform.position = initPos;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        playerController.ResetSpeed();
        yield return null; // wait a frame
        isResetting = false;
        Debug.Log("Player Reset Completed");
    }

    public void ResetPowerUps()
    {
        isPowerUp3 = false;
        maxHealth = 300;
        weaponManager.magazineSize = 10;
        weaponManager.normalFireCd = 0.7f;

        indexForPowerUps = 0;
        if (powerUps != null)
        {
            foreach (GameObject powerUp in powerUps)
            {
                if(powerUp != null) powerUp.SetActive(true);
            }
        }
    }
}
