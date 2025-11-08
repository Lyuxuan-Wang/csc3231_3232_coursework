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
    public HPcontroller _hp;
    [SerializeField] private TextMeshProUGUI _hpNumber, dialog;
    [SerializeField] private PlayerController playerController; 
    private Coroutine dialogCor;
    [Header("Respawn")]
    public Vector3 initPos;
    [SerializeField]private PlayerWeapon weaponManager;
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
        powerUps = new GameObject[20];
    }
    void Start()
    {
        initPos = transform.position;
        Health = maxHealth;
        UpdateHP();
        keyCollected = 0;
        isDead = false;

        EnemyManager[] allEM = FindObjectsOfType<EnemyManager>();
        enemyManagerList.AddRange(allEM);
        eventManager = FindObjectOfType<EventManager>();

        deadMenuButtons = DeadMenu.gameObject.GetComponentsInChildren<Button>(true);

        if (deadMenuButtons.Length >= 2)
        {
            deadMenuButtons[0].onClick.AddListener(() =>
            {
                DeadMenu.gameObject.SetActive(false);
                Time.timeScale = 1;
                ResetPlayer();
            });
            deadMenuButtons[1].onClick.AddListener(() =>
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            });
        }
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
            if (other.gameObject.name == "PowerUp1")
            {
                maxHealth += 200;
                Health = Mathf.Min(Health + 200, maxHealth);
                StartCoroutine(ShowDialog(2f, "Max HP Up!"));
                UpdateHP();
                other.gameObject.SetActive(false);
                powerUps[indexForPowerUps] = other.gameObject;
                indexForPowerUps++;
            }
            if (other.gameObject.name == "PowerUp2")
            {
                weaponManager.magazineSize += 10;
                weaponManager.normalFireCd -= 0.1f;
                if (weaponManager.normalFireCd <= 0.1f) weaponManager.normalFireCd = 0.1f;
                StartCoroutine(ShowDialog(2f, "Weapon Upgrade!"));
                other.gameObject.SetActive(false);
                powerUps[indexForPowerUps] = other.gameObject;
                indexForPowerUps++;
            }
            if (other.gameObject.name == "PowerUp3" && !isPowerUp3)
            {
                isPowerUp3 = true;
                StartCoroutine(ShowDialog(2f, "Damage UP!"));
                other.gameObject.SetActive(false);
                powerUps[indexForPowerUps] = other.gameObject;
                indexForPowerUps++;
            }
        }
        else if (other.CompareTag("hpCapsule"))
        {
            StartCoroutine(ShowDialog(2f, "You got healed"));
            Health = Mathf.Min(Health + 50, maxHealth);
            UpdateHP();
            Destroy(other.gameObject);
        }
    }

    private IEnumerator ShowDialog(float duration, string text)
    {
        Debug.Log("enter Coroutine: " + text);
        if (dialogCor != null) StopCoroutine(dialogCor);
        dialog.text = text;
        yield return new WaitForSecondsRealtime(duration);
        dialog.text = " ";
        dialogCor = null;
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
        StartCoroutine(ResetPlayerCor());
    }
    
    private IEnumerator ResetPlayerCor()
    {
        isResetting = true;
        eventManager.CleanupAllBullets();
        yield return new WaitForFixedUpdate();

        Health = maxHealth;
        UpdateHP();
        isDead = false;
        _hp.enabled = true;
        _hpNumber.enabled = true;
        DeadMenu.gameObject.SetActive(false);
        Time.timeScale = 1;

        transform.position = initPos;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        playerController.ResetSpeed();
        yield return new WaitForEndOfFrame();
        isResetting = false;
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
