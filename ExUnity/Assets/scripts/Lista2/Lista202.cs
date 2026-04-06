using UnityEngine;

public class Lista202 : MonoBehaviour
{
    

    [SerializeField] int danoBase = 15;
    [SerializeField] int bonusArma = 5;
    [SerializeField] int bonusTemporario = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int danoFinal = (danoBase + bonusArma) * bonusTemporario;
        print(" O dano final do ataque é: " + danoFinal);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
