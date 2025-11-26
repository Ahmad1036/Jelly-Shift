using UnityEngine;

public class cammovement : MonoBehaviour
{
   public Transform plyer;
    public Vector3 offset = new Vector3(10, 6, -30);
    void LateUpdate()
    {
        if (plyer != null)
        {
     
            transform.position = plyer.position + offset;
            transform.LookAt(plyer);

            
        }
    }
}
