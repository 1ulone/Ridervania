using UnityEngine;

public class PlayerHenshin : MonoBehaviour
{   
    [SerializeField] private float cooldownTime = 0.25f;
    [SerializeField] private Animator hitboxAnim;
    [SerializeField] private Form[] forms;
    [SerializeField] private SpriteRenderer iconRenderer;

    private bool canChangeIcon = true;

    private Animator anim;
    private PlayerTerminal t;
    private Rigidbody2D rb;

    private void Start()
    {
        anim = GetComponent<Animator>();
        t = GetComponent<PlayerTerminal>();
        rb = GetComponent<Rigidbody2D>();

        iconRenderer.enabled = false;
        canChangeIcon = true;
        // t.formIndex = 0;
        // t.currentForm = baseForm.tag;
        //
        // PlayerUI.instances.UpdateFormUI(baseForm.icon);
    }

    public void HenshinSFX()
        => Audio.instances.PlaySFX("henshin");

    public void SwipeSFX()
        => Audio.instances.PlaySFX("dash");

    public void AuraSFX()
        => Audio.instances.PlaySFX("warp");

    private void Update()
    {
        if (Time.timeScale == 0)
            return;

        if (t.onJump)
            return;

        if (t.onWallJump)
            return;

        if (PlayerTerminal.firstFormSlot == null)
            return;

        if (t.input.skill.WasPressedThisFrame() && t.readyForm.tag != t.baseForm.tag)
        {
            string prevForm = t.currentForm.tag;
            Form nf = t.currentForm.tag == t.readyForm.tag ? t.baseForm : t.readyForm;
            anim.runtimeAnimatorController = nf.animController;
            hitboxAnim.runtimeAnimatorController = nf.hitboxAnimController;

            if (nf.tag != "white")
            { 
                t.onHenshin = true; 
                rb.constraints = RigidbodyConstraints2D.FreezeAll;
                PlayerUI.instances.UpdateSelectedFormUI(nf.tag == PlayerTerminal.firstFormSlot.tag ? 0 : 1);
                if (prevForm != "white")
                {
                    anim.SetTrigger("switch");
                    Audio.instances.PlaySFX("henshin");
                }
            }
            else 
            {
                DeHenshinEffect();
            }

            t.currentForm = nf;
            t.stats = nf.statsData;

            if (t.onWater)
                t.trigger.AddWaterModifier();

            t.defaultMovementSpeed = t.stats.movementSpeed;
            // PlayerUI.instances.UpdateFormUI(t.currentForm == "base" ? baseForm.icon : forms[t.formIndex].icon);
        }
        
        if (!canChangeIcon)
            return;

        if (PlayerTerminal.firstFormSlot == null || PlayerTerminal.secondFormSlot == null)
            return;

        if (t.input.toggleRight.WasPressedThisFrame())
        {
            canChangeIcon = false;
            iconRenderer.enabled = true;

            t.readyForm = t.readyForm.tag == PlayerTerminal.firstFormSlot.tag ? PlayerTerminal.secondFormSlot : PlayerTerminal.firstFormSlot;
            
            // t.formIndex++;
            //
            // if (t.formIndex > forms.Length-1)
            //     t.formIndex = 0;
            // iconRenderer.sprite = forms[t.formIndex].icon;

            iconRenderer.sprite = t.readyForm.icon;
            Invoke("toggleCooldown", cooldownTime);
        }

        if (t.input.toggleLeft.WasPressedThisFrame())
        {
            canChangeIcon = false;
            iconRenderer.enabled = true;

            t.readyForm = t.readyForm.tag == PlayerTerminal.firstFormSlot.tag ? PlayerTerminal.secondFormSlot : PlayerTerminal.firstFormSlot;

            // t.formIndex--;
            //
            // if (t.formIndex < 0)
            //     t.formIndex = forms.Length-1;
            // iconRenderer.sprite = forms[t.formIndex].icon;

            iconRenderer.sprite = t.readyForm.icon;
            Invoke("toggleCooldown", cooldownTime);
        }
    }

    private void toggleCooldown()
    { 
        canChangeIcon = true;
        iconRenderer.enabled = false;
    }

    public void onEndHenshin()
    { 
        t.onHenshin = false;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void DeHenshinEffect(bool justEffect = true)
    {
        if (t.currentForm.tag == "white")
            return;

        ParticleSystem henshinOffEff = Pool.instances.CreateObject("henshinoff", transform.position, Vector3.zero).GetComponent<ParticleSystem>();
        var ps = henshinOffEff.main;
        ps.startColor = t.hexColors[t.currentForm.tag];
        henshinOffEff.Play();
        PlayerUI.instances.ResetSelectedFormUI();

        if (justEffect)
            return;

        anim.runtimeAnimatorController = t.baseForm.animController;
        hitboxAnim.runtimeAnimatorController = t.baseForm.hitboxAnimController;

        t.currentForm = t.baseForm;
        t.stats = t.currentForm.statsData;

        if (t.onWater)
            t.trigger.AddWaterModifier();

        t.defaultMovementSpeed = t.stats.movementSpeed;
    }
}

[System.Serializable]
public class Form 
{
    public string tag;
    public Sprite icon;
    public RuntimeAnimatorController animController;
    public RuntimeAnimatorController hitboxAnimController;
    public PlayerStatsData statsData;
}
