using UnityEngine;

public class Lista203 : MonoBehaviour
{
    [SerializeField] int MagoManaInicial = 100;
        [SerializeField] int BolaDeFogoMana = 30;
    [SerializeField] int RaioMana = 20;
    [SerializeField] int EscudoMana = 25;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int MagoManaFinal = MagoManaInicial - BolaDeFogoMana - RaioMana - EscudoMana;
        print(" O mana final do mago é: " + MagoManaFinal);
    }  


    // Update is called once per frame
    void Update()
    {
        
    }
}
