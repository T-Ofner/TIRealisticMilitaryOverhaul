using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000A6 RID: 166
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = true)]
	public sealed class ValueProviderAttribute : Attribute
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0000563F File Offset: 0x0000383F
		public ValueProviderAttribute([NotNull] string name)
		{
			this.Name = name;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00005650 File Offset: 0x00003850
		[NotNull]
		public string Name { get; }
	}
}
