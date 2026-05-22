using UnityEngine;
using UnityEngine.InputSystem;

public class ColorStation : MonoBehaviour
{
    public float interactionDistance = 1.2f;
    public string buttonType = "Triangle";

    void Update()
    {
        PlayerMovement[] players = FindObjectsOfType<PlayerMovement>();

        foreach (PlayerMovement player in players)
        {
            if (Gamepad.all.Count <= player.playerIndex) continue;

            Gamepad pad = Gamepad.all[player.playerIndex];
            if (pad == null) continue;

            float distance = Vector2.Distance(player.transform.position, transform.position);
            bool isNear = distance < interactionDistance;

            if (isNear)
            {
                player.ShowInteractUI(true, buttonType);

                if (IsCorrectButtonPressed(pad))
                {
                    ChangePlayerColor(player);
                    player.PlayInteractEffect();
                }
            }
        }
    }

    bool IsCorrectButtonPressed(Gamepad pad)
    {
        switch (buttonType)
        {
            case "Triangle": return pad.buttonNorth.wasPressedThisFrame;
            case "Circle": return pad.buttonEast.wasPressedThisFrame;
            case "Square": return pad.buttonWest.wasPressedThisFrame;
            case "Cross": return pad.buttonSouth.wasPressedThisFrame;
        }

        return false;
    }

    void ChangePlayerColor(PlayerMovement player)
    {
        Color newColor = Color.HSVToRGB(
            Random.value,
            Random.Range(0.8f, 1f),
            1f
        );

        player.ChangeColor(newColor);
    }
}