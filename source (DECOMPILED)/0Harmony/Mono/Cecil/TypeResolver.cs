using System;
using Mono.Cecil.Cil;

namespace Mono.Cecil
{
	// Token: 0x0200028E RID: 654
	internal sealed class TypeResolver
	{
		// Token: 0x0600104B RID: 4171 RVA: 0x000313BF File Offset: 0x0002F5BF
		public static TypeResolver For(TypeReference typeReference)
		{
			if (!typeReference.IsGenericInstance)
			{
				return new TypeResolver();
			}
			return new TypeResolver((GenericInstanceType)typeReference);
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x000313DA File Offset: 0x0002F5DA
		public static TypeResolver For(TypeReference typeReference, MethodReference methodReference)
		{
			return new TypeResolver(typeReference as GenericInstanceType, methodReference as GenericInstanceMethod);
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00002B15 File Offset: 0x00000D15
		public TypeResolver()
		{
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x000313ED File Offset: 0x0002F5ED
		public TypeResolver(GenericInstanceType typeDefinitionContext)
		{
			this._typeDefinitionContext = typeDefinitionContext;
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x000313FC File Offset: 0x0002F5FC
		public TypeResolver(GenericInstanceMethod methodDefinitionContext)
		{
			this._methodDefinitionContext = methodDefinitionContext;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0003140B File Offset: 0x0002F60B
		public TypeResolver(GenericInstanceType typeDefinitionContext, GenericInstanceMethod methodDefinitionContext)
		{
			this._typeDefinitionContext = typeDefinitionContext;
			this._methodDefinitionContext = methodDefinitionContext;
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00031424 File Offset: 0x0002F624
		public MethodReference Resolve(MethodReference method)
		{
			MethodReference methodReference = method;
			if (this.IsDummy())
			{
				return methodReference;
			}
			TypeReference typeReference = this.Resolve(method.DeclaringType);
			GenericInstanceMethod genericInstanceMethod = method as GenericInstanceMethod;
			if (genericInstanceMethod != null)
			{
				methodReference = new MethodReference(method.Name, method.ReturnType, typeReference);
				foreach (ParameterDefinition parameterDefinition in method.Parameters)
				{
					methodReference.Parameters.Add(new ParameterDefinition(parameterDefinition.Name, parameterDefinition.Attributes, parameterDefinition.ParameterType));
				}
				foreach (GenericParameter genericParameter in genericInstanceMethod.ElementMethod.GenericParameters)
				{
					methodReference.GenericParameters.Add(new GenericParameter(genericParameter.Name, methodReference));
				}
				methodReference.HasThis = method.HasThis;
				GenericInstanceMethod genericInstanceMethod2 = new GenericInstanceMethod(methodReference);
				foreach (TypeReference typeReference2 in genericInstanceMethod.GenericArguments)
				{
					genericInstanceMethod2.GenericArguments.Add(this.Resolve(typeReference2));
				}
				methodReference = genericInstanceMethod2;
			}
			else
			{
				methodReference = new MethodReference(method.Name, method.ReturnType, typeReference);
				foreach (GenericParameter genericParameter2 in method.GenericParameters)
				{
					methodReference.GenericParameters.Add(new GenericParameter(genericParameter2.Name, methodReference));
				}
				foreach (ParameterDefinition parameterDefinition2 in method.Parameters)
				{
					methodReference.Parameters.Add(new ParameterDefinition(parameterDefinition2.Name, parameterDefinition2.Attributes, parameterDefinition2.ParameterType));
				}
				methodReference.HasThis = method.HasThis;
			}
			return methodReference;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0003166C File Offset: 0x0002F86C
		public FieldReference Resolve(FieldReference field)
		{
			TypeReference typeReference = this.Resolve(field.DeclaringType);
			if (typeReference == field.DeclaringType)
			{
				return field;
			}
			return new FieldReference(field.Name, field.FieldType, typeReference);
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x000316A3 File Offset: 0x0002F8A3
		public TypeReference ResolveReturnType(MethodReference method)
		{
			return this.Resolve(GenericParameterResolver.ResolveReturnTypeIfNeeded(method));
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x000316B1 File Offset: 0x0002F8B1
		public TypeReference ResolveParameterType(MethodReference method, ParameterReference parameter)
		{
			return this.Resolve(GenericParameterResolver.ResolveParameterTypeIfNeeded(method, parameter));
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x000316C0 File Offset: 0x0002F8C0
		public TypeReference ResolveVariableType(MethodReference method, VariableReference variable)
		{
			return this.Resolve(GenericParameterResolver.ResolveVariableTypeIfNeeded(method, variable));
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x000316CF File Offset: 0x0002F8CF
		public TypeReference ResolveFieldType(FieldReference field)
		{
			return this.Resolve(GenericParameterResolver.ResolveFieldTypeIfNeeded(field));
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x000316DD File Offset: 0x0002F8DD
		public TypeReference Resolve(TypeReference typeReference)
		{
			return this.Resolve(typeReference, true);
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x000316E8 File Offset: 0x0002F8E8
		public TypeReference Resolve(TypeReference typeReference, bool includeTypeDefinitions)
		{
			if (this.IsDummy())
			{
				return typeReference;
			}
			if (this._typeDefinitionContext != null && this._typeDefinitionContext.GenericArguments.Contains(typeReference))
			{
				return typeReference;
			}
			if (this._methodDefinitionContext != null && this._methodDefinitionContext.GenericArguments.Contains(typeReference))
			{
				return typeReference;
			}
			GenericParameter genericParameter = typeReference as GenericParameter;
			if (genericParameter != null)
			{
				if (this._typeDefinitionContext != null && this._typeDefinitionContext.GenericArguments.Contains(genericParameter))
				{
					return genericParameter;
				}
				if (this._methodDefinitionContext != null && this._methodDefinitionContext.GenericArguments.Contains(genericParameter))
				{
					return genericParameter;
				}
				return this.ResolveGenericParameter(genericParameter);
			}
			else
			{
				ArrayType arrayType = typeReference as ArrayType;
				if (arrayType != null)
				{
					return new ArrayType(this.Resolve(arrayType.ElementType), arrayType.Rank);
				}
				PointerType pointerType = typeReference as PointerType;
				if (pointerType != null)
				{
					return new PointerType(this.Resolve(pointerType.ElementType));
				}
				ByReferenceType byReferenceType = typeReference as ByReferenceType;
				if (byReferenceType != null)
				{
					return new ByReferenceType(this.Resolve(byReferenceType.ElementType));
				}
				PinnedType pinnedType = typeReference as PinnedType;
				if (pinnedType != null)
				{
					return new PinnedType(this.Resolve(pinnedType.ElementType));
				}
				GenericInstanceType genericInstanceType = typeReference as GenericInstanceType;
				if (genericInstanceType != null)
				{
					GenericInstanceType genericInstanceType2 = new GenericInstanceType(genericInstanceType.ElementType);
					foreach (TypeReference typeReference2 in genericInstanceType.GenericArguments)
					{
						genericInstanceType2.GenericArguments.Add(this.Resolve(typeReference2));
					}
					return genericInstanceType2;
				}
				RequiredModifierType requiredModifierType = typeReference as RequiredModifierType;
				if (requiredModifierType != null)
				{
					return this.Resolve(requiredModifierType.ElementType, includeTypeDefinitions);
				}
				if (includeTypeDefinitions)
				{
					TypeDefinition typeDefinition = typeReference as TypeDefinition;
					if (typeDefinition != null && typeDefinition.HasGenericParameters)
					{
						GenericInstanceType genericInstanceType3 = new GenericInstanceType(typeDefinition);
						foreach (GenericParameter genericParameter2 in typeDefinition.GenericParameters)
						{
							genericInstanceType3.GenericArguments.Add(this.Resolve(genericParameter2));
						}
						return genericInstanceType3;
					}
				}
				if (typeReference is TypeSpecification)
				{
					throw new NotSupportedException(string.Format("The type {0} cannot be resolved correctly.", typeReference.FullName));
				}
				return typeReference;
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00031924 File Offset: 0x0002FB24
		internal TypeResolver Nested(GenericInstanceMethod genericInstanceMethod)
		{
			return new TypeResolver(this._typeDefinitionContext as GenericInstanceType, genericInstanceMethod);
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00031938 File Offset: 0x0002FB38
		private TypeReference ResolveGenericParameter(GenericParameter genericParameter)
		{
			if (genericParameter.Owner == null)
			{
				return this.HandleOwnerlessInvalidILCode(genericParameter);
			}
			if (!(genericParameter.Owner is MemberReference))
			{
				throw new NotSupportedException();
			}
			if (genericParameter.Type == GenericParameterType.Type)
			{
				return this._typeDefinitionContext.GenericArguments[genericParameter.Position];
			}
			if (this._methodDefinitionContext == null)
			{
				return genericParameter;
			}
			return this._methodDefinitionContext.GenericArguments[genericParameter.Position];
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x000319A8 File Offset: 0x0002FBA8
		private TypeReference HandleOwnerlessInvalidILCode(GenericParameter genericParameter)
		{
			if (genericParameter.Type == GenericParameterType.Method && this._typeDefinitionContext != null && genericParameter.Position < this._typeDefinitionContext.GenericArguments.Count)
			{
				return this._typeDefinitionContext.GenericArguments[genericParameter.Position];
			}
			return genericParameter.Module.TypeSystem.Object;
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00031A05 File Offset: 0x0002FC05
		private bool IsDummy()
		{
			return this._typeDefinitionContext == null && this._methodDefinitionContext == null;
		}

		// Token: 0x0400059B RID: 1435
		private readonly IGenericInstance _typeDefinitionContext;

		// Token: 0x0400059C RID: 1436
		private readonly IGenericInstance _methodDefinitionContext;
	}
}
