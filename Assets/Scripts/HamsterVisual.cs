using UnityEngine;

public class HamsterVisual : MonoBehaviour
{
    [SerializeField] Rigidbody ball;
    [SerializeField] float footOffset = .3f;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    void LateUpdate(){
        transform.position = ball.position + Vector3.down * footOffset;
        Vector3 velocity = ball.linearVelocity;
        velocity.y = 0f;
        anim.SetFloat("Speed", velocity.magnitude);
        if(velocity.magnitude>.1){
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(velocity), 10f *Time.deltaTime);
        }
    }
}
