using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class TVTransition : MonoBehaviour
{
    public static TVTransition Instance;

    [SerializeField] private CameraEvent cameraEvent;
    [SerializeField] private CinemachineBrain cameraBrain;
    [SerializeField] private CinemachineCamera tvCamera;

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator ZoomIntoTV()
    {
        cameraEvent?.Invoke(CameraKind.TVCamera);

        yield return new WaitUntil(() => ReferenceEquals(cameraBrain.ActiveVirtualCamera, tvCamera) && !cameraBrain.IsBlending);

        cameraEvent?.Invoke(CameraKind.GridCamera);
    }
}
