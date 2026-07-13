using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200068D RID: 1677
	[NullableContext(1)]
	[Nullable(0)]
	internal static class OpCodeHandlersTables_VEX
	{
		// Token: 0x060022E1 RID: 8929 RVA: 0x0007317C File Offset: 0x0007137C
		static OpCodeHandlersTables_VEX()
		{
			VexOpCodeHandlerReader vexOpCodeHandlerReader = new VexOpCodeHandlerReader();
			TableDeserializer tableDeserializer = new TableDeserializer(vexOpCodeHandlerReader, 16, OpCodeHandlersTables_VEX.GetSerializedTables());
			tableDeserializer.Deserialize();
			OpCodeHandlersTables_VEX.Handlers_0F = tableDeserializer.GetTable(15U);
			OpCodeHandlersTables_VEX.Handlers_0F38 = tableDeserializer.GetTable(12U);
			OpCodeHandlersTables_VEX.Handlers_0F3A = tableDeserializer.GetTable(13U);
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000731CF File Offset: 0x000713CF
		private unsafe static global::System.ReadOnlySpan<byte> GetSerializedTables()
		{
			return new global::System.ReadOnlySpan<byte>((void*)(&<4fe1c23c-62e9-4d46-86e6-3981b46c9304><PrivateImplementationDetails>.B081B50E102A74FCF59603CD7779F68C5513793D1E1BF7D19655D078BBDC30A6), 6767);
		}

		// Token: 0x040035C7 RID: 13767
		internal static readonly OpCodeHandler[] Handlers_0F;

		// Token: 0x040035C8 RID: 13768
		internal static readonly OpCodeHandler[] Handlers_0F38;

		// Token: 0x040035C9 RID: 13769
		internal static readonly OpCodeHandler[] Handlers_0F3A;

		// Token: 0x040035CA RID: 13770
		private const int MaxIdNames = 16;

		// Token: 0x040035CB RID: 13771
		private const uint Handlers_MAP0Index = 14U;

		// Token: 0x040035CC RID: 13772
		private const uint Handlers_0FIndex = 15U;

		// Token: 0x040035CD RID: 13773
		private const uint Handlers_0F38Index = 12U;

		// Token: 0x040035CE RID: 13774
		private const uint Handlers_0F3AIndex = 13U;
	}
}
