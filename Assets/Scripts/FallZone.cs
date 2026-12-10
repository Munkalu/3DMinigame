using UnityEngine;

public class FallZone : MonoBehaviour
{
    [SerializeField] AudioClip pebbleDeath;
    void OnTriggerEnter(Collider other){
        if(other.CompareTag("Player")){
            BallController ball = other.GetComponent<BallController>();
            other.GetComponent<AudioSource>().PlayOneShot(pebbleDeath);
            ball.Respawn();
            GameManager.Instance.LoseLife();
        }
    }
}
