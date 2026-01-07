using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopBGSpawner3 : MonoBehaviour
{
    public GameObject PopBGPrefab;
    public Transform mainPosition, spawnPosition;
    // Start is called before the first frame update
    void Start()
    {
        Instantiate(PopBGPrefab, mainPosition.position, Quaternion.identity);
        Instantiate(PopBGPrefab, spawnPosition.position, Quaternion.identity);
    }

    public void GenerateBG()
    {
        Instantiate(PopBGPrefab, spawnPosition.position, Quaternion.identity);
    }
}
