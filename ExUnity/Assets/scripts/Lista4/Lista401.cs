using UnityEngine;

public class Lista401 : MonoBehaviour
{
    public int vida = 100;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (vida > 0)
        {
            print(" O personagem está vivo");
        }
        else
        {
            print(" Game Over ");
          
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
