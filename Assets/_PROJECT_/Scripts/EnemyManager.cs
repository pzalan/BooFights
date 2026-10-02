
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab; 
    [SerializeField] private Transform _playerTransform; 
    [SerializeField] private Transform[] _spawnPoints;

    [SerializeField] private float _baseSpawnRate = 1.5f; // starting spawn speed 
    [SerializeField] private int _baseEnemyCount = 5; // starting enemyc count

    [SerializeField] private float _difficultyMultipler = 1.4f; //Increase count by 40% each wave 
    [SerializeField] private int _maxEnemiesOnScreen = 50; // this will limit how many enemies will be on screen so it won't lag

    private int _currentWave = 1;
    private int _enemiesRemaining;
    private float _spawnTimer; 
    private float _currentSpawnRate;

    private List<GameObject> _enemiesAlive = new List<GameObject>(); // this will keep track of the enemies that are alive
    

    void Start(){
        StartNewWave();
    }

    void Update()
    {
        if(_enemiesRemaining > 0 && _enemiesAlive.Count < _maxEnemiesOnScreen){ // spawning logic for enemies
            _spawnTimer += Time.deltaTime;

            if(_spawnTimer >= _currentSpawnRate){
                SpawnEnemy();
                _spawnTimer = 0f;
            }
        }
        else if(_enemiesAlive.Count == 0 && _enemiesRemaining == 0){
            _currentWave ++;
            StartNewWave();
        }
    }

    void StartNewWave(){
        // formula for the difficulty increase : base * (multipler to the power of current wave)
        _enemiesRemaining = Mathf.RoundToInt(_baseEnemyCount * Mathf.Pow(_difficultyMultipler, _currentWave));

        _currentSpawnRate = Mathf.Max(0.2f, _baseSpawnRate / Mathf.Log(_currentWave + 1, 2)); // make enemies spawn faster and faster as waves progress 
        _spawnTimer = 0f;

        Debug.Log("Wave " + _currentWave + " started");
    }

    void SpawnEnemy(){
        if(_spawnPoints.Length == 0) return;

        Transform randomSpawn = _spawnPoints[Random.Range(0, _spawnPoints.Length)]; // will choose a random spawn point 
        GameObject newEnemy = Instantiate(_enemyPrefab, randomSpawn.position, Quaternion.identity);

        if(newEnemy.TryGetComponent<Enemy>(out Enemy enemyScript)){ // will tell enemy who the player is 
            enemyScript.Initialize(_playerTransform, this);
        }

        _enemiesAlive.Add(newEnemy);
        _enemiesRemaining--;
    }

    public void DestroyEnemy(GameObject enemy){ // will call this before it gets destroyed
        _enemiesAlive.Remove(enemy);
    }
    
}
