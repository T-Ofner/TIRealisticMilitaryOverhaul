using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	// Token: 0x020003C0 RID: 960
	public struct DrawingSettings : IEquatable<DrawingSettings>
	{
		// Token: 0x06002048 RID: 8264 RVA: 0x000362B8 File Offset: 0x000344B8
		public unsafe DrawingSettings(ShaderTagId shaderPassName, SortingSettings sortingSettings)
		{
			this.m_SortingSettings = sortingSettings;
			this.m_PerObjectData = PerObjectData.None;
			this.m_Flags = DrawRendererFlags.EnableInstancing;
			this.m_OverrideMaterialInstanceId = 0;
			this.m_OverrideMaterialPassIndex = 0;
			this.m_MainLightIndex = -1;
			fixed (int* ptr = &this.shaderPassNames.FixedElementField)
			{
				int* ptr2 = ptr;
				*ptr2 = shaderPassName.id;
				for (int i = 1; i < DrawingSettings.maxShaderPasses; i++)
				{
					ptr2[i] = -1;
				}
			}
			this.m_PerObjectData = PerObjectData.None;
			this.m_Flags = DrawRendererFlags.EnableInstancing;
			this.m_UseSrpBatcher = 0;
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x00036340 File Offset: 0x00034540
		// (set) Token: 0x0600204A RID: 8266 RVA: 0x00036358 File Offset: 0x00034558
		public SortingSettings sortingSettings
		{
			get
			{
				return this.m_SortingSettings;
			}
			set
			{
				this.m_SortingSettings = value;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x00036364 File Offset: 0x00034564
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x0003637C File Offset: 0x0003457C
		public PerObjectData perObjectData
		{
			get
			{
				return this.m_PerObjectData;
			}
			set
			{
				this.m_PerObjectData = value;
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x0600204D RID: 8269 RVA: 0x00036388 File Offset: 0x00034588
		// (set) Token: 0x0600204E RID: 8270 RVA: 0x000363A8 File Offset: 0x000345A8
		public bool enableDynamicBatching
		{
			get
			{
				return (this.m_Flags & DrawRendererFlags.EnableDynamicBatching) > DrawRendererFlags.None;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= DrawRendererFlags.EnableDynamicBatching;
				}
				else
				{
					this.m_Flags &= ~DrawRendererFlags.EnableDynamicBatching;
				}
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x000363DC File Offset: 0x000345DC
		// (set) Token: 0x06002050 RID: 8272 RVA: 0x000363FC File Offset: 0x000345FC
		public bool enableInstancing
		{
			get
			{
				return (this.m_Flags & DrawRendererFlags.EnableInstancing) > DrawRendererFlags.None;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= DrawRendererFlags.EnableInstancing;
				}
				else
				{
					this.m_Flags &= ~DrawRendererFlags.EnableInstancing;
				}
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x00036430 File Offset: 0x00034630
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x0003645D File Offset: 0x0003465D
		public Material overrideMaterial
		{
			get
			{
				return (this.m_OverrideMaterialInstanceId != 0) ? (Object.FindObjectFromInstanceID(this.m_OverrideMaterialInstanceId) as Material) : null;
			}
			set
			{
				this.m_OverrideMaterialInstanceId = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x00036474 File Offset: 0x00034674
		// (set) Token: 0x06002054 RID: 8276 RVA: 0x0003648C File Offset: 0x0003468C
		public int overrideMaterialPassIndex
		{
			get
			{
				return this.m_OverrideMaterialPassIndex;
			}
			set
			{
				this.m_OverrideMaterialPassIndex = value;
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06002055 RID: 8277 RVA: 0x00036498 File Offset: 0x00034698
		// (set) Token: 0x06002056 RID: 8278 RVA: 0x000364B0 File Offset: 0x000346B0
		public int mainLightIndex
		{
			get
			{
				return this.m_MainLightIndex;
			}
			set
			{
				this.m_MainLightIndex = value;
			}
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000364BC File Offset: 0x000346BC
		public unsafe ShaderTagId GetShaderPassName(int index)
		{
			bool flag = index >= DrawingSettings.maxShaderPasses || index < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Index should range from 0 to DrawSettings.maxShaderPasses ({0}), was {1}", DrawingSettings.maxShaderPasses, index));
			}
			fixed (int* ptr = &this.shaderPassNames.FixedElementField)
			{
				int* ptr2 = ptr;
				return new ShaderTagId
				{
					id = ptr2[index]
				};
			}
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x00036530 File Offset: 0x00034730
		public unsafe void SetShaderPassName(int index, ShaderTagId shaderPassName)
		{
			bool flag = index >= DrawingSettings.maxShaderPasses || index < 0;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("Index should range from 0 to DrawSettings.maxShaderPasses ({0}), was {1}", DrawingSettings.maxShaderPasses, index));
			}
			fixed (int* ptr = &this.shaderPassNames.FixedElementField)
			{
				int* ptr2 = ptr;
				ptr2[index] = shaderPassName.id;
			}
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x00036598 File Offset: 0x00034798
		public bool Equals(DrawingSettings other)
		{
			for (int i = 0; i < DrawingSettings.maxShaderPasses; i++)
			{
				bool flag = !this.GetShaderPassName(i).Equals(other.GetShaderPassName(i));
				if (flag)
				{
					return false;
				}
			}
			return this.m_SortingSettings.Equals(other.m_SortingSettings) && this.m_PerObjectData == other.m_PerObjectData && this.m_Flags == other.m_Flags && this.m_OverrideMaterialInstanceId == other.m_OverrideMaterialInstanceId && this.m_OverrideMaterialPassIndex == other.m_OverrideMaterialPassIndex && this.m_UseSrpBatcher == other.m_UseSrpBatcher;
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x00036640 File Offset: 0x00034840
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is DrawingSettings && this.Equals((DrawingSettings)obj);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x00036678 File Offset: 0x00034878
		public override int GetHashCode()
		{
			int num = this.m_SortingSettings.GetHashCode();
			num = (num * 397) ^ (int)this.m_PerObjectData;
			num = (num * 397) ^ (int)this.m_Flags;
			num = (num * 397) ^ this.m_OverrideMaterialInstanceId;
			num = (num * 397) ^ this.m_OverrideMaterialPassIndex;
			return (num * 397) ^ this.m_UseSrpBatcher;
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000366EC File Offset: 0x000348EC
		public static bool operator ==(DrawingSettings left, DrawingSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x00036708 File Offset: 0x00034908
		public static bool operator !=(DrawingSettings left, DrawingSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000BE7 RID: 3047
		private const int kMaxShaderPasses = 16;

		// Token: 0x04000BE8 RID: 3048
		public static readonly int maxShaderPasses = 16;

		// Token: 0x04000BE9 RID: 3049
		private SortingSettings m_SortingSettings;

		// Token: 0x04000BEA RID: 3050
		[FixedBuffer(typeof(int), 16)]
		internal DrawingSettings.<shaderPassNames>e__FixedBuffer shaderPassNames;

		// Token: 0x04000BEB RID: 3051
		private PerObjectData m_PerObjectData;

		// Token: 0x04000BEC RID: 3052
		private DrawRendererFlags m_Flags;

		// Token: 0x04000BED RID: 3053
		private int m_OverrideMaterialInstanceId;

		// Token: 0x04000BEE RID: 3054
		private int m_OverrideMaterialPassIndex;

		// Token: 0x04000BEF RID: 3055
		private int m_MainLightIndex;

		// Token: 0x04000BF0 RID: 3056
		private int m_UseSrpBatcher;

		// Token: 0x020003C1 RID: 961
		[UnsafeValueType]
		[CompilerGenerated]
		[StructLayout(LayoutKind.Sequential, Size = 64)]
		public struct <shaderPassNames>e__FixedBuffer
		{
			// Token: 0x04000BF1 RID: 3057
			public int FixedElementField;
		}
	}
}
