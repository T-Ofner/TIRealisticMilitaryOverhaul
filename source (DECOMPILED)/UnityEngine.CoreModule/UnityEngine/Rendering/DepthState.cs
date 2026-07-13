using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003BF RID: 959
	public struct DepthState : IEquatable<DepthState>
	{
		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x00036160 File Offset: 0x00034360
		public static DepthState defaultValue
		{
			get
			{
				return new DepthState(true, CompareFunction.Less);
			}
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x00036179 File Offset: 0x00034379
		public DepthState(bool writeEnabled = true, CompareFunction compareFunction = CompareFunction.Less)
		{
			this.m_WriteEnabled = Convert.ToByte(writeEnabled);
			this.m_CompareFunction = (sbyte)compareFunction;
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x00036190 File Offset: 0x00034390
		// (set) Token: 0x06002040 RID: 8256 RVA: 0x000361AD File Offset: 0x000343AD
		public bool writeEnabled
		{
			get
			{
				return Convert.ToBoolean(this.m_WriteEnabled);
			}
			set
			{
				this.m_WriteEnabled = Convert.ToByte(value);
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x000361BC File Offset: 0x000343BC
		// (set) Token: 0x06002042 RID: 8258 RVA: 0x000361D4 File Offset: 0x000343D4
		public CompareFunction compareFunction
		{
			get
			{
				return (CompareFunction)this.m_CompareFunction;
			}
			set
			{
				this.m_CompareFunction = (sbyte)value;
			}
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000361E0 File Offset: 0x000343E0
		public bool Equals(DepthState other)
		{
			return this.m_WriteEnabled == other.m_WriteEnabled && this.m_CompareFunction == other.m_CompareFunction;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x00036214 File Offset: 0x00034414
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is DepthState && this.Equals((DepthState)obj);
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x0003624C File Offset: 0x0003444C
		public override int GetHashCode()
		{
			return (this.m_WriteEnabled.GetHashCode() * 397) ^ this.m_CompareFunction.GetHashCode();
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x0003627C File Offset: 0x0003447C
		public static bool operator ==(DepthState left, DepthState right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x00036298 File Offset: 0x00034498
		public static bool operator !=(DepthState left, DepthState right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000BE5 RID: 3045
		private byte m_WriteEnabled;

		// Token: 0x04000BE6 RID: 3046
		private sbyte m_CompareFunction;
	}
}
