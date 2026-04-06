using UnityEngine;

public class Lista508 : MonoBehaviour
{
    [SerializeField] int temperatura;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (temperatura > 30)
        {
            print("Clima quente");
        }
        else if (temperatura >= 15)
        {
            print("Clima agradável");
        }
        else if (temperatura < 15)
        {
            print("Clima frio");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
