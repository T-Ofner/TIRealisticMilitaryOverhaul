using System;

namespace Iced.Intel
{
	// Token: 0x020005F7 RID: 1527
	internal readonly struct RelocInfo
	{
		// Token: 0x06001F75 RID: 8053 RVA: 0x00063EF1 File Offset: 0x000620F1
		public RelocInfo(RelocKind kind, ulong address)
		{
			this.Kind = kind;
			this.Address = address;
		}

		// Token: 0x040015AB RID: 5547
		public readonly ulong Address;

		// Token: 0x040015AC RID: 5548
		public readonly RelocKind Kind;
	}
}
