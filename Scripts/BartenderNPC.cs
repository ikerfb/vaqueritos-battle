using UnityEngine;
using System.Collections;

public class BartenderNPC : MonoBehaviour
{
    [Header("Animator")]
    public Animator animator;

    [Header("Tiempos")]
    public float idleTime = 3f;
    public float bartendingTime = 4f;
    public float acknowledgingTime = 3f;
    public float talkingTime = 3f;

    [Header("Movimiento detrás de la barra")]
    public float turnAngle = 15f;
    public float turnSpeed = 2f;

    [Header("Sonidos opcionales")]
    public AudioSource audioSource;
    public AudioClip[] pourSounds;
    public AudioClip[] glassSounds;

    private int currentState = -1;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        startPosition = transform.position;
        startRotation = transform.rotation;

        if (animator != null)
        {
            animator.applyRootMotion = false;
            animator.SetInteger("State", 0);
        }

        StartCoroutine(BartenderRoutine());
    }

    IEnumerator BartenderRoutine()
    {
        while (true)
        {
            int nextState = Random.Range(0, 4);

            if (nextState == currentState)
            {
                nextState = (nextState + 1) % 4;
            }

            currentState = nextState;

            if (animator != null)
            {
                animator.SetInteger("State", currentState);
            }

            if (currentState == 0)
            {
                yield return new WaitForSeconds(idleTime);
            }
            else if (currentState == 1)
            {
                yield return StartCoroutine(DoBartending());
            }
            else if (currentState == 2)
            {
                yield return StartCoroutine(DoAcknowledging());
            }
            else if (currentState == 3)
            {
                yield return StartCoroutine(DoTalking());
            }

            transform.position = startPosition;
            transform.rotation = startRotation;
        }
    }

    IEnumerator DoBartending()
    {
        yield return TurnTo(-turnAngle);

        if (audioSource != null && pourSounds != null && pourSounds.Length > 0)
        {
            AudioClip clip = pourSounds[Random.Range(0, pourSounds.Length)];
            audioSource.PlayOneShot(clip);
        }

        yield return new WaitForSeconds(bartendingTime);
        yield return ReturnToStartRotation();
    }

    IEnumerator DoAcknowledging()
    {
        yield return TurnTo(turnAngle);

        if (audioSource != null && glassSounds != null && glassSounds.Length > 0)
        {
            AudioClip clip = glassSounds[Random.Range(0, glassSounds.Length)];
            audioSource.PlayOneShot(clip);
        }

        yield return new WaitForSeconds(acknowledgingTime);
        yield return ReturnToStartRotation();
    }

    IEnumerator DoTalking()
    {
        float randomAngle = Random.Range(-turnAngle, turnAngle);

        yield return TurnTo(randomAngle);
        yield return new WaitForSeconds(talkingTime);
        yield return ReturnToStartRotation();
    }

    IEnumerator TurnTo(float angle)
    {
        Quaternion targetRotation = startRotation * Quaternion.Euler(0f, angle, 0f);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * turnSpeed;
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, t);
            transform.position = startPosition;
            yield return null;
        }
    }

    IEnumerator ReturnToStartRotation()
    {
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * turnSpeed;
            transform.rotation = Quaternion.Slerp(transform.rotation, startRotation, t);
            transform.position = startPosition;
            yield return null;
        }
    }
}