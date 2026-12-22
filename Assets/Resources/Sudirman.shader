Shader "Senja/Sudirman" {
Properties { _Base("Tint", Color)=(1,1,1,1) _SurfaceKind("Surface",Float)=0 }
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass {
Tags {"LightMode"="SRPDefaultUnlit"}
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Base;
float _SurfaceKind;
CBUFFER_END
float4 _SkyTone;
float4 _Sunset;
TEXTURE2D(_RivieraMap);SAMPLER(sampler_RivieraMap);
struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V {float4 pos:SV_POSITION;float3 ws:TEXCOORD0;float3 n:TEXCOORD1;float4 color:COLOR;};
V vert(Attributes a){
 UNITY_SETUP_INSTANCE_ID(a);
 V o;o.ws=TransformObjectToWorld(a.positionOS.xyz);o.pos=TransformWorldToHClip(o.ws);o.n=TransformObjectToWorldNormal(a.normalOS);o.color=a.color;return o;
}
float hash(float2 p){return frac(sin(dot(p,float2(47.76,23.95)))*2741.39);}
half4 frag(V i):SV_Target{
 float3 view=GetWorldSpaceNormalizeViewDir(i.ws);
 float3 n=normalize(i.n);
 float3 baseColor=PositivePow(abs(i.color.rgb),2.2)*_Base.rgb;
 float sun=_SkyTone.w;
 float light=dot(n,normalize(float3(.4,.8,-.46)));
 float band=smoothstep(.05,.16,light)+.4*smoothstep(.6,.72,light);
 float3 shade=lerp(float3(.39,.39,.62),float3(.71,.76,.89),sun)+float3(.37,.285,.212)*band;
 float rim=PositivePow(saturate(1-dot(view,n)),4);
 float3 c=baseColor*shade+rim*float3(.052,.047,.088);
 c+=baseColor*i.color.a*lerp(3.5,.73,sun);
 float2 p=i.ws.xz;
 float2 uv=abs(n.y)>.57?p:abs(n.x)>.54?i.ws.zy:i.ws.xy;
 float3 detail=SAMPLE_TEXTURE2D(_RivieraMap,sampler_RivieraMap,uv/3.6).rgb;
 float kind=_SurfaceKind;
 float t=_Time.y;

 float alley=(1-smoothstep(2.6,4.5,abs(p.x-2.6)))*(1-smoothstep(4.8,7.1,abs(p.y-26)));
 if(kind<.5){
    c*=.89+detail.y*.17;
 }else if(kind<1.5){
    float road=step(.285,i.color.r)*(1-step(.35,i.color.r));
    float2 tiles=p*float2(1.1,2.2);
    tiles.x+=floor(tiles.y)*.5;
    float2 edge=abs(frac(tiles)-.5);
    float seam=smoothstep(.46,.495,max(edge.x,edge.y));
    float slab=hash(floor(tiles));
    c*=lerp((.82+.18*slab-.38*seam)*(.45+.87*detail.g),(.75+detail.r*.57),road);
    float wet=lerp(.09,1,_Sunset.x);
    float puddle=smoothstep(.42,.69,detail.g)*wet;
    float ripple=sin(p.y*39+t*3+detail.r*6)*.055;
    float lamps=pow(saturate(.5+.5*cos((p.x+.6*view.x+detail.r*.29)*1.35)),7);
    float streak=lamps*(.09+.54*detail.r+ripple)*(1-sun*.84)*wet;
    float gold=step(.19,sin(p.x*.74));
    c+=lerp(float3(.09,.18,.37),float3(.96,.32,.085),gold)*streak*(.35+puddle);
    c+=float3(.11,.13,.24)*rim*wet*(.35+puddle);
    c*=1-.65*alley;
 }else if(kind<2.5){
    float wave=sin(p.y*7.4+t*1.68+detail.x*4)+sin(p.x*2.9+p.y*4-t);
    float glitter=pow(saturate(.42+.31*wave),5);
    c=lerp(float3(.016,.049,.107),float3(.044,.32,.43),sun)+glitter*float3(.94,.51,.26)+rim*_SkyTone.rgb*.64;
 }else if(kind<3.5 || kind>6.5){
    float2 brick=uv*float2(2,4.63);
    brick.x+=floor(brick.y)*.5;
    float2 f=abs(frac(brick)-.5);
    float grout=smoothstep(.44,.497,max(f.x,f.y));
    float relief=.79+detail.g*.35+(hash(floor(brick))-.5)*.18-.27*grout;
    c*=lerp(relief,1,i.color.a);
 }else if(kind<4.5){
    float2 board=uv*float2(.47,4.2);
    board.x+=hash(float2(0,floor(board.y)));
    float2 f=abs(frac(board)-.5);
    c*=(.38+detail.b)*(.88+.17*hash(floor(board))-.42*smoothstep(.48,.5,max(f.x,f.y)));
 }else if(kind<5.5){
    float2 f=abs(frac(uv*1.6)-.5);
    c*=(.69+detail.g*.5-.34*smoothstep(.48,.5,max(f.x,f.y)));
 }else c=baseColor*2.26;
 float indoor=1-smoothstep(6,11,distance(_WorldSpaceCameraPos,i.ws));
 c+=baseColor*indoor*_Sunset.z*float3(.42,.29,.21);
 float street=(1-smoothstep(.4,5.6,abs(abs(p.y)-8)))*(1-smoothstep(1,5,i.ws.y));
 c+=baseColor*float3(.52,.225,.065)*street*(1-sun);

 float dist=distance(_WorldSpaceCameraPos,i.ws);
 c=lerp(c,_SkyTone.rgb,saturate(1-exp(-dist*dist*_Sunset.y)));
 return half4(c,1);
}
ENDHLSL
}
}
}
