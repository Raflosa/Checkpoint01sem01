using UnityEngine;

public class Lista605 : MonoBehaviour
{
    [SerializeField] int raridade;
    [SerializeField] int sorte;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (raridade == 3)
        {
            if (sorte > 80)
            {
                print("Item lendário++"); 
            }
            else
            {
                print("Iten lendário");
            }
        }
        else if (raridade == 3)
        {
            if (sorte > 50)
            {
                print("Item raro bom");
            }
            else
            {
                print("Item raro comum");
            }
        }
        else
        {
            print("Item comum");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
