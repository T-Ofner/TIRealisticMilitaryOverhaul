using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200068E RID: 1678
	[NullableContext(1)]
	[Nullable(0)]
	internal static class OpCodeHandlersTables_XOP
	{
		// Token: 0x060022E3 RID: 8931 RVA: 0x000731E0 File Offset: 0x000713E0
		static OpCodeHandlersTables_XOP()
		{
			VexOpCodeHandlerReader vexOpCodeHandlerReader = new VexOpCodeHandlerReader();
			TableDeserializer tableDeserializer = new TableDeserializer(vexOpCodeHandlerReader, 7, OpCodeHandlersTables_XOP.GetSerializedTables());
			tableDeserializer.Deserialize();
			OpCodeHandlersTables_XOP.Handlers_MAP8 = tableDeserializer.GetTable(4U);
			OpCodeHandlersTables_XOP.Handlers_MAP9 = tableDeserializer.GetTable(5U);
			OpCodeHandlersTables_XOP.Handlers_MAP10 = tableDeserializer.GetTable(6U);
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x0007322F File Offset: 0x0007142F
		private unsafe static global::System.ReadOnlySpan<byte> GetSerializedTables()
		{
			return new global::System.ReadOnlySpan<byte>((void*)(&<4fe1c23c-62e9-4d46-86e6-3981b46c9304><PrivateImplementationDetails>.2DC269275D4CFA9BCF8160F362F35004DDCE0867005D0BB1888BBD51488F59DE), 768);
		}

		// Token: 0x040035CF RID: 13775
		internal static readonly OpCodeHandler[] Handlers_MAP8;

		// Token: 0x040035D0 RID: 13776
		internal static readonly OpCodeHandler[] Handlers_MAP9;

		// Token: 0x040035D1 RID: 13777
		internal static readonly OpCodeHandler[] Handlers_MAP10;

		// Token: 0x040035D2 RID: 13778
		private const int MaxIdNames = 7;

		// Token: 0x040035D3 RID: 13779
		private const uint Handlers_MAP8Index = 4U;

		// Token: 0x040035D4 RID: 13780
		private const uint Handlers_MAP9Index = 5U;

		// Token: 0x040035D5 RID: 13781
		private const uint Handlers_MAP10Index = 6U;
	}
}
