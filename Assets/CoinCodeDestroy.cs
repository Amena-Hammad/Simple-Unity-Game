using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CoinCodeDestroy : MonoBehaviour
{
    public Transform target;
    public float distance;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Female Walk").transform;
    }

    // Update is called once per frame
    void Update()
    {
        distance = Vector3.Distance(transform.position, target.position);
        if (distance < 5)
        {
            FindObjectOfType<ScoreManger>().IncreaseScore(1);
            Destroy(gameObject);
        }
    }
}
