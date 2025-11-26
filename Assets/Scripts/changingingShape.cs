using UnityEngine;

using System.Collections.Generic;

public class changingingShape : MonoBehaviour
{
    public List<GameObject> shaeShiftings;
    public int indx = 0;
    void Start(){


        shaeShiftings[0].SetActive(true);
    }



    void Update(){

        if (Input.GetKeyDown(KeyCode.Space)){


            shaeShiftings[indx].SetActive(false);
            indx = indx + 1;
            
            if (indx >= shaeShiftings.Count){

                indx = 0;



            }
            shaeShiftings[indx].SetActive(true);
        }
    }
}
