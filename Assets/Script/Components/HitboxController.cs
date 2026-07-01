using System; 
using UnityEngine;

public class HitboxController : MonoBehaviour
{
    public string colorCode { get; set; }
    public int facingDirection { get; set; } 
    public int damage { get; set; }
    public Action colorMatchEvent { get; set; }

    [SerializeField] private bool useAnimation = false;
    [SerializeField] private bool destroyOnEnd = false;
    [SerializeField] public bool permanent = false;
    private BoxCollider2D bc;

    private void Awake()
    {
        bc = GetComponent<BoxCollider2D>();
        damage = 1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out IDamageable d))
        {
            if (d.colorCode() == colorCode && d.colorCode() != "white" && colorCode != "")
                colorMatchEvent.Invoke();

            d.GetHurt(damage, facingDirection);

            if (permanent)
                return;
        
            if (useAnimation)
                return;

            if (destroyOnEnd)
                Pool.instances.DestroyObject(this.gameObject);
            else 
                this.gameObject.SetActive(false);
        }
    }

    public void StartHitbox()
        => bc.enabled = true;

    public void StopHitbox()
    { 
        bc.enabled = false;
        this.gameObject.SetActive(false);
    }
}
