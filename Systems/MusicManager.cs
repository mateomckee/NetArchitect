using UnityEngine;
using System.Linq;

public class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicPlayer;

    [SerializeField] private AudioClip[] lowIntensitySongs;
    [SerializeField] private AudioClip[] highIntensitySongs;

    private AudioClip currentSong;
    private AudioClip nextSong;

    private void Update()
    {
        if (!musicPlayer.isPlaying)
        {
            musicPlayer.clip = GetRandomSong();
            musicPlayer.Play();
        }
    }

    private AudioClip GetRandomSong()
    {
        //temporary implementation, shuffle all songs
        var allSongs = lowIntensitySongs.Concat(highIntensitySongs).ToArray();

        return allSongs[Random.Range(0, allSongs.Length)];
    }
}
