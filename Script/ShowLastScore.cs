using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowLastScore : MonoBehaviour
{
    public Text txtscore;

    // Start is called before the first frame update
    void Start()
    {
        txtscore.text = "Your score is " + PlayerPrefs.GetInt("lastScore");
    }

}
