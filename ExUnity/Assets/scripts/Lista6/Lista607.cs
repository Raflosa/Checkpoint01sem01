using UnityEngine;

public class Lista607 : MonoBehaviour
{

    [SerializeField] int energia;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (energia > 80)
        {
            if (energia == 100)
            {
                print("Energia máxima");
            }
            else
            {
                print("Energia alta");
            }
        }
        else
        {
            if (energia > 40)
            {
                print("Energia média");
            }
            else
            {
                print("Energia baixa");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
