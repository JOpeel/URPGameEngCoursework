using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class snowPickUpText : MonoBehaviour
{
    [SerializeField] private StatManager statManager;
    [SerializeField] private TMP_Text text;
    // Start is called before the first frame update
    void Start()
    {
        text.text = statManager.getSnowCollectSpeed().ToString();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = statManager.getSnowCollectSpeed().ToString();
    }
}