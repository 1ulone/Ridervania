using UnityEngine;

namespace cone.enemy
{
    public class EnemyShieldObject : MonoBehaviour, IDamageable
    {
		private const float hurtTime = 1f;

		public int health { get; set; }
		public LayerMask hurtForEnemy { get; set; }

		private float startHurtTime;
		private bool onHurt;
		private HitflashComponent hitflashComponent;

        public string colorCode() { return "red"; }

		private void Awake()
			=> hitflashComponent = GetComponent<HitflashComponent>();

		private void Update()
		{
			if (Time.time >= startHurtTime + hurtTime)
			{
				onHurt = false;
				startHurtTime = 0;
			}
		}

		public void GetHurt(int damage, int knockDir) 
		{
			if (onHurt)
				return;

			onHurt = true;
			health -= damage;
			StartCoroutine(hitflashComponent.Hitflash());
            TimeSingleton.instances.Initiate(0.075f);

			if (health <= 0)
				this.gameObject.SetActive(false);
		}
    }
}
