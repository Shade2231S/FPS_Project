using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 100f;

    float XRotation = 0f;
    float YRotation = 0f;

    public float TopClamp = -90f;
    public float BottomClamp = 90f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        XRotation -= mouseY;

        XRotation = Mathf.Clamp(XRotation, TopClamp, BottomClamp);

        YRotation += mouseX;

        transform.localRotation = Quaternion.Euler(XRotation, YRotation, 0f);
    }
}
