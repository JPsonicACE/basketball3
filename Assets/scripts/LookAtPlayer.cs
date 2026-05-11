using UnityEngine;
using static Pcontroller;

public class LookAtPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform Player;
    public bool twoD = false;
    // Update is called once per frame

    private void Start()
    {
        if(Player == null)
            Player= PlayerCrt.transform;

    }
    void LateUpdate()
    {
        if (twoD)
        {
            Vector3 targetPosition = new Vector3(Player.position.x, transform.position.y, Player.position.z);
            transform.LookAt(targetPosition, Vector3.up);
        }
        else
        {
            transform.LookAt(Player.position, Vector3.up);
        }
    }
}
