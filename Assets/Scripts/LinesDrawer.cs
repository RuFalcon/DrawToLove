using System;
using UnityEngine;

public class LinesDrawer : MonoBehaviour
{

    public GameObject linePrefab;
    public LayerMask cantDrawOverLayer;
    int cantDrawOverLayerIndex;

    [Space(30f)]
    public Gradient lineColor;
    public float linePointsMinDistance;
    public float lineWidth;

    Line currentLine;

    Camera cam;

    // --- НАША НОВАЯ ЛОГИКА ---
    // Статическое событие, на которое смогут подписаться другие скрипты
    public static event Action OnFirstLineDrawn;
    public static event Action OnDrawingStarted;

    // Флаг, который не даст запустить игру повторно
    private bool isGameStarted = false;
    // --- КОНЕЦ НОВОЙ ЛОГИКИ ---

    [SerializeField] private GameObject chalkCursor;
    void Start()
    {
        cam = Camera.main;
        cantDrawOverLayerIndex = LayerMask.NameToLayer("CantDrawOver");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            BeginDraw();

        if (currentLine != null)
            Draw();

        if (Input.GetMouseButtonUp(0))
            EndDraw();
    }

    // Begin Draw ----------------------------------------------
    void BeginDraw()
    {
        OnDrawingStarted?.Invoke();
        if (chalkCursor != null) chalkCursor.SetActive(true);
        if (!GameManager.soundOff) AudioManager.instance.PlayChalk();
        currentLine = Instantiate(linePrefab, this.transform).GetComponent<Line>();

        //Set line properties
        currentLine.UsePhysics(false);
        currentLine.SetLineColor(lineColor);
        currentLine.SetPointsMinDistance(linePointsMinDistance);
        currentLine.SetLineWidth(lineWidth);

    }
    // Draw ----------------------------------------------------
    void Draw()
    {
        
        Vector2 mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);
        if (chalkCursor != null)
        {
            // Устанавливаем Z-координату чуть ближе к камере, чтобы мелок был поверх линии
            chalkCursor.transform.position = new Vector3(mousePosition.x, mousePosition.y, -1f);
        }

        //Check if mousePos hits any collider with layer "CantDrawOver", if true cut the line by calling EndDraw( )
        RaycastHit2D hit = Physics2D.CircleCast(mousePosition, lineWidth / 3f, Vector2.zero, 1f, cantDrawOverLayer);

        if (hit)
            EndDraw();
        else
            currentLine.AddPoint(mousePosition);
    }
    // End Draw ------------------------------------------------
    void EndDraw()
    {
        if (chalkCursor != null) chalkCursor.SetActive(false);
        if (currentLine != null)
        {
            if (currentLine.pointsCount < 2)
            {
                //If line has one point
                Destroy(currentLine.gameObject);
            }
            else
            {
                //Add the line to "CantDrawOver" layer
                currentLine.gameObject.layer = cantDrawOverLayerIndex;

                //Activate Physics on the line
                currentLine.UsePhysics(true);

                currentLine = null;

                if (!isGameStarted)
                {
                    isGameStarted = true;
                    // Вызываем событие. Знак '?' проверяет, есть ли подписчики.
                    OnFirstLineDrawn?.Invoke();
                    Debug.Log("First line drawn! Starting the game physics.");
                }
            }
        }
    }
}