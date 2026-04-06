using UnityEngine;

public class Lista609 : MonoBehaviour
{
    [SerializeField] int nivel;
    [SerializeField] int equipamento;
    [SerializeField] int raro;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (nivel > 20)
        {
            if (equipamento == raro)
            {
                print("Pronto para o boss");
            }
            else
            {
                print("Arriscado enfrentar o boss");
            }
        }
        else
        {
            print ("Muito fraco para o boss");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
