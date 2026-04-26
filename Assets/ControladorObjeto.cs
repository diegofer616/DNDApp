using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class ControladorObjeto : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nombre;
    [SerializeField] TextMeshProUGUI peso;
    [SerializeField] ObjetoSO objeto;
    float pesoKg;
    string nombreO;
    [SerializeField] Button boton;
   

    public void ActualizarDatos(string nombreObjeto, float pesoObjeto)
    {
        nombre.text = nombreObjeto;
        objeto.nombre = nombreObjeto;
        peso.text = pesoObjeto.ToString() + "Kg";
        objeto.peso = pesoObjeto;
    }
    public void EliminarObjeto()
    {
        ObjetosManager.instancia.EliminarObjeto(objeto.nombre, objeto.peso);
        Destroy(gameObject);
        
    }
}
