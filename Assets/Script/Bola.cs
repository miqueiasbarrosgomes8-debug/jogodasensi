using System.ComponentModel.Design;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bola : MonoBehaviour
{
    public Rigidbody2D meuRB;

    private Vector2 Minha_Velocidade;

    public float velocidade = 8f;

    public bool jogando;
    private gameManager gManagerScript;
    public AudioClip som1; //Referência ao som de colisão
    public AudioClip som2;

    void Start()
    {
        gManagerScript = GameObject.Find("GameManager").GetComponent<gameManager>();
        int direcao = Random.Range(0, 4);

        if (direcao == 0)
        {
            Minha_Velocidade.x = velocidade;
            Minha_Velocidade.y = velocidade;
        }
        else if (direcao == 1)
        {
            Minha_Velocidade.x = -velocidade;
            Minha_Velocidade.y = velocidade;
        }
        else if (direcao == 2)
        {
            Minha_Velocidade.x = -velocidade;
            Minha_Velocidade.y = -velocidade;
        }
        else if (direcao == 3)
        {
            Minha_Velocidade.x = velocidade;
            Minha_Velocidade.y = -velocidade;
        }
        meuRB.linearVelocity = Minha_Velocidade;
        // jogando = true;
    }

    void Update()
    {

        Keyboard keyboard = Keyboard.current;
        if (keyboard.spaceKey.isPressed && !jogando)
        {
            Start();
            Debug.Log("Tecla de espaço pressionada");
        }

    }


    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.gameObject.tag == "Barra_Direiita")
        {
            meuRB.linearVelocity = Vector2.zero;
            transform.position = Vector3.zero;
            jogando = false;
            gManagerScript.pontuacao1 += 1;
        }

        if (outro.gameObject.tag == "barra_esquerda")
        {
            meuRB.linearVelocity = Vector2.zero;
            transform.position = Vector3.zero;
            jogando = false;
            gManagerScript.pontuacao2 += 1;
        }
    }
    
    private void OnCollisionEnter2D(Collision2D colisao)
    {
        if (colisao.gameObject.tag == "Parede")
        {
            AudioSource.PlayClipAtPoint(som2, transform.position);
        }
        else
        {
            AudioSource.PlayClipAtPoint(som1, transform.position);
        }
    }
    
}