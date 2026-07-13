using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000612 RID: 1554
	internal static class IcedConstants
	{
		// Token: 0x06002002 RID: 8194 RVA: 0x0001908C File Offset: 0x0001728C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsMvex(Code code)
		{
			return false;
		}

		// Token: 0x040029B4 RID: 10676
		internal const int MaxOpCount = 5;

		// Token: 0x040029B5 RID: 10677
		internal const int MaxInstructionLength = 15;

		// Token: 0x040029B6 RID: 10678
		internal const int RegisterBits = 8;

		// Token: 0x040029B7 RID: 10679
		internal const Register VMM_first = Register.ZMM0;

		// Token: 0x040029B8 RID: 10680
		internal const Register VMM_last = Register.ZMM31;

		// Token: 0x040029B9 RID: 10681
		internal const int VMM_count = 32;

		// Token: 0x040029BA RID: 10682
		internal const Register XMM_last = Register.XMM31;

		// Token: 0x040029BB RID: 10683
		internal const Register YMM_last = Register.YMM31;

		// Token: 0x040029BC RID: 10684
		internal const Register ZMM_last = Register.ZMM31;

		// Token: 0x040029BD RID: 10685
		internal const Register TMM_last = Register.TMM7;

		// Token: 0x040029BE RID: 10686
		internal const int MaxCpuidFeatureInternalValues = 199;

		// Token: 0x040029BF RID: 10687
		internal const MemorySize FirstBroadcastMemorySize = MemorySize.Broadcast32_Float16;

		// Token: 0x040029C0 RID: 10688
		internal const uint MvexStart = 4611U;

		// Token: 0x040029C1 RID: 10689
		internal const uint MvexLength = 207U;

		// Token: 0x040029C2 RID: 10690
		internal const int CC_a_EnumCount = 2;

		// Token: 0x040029C3 RID: 10691
		internal const int CC_ae_EnumCount = 3;

		// Token: 0x040029C4 RID: 10692
		internal const int CC_b_EnumCount = 3;

		// Token: 0x040029C5 RID: 10693
		internal const int CC_be_EnumCount = 2;

		// Token: 0x040029C6 RID: 10694
		internal const int CC_e_EnumCount = 2;

		// Token: 0x040029C7 RID: 10695
		internal const int CC_g_EnumCount = 2;

		// Token: 0x040029C8 RID: 10696
		internal const int CC_ge_EnumCount = 2;

		// Token: 0x040029C9 RID: 10697
		internal const int CC_l_EnumCount = 2;

		// Token: 0x040029CA RID: 10698
		internal const int CC_le_EnumCount = 2;

		// Token: 0x040029CB RID: 10699
		internal const int CC_ne_EnumCount = 2;

		// Token: 0x040029CC RID: 10700
		internal const int CC_np_EnumCount = 2;

		// Token: 0x040029CD RID: 10701
		internal const int CC_p_EnumCount = 2;

		// Token: 0x040029CE RID: 10702
		internal const int CodeEnumCount = 4936;

		// Token: 0x040029CF RID: 10703
		internal const int CodeSizeEnumCount = 4;

		// Token: 0x040029D0 RID: 10704
		internal const int ConditionCodeEnumCount = 17;

		// Token: 0x040029D1 RID: 10705
		internal const int CpuidFeatureEnumCount = 178;

		// Token: 0x040029D2 RID: 10706
		internal const int DecoderErrorEnumCount = 3;

		// Token: 0x040029D3 RID: 10707
		internal const int DecoratorKindEnumCount = 6;

		// Token: 0x040029D4 RID: 10708
		internal const int EncodingKindEnumCount = 6;

		// Token: 0x040029D5 RID: 10709
		internal const int FlowControlEnumCount = 10;

		// Token: 0x040029D6 RID: 10710
		internal const int FormatterSyntaxEnumCount = 4;

		// Token: 0x040029D7 RID: 10711
		internal const int FormatterTextKindEnumCount = 16;

		// Token: 0x040029D8 RID: 10712
		internal const int MandatoryPrefixEnumCount = 5;

		// Token: 0x040029D9 RID: 10713
		internal const int MemorySizeEnumCount = 162;

		// Token: 0x040029DA RID: 10714
		internal const int MemorySizeOptionsEnumCount = 4;

		// Token: 0x040029DB RID: 10715
		internal const int MnemonicEnumCount = 1894;

		// Token: 0x040029DC RID: 10716
		internal const int MvexConvFnEnumCount = 13;

		// Token: 0x040029DD RID: 10717
		internal const int MvexEHBitEnumCount = 3;

		// Token: 0x040029DE RID: 10718
		internal const int MvexRegMemConvEnumCount = 17;

		// Token: 0x040029DF RID: 10719
		internal const int MvexTupleTypeLutKindEnumCount = 14;

		// Token: 0x040029E0 RID: 10720
		internal const int NumberBaseEnumCount = 4;

		// Token: 0x040029E1 RID: 10721
		internal const int NumberKindEnumCount = 8;

		// Token: 0x040029E2 RID: 10722
		internal const int OpAccessEnumCount = 8;

		// Token: 0x040029E3 RID: 10723
		internal const int OpCodeOperandKindEnumCount = 109;

		// Token: 0x040029E4 RID: 10724
		internal const int OpCodeTableKindEnumCount = 9;

		// Token: 0x040029E5 RID: 10725
		internal const int OpKindEnumCount = 25;

		// Token: 0x040029E6 RID: 10726
		internal const int PrefixKindEnumCount = 18;

		// Token: 0x040029E7 RID: 10727
		internal const int RegisterEnumCount = 256;

		// Token: 0x040029E8 RID: 10728
		internal const int RelocKindEnumCount = 1;

		// Token: 0x040029E9 RID: 10729
		internal const int RepPrefixKindEnumCount = 3;

		// Token: 0x040029EA RID: 10730
		internal const int RoundingControlEnumCount = 5;

		// Token: 0x040029EB RID: 10731
		internal const int TupleTypeEnumCount = 19;
	}
}
