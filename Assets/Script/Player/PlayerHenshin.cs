using UnityEngine;

public class PlayerHenshin : MonoBehaviour
{
    [SerializeField] private float cooldownTime = 0.25f;
    [SerializeField] private Animator hitboxAnim;
    [SerializeField] private Form baseForm;
    [SerializeField] private Form[] forms;
    [SerializeField] private SpriteRenderer iconRenderer;

    private bool canChangeIcon = true;

    private Animator anim;
    private PlayerTerminal t;

    private void Start()
    {
        anim = GetComponent<Animator>();
        t = GetComponent<PlayerTerminal>();

        iconRenderer.enabled = false;
        canChangeIcon = true;
        t.formIndex = 0;
        t.currentForm = baseForm.tag;
    }

    private void Update()
    {
        if (t.onJump)
            return;

        if (t.onWallJump)
            return;

        if (t.input.skill.WasPressedThisFrame())
        {
            Form nf = t.currentForm == forms[t.formIndex].tag ? baseForm : forms[t.formIndex];
            if (nf.tag != "base")
            { 
                t.onHenshin = true; 
            }
            else 
            {
                ParticleSystem henshinOffEff = Pool.instances.CreateObject("henshinoff", transform.position, Vector3.zero).GetComponent<ParticleSystem>();
                if (ColorUtility.TryParseHtmlString(t.hexColors[t.formIndex], out Color nc))
                {
                    var ps = henshinOffEff.main;
                    ps.startColor = nc;
                }
                henshinOffEff.Play();
            }
            anim.runtimeAnimatorController = nf.animController;
            hitboxAnim.runtimeAnimatorController = nf.hitboxAnimController;

            if (t.currentForm != "base")
                anim.SetTrigger("switch");

            t.currentForm = nf.tag;
            t.stats = nf.statsData;
            t.defaultMovementSpeed = t.stats.movementSpeed;

            if (t.onWater)
                t.trigger.AddWaterModifier();
        }
        
        if (!canChangeIcon)
            return;

        if (t.input.toggleRight.WasPressedThisFrame())
        {
            canChangeIcon = false;
            iconRenderer.enabled = true;
            t.formIndex++;
            
            if (t.formIndex > forms.Length-1)
                t.formIndex = 0;
            iconRenderer.sprite = forms[t.formIndex].icon;

            Invoke("toggleCooldown", cooldownTime);
        }

        if (t.input.toggleLeft.WasPressedThisFrame())
        {
            canChangeIcon = false;
            iconRenderer.enabled = true;
            t.formIndex--;
            
            if (t.formIndex < 0)
                t.formIndex = forms.Length-1;
            iconRenderer.sprite = forms[t.formIndex].icon;

            Invoke("toggleCooldown", cooldownTime);
        }

    }

    private void toggleCooldown()
    { 
        canChangeIcon = true;
        iconRenderer.enabled = false;
    }

    public void onEndHenshin()
        => t.onHenshin = false;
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
