using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200037A RID: 890
	[ComVisible(true)]
	[Serializable]
	public struct PropertyToken
	{
		// Token: 0x060028A5 RID: 10405 RVA: 0x00090F0E File Offset: 0x0008F10E
		internal PropertyToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x00090F18 File Offset: 0x0008F118
		public override bool Equals(object obj)
		{
			bool flag = obj is PropertyToken;
			if (flag)
			{
				PropertyToken propertyToken = (PropertyToken)obj;
				flag = this.tokValue == propertyToken.tokValue;
			}
			return flag;
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x00090F49 File Offset: 0x0008F149
		public bool Equals(PropertyToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x00090F59 File Offset: 0x0008F159
		public static bool operator ==(PropertyToken a, PropertyToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060028A9 RID: 10409 RVA: 0x00090F6C File Offset: 0x0008F16C
		public static bool operator !=(PropertyToken a, PropertyToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x00090F82 File Offset: 0x0008F182
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060028AB RID: 10411 RVA: 0x00090F82 File Offset: 0x0008F182
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x040015D4 RID: 5588
		internal int tokValue;

		// Token: 0x040015D5 RID: 5589
		public static readonly PropertyToken Empty;
	}
}
