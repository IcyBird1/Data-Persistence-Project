using System.Data;
using TMPro;
using UnityEngine;

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TextMeshProUGUI bestScore;
    
    void Start()
    {
        if (MenuManager.Instance != null && MenuManager.Instance.bestScore > 0)
        {
            bestScore.text = $"Best Score : {MenuManager.Instance.bestPlayer} : {MenuManager.Instance.bestScore}";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
