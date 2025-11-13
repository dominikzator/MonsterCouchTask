using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    #region Serialized Fields

    [SerializeField] private GameplayController _gameplayController;
        
    [SerializeField] private Canvas _menuCanvas;
    [SerializeField] private Canvas _settingsCanvas;
    [SerializeField] private Canvas _gameplayCanvas;

    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private Button _settingsBackButton;
    [SerializeField] private Button _escapeButton;

    #endregion

    #region Private Methods
    
    private void Awake()
    {
        _menuCanvas.gameObject.SetActive(true);
        _settingsCanvas.gameObject.SetActive(false);
        _gameplayCanvas.gameObject.SetActive(false);
        
        _exitButton.onClick.AddListener(ExitButtonClicked);
        _settingsButton.onClick.AddListener(SettingsButtonClicked);
        _settingsBackButton.onClick.AddListener(SettingsBackButtonClicked);
        _playButton.onClick.AddListener(PlayButtonClicked);
        _escapeButton.onClick.AddListener(EscapeButtonClicked);
    }
    
    private void OnDestroy()
    {
        _exitButton.onClick.RemoveListener(ExitButtonClicked);
        _settingsButton.onClick.RemoveListener(SettingsButtonClicked);
        _settingsBackButton.onClick.RemoveListener(SettingsBackButtonClicked);
        _playButton.onClick.RemoveListener(PlayButtonClicked);
        _escapeButton.onClick.RemoveListener(EscapeButtonClicked);
    }
    
    private void SettingsButtonClicked()
    {
        _menuCanvas.gameObject.SetActive(false);
        _settingsCanvas.gameObject.SetActive(true);
    }

    private void SettingsBackButtonClicked()
    {
        _menuCanvas.gameObject.SetActive(true);
        _settingsCanvas.gameObject.SetActive(false);
    }
    private void ExitButtonClicked()
    {
        Application.Quit();
    }

    private void PlayButtonClicked()
    {
        _menuCanvas.gameObject.SetActive(false);
        _gameplayCanvas.gameObject.SetActive(true);
        
        _gameplayController.StartGameplay();
    }

    private void EscapeButtonClicked()
    {
        _menuCanvas.gameObject.SetActive(true);
        _gameplayCanvas.gameObject.SetActive(false);
        
        _gameplayController.UnloadGameplay();
    }
    
    #endregion
    
}
