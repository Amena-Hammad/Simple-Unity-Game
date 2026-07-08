using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateOpen : MonoBehaviour
{
    public Transform gate_main;
    public float openHeight = 4f;
    public float speed = 2f;

    private bool open = false;
    private Vector3 closedPos;
    private Vector3 openPos;

    // Start is called before the first frame update
    void Start()
    {
        closedPos = gate_main.position;
        openPos = closedPos + Vector3.up * openHeight;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            open = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (open)
        {
            gate_main.position = Vector3.Lerp(
                gate_main.position,
                openPos,
                Time.deltaTime * speed
            );
        }
    }
}
