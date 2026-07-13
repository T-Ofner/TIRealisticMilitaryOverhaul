using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200068B RID: 1675
	[NullableContext(1)]
	[Nullable(0)]
	internal static class OpCodeHandlersTables_EVEX
	{
		// Token: 0x060022DD RID: 8925 RVA: 0x000730B8 File Offset: 0x000712B8
		static OpCodeHandlersTables_EVEX()
		{
			EvexOpCodeHandlerReader evexOpCodeHandlerReader = new EvexOpCodeHandlerReader();
			TableDeserializer tableDeserializer = new TableDeserializer(evexOpCodeHandlerReader, 10, OpCodeHandlersTables_EVEX.GetSerializedTables());
			tableDeserializer.Deserialize();
			OpCodeHandlersTables_EVEX.Handlers_0F = tableDeserializer.GetTable(9U);
			OpCodeHandlersTables_EVEX.Handlers_0F38 = tableDeserializer.GetTable(5U);
			OpCodeHandlersTables_EVEX.Handlers_0F3A = tableDeserializer.GetTable(6U);
			OpCodeHandlersTables_EVEX.Handlers_MAP5 = tableDeserializer.GetTable(7U);
			OpCodeHandlersTables_EVEX.Handlers_MAP6 = tableDeserializer.GetTable(8U);
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x00073123 File Offset: 0x00071323
		private unsafe static global::System.ReadOnlySpan<byte> GetSerializedTables()
		{
			return new global::System.ReadOnlySpan<byte>((void*)(&<4fe1c23c-62e9-4d46-86e6-3981b46c9304><PrivateImplementationDetails>.7979334842423742EE34478883EFCF2BE7DC055D484045F7D6F6F6FDAF3D9C6B), 12430);
		}

		// Token: 0x040035B9 RID: 13753
		internal static readonly OpCodeHandler[] Handlers_0F;

		// Token: 0x040035BA RID: 13754
		internal static readonly OpCodeHandler[] Handlers_0F38;

		// Token: 0x040035BB RID: 13755
		internal static readonly OpCodeHandler[] Handlers_0F3A;

		// Token: 0x040035BC RID: 13756
		internal static readonly OpCodeHandler[] Handlers_MAP5;

		// Token: 0x040035BD RID: 13757
		internal static readonly OpCodeHandler[] Handlers_MAP6;

		// Token: 0x040035BE RID: 13758
		private const int MaxIdNames = 10;

		// Token: 0x040035BF RID: 13759
		private const uint Handlers_0FIndex = 9U;

		// Token: 0x040035C0 RID: 13760
		private const uint Handlers_0F38Index = 5U;

		// Token: 0x040035C1 RID: 13761
		private const uint Handlers_0F3AIndex = 6U;

		// Token: 0x040035C2 RID: 13762
		private const uint Handlers_MAP5Index = 7U;

		// Token: 0x040035C3 RID: 13763
		private const uint Handlers_MAP6Index = 8U;
	}
}
