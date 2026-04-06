using UnityEngine;

public class Lista509 : MonoBehaviour
{
    [SerializeField] bool temChave;
    [SerializeField] int nivel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (temChave == true && nivel > 5)
        {
            print("Acesso liberado");
        }
        else 
            {
            print("Acesso negado");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
