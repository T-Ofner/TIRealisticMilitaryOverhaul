using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020008D5 RID: 2261
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	internal sealed class IgnoresAccessChecksToAttribute : Attribute
	{
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002EFF RID: 12031 RVA: 0x000A2879 File Offset: 0x000A0A79
		public string AssemblyName { get; }

		// Token: 0x06002F00 RID: 12032 RVA: 0x000A2881 File Offset: 0x000A0A81
		public IgnoresAccessChecksToAttribute(string assemblyName)
		{
			this.AssemblyName = assemblyName;
		}
	}
}
