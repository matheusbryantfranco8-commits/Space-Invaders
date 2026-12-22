using UnityEngine;

public class EnemyMOve : MonoBehaviour
{

    public float speed = 1f;
    public float limiteEsquerda = -8f;
    public float limiteDireita = 8f;
    public float limiteBaixo = 2f;
    public float limiteCima = 2f;
    public float passo = 0.5f;

    int direction = 1;   
    int direcaoY = -1;   

    void Update()
    {
        if (!RoundFlow.Running) return;
        // 1. movimento do grupo
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        // 2. descobre os extremos do grupo
        if (transform.childCount == 0) return;

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (Transform inimigo in transform)
        {
            Vector3 p = inimigo.position;
            if (p.x < minX) minX = p.x;
            if (p.x > maxX) maxX = p.x;
            if (p.y < minY) minY = p.y;
            if (p.y > maxY) maxY = p.y;
        }

        
        if (direction == 1 && maxX >= limiteDireita)
        {
            Inverter(minY, maxY);
        }
        else if (direction == -1 && minX <= limiteEsquerda)
        {
            Inverter(minY, maxY);
        }
    }

    void Inverter(float minY, float maxY)
    {
        direction *= -1;

        
        if (direcaoY == -1 && minY - passo < limiteBaixo)
        {
            direcaoY = 1;
        }
        else if (direcaoY == 1 && maxY + passo > limiteCima)
        {
            direcaoY = -1;
        }

       
        transform.position += Vector3.up * direcaoY * passo;
    }
}
