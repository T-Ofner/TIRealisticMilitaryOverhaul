using System;
using System.Runtime.InteropServices;

namespace System.Collections
{
	// Token: 0x020009D0 RID: 2512
	[ComVisible(true)]
	[Guid("496B0ABF-CDEE-11d3-88E8-00902754C43A")]
	public interface IEnumerator
	{
		// Token: 0x06005CFD RID: 23805
		bool MoveNext();

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06005CFE RID: 23806
		object Current { get; }

		// Token: 0x06005CFF RID: 23807
		void Reset();
	}
}
