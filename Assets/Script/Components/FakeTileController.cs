using UnityEngine;

public class FakeTileController : TriggerController 
{
    [SerializeField] private FakeTileController[] neighbourTile;
    [SerializeField] private Transform sprite;
    [SerializeField] private LayerMask fakeTileMask;
    [SerializeField] private bool respawn = false;

    private Rigidbody2D rb;
    private BoxCollider2D box;
    private Vector3 originalPosition;
    private Vector3 spawnPosition;
    private bool startShaking, invokeShake, isFalling;

    private void Start()
    {
        rb = GetComponentInParent<Rigidbody2D>();
        box = GetComponentsInParent<BoxCollider2D>()[1];
        rb.bodyType = RigidbodyType2D.Static;

        originalPosition = sprite.localPosition;
        spawnPosition = rb.transform.position;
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

        Audio.instances.PlaySFX("popdown");
        isFalling = true;
        if (neighbourTile.Length > 0)
        {
            foreach(FakeTileController ft in neighbourTile)
                ft.Fall();
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        box.gameObject.layer = 10;
        Invoke("deleteObject", 2.0f);
    }

    private void deleteObject()
    {
        if (respawn)
        {
            sprite.gameObject.SetActive(false);
            Invoke("Respawn", 3.5f);
        } else {
            rb.gameObject.SetActive(false);
        }
    }

    private void Respawn()
    {
        rb.bodyType = RigidbodyType2D.Static;
        rb.transform.position = spawnPosition;
        box.gameObject.layer = 3;
        sprite.gameObject.SetActive(true);
        isFalling = false;
        startShaking = false;
    }

    private void startShake()
        => startShaking = true;

		//   private void OnDrawGizmos() 
		//   {
		//       Gizmos.color = Color.yellow;
		// Gizmos.DrawWireSphere(transform.position, 1.0f);
		//   }
}
