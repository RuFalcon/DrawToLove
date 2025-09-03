//using GamePush;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelNumver : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _levelNumber;
    [SerializeField] TextMeshProUGUI _victoryTitle;

    private async void Start()
    {
        _levelNumber.text = "Уровень " + SceneManager.GetActiveScene().buildIndex.ToString();
        _victoryTitle.text = "Победа!";
        //await GP_Init.Ready;

        //if (GP_Language.Current() == Language.Russian)
        //{
        //_levelNumber.text = "Уровень " + SceneManager.GetActiveScene().buildIndex.ToString();
        //_victoryTitle.text = "Победа!";
        //}
        //else
        //{
        //_levelNumber.text = "Level " + SceneManager.GetActiveScene().buildIndex.ToString();
        //_victoryTitle.text = "Victory!";
        //}
    }
}
