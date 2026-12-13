using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;
public class FrontEndScript : MonoBehaviour
{
    public TMP_Text Frontend;

    public void ButtonMethod1()
    {
        Frontend.text = "Clicked!";
        SceneManager.LoadScene("Frontend");
    }
}