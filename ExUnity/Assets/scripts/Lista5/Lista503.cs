using UnityEngine;

public class Lista503 : MonoBehaviour
{
    [SerializeField] int vida;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (vida > 0)
        {
            print("Jogador vivo");
        }
        else if (vida < 0)
                {
            print("Game Over");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
