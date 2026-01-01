using Fusion;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private MainMenuUIManager uiManager;
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] private ZombiesHandler zombiesHandlerPrefab;

    private BasicSpawner basicSpawner;

    public void Host()
    {
        StartRunner(GameMode.Host);
    }

    public void Join()
    {
        StartRunner(GameMode.Client);
    }

    private void StartRunner(GameMode mode)
    {
        if (basicSpawner != null)
            return;
        GameObject go = new GameObject("BasicSpawner");
        basicSpawner = go.AddComponent<BasicSpawner>();
        basicSpawner.Initialize(playerPrefab, uiManager);
        basicSpawner.StartGame(mode, uiManager.SessioName, zombiesHandlerPrefab);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
