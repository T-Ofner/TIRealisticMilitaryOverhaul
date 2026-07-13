using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200018F RID: 399
	[NativeHeader("Runtime/Graphics/CustomRenderTexture.h")]
	[UsedByNativeCode]
	public sealed class CustomRenderTexture : RenderTexture
	{
		// Token: 0x06001102 RID: 4354
		[FreeFunction(Name = "CustomRenderTextureScripting::Create")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Internal_CreateCustomRenderTexture([Writable] CustomRenderTexture rt);

		// Token: 0x06001103 RID: 4355
		[NativeName("TriggerUpdate")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void TriggerUpdate(int count);

		// Token: 0x06001104 RID: 4356 RVA: 0x00016F7B File Offset: 0x0001517B
		public void Update(int count)
		{
			CustomRenderTextureManager.InvokeTriggerUpdate(this, count);
			this.TriggerUpdate(count);
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x00016F8E File Offset: 0x0001518E
		public void Update()
		{
			this.Update(1);
		}

		// Token: 0x06001106 RID: 4358
		[NativeName("TriggerInitialization")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void TriggerInitialization();

		// Token: 0x06001107 RID: 4359 RVA: 0x00016F99 File Offset: 0x00015199
		public void Initialize()
		{
			this.TriggerInitialization();
			CustomRenderTextureManager.InvokeTriggerInitialize(this);
		}

		// Token: 0x06001108 RID: 4360
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void ClearUpdateZones();

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001109 RID: 4361
		// (set) Token: 0x0600110A RID: 4362
		public extern Material material
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600110B RID: 4363
		// (set) Token: 0x0600110C RID: 4364
		public extern Material initializationMaterial
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x0600110D RID: 4365
		// (set) Token: 0x0600110E RID: 4366
		public extern Texture initializationTexture
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x0600110F RID: 4367
		[FreeFunction(Name = "CustomRenderTextureScripting::GetUpdateZonesInternal", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern void GetUpdateZonesInternal([NotNull("ArgumentNullException")] object updateZones);

		// Token: 0x06001110 RID: 4368 RVA: 0x00016FAA File Offset: 0x000151AA
		public void GetUpdateZones(List<CustomRenderTextureUpdateZone> updateZones)
		{
			this.GetUpdateZonesInternal(updateZones);
		}

		// Token: 0x06001111 RID: 4369
		[FreeFunction(Name = "CustomRenderTextureScripting::SetUpdateZonesInternal", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void SetUpdateZonesInternal(CustomRenderTextureUpdateZone[] updateZones);

		// Token: 0x06001112 RID: 4370
		[FreeFunction(Name = "CustomRenderTextureScripting::GetDoubleBufferRenderTexture", HasExplicitThis = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern RenderTexture GetDoubleBufferRenderTexture();

		// Token: 0x06001113 RID: 4371
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern void EnsureDoubleBufferConsistency();

		// Token: 0x06001114 RID: 4372 RVA: 0x00016FB8 File Offset: 0x000151B8
		public void SetUpdateZones(CustomRenderTextureUpdateZone[] updateZones)
		{
			bool flag = updateZones == null;
			if (flag)
			{
				throw new ArgumentNullException("updateZones");
			}
			this.SetUpdateZonesInternal(updateZones);
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001115 RID: 4373
		// (set) Token: 0x06001116 RID: 4374
		public extern CustomRenderTextureInitializationSource initializationSource
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x00016FE4 File Offset: 0x000151E4
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x00016FFA File Offset: 0x000151FA
		public Color initializationColor
		{
			get
			{
				Color color;
				this.get_initializationColor_Injected(out color);
				return color;
			}
			set
			{
				this.set_initializationColor_Injected(ref value);
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001119 RID: 4377
		// (set) Token: 0x0600111A RID: 4378
		public extern CustomRenderTextureUpdateMode updateMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x0600111B RID: 4379
		// (set) Token: 0x0600111C RID: 4380
		public extern CustomRenderTextureUpdateMode initializationMode
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600111D RID: 4381
		// (set) Token: 0x0600111E RID: 4382
		public extern CustomRenderTextureUpdateZoneSpace updateZoneSpace
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600111F RID: 4383
		// (set) Token: 0x06001120 RID: 4384
		public extern int shaderPass
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06001121 RID: 4385
		// (set) Token: 0x06001122 RID: 4386
		public extern uint cubemapFaceMask
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001123 RID: 4387
		// (set) Token: 0x06001124 RID: 4388
		public extern bool doubleBuffered
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001125 RID: 4389
		// (set) Token: 0x06001126 RID: 4390
		public extern bool wrapUpdateZones
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001127 RID: 4391
		// (set) Token: 0x06001128 RID: 4392
		public extern float updatePeriod
		{
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
			[MethodImpl(MethodImplOptions.InternalCall)]
			set;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00017004 File Offset: 0x00015204
		public CustomRenderTexture(int width, int height, RenderTextureFormat format, [DefaultValue("RenderTextureReadWrite.Default")] RenderTextureReadWrite readWrite)
			: this(width, height, RenderTexture.GetCompatibleFormat(format, readWrite))
		{
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00017018 File Offset: 0x00015218
		[ExcludeFromDocs]
		public CustomRenderTexture(int width, int height, RenderTextureFormat format)
			: this(width, height, RenderTexture.GetCompatibleFormat(format, RenderTextureReadWrite.Default))
		{
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x0001702B File Offset: 0x0001522B
		[ExcludeFromDocs]
		public CustomRenderTexture(int width, int height)
			: this(width, height, SystemInfo.GetGraphicsFormat(DefaultFormat.LDR))
		{
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0001703D File Offset: 0x0001523D
		[ExcludeFromDocs]
		public CustomRenderTexture(int width, int height, [DefaultValue("DefaultFormat.LDR")] DefaultFormat defaultFormat)
			: this(width, height, SystemInfo.GetGraphicsFormat(defaultFormat))
		{
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x00017050 File Offset: 0x00015250
		[ExcludeFromDocs]
		public CustomRenderTexture(int width, int height, GraphicsFormat format)
		{
			bool flag = !base.ValidateFormat(format, FormatUsage.Render);
			if (!flag)
			{
				CustomRenderTexture.Internal_CreateCustomRenderTexture(this);
				this.width = width;
				this.height = height;
				base.graphicsFormat = format;
				base.SetSRGBReadWrite(GraphicsFormatUtility.IsSRGBFormat(format));
			}
		}

		// Token: 0x0600112E RID: 4398
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void get_initializationColor_Injected(out Color ret);

		// Token: 0x0600112F RID: 4399
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void set_initializationColor_Injected(ref Color value);
	}
}
