using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NoOfHats : MonoBehaviour
{
    [SerializeField] private LeaveFootsteps player;
    [SerializeField] private TMP_Text text;
    // Start is called before the first frame update
    void Start()
    {
        text.text = "0";
    }

    // Update is called once per frame
    void Update()
    {
        text.text = player.hats.ToString();
    }
}
