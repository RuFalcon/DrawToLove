//using GamePush;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;
        //AudioManager.instance.ToggleMusic();
    }
    public void HomeClick()
    {
        SceneManager.LoadScene(0);
    }

    public void RestartClick()
    {
        //GP_Ads.ShowFullscreen(OnFullscreenStart, OnFullscreenClose);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        if (YandexMobileAdsInterstitial.instance != null && SceneManager.GetActiveScene().buildIndex % 5 == 0)
        {
            YandexMobileAdsInterstitial.instance.ShowInterstitial();
        }
        // Получаем индекс текущей сцены в Build Settings
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Проверяем, есть ли следующий уровень в списке
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
        //GP_Ads.ShowFullscreen(OnFullscreenStart, OnFullscreenClose);
    }

    private void OnFullscreenStart()
    {
        if (!GameManager.soundOff)
        {
            Time.timeScale = 0f;
        }

    }
    // Закончился показ
    private void OnFullscreenClose(bool success)
    {
        if (!GameManager.soundOff)
        {
            Time.timeScale = 1f;
        }
    }
}