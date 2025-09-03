//using GamePush;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    [SerializeField] GameObject firstGrid;
    [SerializeField] GameObject secondGrid;
    [SerializeField] GameObject thirdGrid;
    [SerializeField] GameObject fourGrid;
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] GameObject[] allButtons;
    [SerializeField] GameObject _cover;

    private int currentPart = 1;
    private int maxPart = 4;
    private int minPart = 1;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        //GP_Init.OnReady += OnPluginReady;
    }

    private void OnDisable()
    {
        //GP_Init.OnReady -= OnPluginReady;
    }

    private void OnPluginReady()
    {
        Debug.Log("Plugin ready");
        //GP_Game.GameReady();

        //if (GP_Platform.Type() == Platform.VK)
        //{
        //GP_Ads.ShowSticky();
        //}
        //GP_Ads.ShowPreloader(OnPreloaderStart, OnPreloaderClose);
        //GameManager.available_level = GP_Player.GetInt("love_level");
        GameManager.available_level = SaveManager.LoadLevel();
        for (int i = 1; i < allButtons.Length; i++)
        {
            if (GameManager.available_level >= i)
            {
                allButtons[i].GetComponent<Button>().interactable = true;
                allButtons[i].transform.GetChild(1).GetComponent<Image>().gameObject.SetActive(false);
            }
        }
    }

    private async void Start()
    {
        //await GP_Init.Ready;
        _cover.SetActive(false);

        //if (GP_Language.Current() == Language.Russian)
        //{
            //title.text = "Выбор уровня";
        //}
        //else
        //{
            //title.text = "Level choice";
        //}

        for (int i = 1; i < allButtons.Length; i++)
        {
            if (GameManager.available_level >= i)
            {
                allButtons[i].GetComponent<Button>().interactable = true;
                allButtons[i].transform.GetChild(1).GetComponent<Image>().gameObject.SetActive(false);
            }
        }
    }

    public void onClickLevel(int levelNumber)
    {
        SceneManager.LoadScene(levelNumber);
    }

    public void NextLevel()
    {
        if (currentPart >= maxPart) return;
        if (!GameManager.soundOff) _audioSource.Play();
        currentPart++;
        switch (currentPart)
        {
            case 2:
                firstGrid.SetActive(false);
                secondGrid.SetActive(true);
                break;
            case 3:
                secondGrid.SetActive(false);
                thirdGrid.SetActive(true);
                break;
            case 4:
                thirdGrid.SetActive(false);
                fourGrid.SetActive(true);
                break;
        }
    }
    public async void PrevLevel()
    {
        //await GP_Init.Ready;
        if (currentPart <= minPart) return;
        if (!GameManager.soundOff) _audioSource.Play();
        currentPart--;
        switch (currentPart)
        {
            case 1:
                secondGrid.SetActive(false);
                firstGrid.SetActive(true);
                break;
            case 2:
                thirdGrid.SetActive(false);
                secondGrid.SetActive(true);
                break;
            case 3:
                fourGrid.SetActive(false);
                thirdGrid.SetActive(true);
                break;
        }
    }

    private void OnPreloaderStart()
    {
        if (!GameManager.soundOff)
        {
            Time.timeScale = 0f;
        }

    }
    // Закончился показ
    private void OnPreloaderClose(bool success)
    {
        if (!GameManager.soundOff)
        {
            Time.timeScale = 1f;
        }
    }
}
