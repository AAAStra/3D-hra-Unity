using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public bool HasFullHP => curHp == maxHP;
    [SerializeField] private float maxHP;
    [SerializeField] private Image hpBar;

    public bool HasFullHunger => curHunger == maxHunger;
    [Space]
    [SerializeField] private float maxHunger;
    [SerializeField] private float hungerLostPerSec;
    [SerializeField] private Image hungerBar;

    [Space]
    [SerializeField] private int startMoney;
    [SerializeField] private TMP_Text moneyTMP;

    private float curHp;
    private float curHunger;

    public int CurMoney => curMoney;
    private int curMoney;
    void Start()
    {
        curHp = maxHP;
        hpBar.fillAmount = curHp / maxHP;

        curHunger = maxHunger;
        hungerBar.fillAmount = curHunger / maxHunger;

        curMoney = startMoney;
        moneyTMP.text = curMoney.ToString();
    }

    public void TakeDamage(float dmg)
    {
        curHp -= dmg;

        if (curHp > maxHP)
            curHp = maxHP;

        hpBar.fillAmount = curHp / maxHP;

        if (curHp <= 0)
        {
            Die();
        }
    }

    public void GetHungry(float hunger)
    {
        curHunger -= hunger;

        if (curHunger > maxHunger)
            curHunger = maxHunger;

        hungerBar.fillAmount = curHunger / maxHunger;

        if (curHunger <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddMoney(int amount)
    {
        curMoney += amount;
        moneyTMP.text = curMoney.ToString();
    }


    void Update()
    {
        GetHungry(hungerLostPerSec * Time.deltaTime);
    }
}
