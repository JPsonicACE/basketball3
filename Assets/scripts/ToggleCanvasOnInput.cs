using UnityEngine;

public class ToggleCanvasOnInput : MonoBehaviour
{
    [SerializeField] private Canvas canvasObject;
    [SerializeField] private Rigidbody BallRB;
    [SerializeField] private Pcontroller PC;

    bool doOnce = true;
    void Update()
    {
        if (Input.anyKeyDown && canvasObject.enabled)
        {
            canvasObject.enabled = false;

            if (doOnce)
            {
                BallRB.isKinematic = false;
                doOnce = false;
                PC.enabled = true;
            }
        }
        else
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            canvasObject.enabled = true;
        }


    }
}