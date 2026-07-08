using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseFollow : MonoBehaviour
{
    public float sensistivity = 100f;
    float xRotation;
    float yRotation;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensistivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensistivity * Time.deltaTime;

        xRotation += mouseY;
        yRotation += mouseX;

        xRotation = Mathf.Clamp(xRotation, -30f, 30f);
        yRotation = Mathf.Clamp(yRotation, -30f, 30f);

        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0);
    }
}
