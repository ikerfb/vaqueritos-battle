using System.Collections;
using UnityEngine;

// Adjunta este script a cada NPC para efectos visuales de las acciones
public class CharacterFeedback : MonoBehaviour
{
    [Header("Materiales")]
    public Material matNormal;
    public Material matDanio;      // rojo
    public Material matEscudo;     // azul
    public Material matHackeo;     // verde/amarillo

    [Header("Renderer del modelo")]
    public Renderer modeloRenderer;

    [Header("Partículas (opcional)")]
    public ParticleSystem particulaDisparo;
    public ParticleSystem particulaEscudo;
    public ParticleSystem particulaHackeo;

    public void MostrarDisparo() => StartCoroutine(FlashColor(matDanio, 0.4f));
    public void MostrarRecarga() => StartCoroutine(Sacudir(0.3f));
    public void MostrarEscudo() => StartCoroutine(FlashColor(matEscudo, 0.6f));
    public void MostrarHackeo() => StartCoroutine(FlashColor(matHackeo, 0.8f));
    public void MostrarMuerte() => StartCoroutine(AnimacionMuerte());

    private IEnumerator FlashColor(Material mat, float duracion)
    {
        if (modeloRenderer != null && mat != null)
        {
            modeloRenderer.material = mat;
            if (particulaDisparo != null && mat == matDanio) particulaDisparo.Play();
            if (particulaEscudo != null && mat == matEscudo) particulaEscudo.Play();
            if (particulaHackeo != null && mat == matHackeo) particulaHackeo.Play();
        }
        yield return new WaitForSeconds(duracion);
        if (modeloRenderer != null && matNormal != null)
            modeloRenderer.material = matNormal;
    }

    private IEnumerator Sacudir(float duracion)
    {
        Vector3 origen = transform.position;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float x = Mathf.Sin(t * 40f) * 0.05f;
            transform.position = origen + new Vector3(x, 0, 0);
            yield return null;
        }
        transform.position = origen;
    }

    private IEnumerator AnimacionMuerte()
    {
        float t = 0f;
        Vector3 origen = transform.rotation.eulerAngles;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            transform.Rotate(Vector3.forward * Time.deltaTime * 180f);
            yield return null;
        }
        // Tumba el personaje
        transform.rotation = Quaternion.Euler(0, 0, 90f);
    }
}