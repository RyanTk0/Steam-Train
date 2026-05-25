using UnityEngine;

public class SacoCarvao : MonoBehaviour
{
    [Header("Ajuste somente quando estiver na mão")]
    public Vector3 posicaoNaMao = Vector3.zero;
    public Vector3 rotacaoNaMao = Vector3.zero;
    public Vector3 escalaNaMao = new Vector3(0.2f, 0.2f, 0.2f);
}