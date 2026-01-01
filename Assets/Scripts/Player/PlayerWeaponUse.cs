using UnityEngine;

public class PlayerWeaponUse : MonoBehaviour
{
    [SerializeField] private int damagePower = 1;
    [SerializeField] private Transform target;
    [SerializeField] private LineRenderer aimLine;
    [SerializeField] private Transform muzzle;
    [SerializeField] private ParticleSystem gunfireParticle;
    [SerializeField] private GameObject wallParticlePrefab;
    [SerializeField] private GameObject playerBloodParticlePrefab;
    [SerializeField] private GameObject zombieBloodParticlePrefab;

    private int maxParticlesPool = 5;
    private GameObject[] onWallParticles;
    private GameObject[] onPlayerParticles;
    private GameObject[] onZombieParticles;
    private int currWallParticleNum;
    private int currPlayerParticleNum;
    private int currZombieParticleNum;

    public void Initialize(Color color)
    {
        aimLine.startColor = color;
        color.a = 0;
        aimLine.endColor = color;
        onWallParticles = new GameObject[maxParticlesPool];
        onPlayerParticles = new GameObject[maxParticlesPool];
        onZombieParticles = new GameObject[maxParticlesPool];
        for (int i = 0; i < maxParticlesPool; i++)
        {
            onWallParticles[i] = Instantiate(wallParticlePrefab, muzzle);
            onWallParticles[i].SetActive(false);
            onPlayerParticles[i] = Instantiate(playerBloodParticlePrefab, muzzle);
            onPlayerParticles[i].SetActive(false);
            onZombieParticles[i] = Instantiate(zombieBloodParticlePrefab, muzzle);
            onZombieParticles[i].SetActive(false);
        }
    }

    public void Shoot()
    {
        gunfireParticle.Play(true);
        RaycastShoot();
    }

    private void RaycastShoot()
    {
        float maxDistance = 100f;
        Vector3 direction = target.position - muzzle.position;
        Ray ray = new Ray(muzzle.position, direction);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            Vector3 hitPoint = hit.point;

            switch (hit.collider.tag)
            {
                case Const.TAG_PLAYER:
                    hit.collider.GetComponent<Player>().Damaged(damagePower);
                    PlayImpactParticle(hitPoint, in onPlayerParticles, ref currPlayerParticleNum);
                    break;
                case Const.TAG_ZOMBIE:
                    hit.collider.GetComponent<Zombie>().Damaged(damagePower);
                    PlayImpactParticle(hitPoint, in onZombieParticles, ref currZombieParticleNum);
                    break;
                default:
                    PlayImpactParticle(hitPoint, in onWallParticles, ref currWallParticleNum);
                    break;
            }
        }
    }

    private void PlayImpactParticle(Vector3 position, in GameObject[] particles, ref int currentNum)
    {
        particles[currentNum].transform.position = position;
        particles[currentNum].SetActive(true);
        currentNum++;
        if (currentNum >= particles.Length)
            currentNum = 0;
    }



    public void SetLineTowardsTarget(float distance)
    {
        Vector3 direction = target.position - muzzle.position;

        direction.Normalize();
        Vector3 endPosition;

        Ray ray = new Ray(muzzle.position, direction);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
            endPosition = hit.point;
        else
            endPosition = muzzle.position + direction * distance;

        aimLine.SetPosition(0, muzzle.position);
        aimLine.SetPosition(1, endPosition);
    }
    public void ClearLine()
    {
        aimLine.SetPosition(0, muzzle.position);
        aimLine.SetPosition(1, muzzle.position);
    }
}
