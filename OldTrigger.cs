using UnityEngine;

public class OldTrigger : MonoBehaviour
{

    public int ID;
    public GameObject position_object;
    public TriggerManager triggers;

    void Awake(){

        triggers = transform.parent.parent.gameObject.GetComponent<TriggerManager>();

        Transform camera_position = transform.Find("t" + ID + "_cam");

        position_object = camera_position.gameObject;

    }

    private void OnTriggerEnter(Collider other) {
        
        if (other.CompareTag("Trigger_Collider"))
        {
            triggers.SetTriggerID(ID);
        }

    }

    public GameObject GetPosition(){

        return position_object;
    }

}

   

