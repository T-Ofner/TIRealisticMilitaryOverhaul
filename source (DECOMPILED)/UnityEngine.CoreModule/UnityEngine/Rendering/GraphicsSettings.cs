using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.Rendering
{
	// Token: 0x020003A6 RID: 934
	[StaticAccessor("GetGraphicsSettings()", StaticAccessorType.Dot)]
	[NativeHeader("Runtime/Camera/GraphicsSettings.h")]
	public sealed class GraphicsSettings : Object
	{
		// Token: 0x06001D81 RID: 7553 RVA: 0x0000D992 File Offset: 0x0000BB92
		private GraphicsSettings()
		{
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001D82 RID: 7554
		// (set) Token: 0x06001D83 RID: 7555
		public static extern TransparencySortMode transparencySortMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001D84 RID: 7556 RVA: 0x000302E8 File Offset: 0x0002E4E8
		// (set) Token: 0x06001D85 RID: 7557 RVA: 0x000302FD File Offset: 0x0002E4FD
		public static Vector3 transparencySortAxis
		{
			get
			{
				Vector3 vector;
				GraphicsSettings.get_transparencySortAxis_Injected(out vector);
				return vector;
			}
			set
			{
				GraphicsSettings.set_transparencySortAxis_Injected(ref value);
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001D86 RID: 7558
		// (set) Token: 0x06001D87 RID: 7559
		public static extern bool realtimeDirectRectangularAreaLights
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001D88 RID: 7560
		// (set) Token: 0x06001D89 RID: 7561
		public static extern bool lightsUseLinearIntensity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001D8A RID: 7562
		// (set) Token: 0x06001D8B RID: 7563
		public static extern bool lightsUseColorTemperature
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001D8C RID: 7564
		// (set) Token: 0x06001D8D RID: 7565
		public static extern uint defaultRenderingLayerMask
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001D8E RID: 7566
		// (set) Token: 0x06001D8F RID: 7567
		public static extern bool useScriptableRenderPipelineBatching
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001D90 RID: 7568
		// (set) Token: 0x06001D91 RID: 7569
		public static extern bool logWhenShaderIsCompiled
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001D92 RID: 7570
		// (set) Token: 0x06001D93 RID: 7571
		public static extern bool disableBuiltinCustomRenderTextureUpdate
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001D94 RID: 7572
		public static extern VideoShadersIncludeMode videoShadersIncludeMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x06001D95 RID: 7573
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool HasShaderDefine(GraphicsTier tier, BuiltinShaderDefine defineHash);

		// Token: 0x06001D96 RID: 7574 RVA: 0x00030308 File Offset: 0x0002E508
		public static bool HasShaderDefine(BuiltinShaderDefine defineHash)
		{
			return GraphicsSettings.HasShaderDefine(Graphics.activeTier, defineHash);
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001D97 RID: 7575
		[NativeName("CurrentRenderPipeline")]
		private static extern ScriptableObject INTERNAL_currentRenderPipeline
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00030328 File Offset: 0x0002E528
		public static RenderPipelineAsset currentRenderPipeline
		{
			get
			{
				return GraphicsSettings.INTERNAL_currentRenderPipeline as RenderPipelineAsset;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x00030344 File Offset: 0x0002E544
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x0003035B File Offset: 0x0002E55B
		public static RenderPipelineAsset renderPipelineAsset
		{
			get
			{
				return GraphicsSettings.defaultRenderPipeline;
			}
			set
			{
				GraphicsSettings.defaultRenderPipeline = value;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001D9B RID: 7579
		// (set) Token: 0x06001D9C RID: 7580
		[NativeName("DefaultRenderPipeline")]
		private static extern ScriptableObject INTERNAL_defaultRenderPipeline
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x00030368 File Offset: 0x0002E568
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x00030384 File Offset: 0x0002E584
		public static RenderPipelineAsset defaultRenderPipeline
		{
			get
			{
				return GraphicsSettings.INTERNAL_defaultRenderPipeline as RenderPipelineAsset;
			}
			set
			{
				GraphicsSettings.INTERNAL_defaultRenderPipeline = value;
			}
		}

		// Token: 0x06001D9F RID: 7583
		[NativeName("GetAllConfiguredRenderPipelinesForScript")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ScriptableObject[] GetAllConfiguredRenderPipelines();

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x00030390 File Offset: 0x0002E590
		public static RenderPipelineAsset[] allConfiguredRenderPipelines
		{
			get
			{
				return GraphicsSettings.GetAllConfiguredRenderPipelines().Cast<RenderPipelineAsset>().ToArray<RenderPipelineAsset>();
			}
		}

		// Token: 0x06001DA1 RID: 7585
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern Object GetGraphicsSettings();

		// Token: 0x06001DA2 RID: 7586
		[NativeName("SetShaderModeScript")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetShaderMode(BuiltinShaderType type, BuiltinShaderMode mode);

		// Token: 0x06001DA3 RID: 7587
		[NativeName("GetShaderModeScript")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern BuiltinShaderMode GetShaderMode(BuiltinShaderType type);

		// Token: 0x06001DA4 RID: 7588
		[NativeName("SetCustomShaderScript")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetCustomShader(BuiltinShaderType type, Shader shader);

		// Token: 0x06001DA5 RID: 7589
		[NativeName("GetCustomShaderScript")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern Shader GetCustomShader(BuiltinShaderType type);

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001DA6 RID: 7590
		// (set) Token: 0x06001DA7 RID: 7591
		public static extern bool cameraRelativeLightCulling
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001DA8 RID: 7592
		// (set) Token: 0x06001DA9 RID: 7593
		public static extern bool cameraRelativeShadowCulling
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06001DAA RID: 7594
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_transparencySortAxis_Injected(out Vector3 ret);

		// Token: 0x06001DAB RID: 7595
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void set_transparencySortAxis_Injected(ref Vector3 value);
	}
}
