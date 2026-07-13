using System;
using System.Collections.Generic;
using System.Linq;

namespace Mono.Cecil.Rocks
{
	// Token: 0x0200043D RID: 1085
	internal static class TypeDefinitionRocks
	{
		// Token: 0x06001715 RID: 5909 RVA: 0x00049BA4 File Offset: 0x00047DA4
		public static IEnumerable<MethodDefinition> GetConstructors(this TypeDefinition self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			if (!self.HasMethods)
			{
				return Empty<MethodDefinition>.Array;
			}
			return self.Methods.Where<MethodDefinition>((MethodDefinition method) => method.IsConstructor);
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x00049BF8 File Offset: 0x00047DF8
		public static MethodDefinition GetStaticConstructor(this TypeDefinition self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			if (!self.HasMethods)
			{
				return null;
			}
			return self.GetConstructors().FirstOrDefault<MethodDefinition>((MethodDefinition ctor) => ctor.IsStatic);
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x00049C48 File Offset: 0x00047E48
		public static IEnumerable<MethodDefinition> GetMethods(this TypeDefinition self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			if (!self.HasMethods)
			{
				return Empty<MethodDefinition>.Array;
			}
			return self.Methods.Where<MethodDefinition>((MethodDefinition method) => !method.IsConstructor);
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00049C9B File Offset: 0x00047E9B
		public static TypeReference GetEnumUnderlyingType(this TypeDefinition self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			if (!self.IsEnum)
			{
				throw new ArgumentException();
			}
			return self.GetEnumUnderlyingType();
		}
	}
}
