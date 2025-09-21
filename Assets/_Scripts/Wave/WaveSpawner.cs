using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private GameObject linePrefap;
    private LineFormation lineFormation;

    [Header("Wave Pros")]
    [SerializeField] private float spawnDelay = 3f;
    [SerializeField] private int numberOfLines = 3;
    [SerializeField] private float lineSpacing = 1f;

    [Header("Line Pros")]
    [SerializeField] private int enemyPerLine = 10;

    private int linesSpawned = 0;

    private void Awake()
    {
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnLine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator SpawnLine()
    {
        while (linesSpawned < numberOfLines)
        {
            float currentY = linesSpawned * lineSpacing;
            Vector3 spawnPos = transform.position + new Vector3(0, currentY, 0);


            GameObject line = Instantiate(linePrefap, spawnPos, Quaternion.identity);
            lineFormation = line.GetComponent<LineFormation>();
            lineFormation.NumberOfEnemies = enemyPerLine;
            line.GetComponent<LineFormation>().Init();

            linesSpawned++;
            yield return new WaitForSeconds(spawnDelay);
        }
    }
}
