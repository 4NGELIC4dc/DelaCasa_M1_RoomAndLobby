using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class RoomList : MonoBehaviourPunCallbacks
{
    public GameObject RoomPrefab;
    private List<GameObject> currentRooms = new List<GameObject>();

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (GameObject r in currentRooms)
        {
            Destroy(r);
        }
        currentRooms.Clear();

        foreach (RoomInfo info in roomList)
        {
            if (info.IsOpen && info.IsVisible)
            {
                GameObject newRoom = Instantiate(RoomPrefab, transform);
                newRoom.GetComponent<Room>().Name.text = info.Name;
                currentRooms.Add(newRoom);
            }
        }
    }
}
