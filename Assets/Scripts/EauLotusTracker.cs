using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class EauLotusTracker : MonoBehaviour
{
    [Tooltip("Glisser ici les Transforms des petits lotus / nénuphars (jusqu'à 4)")]
    public Transform[] petitsLotus;

    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;

    private static readonly int NombreLotusID = Shader.PropertyToID("_NombreLotus");
    private static readonly int[] PosLotusIDs = new int[]
    {
        Shader.PropertyToID("_PosLotus1"),
        Shader.PropertyToID("_PosLotus2"),
        Shader.PropertyToID("_PosLotus3"),
        Shader.PropertyToID("_PosLotus4")
    };

    private void OnEnable()
    {
        _renderer = GetComponent<Renderer>();
        _propBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (_renderer == null) _renderer = GetComponent<Renderer>();
        if (_propBlock == null) _propBlock = new MaterialPropertyBlock();

        _renderer.GetPropertyBlock(_propBlock);

        int count = petitsLotus != null ? Mathf.Min(petitsLotus.Length, 4) : 0;
        _propBlock.SetInt(NombreLotusID, count);

        for (int i = 0; i < count; i++)
        {
            if (petitsLotus[i] != null)
            {
                // Convertit la position mondiale du lotus dans l'espace local du cylindre d'eau
                Vector3 localPos = transform.InverseTransformPoint(petitsLotus[i].position);
                _propBlock.SetVector(PosLotusIDs[i], new Vector4(localPos.x, localPos.z, 0f, 0f));
            }
        }

        _renderer.SetPropertyBlock(_propBlock);
    }
}