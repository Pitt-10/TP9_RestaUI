using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class restaUI : MonoBehaviour
{

    public TMP_InputField input_num1;
    public TMP_InputField input_num2;
    public TextMeshProUGUI txt_resultado;
    int resultado;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ShowNumResta()
    {
        int num1 = int.Parse(input_num1.text);
        int num2 = int.Parse(input_num2.text);

        resultado = num1 - num2;

        if (resultado < 0)
        {
            txt_resultado.text = "Error+";
        }

        else{
            txt_resultado.text = (resultado).ToString();
        }
    }

}
