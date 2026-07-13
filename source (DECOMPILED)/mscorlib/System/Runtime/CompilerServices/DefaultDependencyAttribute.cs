using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000864 RID: 2148
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class DefaultDependencyAttribute : Attribute
	{
		// Token: 0x06005440 RID: 21568 RVA: 0x001275D5 File Offset: 0x001257D5
		public DefaultDependencyAttribute(LoadHint loadHintArgument)
		{
			this.loadHint = loadHintArgument;
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06005441 RID: 21569 RVA: 0x001275E4 File Offset: 0x001257E4
		public LoadHint LoadHint
		{
			get
			{
				return this.loadHint;
			}
		}

		// Token: 0x04002BBA RID: 11194
		private LoadHint loadHint;
	}
}
