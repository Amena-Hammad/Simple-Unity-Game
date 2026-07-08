using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public Transform target;
    public float speed = 15f;

    private Vector3 startPosition;
    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.Find("Female Walk").transform;
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

       
        if (transform.position.z >= 210f)
        {
            transform.position = startPosition;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        transform.LookAt(target);
    }

}

