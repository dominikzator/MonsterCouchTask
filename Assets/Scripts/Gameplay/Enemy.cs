using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Serialized Fields

    [SerializeField] private float _moveSpeed = 0.5f;

    #endregion
    
    #region Non-Serialized Fields

    private GameplayController _gameplayController;
    private Transform _playerTransform;

    private float halfSize;

    private bool _stopped;
    
    #endregion
    
    
    
    void Start()
    {
        halfSize = transform.localScale.x / 2f;
    }

    void Update()
    {
        if (_stopped)
        {
            return;
        }
        // Kierunek ucieczki - od gracza w poziomie XZ (przyjmujemy, że Y nie zmieniamy)
        Vector3 direction = transform.position - _playerTransform.position;
        direction.z = 0f;

        if (direction.magnitude > 0.01f)
        {
            direction.Normalize();

            // Nowa pozycja po przesunięciu w kierunku ucieczki
            Vector3 newPos = transform.position + direction * _moveSpeed * Time.deltaTime;

            // Ograniczenie nowej pozycji do granic obszaru
            newPos.x = Mathf.Clamp(newPos.x, _gameplayController.GetMinBounds().x + halfSize, _gameplayController.GetMaxBounds().x - halfSize);
            newPos.y = Mathf.Clamp(newPos.y, _gameplayController.GetMinBounds().y + halfSize, _gameplayController.GetMaxBounds().y - halfSize);
            newPos.z = transform.position.z; // zachowaj wysokość

            transform.position = newPos;
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer == 6)
        {
            _stopped = true;
        }
    }

    public void Initialize(GameplayController gameplayController)
    {
        _gameplayController = gameplayController;
        _playerTransform = gameplayController.Player.transform;
    }
}
