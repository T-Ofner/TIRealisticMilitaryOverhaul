using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009CF RID: 2511
	[ComVisible(true)]
	[Guid("496B0ABE-CDEE-11d3-88E8-00902754C43A")]
	public interface IEnumerable
	{
		// Token: 0x06005CFC RID: 23804
		[DispId(-4)]
		IEnumerator GetEnumerator();
	}
}
