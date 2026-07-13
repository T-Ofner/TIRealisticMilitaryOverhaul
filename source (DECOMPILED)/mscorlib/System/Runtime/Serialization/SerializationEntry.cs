using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F0 RID: 1776
	[ComVisible(true)]
	public struct SerializationEntry
	{
		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06004AF7 RID: 19191 RVA: 0x0010C452 File Offset: 0x0010A652
		public object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06004AF8 RID: 19192 RVA: 0x0010C45A File Offset: 0x0010A65A
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06004AF9 RID: 19193 RVA: 0x0010C462 File Offset: 0x0010A662
		public Type ObjectType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x06004AFA RID: 19194 RVA: 0x0010C46A File Offset: 0x0010A66A
		internal SerializationEntry(string entryName, object entryValue, Type entryType)
		{
			this.m_value = entryValue;
			this.m_name = entryName;
			this.m_type = entryType;
		}

		// Token: 0x0400271A RID: 10010
		private Type m_type;

		// Token: 0x0400271B RID: 10011
		private object m_value;

		// Token: 0x0400271C RID: 10012
		private string m_name;
	}
}
