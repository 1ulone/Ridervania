using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private HitboxController hitbox;
    [SerializeField] private float cooldownTime = 0.15f;

    private PlayerTerminal t; 

    private float time;
    private bool canAttack;

    private void Start()
    {
        t = GetComponent<PlayerTerminal>();
        hitbox.gameObject.SetActive(false);
        hitbox.damage = 1; 
        canAttack = true;
    } 

    private void Update()
    {
        if (t.input.attack.WasPressedThisFrame() && !t.onAttack && canAttack)
        {
            hitbox.gameObject.SetActive(true);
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

    public void OnEndAttack()
    {
        time = Time.time;
        hitbox.gameObject.SetActive(false);
        t.onAttack = false;
    }
}
