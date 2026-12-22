using UnityEngine;

public class EnemyPrefab : MonoBehaviour
{
    public GameObject[] prefabs;      // 0 = EnemyWhite, 1 = EnemyBlue, 2 = EnemyRed
    public int linhas = 4;
    public int colunas = 11;
    public float espacamentoX = 1.4f;
    public float espacamentoY = 1.2f;

    void Start()
    {
        GerarFormacao();
    }

    void GerarFormacao()
    {
        // centraliza o grupo em volta do Manager
        float origemX = -(colunas - 1) * espacamentoX / 2f;

        for (int linha = 0; linha < linhas; linha++)
        {
            // fileira 0 = EnemyWhite (topo), 1 = EnemyBlue, 2 = EnemyRed (base)
            GameObject prefabDaLinha = prefabs[linha];

            for (int coluna = 0; coluna < colunas; coluna++)
            {
                float x = origemX + coluna * espacamentoX;
                float y = -linha * espacamentoY;

                Vector3 posicao = transform.position + new Vector3(x, y, 0f);

                // o último parâmetro (transform) faz o inimigo nascer como filho do Manager
                Instantiate(prefabDaLinha, posicao, Quaternion.identity, transform);
            }
        }
    }
}
