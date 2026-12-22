using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : Singleton<PauseManager>
{
    private bool _isPaused;
    private bool _guiDisplayed;

    public static bool IsPaused
    {
        get => Instance._isPaused;
        private set
        {
            if (value == Instance._isPaused) return;
            Instance._isPaused = value;
            Instance.SetPause(value);
        }
    }
    public static bool ReceivePauseInput = true;

    private InputAction pauseInput;


    protected override void Awake()
    {
        PersistentInScenes = false;
        base.Awake();

        pauseInput = InputSystem.actions?.FindAction("Cancel");
    }

    private void OnEnable()
    {
        pauseInput.performed += _ => PauseByInput();
    }

    private void OnDisable()
    {
        IsPaused = false;

        pauseInput.performed -= _ => PauseByInput();
    }

    public static void SetPauseState(bool pauseState, bool displayGUI = true)
    {
        if (Instance == null) return;

        IsPaused = pauseState;
        Instance._guiDisplayed = displayGUI ? pauseState : false;

        Debug.Log($"Game is {(IsPaused ? "paused":"unpaused")}");
    }

    private void SetPause(bool pauseState)
    {
        Time.timeScale = pauseState ? 0f : 1f;
    }

    private void PauseByInput()
    {
        if (!ReceivePauseInput) return;
        SetPauseState(!IsPaused);
    }
}
