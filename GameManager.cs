using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public TMP_Text board_data;
    public List<Button> buttons = new();
    public MeshRenderer occluder;
    private bool is_new_system_active = false;
    private bool is_board_active = true;
    public List<GameObject> data_stuff_to_toggle;
    public List<Zombie> zombies;
    public Character jill;
    public BackgroundSystem background_system;
    public Camera main_camera;
    public void ChangeCameraAngle(){

        GameObject camera_angle = is_new_system_active 
                                                        ? background_system.GetCameraAngleFromFieldManager(jill.direction)
                                                        : background_system.trigger_manager.GetOldPosition();
      
        if(camera_angle == null){

            return;
        }

        main_camera.transform.SetPositionAndRotation(camera_angle.transform.position, camera_angle.transform.rotation);
       
        background_system.background.sprite = camera_angle.GetComponent<BackgroundImage>().sprite;
        

    }


    void Update(){

        if(SceneManager.GetActiveScene().name == "U_Corridor" && is_board_active){

                board_data.SetText(jill.direction + "");     
        }

        int number_of_board_directions = background_system.trigger_manager.are_we_using_8_board ? 8 : 16;
        background_system.board.UpdatePosition(jill.CalculateDirection(number_of_board_directions));

        if(background_system.trigger_manager.has_trigger_ID_changed){

            ChangeCameraAngle();
            background_system.trigger_manager.has_trigger_ID_changed = false;
        }

        if(is_new_system_active && jill.have_we_switched_direction){

                if(background_system.trigger_manager.IsArrowPointingToAZero(jill.direction)){

                    return;
                }

                jill.have_we_switched_direction = false;
                ChangeCameraAngle();

            

        }

    }

    void Awake()
    {

        if (main_camera != null)
        {
            int width = main_camera.pixelWidth;
            int height = main_camera.pixelHeight;

            Debug.Log("Camera Dimensions: " + width + "x" + height);
        }
        else
        {
            Debug.LogWarning("No main camera found in the scene.");
        }

        buttons[0].onClick.AddListener(ToggleNewTriggersMeshRenderers);

        buttons[1].onClick.AddListener(SwitchScene);

        if(SceneManager.GetActiveScene().name == "U_Corridor"){

            AddMethodsToButtons();

            buttons[7].gameObject.SetActive(false);
            buttons[0].gameObject.SetActive(false);

            data_stuff_to_toggle.Add(buttons[4].gameObject);

            background_system.board.InitialiseBoard();

            ToggleBoard();

            data_stuff_to_toggle.Add(background_system.board.active_board);

                ChangeColor(data_stuff_to_toggle[0], Color.black);
        }else{

            is_new_system_active = true;
        }

        jill.number_of_board_directions = 16;


        background_system.InsertTriggerManager();

        background_system.trigger_manager.has_trigger_ID_changed = true;

        background_system.trigger_manager.trigger_ID = 1;

    }

    void ToggleNewTriggersMeshRenderers(){

        background_system.trigger_manager.ToggleTriggersMeshRenderers();
    }

    void AddMethodsToButtons(){

        buttons[2].onClick.AddListener(ToggleSystem);
        buttons[3].onClick.AddListener(ToggleBoard);
        buttons[4].onClick.AddListener(ToggleBoardType);
        buttons[5].onClick.AddListener(TogglePatrol);
        buttons[6].onClick.AddListener(ToggleOcclusion);
        buttons[7].onClick.AddListener(SwitchCameraDirections);

    }

    public void ToggleOcclusion(){

       occluder.enabled = !occluder.enabled;
    }
    public void TogglePatrol(){

        foreach(Zombie zombie in zombies){

            zombie.are_we_patrolling = !zombie.are_we_patrolling;
        }
    }

     public void SwitchScene(){

        if(SceneManager.GetActiveScene().name == "U_Corridor"){

            SceneManager.LoadScene("Lisa_Cave");
        }else{

            SceneManager.LoadScene("U_Corridor");
        }
    }
  
    public void ToggleBoardType(){

        if(!is_board_active){

            return;
        }

        background_system.board.SwitchActiveBoard();

        background_system.trigger_manager.are_we_using_8_board = !background_system.trigger_manager.are_we_using_8_board;

        data_stuff_to_toggle[2] = background_system.board.active_board;

    }

    public void SwitchCameraDirections(){

        background_system.trigger_manager.SwitchNewTriggerDirections();
    }

    public void ToggleBoard(){

        if(is_board_active){

            foreach(GameObject go in data_stuff_to_toggle){

                go.SetActive(false);
            }

            buttons[4].gameObject.SetActive(false);

            is_board_active = false;

        }else{

             foreach(GameObject go in data_stuff_to_toggle){

                go.SetActive(true);
            }

            buttons[5].gameObject.SetActive(true);

            is_board_active = true;
        }
    }

    public void ToggleSystem(){

        is_new_system_active = !is_new_system_active;

        background_system.trigger_manager.ToggleSystemsActiveState();

        buttons[7].gameObject.SetActive(!buttons[7].gameObject.activeSelf);
        buttons[0].gameObject.SetActive(!buttons[0].gameObject.activeSelf);

        background_system.trigger_manager.has_trigger_ID_changed = true;

    }
    void ChangeColor(GameObject gameObject, Color color)
    {

        Renderer renderer = gameObject.GetComponent<Renderer>();
 
        if (renderer != null && renderer.material != null)
        {
            renderer.material.color = color;
        }

    }

}


