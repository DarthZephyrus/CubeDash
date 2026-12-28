using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    
    public float jumph;
    public float jumpforce;
    private float jump;
    private Rigidbody rigg;

    public float forwardForce = 2000f;
    public float sidewaysForce = 500f;
    // Start is called before the first frame update
    // Update is called once per frame
    private void Start()
    {
       
        rigg = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (rigg.velocity.y == 0)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rigg.AddForce(rigg.position.x, jump * jumph, rigg.position.z, ForceMode.Impulse);
            }
        }
    }
  
        void FixedUpdate()
        {
          

        if (Input.GetKey("d"))
            {
                rigg.AddForce(sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
            }
            if (Input.GetKey("a"))
            {
                rigg.AddForce(-sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
            }
            if (rigg.position.y < -1f)
            {
                FindObjectOfType<GameManager>().EndGame();
            }
        }

    
}
