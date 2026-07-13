using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020006E1 RID: 1761
	internal class TypeLoadExceptionHolder
	{
		// Token: 0x06004A82 RID: 19074 RVA: 0x0010B05F File Offset: 0x0010925F
		internal TypeLoadExceptionHolder(string typeName)
		{
			this.m_typeName = typeName;
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06004A83 RID: 19075 RVA: 0x0010B06E File Offset: 0x0010926E
		internal string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x040026F7 RID: 9975
		private string m_typeName;
	}
}
