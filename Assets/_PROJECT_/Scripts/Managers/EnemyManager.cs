
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class EnemyManager : MonoBehaviour
{   
    [SerializeField] private List<GameObject> _tankPrefab;
    [SerializeField] private List<GameObject> _brawlerPrefab;
    [SerializeField] private List<GameObject> _enemyPrefab; 
    [SerializeField] private GameObject _bossEnemyPrefab;
    [SerializeField] private Transform _bossSpawnPoint;

    [SerializeField] private Transform _playerTransform; 
    [SerializeField] private Transform[] _spawnPoints;

    [SerializeField] private float _baseSpawnRate = 1.5f; // starting spawn speed 
    [SerializeField] private int _baseEnemyCount = 5; // starting enemyc count

    [SerializeField] private float _difficultyMultipler = 1.4f; //Increase count by 40% each wave 
    [SerializeField] private int _maxEnemiesOnScreen = 50; // this will limit how many enemies will be on screen so it won't lag

    [SerializeField] private GameObject _winUIPanel;
    //[SerializeField] private GameObject[] _panelsToDisable; // once it reaches to wave 12 will keep the other panels off 
    private int _winWave = 12; 
    private bool _hasWon = false;

    private int _currentWave = 11;
    public int CurrentWave => _currentWave;
    
    private int _enemiesRemaining;
    private float _spawnTimer; 
    private float _currentSpawnRate;

    private bool _isWaveActive = false;
    private bool _enemyHasSpawnedThisWave = false;

    private List<GameObject> _enemiesAlive = new List<GameObject>(); // this will keep track of the enemies that are alive

    [SerializeField] private TextMeshProUGUI _wavesText;
    [SerializeField] private TextMeshProUGUI _enemiesText;
    [SerializeField] private GameObject _slotMachineUIPanel;
    
    

    void Start(){
        StartNewWave();
    }

    void Update()
    {
        if(!_isWaveActive){
            return;
        }

        if(_enemiesRemaining > 0 && _enemiesAlive.Count < _maxEnemiesOnScreen){ // spawning logic for enemies
            _spawnTimer += Time.deltaTime;

            if(_spawnTimer >= _currentSpawnRate){
                SpawnEnemy();
                _spawnTimer = 0f;
            }
        }
        else if( _enemyHasSpawnedThisWave && _enemiesRemaining == 0 && _enemiesAlive.Count == 0 ){
            EndCurrentWave();
        }

        if(_hasWon){
            return;
        }
    }

    public void StartNewWave(){
        _isWaveActive = true;
        _enemyHasSpawnedThisWave = false;

        if(_currentWave == 11){
            _enemiesRemaining = 1;
        }else{
            // formula for the difficulty increase : base * (multipler to the power of current wave)
            _enemiesRemaining = Mathf.RoundToInt(_baseEnemyCount * Mathf.Pow(_difficultyMultipler, _currentWave));
        }

        _currentSpawnRate = Mathf.Max(0.2f, _baseSpawnRate / Mathf.Log(_currentWave + 1, 2)); // make enemies spawn faster and faster as waves progress 
        _spawnTimer = 0f;

        Debug.Log("Wave " + _currentWave + " started");
        UpdateWaveUI();
    }

    void EndCurrentWave(){
        if(_hasWon){
            return;
        }
        _isWaveActive = false; 
        _currentWave++;

        if(_currentWave >= _winWave){
            WinState();
            return;
        }

        Debug.Log("Wave Cleared! Triggering Slot Machine");

        if(_slotMachineUIPanel != null){
            _slotMachineUIPanel.SetActive(true);
            Time.timeScale = 0f;
        }else{
            StartNewWave();
        }
    }

    private void WinState(){
        _hasWon = true;
        _isWaveActive = false;

        if(_slotMachineUIPanel != null){
            _slotMachineUIPanel.SetActive(false);
        }

        if(_winUIPanel != null){
            _winUIPanel.SetActive(true);
        }

        if(AudioManager.instance != null){
            AudioManager.instance.PlayWinClip();
        }

        Time.timeScale = 0f;
        UpdateWaveUI();
    }

    void SpawnEnemy(){
        if(_spawnPoints.Length == 0 || _enemyPrefab == null || _enemyPrefab.Count == 0) return;

        _enemyHasSpawnedThisWave = true;

        Transform chosenSpawn = _spawnPoints[Random.Range(0, _spawnPoints.Length)];
        GameObject enemyToSpawn = null;

        if(_currentWave == 11 && _bossEnemyPrefab != null){
            enemyToSpawn = _bossEnemyPrefab;

        if(_bossSpawnPoint != null){
            chosenSpawn = _bossSpawnPoint;}
        }else{
            List<GameObject> all_enemyPrefabs = new List<GameObject>();

            if(_enemyPrefab != null && _enemyPrefab.Count > 0){
                all_enemyPrefabs.AddRange(_enemyPrefab);}

            if(_currentWave >= 10 && _tankPrefab != null && _tankPrefab.Count > 0){
                all_enemyPrefabs.AddRange(_tankPrefab);}

            if(_currentWave >= 5 && _brawlerPrefab != null && _brawlerPrefab.Count > 0){
                all_enemyPrefabs.AddRange(_brawlerPrefab);}

            enemyToSpawn = all_enemyPrefabs[Random.Range(0, all_enemyPrefabs.Count)];
        }
         
        GameObject newEnemy = Instantiate(enemyToSpawn, chosenSpawn.position, Quaternion.identity);

        if(newEnemy.TryGetComponent<Enemy>(out Enemy enemyScript)){ // will tell enemy who the player is 
            enemyScript.Initialize(_playerTransform, this);
        }

        _enemiesAlive.Add(newEnemy);
        _enemiesRemaining--;

        UpdateWaveUI();
    }

    public void DestroyEnemy(GameObject enemy){ // will call this before it gets destroyed
        _enemiesAlive.Remove(enemy);
        UpdateWaveUI();
    }

    private void UpdateWaveUI(){
        if(_wavesText != null){
            _wavesText.text = "Wave: " + _currentWave;
        }

        if(_enemiesText != null){
            int totalEnemiesLeft = _enemiesAlive.Count + _enemiesRemaining;
            _enemiesText.text = "Enemies: " + totalEnemiesLeft;
        }
    }
    
}
