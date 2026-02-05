using System.Collections.Generic;
using UnityEngine;

public class CameraPositionsManager : MonoBehaviour
{

    readonly Dictionary<int, GameObject> camera_positions = new();

    void Awake(){

        int number_of_children = transform.childCount;

        for(int i = 1; i <= number_of_children; i++){

            GameObject position = transform.Find("camera_" + i).gameObject;

            camera_positions.Add(i, position);

        }
    }

    public GameObject GetCameraFromID(int ID){

        return camera_positions[ID];
    }

}
