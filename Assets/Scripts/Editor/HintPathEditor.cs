// HintPathEditor.cs (поместить в папку "Editor")
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HintPath))]
public class HintPathEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.HelpBox("Shift + Left Click to add a point in the Scene View.", MessageType.Info);
    }

    void OnSceneGUI()
    {
        HintPath path = (HintPath)target;
        Handles.color = Color.cyan;

        // Рисуем линии между точками
        for (int i = 0; i < path.points.Count; i++)
        {
            if (i > 0)
            {
                Handles.DrawLine(path.points[i - 1], path.points[i]);
            }
        }

        // Рисуем перемещаемые хэндлы для каждой точки
        for (int i = 0; i < path.points.Count; i++)
        {
            EditorGUI.BeginChangeCheck();
            var fmh_33_71_638864896838723271 = Quaternion.identity; Vector3 newPoint = Handles.FreeMoveHandle(path.points[i], 0.2f, Vector3.zero, Handles.SphereHandleCap);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(path, "Move Point");
                path.points[i] = newPoint;
            }
        }

        // Добавляем новую точку по Shift + Click
        if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && Event.current.shift)
        {
            Ray worldRay = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
            Vector3 newPoint = worldRay.origin;
            newPoint.z = 0; // Для 2D игры

            Undo.RecordObject(path, "Add Point");
            path.points.Add(newPoint);
            Event.current.Use(); // "Съедаем" событие, чтобы другие объекты не отреагировали
        }
    }
}
#endif