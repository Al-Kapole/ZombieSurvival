using Fusion;
using Kapolas;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class Player : NetworkBehaviour
{
    public bool Dead { get { return dead; } }
    public Vector3 Position { get { return thisTransform.position; } }
    [SerializeField] private float rotationOnMouseSpeed = 15.0f;
    [SerializeField] private Transform weaponMuzzle;
    [SerializeField] private Transform mouseTarget;
    [SerializeField] private Rig aimeRig;
    [SerializeField] private GameObject reviveParticle;

    [Networked] private TickTimer delay { get; set; }
    [Networked] private Vector3 moveAnimDir { get; set; }
    [Networked] private NetworkBool shoot { get; set; }
    [Networked] private NetworkBool damaged { get; set; }
    [Networked] private Color playerColor { get; set; }
    [Networked] private bool dead { get; set; }

    private Health health;
    private NetworkCharacterController ncc;

    private ChangeDetector changeDetector;

    private Animator thisAnimator;
    private Transform thisTransform;
    private PlayerWeaponUse playerWeaponUse;
    private PlayerMaterialHandler materialHandler;
    private SFXPlayer thisSfxPlayer;


    private const string sfxid_GunFire = "GunFire";
    private const string sfxid_Hurt = "Hurt";
    private const string sfxid_Step = "Step";
    private const string sfxid_Revive = "Revive";

    public void SetPlayer(Color playerColor)
    {
        this.playerColor = playerColor;
    }

    private void Awake()
    {
        thisTransform = transform;
        thisAnimator = GetComponentInChildren<Animator>();
        ncc = GetComponent<NetworkCharacterController>();
        health = GetComponent<Health>();
        health.Initialize(Died);
        thisSfxPlayer = GetComponent<SFXPlayer>();
    }

    public override void Spawned()
    {
        changeDetector = GetChangeDetector(ChangeDetector.Source.SimulationState);
        mouseTarget.SetParent(null);

        playerWeaponUse = GetComponent<PlayerWeaponUse>();
        playerWeaponUse.Initialize(playerColor);
        materialHandler = GetComponent<PlayerMaterialHandler>();
        materialHandler.SetColor(playerColor);

        if (HasInputAuthority)
        {
            CameraFollow camFollow = Camera.main.GetComponent<CameraFollow>();
            camFollow.SetTarget(thisTransform);
        }
    }

    public override void Render()
    {
        if (!dead)
        {
            MovementAnimation(moveAnimDir);
            playerWeaponUse.SetLineTowardsTarget(15);
        }
        foreach (var change in changeDetector.DetectChanges(this))
        {
            switch (change)
            {
                case nameof(shoot):
                    playerWeaponUse.Shoot();
                    thisAnimator.SetTrigger(Const.ACP_SHOOT);
                    thisSfxPlayer.PlaySound(sfxid_GunFire);
                    break;
                case nameof(damaged):
                    thisAnimator.SetTrigger(Const.ACP_DAMAGED);
                    thisSfxPlayer.PlaySound(sfxid_Hurt);
                    break;
                case nameof(dead):
                    if (dead)
                    {
                        gameObject.layer = Const.LAYER_IGNORERAYCAST;
                        thisAnimator.SetTrigger(Const.ACP_DEAD);
                        aimeRig.weight = 0;
                        playerWeaponUse.ClearLine();
                    }
                    else
                    {
                        thisAnimator.Rebind();
                        gameObject.layer = Const.LAYER_DEFAULT;
                        aimeRig.weight = 1;
                        thisSfxPlayer.PlaySound(sfxid_Revive);
                        reviveParticle.SetActive(true);
                    }
                    break;
            }
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!dead && GetInput(out NetworkInputData data))
        {
            data.direction.Normalize();
            moveAnimDir = ncc.maxSpeed * data.direction;
            Vector3 moveDir = moveAnimDir * Runner.DeltaTime;
            ncc.Move(moveDir, RotateTowardsMouse(data.mousePosition));

            if (HasStateAuthority && delay.ExpiredOrNotRunning(Runner))
            {
                if (data.buttons.IsSet(NetworkInputData.MOUSEBUTTON0))
                {
                    shoot = !shoot;
                    delay = TickTimer.CreateFromSeconds(Runner, 0.5f);
                }
                else if (data.buttons.IsSet(NetworkInputData.MOUSEBUTTON1))
                {
                    delay = TickTimer.CreateFromSeconds(Runner, 0.5f);
                }
            }
        }
    }
    private void MovementAnimation(Vector3 moveAnimDir)
    {
        Vector3 localMove = thisTransform.InverseTransformDirection(moveAnimDir);

        float vertical = localMove.z / ncc.maxSpeed;
        float horizontal = localMove.x / ncc.maxSpeed;

        vertical = Mathf.Clamp(vertical, -1f, 1f);
        horizontal = Mathf.Clamp(horizontal, -1f, 1f);

        thisAnimator.SetFloat(Const.ACP_VERTICAL, vertical, 0.15f, Time.deltaTime);
        thisAnimator.SetFloat(Const.ACP_HORIZONTAL, horizontal, 0.15f, Time.deltaTime);
    }

    private Quaternion RotateTowardsMouse(Vector3 worldPoint)
    {
        float targetY = worldPoint.y;
        Vector3 toTarget = worldPoint - thisTransform.position;
        toTarget.y = 0f;
        float minDistance = 10f;

        if (toTarget.sqrMagnitude < minDistance * minDistance)
        {
            toTarget = toTarget.normalized * minDistance;
            worldPoint = thisTransform.position + toTarget;
            worldPoint.y = targetY;
        }

        mouseTarget.position = worldPoint;
        Quaternion targetRotation = Quaternion.LookRotation(toTarget);

        return Quaternion.Slerp(thisTransform.rotation, targetRotation, rotationOnMouseSpeed * Runner.DeltaTime);
    }

    public void Damaged(int value)
    {
        if (HasStateAuthority)
        {
            health.Lose(value);
            damaged = !damaged;
        }
    }
    private void Died()
    {
        dead = true;
    }
    public void Revive()
    {
        dead = false;
        health.Reset();
    }

    public void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight < 0.45f)
            return;
        thisSfxPlayer.PlaySound(sfxid_Step);
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        base.Despawned(runner, hasState);
        if (HasInputAuthority)
        {
            CameraFollow camFollow = Camera.main.GetComponent<CameraFollow>();
            camFollow.RemoveTarget();
        }
    }
}
