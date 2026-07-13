using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000877 RID: 2167
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public sealed class FixedBufferAttribute : Attribute
	{
		// Token: 0x0600545D RID: 21597 RVA: 0x00127938 File Offset: 0x00125B38
		public FixedBufferAttribute(Type elementType, int length)
		{
			this.elementType = elementType;
			this.length = length;
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x0600545E RID: 21598 RVA: 0x0012794E File Offset: 0x00125B4E
		public Type ElementType
		{
			get
			{
				return this.elementType;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x0600545F RID: 21599 RVA: 0x00127956 File Offset: 0x00125B56
		public int Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x04002BC2 RID: 11202
		private Type elementType;

		// Token: 0x04002BC3 RID: 11203
		private int length;
	}
}
