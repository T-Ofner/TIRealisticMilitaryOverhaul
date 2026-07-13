using System;
using System.Collections.Generic;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000295 RID: 661
	internal sealed class TypeDefinitionProjection
	{
		// Token: 0x06001090 RID: 4240 RVA: 0x0003205D File Offset: 0x0003025D
		public TypeDefinitionProjection(TypeDefinition type, TypeDefinitionTreatment treatment, Collection<MethodDefinition> redirectedMethods, Collection<KeyValuePair<InterfaceImplementation, InterfaceImplementation>> redirectedInterfaces)
		{
			this.Attributes = type.Attributes;
			this.Name = type.Name;
			this.Treatment = treatment;
			this.RedirectedMethods = redirectedMethods;
			this.RedirectedInterfaces = redirectedInterfaces;
		}

		// Token: 0x040005CB RID: 1483
		public readonly TypeAttributes Attributes;

		// Token: 0x040005CC RID: 1484
		public readonly string Name;

		// Token: 0x040005CD RID: 1485
		public readonly TypeDefinitionTreatment Treatment;

		// Token: 0x040005CE RID: 1486
		public readonly Collection<MethodDefinition> RedirectedMethods;

		// Token: 0x040005CF RID: 1487
		public readonly Collection<KeyValuePair<InterfaceImplementation, InterfaceImplementation>> RedirectedInterfaces;
	}
}
