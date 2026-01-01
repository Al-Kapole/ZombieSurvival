using System.Collections;
using Fusion;
using TMPro;
using UnityEngine;

public class ZombiesHandlerUI : NetworkBehaviour
{
    [SerializeField] private TMP_Text waveInfoTxt;

    private int currWaveNum;
    private int currWaveKills;
    private int currWaveKillsNeeded;

    public void UpdateInfo()
    {
        RPC_UpdateInfo(currWaveNum, currWaveKills, currWaveKillsNeeded);
    }
    public void SetWaveNum(int num, int waveKillsNeeded)
    {
        currWaveNum = num;
        currWaveKills = 0;
        currWaveKillsNeeded = waveKillsNeeded;
        RPC_UpdateInfo(currWaveNum, currWaveKills, currWaveKillsNeeded);
    }
    public void UpdateZombiesKilled(int killed)
    {
        currWaveKills = killed;
        RPC_UpdateInfo(currWaveNum, currWaveKills, currWaveKillsNeeded);
    }
    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_UpdateInfo(int wave, int kills, int killsNeeded)
    {
        waveInfoTxt.text = "Wave: " + wave + " | Zombies: " + kills + "/" + killsNeeded;
    }

    public void NextWaveCountDown()
    {
        RPC_NextWaveCountDown();
    }
    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_NextWaveCountDown()
    {
        StartCoroutine(CountingDown());
    }
    private IEnumerator CountingDown()
    {
        string mainInfo = waveInfoTxt.text + "\n Next wave in: ";
        waveInfoTxt.text = mainInfo + 3;
        yield return new WaitForSeconds(1);
        waveInfoTxt.text = mainInfo +2;
        yield return new WaitForSeconds(1);
        waveInfoTxt.text = mainInfo +1;
        yield return new WaitForSeconds(1);
    }
}
