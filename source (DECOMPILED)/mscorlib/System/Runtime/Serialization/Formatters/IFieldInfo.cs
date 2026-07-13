using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x020006FC RID: 1788
	[ComVisible(true)]
	public interface IFieldInfo
	{
		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06004B1D RID: 19229
		// (set) Token: 0x06004B1E RID: 19230
		string[] FieldNames
		{
			[SecurityCritical]
			get;
			[SecurityCritical]
			set;
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06004B1F RID: 19231
		// (set) Token: 0x06004B20 RID: 19232
		Type[] FieldTypes
		{
			[SecurityCritical]
			get;
			[SecurityCritical]
			set;
		}
	}
}
