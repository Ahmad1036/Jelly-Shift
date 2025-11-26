using UnityEngine;

public class moveplyer : MonoBehaviour
{
    public float movementSpeed = 20f;
    void Update(){

        transform.Translate(Vector3.forward * movementSpeed * Time.deltaTime);
    }
}
