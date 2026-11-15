using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    //Offset to the player
    public float x=0;
    public float y=4.5f;
    public float z=-4f;


    void Update()
    {
        transform.position = player.transform.position + new Vector3(x,y,z);
    }
}
