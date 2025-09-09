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
        public int size = 10;  // Número máximo de buffs que podemos tener en el pool
    }

    public static BuffManager Instance;

    public List<Pool> pools;
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    public float buffSpawnInterval = 5f;  // Intervalo de tiempo entre activaciones de buffs
    private float buffSpawnTimer = 0;

    public float spawnHeight = 0.59f;  // Altura de spawn para asegurar que no se generen dentro del suelo
    public float spawnRangeX = 10f;  // Rango en el eje X para el spawn
    public float spawnRangeZ = 10f;  // Rango en el eje Z para el spawn

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        for (int i = 0; i < pools.Count; i++)
        {
            Pool pool = pools[i];
            Queue<GameObject> objectPool = new Queue<GameObject>();

            // Inicializamos el pool de buffs
            for (int j = 0; j < pool.size; j++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);  // Los buffs empiezan desactivados
                objectPool.Enqueue(obj);
            }

            poolDictionary[pool.tag] = objectPool;
        }
    }

    private void Update()
    {
        // Controlar el spawn de buffs
        buffSpawnTimer += Time.deltaTime;
        if (buffSpawnTimer >= buffSpawnInterval)
        {
            SpawnBuff();
            buffSpawnTimer = 0f;  // Reiniciamos el temporizador
        }
    }

    // Método para spawn de buffs en áreas aleatorias
    void SpawnBuff()
    {
        // Verificamos que haya al menos un buff disponible en el pool
        if (poolDictionary["SpeedBuff"].Count > 0)
        {
            Vector3 spawnPosition = GetValidSpawnPosition();

            if (spawnPosition != Vector3.zero)
            {
                // Sacamos un buff del pool
                GameObject buff = SpawnFromPool("SpeedBuff", spawnPosition, Quaternion.identity);
                if (buff != null)
                {
                    buff.SetActive(true);  // Activamos el buff
                    StartCoroutine(ResetBuff(buff));  // Reiniciar el buff después de ser recogido
                }
            }
        }
    }

    // Método para obtener una posición válida para el spawn del buff
    Vector3 GetValidSpawnPosition()
    {
        int maxAttempts = 5;  // Número máximo de intentos para encontrar una posición válida
        for (int i = 0; i < maxAttempts; i++)  // Intentamos 5 veces
        {
            float randomX = Random.Range(-spawnRangeX, spawnRangeX);
            float randomZ = Random.Range(-spawnRangeZ, spawnRangeZ);

            Vector3 randomPosition = new Vector3(randomX, spawnHeight, randomZ);  // Establecemos la altura (Y) en spawnHeight

            // Comprobamos si la posición está libre de colisiones
            if (!IsPositionOccupied(randomPosition))
            {
                return randomPosition;  // Retorna la posición si está libre
            }
        }

        // Si no encontramos una posición válida después de 5 intentos, devolvemos Vector3.zero
        return Vector3.zero;
    }

    // Método para verificar si la posición está ocupada por otros objetos
    bool IsPositionOccupied(Vector3 position)
    {
        // Raycast para verificar si hay algún objeto en la posición de spawn
        RaycastHit hit;
        if (Physics.Raycast(position + Vector3.up * 10f, Vector3.down, out hit, Mathf.Infinity))
        {
            // Si el raycast golpea algo, significa que la posición está ocupada
            return true;
        }
        return false;
    }

    // Método para obtener un buff desde el pool
    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag)) return null;

        Queue<GameObject> pool = poolDictionary[tag];

        // Verificamos si hay objetos disponibles en el pool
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

    // Cuando el buff sea recogido, lo desactivamos y lo ponemos de nuevo en el pool
    public void ReturnBuffToPool(GameObject buff)
    {
        buff.SetActive(false);  // Desactivamos el buff
        poolDictionary["SpeedBuff"].Enqueue(buff);  // Lo devolvemos al pool
    }

    // Método para hacer que el buff se reinicie y desaparezca después de 5 segundos
    private IEnumerator ResetBuff(GameObject buff)
    {
        yield return new WaitForSeconds(5f);  // Esperamos 5 segundos
        ReturnBuffToPool(buff);  // Devolvemos el buff al pool para reutilizarlo
    }
}
