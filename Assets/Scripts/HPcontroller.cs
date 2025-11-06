using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
public class HPcontroller : MonoBehaviour
{
    [SerializeField] private Image _hp;

    public void UpdateHP(float maxHP, float currentHP)
    {
        _hp.fillAmount = currentHP / maxHP;
    }
}
