using System;
using DoorScript;
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public float InteractionDistance = 2f;
    public GameObject intext;
    public string DoorOpenAnim, DoorCloseAnim;

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, InteractionDistance))
        {
            //Debug.Log("Raycast hit something: " + hit.collider.gameObject.name);
            if (hit.collider.gameObject.name == "Door")
            {
                Debug.Log("Raycast hit a Door");
                Animator dooranim = hit.collider.GetComponentInParent<Animator>();
                if (dooranim == null)
                {
                    Debug.LogWarning("Animator not found in parent of: " + hit.collider.name);
                    return;
                }
                intext.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    Debug.Log("E Pressed - Checking Animator State");

                    if (dooranim.GetCurrentAnimatorStateInfo(0).IsName(DoorCloseAnim))
                    {
                        Debug.Log("Opening Door");
                        dooranim.ResetTrigger("Close");
                        dooranim.SetTrigger("Open");
                    }
                    else if (dooranim.GetCurrentAnimatorStateInfo(0).IsName(DoorOpenAnim))
                    {
                        Debug.Log("Closing Door");
                        dooranim.ResetTrigger("Open");
                        dooranim.SetTrigger("Close");
                    }
                    else
                    {
                        Debug.Log("State doesn't match Open or Close");
                    }
                }
            }
        }
        else
        {
            //Debug.Log("Raycast hit something: " + hit.collider.gameObject.name);
            intext.SetActive(false);
        }
    }
}