using UnityEngine;
namespace cone.enemy
{
	public class ECooldownState : EState 
	{
		public ECooldownState(EnemyMain e, EnemyData data) : base(e, data)
		{}
		
		public override void Enter()
		{
			timer = Time.time;
			e.ChangeAnimation("idle");
		}

		public override void Logic()
		{
			if (timer + data.cooldownLength < Time.time)
			{
				if (onAttack)
					e.ChangeState(e.Attack); else 
				if (onChase)
					e.ChangeState(e.Chase);
				else 
					e.ChangeState(e.Patrol);
			}
		}
	}
}
