using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006E5 RID: 1765
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public sealed class OptionalFieldAttribute : Attribute
	{
		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06004A95 RID: 19093 RVA: 0x0010B3C7 File Offset: 0x001095C7
		// (set) Token: 0x06004A96 RID: 19094 RVA: 0x0010B3CF File Offset: 0x001095CF
		public int VersionAdded
		{
			get
			{
				return this.versionAdded;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentException(Environment.GetResourceString("Version value must be positive."));
				}
				this.versionAdded = value;
			}
		}

		// Token: 0x04002700 RID: 9984
		private int versionAdded = 1;
	}
}
