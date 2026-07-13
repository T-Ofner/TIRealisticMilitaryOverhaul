using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A85 RID: 2693
	[AttributeUsage(AttributeTargets.Field)]
	[Conditional("CONTRACTS_FULL")]
	public sealed class ContractPublicPropertyNameAttribute : Attribute
	{
		// Token: 0x06006222 RID: 25122 RVA: 0x00140F33 File Offset: 0x0013F133
		public ContractPublicPropertyNameAttribute(string name)
		{
			this._publicName = name;
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06006223 RID: 25123 RVA: 0x00140F42 File Offset: 0x0013F142
		public string Name
		{
			get
			{
				return this._publicName;
			}
		}

		// Token: 0x040030F0 RID: 12528
		private string _publicName;
	}
}
