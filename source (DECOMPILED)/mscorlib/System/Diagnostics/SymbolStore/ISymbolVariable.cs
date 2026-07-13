using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A77 RID: 2679
	[ComVisible(true)]
	public interface ISymbolVariable
	{
		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x060061F1 RID: 25073
		int AddressField1 { get; }

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x060061F2 RID: 25074
		int AddressField2 { get; }

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x060061F3 RID: 25075
		int AddressField3 { get; }

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x060061F4 RID: 25076
		SymAddressKind AddressKind { get; }

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x060061F5 RID: 25077
		object Attributes { get; }

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x060061F6 RID: 25078
		int EndOffset { get; }

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x060061F7 RID: 25079
		string Name { get; }

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x060061F8 RID: 25080
		int StartOffset { get; }

		// Token: 0x060061F9 RID: 25081
		byte[] GetSignature();
	}
}
