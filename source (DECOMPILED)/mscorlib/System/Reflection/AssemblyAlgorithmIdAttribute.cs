using System;
using System.Configuration.Assemblies;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002CF RID: 719
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyAlgorithmIdAttribute : Attribute
	{
		// Token: 0x0600203F RID: 8255 RVA: 0x0007E252 File Offset: 0x0007C452
		public AssemblyAlgorithmIdAttribute(AssemblyHashAlgorithm algorithmId)
		{
			this.m_algId = (uint)algorithmId;
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x0007E252 File Offset: 0x0007C452
		[CLSCompliant(false)]
		public AssemblyAlgorithmIdAttribute(uint algorithmId)
		{
			this.m_algId = algorithmId;
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x0007E261 File Offset: 0x0007C461
		[CLSCompliant(false)]
		public uint AlgorithmId
		{
			get
			{
				return this.m_algId;
			}
		}

		// Token: 0x04001172 RID: 4466
		private uint m_algId;
	}
}
