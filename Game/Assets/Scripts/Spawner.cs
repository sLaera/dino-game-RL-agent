using System;
using DefaultNamespace;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnableObject
    {
        public GameObject prefab;
        [Range(0f, 1f)]
        public float spawnChance;
    }

    public SpawnableObject[] objects;
    public float minSpawnRate = 1f;
    public float spawnRateMul = 1f;

    private NonRandomGenerator _generator;
    private NonRandomGenerator _generatorForY;

    private void Start()
    {
        if(_generator == null)
            _generator = new NonRandomGenerator();
        _generatorForY = new NonRandomGenerator();
    }

    private void OnEnable()
    {
        Invoke(nameof(Spawn), (float)(minSpawnRate) );
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    public void ResetNonRandom()
    {
        _generator.Reset();
        _generatorForY.Reset();
    }

    private void Spawn()
    {
        //float spawnChance = Random.value;
        var spawnChance = _generator.GetNumber();
        foreach (var obj in objects)
        {
            if (spawnChance < obj.spawnChance)
            {
                if (obj.prefab.CompareTag("Coin") && !Config.Instance.EnableCoin)
                {
                    continue;
                }
                
                //instanza come figlio
                GameObject obstacle = Instantiate(obj.prefab, transform, true);
                obstacle.transform.position = transform.position;
                obstacle.GetComponent<IPosition>()?.SetRandomY(_generatorForY);
                break;
            }

            spawnChance -= obj.spawnChance;
        }

        //Invoke(nameof(Spawn), Random.Range(minSpawnRate, maxSpawnRate));
        var randVal = _generator.GetNumber();
        Invoke(nameof(Spawn), (float)((randVal * spawnRateMul) + minSpawnRate) );
    }

}
