namespace cone.enemy
{
	public class EDeadState : EState 
	{
		public EDeadState(EnemyMain e, EnemyData data) : base(e, data)
		{}

		public override void Enter()
		{
            Audio.instances.PlaySFX("edead");
			e.gameObject.SetActive(false);
		}
	}
}
