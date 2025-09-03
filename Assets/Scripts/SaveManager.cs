// Создай новый скрипт с именем SaveManager.cs
using UnityEngine;

public static class SaveManager
{
    private const string LevelKey = "level"; // Ключ, по которому будем сохранять наш уровень

    // Метод для сохранения максимального достигнутого уровня
    public static void SaveLevel(int levelIndex)
    {
        // Получаем текущий сохраненный уровень, чтобы не перезаписать его меньшим значением
        int currentMaxLevel = LoadLevel();

        if (levelIndex > currentMaxLevel)
        {
            PlayerPrefs.SetInt(LevelKey, levelIndex);
            PlayerPrefs.Save(); // Немедленно сохраняем данные на диск
            Debug.Log("Новый максимальный уровень сохранен: " + levelIndex);
        }
    }

    // Метод для загрузки максимального доступного уровня
    public static int LoadLevel()
    {
        // PlayerPrefs.GetInt принимает второй параметр - значение по умолчанию.
        // Если игра запускается впервые и ключа "level" еще нет, вернется 1.
        // Предполагается, что уровень 1 всегда доступен. Если у тебя меню - это сцена 0,
        // а первый уровень - сцена 1, то 1 - это правильное значение по умолчанию.
        // Если первый уровень - это сцена 0, то используй 0.
        return PlayerPrefs.GetInt(LevelKey, 1);
    }

    // (Опционально) Метод для сброса прогресса для тестов
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(LevelKey);
        PlayerPrefs.Save();
        Debug.Log("Прогресс сброшен.");
    }
}