using Unity.VisualScripting;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    //Offset to the player
    [SerializeField] private float x=0;
    [SerializeField] private float y=4.5f;
    [SerializeField] private float z=-4f;


    void Update()
    {
        transform.position = player.transform.position + new Vector3(x,y,z);
    }
}
