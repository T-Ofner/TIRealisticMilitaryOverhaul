using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007B8 RID: 1976
	[ComVisible(true)]
	public class SinkProviderData
	{
		// Token: 0x0600500F RID: 20495 RVA: 0x0011F33C File Offset: 0x0011D53C
		public SinkProviderData(string name)
		{
			this.sinkName = name;
			this.children = new ArrayList();
			this.properties = new Hashtable();
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06005010 RID: 20496 RVA: 0x0011F361 File Offset: 0x0011D561
		public IList Children
		{
			get
			{
				return this.children;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06005011 RID: 20497 RVA: 0x0011F369 File Offset: 0x0011D569
		public string Name
		{
			get
			{
				return this.sinkName;
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06005012 RID: 20498 RVA: 0x0011F371 File Offset: 0x0011D571
		public IDictionary Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04002A67 RID: 10855
		private string sinkName;

		// Token: 0x04002A68 RID: 10856
		private ArrayList children;

		// Token: 0x04002A69 RID: 10857
		private Hashtable properties;
	}
}
