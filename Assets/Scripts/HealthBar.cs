using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthbarSprite;
   

    public void updateHealthBar(float maxHealth, float Health)
    {
        healthbarSprite.fillAmount = Health / maxHealth;
        
    }

    void Update()
    {
        
    }
}
