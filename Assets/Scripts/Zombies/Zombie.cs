using System.Collections;
using Fusion;
using Kapolas;
using UnityEngine;
using UnityEngine.AI;

public class Zombie : NetworkBehaviour
{
    public bool CanBeRespawned { get { return canBeSpawned; } }
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private GameObject attackObj;
    [SerializeField] private float attackDistance = 2f;

    [Header("Revives")]
    [SerializeField] private int revives;
    [SerializeField] private float timeBeforeRevive = 3f;

    private enum State { Default, Emerging, Dead, Revive, Submerge }
    [Networked] private State state { get; set; }
    [Networked] private NetworkBool damagedTrigger { get; set; }
    [Networked] private NetworkBool attackTrigger { get; set; }


    private ChangeDetector changeDetector;
    private NavMeshAgent thisNavMeshAgent;
    private Animator thisAnimator;
    private SFXPlayer thisSfxPlayer;
    private Collider thisCollider;
    private Transform thisTransform;
    private NetworkTransform thisNetTransform;
    private bool canBeSpawned;

    private int currentHealth;
    private int currentRevives;
    private bool canAttack;
    private Player currentTarget;
    private ZombiesHandler zombiesHandler;

    private const string sfxid_Hurt = "Hurt";
    private const string sfxid_Dead = "Dead";
    private const string sfxid_Attack = "Attack";


    public void Initialize(ZombiesHandler zombiesHandler, int maxHealth, float speed, int revives)
    {
        this.zombiesHandler = zombiesHandler;
        currentHealth = this.maxHealth = maxHealth;
        thisNavMeshAgent.speed = speed;
        this.revives = revives;
    }
    public override void Spawned()
    {
        base.Spawned();
        thisTransform = transform;
        changeDetector = GetChangeDetector(ChangeDetector.Source.SimulationState);
        thisNavMeshAgent = GetComponent<NavMeshAgent>();
        thisNavMeshAgent.updatePosition = false;
        thisNavMeshAgent.updateRotation = false;
        thisAnimator = GetComponent<Animator>();
        thisSfxPlayer = GetComponent<SFXPlayer>();
        thisCollider = GetComponent<Collider>();
        thisNetTransform = GetComponent<NetworkTransform>();
        canAttack = true;
        if (HasStateAuthority)
            Reset(thisTransform.position, thisTransform.rotation);
        else
        {
            CheckState();
            RemoveComponents();
        }
    }
    private void RemoveComponents()
    {
        Destroy(thisNavMeshAgent);
    }

    private void Reset(Vector3 position, Quaternion rotation)
    {
        currentRevives = 0;
        thisCollider.enabled = false;
        canBeSpawned = false;
        thisNetTransform.Teleport(position, rotation);
        state = State.Emerging;
    }
    public void Respawn(Vector3 position, Quaternion rotation, int maxHealth, float speed, int revives)
    {
        Reset(position, rotation);
        currentHealth = this.maxHealth = maxHealth;
        thisNavMeshAgent.speed = speed;
        this.revives = revives;
    }
    public override void Render()
    {
        foreach (var change in changeDetector.DetectChanges(this))
        {
            switch (change)
            {
                case nameof(state):
                    CheckState();
                    break;
                case nameof(damagedTrigger):
                    thisAnimator.SetTrigger(Const.ACP_DAMAGED);
                    thisSfxPlayer.PlaySound(sfxid_Hurt);
                    break;
                case nameof(attackTrigger):
                    thisSfxPlayer.PlaySound(sfxid_Attack);
                    break;
            }
        }
    }
    private void CheckState()
    {
        switch (state)
        {
            case State.Emerging:
                thisAnimator.SetTrigger(Const.ACP_EMERGE);
                break;
            case State.Dead:
                thisCollider.enabled = false;
                thisAnimator.SetTrigger(Const.ACP_DEAD);
                thisSfxPlayer.PlaySound(sfxid_Dead);
                break;
            case State.Revive:
                thisAnimator.SetTrigger(Const.ACP_WAKE);
                break;
            case State.Submerge:
                thisAnimator.SetTrigger(Const.ACP_SUBMERGE);
                break;
        }
    }
    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority || currentTarget == null)
            return;
        if (currentTarget.Dead)
        {
            CheckPlayers();
            return;
        }

        if (Vector3.Distance(thisNavMeshAgent.destination, currentTarget.Position) > 0.1f)
            thisNavMeshAgent.SetDestination(currentTarget.Position);
        Moving();

        if (Vector3.Distance(thisTransform.position, currentTarget.Position) < attackDistance)
            Attack();
    }
    private void Moving()
    {
        Vector3 velocity = thisNavMeshAgent.desiredVelocity;

        thisTransform.position += velocity * Runner.DeltaTime;
        thisNavMeshAgent.nextPosition = thisTransform.position;
        if (velocity.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(velocity.normalized);
            thisTransform.rotation = Quaternion.Slerp(thisTransform.rotation, targetRotation, Runner.DeltaTime * thisNavMeshAgent.angularSpeed);
        }

        thisAnimator.SetFloat(Const.ACP_VERTICAL, velocity.magnitude);
    }

    public void Damaged(int value)
    {
        if (HasStateAuthority)
        {
            currentHealth -= value;
            if (currentHealth <= 0)
            {
                StopAllCoroutines();
                currentHealth = 0;
                currentTarget = null;
                state = State.Dead;
                CheckForRevive();
            }
            else
                damagedTrigger = !damagedTrigger;
            canAttack = true;
            attackObj.SetActive(false);
        }
    }

    private void CheckForRevive()
    {
        StartCoroutine(RevivingOrDisappear(currentRevives < revives));
        currentRevives++;
    }
    private IEnumerator RevivingOrDisappear(bool reviveZombie)
    {
        yield return new WaitForSeconds(timeBeforeRevive);
        if (reviveZombie)
            state = State.Revive;
        else
        {
            state = State.Submerge;
            thisNavMeshAgent.enabled = false;
            yield return new WaitForSeconds(1);
            canBeSpawned = true;
            zombiesHandler.ZombieKilled();
        }
    }
    private void Woke()//Triggered by Animation Event
    {
        state = State.Default;
        thisCollider.enabled = true;
        if (!HasStateAuthority)
            return;
        currentHealth = maxHealth;
        thisNavMeshAgent.enabled = true;
        CheckPlayers();
    }


    private void Attack()
    {
        if (canAttack)
        {
            canAttack = false;
            thisAnimator.SetInteger(Const.ACP_ATTACK, Random.Range(1, 4));
            attackTrigger = !attackTrigger;
        }
    }
    private void EnableAttackCollider(int value)
    {
        if (!HasStateAuthority)
            return;
        thisAnimator.SetInteger(Const.ACP_ATTACK, 0);
        attackObj.SetActive(value == 1);
    }
    private void AttackEnded()//Triggered by Animation Event
    {
        if (!HasStateAuthority || currentHealth <= 0)
            return;

        canAttack = true;
        CheckPlayers();
    }

    private void CheckPlayers()
    {
        currentTarget = zombiesHandler.GetClosestPlayer(thisTransform.position);
        if (currentTarget == null)
            return;

        if (Vector3.Distance(currentTarget.Position, thisTransform.position) > 1)
            GoTo(currentTarget.transform);
        else
            Attack();
    }


    private void GoTo(Transform target)
    {
        thisNavMeshAgent.SetDestination(target.position);
    }

    public void Recalculate()
    {
        currentTarget = null;
        thisAnimator.SetInteger(Const.ACP_ATTACK, 0);
        attackObj.SetActive(false);
        canAttack = true;
        CheckPlayers();
    }
}
