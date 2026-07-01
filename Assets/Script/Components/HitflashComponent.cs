using System.Collections;
using UnityEngine;

public class HitflashComponent : MonoBehaviour
{
    private SpriteRenderer sprite;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    public IEnumerator Hitflash()
    {
        float interval = 0.25f;
        int count = 7;
        int i = 0;
        while (i < count)
        {
            sprite.enabled = false;
            yield return new WaitForSeconds(interval/(count/2));
            sprite.enabled = true;
            yield return new WaitForSeconds(interval/(count/2));
            i++;
        }
        sprite.enabled = true;
    }
}
