using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x02000257 RID: 599
	internal sealed class OptionalModifierType : TypeSpecification, IModifierType
	{
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0002CB45 File Offset: 0x0002AD45
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0002CB4D File Offset: 0x0002AD4D
		public TypeReference ModifierType
		{
			get
			{
				return this.modifier_type;
			}
			set
			{
				this.modifier_type = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0002CB56 File Offset: 0x0002AD56
		public override string Name
		{
			get
			{
				return base.Name + this.Suffix;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x0002CB69 File Offset: 0x0002AD69
		public override string FullName
		{
			get
			{
				return base.FullName + this.Suffix;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0002CB7C File Offset: 0x0002AD7C
		private string Suffix
		{
			get
			{
				string text = " modopt(";
				TypeReference typeReference = this.modifier_type;
				return text + ((typeReference != null) ? typeReference.ToString() : null) + ")";
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00019722 File Offset: 0x00017922
		public override bool IsValueType
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsOptionalModifier
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0002CB9F File Offset: 0x0002AD9F
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.modifier_type.ContainsGenericParameter || base.ContainsGenericParameter;
			}
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0002CBB8 File Offset: 0x0002ADB8
		public OptionalModifierType(TypeReference modifierType, TypeReference type)
			: base(type)
		{
			if (modifierType == null)
			{
				throw new ArgumentNullException(Mixin.Argument.modifierType.ToString());
			}
			Mixin.CheckType(type);
			this.modifier_type = modifierType;
			this.etype = Mono.Cecil.Metadata.ElementType.CModOpt;
		}

		// Token: 0x04000401 RID: 1025
		private TypeReference modifier_type;
	}
}
