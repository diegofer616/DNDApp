using System.Collections.Generic;

[System.Serializable]
public class ObjetoData
{
    public string nombre;
    public float peso;
}

[System.Serializable]
public class ListaObjetos
{
    public List<ObjetoData> objetos = new List<ObjetoData>();
}