using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000AE RID: 174
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter | AttributeTargets.GenericParameter)]
	public sealed class MeansImplicitUseAttribute : Attribute
	{
		// Token: 0x060002EF RID: 751 RVA: 0x0000572E File Offset: 0x0000392E
		public MeansImplicitUseAttribute()
			: this(ImplicitUseKindFlags.Default, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000573A File Offset: 0x0000393A
		public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags)
			: this(useKindFlags, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00005746 File Offset: 0x00003946
		public MeansImplicitUseAttribute(ImplicitUseTargetFlags targetFlags)
			: this(ImplicitUseKindFlags.Default, targetFlags)
		{
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00005752 File Offset: 0x00003952
		public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
		{
			this.UseKindFlags = useKindFlags;
			this.TargetFlags = targetFlags;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000576A File Offset: 0x0000396A
		[UsedImplicitly]
		public ImplicitUseKindFlags UseKindFlags { get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00005772 File Offset: 0x00003972
		[UsedImplicitly]
		public ImplicitUseTargetFlags TargetFlags { get; }
	}
}
