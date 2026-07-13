using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200085E RID: 2142
	[AttributeUsage(AttributeTargets.Field)]
	[ComVisible(true)]
	public sealed class AccessedThroughPropertyAttribute : Attribute
	{
		// Token: 0x0600543A RID: 21562 RVA: 0x001275BE File Offset: 0x001257BE
		public AccessedThroughPropertyAttribute(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x0600543B RID: 21563 RVA: 0x001275CD File Offset: 0x001257CD
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x04002BB5 RID: 11189
		private readonly string propertyName;
	}
}
