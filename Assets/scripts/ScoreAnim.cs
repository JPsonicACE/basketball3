using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ScoreAnim : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI Txtpro;


    public float riseNbTime =1;
    public float destroyTime = 0.5f;
    public float riseSpeed =1;
    float time = 0;
    public int from = 0;
    public int to = 100;
    int current=0;

    public void Setup( int _from , int _to)
    {
        from = _from;
        to = _to;
        time = 0;
        gameObject.SetActive(true);

    }
    // Update is called once per frame
    void Update()
    {
        current = (int)Mathf.Lerp(from, to, time / riseNbTime);
        Txtpro.text = current.ToString();
   
        if (time < riseNbTime)
        {
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        }

        if(time > destroyTime + riseNbTime)
        {
            gameObject.SetActive(false);
            Txtpro.text = "";
        }
        time += Time.deltaTime;
    } 
}
