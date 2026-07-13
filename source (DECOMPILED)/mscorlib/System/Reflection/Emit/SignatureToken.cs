using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200037D RID: 893
	[ComVisible(true)]
	public struct SignatureToken
	{
		// Token: 0x060028D0 RID: 10448 RVA: 0x00091513 File Offset: 0x0008F713
		internal SignatureToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x0009151C File Offset: 0x0008F71C
		public override bool Equals(object obj)
		{
			bool flag = obj is SignatureToken;
			if (flag)
			{
				SignatureToken signatureToken = (SignatureToken)obj;
				flag = this.tokValue == signatureToken.tokValue;
			}
			return flag;
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x0009154D File Offset: 0x0008F74D
		public bool Equals(SignatureToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0009155D File Offset: 0x0008F75D
		public static bool operator ==(SignatureToken a, SignatureToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x00091570 File Offset: 0x0008F770
		public static bool operator !=(SignatureToken a, SignatureToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x00091586 File Offset: 0x0008F786
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x00091586 File Offset: 0x0008F786
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x040015E3 RID: 5603
		internal int tokValue;

		// Token: 0x040015E4 RID: 5604
		public static readonly SignatureToken Empty;
	}
}
