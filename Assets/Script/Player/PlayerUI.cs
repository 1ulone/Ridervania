using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI instances;

    [SerializeField] private Sprite[] numSprites;
    [SerializeField] private Sprite[] healthSprites;

    [SerializeField] private Image formIcon;
    [SerializeField] private Image[] energyNum;
    [SerializeField] private Image[] health;

    private const int maxHP = 12;
    private int c;
    private bool testcooldown = false;

    private void Awake()
    {
        instances = this;
    }

    // private void Update() 
    // {
    //     if (InputManager.instance.attack.WasPressedThisFrame())
    //     {
    //         if (testcooldown)
    //             return;
    //
    //         testcooldown = true;
    //         UpdateEnergyUI(c);
    //
    //         // testhp += 3;
    //         // UpdateHealthUI(testhp, false);
    //         Invoke("ResetCooldown", 0.15f);
    //     }
    // }
    //
    // private void ResetCooldown()
    //     => testcooldown = false;

    public void UpdateFormUI(Sprite spr)
    {
        formIcon.sprite = spr;
    }

    public void UpdateHealthUI(int hp, bool damage = true)
    {
        if (damage)
        {
            if (hp <= 0)
                hp = 0;

            for (int i = health.Length-1; i >= hp; i--)
                health[i].sprite = healthSprites[1];
        } else 
        if (!damage)
        {
            if (hp > maxHP)
                hp = 12;

            for (int i = 0; i < hp; i++)
            {
                health[i].sprite = healthSprites[0];
            }
        }
    }

    public void UpdateEnergyUI(int num)
    {
        energyNum[0].sprite = numSprites[num/100];
        energyNum[1].sprite = numSprites[(num/10)%10];
        energyNum[2].sprite = numSprites[num%10];

        if (num > 99)
            return;
        
        energyNum[0].sprite = numSprites[0];
        energyNum[1].sprite = numSprites[num/10];
        energyNum[2].sprite = numSprites[num%10];

        if (num > 9)
            return;

        energyNum[0].sprite = numSprites[0];
        energyNum[1].sprite = numSprites[0];
        energyNum[2].sprite = numSprites[num];
    }
}
