using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000795 RID: 1941
	[ComVisible(true)]
	public abstract class BaseChannelWithProperties : BaseChannelObjectWithProperties
	{
		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06004F83 RID: 20355 RVA: 0x0011DFDA File Offset: 0x0011C1DA
		public override IDictionary Properties
		{
			get
			{
				if (this.SinksWithProperties == null || this.SinksWithProperties.Properties == null)
				{
					return base.Properties;
				}
				return new AggregateDictionary(new IDictionary[]
				{
					base.Properties,
					this.SinksWithProperties.Properties
				});
			}
		}

		// Token: 0x04002A47 RID: 10823
		protected IChannelSinkBase SinksWithProperties;
	}
}
