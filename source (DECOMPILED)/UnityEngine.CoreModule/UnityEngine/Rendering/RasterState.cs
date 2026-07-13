using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003C7 RID: 967
	public struct RasterState : IEquatable<RasterState>
	{
		// Token: 0x0600207F RID: 8319 RVA: 0x00036B79 File Offset: 0x00034D79
		public RasterState(CullMode cullingMode = CullMode.Back, int offsetUnits = 0, float offsetFactor = 0f, bool depthClip = true)
		{
			this.m_CullingMode = cullingMode;
			this.m_OffsetUnits = offsetUnits;
			this.m_OffsetFactor = offsetFactor;
			this.m_DepthClip = Convert.ToByte(depthClip);
			this.m_Conservative = Convert.ToByte(false);
			this.m_Padding1 = 0;
			this.m_Padding2 = 0;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002080 RID: 8320 RVA: 0x00036BB8 File Offset: 0x00034DB8
		// (set) Token: 0x06002081 RID: 8321 RVA: 0x00036BD0 File Offset: 0x00034DD0
		public CullMode cullingMode
		{
			get
			{
				return this.m_CullingMode;
			}
			set
			{
				this.m_CullingMode = value;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06002082 RID: 8322 RVA: 0x00036BDC File Offset: 0x00034DDC
		// (set) Token: 0x06002083 RID: 8323 RVA: 0x00036BF9 File Offset: 0x00034DF9
		public bool depthClip
		{
			get
			{
				return Convert.ToBoolean(this.m_DepthClip);
			}
			set
			{
				this.m_DepthClip = Convert.ToByte(value);
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x00036C08 File Offset: 0x00034E08
		// (set) Token: 0x06002085 RID: 8325 RVA: 0x00036C25 File Offset: 0x00034E25
		public bool conservative
		{
			get
			{
				return Convert.ToBoolean(this.m_Conservative);
			}
			set
			{
				this.m_Conservative = Convert.ToByte(value);
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06002086 RID: 8326 RVA: 0x00036C34 File Offset: 0x00034E34
		// (set) Token: 0x06002087 RID: 8327 RVA: 0x00036C4C File Offset: 0x00034E4C
		public int offsetUnits
		{
			get
			{
				return this.m_OffsetUnits;
			}
			set
			{
				this.m_OffsetUnits = value;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06002088 RID: 8328 RVA: 0x00036C58 File Offset: 0x00034E58
		// (set) Token: 0x06002089 RID: 8329 RVA: 0x00036C70 File Offset: 0x00034E70
		public float offsetFactor
		{
			get
			{
				return this.m_OffsetFactor;
			}
			set
			{
				this.m_OffsetFactor = value;
			}
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x00036C7C File Offset: 0x00034E7C
		public bool Equals(RasterState other)
		{
			return this.m_CullingMode == other.m_CullingMode && this.m_OffsetUnits == other.m_OffsetUnits && this.m_OffsetFactor.Equals(other.m_OffsetFactor) && this.m_DepthClip == other.m_DepthClip && this.m_Conservative == other.m_Conservative;
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x00036CDC File Offset: 0x00034EDC
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is RasterState && this.Equals((RasterState)obj);
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x00036D14 File Offset: 0x00034F14
		public override int GetHashCode()
		{
			int num = (int)this.m_CullingMode;
			num = (num * 397) ^ this.m_OffsetUnits;
			num = (num * 397) ^ this.m_OffsetFactor.GetHashCode();
			num = (num * 397) ^ this.m_DepthClip.GetHashCode();
			return (num * 397) ^ this.m_Conservative.GetHashCode();
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x00036D7C File Offset: 0x00034F7C
		public static bool operator ==(RasterState left, RasterState right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x00036D98 File Offset: 0x00034F98
		public static bool operator !=(RasterState left, RasterState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C10 RID: 3088
		public static readonly RasterState defaultValue = new RasterState(CullMode.Back, 0, 0f, true);

		// Token: 0x04000C11 RID: 3089
		private CullMode m_CullingMode;

		// Token: 0x04000C12 RID: 3090
		private int m_OffsetUnits;

		// Token: 0x04000C13 RID: 3091
		private float m_OffsetFactor;

		// Token: 0x04000C14 RID: 3092
		private byte m_DepthClip;

		// Token: 0x04000C15 RID: 3093
		private byte m_Conservative;

		// Token: 0x04000C16 RID: 3094
		private byte m_Padding1;

		// Token: 0x04000C17 RID: 3095
		private byte m_Padding2;
	}
}
