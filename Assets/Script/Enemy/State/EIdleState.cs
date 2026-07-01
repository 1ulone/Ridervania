using UnityEngine;
namespace cone.enemy
{
	public class EIdleState : EState 
	{
		public EIdleState(EnemyMain e, EnemyData data) : base(e, data)
		{}

		public override void Enter()
		{
			timer = Time.time;
			e.ChangeVelocity(Vector2.zero);
			e.ChangeAnimation("idle");
		}

		public override void Logic()
		{
			base.Logic();
			if (timer + data.idleLength < Time.time)
				e.ChangeState(e.Patrol);
			if (onChase)
				e.ChangeState(e.Chase);
            if (!data.checkChase && onAttack)
                e.ChangeState(e.Attack);
		}
	}
}
