using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinsDistribute : MonoBehaviour
{
    public GameObject perfabToDistribute;
    public Terrain myTerrain;
    // Start is called before the first frame update
    void Start()
    {
        for (int i=1;i<=200;i++)
        {
            float x=Random.Range(0,myTerrain.terrainData.size.x);
            float z=Random.Range(0,myTerrain.terrainData.size.z);
            float y = myTerrain.SampleHeight(new Vector3(x, 0, z));

            Vector3 pos= new Vector3(x, y+2, z) + myTerrain.transform.position;
            Instantiate(perfabToDistribute,pos, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
