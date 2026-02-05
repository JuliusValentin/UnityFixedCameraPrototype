using UnityEngine;
using UnityEngine.UI;
public class BackgroundSystem : MonoBehaviour
{
    public Image background;
    public TriggerManager trigger_manager;
    public PanelTriggerManager panels;
    public CameraPositionsManager camera_positions_manager;
    public Board board;
    public int last_used_camera_ID;

    public GameObject GetCameraAngleFromFieldManager(int player_direction){

        int current_camera_ID = trigger_manager.GetCameraAngleID(player_direction);

        if(current_camera_ID == last_used_camera_ID){

            return null;
        }

        // Debug.Log("trigger : " + trigger_manager.trigger_ID + " --- Camera : " + current_camera_ID);

        last_used_camera_ID = current_camera_ID;

        trigger_manager.UpdateMaterials();

        return camera_positions_manager.GetCameraFromID(current_camera_ID);

    }

    public void InsertTriggerManager(){

        trigger_manager = transform.Find("trigger_manager").gameObject.GetComponent<TriggerManager>();
    }

}
