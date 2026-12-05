using UnityEngine;

public class GameClock : MonoBehaviour
{
    public static GameClock Instance { get; private set; }

    public bool IsPaused { get; set; }

    public float DeltaTime =>
        IsPaused ? 0f : Time.deltaTime;

    private void Awake()
    {
        Instance = this;
    }
}