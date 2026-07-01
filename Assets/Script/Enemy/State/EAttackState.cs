using UnityEngine;
namespace cone.enemy
{
	public class EAttackState : EState 
	{
		public EAttackState(EnemyMain e, EnemyData data) : base(e, data)
		{}

		public override void Enter()
		{
			e.ChangeVelocity(Vector2.zero);
			e.ChangeFacingDirection(GetTargetDirection());
			e.onEndAttack = false;
			e.ChangeAnimation("attack");
//			e.AttackEvent();
		}

		public override void Exit()
		{
			e.ChangeVelocity(Vector2.zero);
			e.onEndAttack = false;
		}

		public override void Logic()
		{
			base.Logic();
			if (e.onEndAttack)
				e.ChangeState(e.Cooldown);
		}
	}
}
