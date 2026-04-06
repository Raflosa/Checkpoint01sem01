using Unity.VisualScripting;
using UnityEngine;

public class Lista501 : MonoBehaviour
{
    /*
     * Crie um script que receba um número inteiro e informe:
• Se é maior que 0 → "Número positivo"
• Se é menor que 0 → "Número negativo"
• Caso contrário → "Zero" 
     */

    int numero; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (numero > 0 )
        {
            print("Número positivo");
        }
        else if (numero < 0)
        {
            print("Número negativo");
        }
        else
        {
            print("Zero");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
