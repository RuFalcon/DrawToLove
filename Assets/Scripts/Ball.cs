//using GamePush;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Ball : MonoBehaviour
{
    //[SerializeField] private GameObject _winnerPanel;
    private bool hasWon = false;
    public GameObject heartExplosionPrefab;
    private Rigidbody2D rb;
    [SerializeField] private AudioClip _successSound;
    public static event Action OnVictory;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // ???????????? ?????? ??? ??????
    }

    private void OnLevelWasLoaded(int level)
    {
        hasWon = false;
        // Восстанавливаем время на случай, если уровень перезапустили с панели победы
        Time.timeScale = 1f;
    }



    private void Update()
    {
        if(transform.position.y <= -6)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // ????????????? ?? ???????
    void OnEnable()
    {
        // ????????????? ?? ??????? ?? LinesDrawer
        LinesDrawer.OnFirstLineDrawn += ActivatePhysics;
    }

    // ???????????? ?? ???????
    void OnDisable()
    {
        LinesDrawer.OnFirstLineDrawn -= ActivatePhysics;
    }

    private void ActivatePhysics()
    {
        // ???????? ??????
        rb.bodyType = RigidbodyType2D.Dynamic;
        Debug.Log(gameObject.name + " physics activated!");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasWon) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            OnVictory?.Invoke();
            LevelIncrease();
            if (!GameManager.soundOff) AudioManager.instance.PlaySFX(_successSound);
            hasWon = true;
            Vector3 collisionPoint = collision.contacts[0].point;
            if (heartExplosionPrefab != null)
            {
                Instantiate(heartExplosionPrefab, collisionPoint, Quaternion.identity);
            }
        }
    }

    public void LevelIncrease()
    {
        //if (GP_Player.GetInt("love_level") <= SceneManager.GetActiveScene().buildIndex)
        //{
        //GP_Player.Set("love_level", SceneManager.GetActiveScene().buildIndex);
        //GP_Player.Sync();
        //GameManager.available_level = GP_Player.GetInt("love_level");
        //GP_Analytics.Goal("level_reach", GameManager.available_level.ToString());
        //}
        int completedLevelIndex = SceneManager.GetActiveScene().buildIndex;
        SaveManager.SaveLevel(completedLevelIndex); // Просто вызываем сохранение

        // Если нужно обновить available_level сразу после сохранения:
        GameManager.available_level = SaveManager.LoadLevel();
    }



}
