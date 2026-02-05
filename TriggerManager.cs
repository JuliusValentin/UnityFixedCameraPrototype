using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerManager : MonoBehaviour
{
    public GameObject old_system;
    public GameObject new_system;

    public List<GameObject> new_triggers_objects = new();
    public Dictionary<int, OldTrigger> old_triggers = new();
    public Dictionary<int, NewTrigger> new_triggers = new();
    public Dictionary<int, Field> fields = new();
    public bool are_we_using_8_board;
    public int trigger_ID;
    public int last_used_trigger_ID;
    public bool has_trigger_ID_changed;
    public Material current_trigger_material;
    public Material trigger_material;
    public void UpdateMaterials(){

        new_triggers[last_used_trigger_ID].GetComponent<Renderer>().material = trigger_material;
        new_triggers[trigger_ID].GetComponent<Renderer>().material = current_trigger_material;
        last_used_trigger_ID = trigger_ID;
    }

    public void ToggleTriggersMeshRenderers(){

        foreach(GameObject go in new_triggers_objects){

            MeshRenderer mesh_renderer = go.GetComponent<MeshRenderer>();
            mesh_renderer.enabled = !mesh_renderer.enabled;
        }

    }

    public int GetCurrentTriggerID(){

        return trigger_ID;
    }

    public void SwitchNewTriggerDirections(){

        bool even = false;

        foreach(KeyValuePair<int, Field> kv in fields){

            if(even){

                even = false;
                continue;
            }

            even = true;

            (kv.Value.camera_IDs[1], kv.Value.camera_IDs[0]) = (kv.Value.camera_IDs[0], kv.Value.camera_IDs[1]);
        }
    }

    public int GetCameraAngleID(int player_direction){

        return fields[trigger_ID].GetCameraPositionID(player_direction, has_trigger_ID_changed);
    }

    public bool IsArrowPointingToAZero(int player_direction){

        return fields[trigger_ID].IsArrowPointingToAZero(player_direction);
    }
    public GameObject GetOldPosition(){

        return old_triggers[trigger_ID].GetPosition();
    }

    public void SetTriggerID(int new_trigger_ID){

        has_trigger_ID_changed = true;
        trigger_ID = new_trigger_ID;
    }
    public void ToggleSystemsActiveState(){

        if(old_system.activeSelf){

            new_system.SetActive(true);
            old_system.SetActive(false);
        }else {

            new_system.SetActive(false);
            old_system.SetActive(true);
        }
    }
    void Start(){

        are_we_using_8_board = false;

        last_used_trigger_ID = trigger_ID;



        new_system = transform.Find("new_triggers").gameObject;

            int number_of_children = new_system.transform.childCount;

            for(int i = 1; i <= number_of_children; i++){

                GameObject trigger_object = new_system.transform.Find("trigger_" + i).gameObject;

                new_triggers_objects.Add(trigger_object);

                NewTrigger new_trigger = trigger_object.GetComponent<NewTrigger>();

                new_trigger.ID = i;

                new_triggers.Add(i, new_trigger);

                fields.Add(i, new_trigger.GetComponent<Field>());

            }

        if(SceneManager.GetActiveScene().name == "U_Corridor"){

            old_system = transform.Find("original_triggers").gameObject;

            number_of_children = old_system.transform.childCount;

            for(int i = 1; i <= number_of_children; i++){

                OldTrigger old_trigger = old_system.transform.Find("original_trigger_" + i).gameObject.GetComponent<OldTrigger>();

                old_trigger.ID = i;

                old_triggers.Add(i, old_trigger);

            }

            new_system.SetActive(false);

        }

        ToggleTriggersMeshRenderers();

    }

    public int GetTriggerID(){

        return trigger_ID;
    }

}