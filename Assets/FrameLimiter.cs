using UnityEngine;

public class FrameLimiter : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 30;
        QualitySettings.vSyncCount = 0;
    }

}
