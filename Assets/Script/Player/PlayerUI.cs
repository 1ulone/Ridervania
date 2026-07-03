using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI instances;

    [SerializeField] private Sprite[] numSprites;
    [SerializeField] private Sprite[] healthSprites;

    [SerializeField] private Image[] formIcon;
    [SerializeField] private Image[] selectedForm;

    [SerializeField] private Image[] energyNum;
    [SerializeField] private Image[] health;

    [SerializeField] private GameObject bubbleParent;
    [SerializeField] private Image[] airBubble;

    private const int maxHP = 12;
    private int c;

    private Form formToGet;
    private bool choosingForm = false;
    private bool onMoveChoose = false;
    private bool onBlink = false;
    private int currentIndex = -1;

    private float breathTime;
    private int breathIndex;

    private void Awake()
    {
        instances = this;
        bubbleParent.SetActive(false);
    }

    private void Update()
    {
        if (bubbleParent.activeSelf && breathIndex >= 0)
        {
            breathTime += Time.deltaTime;
            if (breathTime >= 2.0f)
            {
                breathTime = 0.0f;
                airBubble[breathIndex].enabled = false;
                breathIndex--;
            }
        }

        if (breathIndex < 0)
            DeactivateAirBubbleUI();

        if (!choosingForm)
            return;

        if (!onBlink)
            StartCoroutine(BlinkSprite());

        float dir = InputManager.instance.wasd.ReadValue<Vector2>().x;
        if (dir != 0 && !onMoveChoose)
            StartCoroutine(MoveChooseCursor());

        if (InputManager.instance.jump.WasPressedThisFrame())
        {
            PlayerTerminal.ReplaceForm(currentIndex, formToGet);
            UpdateSlotFormUI(currentIndex, formToGet.icon);
            choosingForm = false;
            onBlink = false;
            selectedForm[0].enabled = true;
            selectedForm[1].enabled = true;
            Time.timeScale = 1.0f;
            Dialog.instances.ExitDialog();
        }
    }

    private IEnumerator BlinkSprite() 
    {
        onBlink = true;

        formIcon[currentIndex].enabled = false;
        yield return new WaitForSecondsRealtime(0.2f);

        formIcon[currentIndex].enabled = true;
        yield return new WaitForSecondsRealtime(0.2f);

        onBlink = false;
    }

    private IEnumerator MoveChooseCursor()
    {
        currentIndex = currentIndex == 0 ? 1 : 0;
        formIcon[0].enabled = true;
        formIcon[1].enabled = true;
        onMoveChoose = true;

        yield return new WaitForSecondsRealtime(0.1f);
        onMoveChoose = false;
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

    public void UpdateTimeUI(int num)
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

    public void UpdateSlotFormUI(int slot, Sprite icon)
    {
        formIcon[slot].sprite = icon;
    }

    public void UpdateSelectedFormUI(int slot)
    {
        ResetSelectedFormUI();
        selectedForm[slot].color = Color.black;
    }

    public void ResetSelectedFormUI()
    {
        selectedForm[0].color = Color.white;
        selectedForm[1].color = Color.white;
    }

    public void ChooseDiscardForm(Form newForm) 
    {
        currentIndex = 0;
        Time.timeScale = 0;
        formToGet = newForm;
        onMoveChoose = false;

        StartCoroutine(Dialog.instances.useDialogBox("Which form would you like to discard, use [wasd] to move , then [spacebar] to confirm the form you want to switch out", onEndEvent: ()=> {
            choosingForm = true;
        }));
    }

    public void ActivateAirBubbleUI()
    {
        bubbleParent.SetActive(true);
        foreach(Image ib in airBubble)
            ib.enabled = true;

        breathTime = 0;
        breathIndex = airBubble.Length-1;
    }

    public void DeactivateAirBubbleUI()
    {
        bubbleParent.SetActive(false);
        foreach(Image ib in airBubble)
            ib.enabled = true;
    }
}
