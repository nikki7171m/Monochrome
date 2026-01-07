using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGSpawner : MonoBehaviour
{
    public GameObject BGPrefab;
    public Transform mainPosition, spawnPosition;
    // Start is called before the first frame update
    void Start()
    {
        Instantiate(BGPrefab, mainPosition.position, Quaternion.identity);
        Instantiate(BGPrefab, spawnPosition.position, Quaternion.identity);
    }

    public void GenerateBG()
    {
        Instantiate(BGPrefab, spawnPosition.position, Quaternion.identity);
    }
}
