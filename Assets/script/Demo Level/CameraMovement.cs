using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float lookAhead;
    [SerializeField] private float cameraSpeed;
    [SerializeField] private float lookUp;
    public float offsetX;
    public float offsetY;
    private float Ahead;
    private float currentPosX;

    private void Update()
    {
        float targetY = player.position.y + lookUp + offsetY;

        transform.position = new Vector3(player.position.x + Ahead + offsetX, targetY, transform.position.z);

        Ahead = Mathf.Lerp(Ahead, (lookAhead * player.localScale.x), Time.deltaTime * cameraSpeed);
    }

    public void MoveCamera(Transform moveCamera)
    {
        currentPosX = moveCamera.position.x;
    }
}