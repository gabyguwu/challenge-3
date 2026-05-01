using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] objectPrefabs;

    private float spawnDelay = 2f;
    private float spawnInterval = 1.5f;

    private PlayerControllerX playerControllerScript;

    // Start is called before the first frame update
    void Start()
    {
        // Llama correctamente al método
        InvokeRepeating("SpawnObjects", spawnDelay, spawnInterval);

        // Obtener referencia al Player
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerControllerX>();
    }

    // Spawn de objetos
    void SpawnObjects()
    {
        // Posición aleatoria en Y
        Vector3 spawnLocation = new Vector3(30, Random.Range(5, 15), 0);

        // Elegir prefab aleatorio
        int index = Random.Range(0, objectPrefabs.Length);

        // Solo spawnea si el juego sigue activo
        if (!playerControllerScript.gameOver)
        {
            Instantiate(objectPrefabs[index], spawnLocation, objectPrefabs[index].transform.rotation);
        }
    }
}