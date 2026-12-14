using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine;
public class ButtonScript : MonoBehaviour
{
    public TMP_Text buttonText;

    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level 2");
    }

    public void LoadFrontend()
    {
        SceneManager.LoadScene("Frontend");
    }


}
