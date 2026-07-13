using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003CD RID: 973
	public struct RenderStateBlock : IEquatable<RenderStateBlock>
	{
		// Token: 0x060020D5 RID: 8405 RVA: 0x000375D3 File Offset: 0x000357D3
		public RenderStateBlock(RenderStateMask mask)
		{
			this.m_BlendState = BlendState.defaultValue;
			this.m_RasterState = RasterState.defaultValue;
			this.m_DepthState = DepthState.defaultValue;
			this.m_StencilState = StencilState.defaultValue;
			this.m_StencilReference = 0;
			this.m_Mask = mask;
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060020D6 RID: 8406 RVA: 0x00037610 File Offset: 0x00035810
		// (set) Token: 0x060020D7 RID: 8407 RVA: 0x00037628 File Offset: 0x00035828
		public BlendState blendState
		{
			get
			{
				return this.m_BlendState;
			}
			set
			{
				this.m_BlendState = value;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x00037634 File Offset: 0x00035834
		// (set) Token: 0x060020D9 RID: 8409 RVA: 0x0003764C File Offset: 0x0003584C
		public RasterState rasterState
		{
			get
			{
				return this.m_RasterState;
			}
			set
			{
				this.m_RasterState = value;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x00037658 File Offset: 0x00035858
		// (set) Token: 0x060020DB RID: 8411 RVA: 0x00037670 File Offset: 0x00035870
		public DepthState depthState
		{
			get
			{
				return this.m_DepthState;
			}
			set
			{
				this.m_DepthState = value;
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x0003767C File Offset: 0x0003587C
		// (set) Token: 0x060020DD RID: 8413 RVA: 0x00037694 File Offset: 0x00035894
		public StencilState stencilState
		{
			get
			{
				return this.m_StencilState;
			}
			set
			{
				this.m_StencilState = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x000376A0 File Offset: 0x000358A0
		// (set) Token: 0x060020DF RID: 8415 RVA: 0x000376B8 File Offset: 0x000358B8
		public int stencilReference
		{
			get
			{
				return this.m_StencilReference;
			}
			set
			{
				this.m_StencilReference = value;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000376C4 File Offset: 0x000358C4
		// (set) Token: 0x060020E1 RID: 8417 RVA: 0x000376DC File Offset: 0x000358DC
		public RenderStateMask mask
		{
			get
			{
				return this.m_Mask;
			}
			set
			{
				this.m_Mask = value;
			}
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000376E8 File Offset: 0x000358E8
		public bool Equals(RenderStateBlock other)
		{
			return this.m_BlendState.Equals(other.m_BlendState) && this.m_RasterState.Equals(other.m_RasterState) && this.m_DepthState.Equals(other.m_DepthState) && this.m_StencilState.Equals(other.m_StencilState) && this.m_StencilReference == other.m_StencilReference && this.m_Mask == other.m_Mask;
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x00037768 File Offset: 0x00035968
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is RenderStateBlock && this.Equals((RenderStateBlock)obj);
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x000377A0 File Offset: 0x000359A0
		public override int GetHashCode()
		{
			int num = this.m_BlendState.GetHashCode();
			num = (num * 397) ^ this.m_RasterState.GetHashCode();
			num = (num * 397) ^ this.m_DepthState.GetHashCode();
			num = (num * 397) ^ this.m_StencilState.GetHashCode();
			num = (num * 397) ^ this.m_StencilReference;
			return (num * 397) ^ (int)this.m_Mask;
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x00037834 File Offset: 0x00035A34
		public static bool operator ==(RenderStateBlock left, RenderStateBlock right)
		{
			return left.Equals(right);
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x00037850 File Offset: 0x00035A50
		public static bool operator !=(RenderStateBlock left, RenderStateBlock right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C2C RID: 3116
		private BlendState m_BlendState;

		// Token: 0x04000C2D RID: 3117
		private RasterState m_RasterState;

		// Token: 0x04000C2E RID: 3118
		private DepthState m_DepthState;

		// Token: 0x04000C2F RID: 3119
		private StencilState m_StencilState;

		// Token: 0x04000C30 RID: 3120
		private int m_StencilReference;

		// Token: 0x04000C31 RID: 3121
		private RenderStateMask m_Mask;
	}
}
