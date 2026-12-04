using UnityEngine;

public class Checkpoint : MonoBehaviour
{
   [SerializeField] AudioClip checkpointClip;
   [SerializeField] Renderer flagRenderer;
   bool activated;
   void OnTriggerEnter(Collider other){
    if(other.CompareTag("Player")){
            if(activated){
               return;
            }
            else{
               other.GetComponent<AudioSource>().PlayOneShot(checkpointClip);
               activated = true;
            }
            BallController ball = other.GetComponent<BallController>();
            ball.SetCheckPoint(transform);
            flagRenderer.material.color = Color.green;
        }
   }
}
