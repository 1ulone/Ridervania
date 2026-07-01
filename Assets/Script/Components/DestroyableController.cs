using UnityEngine;

public class DestroyableController : MonoBehaviour
{
    [SerializeField] private float destroyByTime = 0;
    [SerializeField] private bool destroyObject = true;
	[SerializeField] private bool destroyOnCollide = false;
	[SerializeField] public LayerMask collideMask;

    private void OnEnable()
    {
        if (destroyByTime <= 0)
            return;

        Invoke("DestroyEvent", destroyByTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!destroyOnCollide)
            return;

        if ((collideMask & (1 << other.gameObject.layer)) != 0)
            DestroyEvent();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!destroyOnCollide)
            return;

        if ((collideMask & (1 << other.gameObject.layer)) != 0)
            DestroyEvent();
    }

    public void DestroyEvent()
    {
        if (destroyObject)
            Pool.instances.DestroyObject(this.gameObject);
        else 
            this.gameObject.SetActive(false);
    }
}
