using System;

namespace Mono.Cecil.Rocks
{
	// Token: 0x0200043F RID: 1087
	internal static class TypeReferenceRocks
	{
		// Token: 0x0600171E RID: 5918 RVA: 0x00049CE6 File Offset: 0x00047EE6
		public static ArrayType MakeArrayType(this TypeReference self)
		{
			return new ArrayType(self);
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x00049CF0 File Offset: 0x00047EF0
		public static ArrayType MakeArrayType(this TypeReference self, int rank)
		{
			if (rank == 0)
			{
				throw new ArgumentOutOfRangeException("rank");
			}
			ArrayType arrayType = new ArrayType(self);
			for (int i = 1; i < rank; i++)
			{
				arrayType.Dimensions.Add(default(ArrayDimension));
			}
			return arrayType;
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x00049D33 File Offset: 0x00047F33
		public static PointerType MakePointerType(this TypeReference self)
		{
			return new PointerType(self);
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x00049D3B File Offset: 0x00047F3B
		public static ByReferenceType MakeByReferenceType(this TypeReference self)
		{
			return new ByReferenceType(self);
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x00049D43 File Offset: 0x00047F43
		public static OptionalModifierType MakeOptionalModifierType(this TypeReference self, TypeReference modifierType)
		{
			return new OptionalModifierType(modifierType, self);
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x00049D4C File Offset: 0x00047F4C
		public static RequiredModifierType MakeRequiredModifierType(this TypeReference self, TypeReference modifierType)
		{
			return new RequiredModifierType(modifierType, self);
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00049D58 File Offset: 0x00047F58
		public static GenericInstanceType MakeGenericInstanceType(this TypeReference self, params TypeReference[] arguments)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			if (arguments.Length == 0)
			{
				throw new ArgumentException();
			}
			if (self.GenericParameters.Count != arguments.Length)
			{
				throw new ArgumentException();
			}
			GenericInstanceType genericInstanceType = new GenericInstanceType(self, arguments.Length);
			foreach (TypeReference typeReference in arguments)
			{
				genericInstanceType.GenericArguments.Add(typeReference);
			}
			return genericInstanceType;
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00049DCC File Offset: 0x00047FCC
		public static PinnedType MakePinnedType(this TypeReference self)
		{
			return new PinnedType(self);
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00049DD4 File Offset: 0x00047FD4
		public static SentinelType MakeSentinelType(this TypeReference self)
		{
			return new SentinelType(self);
		}
	}
}
