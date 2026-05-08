using TMPro; // Use 'using UnityEngine.UI;' if using standard InputField
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
    public InputField NameInput;

    public void StartNew()
    {
        // Check if a name was entered, otherwise use "Anonymous"
        string name = string.IsNullOrEmpty(NameInput.text) ? "Name" : NameInput.text;

        DataManager.Instance.CurrentPlayerName = name;
        SceneManager.LoadScene(1);
    }
}