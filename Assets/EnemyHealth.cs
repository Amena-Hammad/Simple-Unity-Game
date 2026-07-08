 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    int health;
    // Start is called before the first frame update
    void Start()
    {
        health = 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("bulletTagged"))
        {
            health--;
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
        //Debug.Log("Hit By: " + other.gameObject.name);

        //if (other.gameObject.CompareTag("bulletTagged"))
        //{
        //    health--;

        //    Debug.Log("Health Left = " + health);

        //    if (health <= 0)
        //    {
        //        Destroy(gameObject);
        //    }
        //}
    }
}
