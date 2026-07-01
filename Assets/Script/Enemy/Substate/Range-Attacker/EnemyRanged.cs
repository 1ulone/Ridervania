using System.Collections;
using UnityEngine;

namespace cone.enemy
{
    public class EnemyRanged : EnemyMain 
    {
		[SerializeField] protected GameObject bulletTag;
		[SerializeField] protected int bulletCount = 1;
		[SerializeField] protected float bulletRate = 0.25f;
		[SerializeField] protected float startAngle = 90f;
		[SerializeField] protected float stepAngle = 0f;
		[SerializeField] protected float bulletSpeed = 20f;

		public override void AttackEvent()
		{
			StartCoroutine(ShootBehaviour());
		}

		protected virtual IEnumerator ShootBehaviour()
		{
			float angle = startAngle; 
			Vector3 startPos = transform.position + (Vector3.right * 0.25f * FacingDirection);

			for (int i = 0; i < bulletCount; i++)
			{
				float xdir = startPos.x + Mathf.Sin((angle * Mathf.PI) / 180f);
				float ydir = startPos.y + Mathf.Cos((angle * Mathf.PI) / 180f);

				Vector3 m = new Vector3(xdir, ydir, 0);
				Vector2	dir = (m - startPos).normalized;

				GameObject bullet = Pool.instances.CreateObject(bulletTag.name, startPos, Vector3.zero);
				bullet.GetComponent<BulletController>().Move(bulletSpeed, dir * FacingDirection);
				bullet.GetComponent<HitboxController>().damage = data.damage;
				bullet.GetComponent<HitboxController>().facingDirection = FacingDirection;
				bullet.layer = 11;

				yield return new WaitForSeconds(bulletRate);
				angle += stepAngle;
			}

			onEndAttack = true;
		}
    }
}
