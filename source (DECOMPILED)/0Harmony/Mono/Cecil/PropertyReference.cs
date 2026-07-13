using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000272 RID: 626
	internal abstract class PropertyReference : MemberReference
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0002EE01 File Offset: 0x0002D001
		// (set) Token: 0x06000F47 RID: 3911 RVA: 0x0002EE09 File Offset: 0x0002D009
		public TypeReference PropertyType
		{
			get
			{
				return this.property_type;
			}
			set
			{
				this.property_type = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000F48 RID: 3912
		public abstract Collection<ParameterDefinition> Parameters { get; }

		// Token: 0x06000F49 RID: 3913 RVA: 0x0002EE12 File Offset: 0x0002D012
		internal PropertyReference(string name, TypeReference propertyType)
			: base(name)
		{
			Mixin.CheckType(propertyType, Mixin.Argument.propertyType);
			this.property_type = propertyType;
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x0002EE2A File Offset: 0x0002D02A
		protected override IMemberDefinition ResolveDefinition()
		{
			return this.Resolve();
		}

		// Token: 0x06000F4B RID: 3915
		public new abstract PropertyDefinition Resolve();

		// Token: 0x040004DB RID: 1243
		private TypeReference property_type;
	}
}
