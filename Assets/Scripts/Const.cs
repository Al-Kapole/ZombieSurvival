using UnityEngine;

public class Const
{
    #region Tags
    public const string TAG_PLAYER = "Player";
    public const string TAG_ZOMBIE = "Zombie";
    public const string TAG_REVIVE = "Revive";
    #endregion

    #region Layers
    public static int LAYER_DEFAULT = LayerMask.NameToLayer("Default");
    public static int LAYER_IGNORERAYCAST =  LayerMask.NameToLayer("Ignore Raycast");
    #endregion

    #region Animator Controller Parameters
    private static int _acp_Vertical = Animator.StringToHash("Vertical");
    public static int ACP_VERTICAL { get { return _acp_Vertical; } } 
    private static int _acp_Horizontal = Animator.StringToHash("Horizontal");
    public static int ACP_HORIZONTAL { get { return _acp_Horizontal; } } 
    private static int _acp_Shoot = Animator.StringToHash("Shoot");
    public static int ACP_SHOOT { get { return _acp_Shoot; } } 
    private static int _acp_Damaged = Animator.StringToHash("Damaged");
    public static int ACP_DAMAGED { get { return _acp_Damaged; } } 
    private static int _acp_Dead = Animator.StringToHash("Dead");
    public static int ACP_DEAD { get { return _acp_Dead; } } 
    private static int _acp_Wake = Animator.StringToHash("Wake");
    public static int ACP_WAKE { get { return _acp_Wake; } } 
    private static int _acp_Attack = Animator.StringToHash("Attack");
    public static int ACP_ATTACK { get { return _acp_Attack; } } 
    private static int _acp_Emerge = Animator.StringToHash("Emerge");
    public static int ACP_EMERGE { get { return _acp_Emerge; } } 
    private static int _acp_Submerge = Animator.StringToHash("Submerge");
    public static int ACP_SUBMERGE { get { return _acp_Submerge; } } 
    #endregion
}
