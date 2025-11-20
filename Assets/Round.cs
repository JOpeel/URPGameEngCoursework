using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Round : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private void Start()
    {
        
    }
    public void setRound(int round)
    {
        text.SetText("Round " + round);
    }
}
