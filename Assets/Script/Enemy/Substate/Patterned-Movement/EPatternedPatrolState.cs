using UnityEngine;

namespace cone.enemy
{
    public class EPatternedPatrolState : EPatrolState 
    {
		protected EnemyPatterned epat;

		public EPatternedPatrolState(EnemyMain e, EnemyData data) : base(e, data)
		{
			epat = e as EnemyPatterned;
		}

		public override void Enter()
		{
			epat.startedOnEnd = epat.lastTargetIndex <= 0 ? false : true;
			e.ChangeAnimation("walk");
		}

		public override void Exit()
		{
			e.ChangeVelocity(Vector2.zero);
			e.ChangeFacingDirection();

			if (epat.lastTargetIndex <= 0)
				epat.IncrementTargetIndex();
			else
				epat.DecrementTargetIndex();
		}

		public override void Logic()
		{
			if (e.health <= 0)
				e.ChangeState(e.Dead);
			if (onAttack)
				e.ChangeState(e.Attack);

			if (!epat.startedOnEnd)
			{
				if (epat.ReachedNode())
					epat.IncrementTargetIndex();

				if (epat.ReachedEndOfNode())
					e.ChangeState(e.Idle);
			} else 
			if (epat.startedOnEnd)
			{
				if (epat.ReachedNode())
					epat.DecrementTargetIndex();

				if (epat.ReachedStartOfNode())
					e.ChangeState(e.Idle);
			}
		}

		public override void Fixed()
		{
			e.ChangeVelocity(epat.GetDirection() * data.movementSpeed);
		}

    }
}
