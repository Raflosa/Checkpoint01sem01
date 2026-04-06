using UnityEngine;

public class Lista507 : MonoBehaviour
{
    [SerializeField] int nivel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (nivel <= 10)
        {
            print("Iniciante");
        }
        else if (nivel <= 20)
        {
            print("Intermediário");
        }
        else if (nivel > 20)
        {
            print("Avançado");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
