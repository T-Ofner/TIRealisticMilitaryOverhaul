using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000377 RID: 887
	[ComVisible(true)]
	[Serializable]
	public struct ParameterToken
	{
		// Token: 0x0600286A RID: 10346 RVA: 0x00090B3E File Offset: 0x0008ED3E
		internal ParameterToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x00090B48 File Offset: 0x0008ED48
		public override bool Equals(object obj)
		{
			bool flag = obj is ParameterToken;
			if (flag)
			{
				ParameterToken parameterToken = (ParameterToken)obj;
				flag = this.tokValue == parameterToken.tokValue;
			}
			return flag;
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x00090B79 File Offset: 0x0008ED79
		public bool Equals(ParameterToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x00090B89 File Offset: 0x0008ED89
		public static bool operator ==(ParameterToken a, ParameterToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x0600286E RID: 10350 RVA: 0x00090B9C File Offset: 0x0008ED9C
		public static bool operator !=(ParameterToken a, ParameterToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x00090BB2 File Offset: 0x0008EDB2
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x00090BB2 File Offset: 0x0008EDB2
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x040015C1 RID: 5569
		internal int tokValue;

		// Token: 0x040015C2 RID: 5570
		public static readonly ParameterToken Empty;
	}
}
