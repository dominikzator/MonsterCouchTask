using System;
using UnityEngine;

public class GameplayController : MonoBehaviour
{
    #region Serialized Fields

    [SerializeField] private PlayerController _player;
    [SerializeField] private Camera _camera;
    [SerializeField] private EnemySpawner _enemySpawner;

    #endregion

    #region Non-Serialized Fields

    private Color _cameraMenuColor;

    #endregion

    #region Properties

    public PlayerController Player => _player;
    
    public Vector2 GetMinBounds()
    {
        Vector3 minWorld = _camera.ViewportToWorldPoint(new Vector3(0, 0, _camera.nearClipPlane));
        return new Vector2(minWorld.x, minWorld.y);
    }

    public Vector2 GetMaxBounds()
    {
        Vector3 maxWorld = _camera.ViewportToWorldPoint(new Vector3(1, 1, _camera.nearClipPlane));
        return new Vector2(maxWorld.x, maxWorld.y);
    }

    #endregion
    
    #region Actions
    
    public static event Action GameplayStarted;
    
    #endregion

    #region Private Methods

    private void Awake()
    {
        _cameraMenuColor = _camera.backgroundColor;
        SubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
    
    private void SubscribeEvents()
    {
        GameplayStarted += PrepareGameplay;
    }
    
    private void UnsubscribeEvents()
    {
        GameplayStarted -= PrepareGameplay;
    }
    
    private void PrepareGameplay()
    {
        _camera.backgroundColor = Color.green;
        _enemySpawner.SpawnEnemies();
    }

    #endregion

    #region Public Methods

    public void StartGameplay()
    {
        GameplayStarted?.Invoke();
    }

    public void UnloadGameplay()
    {
        _camera.backgroundColor = _cameraMenuColor;
    }

    #endregion
}
