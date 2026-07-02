using UnityEngine;

public class TriggerController : MonoBehaviour
{
    // NOTE: only for corresponding with other color of form (on attack)
    [SerializeField] private LayerMask mask;
    [SerializeField] private string respondTo;
    [SerializeField] private bool destroyOther = false;
    [SerializeField] protected float waitTime = 0;

    protected float timer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((mask & (1 << other.gameObject.layer)) == 0)
            return;

        if (other.TryGetComponent<HitboxController>(out HitboxController hb))
            if (hb.colorCode != respondTo || respondTo == "dummy")
                return;

        timer = Time.time;
        if (destroyOther && !other.GetComponent<HitboxController>().permanent)
            Pool.instances.DestroyObject(other.gameObject);

        if (waitTime == 0)
            OnTriggeredEvent();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (waitTime == 0)
            return;

        if ((mask & (1 << other.gameObject.layer)) == 0)
            return;

        if (other.TryGetComponent<HitboxController>(out HitboxController hb))
            if (hb.colorCode != respondTo)
                return;

        if (timer + waitTime < Time.time && timer != 0)
        {
            timer = 0;
            OnTriggeredEvent();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (waitTime == 0)
            return;

        if ((mask & (1 << other.gameObject.layer)) == 0)
            return;

        if (other.TryGetComponent<HitboxController>(out HitboxController hb))
            if (hb.colorCode != respondTo)
                return;


        if (timer != 0)
            Invoke("resetTimer", waitTime-(waitTime/5));
    }

    private void resetTimer()
        => timer= 0;

    protected virtual void OnTriggeredEvent() { }
}
