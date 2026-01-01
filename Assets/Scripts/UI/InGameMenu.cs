using Fusion;
using TMPro;
using UnityEngine;

public class InGameMenu : MonoBehaviour
{
    public static InGameMenu Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<InGameMenu>(FindObjectsInactive.Include);
            return instance;
        }
    }
    private static InGameMenu instance;

    [SerializeField] private TMP_Text disconnectBtnText;
    [SerializeField] private GameObject startGameBtn;

    private ZombiesHandler zombiesHandler;
    private bool initialized;

    public void Initialize(bool isHost, ZombiesHandler zombiesHandler)
    {
        if (initialized)
            return;
        this.zombiesHandler = zombiesHandler;
        gameObject.SetActive(true);
        disconnectBtnText.text = isHost ? "Close Session" : "Disconnect";
        startGameBtn.SetActive(isHost);
        initialized = true;
    }

    public void DisconnectPressed()
    {
        initialized = false;
        gameObject.SetActive(false);
        BasicSpawner.Instance.Disconnect();
    }

    public void StartSpawningZombies()
    {
        zombiesHandler?.StartSpawning();
    }
}
