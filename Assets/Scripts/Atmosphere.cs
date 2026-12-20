using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Senja {
public partial class CityGame {
    UniversalAdditionalCameraData lens;
    VolumeProfile lighting;
    UniversalRenderPipelineAsset runtimePipeline;
    RenderPipelineAsset originalQuality;
    int lastQuality=-1;
    partial void GraphicsTier(){
        if(lastQuality==s.quality)return;
        if(!lens){
            lens=cam.GetUniversalAdditionalCameraData();
            var volume=gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.priority=2;
            lighting=ScriptableObject.CreateInstance<VolumeProfile>();volume.sharedProfile=lighting;
            var bloom=lighting.Add<Bloom>();bloom.threshold.Override(.95f);bloom.intensity.Override(.29f);bloom.scatter.Override(.61f);
            lighting.Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            originalQuality=QualitySettings.renderPipeline;
            var source=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if(source){
                runtimePipeline=Instantiate(source);QualitySettings.renderPipeline=runtimePipeline;
            }
        }
        lastQuality=s.quality;
        lens.renderPostProcessing=s.quality!=0;
        cam.allowHDR=s.quality!=0;
        cam.farClipPlane=new[]{78f,115f,145f}[s.quality];
        if(runtimePipeline){
            runtimePipeline.renderScale=new[]{.67f,.86f,1f}[s.quality];
            runtimePipeline.msaaSampleCount=s.quality==0?1:2;
        }
    }
    void OnDestroy(){
        if(runtimePipeline){QualitySettings.renderPipeline=originalQuality;Destroy(runtimePipeline);}
        if(lighting){foreach(var item in lighting.components)Destroy(item);Destroy(lighting);}
        if(settings)Destroy(settings);
    }
}
}
