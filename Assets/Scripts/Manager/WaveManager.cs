using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveManager : MonoBehaviour
{
    [Header("Waves")]
    [SerializeField] 
    private List<EnemyWave> _waves;

    [Header("Spawning Particles")]
    [SerializeField]
    private ParticleSystem _spawnParticles;

    [Header("Debug (Do not edit)")] 
    [SerializeField] [Range(0, 4)]
    private int _startingWave = 0;
    
    [SerializeField]
    private int _currentWave;

    [SerializeField]
    private int _enemiesLeftInWave;

    [SerializeField]
    private bool _waveCompleted;
    
    public static WaveManager Instance { get; private set; }

    private bool _spawning;
    private bool _finishedSpawning;
    
    public event Action<int> OnWaveStarted;
    public event Action<int> OnWaveEnded;
    public event Action<int> ChangeEnemiesLeft;
    
    public int CurrentWave { get => _currentWave; }
    
    public int Waves { get { return _waves.Count; } }
    
    public int EnemiesLeftInWave { get => _enemiesLeftInWave; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        EntityHealth.EntityDies += DecreaseEnemies;
        OnWaveEnded += StartWave;
        
        _currentWave = _startingWave;
        _enemiesLeftInWave = 0;
        _spawning = false;
        _finishedSpawning = false;
        
        StartWave();
    }

    private void OnDestroy()
    {
        EntityHealth.EntityDies -= DecreaseEnemies;
        OnWaveEnded -= StartWave;
        
        if(Instance == this)
            Instance = null;
    }

    void StartWave(int _ = 0)
    {
        if (_currentWave >= _waves.Count)
            return;

        _waveCompleted = false;

        EnemyWave wave = _waves[_currentWave];
        _enemiesLeftInWave = Random.Range(wave.MinEnemies, wave.MaxEnemies + 1) + wave.GuaranteedSpawns.Count;
        ChangeEnemiesLeft?.Invoke(_enemiesLeftInWave);
        
        StartCoroutine(SpawnEnemies(wave));
        OnWaveStarted?.Invoke(_currentWave);
    }

    void DecreaseEnemies(Entity entity)
    {
        if (entity is Enemy && _enemiesLeftInWave > 0)
        {
            _enemiesLeftInWave--;
            ChangeEnemiesLeft?.Invoke(_enemiesLeftInWave);
        }

        CheckWaveCompletion();
    }

    public List<Enemy> SpawnedEnemies()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        return enemies.ToList();
    }

    IEnumerator SpawnEnemies(EnemyWave wave)
    {
        int enemies = _enemiesLeftInWave - wave.GuaranteedSpawns.Count;

        _spawning = true;
        _finishedSpawning = false;

        for (int i = 0; i < enemies; i++)
        {
            yield return new WaitForSeconds(Random.Range(wave.MinSpawnDelay, wave.MaxSpawnDelay));

            Vector3 position = transform.position + new Vector3(Random.Range(-30, 30) + 25, 3.5f,
                                   Random.Range(-30, 30) + 25);

            SpawnEnemy(wave.GetRandomEnemy(), position);
        }

        if (wave.GuaranteedSpawns.Count > 0)
        {
            yield return new WaitForSeconds(wave.GuaranteedSpawnDelay);

            for (int i = 0; i < wave.GuaranteedSpawns.Count; i++)
            {
                Enemy enemy = wave.GuaranteedSpawns[i];
                Vector3 position = transform.position + new Vector3(Random.Range(-30, 30) + 25,
                    3.5f, Random.Range(-30, 30) + 25);

                SpawnEnemy(enemy, position);

                if (i < wave.GuaranteedSpawns.Count - 1)
                    yield return new WaitForSeconds(wave.GuaranteedSpawnDelay);
            }
        }

        _spawning = false;
        _finishedSpawning = true;

        CheckWaveCompletion();
    }

    void SpawnEnemy(Enemy enemy, Vector3 position)
    {
        Instantiate(_spawnParticles, position, Quaternion.identity);
        Instantiate(enemy, position, Quaternion.identity);
    }
    
    void CheckWaveCompletion()
    {
        if (_waveCompleted)
            return;
        
        if (_enemiesLeftInWave <= 0 && !_spawning && _finishedSpawning)
        {
            _waveCompleted = true;
            _currentWave++;
            OnWaveEnded?.Invoke(_currentWave);
        }
    }
}