using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A7D RID: 2685
	[ComVisible(true)]
	public struct SymbolToken
	{
		// Token: 0x06006211 RID: 25105 RVA: 0x00140E79 File Offset: 0x0013F079
		public SymbolToken(int val)
		{
			this._val = val;
		}

		// Token: 0x06006212 RID: 25106 RVA: 0x00140E84 File Offset: 0x0013F084
		public override bool Equals(object obj)
		{
			return obj is SymbolToken && ((SymbolToken)obj).GetToken() == this._val;
		}

		// Token: 0x06006213 RID: 25107 RVA: 0x00140EB1 File Offset: 0x0013F0B1
		public bool Equals(SymbolToken obj)
		{
			return obj.GetToken() == this._val;
		}

		// Token: 0x06006214 RID: 25108 RVA: 0x00140EC2 File Offset: 0x0013F0C2
		public static bool operator ==(SymbolToken a, SymbolToken b)
		{
			return a.Equals(b);
		}

		// Token: 0x06006215 RID: 25109 RVA: 0x00140ECC File Offset: 0x0013F0CC
		public static bool operator !=(SymbolToken a, SymbolToken b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06006216 RID: 25110 RVA: 0x00140ED9 File Offset: 0x0013F0D9
		public override int GetHashCode()
		{
			return this._val.GetHashCode();
		}

		// Token: 0x06006217 RID: 25111 RVA: 0x00140EE6 File Offset: 0x0013F0E6
		public int GetToken()
		{
			return this._val;
		}

		// Token: 0x040030EC RID: 12524
		private int _val;
	}
}
