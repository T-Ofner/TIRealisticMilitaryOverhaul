using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D0 RID: 1744
	[ComVisible(true)]
	public interface IDeserializationCallback
	{
		// Token: 0x060049EE RID: 18926
		void OnDeserialization(object sender);
	}
}
