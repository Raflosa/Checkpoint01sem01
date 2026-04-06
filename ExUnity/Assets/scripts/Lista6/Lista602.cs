using UnityEngine;

public class Lista602 : MonoBehaviour
{
    [SerializeField] bool arma;
    [SerializeField] int força;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (arma = true)
        {
            if (força > 50)
            {
                print("Ataque forte");
            }
            else
            {
                print("Ataque fraco");
            }
        }
        else
            if (força > 50)
        {
            print("Ataque improvisado forte");
        }
        else
        {
            print("Ataque fraco");
        }

    }
}
