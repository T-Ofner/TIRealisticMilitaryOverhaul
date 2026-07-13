using System;
using System.Collections;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000735 RID: 1845
	internal sealed class SerObjectInfoInit
	{
		// Token: 0x040028D4 RID: 10452
		internal Hashtable seenBeforeTable = new Hashtable();

		// Token: 0x040028D5 RID: 10453
		internal int objectInfoIdCount = 1;

		// Token: 0x040028D6 RID: 10454
		internal SerStack oiPool = new SerStack("SerObjectInfo Pool");
	}
}
