using UnityEngine;

public class InputManager : MonoBehaviour
{
    private PlayerActionMap playerActionMap;
    public Vector2 MoveInput;
    public bool ShootPressed;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        playerActionMap = new PlayerActionMap();
    }

    /// <summary>
    /// This function is called when the object becomes enabled and active.
    /// </summary>
    void OnEnable()
    {
        playerActionMap.Enable();
    }

    /// <summary>
    /// This function is called when the behaviour becomes disabled or inactive.
    /// </summary>
    void OnDisable()
    {
        playerActionMap.Disable();
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        MoveInput = playerActionMap.Player.Move.ReadValue<Vector2>();
        ShootPressed = playerActionMap.Player.Shoot.IsPressed();
    }
}
