using System;
using System.Diagnostics;

namespace Zenject
{
	// Token: 0x020000A0 RID: 160
	[DebuggerStepThrough]
	public class TypeValuePair
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x00009C9C File Offset: 0x00007E9C
		public TypeValuePair(Type type, object value)
		{
			this.Type = type;
			this.Value = value;
		}

		// Token: 0x04000085 RID: 133
		public Type Type;

		// Token: 0x04000086 RID: 134
		public object Value;
	}
}
