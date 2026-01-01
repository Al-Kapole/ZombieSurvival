using UnityEngine;

public class ZombieAttack : MonoBehaviour
{
    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag(Const.TAG_PLAYER))
        {
            gameObject.SetActive(false);
            collider.GetComponent<Player>().Damaged(1);
        }
    }
}
