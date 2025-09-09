using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BuffManager : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size = 10;
    }

    public static BuffManager Instance;

    public List<Pool> pools;
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    public float buffSpawnInterval = 5f;
    private float buffSpawnTimer = 0;

    public float spawnHeight = 0.59f;

    [Header("Área de spawn")]
    public Collider spawnArea;

    [Header("Duración de los buffs")]
    public float buffDuration = 0f; // 0 o negativo = infinito

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (var pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int j = 0; j < pool.size; j++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary[pool.tag] = objectPool;
        }
    }

    private void Update()
    {
        buffSpawnTimer += Time.deltaTime;
        if (buffSpawnTimer >= buffSpawnInterval)
        {
            SpawnBuff();
            buffSpawnTimer = 0f;
        }
    }

    void SpawnBuff()
    {
        if (poolDictionary["SpeedBuff"].Count > 0)
        {
            Vector3 spawnPosition = GetRandomPointInCollider(spawnArea);

            GameObject buff = SpawnFromPool("SpeedBuff", spawnPosition, Quaternion.identity);
            if (buff != null)
            {
                buff.SetActive(true);

                // Solo reinicia si el tiempo es mayor a 0
                if (buffDuration > 0)
                {
                    StartCoroutine(ResetBuff(buff));
                }
            }
        }
    }

    Vector3 GetRandomPointInCollider(Collider col)
    {
        Bounds bounds = col.bounds;
        Vector3 point = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            spawnHeight,
            Random.Range(bounds.min.z, bounds.max.z)
        );
        return point;
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag)) return null;

        Queue<GameObject> pool = poolDictionary[tag];

        if (pool.Count > 0)
        {
            GameObject buff = pool.Dequeue();
            buff.transform.SetPositionAndRotation(position, rotation);
            return buff;
        }
        else
        {
            Debug.LogWarning("No hay objetos disponibles en el pool con el tag: " + tag);
            return null;
        }
    }

    public void ReturnBuffToPool(GameObject buff)
    {
        buff.SetActive(false);
        poolDictionary["SpeedBuff"].Enqueue(buff);
    }

    private IEnumerator ResetBuff(GameObject buff)
    {
        yield return new WaitForSeconds(buffDuration);
        ReturnBuffToPool(buff);
    }
}
