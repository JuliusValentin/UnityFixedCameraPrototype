using UnityEngine;

public class NewTrigger : MonoBehaviour
{

    public int ID;

    public TriggerManager triggers;

    void Awake(){

        triggers = transform.parent.parent.gameObject.GetComponent<TriggerManager>();

    }

    private void OnTriggerEnter(Collider other) {
        
        if (other.CompareTag("Trigger_Collider"))
        {
            triggers.SetTriggerID(ID);
        }

    }


}

 
