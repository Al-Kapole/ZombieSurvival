using System.Collections;
using UnityEngine;
using Fusion;
using System.Collections.Generic;

public class ZombiesHandler : NetworkBehaviour
{
    [SerializeField] private ZombiesHandlerUI zombiesHandlerUIPrefab;
    [SerializeField] private GameObject[] zombiesPrefabs;
    [SerializeField] private Transform spawnPointsHolder;
    [SerializeField] private int maxPool = 30;
    [SerializeField] private int waveZombiesIncrease = 5;
    [SerializeField] private int defaultWaveZombies = 15;
    [SerializeField] private WaveZombieData zombieWaveData;

    private BasicSpawner basicSpawner;
    private Transform[] spawnPoints;
    private int currSpawnPoint;
    private int waveTotalSpawned;
    private bool spawning;
    private List<Zombie> zombiesPool;
    private ZombiesHandlerUI zombiesHandlerUI;
    private int currentWaveNum;
    private int currWaveKillsNeeded;
    private int currWaveKills;

    public override void Spawned()
    {
        if (!HasStateAuthority)
            return;
        zombiesHandlerUI = Runner.Spawn(zombiesHandlerUIPrefab);
        zombiesPool = new List<Zombie>();
        Transform[] sps = spawnPointsHolder.GetComponentsInChildren<Transform>();
        spawnPoints = new Transform[sps.Length - 1];
        for (int i = 1; i < sps.Length; i++)
            spawnPoints[i - 1] = sps[i];
        Shuffle(ref spawnPoints);
        zombieWaveData.SetStartLevel();
    }
    public void StartSpawning()
    {
        if (!HasStateAuthority)
            return;
        if (basicSpawner == null)
            basicSpawner = FindFirstObjectByType<BasicSpawner>();

        currWaveKills = 0;
        waveTotalSpawned = 0;
        currentWaveNum++;
        currWaveKillsNeeded = defaultWaveZombies + (currentWaveNum * waveZombiesIncrease);
        zombiesHandlerUI.SetWaveNum(currentWaveNum, currWaveKillsNeeded);

        StartCoroutine(Spawning());
    }
    public void NotifyPlayerLeft()
    {
        foreach (Zombie zombie in zombiesPool)
            zombie.Recalculate();
    }

    private IEnumerator Spawning()
    {
        spawning = true;
        while (spawning)
        {
            SpawnZombie();
            yield return new WaitForSeconds(zombieWaveData.GetSpawnFrequency());
        }
    }
    private void SpawnZombie()
    {
        Zombie zombie;
        int maxHealth = zombieWaveData.GetMaxHealth();
        float speed = zombieWaveData.Getspeed();
        int revives = zombieWaveData.GetRevives();
        if (AvailableForRespawn(out zombie))
        {
            waveTotalSpawned++;
            if (waveTotalSpawned >= currWaveKillsNeeded)
                spawning = false;
            Transform spawnPoint = GetSpawnPoint();
            zombie.Respawn(spawnPoint.position, spawnPoint.rotation, maxHealth, speed, revives);
        }
        else if (zombiesPool.Count < maxPool)
        {
            waveTotalSpawned++;
            if (waveTotalSpawned >= currWaveKillsNeeded)
                spawning = false;
            NetworkObject zombieNetObj = zombiesPrefabs[Random.Range(0, zombiesPrefabs.Length)].GetComponent<NetworkObject>();
            Transform spawnPoint = GetSpawnPoint();
            zombiesPool.Add(Runner.Spawn(zombieNetObj, spawnPoint.position, spawnPoint.rotation).GetComponent<Zombie>());
            zombiesPool[zombiesPool.Count - 1].Initialize(this, maxHealth, speed, revives);
        }
    }
    private bool AvailableForRespawn(out Zombie availableZombie)
    {
        foreach (Zombie zombie in zombiesPool)
        {
            if (zombie.CanBeRespawned)
            {
                availableZombie = zombie;
                return true;
            }
        }
        availableZombie = null;
        return false;
    }

    public Player GetClosestPlayer(Vector3 position)
    {
        return basicSpawner.GetClosestPlayer(position);
    }
    public void ZombieKilled()
    {
        currWaveKills++;
        zombiesHandlerUI.UpdateZombiesKilled(currWaveKills);
        if (currWaveKills >= currWaveKillsNeeded)
            StartCoroutine(NextWave());
    }
    public void UpdateUI()
    {
        if (currentWaveNum > 0)
            zombiesHandlerUI.UpdateInfo();
    }
    private IEnumerator NextWave()
    {
        zombiesHandlerUI.NextWaveCountDown();
        yield return new WaitForSeconds(3);
        basicSpawner.ReviveDeadPlayers();
        zombieWaveData.IncreaseLevel();
        StartSpawning();
    }

    private Transform GetSpawnPoint()
    {
        Transform point = spawnPoints[currSpawnPoint];
        currSpawnPoint++;
        if (currSpawnPoint >= spawnPoints.Length)
        {
            currSpawnPoint = 0;
            Shuffle(ref spawnPoints);
        }
        return point;
    }
    private void Shuffle(ref Transform[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            var temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }


    [System.Serializable]
    private struct WaveZombieData
    {
        public WZData StartData;
        public WZData FinalData;
        internal WZData CurrentData;
        public WZLevelUpData LevelUpData;

        private float currMinReviveValue;
        private float currMaxReviveValue;

        public void SetStartLevel()
        {
            CurrentData = new WZData(StartData);
            currMinReviveValue = CurrentData.Revives.x;
            currMaxReviveValue = CurrentData.Revives.y;
        }
        public void IncreaseLevel()
        {
            CurrentData.SpawnFrequency.x -= LevelUpData.SpawnFrequencyDecrease;
            if (CurrentData.SpawnFrequency.x < FinalData.SpawnFrequency.x)
                CurrentData.SpawnFrequency.x = FinalData.SpawnFrequency.x;
            CurrentData.SpawnFrequency.y -= LevelUpData.SpawnFrequencyDecrease;
            if (CurrentData.SpawnFrequency.y < FinalData.SpawnFrequency.y)
                CurrentData.SpawnFrequency.y = FinalData.SpawnFrequency.y;

            CurrentData.MaxHealth.x += LevelUpData.MaxHealthIncrease;
            if (CurrentData.MaxHealth.x > FinalData.MaxHealth.x)
                CurrentData.MaxHealth.x = FinalData.MaxHealth.x;
            CurrentData.MaxHealth.y += LevelUpData.MaxHealthIncrease;
            if (CurrentData.MaxHealth.y > FinalData.MaxHealth.y)
                CurrentData.MaxHealth.y = FinalData.MaxHealth.y;


            CurrentData.Speed.x += LevelUpData.SpeedIncrease;
            if (CurrentData.Speed.x > FinalData.Speed.x)
                CurrentData.Speed.x = FinalData.Speed.x;
            CurrentData.Speed.y += LevelUpData.SpeedIncrease;
            if (CurrentData.Speed.y > FinalData.Speed.y)
                CurrentData.Speed.y = FinalData.Speed.y;


            currMinReviveValue += LevelUpData.RevivesIncrease;
            if (currMinReviveValue > FinalData.Revives.x)
                currMinReviveValue = FinalData.Revives.x;
            currMaxReviveValue += LevelUpData.RevivesIncrease;
            if (currMaxReviveValue > FinalData.Revives.y)
                currMaxReviveValue = FinalData.Revives.y;
            CurrentData.Revives.x = Mathf.FloorToInt(currMinReviveValue);
            CurrentData.Revives.y = Mathf.FloorToInt(currMaxReviveValue);
        }

        public float GetSpawnFrequency() { return Random.Range(CurrentData.SpawnFrequency.x, CurrentData.SpawnFrequency.y); }
        public int GetMaxHealth() { return Random.Range(CurrentData.MaxHealth.x, CurrentData.MaxHealth.y + 1); }
        public float Getspeed() { return Random.Range(CurrentData.Speed.x, CurrentData.Speed.y); }
        public int GetRevives() { return Random.Range(CurrentData.Revives.x, CurrentData.Revives.y + 1); }
        [System.Serializable]
        public struct WZData
        {
            [NaughtyAttributes.AllowNesting, NaughtyAttributes.MinMaxSlider(0.25f, 5)]
            public Vector2 SpawnFrequency;
            [NaughtyAttributes.AllowNesting, NaughtyAttributes.MinMaxSlider(1, 100)]
            public Vector2Int MaxHealth;
            [NaughtyAttributes.AllowNesting, NaughtyAttributes.MinMaxSlider(0.375f, 1.75f)]//0.375 - 1.75
            public Vector2 Speed;
            [NaughtyAttributes.AllowNesting, NaughtyAttributes.MinMaxSlider(0, 10)]
            public Vector2Int Revives;

            public WZData(WZData data)
            {
                SpawnFrequency = data.SpawnFrequency;
                MaxHealth = data.MaxHealth;
                Speed = data.Speed;
                Revives = data.Revives;
            }
        }

        [System.Serializable]
        public struct WZLevelUpData
        {
            public float SpawnFrequencyDecrease;
            public int MaxHealthIncrease;
            public float SpeedIncrease;
            public float RevivesIncrease;
        }
    }

}
