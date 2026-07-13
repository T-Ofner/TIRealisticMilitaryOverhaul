using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000382 RID: 898
	[ComVisible(true)]
	[Serializable]
	public struct TypeToken
	{
		// Token: 0x060029A9 RID: 10665 RVA: 0x00094170 File Offset: 0x00092370
		internal TypeToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x0009417C File Offset: 0x0009237C
		public override bool Equals(object obj)
		{
			bool flag = obj is TypeToken;
			if (flag)
			{
				TypeToken typeToken = (TypeToken)obj;
				flag = this.tokValue == typeToken.tokValue;
			}
			return flag;
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000941AD File Offset: 0x000923AD
		public bool Equals(TypeToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000941BD File Offset: 0x000923BD
		public static bool operator ==(TypeToken a, TypeToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000941D0 File Offset: 0x000923D0
		public static bool operator !=(TypeToken a, TypeToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x000941E6 File Offset: 0x000923E6
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x000941E6 File Offset: 0x000923E6
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x04001626 RID: 5670
		internal int tokValue;

		// Token: 0x04001627 RID: 5671
		public static readonly TypeToken Empty;
	}
}
