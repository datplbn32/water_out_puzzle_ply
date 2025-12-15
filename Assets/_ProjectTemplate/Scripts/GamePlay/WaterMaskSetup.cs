using UnityEngine;

[ExecuteAlways]
public class WaterMaskSetup : MonoBehaviour
{
    public Camera waterMaskCam;
    public RenderTexture waterMaskRT;
    private MaterialPropertyBlock mpb;
    private Renderer[] particleRenderers;

    void Start()
    {
        Assign();
    }

    void OnValidate()
    {
        Assign();
    }

    void Update()
    {
        UpdateAspect();
    }

    void Assign()
    {
        if (waterMaskCam != null && waterMaskRT != null)
        {
            waterMaskCam.targetTexture = waterMaskRT;
            Shader.SetGlobalTexture("_WaterMaskTex", waterMaskRT);
        }
    }

    void UpdateAspect()
    {
        float rtAspect = (float)waterMaskRT.width / waterMaskRT.height;
        float screenAspect = (float)Screen.width / Screen.height;
        Shader.SetGlobalFloat("_RT_Aspect", rtAspect);
        Shader.SetGlobalFloat("_Screen_Aspect", screenAspect);
    }
}