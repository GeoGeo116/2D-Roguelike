using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    //Offset to the player
    private float x=0;
    private float y=4.5f;
    private float z=-4f;


    void Update()
    {
        transform.position = player.transform.position + new Vector3(x,y,z);
    }
}
