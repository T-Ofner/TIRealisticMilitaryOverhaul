using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mono.Cecil.Rocks
{
	// Token: 0x0200042B RID: 1067
	internal class DocCommentId
	{
		// Token: 0x0600169D RID: 5789 RVA: 0x00047B71 File Offset: 0x00045D71
		private DocCommentId(IMemberDefinition member)
		{
			this.commentMember = member;
			this.id = new StringBuilder();
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00047B8B File Offset: 0x00045D8B
		private void WriteField(FieldDefinition field)
		{
			this.WriteDefinition('F', field);
		}

		// Token: 0x0600169F RID: 5791 RVA: 0x00047B96 File Offset: 0x00045D96
		private void WriteEvent(EventDefinition @event)
		{
			this.WriteDefinition('E', @event);
		}

		// Token: 0x060016A0 RID: 5792 RVA: 0x00047BA1 File Offset: 0x00045DA1
		private void WriteType(TypeDefinition type)
		{
			this.id.Append('T').Append(':');
			this.WriteTypeFullName(type);
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x00047BC0 File Offset: 0x00045DC0
		private void WriteMethod(MethodDefinition method)
		{
			this.WriteDefinition('M', method);
			if (method.HasGenericParameters)
			{
				this.id.Append('`').Append('`');
				this.id.Append(method.GenericParameters.Count);
			}
			if (method.HasParameters)
			{
				this.WriteParameters(method.Parameters);
			}
			if (DocCommentId.IsConversionOperator(method))
			{
				this.WriteReturnType(method);
			}
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x00047C2D File Offset: 0x00045E2D
		private static bool IsConversionOperator(MethodDefinition self)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			return self.IsSpecialName && (self.Name == "op_Explicit" || self.Name == "op_Implicit");
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x00047C6B File Offset: 0x00045E6B
		private void WriteReturnType(MethodDefinition method)
		{
			this.id.Append('~');
			this.WriteTypeSignature(method.ReturnType);
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x00047C87 File Offset: 0x00045E87
		private void WriteProperty(PropertyDefinition property)
		{
			this.WriteDefinition('P', property);
			if (property.HasParameters)
			{
				this.WriteParameters(property.Parameters);
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x00047CA6 File Offset: 0x00045EA6
		private void WriteParameters(IList<ParameterDefinition> parameters)
		{
			this.id.Append('(');
			this.WriteList<ParameterDefinition>(parameters, delegate(ParameterDefinition p)
			{
				this.WriteTypeSignature(p.ParameterType);
			});
			this.id.Append(')');
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x00047CD8 File Offset: 0x00045ED8
		private void WriteTypeSignature(TypeReference type)
		{
			MetadataType metadataType = type.MetadataType;
			switch (metadataType)
			{
			case MetadataType.Pointer:
				this.WriteTypeSignature(((PointerType)type).ElementType);
				this.id.Append('*');
				return;
			case MetadataType.ByReference:
				this.WriteTypeSignature(((ByReferenceType)type).ElementType);
				this.id.Append('@');
				return;
			case MetadataType.ValueType:
			case MetadataType.Class:
				break;
			case MetadataType.Var:
				if (this.IsGenericMethodTypeParameter(type))
				{
					this.id.Append('`');
				}
				this.id.Append('`');
				this.id.Append(((GenericParameter)type).Position);
				return;
			case MetadataType.Array:
				this.WriteArrayTypeSignature((ArrayType)type);
				return;
			case MetadataType.GenericInstance:
				this.WriteGenericInstanceTypeSignature((GenericInstanceType)type);
				return;
			default:
				switch (metadataType)
				{
				case MetadataType.FunctionPointer:
					this.WriteFunctionPointerTypeSignature((FunctionPointerType)type);
					return;
				case MetadataType.MVar:
					this.id.Append('`').Append('`');
					this.id.Append(((GenericParameter)type).Position);
					return;
				case MetadataType.RequiredModifier:
					this.WriteModiferTypeSignature((RequiredModifierType)type, '|');
					return;
				case MetadataType.OptionalModifier:
					this.WriteModiferTypeSignature((OptionalModifierType)type, '!');
					return;
				}
				break;
			}
			this.WriteTypeFullName(type);
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x00047E30 File Offset: 0x00046030
		private bool IsGenericMethodTypeParameter(TypeReference type)
		{
			MethodDefinition methodDefinition = this.commentMember as MethodDefinition;
			if (methodDefinition != null)
			{
				GenericParameter genericParameter = type as GenericParameter;
				if (genericParameter != null)
				{
					return methodDefinition.GenericParameters.Any<GenericParameter>((GenericParameter i) => i.Name == genericParameter.Name);
				}
			}
			return false;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00047E80 File Offset: 0x00046080
		private void WriteGenericInstanceTypeSignature(GenericInstanceType type)
		{
			if (type.ElementType.IsTypeSpecification())
			{
				throw new NotSupportedException();
			}
			DocCommentId.GenericTypeOptions genericTypeOptions = new DocCommentId.GenericTypeOptions
			{
				IsArgument = true,
				IsNestedType = type.IsNested,
				Arguments = type.GenericArguments
			};
			this.WriteTypeFullName(type.ElementType, genericTypeOptions);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x00047ED4 File Offset: 0x000460D4
		private void WriteList<T>(IList<T> list, Action<T> action)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (i > 0)
				{
					this.id.Append(',');
				}
				action(list[i]);
			}
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x00047F11 File Offset: 0x00046111
		private void WriteModiferTypeSignature(IModifierType type, char id)
		{
			this.WriteTypeSignature(type.ElementType);
			this.id.Append(id);
			this.WriteTypeSignature(type.ModifierType);
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x00047F38 File Offset: 0x00046138
		private void WriteFunctionPointerTypeSignature(FunctionPointerType type)
		{
			this.id.Append("=FUNC:");
			this.WriteTypeSignature(type.ReturnType);
			if (type.HasParameters)
			{
				this.WriteParameters(type.Parameters);
			}
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x00047F6C File Offset: 0x0004616C
		private void WriteArrayTypeSignature(ArrayType type)
		{
			this.WriteTypeSignature(type.ElementType);
			if (type.IsVector)
			{
				this.id.Append("[]");
				return;
			}
			this.id.Append("[");
			this.WriteList<ArrayDimension>(type.Dimensions, delegate(ArrayDimension dimension)
			{
				if (dimension.LowerBound != null)
				{
					this.id.Append(dimension.LowerBound.Value);
				}
				this.id.Append(':');
				if (dimension.UpperBound != null)
				{
					this.id.Append(dimension.UpperBound.Value - (dimension.LowerBound.GetValueOrDefault() + 1));
				}
			});
			this.id.Append("]");
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x00047FD9 File Offset: 0x000461D9
		private void WriteDefinition(char id, IMemberDefinition member)
		{
			this.id.Append(id).Append(':');
			this.WriteTypeFullName(member.DeclaringType);
			this.id.Append('.');
			this.WriteItemName(member.Name);
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x00048015 File Offset: 0x00046215
		private void WriteTypeFullName(TypeReference type)
		{
			this.WriteTypeFullName(type, DocCommentId.GenericTypeOptions.Empty());
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x00048024 File Offset: 0x00046224
		private void WriteTypeFullName(TypeReference type, DocCommentId.GenericTypeOptions options)
		{
			if (type.DeclaringType != null)
			{
				this.WriteTypeFullName(type.DeclaringType, options);
				this.id.Append('.');
			}
			if (!string.IsNullOrEmpty(type.Namespace))
			{
				this.id.Append(type.Namespace);
				this.id.Append('.');
			}
			string text = type.Name;
			if (options.IsArgument)
			{
				int num = text.LastIndexOf('`');
				if (num > 0)
				{
					text = text.Substring(0, num);
				}
			}
			this.id.Append(text);
			this.WriteGenericTypeParameters(type, options);
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x000480BC File Offset: 0x000462BC
		private void WriteGenericTypeParameters(TypeReference type, DocCommentId.GenericTypeOptions options)
		{
			if (options.IsArgument && DocCommentId.IsGenericType(type))
			{
				this.id.Append('{');
				this.WriteList<TypeReference>(this.GetGenericTypeArguments(type, options), new Action<TypeReference>(this.WriteTypeSignature));
				this.id.Append('}');
			}
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00048110 File Offset: 0x00046310
		private static bool IsGenericType(TypeReference type)
		{
			if (type.HasGenericParameters)
			{
				string text = string.Empty;
				int num = type.Name.LastIndexOf('`');
				if (num >= 0)
				{
					text = type.Name.Substring(0, num);
				}
				return type.Name.LastIndexOf('`') == text.Length;
			}
			return false;
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00048164 File Offset: 0x00046364
		private IList<TypeReference> GetGenericTypeArguments(TypeReference type, DocCommentId.GenericTypeOptions options)
		{
			if (options.IsNestedType)
			{
				int count = type.GenericParameters.Count;
				IList<TypeReference> list = options.Arguments.Skip<TypeReference>(options.ArgumentIndex).Take<TypeReference>(count).ToList<TypeReference>();
				options.ArgumentIndex += count;
				return list;
			}
			return options.Arguments;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x000481B6 File Offset: 0x000463B6
		private void WriteItemName(string name)
		{
			this.id.Append(name.Replace('.', '#').Replace('<', '{').Replace('>', '}'));
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x000481E0 File Offset: 0x000463E0
		public override string ToString()
		{
			return this.id.ToString();
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x000481F0 File Offset: 0x000463F0
		public static string GetDocCommentId(IMemberDefinition member)
		{
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			DocCommentId docCommentId = new DocCommentId(member);
			TokenType tokenType = member.MetadataToken.TokenType;
			if (tokenType <= TokenType.Field)
			{
				if (tokenType == TokenType.TypeDef)
				{
					docCommentId.WriteType((TypeDefinition)member);
					goto IL_00AA;
				}
				if (tokenType == TokenType.Field)
				{
					docCommentId.WriteField((FieldDefinition)member);
					goto IL_00AA;
				}
			}
			else
			{
				if (tokenType == TokenType.Method)
				{
					docCommentId.WriteMethod((MethodDefinition)member);
					goto IL_00AA;
				}
				if (tokenType == TokenType.Event)
				{
					docCommentId.WriteEvent((EventDefinition)member);
					goto IL_00AA;
				}
				if (tokenType == TokenType.Property)
				{
					docCommentId.WriteProperty((PropertyDefinition)member);
					goto IL_00AA;
				}
			}
			throw new NotSupportedException(member.FullName);
			IL_00AA:
			return docCommentId.ToString();
		}

		// Token: 0x04000FBC RID: 4028
		private IMemberDefinition commentMember;

		// Token: 0x04000FBD RID: 4029
		private StringBuilder id;

		// Token: 0x0200042C RID: 1068
		private class GenericTypeOptions
		{
			// Token: 0x1700056D RID: 1389
			// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00048341 File Offset: 0x00046541
			// (set) Token: 0x060016B9 RID: 5817 RVA: 0x00048349 File Offset: 0x00046549
			public bool IsArgument { get; set; }

			// Token: 0x1700056E RID: 1390
			// (get) Token: 0x060016BA RID: 5818 RVA: 0x00048352 File Offset: 0x00046552
			// (set) Token: 0x060016BB RID: 5819 RVA: 0x0004835A File Offset: 0x0004655A
			public bool IsNestedType { get; set; }

			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x060016BC RID: 5820 RVA: 0x00048363 File Offset: 0x00046563
			// (set) Token: 0x060016BD RID: 5821 RVA: 0x0004836B File Offset: 0x0004656B
			public IList<TypeReference> Arguments { get; set; }

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x060016BE RID: 5822 RVA: 0x00048374 File Offset: 0x00046574
			// (set) Token: 0x060016BF RID: 5823 RVA: 0x0004837C File Offset: 0x0004657C
			public int ArgumentIndex { get; set; }

			// Token: 0x060016C0 RID: 5824 RVA: 0x00048385 File Offset: 0x00046585
			public static DocCommentId.GenericTypeOptions Empty()
			{
				return new DocCommentId.GenericTypeOptions();
			}
		}
	}
}
