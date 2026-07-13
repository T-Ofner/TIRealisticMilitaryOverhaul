using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000B6 RID: 182
	[AttributeUsage(AttributeTargets.Parameter)]
	public sealed class PathReferenceAttribute : Attribute
	{
		// Token: 0x060002FE RID: 766 RVA: 0x00002059 File Offset: 0x00000259
		public PathReferenceAttribute()
		{
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000057AC File Offset: 0x000039AC
		public PathReferenceAttribute([NotNull] [PathReference] string basePath)
		{
			this.BasePath = basePath;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000300 RID: 768 RVA: 0x000057BD File Offset: 0x000039BD
		[CanBeNull]
		public string BasePath { get; }
	}
}
