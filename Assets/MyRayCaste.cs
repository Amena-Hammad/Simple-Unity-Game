using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyRayCaste : MonoBehaviour
{
    RaycastHit hit;
    public Text obTxt;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * 1000 , color: Color.blue);

        if (Physics.Raycast(transform.position , transform.forward , out hit , 100f))
        {
            obTxt.text = hit.collider.gameObject.name + " - " + hit.distance;
        }
        else
        {
            obTxt.text = "No thing";
        }
    }
}
