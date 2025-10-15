using UnityEngine;
using Unity.MLAgents;
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    private CharacterController character;
    private Vector3 direction;
    public float coin=0f;
    public float jumpForce = 8f;
    public float gravity = 9.81f * 2f;

    private void Awake()
    {
        character = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        direction = Vector3.zero;
    }

    private void Update()
    {
        direction += gravity * Time.deltaTime * Vector3.down;

        if (character.isGrounded)
        {
            direction = Vector3.down;

            if (Input.GetButton("Jump")) {
                direction = Vector3.up * jumpForce;

            }

        }
        if (Input.GetButton("Down")){
            float newY = direction.y - 0.2f;  // Puoi regolare questa quantità a seconda di quanto vuoi spostare lo sprite
            direction = new Vector3(direction.x, newY, direction.z);
               
        }

        character.Move(direction * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle")) {
            if(other.name=="Coin(Clone)"){
                plus_coin();
                //tolgo il coin
                Vector3 nuovaPosizione = new Vector3(other.transform.position.x, other.transform.position.y, other.transform.position.z-10);
                other.transform.position = nuovaPosizione;
                Destroy(other);
            }else{
                FindObjectOfType<GameManager>().GameOver();
            }
        }
    }
    public void plus_coin(){
        coin=coin+1f;
    }
    public float get_coin(){
        return coin;
    }
    public void reset_coin(){
        coin=0;
    }
}
