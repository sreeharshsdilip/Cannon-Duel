using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class Missile : MonoBehaviour
{
    [SerializeField] private ParticleSystem boomParticle;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pOneIcon;
    [SerializeField] private GameObject pTwoIcon;
    
    AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private async void OnCollisionEnter2D(Collision2D collision)
    {

        boomParticle.Play();
        audioSource.Play();
        
        GameObject gameObj = collision.gameObject;

        if (CompareCollisionObjTag(collision) != 0)
        {
            gameObj.SetActive(false);

            if (CompareCollisionObjTag(collision) == 2)
            {
                pTwoIcon.SetActive(false);
            }

            gameOverPanel.SetActive(true);
        }

        await Task.Delay(750);
        transform.gameObject.SetActive(false);
    }

    private int CompareCollisionObjTag(Collision2D obj)
    {
        if (obj.gameObject.CompareTag("PlayerOne"))
        {
            return 1;
        } else if (obj.gameObject.CompareTag("PlayerTwo"))
        {
            return 2;
        }
        return 0;
    }
}
