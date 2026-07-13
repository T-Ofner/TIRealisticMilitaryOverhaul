using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D1 RID: 1745
	[ComVisible(true)]
	public interface IFormatter
	{
		// Token: 0x060049EF RID: 18927
		object Deserialize(Stream serializationStream);

		// Token: 0x060049F0 RID: 18928
		void Serialize(Stream serializationStream, object graph);

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x060049F1 RID: 18929
		// (set) Token: 0x060049F2 RID: 18930
		ISurrogateSelector SurrogateSelector { get; set; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x060049F3 RID: 18931
		// (set) Token: 0x060049F4 RID: 18932
		SerializationBinder Binder { get; set; }

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x060049F5 RID: 18933
		// (set) Token: 0x060049F6 RID: 18934
		StreamingContext Context { get; set; }
	}
}
