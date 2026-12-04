using UnityEngine;

public class Seed : MonoBehaviour
{
   [SerializeField] AudioClip collectClip;
   void OnTriggerEnter(Collider other){
    if(other.CompareTag("Player")){
            GameManager.Instance.AddSeed();
            other.GetComponent<AudioSource>().PlayOneShot(collectClip);
            Destroy(gameObject);
            
        }
   }
}
