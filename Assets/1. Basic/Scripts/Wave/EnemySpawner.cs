using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;


public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> m_enemyPrefabs;
    [SerializeField] private List<Transform> m_spawnPoints;

    [SerializeField] private float m_spawnInterval;

    private Dictionary<int, List<GameObject>> m_enemyPool;

    private int m_maxEnemyPrefab;
    private int m_maxSpawnPoints;


    private void Awake()
    {
        m_enemyPool = new Dictionary<int, List<GameObject>>();
        m_maxEnemyPrefab = m_enemyPrefabs.Count;
        m_maxSpawnPoints = m_spawnPoints.Count;

        for (int i = 0; i < m_maxEnemyPrefab; i++)
        {
            m_enemyPool.Add(i, new List<GameObject>());

            for (int j = 0; j < 20; j++)
            {
                GameObject enemy = Instantiate(m_enemyPrefabs[i], transform);
                enemy.SetActive(false);
                m_enemyPool[i].Add(enemy);
            }
        }

        StartCoroutine(SpawnEnemy());
    }

    private IEnumerator SpawnEnemy()
    {
        while (true)
        {
            int spawnEnemyIndex = UnityEngine.Random.Range(0, m_maxEnemyPrefab);
            int spawnPositionIndex = UnityEngine.Random.Range(0, m_maxSpawnPoints);

            for (int i = 0; i < 20; i++)
            {
                if (m_enemyPool[spawnEnemyIndex][i].activeSelf == false)
                {
                    m_enemyPool[spawnEnemyIndex][i].SetActive(true);
                    m_enemyPool[spawnEnemyIndex][i].transform.position = m_spawnPoints[spawnPositionIndex].position;
                    m_enemyPool[spawnEnemyIndex][i].GetComponentInChildren<Enemy>().Init();
                    break;
                }
            }

            yield return new WaitForSeconds(m_spawnInterval);
        }
    }
}
