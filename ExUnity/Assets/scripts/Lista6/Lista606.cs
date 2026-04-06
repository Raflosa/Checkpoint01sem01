using UnityEngine;

public class Lista606 : MonoBehaviour
{
    [SerializeField] int inimigosDerrotados;
    [SerializeField] int tempo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (inimigosDerrotados >= 10)
        {
            if (tempo < 5)
            {
                print("Missão perfeita");
            }
            else
            {
                print("Missão completa");
            }
        }
        else
        {
            if (inimigosDerrotados >= 10)
            {
                print("Missão parcial");
            }
            else
            {
                print("Missão falhou");
            }
        } 
            
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
