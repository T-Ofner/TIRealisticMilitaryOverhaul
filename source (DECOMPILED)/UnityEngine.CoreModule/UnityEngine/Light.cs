using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x0200013B RID: 315
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Runtime/Camera/Light.h")]
	[RequireComponent(typeof(Transform))]
	[NativeHeader("Runtime/Export/Graphics/Light.bindings.h")]
	public sealed class Light : Behaviour
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000CD2 RID: 3282
		// (set) Token: 0x06000CD3 RID: 3283
		[NativeProperty("LightType")]
		public extern LightType type
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000CD4 RID: 3284
		// (set) Token: 0x06000CD5 RID: 3285
		[NativeProperty("LightShape")]
		public extern LightShape shape
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000CD6 RID: 3286
		// (set) Token: 0x06000CD7 RID: 3287
		public extern float spotAngle
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000CD8 RID: 3288
		// (set) Token: 0x06000CD9 RID: 3289
		public extern float innerSpotAngle
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0001110C File Offset: 0x0000F30C
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x00011122 File Offset: 0x0000F322
		public Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
			set
			{
				this.set_color_Injected(ref value);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000CDC RID: 3292
		// (set) Token: 0x06000CDD RID: 3293
		public extern float colorTemperature
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000CDE RID: 3294
		// (set) Token: 0x06000CDF RID: 3295
		public extern bool useColorTemperature
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000CE0 RID: 3296
		// (set) Token: 0x06000CE1 RID: 3297
		public extern float intensity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000CE2 RID: 3298
		// (set) Token: 0x06000CE3 RID: 3299
		public extern float bounceIntensity
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000CE4 RID: 3300
		// (set) Token: 0x06000CE5 RID: 3301
		public extern bool useBoundingSphereOverride
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0001112C File Offset: 0x0000F32C
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x00011142 File Offset: 0x0000F342
		public Vector4 boundingSphereOverride
		{
			get
			{
				Vector4 vector;
				this.get_boundingSphereOverride_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_boundingSphereOverride_Injected(ref value);
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000CE8 RID: 3304
		// (set) Token: 0x06000CE9 RID: 3305
		public extern bool useViewFrustumForShadowCasterCull
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000CEA RID: 3306
		// (set) Token: 0x06000CEB RID: 3307
		public extern int shadowCustomResolution
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000CEC RID: 3308
		// (set) Token: 0x06000CED RID: 3309
		public extern float shadowBias
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000CEE RID: 3310
		// (set) Token: 0x06000CEF RID: 3311
		public extern float shadowNormalBias
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000CF0 RID: 3312
		// (set) Token: 0x06000CF1 RID: 3313
		public extern float shadowNearPlane
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000CF2 RID: 3314
		// (set) Token: 0x06000CF3 RID: 3315
		public extern bool useShadowMatrixOverride
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0001114C File Offset: 0x0000F34C
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x00011162 File Offset: 0x0000F362
		public Matrix4x4 shadowMatrixOverride
		{
			get
			{
				Matrix4x4 matrix4x;
				this.get_shadowMatrixOverride_Injected(out matrix4x);
				return matrix4x;
			}
			set
			{
				this.set_shadowMatrixOverride_Injected(ref value);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000CF6 RID: 3318
		// (set) Token: 0x06000CF7 RID: 3319
		public extern float range
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000CF8 RID: 3320
		// (set) Token: 0x06000CF9 RID: 3321
		public extern Flare flare
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0001116C File Offset: 0x0000F36C
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x00011182 File Offset: 0x0000F382
		public LightBakingOutput bakingOutput
		{
			get
			{
				LightBakingOutput lightBakingOutput;
				this.get_bakingOutput_Injected(out lightBakingOutput);
				return lightBakingOutput;
			}
			set
			{
				this.set_bakingOutput_Injected(ref value);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000CFC RID: 3324
		// (set) Token: 0x06000CFD RID: 3325
		public extern int cullingMask
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000CFE RID: 3326
		// (set) Token: 0x06000CFF RID: 3327
		public extern int renderingLayerMask
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000D00 RID: 3328
		// (set) Token: 0x06000D01 RID: 3329
		public extern LightShadowCasterMode lightShadowCasterMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06000D02 RID: 3330
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void Reset();

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000D03 RID: 3331
		// (set) Token: 0x06000D04 RID: 3332
		public extern LightShadows shadows
		{
			[NativeMethod("GetShadowType")]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("Light_Bindings::SetShadowType", HasExplicitThis = true, ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000D05 RID: 3333
		// (set) Token: 0x06000D06 RID: 3334
		public extern float shadowStrength
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("Light_Bindings::SetShadowStrength", HasExplicitThis = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000D07 RID: 3335
		// (set) Token: 0x06000D08 RID: 3336
		public extern LightShadowResolution shadowResolution
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("Light_Bindings::SetShadowResolution", HasExplicitThis = true, ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0001118C File Offset: 0x0000F38C
		// (set) Token: 0x06000D0A RID: 3338 RVA: 0x00004097 File Offset: 0x00002297
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Shadow softness is removed in Unity 5.0+", true)]
		public float shadowSoftness
		{
			get
			{
				return 4f;
			}
			set
			{
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x000111A4 File Offset: 0x0000F3A4
		// (set) Token: 0x06000D0C RID: 3340 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("Shadow softness is removed in Unity 5.0+", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float shadowSoftnessFade
		{
			get
			{
				return 1f;
			}
			set
			{
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000D0D RID: 3341
		// (set) Token: 0x06000D0E RID: 3342
		public extern float[] layerShadowCullDistances
		{
			[FreeFunction("Light_Bindings::GetLayerShadowCullDistances", HasExplicitThis = true, ThrowsException = false)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("Light_Bindings::SetLayerShadowCullDistances", HasExplicitThis = true, ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000D0F RID: 3343
		// (set) Token: 0x06000D10 RID: 3344
		public extern float cookieSize
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000D11 RID: 3345
		// (set) Token: 0x06000D12 RID: 3346
		public extern Texture cookie
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000D13 RID: 3347
		// (set) Token: 0x06000D14 RID: 3348
		public extern LightRenderMode renderMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[FreeFunction("Light_Bindings::SetRenderMode", HasExplicitThis = true, ThrowsException = true)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x000111BC File Offset: 0x0000F3BC
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x000111D4 File Offset: 0x0000F3D4
		[Obsolete("warning bakedIndex has been removed please use bakingOutput.isBaked instead.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int bakedIndex
		{
			get
			{
				return this.m_BakedIndex;
			}
			set
			{
				this.m_BakedIndex = value;
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x000111DE File Offset: 0x0000F3DE
		public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer)
		{
			this.AddCommandBuffer(evt, buffer, ShadowMapPass.All);
		}

		// Token: 0x06000D18 RID: 3352
		[FreeFunction("Light_Bindings::AddCommandBuffer", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void AddCommandBuffer(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask);

		// Token: 0x06000D19 RID: 3353 RVA: 0x000111EF File Offset: 0x0000F3EF
		public void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ComputeQueueType queueType)
		{
			this.AddCommandBufferAsync(evt, buffer, ShadowMapPass.All, queueType);
		}

		// Token: 0x06000D1A RID: 3354
		[FreeFunction("Light_Bindings::AddCommandBufferAsync", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void AddCommandBufferAsync(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask, ComputeQueueType queueType);

		// Token: 0x06000D1B RID: 3355
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void RemoveCommandBuffer(LightEvent evt, CommandBuffer buffer);

		// Token: 0x06000D1C RID: 3356
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void RemoveCommandBuffers(LightEvent evt);

		// Token: 0x06000D1D RID: 3357
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void RemoveAllCommandBuffers();

		// Token: 0x06000D1E RID: 3358
		[FreeFunction("Light_Bindings::GetCommandBuffers", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CommandBuffer[] GetCommandBuffers(LightEvent evt);

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000D1F RID: 3359
		public extern int commandBufferCount
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00011204 File Offset: 0x0000F404
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x0001121B File Offset: 0x0000F41B
		[Obsolete("Use QualitySettings.pixelLightCount instead.")]
		public static int pixelLightCount
		{
			get
			{
				return QualitySettings.pixelLightCount;
			}
			set
			{
				QualitySettings.pixelLightCount = value;
			}
		}

		// Token: 0x06000D22 RID: 3362
		[FreeFunction("Light_Bindings::GetLights")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern Light[] GetLights(LightType type, int layer);

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x00011228 File Offset: 0x0000F428
		// (set) Token: 0x06000D24 RID: 3364 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("light.shadowConstantBias was removed, use light.shadowBias", true)]
		public float shadowConstantBias
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00011240 File Offset: 0x0000F440
		// (set) Token: 0x06000D26 RID: 3366 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("light.shadowObjectSizeBias was removed, use light.shadowBias", true)]
		public float shadowObjectSizeBias
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00011258 File Offset: 0x0000F458
		// (set) Token: 0x06000D28 RID: 3368 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("light.attenuate was removed; all lights always attenuate now", true)]
		public bool attenuate
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x06000D2A RID: 3370
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_color_Injected(out Color ret);

		// Token: 0x06000D2B RID: 3371
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_color_Injected(ref Color value);

		// Token: 0x06000D2C RID: 3372
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_boundingSphereOverride_Injected(out Vector4 ret);

		// Token: 0x06000D2D RID: 3373
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_boundingSphereOverride_Injected(ref Vector4 value);

		// Token: 0x06000D2E RID: 3374
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_shadowMatrixOverride_Injected(out Matrix4x4 ret);

		// Token: 0x06000D2F RID: 3375
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_shadowMatrixOverride_Injected(ref Matrix4x4 value);

		// Token: 0x06000D30 RID: 3376
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_bakingOutput_Injected(out LightBakingOutput ret);

		// Token: 0x06000D31 RID: 3377
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_bakingOutput_Injected(ref LightBakingOutput value);

		// Token: 0x040003B7 RID: 951
		private int m_BakedIndex;
	}
}
