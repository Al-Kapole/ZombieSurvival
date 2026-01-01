using TMPro;
using UnityEngine;

public class MainMenuUIManager : MonoBehaviour
{
    public string SessioName { get { return inputField.text; } }
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private TMP_Text msg;
    [SerializeField] private TMP_InputField inputField;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        inputField.text = "Test Room";
    }

    public void ShowMessage(string message, bool enableButtons = false)
    {
        mainMenu.SetActive(enableButtons);
        msg.text = message;
    }
}
