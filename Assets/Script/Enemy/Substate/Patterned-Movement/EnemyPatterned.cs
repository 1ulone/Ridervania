using UnityEngine;

namespace cone.enemy
{
    public class EnemyPatterned : EnemyMain 
    {
		[SerializeField] protected Transform[] patternsNode;
		protected Vector3[] patternsPosition; 
		protected int targetIndex;
		public int lastTargetIndex { get { return targetIndex; } }
		public bool startedOnEnd { get; set; }

		protected override void Initialize()
		{
			rb.gravityScale = 0;

			idle = new EIdleState(this, data);
			patrol = new EPatternedPatrolState(this, data);
			chase = null;
			attack = new EAttackState(this, data);
			cooldown = new ECooldownState(this, data);
			dead = new EDeadState(this, data);

			patternsPosition = new Vector3[patternsNode.Length];
			for (int i = 0; i < patternsNode.Length; i++)
				patternsPosition[i] = patternsNode[i].position;

			state = patrol;
		}

		public Vector3 GetNextTarget() 
			{ return patternsPosition[targetIndex]; } 

		public Vector2 GetDirection() 
			{ return (GetNextTarget() - transform.position).normalized; }

		public bool ReachedNode() 
			{ return Vector2.Distance(this.transform.position, GetNextTarget()) < 0.05f; }

		public bool ReachedEndOfNode() 
			{ return targetIndex >= patternsPosition.Length; }

		public bool ReachedStartOfNode() 
			{ return targetIndex <= -1 ; }

		public void SetTargetIndex(int i) 
			=> targetIndex = i;

		public void IncrementTargetIndex() 
			=> targetIndex++; 

		public void DecrementTargetIndex() 
			=> targetIndex--; 
    }
}
