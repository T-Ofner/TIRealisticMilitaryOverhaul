using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x0200030D RID: 781
[CompilerGenerated]
internal sealed class <1f387653-0844-4399-b8db-490e5065ff6f><PrivateImplementationDetails>
{
	// Token: 0x060013C5 RID: 5061 RVA: 0x0003EB14 File Offset: 0x0003CD14
	internal static uint ComputeStringHash(string s)
	{
		uint num;
		if (s != null)
		{
			num = 2166136261U;
			for (int i = 0; i < s.Length; i++)
			{
				num = ((uint)s[i] ^ num) * 16777619U;
			}
		}
		return num;
	}

	// Token: 0x040009DA RID: 2522 RVA: 0x000AAA9C File Offset: 0x000A8C9C
	// Note: this field is marked with 'hasfieldrva' and has an initial value of '-8511746012302509385'.
	internal static readonly long 1B960802B155541DF3837ADE50790DA7E91762D14B8E011FA8223424FF75ACDB;

	// Token: 0x040009DB RID: 2523 RVA: 0x000AAAA4 File Offset: 0x000A8CA4
	// Note: this field is marked with 'hasfieldrva'.
	internal static readonly <1f387653-0844-4399-b8db-490e5065ff6f><PrivateImplementationDetails>.__StaticArrayInitTypeSize=1790 2EF0065A03764C27AE8D5DC3002E10F0426E43BDFA7D8ECFFF633E45DD32376B;

	// Token: 0x040009DC RID: 2524 RVA: 0x000AB1A2 File Offset: 0x000A93A2
	// Note: this field is marked with 'hasfieldrva'.
	internal static readonly <1f387653-0844-4399-b8db-490e5065ff6f><PrivateImplementationDetails>.__StaticArrayInitTypeSize=160 933598639CBAA1DE502F80D2FD1DB78F13C8D7BB64A5FDC1BC73AC0B5CE4F5CA;

	// Token: 0x040009DD RID: 2525 RVA: 0x000AB242 File Offset: 0x000A9442
	// Note: this field is marked with 'hasfieldrva' and has an initial value of '4182389475095035824'.
	internal static readonly long 971150DD73DC318E68A98CCE9B91AC7DEA2D43C562B4F5A9A2F4272C7E29477E;

	// Token: 0x040009DE RID: 2526 RVA: 0x000AB24A File Offset: 0x000A944A
	// Note: this field is marked with 'hasfieldrva'.
	internal static readonly <1f387653-0844-4399-b8db-490e5065ff6f><PrivateImplementationDetails>.__StaticArrayInitTypeSize=128 BFDF5E72651B4EC588BD5FC6A9F17E9E0972248146BBACC10478F48D72F29B81;

	// Token: 0x0200030E RID: 782
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 128)]
	private struct __StaticArrayInitTypeSize=128
	{
	}

	// Token: 0x0200030F RID: 783
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 160)]
	private struct __StaticArrayInitTypeSize=160
	{
	}

	// Token: 0x02000310 RID: 784
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1790)]
	private struct __StaticArrayInitTypeSize=1790
	{
	}
}
