using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200035B RID: 859
	[ComVisible(true)]
	[Serializable]
	public struct FieldToken
	{
		// Token: 0x06002697 RID: 9879 RVA: 0x00089492 File Offset: 0x00087692
		internal FieldToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x0008949C File Offset: 0x0008769C
		public override bool Equals(object obj)
		{
			bool flag = obj is FieldToken;
			if (flag)
			{
				FieldToken fieldToken = (FieldToken)obj;
				flag = this.tokValue == fieldToken.tokValue;
			}
			return flag;
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000894CD File Offset: 0x000876CD
		public bool Equals(FieldToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000894DD File Offset: 0x000876DD
		public static bool operator ==(FieldToken a, FieldToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000894F0 File Offset: 0x000876F0
		public static bool operator !=(FieldToken a, FieldToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x00089506 File Offset: 0x00087706
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x00089506 File Offset: 0x00087706
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x04001419 RID: 5145
		internal int tokValue;

		// Token: 0x0400141A RID: 5146
		public static readonly FieldToken Empty;
	}
}
