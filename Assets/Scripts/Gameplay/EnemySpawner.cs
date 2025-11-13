using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region Serialized Fields

    [SerializeField] private GameplayController _gameplayController;
    [SerializeField] private Transform _playerTranform;
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private int _enemiesCount;
    [SerializeField] private float _minSpawnRadius;
    [SerializeField] private float _maxSpawnRadius;

    #endregion

    #region Public Methods

    public void SpawnEnemies()
    {
        for (int i = 0; i < _enemiesCount; i++)
        {
            //Random angle in radians
            float angle = Random.Range(0f, 2f * Mathf.PI);
            
            float radius = Mathf.Sqrt(Random.Range(_minSpawnRadius * _minSpawnRadius, _maxSpawnRadius * _maxSpawnRadius));

            float x = _playerTranform.position.x + radius * Mathf.Cos(angle);
            float y = _playerTranform.position.y + radius * Mathf.Sin(angle);

            Vector3 spawnPos = new Vector3(x, y, 0);

            var enemy = Instantiate(_enemyPrefab, spawnPos, Quaternion.identity);
            enemy.Initialize(_gameplayController);
        }
    }

    #endregion
    

}
