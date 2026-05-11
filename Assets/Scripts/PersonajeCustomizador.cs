using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PersonajeCustomizador : MonoBehaviour
{
    [Header("Campos UI")]
    public TMP_InputField inputNombre;
    public TMP_Dropdown dropdownPiel;
    public TMP_Dropdown dropdownPelo;
    public TMP_Dropdown dropdownOjos;
    public Toggle togglePelado;
    public Slider sliderCabeza;
    public Slider sliderContextura;
    public Slider sliderAltura;

    [Header("Partes del Personaje")]
    public Transform cuerpo;
    public Transform pivotCuerpo;
    public Transform cabeza;
    public Transform pelo;
    public Transform brazoIzq;
    public Transform brazoDer;
    public Transform piernaIzq;
    public Transform piernaDer;
    public Transform ojoIzq;
    public Transform ojoDer;

    [Header("UI Nombre")]
    public TextMeshProUGUI textoNombre;

    [Header("Datos del Personaje")]
    public string nombrePersonaje;
    public string pielPersonaje;
    public string peloPersonaje;
    public string ojosPersonaje;
    public bool esPelado;
    public float tamanioCabeza;
    public float contextura;
    public float altura;

    private Vector3 escalaBaseCabeza;
    private Vector3 escalaBasePierna;
    private Vector3 escalaBaseBrazo;
    private Vector3 escalaBaseCuerpo;
    private Vector3 escalaBasePivot;

    void Start()
    {
        escalaBaseCuerpo = cuerpo.localScale;
        escalaBaseCabeza = cabeza.localScale;
        escalaBasePierna = piernaIzq.localScale;
        escalaBaseBrazo = brazoIzq.localScale;
        escalaBasePivot = pivotCuerpo.localScale;

        OnPielChanged(dropdownPiel.value);
        OnPeloChanged(dropdownPelo.value);
        OnOjosChanged(dropdownOjos.value);
        OnCabezaChanged(sliderCabeza.value);
        OnContexturaChanged(sliderContextura.value);
        OnAlturaChanged(sliderAltura.value);
    }

    public void OnNombreChanged(string valor)
    {
        nombrePersonaje = valor;
        textoNombre.text = valor;
    }

    public void OnPielChanged(int index)
    {
        pielPersonaje = dropdownPiel.options[index].text;
        Color color = index == 0 ? new Color(1f, 0.85f, 0.75f) :
                      index == 1 ? new Color(0.8f, 0.6f, 0.4f) :
                                   new Color(0.4f, 0.25f, 0.15f);
        CambiarColorPartes(color, cabeza, cuerpo, brazoIzq, brazoDer, piernaIzq, piernaDer);
    }

    public void OnPeloChanged(int index)
    {
        peloPersonaje = dropdownPelo.options[index].text;
        Color color = index == 0 ? Color.black :
                      index == 1 ? Color.yellow :
                                   new Color(0.55f, 0.27f, 0.07f);
        CambiarColorPartes(color, pelo);
    }

    public void OnOjosChanged(int index)
    {
        ojosPersonaje = dropdownOjos.options[index].text;
        Color color = index == 0 ? Color.black :
                      index == 1 ? new Color(0.53f, 0.81f, 0.98f) :
                                   new Color(0.55f, 0.27f, 0.07f);
        CambiarColorPartes(color, ojoIzq, ojoDer);
    }

    public void OnPeladoChanged(bool valor)
    {
        esPelado = valor;
        pelo.gameObject.SetActive(!valor);
    }

    public void OnCabezaChanged(float valor)
    {
        tamanioCabeza = valor;
        float escala = valor / sliderCabeza.maxValue;
        float nuevaEscala = 0.5f + escala;
        cabeza.localScale = escalaBaseCabeza * nuevaEscala;

        float mitadCabeza = (escalaBaseCabeza.y * nuevaEscala) / 2f;
        cabeza.localPosition = new Vector3(0, 4f + (mitadCabeza - escalaBaseCabeza.y / 2f), 0);
    }

    public void OnContexturaChanged(float valor)
    {
        contextura = valor;
        float escala = valor / sliderContextura.maxValue;
        float nuevoAncho = escalaBaseCuerpo.x * (0.5f + escala);

        cuerpo.localScale = new Vector3(nuevoAncho, cuerpo.localScale.y, escalaBaseCuerpo.z);

        float offsetBrazo = nuevoAncho / 2f + 0.15f;
        brazoIzq.localPosition = new Vector3(-offsetBrazo, brazoIzq.localPosition.y, 0);
        brazoDer.localPosition = new Vector3(offsetBrazo, brazoDer.localPosition.y, 0);

        float escalaBrazo = 0.5f + escala * 0.5f;
        brazoIzq.localScale = new Vector3(escalaBaseBrazo.x * escalaBrazo, brazoIzq.localScale.y, escalaBaseBrazo.z);
        brazoDer.localScale = new Vector3(escalaBaseBrazo.x * escalaBrazo, brazoDer.localScale.y, escalaBaseBrazo.z);
        piernaIzq.localScale = new Vector3(escalaBasePierna.x * escalaBrazo, piernaIzq.localScale.y, escalaBasePierna.z);
        piernaDer.localScale = new Vector3(escalaBasePierna.x * escalaBrazo, piernaDer.localScale.y, escalaBasePierna.z);
    }

    public void OnAlturaChanged(float valor)
    {
        altura = valor;
        float t = (valor - sliderAltura.minValue) / (sliderAltura.maxValue - sliderAltura.minValue);
        float factorAltura = 0.7f + t * 0.6f;
        pivotCuerpo.localScale = new Vector3(escalaBasePivot.x, escalaBasePivot.y * factorAltura, escalaBasePivot.z);
    }

    private void CambiarColorPartes(Color color, params Transform[] partes)
    {
        foreach (Transform parte in partes)
            parte.GetComponent<Renderer>().material.color = color;
    }
}