using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float cooldownTime = 0.15f;
    [SerializeField] private float arrowSpeed = 6.5f;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private HitboxController hitbox;
    [SerializeField] private Vector3 arrowOffset;

    private PlayerTerminal t; 
    private int damage = 1;

    private float time;
    private bool canAttack;

    private void Start()
    {
        t = GetComponent<PlayerTerminal>();
        hitbox.gameObject.SetActive(false);
        canAttack = true;
    } 

    private void Update()
    {
        if (Time.timeScale == 0)
            return;

        if (t.onHenshin || t.onHurt)
        {
            hitbox.gameObject.SetActive(false);
            return;
        }

        if (t.input.attack.WasPressedThisFrame() && !t.onAttack && canAttack)
        {
            t.onAttack = true;
            canAttack = false;
        }

        if (time == 0)
            return;

        if (time + cooldownTime <= Time.time)
        {
            canAttack = true;
            time = 0;
        }
    }

    public void OnCreateHitbox()
    {
        // Collider2D hitEnt = Physics2D.OverlapCircle(transform.position + (Vector3.right * t.facingDirection), 1f, enemyMask);
        // if (hitEnt != null && hitEnt.TryGetComponent<IDamageable>(out IDamageable damageable)) 
        //     { damageable.GetHurt(damage, t.facingDirection); }

        hitbox.gameObject.SetActive(true);
        // hitboxAnvwdiim.name = "hitbox" + t.currentForm;

        hitbox.facingDirection = t.facingDirection;
        hitbox.colorCode = t.currentForm.tag;
        hitbox.damage = damage;

        hitbox.colorMatchEvent = ()=> {
            hitbox.damage = damage*2;
        };

        if (t.currentForm.tag == "green")
        {
            hitbox.colorMatchEvent = ()=> {
                hitbox.damage = damage;
                t.onGreenJump = true;
            };
        }

        if (t.currentForm.tag != "yellow")
            return;

        BulletController bullet = Pool.instances.CreateObject("yellowArrow", transform.position + new Vector3(arrowOffset.x * 0.25f, arrowOffset.y, 0.0f), Vector3.zero).GetComponent<BulletController>();
        HitboxController bullet_hb = bullet.GetComponent<HitboxController>();

        bullet.Move(arrowSpeed, t.facingDirection * Vector2.right);
        bullet_hb.damage = damage;
        bullet_hb.facingDirection = t.facingDirection;
        bullet_hb.colorCode = "yellow";
    }

    public void OnEndAttack()
    {
        time = Time.time;
        t.onAttack = false;
    }
}
