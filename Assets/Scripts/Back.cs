using UnityEngine;
using UnityEngine.SceneManagement;

public class Back : MonoBehaviour
{
   public void GoToMenu()
   {
      SceneManager.LoadScene("Menu");
   }
}

