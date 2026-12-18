//Script that makes an enemy patrol 4 points but if set to chase it will for the player
using UnityEngine;

public class EnemyMovement4points : MonoBehaviour
{
   //the 4 patrol points
    public Transform[] patrolPoints;
   //movement speed
    public float moveSpeed;
    public int patrolDestination;
   //player the enemy chases
    public Transform playerTransform;
  //True = enemy chases the player, false = patrol 
    public bool isChasing;
    Rigidbody2D rb;
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
    }
     //if theres no player nothing happens
    void Update()
    {
        if (playerTransform == null)
            return;
                    //Chasing
        if (isChasing)
        {

        //player is left
            if (transform.position.x > playerTransform.position.x)
            {
                transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            }
        //player is right
            if (transform.position.x < playerTransform.position.x)
            {
                transform.position += Vector3.right * moveSpeed * Time.deltaTime;
            }
       //player is above
            if (transform.position.y < playerTransform.position.y)
            {
                transform.position += Vector3.up * moveSpeed * Time.deltaTime;
            }
       //player is below
            if (transform.position.y > playerTransform.position.y)
            {
                transform.position += Vector3.down * moveSpeed * Time.deltaTime;
            }
        }
        else
        {

        //patrol mode
        
            Vector2 newPos = Vector2.MoveTowards(rb.position, patrolPoints[patrolDestination].position, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);
        //moving to point 0
            if (patrolDestination == 0)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[0].position,
                    moveSpeed * Time.deltaTime
                );

               

                if (Vector2.Distance(transform.position, patrolPoints[0].position) < 2f)
                {
                    patrolDestination = 1;
                }
            }
          //move to point 1
            if (patrolDestination == 1)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[1].position,
                    moveSpeed * Time.deltaTime
                );

        

                if (Vector2.Distance(transform.position, patrolPoints[1].position) < 2f)
                {
                    patrolDestination = 2;
                }
            }
          //move to point 2
            if (patrolDestination == 2)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[2].position,
                    moveSpeed * Time.deltaTime
                );

          

                if (Vector2.Distance(transform.position, patrolPoints[2].position) < 2f)
                {
                    patrolDestination = 3;
                }
            }
        //head to point 3
            if (patrolDestination == 3)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    patrolPoints[3].position,
                    moveSpeed * Time.deltaTime
                );

             //loop back to point 0
                if (Vector2.Distance(transform.position, patrolPoints[3].position) < 2f)
                {
                    patrolDestination = 0;
                }
            }
        }
    }
}
