using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Serialized Fields

    [SerializeField] private float _moveSpeedMin = 0.5f;
    [SerializeField] private float _moveSpeedMax = 1f;

    #endregion
    
    #region Non-Serialized Fields

    private GameplayController _gameplayController;
    private Transform _playerTransform;

    private float halfSize;

    private bool _stopped;

    private float _moveSpeed;
    
    #endregion

    #region Private Methods

    private void Start()
    {
        halfSize = transform.localScale.x / 2f;
        _moveSpeed = Random.Range(_moveSpeedMin, _moveSpeedMax);
    }

    private void Update()
    {
        if (_stopped)
        {
            return;
        }
        Vector3 direction = transform.position - _playerTransform.position;
        direction.z = 0f;

        if (direction.magnitude > 0.01f)
        {
            direction.Normalize();

            Vector3 newPos = transform.position + direction * _moveSpeed * Time.deltaTime;

            newPos.x = Mathf.Clamp(newPos.x, _gameplayController.GetMinBounds().x + halfSize, _gameplayController.GetMaxBounds().x - halfSize);
            newPos.y = Mathf.Clamp(newPos.y, _gameplayController.GetMinBounds().y + halfSize, _gameplayController.GetMaxBounds().y - halfSize);
            newPos.z = transform.position.z;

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

    #endregion

    #region Public Methods

    public void Initialize(GameplayController gameplayController)
    {
        _gameplayController = gameplayController;
        _playerTransform = gameplayController.Player.transform;
    }

    #endregion
}