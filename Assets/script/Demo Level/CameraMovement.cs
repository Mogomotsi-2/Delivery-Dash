using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    private float currentPosX;
    [SerializeField] private Transform player;
    [SerializeField] private float lookAhead;
    [SerializeField] private float cameraSpeed;
    private float Ahead;


    private void Update()
    {
       transform.position = new Vector3(player.position.x + Ahead, player.position.y, transform.position.z);
        Ahead = Mathf.Lerp(Ahead, (lookAhead * player.localScale.x), Time.deltaTime * cameraSpeed);

    }
    public void MoveCamera(Transform moveCamera)
    {
        currentPosX = moveCamera.position.x;
    }
}
