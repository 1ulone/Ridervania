using UnityEngine;
using TMPro;

namespace cone.enemy
{
	public class EnemyMain : MonoBehaviour, IDamageable
	{
		[SerializeField] protected EnemyData data;
		[SerializeField] public Transform groundCheck;
		[SerializeField] protected TextMeshPro info;
        [SerializeField] protected HitboxController hitbox;
		[SerializeField] protected bool drawGizmosDebug = false;
        [SerializeField] protected string attackTag;

		protected const float hurtTime = 1f;
		protected float startHurtTime;
		protected float maxHealth;

		protected Animator anim;
		protected Transform hurtbox;
		protected HitflashComponent hitflash;

		protected EIdleState idle;
		protected EPatrolState patrol;
		protected EChaseState chase;
		protected EAttackState attack;
		protected ECooldownState cooldown;
		protected EDeadState dead;

		public EState state { get; protected set; } 
		public EIdleState Idle { get { return idle; } }
		public EPatrolState Patrol { get { return patrol; } }
		public EChaseState Chase { get { return chase; } }
		public EAttackState Attack { get { return attack; } }
		public ECooldownState Cooldown { get { return cooldown; } }
		public EDeadState Dead { get { return dead; } }

		public Rigidbody2D rb { get; protected set; }

		public int animState { get; protected set; }
		public int prevAnimState { get; protected set; }
		public int FacingDirection { get; protected set; }
		public float health { get; protected set; }
		public bool onEndAttack { get; set; }

		public bool onHurt { get; protected set; }
		// public bool canGetHurt { get; set; }
        public string colorCode() { return data?.colorTag; }
	
		private void Awake()
		{
			rb = GetComponent<Rigidbody2D>();
			anim = GetComponent<Animator>();
			hitflash = GetComponent<HitflashComponent>();

			maxHealth = data.health;
			health = maxHealth;
			FacingDirection = 1;
			// canGetHurt = true;

			Initialize();

			info.enabled = false;
            hitbox.gameObject.SetActive(false);
		}
	
		protected virtual void Initialize()
		{
			idle = new EIdleState(this, data);
			patrol = new EPatrolState(this, data);
			chase = new EChaseState(this, data);
			attack = new EAttackState(this, data);
			cooldown = new ECooldownState(this, data);
			dead = new EDeadState(this, data);

			state = idle;
		}

		protected virtual void Update()
		{
            if (SaveManager.loading)
                return;

            if (health <= 0)
                ChangeState(dead);

			if (Time.timeScale == 0)
				return;

			if (onHurt)
			{
				if (Time.time >= startHurtTime + hurtTime)
				{
					if (onEndAttack) { onEndAttack = false; }
					startHurtTime = 0;
					onHurt = false;
					ChangeState(idle);
				}
			}

			state.Logic();
		}
		
		protected virtual void FixedUpdate()
		{
            if (SaveManager.loading)
                return;

			if (Time.timeScale == 0)
				return;

			state.Fixed();
			state.Physics();
		}

		public void ChangeState(EState newState)
		{
			if (newState == state)
				return;
			
			state.Exit();
			state = newState;
			state.Enter();

			info.text = state.ToString().Replace("cone.enemy.","");
		}

		public void ChangeAnimation(string tag)
		{
            if (anim == null)
                return;

			if (onHurt)
				return;

			if (!anim.HasState(0, Animator.StringToHash(tag)))
				return;

			animState = Animator.StringToHash(tag);
			if (animState != prevAnimState)
			{
				anim.CrossFade(animState, 0, 0);
				prevAnimState = animState;
			}

		}

		public void ChangeVelocity(Vector2 v2)
		{
			rb.linearVelocity = v2;
		}

		public void ChangeFacingDirection(int i = 0)
		{
			if (i != 0)
			{
				if (FacingDirection != i)
				{
					transform.Rotate(0, 180, 0);
					info.transform.Rotate(0, 180, 0);
				}
				FacingDirection = i;
			}
			else 
			{
				FacingDirection *= -1;
				transform.Rotate(0, 180, 0);
				info.transform.Rotate(0, 180, 0);
			}
		}

		// protected virtual void OnTriggerEnter2D(Collider2D other)
		// {
		//           // NOTE: for detecting projectile only
		// 	if (((1<<other.gameObject.layer) & data.hurtForEnemy) != 0)
		// 	{
		// 		if (other.TryGetComponent<DamageComponent>(out DamageComponent d))
		// 			GetHurt(d.damage, -FacingDirection);
		// 	}
		// }

		public void GetHurt(int damage, int knockDir)
		{
			if (!canGetHurt())
				return;

			if (onHurt)
				return;

            TimeSingleton.instances.Initiate(0.075f);
            Audio.instances.PlaySFX("hit1");
			ChangeAnimation("hurt");
			onHurt = true;
			health -= damage;
			startHurtTime = Time.time;
			StartCoroutine(hitflash.Hitflash());
		}

        protected virtual bool canGetHurt() { return true; }

		public virtual void AttackEvent() 
		{
            hitbox.gameObject.SetActive(true);
            hitbox.StartHitbox();

            hitbox.damage = data.damage;
            hitbox.facingDirection = FacingDirection;

            if (attackTag != null)
                Audio.instances.PlaySFX(attackTag);

			// Collider2D ac = Physics2D.OverlapCircle(transform.position + (Vector3.right * FacingDirection), 1f, data.player);
			// if (ac != null && ac.TryGetComponent<IDamageable>(out IDamageable damageable)) 
			//              { damageable.GetHurt(data.damage, FacingDirection); }
		}

		public virtual void OnEndAttackEvent()
		{
            hitbox.gameObject.SetActive(false);
            hitbox.StopHitbox();
			onEndAttack = true;
		}

		private void OnDrawGizmos()
		{
			if (!drawGizmosDebug)
				return;

			Gizmos.color = Color.yellow;
			Gizmos.DrawWireSphere(transform.position, data.chaseRadius);
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(transform.position, data.attackRadius);
		}
	}
}
