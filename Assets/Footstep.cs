using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.BuiltIn.ShaderGraph;
using UnityEngine;
using UnityEngine.InputSystem;

public class Footstep : MonoBehaviour
{

    private float lifespan;
    [SerializeField] private Color startcolour, endcolour;
    [SerializeField] private StatManager statManager;
    public Renderer engineBodyRenderer;
    private float timeBeforeCollision = 0.2f;
    



    // Start is called before the first frame update
    void Start()
    {
        lifespan = statManager.getFootstepDepth(); 
        
        engineBodyRenderer.material.color = startcolour;
        engineBodyRenderer.material.shader = Shader.Find("Unlit/Color");

        


    }

    void Update()
    {
        lifespan -= Time.deltaTime;
        timeBeforeCollision -= Time.deltaTime;

        if (timeBeforeCollision < 0)
        {
            gameObject.GetComponent<SphereCollider>().enabled = true;
        }

        engineBodyRenderer.material.color = Color.Lerp(startcolour, endcolour, 5 - lifespan);
        if (lifespan < 0)
        {
            Object.Destroy(gameObject);
        }
    }
}
