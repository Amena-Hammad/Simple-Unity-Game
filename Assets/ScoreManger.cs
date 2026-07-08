using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManger : MonoBehaviour
{
    private int score;
    public Text stxt;
    // Start is called before the first frame update
    void Start()
    {
      score = 0;
        // print("Score = " + score);
        stxt.text = "Score = 0";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseScore (int value) 
    {
        score += value;
        //print("Score = " + score);
        stxt.text = "Score = "+score;
    }
}
