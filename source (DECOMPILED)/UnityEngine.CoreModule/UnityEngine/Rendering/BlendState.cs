using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003B3 RID: 947
	public struct BlendState : IEquatable<BlendState>
	{
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x00034754 File Offset: 0x00032954
		public static BlendState defaultValue
		{
			get
			{
				return new BlendState(false, false);
			}
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x00034770 File Offset: 0x00032970
		public BlendState(bool separateMRTBlend = false, bool alphaToMask = false)
		{
			this.m_BlendState0 = RenderTargetBlendState.defaultValue;
			this.m_BlendState1 = RenderTargetBlendState.defaultValue;
			this.m_BlendState2 = RenderTargetBlendState.defaultValue;
			this.m_BlendState3 = RenderTargetBlendState.defaultValue;
			this.m_BlendState4 = RenderTargetBlendState.defaultValue;
			this.m_BlendState5 = RenderTargetBlendState.defaultValue;
			this.m_BlendState6 = RenderTargetBlendState.defaultValue;
			this.m_BlendState7 = RenderTargetBlendState.defaultValue;
			this.m_SeparateMRTBlendStates = Convert.ToByte(separateMRTBlend);
			this.m_AlphaToMask = Convert.ToByte(alphaToMask);
			this.m_Padding = 0;
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x000347F8 File Offset: 0x000329F8
		// (set) Token: 0x06001FC5 RID: 8133 RVA: 0x00034815 File Offset: 0x00032A15
		public bool separateMRTBlendStates
		{
			get
			{
				return Convert.ToBoolean(this.m_SeparateMRTBlendStates);
			}
			set
			{
				this.m_SeparateMRTBlendStates = Convert.ToByte(value);
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x00034824 File Offset: 0x00032A24
		// (set) Token: 0x06001FC7 RID: 8135 RVA: 0x00034841 File Offset: 0x00032A41
		public bool alphaToMask
		{
			get
			{
				return Convert.ToBoolean(this.m_AlphaToMask);
			}
			set
			{
				this.m_AlphaToMask = Convert.ToByte(value);
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x00034850 File Offset: 0x00032A50
		// (set) Token: 0x06001FC9 RID: 8137 RVA: 0x00034868 File Offset: 0x00032A68
		public RenderTargetBlendState blendState0
		{
			get
			{
				return this.m_BlendState0;
			}
			set
			{
				this.m_BlendState0 = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001FCA RID: 8138 RVA: 0x00034874 File Offset: 0x00032A74
		// (set) Token: 0x06001FCB RID: 8139 RVA: 0x0003488C File Offset: 0x00032A8C
		public RenderTargetBlendState blendState1
		{
			get
			{
				return this.m_BlendState1;
			}
			set
			{
				this.m_BlendState1 = value;
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x00034898 File Offset: 0x00032A98
		// (set) Token: 0x06001FCD RID: 8141 RVA: 0x000348B0 File Offset: 0x00032AB0
		public RenderTargetBlendState blendState2
		{
			get
			{
				return this.m_BlendState2;
			}
			set
			{
				this.m_BlendState2 = value;
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x000348BC File Offset: 0x00032ABC
		// (set) Token: 0x06001FCF RID: 8143 RVA: 0x000348D4 File Offset: 0x00032AD4
		public RenderTargetBlendState blendState3
		{
			get
			{
				return this.m_BlendState3;
			}
			set
			{
				this.m_BlendState3 = value;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x000348E0 File Offset: 0x00032AE0
		// (set) Token: 0x06001FD1 RID: 8145 RVA: 0x000348F8 File Offset: 0x00032AF8
		public RenderTargetBlendState blendState4
		{
			get
			{
				return this.m_BlendState4;
			}
			set
			{
				this.m_BlendState4 = value;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x00034904 File Offset: 0x00032B04
		// (set) Token: 0x06001FD3 RID: 8147 RVA: 0x0003491C File Offset: 0x00032B1C
		public RenderTargetBlendState blendState5
		{
			get
			{
				return this.m_BlendState5;
			}
			set
			{
				this.m_BlendState5 = value;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x00034928 File Offset: 0x00032B28
		// (set) Token: 0x06001FD5 RID: 8149 RVA: 0x00034940 File Offset: 0x00032B40
		public RenderTargetBlendState blendState6
		{
			get
			{
				return this.m_BlendState6;
			}
			set
			{
				this.m_BlendState6 = value;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0003494C File Offset: 0x00032B4C
		// (set) Token: 0x06001FD7 RID: 8151 RVA: 0x00034964 File Offset: 0x00032B64
		public RenderTargetBlendState blendState7
		{
			get
			{
				return this.m_BlendState7;
			}
			set
			{
				this.m_BlendState7 = value;
			}
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x00034970 File Offset: 0x00032B70
		public bool Equals(BlendState other)
		{
			return this.m_BlendState0.Equals(other.m_BlendState0) && this.m_BlendState1.Equals(other.m_BlendState1) && this.m_BlendState2.Equals(other.m_BlendState2) && this.m_BlendState3.Equals(other.m_BlendState3) && this.m_BlendState4.Equals(other.m_BlendState4) && this.m_BlendState5.Equals(other.m_BlendState5) && this.m_BlendState6.Equals(other.m_BlendState6) && this.m_BlendState7.Equals(other.m_BlendState7) && this.m_SeparateMRTBlendStates == other.m_SeparateMRTBlendStates && this.m_AlphaToMask == other.m_AlphaToMask;
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x00034A40 File Offset: 0x00032C40
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is BlendState && this.Equals((BlendState)obj);
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x00034A78 File Offset: 0x00032C78
		public override int GetHashCode()
		{
			int num = this.m_BlendState0.GetHashCode();
			num = (num * 397) ^ this.m_BlendState1.GetHashCode();
			num = (num * 397) ^ this.m_BlendState2.GetHashCode();
			num = (num * 397) ^ this.m_BlendState3.GetHashCode();
			num = (num * 397) ^ this.m_BlendState4.GetHashCode();
			num = (num * 397) ^ this.m_BlendState5.GetHashCode();
			num = (num * 397) ^ this.m_BlendState6.GetHashCode();
			num = (num * 397) ^ this.m_BlendState7.GetHashCode();
			num = (num * 397) ^ this.m_SeparateMRTBlendStates.GetHashCode();
			return (num * 397) ^ this.m_AlphaToMask.GetHashCode();
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x00034B7C File Offset: 0x00032D7C
		public static bool operator ==(BlendState left, BlendState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x00034B98 File Offset: 0x00032D98
		public static bool operator !=(BlendState left, BlendState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000B85 RID: 2949
		private RenderTargetBlendState m_BlendState0;

		// Token: 0x04000B86 RID: 2950
		private RenderTargetBlendState m_BlendState1;

		// Token: 0x04000B87 RID: 2951
		private RenderTargetBlendState m_BlendState2;

		// Token: 0x04000B88 RID: 2952
		private RenderTargetBlendState m_BlendState3;

		// Token: 0x04000B89 RID: 2953
		private RenderTargetBlendState m_BlendState4;

		// Token: 0x04000B8A RID: 2954
		private RenderTargetBlendState m_BlendState5;

		// Token: 0x04000B8B RID: 2955
		private RenderTargetBlendState m_BlendState6;

		// Token: 0x04000B8C RID: 2956
		private RenderTargetBlendState m_BlendState7;

		// Token: 0x04000B8D RID: 2957
		private byte m_SeparateMRTBlendStates;

		// Token: 0x04000B8E RID: 2958
		private byte m_AlphaToMask;

		// Token: 0x04000B8F RID: 2959
		private short m_Padding;
	}
}
