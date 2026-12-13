using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;
public class ButtonScript : MonoBehaviour
{
    public TMP_Text buttonText;

    public void ButtonMethod()
    {
        buttonText.text = "Clicked!";
        SceneManager.LoadScene("Level 1");
    }
}
