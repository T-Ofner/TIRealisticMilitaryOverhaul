using System;

namespace ModestTree.Util
{
	// Token: 0x02000018 RID: 24
	public static class ValuePair
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x000038B7 File Offset: 0x00001AB7
		public static ValuePair<T1, T2> New<T1, T2>(T1 first, T2 second)
		{
			return new ValuePair<T1, T2>(first, second);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000038C0 File Offset: 0x00001AC0
		public static ValuePair<T1, T2, T3> New<T1, T2, T3>(T1 first, T2 second, T3 third)
		{
			return new ValuePair<T1, T2, T3>(first, second, third);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000038CA File Offset: 0x00001ACA
		public static ValuePair<T1, T2, T3, T4> New<T1, T2, T3, T4>(T1 first, T2 second, T3 third, T4 fourth)
		{
			return new ValuePair<T1, T2, T3, T4>(first, second, third, fourth);
		}
	}
}
