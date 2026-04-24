using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static event Action OnGamePaused;
    public static event Action OnGameResumed;
    public GameObject PausePanel;
    public Button ContinueButton;
    public Button RestartButton;
    public Button ExitButton;
    public Button PauseButton;

    private void Awake()
    {
        ContinueButton.onClick.AddListener(ContinueGame);
        RestartButton.onClick.AddListener(RestartGame);
        ExitButton.onClick.AddListener(ExitGame);
        PauseButton.onClick.AddListener(PauseGame);
    }
    private void ContinueGame()
    {
        OnGameResumed?.Invoke();
        PauseButton.interactable = true;
        PausePanel.SetActive(false);
    }

    private void ExitGame()
    {
        SceneManager.LoadScene("menu");
    }

    private void PauseGame()
    {
        OnGamePaused?.Invoke();
        PauseButton.interactable = false;
        PausePanel.SetActive(true);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
