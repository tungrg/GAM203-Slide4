using TMPro;
using UnityEngine;

public class DetectPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static int score = 0;
    TextMeshProUGUI textMeshPro;

    void Start()
    {
        textMeshPro = GameObject.FindGameObjectWithTag("Score").GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Detected!");
            Destroy(gameObject);
            AddScore();
        }
        

    }
    public void AddScore()
    {
        score++;
        if (textMeshPro != null)
            textMeshPro.text = "Score: " + score.ToString();
    }


}
