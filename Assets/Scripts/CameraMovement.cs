using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    //controls to move the camera
    [SerializeField]
    InputActionReference moveY;
    float moveDistY;

    //controls to zoom the camera
    [SerializeField]
    InputActionReference zoom;
    float zoomDist;

    //the transform of the camera
    Transform Camera;

    //set the transform above to the camera object's transform
    private void Start() {
        Camera = transform.GetChild(0);
    }


    // Update is called once per frame
    void Update() {
        //read the value of the inputs from the controls
        moveDistY = moveY.action.ReadValue<float>();
        zoomDist = zoom.action.ReadValue<float>();

        //rotate the parent object if move is being pressed
        transform.Rotate(0, moveDistY * Time.deltaTime * 200, 0);
        //move the camera transform forward or backward if the zoom keys are pressed
        Camera.position += zoomDist * Time.deltaTime * 100 * Camera.forward;
        
    }
}
