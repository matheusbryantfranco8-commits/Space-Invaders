using UnityEngine;

public class PlayerMove : MonoBehaviour
{

    EntityStats entityStats;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        entityStats = GameObject.FindGameObjectWithTag("EntityStats").GetComponent<EntityStats>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!RoundFlow.Running) return;
        
        MovePlayer();


    }

    public void MovePlayer(){
        float moveX = Input.GetAxis("Horizontal") * entityStats.move_speed * Time.deltaTime;
        //float moveY = Input.GetAxis("Vertical") * entityStats.move_speed * Time.deltaTime; codigo caso ele precise andar pra cima e baixo

        transform.Translate(moveX, 0f, 0f);
    }

}
