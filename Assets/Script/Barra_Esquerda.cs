using UnityEngine;
using UnityEngine.InputSystem;
public class  Barra_esquerda : MonoBehaviour
{
    public float velocidade = 5f;
    public float limite_cima = 2.97f;
    public float limite_baixo = -3.06f;

    void Update()
    {
       
        //Verifica se há um teclado 
        //Se não houver teclado detectado, sai do método Update prematuramente
        if (Keyboard.current == null) return;
        float movimento = 0f;
        //Percebe uma tecla sendo pressionada e executa
        if (Keyboard.current.qKey.isPressed)
        {
            //movimenta para esquerda
            movimento = 1f;
            Debug.Log("Seta superior presionada");
        }
        if (Keyboard.current.zKey.isPressed)
        {
            //movimenta para direita
            movimento = -1f;
            Debug.Log("Seta inferior presionada");
        }
        //Aplica o movimento na posição
        if (movimento != 0f)
        {
            //Calcula a nova posição
            Vector3 novaposicao = transform.position + new Vector3(0, movimento * velocidade * Time.deltaTime, 0);
            //Limita o movimento entre valor mínimo e máximo
            novaposicao.y = Mathf.Clamp(novaposicao.y, limite_baixo, limite_cima);
            //Coloca um nova posição
            transform.position = novaposicao;
        }
    }
}