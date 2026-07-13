using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000893 RID: 2195
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	internal sealed class TypeDependencyAttribute : Attribute
	{
		// Token: 0x06005477 RID: 21623 RVA: 0x001279F8 File Offset: 0x00125BF8
		public TypeDependencyAttribute(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this.typeName = typeName;
		}

		// Token: 0x04002BD7 RID: 11223
		private string typeName;
	}
}
