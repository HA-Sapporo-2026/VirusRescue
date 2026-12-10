using UnityEngine;

namespace VirusRescue
{
    public class CameraMoving : MonoBehaviour
    {
        // カメラの追従速度
        [SerializeField] float cameraSpeed = 1.0f;
        [SerializeField] GameObject playerObject;
        float cameraZ = -10.0f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            transform.position =
                new Vector3(playerObject.transform.position.x, playerObject.transform.position.y, cameraZ);
        }

        // Update is called once per frame
        void Update()
        {
            Vector3 vector = playerObject.transform.position - transform.position;
            transform.position += vector * cameraSpeed * Time.deltaTime;
            transform.position = transform.position + new Vector3(0, 0, cameraZ - transform.position.z);

        }
    }
}