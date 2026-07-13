using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x020006FD RID: 1789
	[ComVisible(true)]
	public interface ISoapMessage
	{
		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06004B21 RID: 19233
		// (set) Token: 0x06004B22 RID: 19234
		string[] ParamNames { get; set; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06004B23 RID: 19235
		// (set) Token: 0x06004B24 RID: 19236
		object[] ParamValues { get; set; }

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06004B25 RID: 19237
		// (set) Token: 0x06004B26 RID: 19238
		Type[] ParamTypes { get; set; }

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06004B27 RID: 19239
		// (set) Token: 0x06004B28 RID: 19240
		string MethodName { get; set; }

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06004B29 RID: 19241
		// (set) Token: 0x06004B2A RID: 19242
		string XmlNameSpace { get; set; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06004B2B RID: 19243
		// (set) Token: 0x06004B2C RID: 19244
		Header[] Headers { get; set; }
	}
}
