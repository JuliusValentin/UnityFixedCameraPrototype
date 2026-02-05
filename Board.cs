using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Board : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject _8_board;
    public GameObject _16_board;
    readonly Dictionary<GameObject, int> boards = new();
    public GameObject active_board;
    public void InitialiseBoard(){

        active_board = _16_board;

        boards.Add(_16_board, 16);
        boards.Add(_8_board, 8);

        _8_board.SetActive(false);
        _16_board.SetActive(true);
        active_board.SetActive(false);
    }

    public void SwitchActiveBoard(){

        if(active_board == _16_board){

            _16_board.SetActive(false);
            _8_board.SetActive(true);
            active_board = _8_board;
        }else{

            _16_board.SetActive(true);
            _8_board.SetActive(false);
            active_board = _16_board;     
        }
    }

     public void UpdatePosition(Vector3 position){

        if(SceneManager.GetActiveScene().name != "U_Corridor"){

            return;
        }

        position.y = active_board.transform.position.y;
        active_board.transform.position = position;
    }


}
