using UnityEngine;

public class HitboxController : MonoBehaviour
{
    public int damage { get; set; }
    private BoxCollider2D hitbox;

    private void Start()
        => hitbox = GetComponent<BoxCollider2D>();

    public void startHitbox()
        => hitbox.enabled = true;

    public void stopHitbox()
    {
        hitbox.enabled = false;
        this.gameObject.SetActive(false);
    }
}
