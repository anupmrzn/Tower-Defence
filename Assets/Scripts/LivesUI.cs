using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LivesUI : MonoBehaviour
{
    public TextMeshProUGUI livesText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //UpdateLives(2f);
        livesText.GetComponent<TextMeshProUGUI>().text = "Lives: " + PlayerStats.lives.ToString();
    }

    IEnumerator UpdateLives(float time)
    {
        yield return new WaitForSeconds(time);
        livesText.GetComponent<TextMeshProUGUI>().text = "Lives: " + PlayerStats.lives.ToString();
    }
}
