using Kapolas;
using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    [SerializeField] private Player player;

    void Start()
    {
        if(player == null)
            player = GetComponentInParent<Player>();
    }
    private void OnFootstep(AnimationEvent animationEvent)
    {
        player.OnFootstep(animationEvent);
    }
}
