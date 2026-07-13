using System;

namespace Mono.Cecil
{
	// Token: 0x02000217 RID: 535
	internal abstract class EventReference : MemberReference
	{
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00027A91 File Offset: 0x00025C91
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00027A99 File Offset: 0x00025C99
		public TypeReference EventType
		{
			get
			{
				return this.event_type;
			}
			set
			{
				this.event_type = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00027AA2 File Offset: 0x00025CA2
		public override string FullName
		{
			get
			{
				return this.event_type.FullName + " " + base.MemberFullName();
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00027ABF File Offset: 0x00025CBF
		protected EventReference(string name, TypeReference eventType)
			: base(name)
		{
			Mixin.CheckType(eventType, Mixin.Argument.eventType);
			this.event_type = eventType;
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00027AD7 File Offset: 0x00025CD7
		protected override IMemberDefinition ResolveDefinition()
		{
			return this.Resolve();
		}

		// Token: 0x06000B20 RID: 2848
		public new abstract EventDefinition Resolve();

		// Token: 0x0400031C RID: 796
		private TypeReference event_type;
	}
}
