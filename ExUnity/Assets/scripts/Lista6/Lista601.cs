using UnityEngine;

public class Lista601 : MonoBehaviour
{
    [SerializeField] private int nivel;
    [SerializeField] private int xp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (nivel >= 10)
        {
            if (xp >= 1000)
            {
                print("Jogador experiente");
            }
            else
            {
                print("Jogador em evolução");
            }
        }

        else
        {
            if (xp >= 200)
            {
                print("Jogador iniciante avançado");
            }
            else
            {
                print("jogador iniciante");
            }
        }
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
