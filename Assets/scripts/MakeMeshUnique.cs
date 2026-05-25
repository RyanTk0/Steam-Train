using UnityEngine;

[ExecuteAlways]
public class MakeMeshUnique : MonoBehaviour
{
    [Header("Clique aqui para criar uma cópia editável do Mesh")]
    public bool tornarMeshUnicoAgora;

    private void OnValidate()
    {
        if (tornarMeshUnicoAgora)
        {
            tornarMeshUnicoAgora = false;
            TornarMeshUnico();
        }
    }

    public void TornarMeshUnico()
    {
        MeshFilter mf = GetComponent<MeshFilter>();

        if (mf == null)
        {
            Debug.LogError("Esse objeto não tem MeshFilter.");
            return;
        }

        if (mf.sharedMesh == null)
        {
            Debug.LogError("Esse objeto não tem mesh no MeshFilter.");
            return;
        }

        Mesh novoMesh = Instantiate(mf.sharedMesh);
        novoMesh.name = mf.sharedMesh.name + "_CopiaEditavel";

        mf.sharedMesh = novoMesh;

        Debug.Log("Mesh agora é único/editável: " + novoMesh.name);
    }
}