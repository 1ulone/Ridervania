using UnityEngine;

public class FakeTileController : TriggerController 
{
    [SerializeField] private FakeTileController[] neighbourTile;
    [SerializeField] private Transform sprite;
    [SerializeField] private LayerMask fakeTileMask;
    private Rigidbody2D rb;
    private BoxCollider2D box;
    private Vector3 originalPosition;
    private bool startShaking, invokeShake, isFalling;

    private void Start()
    {
        waitTime = 0.15f;

        rb = GetComponentInParent<Rigidbody2D>();
        box = GetComponentsInParent<BoxCollider2D>()[1];
        rb.bodyType = RigidbodyType2D.Static;

        originalPosition = sprite.localPosition;
        invokeShake = false;
        isFalling = false;
    }

    private void Update()
    {
        if (timer == 0)
        {
            sprite.localPosition= originalPosition;
            return;
        }

        if (!invokeShake)
        {
            invokeShake = true;
            Invoke("startShake", waitTime / 4);
        }

        if (!startShaking)
            return;

        Vector3 randomOffset = Random.insideUnitSphere * 0.05f;
        sprite.localPosition = originalPosition + randomOffset;
    }

    protected override void OnTriggeredEvent()
    {
        Fall();
    }

    public void Fall()
    {
        if (isFalling)
            return;

        isFalling = true;
        foreach(FakeTileController ft in neighbourTile)
            ft.Fall();

        rb.bodyType = RigidbodyType2D.Dynamic;
        box.gameObject.layer = 10;
        // Invoke("removeCollider", 0.1f);
        Invoke("deleteObject", 2.0f);
    }

    private void deleteObject()
        => rb.gameObject.SetActive(false);

    private void startShake()
        => startShaking = true;

    private void OnDrawGizmos() 
    {
        Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(transform.position, 1.0f);
    }
}
