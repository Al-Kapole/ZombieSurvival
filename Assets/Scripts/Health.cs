using UnityEngine;
using UnityEngine.UI;
using Fusion;

public class Health : NetworkBehaviour
{
    [SerializeField] private int maxHealth;
    [SerializeField] private Image healthImg;

    [Networked, OnChangedRender(nameof(UpdateUI))]
    private int currentHealth{get;set;}
    private System.Action onOutOfHealth;

    public void Initialize(System.Action onOutOfHealth)
    {
        this.onOutOfHealth = onOutOfHealth;
    }
    public override void Spawned()
    {
        base.Spawned();
        currentHealth = maxHealth;
    }
    public void Reset()
    {
        currentHealth = maxHealth;
    }

    public void Lose(int value)
    {
        currentHealth -= value;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            onOutOfHealth?.Invoke();
        }
    }
    public void Recover(int value)
    {
        currentHealth += value;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
    }

    private void UpdateUI()
    {
        if (healthImg != null)
            healthImg.fillAmount = (float)currentHealth / (float)maxHealth;
    }
}
