using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private float tiempo;
    private TextMeshProUGUI timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        tiempo +=Time.deltaTime;
        timer.text=((int)tiempo).ToString();
    }
}
