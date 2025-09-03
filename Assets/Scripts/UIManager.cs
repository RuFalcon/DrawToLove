using System.Collections;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject hintLinePrefab; // Перетащите сюда префаб HintLine
    [SerializeField] private GameObject hintChalkPrefab;
    [SerializeField] private float hintAnimationDuration = 3f;

    private GameObject currentHintInstance;
    private GameObject currentChalkInstance; // Для мелка
    private Coroutine hintAnimationCoroutine; // Для остановки анимации

    void Start()
    {
        ShowHint();
        // Подписываемся на событие, чтобы спрятать подсказку, когда игрок начнет рисовать
       // LinesDrawer.OnFirstLineDrawn += HideHint;
        LinesDrawer.OnDrawingStarted += HideHint;
    }

    private void OnDestroy()
    {
        // Обязательно отписываемся!
        //LinesDrawer.OnFirstLineDrawn -= HideHint;
        LinesDrawer.OnDrawingStarted -= HideHint;
    }

    void ShowHint()
    {
        HintPath path = FindObjectOfType<HintPath>();
        if (path == null || path.points.Count < 2) return;

        currentHintInstance = Instantiate(hintLinePrefab);
        LineRenderer lr = currentHintInstance.GetComponent<LineRenderer>();

        lr.positionCount = path.points.Count;
        lr.SetPositions(path.points.ToArray());

        // Настраиваем плотность точек в зависимости от длины линии
        float lineLength = 0f;
        for (int i = 1; i < path.points.Count; i++)
        {
            lineLength += Vector3.Distance(path.points[i - 1], path.points[i]);
        }
        lr.material.mainTextureScale = new Vector2(lineLength * 2f, 1f); // *2f - коэффициент плотности, подберите свой

        // --- НОВАЯ ЛОГИКА ДЛЯ АНИМАЦИИ МЕЛКА ---
        if (hintChalkPrefab != null)
        {
            // Создаем мелок в начальной точке пути
            currentChalkInstance = Instantiate(hintChalkPrefab, path.points[0], Quaternion.identity);
            currentChalkInstance.SetActive(true);
            // Запускаем корутину анимации и сохраняем на нее ссылку
            hintAnimationCoroutine = StartCoroutine(AnimateHintChalk(path.points.ToArray()));
        }
    }

    void HideHint()
    {
        // Останавливаем корутину, если она запущена
        if (hintAnimationCoroutine != null)
        {
            StopCoroutine(hintAnimationCoroutine);
        }
        // Уничтожаем мелок
        if (currentChalkInstance != null)
        {
            Destroy(currentChalkInstance);
        }
        if (currentHintInstance != null)
        {
            // Можно сделать плавное исчезновение через корутину,
            // но для начала просто уничтожим
            Destroy(currentHintInstance);
        }
    }

    private IEnumerator AnimateHintChalk(Vector3[] pathPoints)
    {
        // Бесконечный цикл, чтобы анимация повторялась
        while (true)
        {
            // Перемещаем мелок в начальную точку перед каждым циклом
            currentChalkInstance.transform.position = pathPoints[0];

            // Проходим по каждому сегменту пути (от точки i к точке i+1)
            for (int i = 0; i < pathPoints.Length - 1; i++)
            {
                Vector3 startPoint = pathPoints[i];
                Vector3 endPoint = pathPoints[i + 1];

                float segmentDistance = Vector3.Distance(startPoint, endPoint);
                float totalDistance = 0f; // Вычислим общую длину пути для расчета скорости
                for (int j = 0; j < pathPoints.Length - 1; j++) { totalDistance += Vector3.Distance(pathPoints[j], pathPoints[j + 1]); }

                // Время на прохождение сегмента, чтобы скорость была постоянной
                float timeForSegment = (segmentDistance / totalDistance) * hintAnimationDuration;
                float elapsedTime = 0f;

                while (elapsedTime < timeForSegment)
                {
                    // Плавно перемещаем мелок от startPoint к endPoint
                    currentChalkInstance.transform.position = Vector3.Lerp(startPoint, endPoint, elapsedTime / timeForSegment);
                    elapsedTime += Time.deltaTime;
                    yield return null; // Ждем следующего кадра
                }
            }
            // Небольшая пауза в конце пути перед повторением
            yield return new WaitForSeconds(0.5f);
        }
    }
}
