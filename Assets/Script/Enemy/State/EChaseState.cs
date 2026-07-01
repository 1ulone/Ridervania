using UnityEngine;
namespace cone.enemy
{
	public class EChaseState : EState 
	{
		public EChaseState(EnemyMain e, EnemyData data) : base(e, data)
		{}

		public override void Enter()
		{
			e.ChangeFacingDirection(GetTargetDirection());
			e.ChangeAnimation("walk");
		}

		public override void Exit()
		{
			e.ChangeVelocity(Vector2.zero);
		}

		public override void Logic()
		{
			base.Logic();
			if (GetTargetDirection() != e.FacingDirection)
				e.ChangeFacingDirection(GetTargetDirection());

			if (!onChase)
				e.ChangeState(e.Idle);

			if (onAttack)
				e.ChangeState(e.Attack);
		}

		public override void Fixed()
		{
			if (data.checkPlayerElevation)
			{
				if (onPlayerElevation)
					e.ChangeVelocity(new Vector2(data.chaseSpeed * e.FacingDirection, 0));
				else 
					e.ChangeVelocity(Vector2.zero);
			}
			else 
			{
				e.ChangeVelocity(new Vector2(data.chaseSpeed * e.FacingDirection, 0));
			}
		}
	}
}
