using System;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008A2 RID: 2210
	[ComVisible(true)]
	[Serializable]
	public struct ArrayWithOffset
	{
		// Token: 0x060054CF RID: 21711 RVA: 0x00128562 File Offset: 0x00126762
		[SecuritySafeCritical]
		public ArrayWithOffset(object array, int offset)
		{
			this.m_array = array;
			this.m_offset = offset;
			this.m_count = 0;
			this.m_count = this.CalculateCount();
		}

		// Token: 0x060054D0 RID: 21712 RVA: 0x00128585 File Offset: 0x00126785
		public object GetArray()
		{
			return this.m_array;
		}

		// Token: 0x060054D1 RID: 21713 RVA: 0x0012858D File Offset: 0x0012678D
		public int GetOffset()
		{
			return this.m_offset;
		}

		// Token: 0x060054D2 RID: 21714 RVA: 0x00128595 File Offset: 0x00126795
		public override int GetHashCode()
		{
			return this.m_count + this.m_offset;
		}

		// Token: 0x060054D3 RID: 21715 RVA: 0x001285A4 File Offset: 0x001267A4
		public override bool Equals(object obj)
		{
			return obj is ArrayWithOffset && this.Equals((ArrayWithOffset)obj);
		}

		// Token: 0x060054D4 RID: 21716 RVA: 0x001285BC File Offset: 0x001267BC
		public bool Equals(ArrayWithOffset obj)
		{
			return obj.m_array == this.m_array && obj.m_offset == this.m_offset && obj.m_count == this.m_count;
		}

		// Token: 0x060054D5 RID: 21717 RVA: 0x001285EA File Offset: 0x001267EA
		public static bool operator ==(ArrayWithOffset a, ArrayWithOffset b)
		{
			return a.Equals(b);
		}

		// Token: 0x060054D6 RID: 21718 RVA: 0x001285F4 File Offset: 0x001267F4
		public static bool operator !=(ArrayWithOffset a, ArrayWithOffset b)
		{
			return !(a == b);
		}

		// Token: 0x060054D7 RID: 21719 RVA: 0x00128600 File Offset: 0x00126800
		private int CalculateCount()
		{
			Array array = this.m_array as Array;
			if (array == null)
			{
				throw new ArgumentException();
			}
			return array.Rank * array.Length - this.m_offset;
		}

		// Token: 0x04002BEE RID: 11246
		private object m_array;

		// Token: 0x04002BEF RID: 11247
		private int m_offset;

		// Token: 0x04002BF0 RID: 11248
		private int m_count;
	}
}
