using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LineFormation : MonoBehaviour
{
    [Header("Line Pros")]
    [SerializeField] private List<GameObject> enemiesPrefaps = new();
    [SerializeField] private float spacing = 1f;
    public int NumberOfEnemies { get; set; } = 5;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float horizontalLimit = 4f;
    [SerializeField] private float moveDownAmount = 0.1f;

    private float direction = 1f;

    public void Init()
    {
        SpawnEnemies();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        MoveFormation();
    }

    private void SpawnEnemies()
    {
        if (enemiesPrefaps.Count <= 0)
        {
            Debug.Log("There is no enemy prefaps to spawn");
            return;
        }

        float startX = - ((NumberOfEnemies - 1) * spacing) / 2;

        for (int i = 0; i < NumberOfEnemies; i++)
        {
            int randomIndex = Random.Range(0, enemiesPrefaps.Count);

            Vector3 pos = new Vector3(startX + i * spacing, 0, 0);
            GameObject enemy = Instantiate(enemiesPrefaps[randomIndex], transform.position + pos, Quaternion.identity);
            enemy.transform.SetParent(transform);
        }
    }

    private void MoveFormation()
    {
        transform.position += Vector3.right * speed * direction * Time.deltaTime;
        
        if (transform.position.x > horizontalLimit || transform.position.x < -horizontalLimit)
        {
            direction *= -1;
            transform.position = new Vector3(
                Mathf.Clamp(transform.position.x, -horizontalLimit, horizontalLimit),
                transform.position.y - moveDownAmount,
                transform.position.z
            );
        }
    }
}
