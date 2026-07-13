using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200087A RID: 2170
	[AttributeUsage(AttributeTargets.Property, Inherited = true)]
	[ComVisible(true)]
	[Serializable]
	public sealed class IndexerNameAttribute : Attribute
	{
		// Token: 0x06005463 RID: 21603 RVA: 0x00002180 File Offset: 0x00000380
		public IndexerNameAttribute(string indexerName)
		{
		}
	}
}
