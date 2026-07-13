using System;

namespace FullSerializer
{
	// Token: 0x02000461 RID: 1121
	public sealed class fsDuplicateVersionNameException : Exception
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x0007AAA0 File Offset: 0x00078CA0
		public fsDuplicateVersionNameException(Type typeA, Type typeB, string version)
			: base(string.Concat(new string[]
			{
				(typeA != null) ? typeA.ToString() : null,
				" and ",
				(typeB != null) ? typeB.ToString() : null,
				" have the same version string (",
				version,
				"); please change one of them."
			}))
		{
		}
	}
}
