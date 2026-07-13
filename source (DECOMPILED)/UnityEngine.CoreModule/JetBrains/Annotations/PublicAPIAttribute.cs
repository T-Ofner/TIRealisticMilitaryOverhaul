using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000B1 RID: 177
	[AttributeUsage(AttributeTargets.All, Inherited = false)]
	[MeansImplicitUse(ImplicitUseTargetFlags.WithMembers)]
	public sealed class PublicAPIAttribute : Attribute
	{
		// Token: 0x060002F5 RID: 757 RVA: 0x00002059 File Offset: 0x00000259
		public PublicAPIAttribute()
		{
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000577A File Offset: 0x0000397A
		public PublicAPIAttribute([NotNull] string comment)
		{
			this.Comment = comment;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000578B File Offset: 0x0000398B
		[CanBeNull]
		public string Comment { get; }
	}
}
