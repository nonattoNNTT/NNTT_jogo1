using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public GameObject playerPrefab;

    void Start()
    {
        int count = Gamepad.all.Count;

        for (int i = 0; i < count; i++)
        {
            Vector3 pos = new Vector3(i * 3, 0, 0);

            GameObject player = Instantiate(playerPrefab, pos, Quaternion.identity);

            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            pm.playerIndex = i;
        }
    }
}