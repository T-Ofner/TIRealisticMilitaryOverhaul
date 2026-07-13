using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200037F RID: 895
	[ComVisible(true)]
	[Serializable]
	public struct StringToken
	{
		// Token: 0x060028D8 RID: 10456 RVA: 0x0009158E File Offset: 0x0008F78E
		internal StringToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x00091598 File Offset: 0x0008F798
		public override bool Equals(object obj)
		{
			bool flag = obj is StringToken;
			if (flag)
			{
				StringToken stringToken = (StringToken)obj;
				flag = this.tokValue == stringToken.tokValue;
			}
			return flag;
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x000915C9 File Offset: 0x0008F7C9
		public bool Equals(StringToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x000915D9 File Offset: 0x0008F7D9
		public static bool operator ==(StringToken a, StringToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000915EC File Offset: 0x0008F7EC
		public static bool operator !=(StringToken a, StringToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x00091602 File Offset: 0x0008F802
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x00091602 File Offset: 0x0008F802
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x04001603 RID: 5635
		internal int tokValue;
	}
}
