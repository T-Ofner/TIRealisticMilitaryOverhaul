using System;

namespace System.Collections
{
	// Token: 0x020009EB RID: 2539
	public static class StructuralComparisons
	{
		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06005DFD RID: 24061 RVA: 0x00136684 File Offset: 0x00134884
		public static IComparer StructuralComparer
		{
			get
			{
				IComparer comparer = StructuralComparisons.s_StructuralComparer;
				if (comparer == null)
				{
					comparer = new StructuralComparer();
					StructuralComparisons.s_StructuralComparer = comparer;
				}
				return comparer;
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06005DFE RID: 24062 RVA: 0x001366AC File Offset: 0x001348AC
		public static IEqualityComparer StructuralEqualityComparer
		{
			get
			{
				IEqualityComparer equalityComparer = StructuralComparisons.s_StructuralEqualityComparer;
				if (equalityComparer == null)
				{
					equalityComparer = new StructuralEqualityComparer();
					StructuralComparisons.s_StructuralEqualityComparer = equalityComparer;
				}
				return equalityComparer;
			}
		}

		// Token: 0x04002FB5 RID: 12213
		private static volatile IComparer s_StructuralComparer;

		// Token: 0x04002FB6 RID: 12214
		private static volatile IEqualityComparer s_StructuralEqualityComparer;
	}
}
