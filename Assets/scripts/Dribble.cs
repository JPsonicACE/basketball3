
using Unity.VisualScripting;
using UnityEngine;
using static ScoreManager;


public class Dribble : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  
    Transform playerCamera;
    [Header("Ref")]
    public GameObject Ball;
    Transform BallTransform;
    Rigidbody BallRB;
    Pcontroller PC;
    public GameObject BallHighlight;

    public AudioSource AudioSource;
    public AudioClip Inhale;
    public AudioClip Exhale;

    public Transform floorRef;

    public Transform ControlCenter;
    public Transform GrabCenter;

    [Header("Shooting")]
    public float shootSpeed = 4f;
    public float spinningCorrection = 1f;
    public float angleShootHigher;

    [Header("Dribbling")]
    public float dribbleForce = 1;
    public float dribbleForceRisingApha = 1;

    public float downSpeedLimit = 10f;
    public float pickUpSpeed = 7f;
    public float pushDownHeightLimit = 0.3f;

    public float catchRange=1f;

    public bool InPossesion;
    public bool gettingGRab = false;
    public bool dribbling = false;

    [Header("Magnetic Grab")]
    public float grabSpring = 35f;
    public float grabDamping = 8f;
    public float grabMaxSpeed = 12f;
    public float grabStopDistance = 0.3f;
    public float grabFriction = 2f;

    [Header("Controlled Force")]
    public float ctrSpring = 35f;
    public float ctrDamping = 8f;
    public float ctrbMaxSpeed = 12f;
    public float slackDistance = 1f;
    public float slackFactor = 0.5f;

    public static Dribble DribbleInstance;

    private void Awake()
    {
   
        DribbleInstance = this;
    }

    void Start()
    {
        BallTransform = Ball.transform;
        BallRB = Ball.GetComponent<Rigidbody>();
        PC =GetComponent<Pcontroller>();
        playerCamera = Camera.main.transform;

    }

    // Update is called once per frame
    void Update()
    {
        CheckToPossess();



        DribbleInputs();
    }
    private void FixedUpdate()
    {
        
        DribbleForce();
        ControllingForce();
    }

    Vector3 forwardAdjustement =Vector3.zero;
    void ControllingForce()
    {

        if (InPossesion && PC.isDashing)
        {
           

            Vector3 ballVelo = BallRB.linearVelocity;
            ballVelo.y = 0;

          

            BallRB.AddForce(PC.horizontalVelocity - ballVelo, ForceMode.VelocityChange);
            return;
        }

        if (InPossesion && !gettingGRab)
        {

            float dot = Vector3.Dot(PC.horizontalVelocity, transform.forward) / PC.walkSpeed;
            if (dot > 0)
            {
                forwardAdjustement = Mathf.Clamp01(dot) * transform.forward*0.1f;
            }
            else
            {
                forwardAdjustement = Mathf.Clamp01(dot) * transform.forward;
            }

            

            Vector3 distToBall = (ControlCenter.position+ forwardAdjustement) - BallTransform.position;
            distToBall.y = 0;
            float distToBallDistance = distToBall.magnitude;

            float slackFct = 1;
            if (distToBallDistance < slackDistance)
                slackFct = Mathf.Pow((distToBallDistance / slackDistance),slackFct);


            Vector3 desiredVelocity = distToBall.normalized * ctrbMaxSpeed* slackFct;
            desiredVelocity *= Mathf.Clamp01(distToBallDistance);

            Vector3 velo2d = BallRB.linearVelocity;
            velo2d.y = 0;

            Vector3 velocityChange = desiredVelocity - velo2d;

            Vector3 force = velocityChange * ctrSpring* slackFct;
            force -= velo2d * ctrDamping * slackFct;

            BallRB.AddForce(force, ForceMode.Acceleration);
            
        }
       

    }

    float shootCooldown = -1;
    void DribbleInputs()
    {
        if (InPossesion)
        {
           
            if (Input.GetKey(KeyCode.Mouse1))
            {
                if(!gettingGRab)
                    AudioSource.PlayOneShot(Inhale);

                gettingGRab = true;
                if (Input.GetKey(KeyCode.Mouse0))
                {                
                    ShootBall();
                    return;
                }
            }
            else
            {          
                gettingGRab = false;
            }
            if (Input.GetKey(KeyCode.Mouse0) && !gettingGRab)
            {
                dribbling = true;
            }
            else
                dribbling = false;

        }
        
    }

    void ShootBall() 
    {
        gettingGRab = false;
        dribbling = false;
        InPossesion = false;

        BallRB.angularDamping = 0;

        RaycastHit hit;

        Vector3 shootVelo = playerCamera.forward;

        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, 100f,5))
        {
            Vector3 hitPosition = hit.point;

            Vector3 directTravel = (hitPosition - BallTransform.position);
            float dist = directTravel.magnitude;

            float time = dist / shootSpeed;
            float vitesseSecretBonus = (time+Time.fixedDeltaTime)*0.5f*-Physics.gravity.y;

            shootVelo = directTravel.normalized * shootSpeed + Vector3.up * vitesseSecretBonus;

            float size = 0.2f;
            float duration = 5f;
            Debug.DrawLine(hitPosition - Vector3.up * size, hitPosition + Vector3.up * size, Color.red, duration);
            Debug.DrawLine(hitPosition - Vector3.right * size, hitPosition + Vector3.right * size, Color.red, duration);
            Debug.DrawLine(hitPosition - Vector3.forward * size, hitPosition + Vector3.forward * size, Color.red, duration);
        }
    

        bool hittingGoal = false;
        if (hit.collider != null && hit.collider.gameObject.CompareTag("Goal"))
        {
            Transform goal = hit.collider.gameObject.transform;
            Vector3 goalNormal= goal.forward;
            Vector3 goalPosBottom = goal.transform.position - Vector3.up * goal.localScale.y * 0.5f;

            Vector3 hitToBottom = (hit.point - goalPosBottom);

            Vector3 rotAxis = Vector3.Cross(hitToBottom.normalized, goalNormal);

            BallRB.angularVelocity= rotAxis * Mathf.PI*6* Mathf.Min(hitToBottom.magnitude* spinningCorrection, spinningCorrection);
            hittingGoal = true;

        }

        if (!hittingGoal)
        {
            Vector3 directTravel = (hit.point - BallTransform.position);
            shootVelo = directTravel.normalized * shootSpeed*1.4f;

            shootVelo = Vector3.RotateTowards(shootVelo, Vector3.up, angleShootHigher * Mathf.Deg2Rad, 0);
        }



        BallRB.linearVelocity = shootVelo;

        Vector3 relativeShootVelo = (shootVelo - (PC.horizontalVelocity + PC.verticalVelocity));
        shootCooldown = (catchRange+0.2f) / relativeShootVelo.magnitude;
        shootCooldown = Mathf.Min(1, shootCooldown);

        ScoreM.ThrowTime();
    }


    void CheckToPossess()
    {
        if (InPossesion == false && shootCooldown < 0 )
        {
            Vector3 distToBall = BallTransform.position - playerCamera.position;
            bool inFront = Vector3.Dot(distToBall, playerCamera.forward) > 0;
            bool inRange =  distToBall.sqrMagnitude < catchRange * catchRange;

            if (inFront && inRange)
            {
                BallHighlight.SetActive(true);

                if((Input.GetKey(KeyCode.Mouse1) || Input.GetKey(KeyCode.Mouse0)))
                {
                    BallHighlight.SetActive(false);
                    InPossesion = true;
                }

               
            }
            else
            {
                BallHighlight.SetActive(false);
            }
        }

        if (shootCooldown > 0)
            shootCooldown -= Time.deltaTime;
      
    }

    public void DribbleForce()
    {
        if (InPossesion)
        {
            if (dribbling)
            {
                if (floorRef.position.y > BallTransform.position.y && Mathf.Abs(BallRB.linearVelocity.y) < 0.1f)
                {
                    Vector3 velo = BallRB.linearVelocity;
                    velo.y = pickUpSpeed;
                    BallRB.linearVelocity = velo;
                }
                else if (BallTransform.position.y > pushDownHeightLimit || BallRB.linearVelocity.y < 0)
                {
                    if (BallRB.linearVelocity.y > -downSpeedLimit)
                    {
                        if (BallRB.linearVelocity.y > 0)
                        {
                            BallRB.AddForce(-Vector3.up * dribbleForce * dribbleForceRisingApha, ForceMode.Acceleration);
                        }
                        else
                        {
                            BallRB.AddForce(-Vector3.up * dribbleForce, ForceMode.Acceleration);
                        }
                    }
                        
                }
            }

            if (gettingGRab)
            {
                Vector3 grabCenter = GrabCenter.position;

                if (grabCenter.y - playerCamera.position.y > -0.15)
                {
                    grabCenter.y = playerCamera.position.y - 0.15f;
                }

                float dot = Vector3.Dot(PC.horizontalVelocity, transform.forward) / PC.walkSpeed;
                if (dot >= 0 && grabCenter.y>1)
                {
                    float alpha = Mathf.Lerp(0, 1, (grabCenter.y - 1) / 2.6f);
                    Debug.Log("grabCenter" + grabCenter.y);
                    grabCenter += (Mathf.Clamp01(dot) * 0.3f + alpha * 0.5f )*transform.forward;
                   
                }


                Vector3 toGrab = grabCenter - BallTransform.position;
                float distance = toGrab.magnitude;


                Vector3 desiredVelocity = toGrab.normalized * grabMaxSpeed;
                desiredVelocity *= Mathf.Clamp01(distance);

                Vector3 velocityChange = desiredVelocity - BallRB.linearVelocity;

                Vector3 force = velocityChange * grabSpring;
                force -= BallRB.linearVelocity * grabDamping;

                BallRB.AddForce(force, ForceMode.Acceleration);
                if (distance < grabStopDistance)
                {
                    BallRB.angularDamping = grabFriction;
                }
               
               
            }
            else
            {
                BallRB.angularDamping = 0.05f;
            }
        }
    }


    /*
    
     horizontalVelo = (ControlCenter.position - lastHorizontalPos) / Time.fixedDeltaTime;
        horizontalVelo.y = 0;
        lastHorizontalPos = ControlCenter.position;
    if (InPossesion && !gettingGRab)
{

    

    Vector3 distToBall = ControlCenter.position - BallTransform.position;
    distToBall.y = 0;

    veloHori += Vector3.ClampMagnitude(horizontalVelo - veloHori, PC.acceleration * accelOfsset * Time.fixedDeltaTime);

    Vector3 velo = new Vector3(veloHori.x, BallRB.linearVelocity.y, veloHori.z);

    velo += Vector3.ClampMagnitude(distToBall / centerSpeedDivider, maxCenterSpeed);

    BallRB.linearVelocity = velo;
}*/
}
