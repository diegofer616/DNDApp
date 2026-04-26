using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
public class DineroManager : MonoBehaviour
{
    [Header("Dinero")]
    public TMP_InputField inputDinero;
    public TMP_Dropdown tipoDinero;
    public TextMeshProUGUI[] textosDinero;
    [SerializeField] public int[] cantidadesDinero = new int[5];
    bool ganarDinero;
    
    public void ModoDinero(bool nuevo)
    {
        ganarDinero = nuevo;
    }
    public void GanarDinero(int cantidad, int tipo)
    {
        cantidadesDinero[tipo] += cantidad;
        GuardarDatos();
        ActualizarTextos();
        ActualizarPeso();
    }
    public void Start()
    {
        CargarDatos();
        ActualizarTextos();
        ActualizarPeso();

    }
    
    
    public void GastarDinero(int cantidad, int tipo)
    {


        int gastoEnPO = cantidad * CalcularCambio(tipo);

        int totalPO = ConvertirATotalPO();

        if (gastoEnPO > totalPO)
        {
            Debug.Log("No tienes suficiente dinero");
            return;
        }

        RestarDinero(gastoEnPO);
        GuardarDatos();
        ActualizarTextos();
        ActualizarPeso();
    }
    public void EntradaDeDatos()
    {
        int cantidad;
        if (!int.TryParse(inputDinero.text, out cantidad))
        {
            Debug.Log("Número inválido");
            return;
        }
        int tipo = tipoDinero.value;
        inputDinero.text = "";
        if (ganarDinero == true)
        {
            GanarDinero(cantidad, tipo);
        }
        else
        {
            GastarDinero(cantidad, tipo);
        }
    }
    void RestarDinero(int gasto)
    {
        //  1. Usar monedas pequeñas primero (de PC hacia PPT)
        for (int i = cantidadesDinero.Length - 1; i >= 0; i--)
        {
            int valor = CalcularCambio(i);

            while (cantidadesDinero[i] > 0 && gasto >= valor)
            {
                cantidadesDinero[i]--;
                gasto -= valor;
            }
        }

        //  Si ya se pagó todo, salir
        if (gasto <= 0)
            return;

        //  2. Buscar la moneda MÁS PEQUEÑA que pueda cubrir el gasto
        int indiceMoneda = -1;

        for (int i = cantidadesDinero.Length - 1; i >= 0; i--)
        {
            int valor = CalcularCambio(i);

            if (cantidadesDinero[i] > 0 && valor >= gasto)
            {
                indiceMoneda = i;
                break;
            }
        }

        //  3. Romper esa moneda
        if (indiceMoneda != -1)
        {
            int valor = CalcularCambio(indiceMoneda);

            cantidadesDinero[indiceMoneda]--;

            int resto = valor - gasto;

            DarCambio(resto, indiceMoneda + 1);
        }
    }
    void DarCambio(int cambio, int desdeIndice)
    {
        for (int i = desdeIndice; i < cantidadesDinero.Length; i++)
        {
            int valor = CalcularCambio(i);

            while (cambio >= valor)
            {
                cantidadesDinero[i]++;
                cambio -= valor;
            }
        }
    }
    int CalcularCambio(int indice)
    {
        switch (indice)
        {
            case 0: return 1000;     // PPT
            case 1: return 100;     // PO
            case 2: return 50;   // PE
            case 3: return 10;   // PP
            case 4: return 1;  // PC
        }
        return 0;
    }
    int ConvertirATotalPO()
    {
        int total = 0;

        for (int i = 0; i < cantidadesDinero.Length; i++)
        {
            total += cantidadesDinero[i] * CalcularCambio(i);
        }

        return total;
    }
    public void ActualizarTextos()
    {
        foreach (TextMeshProUGUI texto in textosDinero)
        {
            int i = System.Array.IndexOf(textosDinero, texto);
            texto.text = ""+cantidadesDinero[i];
        }
    }
    public void ActualizarPeso()
    {
        float pesoTotal = 0;
        for (int i = 0; i < cantidadesDinero.Length; i++)
        {
            pesoTotal += cantidadesDinero[i];
        }
        pesoTotal = pesoTotal * 0.009f;
        ObjetosManager.instancia.ActualizarPesoMonedas(pesoTotal);
    }
    void GuardarDatos()
    {
        for (int i = 0; i < cantidadesDinero.Length; i++)
        {
            PlayerPrefs.SetInt("moneda_" + i, cantidadesDinero[i]);
        }

        PlayerPrefs.Save();
    }
    void CargarDatos()
    {
        for (int i = 0; i < cantidadesDinero.Length; i++)
        {
            cantidadesDinero[i] = PlayerPrefs.GetInt("moneda_" + i, 0);
        }
    }
    
}
