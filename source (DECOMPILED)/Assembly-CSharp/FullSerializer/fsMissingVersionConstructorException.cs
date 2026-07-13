using System;

namespace FullSerializer
{
	// Token: 0x02000460 RID: 1120
	public sealed class fsMissingVersionConstructorException : Exception
	{
		// Token: 0x060017A9 RID: 6057 RVA: 0x0007AA71 File Offset: 0x00078C71
		public fsMissingVersionConstructorException(Type versionedType, Type constructorType)
			: base(((versionedType != null) ? versionedType.ToString() : null) + " is missing a constructor for previous model type " + ((constructorType != null) ? constructorType.ToString() : null))
		{
		}
	}
}
