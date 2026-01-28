using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class RayGun : MonoBehaviour
{
    public LayerMask layermask;
    public OVRInput.RawButton shootingButton; //takes input on inspector of any physical button
    public LineRenderer linePrefab;
    public GameObject rayImpactPrefab;

    public Transform shootingPoint; // start of line
    public float maxLineDistance = 5;
    public float lineShowTimer = 0.3f;
    public AudioSource source;
    public AudioClip shootingAudioClip;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(shootingButton)) { //get down == getkeydown
            Shoot();
        }
        
    }

    public void Shoot() {
        //Debug.Log("pew pew");
        source.PlayOneShot(shootingAudioClip);

        Ray ray = new Ray(shootingPoint.position, shootingPoint.forward);
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, maxLineDistance, layermask);

        Vector3 endPoint = Vector3.zero;

        if (hasHit) {
            endPoint = hit.point; //point it hits

            Ghost ghost = hit.transform.GetComponentInParent<Ghost>();

            if (ghost) {
                //kill ghost
                ghost.Kill();

            } else {
                Quaternion rayImpactRotation = Quaternion.LookRotation(-hit.normal);

                GameObject rayImpact = Instantiate(rayImpactPrefab, hit.point, rayImpactRotation);
                Destroy(rayImpact, 1);
            }

        } else {
            endPoint = shootingPoint.position + shootingPoint.forward * maxLineDistance; //default val
        }

            LineRenderer line = Instantiate(linePrefab);
        line.positionCount = 2;
        line.SetPosition(0, shootingPoint.position);

        line.SetPosition(1, endPoint);

        Destroy(line.gameObject, lineShowTimer);
    }
}
