using System;
using System.Collections.Generic;
using System.Linq;

namespace Mono.Cecil.Rocks
{
	// Token: 0x02000438 RID: 1080
	internal static class ModuleDefinitionRocks
	{
		// Token: 0x06001705 RID: 5893 RVA: 0x0004977E File Offset: 0x0004797E
		public static IEnumerable<TypeDefinition> GetAllTypes(this ModuleDefinition self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			return self.Types.SelectMany<TypeDefinition, TypeDefinition>(Functional.Y<TypeDefinition, IEnumerable<TypeDefinition>>((Func<TypeDefinition, IEnumerable<TypeDefinition>> f) => (TypeDefinition type) => type.NestedTypes.SelectMany<TypeDefinition, TypeDefinition>(f).Prepend(type)));
		}
	}
}
