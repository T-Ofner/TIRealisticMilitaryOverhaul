using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002D0 RID: 720
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	public sealed class AssemblyFlagsAttribute : Attribute
	{
		// Token: 0x06002042 RID: 8258 RVA: 0x0007E269 File Offset: 0x0007C469
		[Obsolete("This constructor has been deprecated. Please use AssemblyFlagsAttribute(AssemblyNameFlags) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		[CLSCompliant(false)]
		public AssemblyFlagsAttribute(uint flags)
		{
			this.m_flags = (AssemblyNameFlags)flags;
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x0007E278 File Offset: 0x0007C478
		[CLSCompliant(false)]
		[Obsolete("This property has been deprecated. Please use AssemblyFlags instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public uint Flags
		{
			get
			{
				return (uint)this.m_flags;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x0007E278 File Offset: 0x0007C478
		public int AssemblyFlags
		{
			get
			{
				return (int)this.m_flags;
			}
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x0007E269 File Offset: 0x0007C469
		[Obsolete("This constructor has been deprecated. Please use AssemblyFlagsAttribute(AssemblyNameFlags) instead. http://go.microsoft.com/fwlink/?linkid=14202")]
		public AssemblyFlagsAttribute(int assemblyFlags)
		{
			this.m_flags = (AssemblyNameFlags)assemblyFlags;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x0007E269 File Offset: 0x0007C469
		public AssemblyFlagsAttribute(AssemblyNameFlags assemblyFlags)
		{
			this.m_flags = assemblyFlags;
		}

		// Token: 0x04001173 RID: 4467
		private AssemblyNameFlags m_flags;
	}
}
