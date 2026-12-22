using UnityEngine;
using UnityEngine.UIElements;

public class PauseManager : Singleton<PauseManager>
{
    [SerializeField] private UIDocument pauseMenuDocument;

    protected override void Awake()
    {
        PersistentInScenes = false;
        base.Awake();
    }
}
