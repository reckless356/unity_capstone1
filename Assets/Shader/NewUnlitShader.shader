Shader "Shader Graphs/Outline SG"
{
    Properties
    {
        [NoScaleOffset]_MainTex("MainTex", 2D) = "white" {}
        _Thickness("Thickness", Range(0.0001, 0.01)) = 0.001
        [HDR]_Color("Color", Color) = (1, 0.5329858, 0.1650943, 0)
        _FixedOffset("FixedOffset", Vector) = (0.833, 6.666, 0, 0)
        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Transparent"
            "UniversalMaterialType" = "Lit"
            "Queue"="Transparent"
            // DisableBatching: <None>
            "ShaderGraphShader"="true"
            "ShaderGraphTargetId"="UniversalSpriteLitSubTarget"
        }
        Pass
        {
            Name "Sprite Lit"
            Tags
            {
                "LightMode" = "Universal2D"
            }
        
        // Render State
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ZTest [unity_GUIZTestMode]
        ZWrite Off

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        ColorMask [_ColorMask]
        
        // Debug
        // <None>
        
        // --------------------------------------------------
        // Pass
        
        HLSLPROGRAM
        
        // Pragmas
        #pragma target 2.0
        #pragma exclude_renderers d3d11_9x
        #pragma vertex vert
        #pragma fragment frag
        
        // Keywords
        #pragma multi_compile _ USE_SHAPE_LIGHT_TYPE_0
        #pragma multi_compile _ USE_SHAPE_LIGHT_TYPE_1
        #pragma multi_compile _ USE_SHAPE_LIGHT_TYPE_2
        #pragma multi_compile _ USE_SHAPE_LIGHT_TYPE_3
        #pragma multi_compile_fragment _ DEBUG_DISPLAY
        // GraphKeywords: <None>
        
        // Defines
        
        #define ATTRIBUTES_NEED_NORMAL
        #define ATTRIBUTES_NEED_TANGENT
        #define ATTRIBUTES_NEED_TEXCOORD0
        #define ATTRIBUTES_NEED_COLOR
        #define VARYINGS_NEED_POSITION_WS
        #define VARYINGS_NEED_TEXCOORD0
        #define VARYINGS_NEED_COLOR
        #define VARYINGS_NEED_SCREENPOSITION
        #define FEATURES_GRAPH_VERTEX
        /* WARNING: $splice Could not find named fragment 'PassInstancing' */
        #define SHADERPASS SHADERPASS_SPRITELIT
        
        
        // custom interpolator pre-include
        /* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */
        
        // Includes
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/LightingUtility.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
        
        // --------------------------------------------------
        // Structs and Packing
        
        // custom interpolators pre packing
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */
        
        struct Attributes
        {
             float3 positionOS : POSITION;
             float3 normalOS : NORMAL;
             float4 tangentOS : TANGENT;
             float4 uv0 : TEXCOORD0;
             float4 color : COLOR;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : INSTANCEID_SEMANTIC;
            #endif
        };
        struct Varyings
        {
             float4 positionCS : SV_POSITION;
             float3 positionWS;
             float4 texCoord0;
             float4 color;
             float4 screenPosition;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        struct SurfaceDescriptionInputs
        {
             float4 uv0;
        };
        struct VertexDescriptionInputs
        {
             float3 ObjectSpaceNormal;
             float3 ObjectSpaceTangent;
             float3 ObjectSpacePosition;
        };
        struct PackedVaryings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0 : INTERP0;
             float4 color : INTERP1;
             float4 screenPosition : INTERP2;
             float3 positionWS : INTERP3;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        
        PackedVaryings PackVaryings (Varyings input)
        {
            PackedVaryings output;
            ZERO_INITIALIZE(PackedVaryings, output);
            output.positionCS = input.positionCS;
            output.texCoord0.xyzw = input.texCoord0;
            output.color.xyzw = input.color;
            output.screenPosition.xyzw = input.screenPosition;
            output.positionWS.xyz = input.positionWS;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        Varyings UnpackVaryings (PackedVaryings input)
        {
            Varyings output;
            output.positionCS = input.positionCS;
            output.texCoord0 = input.texCoord0.xyzw;
            output.color = input.color.xyzw;
            output.screenPosition = input.screenPosition.xyzw;
            output.positionWS = input.positionWS.xyz;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        
        // --------------------------------------------------
        // Graph
        
        // Graph Properties
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_TexelSize;
        float _Thickness;
        float4 _Color;
        float2 _FixedOffset;
        CBUFFER_END
        
        
        // Object and Global properties
        SAMPLER(SamplerState_Linear_Repeat);
        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        
        // Graph Includes
        // GraphIncludes: <None>
        
        // -- Property used by ScenePickingPass
        #ifdef SCENEPICKINGPASS
        float4 _SelectionID;
        #endif
        
        // -- Properties used by SceneSelectionPass
        #ifdef SCENESELECTIONPASS
        int _ObjectId;
        int _PassValue;
        #endif
        
        // Graph Functions
        
        void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A * B;
        }
        
        void Unity_Combine_float(float R, float G, float B, float A, out float4 RGBA, out float3 RGB, out float2 RG)
        {
            RGBA = float4(R, G, B, A);
            RGB = float3(R, G, B);
            RG = float2(R, G);
        }
        
        void Unity_Multiply_float2_float2(float2 A, float2 B, out float2 Out)
        {
            Out = A * B;
        }
        
        void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
        {
            Out = UV * Tiling + Offset;
        }
        
        void Unity_Negate_float(float In, out float Out)
        {
            Out = -1 * In;
        }
        
        void Unity_Add_float(float A, float B, out float Out)
        {
            Out = A + B;
        }
        
        void Unity_Clamp_float(float In, float Min, float Max, out float Out)
        {
            Out = clamp(In, Min, Max);
        }
        
        void Unity_Subtract_float(float A, float B, out float Out)
        {
            Out = A - B;
        }
        
        void Unity_Add_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A + B;
        }
        
        // Custom interpolators pre vertex
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */
        
        // Graph Vertex
        struct VertexDescription
        {
            float3 Position;
            float3 Normal;
            float3 Tangent;
        };
        
        VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
        {
            VertexDescription description = (VertexDescription)0;
            description.Position = IN.ObjectSpacePosition;
            description.Normal = IN.ObjectSpaceNormal;
            description.Tangent = IN.ObjectSpaceTangent;
            return description;
        }
        
        // Custom interpolators, pre surface
        #ifdef FEATURES_GRAPH_VERTEX
        Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
        {
        return output;
        }
        #define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
        #endif
        
        // Graph Pixel
        struct SurfaceDescription
        {
            float3 BaseColor;
            float Alpha;
            float4 SpriteMask;
        };
        
        SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
        {
            SurfaceDescription surface = (SurfaceDescription)0;
            UnityTexture2D _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float4 _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.tex, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.samplerstate, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.GetTransformedUV(IN.uv0.xy) );
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_R_4_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.r;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_G_5_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.g;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_B_6_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.b;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.a;
            float4 _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4;
            Unity_Multiply_float4_float4(_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4, (_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float.xxxx), _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4);
            float _Split_441d27507a91432eb56b91a83250d8be_R_1_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[0];
            float _Split_441d27507a91432eb56b91a83250d8be_G_2_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[1];
            float _Split_441d27507a91432eb56b91a83250d8be_B_3_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[2];
            float _Split_441d27507a91432eb56b91a83250d8be_A_4_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[3];
            float4 _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4;
            float3 _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3;
            float2 _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2;
            Unity_Combine_float(_Split_441d27507a91432eb56b91a83250d8be_R_1_Float, _Split_441d27507a91432eb56b91a83250d8be_G_2_Float, _Split_441d27507a91432eb56b91a83250d8be_B_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3, _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2);
            float4 _Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4 = IsGammaSpace() ? LinearToSRGB(_Color) : _Color;
            UnityTexture2D _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2 = _FixedOffset;
            float _Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float = _Thickness;
            float2 _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2;
            Unity_Multiply_float2_float2(_Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2, (_Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float.xx), _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2);
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[0];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[1];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_B_3_Float = 0;
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_A_4_Float = 0;
            float2 _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2 = float2(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, 0);
            float2 _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2, _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2);
            float4 _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.tex, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.samplerstate, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2) );
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_R_4_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.r;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_G_5_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.g;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_B_6_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.b;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.a;
            UnityTexture2D _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float);
            float2 _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2 = float2(_Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float, 0);
            float2 _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2, _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2);
            float4 _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.tex, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.samplerstate, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2) );
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_R_4_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.r;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_G_5_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.g;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_B_6_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.b;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.a;
            float _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float, _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float, _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float);
            UnityTexture2D _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2 = float2(0, _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float);
            float2 _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2, _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2);
            float4 _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.tex, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.samplerstate, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2) );
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_R_4_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.r;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_G_5_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.g;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_B_6_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.b;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.a;
            UnityTexture2D _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2 = float2(0, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2, _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2);
            float4 _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.tex, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.samplerstate, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2) );
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_R_4_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.r;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_G_5_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.g;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_B_6_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.b;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.a;
            float _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float, _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float);
            float _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float;
            Unity_Add_float(_Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float, _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float);
            float _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float;
            Unity_Clamp_float(_Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float, 0, 1, _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float);
            float _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float;
            Unity_Subtract_float(_Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float);
            float4 _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4;
            Unity_Multiply_float4_float4(_Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4, (_Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float.xxxx), _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4);
            float4 _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4;
            Unity_Add_float4(_Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4, _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4);
            float _Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[0];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[1];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[2];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[3];
            float4 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGBA_4_Vector4;
            float3 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3;
            float2 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RG_6_Vector2;
            Unity_Combine_float(_Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float, _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float, _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float, 0, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGBA_4_Vector4, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RG_6_Vector2);
            surface.BaseColor = _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3;
            surface.Alpha = _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float;
            surface.SpriteMask = IsGammaSpace() ? float4(1, 1, 1, 1) : float4 (SRGBToLinear(float3(1, 1, 1)), 1);
            return surface;
        }
        
        // --------------------------------------------------
        // Build Graph Inputs
        #ifdef HAVE_VFX_MODIFICATION
        #define VFX_SRP_ATTRIBUTES Attributes
        #define VFX_SRP_VARYINGS Varyings
        #define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
        #endif
        VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
        {
            VertexDescriptionInputs output;
            ZERO_INITIALIZE(VertexDescriptionInputs, output);
        
            output.ObjectSpaceNormal =                          input.normalOS;
            output.ObjectSpaceTangent =                         input.tangentOS.xyz;
            output.ObjectSpacePosition =                        input.positionOS;
        
            return output;
        }
        SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
        {
            SurfaceDescriptionInputs output;
            ZERO_INITIALIZE(SurfaceDescriptionInputs, output);
        
        #ifdef HAVE_VFX_MODIFICATION
        #if VFX_USE_GRAPH_VALUES
            uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
            /* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
        #endif
            /* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */
        
        #endif
        
            
        
        
        
        
        
        
            #if UNITY_UV_STARTS_AT_TOP
            #else
            #endif
        
        
            output.uv0 = input.texCoord0;
        #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
        #else
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        #endif
        #undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        
                return output;
        }
        
        // --------------------------------------------------
        // Main
        
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/2D/ShaderGraph/Includes/SpriteLitPass.hlsl"
        
        // --------------------------------------------------
        // Visual Effect Vertex Invocations
        #ifdef HAVE_VFX_MODIFICATION
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
        #endif
        
        ENDHLSL
        }
        Pass
        {
            Name "Sprite Normal"
            Tags
            {
                "LightMode" = "NormalsRendering"
            }
        
        // Render State
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ZTest [unity_GUIZTestMode]
        ZWrite Off

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        ColorMask [_ColorMask]
        
        // Debug
        // <None>
        
        // --------------------------------------------------
        // Pass
        
        HLSLPROGRAM
        
        // Pragmas
        #pragma target 2.0
        #pragma exclude_renderers d3d11_9x
        #pragma vertex vert
        #pragma fragment frag
        
        // Keywords
        // PassKeywords: <None>
        // GraphKeywords: <None>
        
        // Defines
        
        #define ATTRIBUTES_NEED_NORMAL
        #define ATTRIBUTES_NEED_TANGENT
        #define ATTRIBUTES_NEED_TEXCOORD0
        #define VARYINGS_NEED_NORMAL_WS
        #define VARYINGS_NEED_TANGENT_WS
        #define VARYINGS_NEED_TEXCOORD0
        #define FEATURES_GRAPH_VERTEX
        /* WARNING: $splice Could not find named fragment 'PassInstancing' */
        #define SHADERPASS SHADERPASS_SPRITENORMAL
        
        
        // custom interpolator pre-include
        /* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */
        
        // Includes
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/NormalsRenderingShared.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
        
        // --------------------------------------------------
        // Structs and Packing
        
        // custom interpolators pre packing
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */
        
        struct Attributes
        {
             float3 positionOS : POSITION;
             float3 normalOS : NORMAL;
             float4 tangentOS : TANGENT;
             float4 uv0 : TEXCOORD0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : INSTANCEID_SEMANTIC;
            #endif
        };
        struct Varyings
        {
             float4 positionCS : SV_POSITION;
             float3 normalWS;
             float4 tangentWS;
             float4 texCoord0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        struct SurfaceDescriptionInputs
        {
             float3 TangentSpaceNormal;
             float4 uv0;
        };
        struct VertexDescriptionInputs
        {
             float3 ObjectSpaceNormal;
             float3 ObjectSpaceTangent;
             float3 ObjectSpacePosition;
        };
        struct PackedVaryings
        {
             float4 positionCS : SV_POSITION;
             float4 tangentWS : INTERP0;
             float4 texCoord0 : INTERP1;
             float3 normalWS : INTERP2;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        
        PackedVaryings PackVaryings (Varyings input)
        {
            PackedVaryings output;
            ZERO_INITIALIZE(PackedVaryings, output);
            output.positionCS = input.positionCS;
            output.tangentWS.xyzw = input.tangentWS;
            output.texCoord0.xyzw = input.texCoord0;
            output.normalWS.xyz = input.normalWS;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        Varyings UnpackVaryings (PackedVaryings input)
        {
            Varyings output;
            output.positionCS = input.positionCS;
            output.tangentWS = input.tangentWS.xyzw;
            output.texCoord0 = input.texCoord0.xyzw;
            output.normalWS = input.normalWS.xyz;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        
        // --------------------------------------------------
        // Graph
        
        // Graph Properties
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_TexelSize;
        float _Thickness;
        float4 _Color;
        float2 _FixedOffset;
        CBUFFER_END
        
        
        // Object and Global properties
        SAMPLER(SamplerState_Linear_Repeat);
        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        
        // Graph Includes
        // GraphIncludes: <None>
        
        // -- Property used by ScenePickingPass
        #ifdef SCENEPICKINGPASS
        float4 _SelectionID;
        #endif
        
        // -- Properties used by SceneSelectionPass
        #ifdef SCENESELECTIONPASS
        int _ObjectId;
        int _PassValue;
        #endif
        
        // Graph Functions
        
        void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A * B;
        }
        
        void Unity_Combine_float(float R, float G, float B, float A, out float4 RGBA, out float3 RGB, out float2 RG)
        {
            RGBA = float4(R, G, B, A);
            RGB = float3(R, G, B);
            RG = float2(R, G);
        }
        
        void Unity_Multiply_float2_float2(float2 A, float2 B, out float2 Out)
        {
            Out = A * B;
        }
        
        void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
        {
            Out = UV * Tiling + Offset;
        }
        
        void Unity_Negate_float(float In, out float Out)
        {
            Out = -1 * In;
        }
        
        void Unity_Add_float(float A, float B, out float Out)
        {
            Out = A + B;
        }
        
        void Unity_Clamp_float(float In, float Min, float Max, out float Out)
        {
            Out = clamp(In, Min, Max);
        }
        
        void Unity_Subtract_float(float A, float B, out float Out)
        {
            Out = A - B;
        }
        
        void Unity_Add_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A + B;
        }
        
        // Custom interpolators pre vertex
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */
        
        // Graph Vertex
        struct VertexDescription
        {
            float3 Position;
            float3 Normal;
            float3 Tangent;
        };
        
        VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
        {
            VertexDescription description = (VertexDescription)0;
            description.Position = IN.ObjectSpacePosition;
            description.Normal = IN.ObjectSpaceNormal;
            description.Tangent = IN.ObjectSpaceTangent;
            return description;
        }
        
        // Custom interpolators, pre surface
        #ifdef FEATURES_GRAPH_VERTEX
        Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
        {
        return output;
        }
        #define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
        #endif
        
        // Graph Pixel
        struct SurfaceDescription
        {
            float3 BaseColor;
            float Alpha;
            float3 NormalTS;
        };
        
        SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
        {
            SurfaceDescription surface = (SurfaceDescription)0;
            UnityTexture2D _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float4 _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.tex, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.samplerstate, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.GetTransformedUV(IN.uv0.xy) );
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_R_4_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.r;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_G_5_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.g;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_B_6_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.b;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.a;
            float4 _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4;
            Unity_Multiply_float4_float4(_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4, (_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float.xxxx), _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4);
            float _Split_441d27507a91432eb56b91a83250d8be_R_1_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[0];
            float _Split_441d27507a91432eb56b91a83250d8be_G_2_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[1];
            float _Split_441d27507a91432eb56b91a83250d8be_B_3_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[2];
            float _Split_441d27507a91432eb56b91a83250d8be_A_4_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[3];
            float4 _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4;
            float3 _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3;
            float2 _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2;
            Unity_Combine_float(_Split_441d27507a91432eb56b91a83250d8be_R_1_Float, _Split_441d27507a91432eb56b91a83250d8be_G_2_Float, _Split_441d27507a91432eb56b91a83250d8be_B_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3, _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2);
            float4 _Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4 = IsGammaSpace() ? LinearToSRGB(_Color) : _Color;
            UnityTexture2D _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2 = _FixedOffset;
            float _Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float = _Thickness;
            float2 _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2;
            Unity_Multiply_float2_float2(_Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2, (_Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float.xx), _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2);
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[0];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[1];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_B_3_Float = 0;
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_A_4_Float = 0;
            float2 _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2 = float2(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, 0);
            float2 _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2, _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2);
            float4 _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.tex, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.samplerstate, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2) );
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_R_4_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.r;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_G_5_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.g;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_B_6_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.b;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.a;
            UnityTexture2D _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float);
            float2 _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2 = float2(_Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float, 0);
            float2 _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2, _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2);
            float4 _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.tex, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.samplerstate, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2) );
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_R_4_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.r;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_G_5_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.g;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_B_6_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.b;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.a;
            float _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float, _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float, _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float);
            UnityTexture2D _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2 = float2(0, _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float);
            float2 _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2, _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2);
            float4 _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.tex, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.samplerstate, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2) );
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_R_4_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.r;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_G_5_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.g;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_B_6_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.b;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.a;
            UnityTexture2D _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2 = float2(0, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2, _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2);
            float4 _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.tex, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.samplerstate, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2) );
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_R_4_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.r;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_G_5_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.g;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_B_6_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.b;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.a;
            float _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float, _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float);
            float _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float;
            Unity_Add_float(_Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float, _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float);
            float _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float;
            Unity_Clamp_float(_Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float, 0, 1, _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float);
            float _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float;
            Unity_Subtract_float(_Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float);
            float4 _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4;
            Unity_Multiply_float4_float4(_Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4, (_Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float.xxxx), _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4);
            float4 _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4;
            Unity_Add_float4(_Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4, _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4);
            float _Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[0];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[1];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[2];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[3];
            float4 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGBA_4_Vector4;
            float3 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3;
            float2 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RG_6_Vector2;
            Unity_Combine_float(_Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float, _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float, _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float, 0, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGBA_4_Vector4, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RG_6_Vector2);
            surface.BaseColor = _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3;
            surface.Alpha = _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float;
            surface.NormalTS = IN.TangentSpaceNormal;
            return surface;
        }
        
        // --------------------------------------------------
        // Build Graph Inputs
        #ifdef HAVE_VFX_MODIFICATION
        #define VFX_SRP_ATTRIBUTES Attributes
        #define VFX_SRP_VARYINGS Varyings
        #define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
        #endif
        VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
        {
            VertexDescriptionInputs output;
            ZERO_INITIALIZE(VertexDescriptionInputs, output);
        
            output.ObjectSpaceNormal =                          input.normalOS;
            output.ObjectSpaceTangent =                         input.tangentOS.xyz;
            output.ObjectSpacePosition =                        input.positionOS;
        
            return output;
        }
        SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
        {
            SurfaceDescriptionInputs output;
            ZERO_INITIALIZE(SurfaceDescriptionInputs, output);
        
        #ifdef HAVE_VFX_MODIFICATION
        #if VFX_USE_GRAPH_VALUES
            uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
            /* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
        #endif
            /* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */
        
        #endif
        
            
        
        
        
            output.TangentSpaceNormal = float3(0.0f, 0.0f, 1.0f);
        
        
        
            #if UNITY_UV_STARTS_AT_TOP
            #else
            #endif
        
        
            output.uv0 = input.texCoord0;
        #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
        #else
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        #endif
        #undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        
                return output;
        }
        
        // --------------------------------------------------
        // Main
        
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/2D/ShaderGraph/Includes/SpriteNormalPass.hlsl"
        
        // --------------------------------------------------
        // Visual Effect Vertex Invocations
        #ifdef HAVE_VFX_MODIFICATION
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
        #endif
        
        ENDHLSL
        }
        Pass
        {
            Name "SceneSelectionPass"
            Tags
            {
                "LightMode" = "SceneSelectionPass"
            }
        
        // Render State
        Cull Off
        
        // Debug
        // <None>
        
        // --------------------------------------------------
        // Pass
        
        HLSLPROGRAM
        
        // Pragmas
        #pragma target 2.0
        #pragma exclude_renderers d3d11_9x
        #pragma vertex vert
        #pragma fragment frag
        
        // Keywords
        // PassKeywords: <None>
        // GraphKeywords: <None>
        
        // Defines
        
        #define ATTRIBUTES_NEED_NORMAL
        #define ATTRIBUTES_NEED_TANGENT
        #define ATTRIBUTES_NEED_TEXCOORD0
        #define VARYINGS_NEED_TEXCOORD0
        #define FEATURES_GRAPH_VERTEX
        /* WARNING: $splice Could not find named fragment 'PassInstancing' */
        #define SHADERPASS SHADERPASS_DEPTHONLY
        #define SCENESELECTIONPASS 1
        
        
        
        // custom interpolator pre-include
        /* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */
        
        // Includes
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
        
        // --------------------------------------------------
        // Structs and Packing
        
        // custom interpolators pre packing
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */
        
        struct Attributes
        {
             float3 positionOS : POSITION;
             float3 normalOS : NORMAL;
             float4 tangentOS : TANGENT;
             float4 uv0 : TEXCOORD0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : INSTANCEID_SEMANTIC;
            #endif
        };
        struct Varyings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        struct SurfaceDescriptionInputs
        {
             float4 uv0;
        };
        struct VertexDescriptionInputs
        {
             float3 ObjectSpaceNormal;
             float3 ObjectSpaceTangent;
             float3 ObjectSpacePosition;
        };
        struct PackedVaryings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0 : INTERP0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        
        PackedVaryings PackVaryings (Varyings input)
        {
            PackedVaryings output;
            ZERO_INITIALIZE(PackedVaryings, output);
            output.positionCS = input.positionCS;
            output.texCoord0.xyzw = input.texCoord0;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        Varyings UnpackVaryings (PackedVaryings input)
        {
            Varyings output;
            output.positionCS = input.positionCS;
            output.texCoord0 = input.texCoord0.xyzw;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        
        // --------------------------------------------------
        // Graph
        
        // Graph Properties
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_TexelSize;
        float _Thickness;
        float4 _Color;
        float2 _FixedOffset;
        CBUFFER_END
        
        
        // Object and Global properties
        SAMPLER(SamplerState_Linear_Repeat);
        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        
        // Graph Includes
        // GraphIncludes: <None>
        
        // -- Property used by ScenePickingPass
        #ifdef SCENEPICKINGPASS
        float4 _SelectionID;
        #endif
        
        // -- Properties used by SceneSelectionPass
        #ifdef SCENESELECTIONPASS
        int _ObjectId;
        int _PassValue;
        #endif
        
        // Graph Functions
        
        void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A * B;
        }
        
        void Unity_Combine_float(float R, float G, float B, float A, out float4 RGBA, out float3 RGB, out float2 RG)
        {
            RGBA = float4(R, G, B, A);
            RGB = float3(R, G, B);
            RG = float2(R, G);
        }
        
        void Unity_Multiply_float2_float2(float2 A, float2 B, out float2 Out)
        {
            Out = A * B;
        }
        
        void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
        {
            Out = UV * Tiling + Offset;
        }
        
        void Unity_Negate_float(float In, out float Out)
        {
            Out = -1 * In;
        }
        
        void Unity_Add_float(float A, float B, out float Out)
        {
            Out = A + B;
        }
        
        void Unity_Clamp_float(float In, float Min, float Max, out float Out)
        {
            Out = clamp(In, Min, Max);
        }
        
        void Unity_Subtract_float(float A, float B, out float Out)
        {
            Out = A - B;
        }
        
        void Unity_Add_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A + B;
        }
        
        // Custom interpolators pre vertex
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */
        
        // Graph Vertex
        struct VertexDescription
        {
            float3 Position;
            float3 Normal;
            float3 Tangent;
        };
        
        VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
        {
            VertexDescription description = (VertexDescription)0;
            description.Position = IN.ObjectSpacePosition;
            description.Normal = IN.ObjectSpaceNormal;
            description.Tangent = IN.ObjectSpaceTangent;
            return description;
        }
        
        // Custom interpolators, pre surface
        #ifdef FEATURES_GRAPH_VERTEX
        Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
        {
        return output;
        }
        #define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
        #endif
        
        // Graph Pixel
        struct SurfaceDescription
        {
            float Alpha;
        };
        
        SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
        {
            SurfaceDescription surface = (SurfaceDescription)0;
            UnityTexture2D _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float4 _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.tex, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.samplerstate, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.GetTransformedUV(IN.uv0.xy) );
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_R_4_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.r;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_G_5_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.g;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_B_6_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.b;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.a;
            float4 _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4;
            Unity_Multiply_float4_float4(_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4, (_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float.xxxx), _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4);
            float _Split_441d27507a91432eb56b91a83250d8be_R_1_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[0];
            float _Split_441d27507a91432eb56b91a83250d8be_G_2_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[1];
            float _Split_441d27507a91432eb56b91a83250d8be_B_3_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[2];
            float _Split_441d27507a91432eb56b91a83250d8be_A_4_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[3];
            float4 _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4;
            float3 _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3;
            float2 _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2;
            Unity_Combine_float(_Split_441d27507a91432eb56b91a83250d8be_R_1_Float, _Split_441d27507a91432eb56b91a83250d8be_G_2_Float, _Split_441d27507a91432eb56b91a83250d8be_B_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3, _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2);
            float4 _Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4 = IsGammaSpace() ? LinearToSRGB(_Color) : _Color;
            UnityTexture2D _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2 = _FixedOffset;
            float _Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float = _Thickness;
            float2 _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2;
            Unity_Multiply_float2_float2(_Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2, (_Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float.xx), _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2);
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[0];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[1];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_B_3_Float = 0;
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_A_4_Float = 0;
            float2 _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2 = float2(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, 0);
            float2 _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2, _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2);
            float4 _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.tex, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.samplerstate, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2) );
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_R_4_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.r;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_G_5_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.g;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_B_6_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.b;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.a;
            UnityTexture2D _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float);
            float2 _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2 = float2(_Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float, 0);
            float2 _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2, _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2);
            float4 _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.tex, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.samplerstate, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2) );
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_R_4_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.r;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_G_5_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.g;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_B_6_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.b;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.a;
            float _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float, _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float, _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float);
            UnityTexture2D _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2 = float2(0, _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float);
            float2 _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2, _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2);
            float4 _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.tex, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.samplerstate, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2) );
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_R_4_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.r;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_G_5_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.g;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_B_6_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.b;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.a;
            UnityTexture2D _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2 = float2(0, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2, _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2);
            float4 _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.tex, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.samplerstate, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2) );
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_R_4_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.r;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_G_5_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.g;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_B_6_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.b;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.a;
            float _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float, _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float);
            float _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float;
            Unity_Add_float(_Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float, _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float);
            float _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float;
            Unity_Clamp_float(_Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float, 0, 1, _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float);
            float _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float;
            Unity_Subtract_float(_Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float);
            float4 _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4;
            Unity_Multiply_float4_float4(_Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4, (_Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float.xxxx), _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4);
            float4 _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4;
            Unity_Add_float4(_Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4, _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4);
            float _Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[0];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[1];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[2];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[3];
            surface.Alpha = _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float;
            return surface;
        }
        
        // --------------------------------------------------
        // Build Graph Inputs
        #ifdef HAVE_VFX_MODIFICATION
        #define VFX_SRP_ATTRIBUTES Attributes
        #define VFX_SRP_VARYINGS Varyings
        #define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
        #endif
        VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
        {
            VertexDescriptionInputs output;
            ZERO_INITIALIZE(VertexDescriptionInputs, output);
        
            output.ObjectSpaceNormal =                          input.normalOS;
            output.ObjectSpaceTangent =                         input.tangentOS.xyz;
            output.ObjectSpacePosition =                        input.positionOS;
        
            return output;
        }
        SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
        {
            SurfaceDescriptionInputs output;
            ZERO_INITIALIZE(SurfaceDescriptionInputs, output);
        
        #ifdef HAVE_VFX_MODIFICATION
        #if VFX_USE_GRAPH_VALUES
            uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
            /* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
        #endif
            /* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */
        
        #endif
        
            
        
        
        
        
        
        
            #if UNITY_UV_STARTS_AT_TOP
            #else
            #endif
        
        
            output.uv0 = input.texCoord0;
        #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
        #else
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        #endif
        #undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        
                return output;
        }
        
        // --------------------------------------------------
        // Main
        
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/SelectionPickingPass.hlsl"
        
        // --------------------------------------------------
        // Visual Effect Vertex Invocations
        #ifdef HAVE_VFX_MODIFICATION
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
        #endif
        
        ENDHLSL
        }
        Pass
        {
            Name "ScenePickingPass"
            Tags
            {
                "LightMode" = "Picking"
            }
        
        // Render State
        Cull Back
        
        // Debug
        // <None>
        
        // --------------------------------------------------
        // Pass
        
        HLSLPROGRAM
        
        // Pragmas
        #pragma target 2.0
        #pragma exclude_renderers d3d11_9x
        #pragma vertex vert
        #pragma fragment frag
        
        // Keywords
        // PassKeywords: <None>
        // GraphKeywords: <None>
        
        // Defines
        
        #define ATTRIBUTES_NEED_NORMAL
        #define ATTRIBUTES_NEED_TANGENT
        #define ATTRIBUTES_NEED_TEXCOORD0
        #define VARYINGS_NEED_TEXCOORD0
        #define FEATURES_GRAPH_VERTEX
        /* WARNING: $splice Could not find named fragment 'PassInstancing' */
        #define SHADERPASS SHADERPASS_DEPTHONLY
        #define SCENEPICKINGPASS 1
        
        
        
        // custom interpolator pre-include
        /* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */
        
        // Includes
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
        
        // --------------------------------------------------
        // Structs and Packing
        
        // custom interpolators pre packing
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */
        
        struct Attributes
        {
             float3 positionOS : POSITION;
             float3 normalOS : NORMAL;
             float4 tangentOS : TANGENT;
             float4 uv0 : TEXCOORD0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : INSTANCEID_SEMANTIC;
            #endif
        };
        struct Varyings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        struct SurfaceDescriptionInputs
        {
             float4 uv0;
        };
        struct VertexDescriptionInputs
        {
             float3 ObjectSpaceNormal;
             float3 ObjectSpaceTangent;
             float3 ObjectSpacePosition;
        };
        struct PackedVaryings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0 : INTERP0;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        
        PackedVaryings PackVaryings (Varyings input)
        {
            PackedVaryings output;
            ZERO_INITIALIZE(PackedVaryings, output);
            output.positionCS = input.positionCS;
            output.texCoord0.xyzw = input.texCoord0;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        Varyings UnpackVaryings (PackedVaryings input)
        {
            Varyings output;
            output.positionCS = input.positionCS;
            output.texCoord0 = input.texCoord0.xyzw;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        
        // --------------------------------------------------
        // Graph
        
        // Graph Properties
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_TexelSize;
        float _Thickness;
        float4 _Color;
        float2 _FixedOffset;
        CBUFFER_END
        
        
        // Object and Global properties
        SAMPLER(SamplerState_Linear_Repeat);
        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        
        // Graph Includes
        // GraphIncludes: <None>
        
        // -- Property used by ScenePickingPass
        #ifdef SCENEPICKINGPASS
        float4 _SelectionID;
        #endif
        
        // -- Properties used by SceneSelectionPass
        #ifdef SCENESELECTIONPASS
        int _ObjectId;
        int _PassValue;
        #endif
        
        // Graph Functions
        
        void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A * B;
        }
        
        void Unity_Combine_float(float R, float G, float B, float A, out float4 RGBA, out float3 RGB, out float2 RG)
        {
            RGBA = float4(R, G, B, A);
            RGB = float3(R, G, B);
            RG = float2(R, G);
        }
        
        void Unity_Multiply_float2_float2(float2 A, float2 B, out float2 Out)
        {
            Out = A * B;
        }
        
        void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
        {
            Out = UV * Tiling + Offset;
        }
        
        void Unity_Negate_float(float In, out float Out)
        {
            Out = -1 * In;
        }
        
        void Unity_Add_float(float A, float B, out float Out)
        {
            Out = A + B;
        }
        
        void Unity_Clamp_float(float In, float Min, float Max, out float Out)
        {
            Out = clamp(In, Min, Max);
        }
        
        void Unity_Subtract_float(float A, float B, out float Out)
        {
            Out = A - B;
        }
        
        void Unity_Add_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A + B;
        }
        
        // Custom interpolators pre vertex
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */
        
        // Graph Vertex
        struct VertexDescription
        {
            float3 Position;
            float3 Normal;
            float3 Tangent;
        };
        
        VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
        {
            VertexDescription description = (VertexDescription)0;
            description.Position = IN.ObjectSpacePosition;
            description.Normal = IN.ObjectSpaceNormal;
            description.Tangent = IN.ObjectSpaceTangent;
            return description;
        }
        
        // Custom interpolators, pre surface
        #ifdef FEATURES_GRAPH_VERTEX
        Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
        {
        return output;
        }
        #define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
        #endif
        
        // Graph Pixel
        struct SurfaceDescription
        {
            float Alpha;
        };
        
        SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
        {
            SurfaceDescription surface = (SurfaceDescription)0;
            UnityTexture2D _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float4 _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.tex, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.samplerstate, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.GetTransformedUV(IN.uv0.xy) );
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_R_4_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.r;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_G_5_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.g;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_B_6_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.b;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.a;
            float4 _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4;
            Unity_Multiply_float4_float4(_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4, (_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float.xxxx), _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4);
            float _Split_441d27507a91432eb56b91a83250d8be_R_1_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[0];
            float _Split_441d27507a91432eb56b91a83250d8be_G_2_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[1];
            float _Split_441d27507a91432eb56b91a83250d8be_B_3_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[2];
            float _Split_441d27507a91432eb56b91a83250d8be_A_4_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[3];
            float4 _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4;
            float3 _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3;
            float2 _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2;
            Unity_Combine_float(_Split_441d27507a91432eb56b91a83250d8be_R_1_Float, _Split_441d27507a91432eb56b91a83250d8be_G_2_Float, _Split_441d27507a91432eb56b91a83250d8be_B_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3, _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2);
            float4 _Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4 = IsGammaSpace() ? LinearToSRGB(_Color) : _Color;
            UnityTexture2D _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2 = _FixedOffset;
            float _Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float = _Thickness;
            float2 _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2;
            Unity_Multiply_float2_float2(_Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2, (_Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float.xx), _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2);
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[0];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[1];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_B_3_Float = 0;
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_A_4_Float = 0;
            float2 _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2 = float2(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, 0);
            float2 _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2, _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2);
            float4 _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.tex, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.samplerstate, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2) );
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_R_4_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.r;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_G_5_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.g;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_B_6_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.b;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.a;
            UnityTexture2D _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float);
            float2 _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2 = float2(_Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float, 0);
            float2 _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2, _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2);
            float4 _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.tex, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.samplerstate, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2) );
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_R_4_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.r;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_G_5_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.g;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_B_6_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.b;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.a;
            float _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float, _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float, _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float);
            UnityTexture2D _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2 = float2(0, _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float);
            float2 _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2, _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2);
            float4 _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.tex, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.samplerstate, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2) );
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_R_4_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.r;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_G_5_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.g;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_B_6_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.b;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.a;
            UnityTexture2D _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2 = float2(0, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2, _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2);
            float4 _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.tex, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.samplerstate, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2) );
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_R_4_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.r;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_G_5_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.g;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_B_6_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.b;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.a;
            float _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float, _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float);
            float _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float;
            Unity_Add_float(_Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float, _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float);
            float _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float;
            Unity_Clamp_float(_Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float, 0, 1, _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float);
            float _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float;
            Unity_Subtract_float(_Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float);
            float4 _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4;
            Unity_Multiply_float4_float4(_Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4, (_Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float.xxxx), _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4);
            float4 _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4;
            Unity_Add_float4(_Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4, _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4);
            float _Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[0];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[1];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[2];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[3];
            surface.Alpha = _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float;
            return surface;
        }
        
        // --------------------------------------------------
        // Build Graph Inputs
        #ifdef HAVE_VFX_MODIFICATION
        #define VFX_SRP_ATTRIBUTES Attributes
        #define VFX_SRP_VARYINGS Varyings
        #define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
        #endif
        VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
        {
            VertexDescriptionInputs output;
            ZERO_INITIALIZE(VertexDescriptionInputs, output);
        
            output.ObjectSpaceNormal =                          input.normalOS;
            output.ObjectSpaceTangent =                         input.tangentOS.xyz;
            output.ObjectSpacePosition =                        input.positionOS;
        
            return output;
        }
        SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
        {
            SurfaceDescriptionInputs output;
            ZERO_INITIALIZE(SurfaceDescriptionInputs, output);
        
        #ifdef HAVE_VFX_MODIFICATION
        #if VFX_USE_GRAPH_VALUES
            uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
            /* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
        #endif
            /* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */
        
        #endif
        
            
        
        
        
        
        
        
            #if UNITY_UV_STARTS_AT_TOP
            #else
            #endif
        
        
            output.uv0 = input.texCoord0;
        #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
        #else
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        #endif
        #undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        
                return output;
        }
        
        // --------------------------------------------------
        // Main
        
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/SelectionPickingPass.hlsl"
        
        // --------------------------------------------------
        // Visual Effect Vertex Invocations
        #ifdef HAVE_VFX_MODIFICATION
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
        #endif
        
        ENDHLSL
        }
        Pass
        {
            Name "Sprite Forward"
            Tags
            {
                "LightMode" = "UniversalForward"
            }
        
        // Render State
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ZTest [unity_GUIZTestMode]
        ZWrite Off

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        ColorMask [_ColorMask]
        
        // Debug
        // <None>
        
        // --------------------------------------------------
        // Pass
        
        HLSLPROGRAM
        
        // Pragmas
        #pragma target 2.0
        #pragma exclude_renderers d3d11_9x
        #pragma vertex vert
        #pragma fragment frag
        
        // Keywords
        #pragma multi_compile_fragment _ DEBUG_DISPLAY
        // GraphKeywords: <None>
        
        // Defines
        
        #define ATTRIBUTES_NEED_NORMAL
        #define ATTRIBUTES_NEED_TANGENT
        #define ATTRIBUTES_NEED_TEXCOORD0
        #define ATTRIBUTES_NEED_COLOR
        #define VARYINGS_NEED_POSITION_WS
        #define VARYINGS_NEED_TEXCOORD0
        #define VARYINGS_NEED_COLOR
        #define FEATURES_GRAPH_VERTEX
        /* WARNING: $splice Could not find named fragment 'PassInstancing' */
        #define SHADERPASS SHADERPASS_SPRITEFORWARD
        
        
        // custom interpolator pre-include
        /* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */
        
        // Includes
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"
        
        // --------------------------------------------------
        // Structs and Packing
        
        // custom interpolators pre packing
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */
        
        struct Attributes
        {
             float3 positionOS : POSITION;
             float3 normalOS : NORMAL;
             float4 tangentOS : TANGENT;
             float4 uv0 : TEXCOORD0;
             float4 color : COLOR;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : INSTANCEID_SEMANTIC;
            #endif
        };
        struct Varyings
        {
             float4 positionCS : SV_POSITION;
             float3 positionWS;
             float4 texCoord0;
             float4 color;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        struct SurfaceDescriptionInputs
        {
             float3 TangentSpaceNormal;
             float4 uv0;
        };
        struct VertexDescriptionInputs
        {
             float3 ObjectSpaceNormal;
             float3 ObjectSpaceTangent;
             float3 ObjectSpacePosition;
        };
        struct PackedVaryings
        {
             float4 positionCS : SV_POSITION;
             float4 texCoord0 : INTERP0;
             float4 color : INTERP1;
             float3 positionWS : INTERP2;
            #if UNITY_ANY_INSTANCING_ENABLED
             uint instanceID : CUSTOM_INSTANCE_ID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
             uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
             uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
             FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
            #endif
        };
        
        PackedVaryings PackVaryings (Varyings input)
        {
            PackedVaryings output;
            ZERO_INITIALIZE(PackedVaryings, output);
            output.positionCS = input.positionCS;
            output.texCoord0.xyzw = input.texCoord0;
            output.color.xyzw = input.color;
            output.positionWS.xyz = input.positionWS;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        Varyings UnpackVaryings (PackedVaryings input)
        {
            Varyings output;
            output.positionCS = input.positionCS;
            output.texCoord0 = input.texCoord0.xyzw;
            output.color = input.color.xyzw;
            output.positionWS = input.positionWS.xyz;
            #if UNITY_ANY_INSTANCING_ENABLED
            output.instanceID = input.instanceID;
            #endif
            #if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
            output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
            #endif
            #if (defined(UNITY_STEREO_INSTANCING_ENABLED))
            output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
            #endif
            #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
            output.cullFace = input.cullFace;
            #endif
            return output;
        }
        
        
        // --------------------------------------------------
        // Graph
        
        // Graph Properties
        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_TexelSize;
        float _Thickness;
        float4 _Color;
        float2 _FixedOffset;
        CBUFFER_END
        
        
        // Object and Global properties
        SAMPLER(SamplerState_Linear_Repeat);
        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        
        // Graph Includes
        // GraphIncludes: <None>
        
        // -- Property used by ScenePickingPass
        #ifdef SCENEPICKINGPASS
        float4 _SelectionID;
        #endif
        
        // -- Properties used by SceneSelectionPass
        #ifdef SCENESELECTIONPASS
        int _ObjectId;
        int _PassValue;
        #endif
        
        // Graph Functions
        
        void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A * B;
        }
        
        void Unity_Combine_float(float R, float G, float B, float A, out float4 RGBA, out float3 RGB, out float2 RG)
        {
            RGBA = float4(R, G, B, A);
            RGB = float3(R, G, B);
            RG = float2(R, G);
        }
        
        void Unity_Multiply_float2_float2(float2 A, float2 B, out float2 Out)
        {
            Out = A * B;
        }
        
        void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
        {
            Out = UV * Tiling + Offset;
        }
        
        void Unity_Negate_float(float In, out float Out)
        {
            Out = -1 * In;
        }
        
        void Unity_Add_float(float A, float B, out float Out)
        {
            Out = A + B;
        }
        
        void Unity_Clamp_float(float In, float Min, float Max, out float Out)
        {
            Out = clamp(In, Min, Max);
        }
        
        void Unity_Subtract_float(float A, float B, out float Out)
        {
            Out = A - B;
        }
        
        void Unity_Add_float4(float4 A, float4 B, out float4 Out)
        {
            Out = A + B;
        }
        
        // Custom interpolators pre vertex
        /* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */
        
        // Graph Vertex
        struct VertexDescription
        {
            float3 Position;
            float3 Normal;
            float3 Tangent;
        };
        
        VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
        {
            VertexDescription description = (VertexDescription)0;
            description.Position = IN.ObjectSpacePosition;
            description.Normal = IN.ObjectSpaceNormal;
            description.Tangent = IN.ObjectSpaceTangent;
            return description;
        }
        
        // Custom interpolators, pre surface
        #ifdef FEATURES_GRAPH_VERTEX
        Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
        {
        return output;
        }
        #define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
        #endif
        
        // Graph Pixel
        struct SurfaceDescription
        {
            float3 BaseColor;
            float Alpha;
            float3 NormalTS;
        };
        
        SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
        {
            SurfaceDescription surface = (SurfaceDescription)0;
            UnityTexture2D _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float4 _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.tex, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.samplerstate, _Property_24459c953db044aa82927b50956c5a3c_Out_0_Texture2D.GetTransformedUV(IN.uv0.xy) );
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_R_4_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.r;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_G_5_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.g;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_B_6_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.b;
            float _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float = _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4.a;
            float4 _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4;
            Unity_Multiply_float4_float4(_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_RGBA_0_Vector4, (_SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float.xxxx), _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4);
            float _Split_441d27507a91432eb56b91a83250d8be_R_1_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[0];
            float _Split_441d27507a91432eb56b91a83250d8be_G_2_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[1];
            float _Split_441d27507a91432eb56b91a83250d8be_B_3_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[2];
            float _Split_441d27507a91432eb56b91a83250d8be_A_4_Float = _Multiply_b3cc776b31ac4b50908156bbfcef37e8_Out_2_Vector4[3];
            float4 _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4;
            float3 _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3;
            float2 _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2;
            Unity_Combine_float(_Split_441d27507a91432eb56b91a83250d8be_R_1_Float, _Split_441d27507a91432eb56b91a83250d8be_G_2_Float, _Split_441d27507a91432eb56b91a83250d8be_B_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Combine_bfa9b19714f64dac892249368b93e0cb_RGB_5_Vector3, _Combine_bfa9b19714f64dac892249368b93e0cb_RG_6_Vector2);
            float4 _Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4 = IsGammaSpace() ? LinearToSRGB(_Color) : _Color;
            UnityTexture2D _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2 = _FixedOffset;
            float _Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float = _Thickness;
            float2 _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2;
            Unity_Multiply_float2_float2(_Property_5cd247cb083d4a9aa88c0aa73a7091dc_Out_0_Vector2, (_Property_df588e8f614c4899b836e1021f7934c9_Out_0_Float.xx), _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2);
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[0];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float = _Multiply_3e8eed9c53be4dab8a8b39afc3d85be6_Out_2_Vector2[1];
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_B_3_Float = 0;
            float _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_A_4_Float = 0;
            float2 _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2 = float2(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, 0);
            float2 _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_741620dfa4364ae69f7a8a42be90381d_Out_0_Vector2, _TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2);
            float4 _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.tex, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.samplerstate, _Property_81c76dc621df412eb4a7082b9465342e_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7c332c1268d04176945ccc817830e005_Out_3_Vector2) );
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_R_4_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.r;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_G_5_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.g;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_B_6_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.b;
            float _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float = _SampleTexture2D_b3a76b899cde49c38a3049292df9f515_RGBA_0_Vector4.a;
            UnityTexture2D _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_R_1_Float, _Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float);
            float2 _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2 = float2(_Negate_7e267fd2035f4f06ad180cc4bcdcf039_Out_1_Float, 0);
            float2 _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_202fc972199f4b329b5d37f2e602648f_Out_0_Vector2, _TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2);
            float4 _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.tex, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.samplerstate, _Property_aeb9d9f5567341e3bed1627ccef3ed80_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_f3fb48a5142049f489338b65aa7f489b_Out_3_Vector2) );
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_R_4_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.r;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_G_5_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.g;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_B_6_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.b;
            float _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float = _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_RGBA_0_Vector4.a;
            float _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_b3a76b899cde49c38a3049292df9f515_A_7_Float, _SampleTexture2D_01469d3413b64e02a401cf43de51ba52_A_7_Float, _Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float);
            UnityTexture2D _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float2 _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2 = float2(0, _Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float);
            float2 _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_50da4c33f4d146469bbf2a5be52284e8_Out_0_Vector2, _TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2);
            float4 _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.tex, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.samplerstate, _Property_34c1503a7ec14bd7a528a86cf104f9a5_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b1d2213999f94900bdb94c2b5ab8e94c_Out_3_Vector2) );
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_R_4_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.r;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_G_5_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.g;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_B_6_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.b;
            float _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float = _SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_RGBA_0_Vector4.a;
            UnityTexture2D _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_MainTex);
            float _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float;
            Unity_Negate_float(_Split_f9c17290dc2a4dbf9ff8a74d9592d9f7_G_2_Float, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2 = float2(0, _Negate_d609fe328a044f5e8dcdde35c733928f_Out_1_Float);
            float2 _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2;
            Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), _Vector2_159e253c433f48aa97b324050342cf77_Out_0_Vector2, _TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2);
            float4 _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.tex, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.samplerstate, _Property_45ddf689a6ba4974aa51dee41fc217eb_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_b29c596e80e44e839c4ebca215219fcb_Out_3_Vector2) );
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_R_4_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.r;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_G_5_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.g;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_B_6_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.b;
            float _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float = _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_RGBA_0_Vector4.a;
            float _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float;
            Unity_Add_float(_SampleTexture2D_752fc9c240e94ab7a66d1786184ed85e_A_7_Float, _SampleTexture2D_0ca0849cc07d4c389ef8c64a3e598be2_A_7_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float);
            float _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float;
            Unity_Add_float(_Add_8ca5093a07c5428cb536c9dd63c3b465_Out_2_Float, _Add_1927dd4a67254c3388ffde1212deb280_Out_2_Float, _Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float);
            float _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float;
            Unity_Clamp_float(_Add_988c0fcb746a44f7bd3cc642d81892ce_Out_2_Float, 0, 1, _Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float);
            float _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float;
            Unity_Subtract_float(_Clamp_cbb60de2394447118a54595c2d558baf_Out_3_Float, _SampleTexture2D_4b737ac9f7974bea8775c86b9f78b313_A_7_Float, _Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float);
            float4 _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4;
            Unity_Multiply_float4_float4(_Property_586c5b44773d4db09fff33d14b48a9ae_Out_0_Vector4, (_Subtract_ebc23e82455e4ed9b5012a18a452e466_Out_2_Float.xxxx), _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4);
            float4 _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4;
            Unity_Add_float4(_Combine_bfa9b19714f64dac892249368b93e0cb_RGBA_4_Vector4, _Multiply_64c21179e786442cb4490ae3bfb5fd79_Out_2_Vector4, _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4);
            float _Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[0];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[1];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[2];
            float _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float = _Add_a9cfed39b0884eb3951833a5dbbf695b_Out_2_Vector4[3];
            float4 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGBA_4_Vector4;
            float3 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3;
            float2 _Combine_4d95c8a67d5841c29450bf6aff9351b3_RG_6_Vector2;
            Unity_Combine_float(_Split_f0ecd38f7735457995b66542a34d0a8d_R_1_Float, _Split_f0ecd38f7735457995b66542a34d0a8d_G_2_Float, _Split_f0ecd38f7735457995b66542a34d0a8d_B_3_Float, 0, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGBA_4_Vector4, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3, _Combine_4d95c8a67d5841c29450bf6aff9351b3_RG_6_Vector2);
            surface.BaseColor = _Combine_4d95c8a67d5841c29450bf6aff9351b3_RGB_5_Vector3;
            surface.Alpha = _Split_f0ecd38f7735457995b66542a34d0a8d_A_4_Float;
            surface.NormalTS = IN.TangentSpaceNormal;
            return surface;
        }
        
        // --------------------------------------------------
        // Build Graph Inputs
        #ifdef HAVE_VFX_MODIFICATION
        #define VFX_SRP_ATTRIBUTES Attributes
        #define VFX_SRP_VARYINGS Varyings
        #define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
        #endif
        VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
        {
            VertexDescriptionInputs output;
            ZERO_INITIALIZE(VertexDescriptionInputs, output);
        
            output.ObjectSpaceNormal =                          input.normalOS;
            output.ObjectSpaceTangent =                         input.tangentOS.xyz;
            output.ObjectSpacePosition =                        input.positionOS;
        
            return output;
        }
        SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
        {
            SurfaceDescriptionInputs output;
            ZERO_INITIALIZE(SurfaceDescriptionInputs, output);
        
        #ifdef HAVE_VFX_MODIFICATION
        #if VFX_USE_GRAPH_VALUES
            uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
            /* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
        #endif
            /* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */
        
        #endif
        
            
        
        
        
            output.TangentSpaceNormal = float3(0.0f, 0.0f, 1.0f);
        
        
        
            #if UNITY_UV_STARTS_AT_TOP
            #else
            #endif
        
        
            output.uv0 = input.texCoord0;
        #if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
        #else
        #define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        #endif
        #undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
        
                return output;
        }
        
        // --------------------------------------------------
        // Main
        
        #include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Editor/2D/ShaderGraph/Includes/SpriteForwardPass.hlsl"
        
        // --------------------------------------------------
        // Visual Effect Vertex Invocations
        #ifdef HAVE_VFX_MODIFICATION
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
        #endif
        
        ENDHLSL
        }
    }
    CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
    FallBack "Hidden/Shader Graph/FallbackError"
}