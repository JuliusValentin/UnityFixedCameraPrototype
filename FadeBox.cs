using UnityEngine;
using UnityEngine.UIElements;

public class FadeBox : MonoBehaviour
{
    

    public BackgroundImage camera_angle;

    void Awake(){

        camera_angle = transform.parent.gameObject.GetComponent<BackgroundImage>();
    }

    private void OnTriggerEnter(Collider other) {
        
        if (other.CompareTag("Trigger_Collider"))
        {
            camera_angle.are_we_in_fadebox = true;
        }

    }

}
