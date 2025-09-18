using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class LoadingManager : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(GoToGameplay());
    }

    System.Collections.IEnumerator GoToGameplay()
    {
        yield return new WaitForSeconds(2f); 
        if (PhotonNetwork.InRoom)
        {
            SceneManager.LoadScene("Gameplay");
        }
    }
}
