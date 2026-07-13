using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003CF RID: 975
	public struct RenderTargetBlendState : IEquatable<RenderTargetBlendState>
	{
		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x00037870 File Offset: 0x00035A70
		public static RenderTargetBlendState defaultValue
		{
			get
			{
				return new RenderTargetBlendState(ColorWriteMask.All, BlendMode.One, BlendMode.Zero, BlendMode.One, BlendMode.Zero, BlendOp.Add, BlendOp.Add);
			}
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x00037890 File Offset: 0x00035A90
		public RenderTargetBlendState(ColorWriteMask writeMask = ColorWriteMask.All, BlendMode sourceColorBlendMode = BlendMode.One, BlendMode destinationColorBlendMode = BlendMode.Zero, BlendMode sourceAlphaBlendMode = BlendMode.One, BlendMode destinationAlphaBlendMode = BlendMode.Zero, BlendOp colorBlendOperation = BlendOp.Add, BlendOp alphaBlendOperation = BlendOp.Add)
		{
			this.m_WriteMask = (byte)writeMask;
			this.m_SourceColorBlendMode = (byte)sourceColorBlendMode;
			this.m_DestinationColorBlendMode = (byte)destinationColorBlendMode;
			this.m_SourceAlphaBlendMode = (byte)sourceAlphaBlendMode;
			this.m_DestinationAlphaBlendMode = (byte)destinationAlphaBlendMode;
			this.m_ColorBlendOperation = (byte)colorBlendOperation;
			this.m_AlphaBlendOperation = (byte)alphaBlendOperation;
			this.m_Padding = 0;
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x000378E4 File Offset: 0x00035AE4
		// (set) Token: 0x060020EA RID: 8426 RVA: 0x000378FC File Offset: 0x00035AFC
		public ColorWriteMask writeMask
		{
			get
			{
				return (ColorWriteMask)this.m_WriteMask;
			}
			set
			{
				this.m_WriteMask = (byte)value;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x00037908 File Offset: 0x00035B08
		// (set) Token: 0x060020EC RID: 8428 RVA: 0x00037920 File Offset: 0x00035B20
		public BlendMode sourceColorBlendMode
		{
			get
			{
				return (BlendMode)this.m_SourceColorBlendMode;
			}
			set
			{
				this.m_SourceColorBlendMode = (byte)value;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060020ED RID: 8429 RVA: 0x0003792C File Offset: 0x00035B2C
		// (set) Token: 0x060020EE RID: 8430 RVA: 0x00037944 File Offset: 0x00035B44
		public BlendMode destinationColorBlendMode
		{
			get
			{
				return (BlendMode)this.m_DestinationColorBlendMode;
			}
			set
			{
				this.m_DestinationColorBlendMode = (byte)value;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060020EF RID: 8431 RVA: 0x00037950 File Offset: 0x00035B50
		// (set) Token: 0x060020F0 RID: 8432 RVA: 0x00037968 File Offset: 0x00035B68
		public BlendMode sourceAlphaBlendMode
		{
			get
			{
				return (BlendMode)this.m_SourceAlphaBlendMode;
			}
			set
			{
				this.m_SourceAlphaBlendMode = (byte)value;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060020F1 RID: 8433 RVA: 0x00037974 File Offset: 0x00035B74
		// (set) Token: 0x060020F2 RID: 8434 RVA: 0x0003798C File Offset: 0x00035B8C
		public BlendMode destinationAlphaBlendMode
		{
			get
			{
				return (BlendMode)this.m_DestinationAlphaBlendMode;
			}
			set
			{
				this.m_DestinationAlphaBlendMode = (byte)value;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x00037998 File Offset: 0x00035B98
		// (set) Token: 0x060020F4 RID: 8436 RVA: 0x000379B0 File Offset: 0x00035BB0
		public BlendOp colorBlendOperation
		{
			get
			{
				return (BlendOp)this.m_ColorBlendOperation;
			}
			set
			{
				this.m_ColorBlendOperation = (byte)value;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x000379BC File Offset: 0x00035BBC
		// (set) Token: 0x060020F6 RID: 8438 RVA: 0x000379D4 File Offset: 0x00035BD4
		public BlendOp alphaBlendOperation
		{
			get
			{
				return (BlendOp)this.m_AlphaBlendOperation;
			}
			set
			{
				this.m_AlphaBlendOperation = (byte)value;
			}
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000379E0 File Offset: 0x00035BE0
		public bool Equals(RenderTargetBlendState other)
		{
			return this.m_WriteMask == other.m_WriteMask && this.m_SourceColorBlendMode == other.m_SourceColorBlendMode && this.m_DestinationColorBlendMode == other.m_DestinationColorBlendMode && this.m_SourceAlphaBlendMode == other.m_SourceAlphaBlendMode && this.m_DestinationAlphaBlendMode == other.m_DestinationAlphaBlendMode && this.m_ColorBlendOperation == other.m_ColorBlendOperation && this.m_AlphaBlendOperation == other.m_AlphaBlendOperation;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x00037A58 File Offset: 0x00035C58
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is RenderTargetBlendState && this.Equals((RenderTargetBlendState)obj);
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x00037A90 File Offset: 0x00035C90
		public override int GetHashCode()
		{
			int num = this.m_WriteMask.GetHashCode();
			num = (num * 397) ^ this.m_SourceColorBlendMode.GetHashCode();
			num = (num * 397) ^ this.m_DestinationColorBlendMode.GetHashCode();
			num = (num * 397) ^ this.m_SourceAlphaBlendMode.GetHashCode();
			num = (num * 397) ^ this.m_DestinationAlphaBlendMode.GetHashCode();
			num = (num * 397) ^ this.m_ColorBlendOperation.GetHashCode();
			return (num * 397) ^ this.m_AlphaBlendOperation.GetHashCode();
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x00037B28 File Offset: 0x00035D28
		public static bool operator ==(RenderTargetBlendState left, RenderTargetBlendState right)
		{
			return left.Equals(right);
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x00037B44 File Offset: 0x00035D44
		public static bool operator !=(RenderTargetBlendState left, RenderTargetBlendState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C39 RID: 3129
		private byte m_WriteMask;

		// Token: 0x04000C3A RID: 3130
		private byte m_SourceColorBlendMode;

		// Token: 0x04000C3B RID: 3131
		private byte m_DestinationColorBlendMode;

		// Token: 0x04000C3C RID: 3132
		private byte m_SourceAlphaBlendMode;

		// Token: 0x04000C3D RID: 3133
		private byte m_DestinationAlphaBlendMode;

		// Token: 0x04000C3E RID: 3134
		private byte m_ColorBlendOperation;

		// Token: 0x04000C3F RID: 3135
		private byte m_AlphaBlendOperation;

		// Token: 0x04000C40 RID: 3136
		private byte m_Padding;
	}
}
