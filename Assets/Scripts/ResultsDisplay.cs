using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ResultsDisplay : MonoBehaviour
{
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] Image[] starImages;
    [SerializeField] GameObject myButton;
    [SerializeField] GameObject pebbleDance;
    [SerializeField] GameObject pebblesDance;
    [SerializeField] AudioClip VictoryMusic;
    [SerializeField] AudioClip LossMusic;
    void Start()
    {
        myButton.SetActive(GameManager.won && GameManager.lastLevel == "Level1");
        pebbleDance.SetActive(GameManager.won);
        pebblesDance.SetActive(GameManager.won);
        for(int i =0; i<3; i++){
            if(i<GameManager.stars){
                starImages[i].color = new Color(1f,0.8f,.2f);
            }
            else{
                starImages[i].color = Color.gray;
            }
            
        } 
        if(GameManager.won){
            titleText.text = "Level Complete!";
            MusicManager.instance.PlayTrack(VictoryMusic);
        }
        else{
            titleText.text = "GAME OVER!";
            MusicManager.instance.PlayTrack(LossMusic);
        }
        statsText.text = "Score: " + GameManager.finalScore +
         "\nSeeds: " + GameManager.seedsResult + "/" + GameManager.totalSeedsResult 
        + "\nTime Taken: " + Mathf.FloorToInt(GameManager.timeTaken/60) + ":" + Mathf.FloorToInt(GameManager.timeTaken%60).ToString("00");
        
    }
}
