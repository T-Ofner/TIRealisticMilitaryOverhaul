using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003D5 RID: 981
	[UsedByNativeCode]
	public struct ShadowSplitData : IEquatable<ShadowSplitData>
	{
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x0003860C File Offset: 0x0003680C
		// (set) Token: 0x06002170 RID: 8560 RVA: 0x00038624 File Offset: 0x00036824
		public int cullingPlaneCount
		{
			get
			{
				return this.m_CullingPlaneCount;
			}
			set
			{
				bool flag = value < 0 || value > 10;
				if (flag)
				{
					throw new ArgumentException(string.Format("Value should range from {0} to ShadowSplitData.maximumCullingPlaneCount ({1}), but was {2}.", 0, 10, value));
				}
				this.m_CullingPlaneCount = value;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x0003866C File Offset: 0x0003686C
		// (set) Token: 0x06002172 RID: 8562 RVA: 0x00038684 File Offset: 0x00036884
		public Vector4 cullingSphere
		{
			get
			{
				return this.m_CullingSphere;
			}
			set
			{
				this.m_CullingSphere = value;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x00038690 File Offset: 0x00036890
		// (set) Token: 0x06002174 RID: 8564 RVA: 0x000386A8 File Offset: 0x000368A8
		public float shadowCascadeBlendCullingFactor
		{
			get
			{
				return this.m_ShadowCascadeBlendCullingFactor;
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentException(string.Format("Value should range from {0} to {1}, but was {2}.", 0, 1, value));
				}
				this.m_ShadowCascadeBlendCullingFactor = value;
			}
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x000386F8 File Offset: 0x000368F8
		public unsafe Plane GetCullingPlane(int index)
		{
			bool flag = index < 0 || index >= this.cullingPlaneCount;
			if (flag)
			{
				throw new ArgumentException("index", string.Format("Index should be at least {0} and less than cullingPlaneCount ({1}), but was {2}.", 0, this.cullingPlaneCount, index));
			}
			fixed (byte* ptr = &this.m_CullingPlanes.FixedElementField)
			{
				byte* ptr2 = ptr;
				Plane* ptr3 = (Plane*)ptr2;
				return ptr3[index];
			}
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x00038774 File Offset: 0x00036974
		public unsafe void SetCullingPlane(int index, Plane plane)
		{
			bool flag = index < 0 || index >= this.cullingPlaneCount;
			if (flag)
			{
				throw new ArgumentException("index", string.Format("Index should be at least {0} and less than cullingPlaneCount ({1}), but was {2}.", 0, this.cullingPlaneCount, index));
			}
			fixed (byte* ptr = &this.m_CullingPlanes.FixedElementField)
			{
				byte* ptr2 = ptr;
				Plane* ptr3 = (Plane*)ptr2;
				ptr3[index] = plane;
			}
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000387EC File Offset: 0x000369EC
		public bool Equals(ShadowSplitData other)
		{
			bool flag = this.m_CullingPlaneCount != other.m_CullingPlaneCount;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				for (int i = 0; i < this.cullingPlaneCount; i++)
				{
					bool flag3 = !this.GetCullingPlane(i).Equals(other.GetCullingPlane(i));
					if (flag3)
					{
						return false;
					}
				}
				flag2 = this.m_CullingSphere.Equals(other.m_CullingSphere);
			}
			return flag2;
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x00038874 File Offset: 0x00036A74
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is ShadowSplitData && this.Equals((ShadowSplitData)obj);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x000388AC File Offset: 0x00036AAC
		public override int GetHashCode()
		{
			return (this.m_CullingPlaneCount * 397) ^ this.m_CullingSphere.GetHashCode();
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x000388E0 File Offset: 0x00036AE0
		public static bool operator ==(ShadowSplitData left, ShadowSplitData right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x000388FC File Offset: 0x00036AFC
		public static bool operator !=(ShadowSplitData left, ShadowSplitData right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C4B RID: 3147
		private const int k_MaximumCullingPlaneCount = 10;

		// Token: 0x04000C4C RID: 3148
		public static readonly int maximumCullingPlaneCount = 10;

		// Token: 0x04000C4D RID: 3149
		private int m_CullingPlaneCount;

		// Token: 0x04000C4E RID: 3150
		[FixedBuffer(typeof(byte), 160)]
		internal ShadowSplitData.<m_CullingPlanes>e__FixedBuffer m_CullingPlanes;

		// Token: 0x04000C4F RID: 3151
		private Vector4 m_CullingSphere;

		// Token: 0x04000C50 RID: 3152
		private float m_ShadowCascadeBlendCullingFactor;

		// Token: 0x04000C51 RID: 3153
		private float m_CullingNearPlane;

		// Token: 0x020003D6 RID: 982
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 160)]
		public struct <m_CullingPlanes>e__FixedBuffer
		{
			// Token: 0x04000C52 RID: 3154
			public byte FixedElementField;
		}
	}
}
