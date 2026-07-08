using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBullet : MonoBehaviour
{
    float lifeTime;
    // Start is called before the first frame update
    void Start()
    {
        lifeTime = 3;
    }

    // Update is called once per frame
    void Update()
    {
      lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
