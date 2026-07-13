using System;

namespace System.Collections
{
	// Token: 0x020009ED RID: 2541
	[Serializable]
	internal class StructuralComparer : IComparer
	{
		// Token: 0x06005E02 RID: 24066 RVA: 0x00136738 File Offset: 0x00134938
		public int Compare(object x, object y)
		{
			if (x == null)
			{
				if (y != null)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (y == null)
				{
					return 1;
				}
				IStructuralComparable structuralComparable = x as IStructuralComparable;
				if (structuralComparable != null)
				{
					return structuralComparable.CompareTo(y, this);
				}
				return Comparer.Default.Compare(x, y);
			}
		}
	}
}
