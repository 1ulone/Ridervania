using UnityEngine;

namespace cone.enemy
{
	public class EState 
	{
		protected EnemyMain e;
		protected EnemyData data;
		protected float timer;
		protected bool onPlayerElevation;
		protected Transform detectedPlayer;

        protected bool onGround;
        protected bool onAttack;
        protected bool onWall;
        protected bool onLedge;
        protected bool onChase;

		public EState(EnemyMain e, EnemyData data)
		{
			this.e = e;
			this.data = data;
		}

		public virtual void Enter() {}
		public virtual void Exit() {}

		public virtual void Logic() 
		{
			if (e.health <= 0)
				e.ChangeState(e.Dead);
		}

		public virtual void Fixed() {}

		public virtual void Physics() 
		{
			onGround = Physics2D.OverlapBox(e.groundCheck.position, new Vector2(0.5f, 0.5f), 0, data.collider);
			onAttack = Physics2D.OverlapCircle(e.transform.position, data.attackRadius, data.player);
			onWall = Physics2D.Raycast(e.transform.position, Vector2.right * e.FacingDirection, 2f, data.collider);
            onLedge = Physics2D.OverlapBox(e.groundCheck.position + (Vector3.right * e.FacingDirection), new Vector2(0.5f, 0.5f), 0, data.collider);
	
			if (!data.checkChase)
			{
				onChase = false;
				return;
			}

			Collider2D p = Physics2D.OverlapCircle(e.transform.position, data.chaseRadius, data.player);
			if (p != null)
			{
				float distance = Mathf.Abs(Vector2.Distance(e.transform.position, p.transform.position));
				Vector2 dir = p.transform.position - e.transform.position;
				RaycastHit2D[] hits = Physics2D.RaycastAll(e.transform.position, dir, distance);

				Debug.DrawRay(e.transform.position, dir, Color.red);
				foreach(RaycastHit2D hit in hits)
				{
					if ((data.collider & (1 << hit.collider.gameObject.layer)) != 0)
					{ 
						onChase = false; 
						detectedPlayer = null;
						break;
					} else 
					{
						onChase = true;
						detectedPlayer = p.transform;
						if (data.checkPlayerElevation)
							CheckTargetElevation(p.gameObject);
					}
				}
			}
			else 
			{
				detectedPlayer = null;
				onChase = false;
			}

		}

        public int GetPlayerDirection { get { return GetTargetDirection(); } }

		protected int GetTargetDirection()
		{
			if (detectedPlayer == null)
				return e.FacingDirection;

			if (detectedPlayer.position.x > e.transform.position.x)
				return  1; else 
			if (detectedPlayer.position.x < e.transform.position.x)
				return -1; 
			else 
				return e.FacingDirection;
		}

		private void CheckTargetElevation(GameObject p)
		{
			float dist = (Mathf.Abs(p.transform.position.y) - Mathf.Abs(e.transform.position.y));
			if (Mathf.Abs(dist) < 0.25f)
				onPlayerElevation = true;
			else 
				onPlayerElevation = false;
		}
	}

}
