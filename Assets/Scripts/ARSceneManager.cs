using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;

public class ARSceneManager : MonoBehaviour
{
    IEnumerator Start()
    {
        yield return XRGeneralSettings.Instance.Manager.InitializeLoader();

        if (XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            Debug.LogError("ARCore no pudo inicializarse");
            yield break;
        }

        XRGeneralSettings.Instance.Manager.StartSubsystems();
    }

    void OnDestroy()
    {
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
    }
}