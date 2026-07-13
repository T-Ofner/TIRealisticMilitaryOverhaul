using System;
using System.Collections.Generic;

namespace UnityEngine.Assertions.Comparers
{
	// Token: 0x02000441 RID: 1089
	public class FloatComparer : IEqualityComparer<float>
	{
		// Token: 0x06002560 RID: 9568 RVA: 0x0003E686 File Offset: 0x0003C886
		public FloatComparer()
			: this(1E-05f, false)
		{
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x0003E696 File Offset: 0x0003C896
		public FloatComparer(bool relative)
			: this(1E-05f, relative)
		{
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x0003E6A6 File Offset: 0x0003C8A6
		public FloatComparer(float error)
			: this(error, false)
		{
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x0003E6B2 File Offset: 0x0003C8B2
		public FloatComparer(float error, bool relative)
		{
			this.m_Error = error;
			this.m_Relative = relative;
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0003E6CC File Offset: 0x0003C8CC
		public bool Equals(float a, float b)
		{
			return this.m_Relative ? FloatComparer.AreEqualRelative(a, b, this.m_Error) : FloatComparer.AreEqual(a, b, this.m_Error);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x0003E704 File Offset: 0x0003C904
		public int GetHashCode(float obj)
		{
			return base.GetHashCode();
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x0003E71C File Offset: 0x0003C91C
		public static bool AreEqual(float expected, float actual, float error)
		{
			return Math.Abs(actual - expected) <= error;
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x0003E73C File Offset: 0x0003C93C
		public static bool AreEqualRelative(float expected, float actual, float error)
		{
			bool flag = expected == actual;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				float num = Math.Abs(expected);
				float num2 = Math.Abs(actual);
				float num3 = Math.Abs((actual - expected) / ((num > num2) ? num : num2));
				flag2 = num3 <= error;
			}
			return flag2;
		}

		// Token: 0x04000E63 RID: 3683
		private readonly float m_Error;

		// Token: 0x04000E64 RID: 3684
		private readonly bool m_Relative;

		// Token: 0x04000E65 RID: 3685
		public static readonly FloatComparer s_ComparerWithDefaultTolerance = new FloatComparer(1E-05f);

		// Token: 0x04000E66 RID: 3686
		public const float kEpsilon = 1E-05f;
	}
}
