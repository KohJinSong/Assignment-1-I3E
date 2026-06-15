using UnityEngine;

public class KeyCollectable : MonoBehaviour
{
    public int collectibleScore = 1;
    AudioSource collectibleAudio;

    [SerializeField]
    AudioClip collectibleAudioClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collectibleAudio = GetComponent<AudioSource>();
    }


    public void Collect()
    {
        if(collectibleAudio != null)
        {
            AudioSource.PlayClipAtPoint(collectibleAudioClip, transform.position);
            Destroy(gameObject);
        }
        else
        {
            print("Warning: No audio source found on " + gameObject.name);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}