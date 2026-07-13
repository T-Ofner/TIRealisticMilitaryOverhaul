using System;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200086B RID: 2155
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Method)]
	[Serializable]
	public class CompilationRelaxationsAttribute : Attribute
	{
		// Token: 0x06005449 RID: 21577 RVA: 0x00127612 File Offset: 0x00125812
		public CompilationRelaxationsAttribute(int relaxations)
		{
			this.m_relaxations = relaxations;
		}

		// Token: 0x0600544A RID: 21578 RVA: 0x00127612 File Offset: 0x00125812
		public CompilationRelaxationsAttribute(CompilationRelaxations relaxations)
		{
			this.m_relaxations = (int)relaxations;
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x0600544B RID: 21579 RVA: 0x00127621 File Offset: 0x00125821
		public int CompilationRelaxations
		{
			get
			{
				return this.m_relaxations;
			}
		}

		// Token: 0x04002BBF RID: 11199
		private int m_relaxations;
	}
}
