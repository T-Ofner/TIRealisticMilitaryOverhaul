using System;

namespace Mono.Cecil
{
	// Token: 0x02000246 RID: 582
	internal interface IAssemblyResolver : IDisposable
	{
		// Token: 0x06000CCE RID: 3278
		AssemblyDefinition Resolve(AssemblyNameReference name);

		// Token: 0x06000CCF RID: 3279
		AssemblyDefinition Resolve(AssemblyNameReference name, ReaderParameters parameters);
	}
}
