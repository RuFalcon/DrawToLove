using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioController : MonoBehaviour
{
    // Соотношение сторон, под которое вы проектировали игру (16:9)
    public float targetAspectRatio = 16.0f / 9.0f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        UpdateViewportRect();
    }

    void Update()
    {
        // Можно вызывать в Update, если вы хотите поддерживать изменение размера окна в реальном времени
        UpdateViewportRect();
    }

    private void UpdateViewportRect()
    {
        float currentAspectRatio = (float)Screen.width / Screen.height;
        float scaleHeight = currentAspectRatio / targetAspectRatio;
        Rect newRect = new Rect();

        if (scaleHeight < 1.0f) // Экран "выше", чем нужно (вертикальные полосы)
        {
            newRect.width = 1.0f;
            newRect.height = scaleHeight;
            newRect.x = 0;
            newRect.y = (1.0f - scaleHeight) / 2.0f;
        }
        else // Экран "шире", чем нужно (горизонтальные полосы)
        {
            float scaleWidth = 1.0f / scaleHeight;
            newRect.width = scaleWidth;
            newRect.height = 1.0f;
            newRect.x = (1.0f - scaleWidth) / 2.0f;
            newRect.y = 0;
        }

        mainCamera.rect = newRect;
    }
}