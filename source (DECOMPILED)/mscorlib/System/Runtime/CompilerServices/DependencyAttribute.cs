using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000865 RID: 2149
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Serializable]
	public sealed class DependencyAttribute : Attribute
	{
		// Token: 0x06005442 RID: 21570 RVA: 0x001275EC File Offset: 0x001257EC
		public DependencyAttribute(string dependentAssemblyArgument, LoadHint loadHintArgument)
		{
			this.dependentAssembly = dependentAssemblyArgument;
			this.loadHint = loadHintArgument;
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06005443 RID: 21571 RVA: 0x00127602 File Offset: 0x00125802
		public string DependentAssembly
		{
			get
			{
				return this.dependentAssembly;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06005444 RID: 21572 RVA: 0x0012760A File Offset: 0x0012580A
		public LoadHint LoadHint
		{
			get
			{
				return this.loadHint;
			}
		}

		// Token: 0x04002BBB RID: 11195
		private string dependentAssembly;

		// Token: 0x04002BBC RID: 11196
		private LoadHint loadHint;
	}
}
