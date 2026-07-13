using System;
using System.Text;

namespace System
{
	// Token: 0x02000248 RID: 584
	internal class ArraySpec : ModifierSpec
	{
		// Token: 0x06001B55 RID: 6997 RVA: 0x00067424 File Offset: 0x00065624
		internal ArraySpec(int dimensions, bool bound)
		{
			this.dimensions = dimensions;
			this.bound = bound;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x0006743A File Offset: 0x0006563A
		public Type Resolve(Type type)
		{
			if (this.bound)
			{
				return type.MakeArrayType(1);
			}
			if (this.dimensions == 1)
			{
				return type.MakeArrayType();
			}
			return type.MakeArrayType(this.dimensions);
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x00067468 File Offset: 0x00065668
		public StringBuilder Append(StringBuilder sb)
		{
			if (this.bound)
			{
				return sb.Append("[*]");
			}
			return sb.Append('[').Append(',', this.dimensions - 1).Append(']');
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x0006749C File Offset: 0x0006569C
		public override string ToString()
		{
			return this.Append(new StringBuilder()).ToString();
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06001B59 RID: 7001 RVA: 0x000674AE File Offset: 0x000656AE
		public int Rank
		{
			get
			{
				return this.dimensions;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x000674B6 File Offset: 0x000656B6
		public bool IsBound
		{
			get
			{
				return this.bound;
			}
		}

		// Token: 0x04000F5B RID: 3931
		private int dimensions;

		// Token: 0x04000F5C RID: 3932
		private bool bound;
	}
}
