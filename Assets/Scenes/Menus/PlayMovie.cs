using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

// MovieTexture was removed from Unity; plays the trailer through a VideoPlayer onto the RawImage instead.
[RequireComponent (typeof(AudioSource))]
public class PlayMovie : MonoBehaviour
{
    public VideoClip movie;
    private VideoPlayer player;

	void Start ()
    {
        RawImage image = GetComponent<RawImage>();
        player = gameObject.AddComponent<VideoPlayer>();
        player.playOnAwake = false;
        player.clip = movie;
        player.renderMode = VideoRenderMode.APIOnly;
        player.audioOutputMode = VideoAudioOutputMode.AudioSource;
        player.SetTargetAudioSource(0, GetComponent<AudioSource>());
        player.prepareCompleted += p => { image.texture = p.texture; p.Play(); };
        player.Prepare();
	}

    public void PauseVideo()
    {
        player.Pause();
    }

    public void ResumeVideo()
    {
        player.Play();
    }

    public void Menu()
    {
        SceneManager.LoadScene("Menu");
    }
}
