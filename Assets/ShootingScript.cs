using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootingScript : MonoBehaviour
{
    public GameObject bullet;
    public Transform shootingPostion;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0)) 
        {
            GameObject clone = Instantiate(bullet, shootingPostion.position, shootingPostion.rotation);
            Vector3 dir = new Vector3(0, 0, 50f);
            dir = transform.TransformDirection(dir);
            clone.GetComponent<Rigidbody>().AddForce(dir,ForceMode.Impulse);

        }
    }
}
