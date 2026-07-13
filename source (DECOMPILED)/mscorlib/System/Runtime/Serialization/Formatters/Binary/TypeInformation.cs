using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000737 RID: 1847
	internal sealed class TypeInformation
	{
		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06004C7D RID: 19581 RVA: 0x00111972 File Offset: 0x0010FB72
		internal string FullTypeName
		{
			get
			{
				return this.fullTypeName;
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06004C7E RID: 19582 RVA: 0x0011197A File Offset: 0x0010FB7A
		internal string AssemblyString
		{
			get
			{
				return this.assemblyString;
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06004C7F RID: 19583 RVA: 0x00111982 File Offset: 0x0010FB82
		internal bool HasTypeForwardedFrom
		{
			get
			{
				return this.hasTypeForwardedFrom;
			}
		}

		// Token: 0x06004C80 RID: 19584 RVA: 0x0011198A File Offset: 0x0010FB8A
		internal TypeInformation(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom)
		{
			this.fullTypeName = fullTypeName;
			this.assemblyString = assemblyString;
			this.hasTypeForwardedFrom = hasTypeForwardedFrom;
		}

		// Token: 0x040028DD RID: 10461
		private string fullTypeName;

		// Token: 0x040028DE RID: 10462
		private string assemblyString;

		// Token: 0x040028DF RID: 10463
		private bool hasTypeForwardedFrom;
	}
}
