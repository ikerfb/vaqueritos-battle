using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    public void Reiniciar() =>
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}