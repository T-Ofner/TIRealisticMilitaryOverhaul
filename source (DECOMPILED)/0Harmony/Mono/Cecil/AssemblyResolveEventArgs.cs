using System;

namespace Mono.Cecil
{
	// Token: 0x02000209 RID: 521
	internal sealed class AssemblyResolveEventArgs : EventArgs
	{
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x000268BE File Offset: 0x00024ABE
		public AssemblyNameReference AssemblyReference
		{
			get
			{
				return this.reference;
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000268C6 File Offset: 0x00024AC6
		public AssemblyResolveEventArgs(AssemblyNameReference reference)
		{
			this.reference = reference;
		}

		// Token: 0x040002F6 RID: 758
		private readonly AssemblyNameReference reference;
	}
}
