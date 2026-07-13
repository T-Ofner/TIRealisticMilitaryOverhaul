using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A71 RID: 2673
	[ComVisible(true)]
	public interface ISymbolDocument
	{
		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x060061C7 RID: 25031
		Guid CheckSumAlgorithmId { get; }

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x060061C8 RID: 25032
		Guid DocumentType { get; }

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x060061C9 RID: 25033
		bool HasEmbeddedSource { get; }

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x060061CA RID: 25034
		Guid Language { get; }

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x060061CB RID: 25035
		Guid LanguageVendor { get; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x060061CC RID: 25036
		int SourceLength { get; }

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x060061CD RID: 25037
		string URL { get; }

		// Token: 0x060061CE RID: 25038
		int FindClosestLine(int line);

		// Token: 0x060061CF RID: 25039
		byte[] GetCheckSum();

		// Token: 0x060061D0 RID: 25040
		byte[] GetSourceRange(int startLine, int startColumn, int endLine, int endColumn);
	}
}
