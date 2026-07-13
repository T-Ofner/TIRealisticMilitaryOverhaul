using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000AD RID: 173
	[AttributeUsage(AttributeTargets.All, Inherited = false)]
	public sealed class UsedImplicitlyAttribute : Attribute
	{
		// Token: 0x060002E9 RID: 745 RVA: 0x000056E2 File Offset: 0x000038E2
		public UsedImplicitlyAttribute()
			: this(ImplicitUseKindFlags.Default, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x000056EE File Offset: 0x000038EE
		public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags)
			: this(useKindFlags, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000056FA File Offset: 0x000038FA
		public UsedImplicitlyAttribute(ImplicitUseTargetFlags targetFlags)
			: this(ImplicitUseKindFlags.Default, targetFlags)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00005706 File Offset: 0x00003906
		public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
		{
			this.UseKindFlags = useKindFlags;
			this.TargetFlags = targetFlags;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000571E File Offset: 0x0000391E
		public ImplicitUseKindFlags UseKindFlags { get; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00005726 File Offset: 0x00003926
		public ImplicitUseTargetFlags TargetFlags { get; }
	}
}
