//using GamePush;
using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private Sprite _soundOnImage;
    [SerializeField] private Sprite _soundOffImage;
    [SerializeField] private Image _soundImage;

    void Update()
    {
        CheckSound();
    }

    public void ManageSound()
    {
        GameManager.soundOff = !GameManager.soundOff;
        AudioListener.pause = GameManager.soundOff;
        if(!GameManager.soundOff)
        {
            AudioManager.instance.PlayBackgroundMusic();
        }
        //GP_Player.Set("love_soundoff", GameManager.soundOff);
        //GP_Player.Sync();
    }

    private void CheckSound()
    {
        if (GameManager.soundOff)
        {
            _soundImage.sprite = _soundOffImage;
        }
        else
        {
            _soundImage.sprite = _soundOnImage;
        }
    }
}
