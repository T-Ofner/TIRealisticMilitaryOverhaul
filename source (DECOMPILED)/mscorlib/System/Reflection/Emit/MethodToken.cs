using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200036C RID: 876
	[ComVisible(true)]
	[Serializable]
	public struct MethodToken
	{
		// Token: 0x060027CA RID: 10186 RVA: 0x0008CF69 File Offset: 0x0008B169
		internal MethodToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x0008CF74 File Offset: 0x0008B174
		public override bool Equals(object obj)
		{
			bool flag = obj is MethodToken;
			if (flag)
			{
				MethodToken methodToken = (MethodToken)obj;
				flag = this.tokValue == methodToken.tokValue;
			}
			return flag;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0008CFA5 File Offset: 0x0008B1A5
		public bool Equals(MethodToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0008CFB5 File Offset: 0x0008B1B5
		public static bool operator ==(MethodToken a, MethodToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x0008CFC8 File Offset: 0x0008B1C8
		public static bool operator !=(MethodToken a, MethodToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x0008CFDE File Offset: 0x0008B1DE
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x0008CFDE File Offset: 0x0008B1DE
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x04001486 RID: 5254
		internal int tokValue;

		// Token: 0x04001487 RID: 5255
		public static readonly MethodToken Empty;
	}
}
