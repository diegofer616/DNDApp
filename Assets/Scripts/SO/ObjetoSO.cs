using UnityEngine;

[CreateAssetMenu(fileName = "ObjetoSO", menuName = "Scriptable Objects/ObjetoSO")]
public class ObjetoSO : ScriptableObject
{
    public string nombre;
    public float peso;
    public int precio;
    public int tipoMoneda; // 0: PPT, 1: PO, 2: PE, 3: PP, 4: PC

}
