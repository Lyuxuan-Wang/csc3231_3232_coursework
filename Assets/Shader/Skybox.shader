Shader "Custom/Skybox"
{
    Properties{
		_Tint1("Tint Color 1", Color) = (.5, .5, .5, .5)
		_Tint2("Tint Color 2", Color) = (.5, .5, .5, .5)
		_Rotation1("Rotation1", Range(0, 360)) = 0
		_Rotation2("Rotation2", Range(0, 360)) = 0
		[NoScaleOffset] _MainTex("Texture 1", CUBE) = "grey" {}
		[NoScaleOffset] _Tex2("Texture 2", CUBE) = "grey" {}
		[Enum(360 Degrees, 0, 180 Degrees, 1)] _ImageType("Image Type", Float) = 0
		[Toggle] _MirrorOnBack("Mirror on Back", Float) = 0
		[Enum(None, 0, Side by Side, 1, Over Under, 2)] _Layout("3D Layout", Float) = 0
		_Blend("Blend", Range(0.0, 1.0)) = 0.0
	}

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
			Cull Off ZWrite Off

			Pass {
 
				CGPROGRAM
				#pragma vertex vert
				#pragma fragment frag
				#pragma target 2.0
				#pragma multi_compile_local __ _MAPPING_6_FRAMES_LAYOUT
 
				#include "UnityCG.cginc"
 
				sampler2D _Texture1;
				sampler2D _Texture2;
 
				float4 _Texture1_TexelSize;
 
				half4 _Texture1_HDR;
				half4 _Texture2_HDR;
				half4 _Tint1;
				half4 _Tint2;
				float _Rotation1;
				float _Rotation2;
				samplerCUBE _MainTex;
				samplerCUBE _Tex2;
 
				float _Blend;
 
				bool _MirrorOnBack;
				int _ImageType;
				int _Layout;
 
				inline float2 ToRadialCoords(float3 coords)
				{
					float3 normalizedCoords = normalize(coords);
					float latitude = acos(normalizedCoords.y);
					float longitude = atan2(normalizedCoords.z, normalizedCoords.x);
					float2 sphereCoords = float2(longitude, latitude) * float2(0.5 / UNITY_PI, 1.0 / UNITY_PI);
					return float2(0.5,1.0) - sphereCoords;
				}
 
				float3 RotateAroundYInDegrees(float3 vertex, float degrees)
				{
					float alpha = degrees * UNITY_PI / 180.0;
					float sina, cosa;
					sincos(alpha, sina, cosa);
					float2x2 m = float2x2(cosa, -sina, sina, cosa);
					return float3(mul(m, vertex.xz), vertex.y).xzy;
				}
				struct appdata
				{
					float4 vertex : POSITION;
				};

				struct v2f
				{
					float4 pos : SV_POSITION;
					float3 dir : TEXCOORD0;
				}; 
 
				v2f vert (appdata v) {
					v2f o;
					o.pos = UnityObjectToClipPos(v.vertex);
					o.dir = mul(unity_ObjectToWorld, v.vertex).xyz; 
					return o;
				}

				fixed4 frag (v2f i) : SV_Target {
					float3 sampleDir = normalize(i.dir);
					sampleDir = sampleDir * float3(-1, 1, -1);
					fixed4 col1 = texCUBE(_MainTex, sampleDir);
					fixed4 col2 = texCUBE(_Tex2, sampleDir);
					return lerp(col1, col2, _Blend);
				}
				ENDCG
			}
		}
 
 
			//CustomEditor "SkyboxPanoramicShaderGUI"
					Fallback Off
 
}