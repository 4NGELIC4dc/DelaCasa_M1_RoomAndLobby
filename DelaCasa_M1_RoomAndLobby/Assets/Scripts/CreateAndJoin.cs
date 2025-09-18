using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreateAndJoin : MonoBehaviourPunCallbacks
{
    public TMP_InputField CreateInput; // for room name
    public TMP_InputField JoinInput;   // for nickname
    public Button CreateButton;
    public Button JoinButton;
    public TMP_Text StatusText;        // NEW

    private void Start()
    {
        // Disable buttons until Photon is ready
        CreateButton.interactable = false;
        JoinButton.interactable = false;

        if (StatusText != null)
            StatusText.text = "Connecting to Photon...";
    }

    public override void OnConnectedToMaster()
    {
        if (StatusText != null)
            StatusText.text = "Connected to Master. Joining lobby...";
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("Photon is ready in Lobby.");

        if (StatusText != null)
            StatusText.text = "Connected! You can create or join a room.";

        // Enable buttons once Photon is ready
        CreateButton.interactable = true;
        JoinButton.interactable = true;
    }

    public void CreateRoom()
    {
        if (!string.IsNullOrEmpty(CreateInput.text))
        {
            PhotonNetwork.CreateRoom(
                CreateInput.text,
                new RoomOptions() { MaxPlayers = 4 }
            );

            if (StatusText != null)
                StatusText.text = "Creating room...";
        }
    }

    public void JoinRoom(string roomName)
    {
        if (!string.IsNullOrEmpty(JoinInput.text))
        {
            PhotonNetwork.NickName = JoinInput.text;
        }

        PhotonNetwork.JoinRoom(roomName);

        if (StatusText != null)
            StatusText.text = "Joining room...";
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Room: " + PhotonNetwork.CurrentRoom.Name);

        if (StatusText != null)
            StatusText.text = "Room joined! Loading...";

        SceneManager.LoadScene("Loading");
    }
}
