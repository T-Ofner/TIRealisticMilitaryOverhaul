using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000637 RID: 1591
	internal static class TupleTypeTable
	{
		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002236 RID: 8758 RVA: 0x0006E864 File Offset: 0x0006CA64
		private unsafe static global::System.ReadOnlySpan<byte> tupleTypeData
		{
			get
			{
				return new global::System.ReadOnlySpan<byte>((void*)(&<4fe1c23c-62e9-4d46-86e6-3981b46c9304><PrivateImplementationDetails>.D79DD1C8B320F03F943FB02BA6A6D20562AB453315E27BF5C551D37DD74F1F13), 38);
			}
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x0006E874 File Offset: 0x0006CA74
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static uint GetDisp8N(TupleType tupleType, bool bcst)
		{
			int num = (int)(((int)tupleType << 1) | ((bcst > false) ? TupleType.N2 : TupleType.N1));
			return (uint)(*TupleTypeTable.tupleTypeData[num]);
		}
	}
}
