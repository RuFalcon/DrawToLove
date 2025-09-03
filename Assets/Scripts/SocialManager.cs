//using GamePush;
using TMPro;
using UnityEngine;

public class SocialManager : MonoBehaviour
{
    [SerializeField] GameObject socialPanel;
    [SerializeField] GameObject socialButton;
    [SerializeField] TextMeshProUGUI socialTitle;
    [SerializeField] TextMeshProUGUI socialCloseButton;
    string SHARE_TEXT;
    string URL;

    private async void Start()
    {
        //await GP_Init.Ready;
        //SHARE_TEXT = "Присоединяйся ко мне в игре 'Нарисуй путь к Любви'!";
        //URL = GP_App.Url();

        //if (GP_Platform.Type() == Platform.VK || GP_Platform.Type() == Platform.OK)
        //{
            //socialButton.SetActive(true);
        //}
        //if (GP_Language.Current() == Language.Russian)
        //{
            //socialTitle.text = "Поделиться";
            //socialCloseButton.text = "Закрыть";
        //}
        //else
        //{
            //socialTitle.text = "Share";
            //socialCloseButton.text = "Close";
        //}
    }
    public void OpenSocialPanel()
    {
        socialPanel.SetActive(true);
    }

    public void CloseSocialPanel()
    {
        socialPanel.SetActive(false);
    }

    public void ShareGP()
    {
        //GP_Socials.Share(SHARE_TEXT, URL);
    }

    public void InviteGP()
    {
        //GP_Socials.Invite(SHARE_TEXT, URL);
    }
}
