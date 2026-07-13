using System;

namespace System.Runtime
{
	// Token: 0x020006B3 RID: 1715
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	public sealed class AssemblyTargetedPatchBandAttribute : Attribute
	{
		// Token: 0x06004962 RID: 18786 RVA: 0x00107CBC File Offset: 0x00105EBC
		public AssemblyTargetedPatchBandAttribute(string targetedPatchBand)
		{
			this.m_targetedPatchBand = targetedPatchBand;
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06004963 RID: 18787 RVA: 0x00107CCB File Offset: 0x00105ECB
		public string TargetedPatchBand
		{
			get
			{
				return this.m_targetedPatchBand;
			}
		}

		// Token: 0x04002673 RID: 9843
		private string m_targetedPatchBand;
	}
}
