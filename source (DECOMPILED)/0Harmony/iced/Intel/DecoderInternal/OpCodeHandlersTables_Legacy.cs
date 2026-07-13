using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200068C RID: 1676
	internal static class OpCodeHandlersTables_Legacy
	{
		// Token: 0x060022DF RID: 8927 RVA: 0x00073134 File Offset: 0x00071334
		static OpCodeHandlersTables_Legacy()
		{
			LegacyOpCodeHandlerReader legacyOpCodeHandlerReader = new LegacyOpCodeHandlerReader();
			TableDeserializer tableDeserializer = new TableDeserializer(legacyOpCodeHandlerReader, 82, OpCodeHandlersTables_Legacy.GetSerializedTables());
			tableDeserializer.Deserialize();
			OpCodeHandlersTables_Legacy.Handlers_MAP0 = tableDeserializer.GetTable(81U);
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x0007316B File Offset: 0x0007136B
		private unsafe static global::System.ReadOnlySpan<byte> GetSerializedTables()
		{
			return new global::System.ReadOnlySpan<byte>((void*)(&<4fe1c23c-62e9-4d46-86e6-3981b46c9304><PrivateImplementationDetails>.626B29EAFFA7CEB2E50FEB451C5916CC67638E9FBCCC6EB9056377A2DEE5A09E), 6392);
		}

		// Token: 0x040035C4 RID: 13764
		[Nullable(1)]
		internal static readonly OpCodeHandler[] Handlers_MAP0;

		// Token: 0x040035C5 RID: 13765
		private const int MaxIdNames = 82;

		// Token: 0x040035C6 RID: 13766
		private const uint Handlers_MAP0Index = 81U;
	}
}
