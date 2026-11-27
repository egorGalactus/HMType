using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class endtrigger : MonoBehaviour
{
    [Header("UI элементы")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel; // Дополнительная панель настроек (опционально)

    [Header("Настройки")]
    [SerializeField] private bool pauseGameTime = true; // Останавливать ли время при паузе
    [SerializeField] private KeyCode pauseKey = KeyCode.Backspace; // Можно поменять клавишу

    [SerializeField]
    private SceneController _sceneController;

    private bool isPaused = false;

    void Start()
    {
        // Убедимся, что панель скрыта при старте
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        // Если есть панель настроек - тоже скрываем
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        // Игра не на паузе
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        _sceneController.LoadScene("SampleScene");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Важно вернуть время перед загрузкой сцены!
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Выход в главное меню
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Возвращаем время
        SceneManager.LoadScene("Main Menu"); // Загружаем сцену меню
    }

    void Update()
    {
        // Проверяем нажатие клавиши (по умолчанию Escape)
        if (Input.GetKeyDown(pauseKey))
        {
            Debug.Log(1);
            // Если открыты настройки - возвращаемся в меню паузы
            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                CloseSettings();
                return;
            }

            // Переключаем паузу
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    private void PauseGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        if (pauseGameTime)
        {
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Time.timeScale = 1f;
        isPaused = false;
    }

    // Для кнопки "Настройки"
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            pausePanel.SetActive(false);
            settingsPanel.SetActive(true);
        }
    }

    // Для кнопки "Назад" из настроек
    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            pausePanel.SetActive(true);
        }
    }

    // Проверка, на паузе ли игра
    public bool IsPaused()
    {
        return isPaused;
    }
}
