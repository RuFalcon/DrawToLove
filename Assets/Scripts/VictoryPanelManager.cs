using System.Collections;
using UnityEngine;

public class VictoryPanelManager : MonoBehaviour
{
    // Публичное поле, куда мы перетащим нашу панель
    [SerializeField] private GameObject victoryPanelObject;

    private Animator _panelAnimator;

    private void Awake()
    {
        // Получаем аниматор с панели, а не с этого объекта
        if (victoryPanelObject != null)
        {
            _panelAnimator = victoryPanelObject.GetComponent<Animator>();
        }
        else
        {
            Debug.LogError("Victory Panel Object не назначен в инспекторе!");
        }

        // Убеждаемся, что панель выключена на старте
        victoryPanelObject.SetActive(false);
    }

    // OnEnable/OnDisable теперь сработают корректно,
    // так как объект UIManager всегда активен.
    private void OnEnable()
    {
        Ball.OnVictory += HandleVictory;
    }

    private void OnDisable()
    {
        Ball.OnVictory -= HandleVictory;
    }

    private void HandleVictory()
    {
        if (victoryPanelObject != null) // Дополнительная проверка на всякий случай
        {
            StartCoroutine(VictorySequence());
        }
    }

    private IEnumerator VictorySequence()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        Time.timeScale = 0f;

        // Включаем нужный нам объект-панель
        victoryPanelObject.SetActive(true);

        yield return null;

        // Теперь Animator точно готов принять триггер
        _panelAnimator.SetTrigger("victory");
    }
}
