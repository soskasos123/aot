using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Transform[] spawnPoints;
    public GameObject titanPrefab;
    public int titansPerWave = 3;
    public float spawnDelay = 2f;
    
    private int currentWave = 1;
    private int titansSpawned = 0;
    private float spawnTimer = 0f;
    private UIManager uiManager;
    private int titansDefeated = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        uiManager = FindObjectOfType<UIManager>();
        SpawnWave();
    }

    void Update()
    {
        spawnTimer += Time.deltaTime;
        
        if (spawnTimer >= spawnDelay && titansSpawned < titansPerWave * currentWave)
        {
            SpawnTitan();
            spawnTimer = 0f;
        }
    }

    void SpawnWave()
    {
        titansSpawned = 0;
    }

    void SpawnTitan()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(titanPrefab, spawnPoint.position, Quaternion.identity);
        titansSpawned++;
    }

    public void TitanDefeated()
    {
        titansDefeated++;
        uiManager.AddScore(100);
        
        if (titansDefeated >= titansPerWave * currentWave)
        {
            NextWave();
        }
    }

    void NextWave()
    {
        currentWave++;
        titansDefeated = 0;
        uiManager.NextWave();
    }
}
