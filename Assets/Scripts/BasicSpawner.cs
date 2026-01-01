using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Addons.Physics;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BasicSpawner : MonoBehaviour, INetworkRunnerCallbacks
{
    public static BasicSpawner Instance { get { return instance; } }
    private static BasicSpawner instance;
    private NetworkPrefabRef playerPrefab;

    private Dictionary<PlayerRef, NetworkObject> spawnedCharacters = new Dictionary<PlayerRef, NetworkObject>();
    private NetworkRunner runner;

    private bool mouseButton0;
    private bool mouseButton1;

    private Color[] playerColors = new Color[]
    {
        Color.blue,
        Color.red,
        Color.green,
        Color.yellow
    };

    private Camera mainCam;
    private MainMenuUIManager uiManager;
    private ZombiesHandler zombiesHandler;

    public void Initialize(NetworkPrefabRef playerPrefab, MainMenuUIManager uiManager)
    {
        instance = this;
        this.playerPrefab = playerPrefab;
        this.uiManager = uiManager;
    }
    public async void StartGame(GameMode mode, string sessionName, ZombiesHandler zombiesHandlerPrefab)
    {
        if (runner != null)
            return;
        uiManager.ShowMessage("Connecting...", false);

        runner = gameObject.AddComponent<NetworkRunner>();
        runner.ProvideInput = true;

        RunnerSimulatePhysics3D runnerSimulatePhysics3D = gameObject.AddComponent<RunnerSimulatePhysics3D>();
        runnerSimulatePhysics3D.ClientPhysicsSimulation = ClientPhysicsSimulation.SimulateAlways;

        SceneRef scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);
        NetworkSceneInfo sceneInfo = new NetworkSceneInfo();
        if (scene.IsValid)
            sceneInfo.AddSceneRef(scene, LoadSceneMode.Additive);
        await runner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = sessionName,
            Scene = scene,
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
        });
        mainCam = Camera.main;
        if (runner.IsServer)
            zombiesHandler = Instantiate(zombiesHandlerPrefab);
    }

    private void Update()
    {
        mouseButton0 = mouseButton0 | Input.GetMouseButton(0);
        mouseButton1 = mouseButton1 | Input.GetMouseButton(1);
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        uiManager.ShowMessage(GetConnectFailedMessage(reason), true);
        this.runner = null;
    }

    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
    {
    }

    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
    {
        throw new NotImplementedException();
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        throw new NotImplementedException();
    }

    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
    {
        throw new NotImplementedException();
    }

    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        NetworkInputData data = new NetworkInputData();

        if (Input.GetKey(KeyCode.W))
            data.direction += Vector3.forward;

        if (Input.GetKey(KeyCode.S))
            data.direction += Vector3.back;

        if (Input.GetKey(KeyCode.A))
            data.direction += Vector3.left;

        if (Input.GetKey(KeyCode.D))
            data.direction += Vector3.right;

        data.buttons.Set(NetworkInputData.MOUSEBUTTON0, mouseButton0);
        data.buttons.Set(NetworkInputData.MOUSEBUTTON1, mouseButton1);
        mouseButton0 = false;
        mouseButton1 = false;

        data.mousePosition = MouseWorldPoint();
        input.Set(data);
    }
    private Vector3 MouseWorldPoint()
    {
        Vector3 worldPoint = Vector3.zero;
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float distance))
            worldPoint = ray.GetPoint(distance);
        return worldPoint;
    }

    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
    {
    }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
    }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
    }





    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer)
        {
            Vector3 spawnPosition = new Vector3((player.RawEncoded % runner.Config.Simulation.PlayerCount) - 4, 0.5f, -3.5f);
            NetworkObject networkPlayerObject = runner.Spawn(playerPrefab, spawnPosition, Quaternion.identity, player, InitializePlayerBeforeSpawn);
            spawnedCharacters.Add(player, networkPlayerObject);
            networkPlayerObject.name = "player " + spawnedCharacters.Count;
            zombiesHandler.UpdateUI();
        }
        uiManager.ShowMessage("Room: " + runner.SessionInfo.Name);
        InGameMenu.Instance.Initialize(runner.IsServer, zombiesHandler);
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (spawnedCharacters.TryGetValue(player, out NetworkObject networkObject))
        {
            runner.Despawn(networkObject);
            spawnedCharacters.Remove(player);
            zombiesHandler.NotifyPlayerLeft();
        }
    }
    public Player GetClosestPlayer(Vector3 position)
    {
        float closestDistance = 9999;
        Player closestPlayer = null;
        foreach (KeyValuePair<PlayerRef, NetworkObject> kvp in spawnedCharacters)
        {
            Player player = kvp.Value.GetComponent<Player>();
            if (player.Dead)
                continue;
            float currDist = Vector3.Distance(kvp.Value.transform.position, position);
            if (currDist < closestDistance)
            {
                closestDistance = currDist;
                closestPlayer = player;
            }
        }
        return closestPlayer;
    }
    public void ReviveDeadPlayers()
    {
        foreach (KeyValuePair<PlayerRef, NetworkObject> kvp in spawnedCharacters)
        {
            Player player = kvp.Value.GetComponent<Player>();
            if (player.Dead)
                player.Revive();
        }
    }

    private void InitializePlayerBeforeSpawn(NetworkRunner runner, NetworkObject obj)
    {
        obj.GetComponent<Player>().SetPlayer(playerColors[spawnedCharacters.Count]);
    }






    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
    {
        throw new NotImplementedException();
    }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
        throw new NotImplementedException();
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        // throw new NotImplementedException();
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        // throw new NotImplementedException();
    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        throw new NotImplementedException();
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        uiManager.ShowMessage(GetShutdownMessage(shutdownReason), true);
        InGameMenu.Instance.gameObject.SetActive(false);
    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
        throw new NotImplementedException();
    }

    public void Disconnect()
    {
        if (runner != null)
            runner.Shutdown();
    }

    private string GetShutdownMessage(ShutdownReason reason)
    {
        return reason switch
        {
            ShutdownReason.Ok => "Disconnected",
            ShutdownReason.GameClosed => "Host closed the room",
            ShutdownReason.GameNotFound => "Session not found",
            ShutdownReason.Error => "Network error",
            ShutdownReason.ServerInRoom => "Session already Hosted",
            ShutdownReason.DisconnectedByPluginLogic => "Disconnected by Host",
            _ => reason.ToString()
        };
    }
    private string GetConnectFailedMessage(NetConnectFailedReason reason)
    {
        return reason switch
        {
            NetConnectFailedReason.Timeout => "Server is not responding.",
            NetConnectFailedReason.ServerFull => "Server has accepted the max allowed Players",
            NetConnectFailedReason.ServerRefused => "Server refused the connection"
        };
    }
}
