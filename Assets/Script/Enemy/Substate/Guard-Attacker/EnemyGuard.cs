using UnityEngine;

namespace cone.enemy
{
    public class EnemyGuard : EnemyMain 
    {
		[SerializeField] protected GameObject Shield;
		[SerializeField] protected int ShieldHealth = 10;
		protected bool hitFromBehind;

        protected override void Initialize()
        {
            base.Initialize();
			Shield.GetComponent<EnemyShieldObject>().health = ShieldHealth;
			Shield.GetComponent<EnemyShieldObject>().hurtForEnemy = data.hurtForEnemy;
		}

      	protected override void Update()
        {
            if (SaveManager.loading)
                return;

            if (health <= 0)
                ChangeState(dead);

			if (Time.timeScale == 0)
				return;

			if (Time.time >= startHurtTime + hurtTime)
			{
				startHurtTime = 0;
				hitFromBehind = false;
				onHurt = false;
			}

			// if (!hitFromBehind)
			// 	canGetHurt = !Shield.activeSelf;

			state.Logic();
        } 

        protected override bool canGetHurt()
        {
            if (!Shield.activeSelf)
                return true;

            if (state.GetPlayerDirection != FacingDirection)
            {
                hitFromBehind = true;
                return true;
            }

            return false;
        }

		// protected override void OnTriggerEnter2D(Collider2D other)
		// {
		// 	if (((1<<other.gameObject.layer) & data.hurtForEnemy) != 0)
		// 	{
		// 		if (ReturnPlayerFacingDirection(other.transform) != FacingDirection)
		// 		{
		// 			hitFromBehind = true;
		// 			canGetHurt = true;
		// 		}
		//
		// 		if (other.TryGetComponent<DamageComponent>(out DamageComponent d))
		// 			GetHurt(d.damage, -FacingDirection);
		// 	}
		// }

		protected int ReturnPlayerFacingDirection(Transform other)
		{
			if (other.position.x > transform.position.x)
				return  1; else 
			if (other.position.x < transform.position.x)
				return -1; 
			else 
				return FacingDirection;
		}

    }
}
