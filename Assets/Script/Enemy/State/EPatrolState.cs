using UnityEngine;
namespace cone.enemy
{
	public class EPatrolState : EState 
	{
		public EPatrolState(EnemyMain e, EnemyData data) : base(e, data)
		{}

		public override void Enter()
		{
			timer = Time.time;
			e.ChangeAnimation("walk");
		}

		public override void Exit()
		{
			e.ChangeVelocity(Vector2.zero);
		}

		public override void Logic()
		{
			base.Logic();
			if (timer + data.patrolLength < Time.time)
				e.ChangeState(e.Idle);

			if (onWall || !onLedge)
				e.ChangeFacingDirection();

			if (onChase)
				e.ChangeState(e.Chase);

            if (!data.checkChase && onAttack)
                e.ChangeState(e.Attack);
		}

		public override void Fixed()
		{
			e.ChangeVelocity(new Vector2(e.FacingDirection * data.movementSpeed, 0));
		}
	}
}
