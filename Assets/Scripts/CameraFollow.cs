using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    private float speed = 5f;
    

    // Update is called once per frame
    void Update()
    {
        MoveCamera();
    }

    void MoveCamera()
    {
        Vector3 newPos = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, speed * Time.deltaTime);
    }
}
