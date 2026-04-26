using UnityEngine;

[CreateAssetMenu(fileName = "ArmasSO", menuName = "Scriptable Objects/ArmasSO")]
public class ArmasSO : ObjetoSO
{
    public Sprite dado;
    public string tipoArma;
    [TextArea]
    public string propiedades;
    public string maestria;
}
