using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection.Emit
{
	// Token: 0x0200034E RID: 846
	[StructLayout(LayoutKind.Sequential)]
	internal class ArrayType : SymbolType
	{
		// Token: 0x060025AB RID: 9643 RVA: 0x00087F12 File Offset: 0x00086112
		internal ArrayType(Type elementType, int rank)
			: base(elementType)
		{
			this.rank = rank;
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x00087F22 File Offset: 0x00086122
		internal int GetEffectiveRank()
		{
			return this.rank;
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x00087F2C File Offset: 0x0008612C
		internal override Type InternalResolve()
		{
			Type type = this.m_baseType.InternalResolve();
			if (this.rank == 0)
			{
				return type.MakeArrayType();
			}
			return type.MakeArrayType(this.rank);
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x00087F60 File Offset: 0x00086160
		internal override Type RuntimeResolve()
		{
			Type type = this.m_baseType.RuntimeResolve();
			if (this.rank == 0)
			{
				return type.MakeArrayType();
			}
			return type.MakeArrayType(this.rank);
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x00003B29 File Offset: 0x00001D29
		protected override bool IsArrayImpl()
		{
			return true;
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x00087F94 File Offset: 0x00086194
		public override int GetArrayRank()
		{
			if (this.rank != 0)
			{
				return this.rank;
			}
			return 1;
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x00087FA8 File Offset: 0x000861A8
		internal override string FormatName(string elementName)
		{
			if (elementName == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(elementName);
			stringBuilder.Append("[");
			for (int i = 1; i < this.rank; i++)
			{
				stringBuilder.Append(",");
			}
			if (this.rank == 1)
			{
				stringBuilder.Append("*");
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040013E1 RID: 5089
		private int rank;
	}
}
