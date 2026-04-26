using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class ObjetosManager : MonoBehaviour
{
    List<ObjetoData> listaObjetos = new List<ObjetoData>();
    [Header("Objeto")]
    public GameObject prefabObjeto;
    public string[] objetos;
    public TMP_InputField inputObjeto;
    public TMP_InputField pesoObjeto;

    [Header("Carga")]
    public TMP_InputField inputFuerza;
    public GameObject contenedorObjetos;
    [SerializeField] GameObject panelEntrada;
    [SerializeField] TextMeshProUGUI pesoCargado;
    float pesoTotal;
    float pesoMaximo = 0;
    float pesoDinero= 0;
    [SerializeField] TextMeshProUGUI CapacidadTexto;

    public static ObjetosManager instancia;
    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //EliminarDatos();
        CargarCarga();
        CargarObjetos();
        if (pesoMaximo == 0)
        {
             panelEntrada.SetActive(true);
        }
        else
        {
            CapacidadTexto.text = "Capacidad de Carga " + pesoMaximo + "kg";
        }
    }

    // Update is called once per frame
    public void IntroducirFuerza()
    {
        Debug.Log("Introducir fuerza");
        int fuerza;
        if (!int.TryParse(inputFuerza.text, out fuerza))
        {
            Debug.Log("Número inválido");
            return;
        }
        pesoMaximo = fuerza * 7.5f;
        CapacidadTexto.text = "Capacidad de Carga " + pesoMaximo + "kg";
    }
    public void AgregarObjeto()
    {
        string entrada = inputObjeto.text;
        float peso;
        if (!float.TryParse(pesoObjeto.text, out peso))
        {
            Debug.Log("Número inválido");
            return;
        }
        if (pesoTotal + pesoDinero + peso > pesoMaximo)
        {
            Debug.Log("No puedes cargar este objeto, excede tu capacidad de carga");
            
            return;
        }
        GameObject nuevo = Instantiate(prefabObjeto, contenedorObjetos.transform);
        nuevo.GetComponent<ControladorObjeto>().ActualizarDatos(entrada, peso);

        ObjetoData nuevoObjeto = new ObjetoData();
        nuevoObjeto.nombre = entrada;
        nuevoObjeto.peso = peso;

        listaObjetos.Add(nuevoObjeto);


        pesoTotal += peso;
        ActualizarCarga();
        GuardarObjetos();
        GuardarCarga();
        //
    }
    void GuardarObjetos()
    {
        ListaObjetos lista = new ListaObjetos();
        lista.objetos = listaObjetos;

        string json = JsonUtility.ToJson(lista);
        PlayerPrefs.SetString("objetos", json);
        PlayerPrefs.Save();
    }
    public void ActualizarCarga()
    {
        if (pesoDinero == 0)
        {
            pesoCargado.text = "Peso cargado: " + pesoTotal.ToString("F2") + " kg.";
        }
        else
        {
            pesoCargado.text = "Peso cargado: " + (pesoTotal + pesoDinero).ToString("F2") + " kg";
        }
    }
    
    public void EliminarObjeto(string nombre, float peso)
    {
        for (int i = 0; i < listaObjetos.Count; i++)
        {
            if (listaObjetos[i].nombre == nombre && listaObjetos[i].peso == peso)
            {
                listaObjetos.RemoveAt(i);
                break;
            }
        }

        pesoTotal -= peso;
        ActualizarCarga();

        GuardarObjetos();
        GuardarCarga();
    }
    public void ActualizarPesoMonedas(float peso)
    {
        pesoDinero = peso;
        ActualizarCarga();
    }
    void GuardarCarga()
    {
        PlayerPrefs.SetFloat("pesoTotal", pesoTotal);
        PlayerPrefs.SetFloat("limite", pesoMaximo);
    }
    void CargarCarga()
    {
        pesoTotal = PlayerPrefs.GetFloat("pesoTotal", 0);
        pesoMaximo = PlayerPrefs.GetFloat("limite", 0);
        ActualizarCarga();
    }
    public void EliminarDatos()
    {
        PlayerPrefs.DeleteKey("pesoTotal");
        PlayerPrefs.DeleteKey("limite");
    }
    void CargarObjetos()
    {
        if (PlayerPrefs.HasKey("objetos"))
        {
            string json = PlayerPrefs.GetString("objetos");
            ListaObjetos lista = JsonUtility.FromJson<ListaObjetos>(json);

            listaObjetos = lista.objetos;

            foreach (var obj in listaObjetos)
            {
                GameObject nuevo = Instantiate(prefabObjeto, contenedorObjetos.transform);
                nuevo.GetComponent<ControladorObjeto>().ActualizarDatos(obj.nombre, obj.peso);
            }
        }
    }
}
