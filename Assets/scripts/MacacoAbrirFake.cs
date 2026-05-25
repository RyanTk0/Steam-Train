using UnityEngine;

public class MacacoAbrirFake : MonoBehaviour
{
    public float escalaAbertaY = 6f;
    public float alturaAberta = 0.8f;
    public float velocidade = 2f;

    private Vector3 escalaFechada;
    private Vector3 escalaAberta;

    private Vector3 posicaoFechada;
    private Vector3 posicaoAberta;

    private bool aberto = false;

    void Start()
    {
        escalaFechada = transform.localScale;
        escalaAberta = new Vector3(escalaFechada.x, escalaAbertaY, escalaFechada.z);

        posicaoFechada = transform.position;
        posicaoAberta = posicaoFechada + new Vector3(0, alturaAberta, 0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            aberto = !aberto;
        }

        Vector3 escalaDestino = aberto ? escalaAberta : escalaFechada;
        Vector3 posicaoDestino = aberto ? posicaoAberta : posicaoFechada;

        transform.localScale = Vector3.Lerp(transform.localScale, escalaDestino, Time.deltaTime * velocidade);
        transform.position = Vector3.Lerp(transform.position, posicaoDestino, Time.deltaTime * velocidade);
    }

    public void AlternarMacaco()
    {
        aberto = !aberto;
    }
}