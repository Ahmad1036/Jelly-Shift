using UnityEngine;

public class collidescript : MonoBehaviour
{
    public Vector3 startPosition = new Vector3(0f, 0.5f, -20f);

    void OnCollisionEnter(Collision collision){
        if (collision.gameObject.tag == "Hurdle")
        {
            transform.position = startPosition;
        }
    }
}
