using UnityEngine;

public class Lista608 : MonoBehaviour
{
    [SerializeField] int reputação;
    [SerializeField] int ouro;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (reputação > 70)
        {
            if (ouro > 100)
            {
                print("Acesso VIP");   
            }
            else
            {
                print("Acesso amigável");
            }
        }
        else
        {
            if (reputação > 30)
            {
                print("Neutro");
            }
            else
            {
                print("Hostil");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
