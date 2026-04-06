using UnityEngine;

public class Lista201 : MonoBehaviour
{
    

    [SerializeField] private int personagemXP;
    [SerializeField] private int inimigosPequenos = 3;
    [SerializeField] private int inimigosMedios = 2;
    [SerializeField] private int inimigosChefes = 1;

    [SerializeField] private int XPinimigosPequenos = 10;
    [SerializeField] private int XPinimigosMedios = 25;
    [SerializeField] private int XPinimigosChefes = 100;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
            personagemXP = (inimigosPequenos * XPinimigosPequenos) + (inimigosMedios * XPinimigosMedios) + (inimigosChefes * XPinimigosChefes);
            print(" XP total ganho pelo personagem: " + personagemXP);
        
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
