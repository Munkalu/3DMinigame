using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float smoothTime = .3f;
    [SerializeField] float fallLimitY = -1f;
    Vector3 offset;
    Vector3 velocity;
    Quaternion fixedRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - target.position;
        fixedRotation = transform.rotation;
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if(target.position.y < fallLimitY){
            return;
        }
        Vector3 goal = target.position + offset;
        goal.y = transform.position.y;
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
        transform.rotation = fixedRotation;
    }

}
