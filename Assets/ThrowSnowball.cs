using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowSnowball : MonoBehaviour
{
    public Transform snowballSpawnPoint;
    public GameObject snowballPrefab;
    public GameObject rollingSnowballPrefab;
    public float throwForce;
    public float throwUpwardForce;
    public Transform cam;
    [SerializeField] private LeaveFootsteps footsteps;
    



    private void Start()
    {
        Physics.IgnoreLayerCollision(7, 8, true);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && footsteps.Snow >= 100)
        {
            var snowball = Instantiate(snowballPrefab, snowballSpawnPoint.position, snowballSpawnPoint.rotation);
            

            Vector3 forceDirection = cam.transform.forward;

            RaycastHit hit;

            if(Physics.Raycast(cam.position, cam.forward, out hit, 500f)) {
                forceDirection = (hit.point - snowballSpawnPoint.position).normalized;
            }

            
            Vector3 forceToAdd =  forceDirection * throwForce + transform.up * throwUpwardForce;

            
            snowball.GetComponent<Rigidbody>().AddForce(forceToAdd, ForceMode.Impulse);

            footsteps.Snow -= 100;
        }

        
    }
}
