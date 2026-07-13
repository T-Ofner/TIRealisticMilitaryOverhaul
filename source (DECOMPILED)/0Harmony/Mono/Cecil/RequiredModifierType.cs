using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x02000258 RID: 600
	internal sealed class RequiredModifierType : TypeSpecification, IModifierType
	{
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0002CBFA File Offset: 0x0002ADFA
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x0002CC02 File Offset: 0x0002AE02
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0002CC0B File Offset: 0x0002AE0B
		public override string Name
		{
			get
			{
				return base.Name + this.Suffix;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0002CC1E File Offset: 0x0002AE1E
		public override string FullName
		{
			get
			{
				return base.FullName + this.Suffix;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0002CC31 File Offset: 0x0002AE31
		private string Suffix
		{
			get
			{
				string text = " modreq(";
				TypeReference typeReference = this.modifier_type;
				return text + ((typeReference != null) ? typeReference.ToString() : null) + ")";
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000DEE RID: 3566 RVA: 0x00019722 File Offset: 0x00017922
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

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsRequiredModifier
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0002CC54 File Offset: 0x0002AE54
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.modifier_type.ContainsGenericParameter || base.ContainsGenericParameter;
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0002CC6C File Offset: 0x0002AE6C
		public RequiredModifierType(TypeReference modifierType, TypeReference type)
			: base(type)
		{
			if (modifierType == null)
			{
				throw new ArgumentNullException(Mixin.Argument.modifierType.ToString());
			}
			Mixin.CheckType(type);
			this.modifier_type = modifierType;
			this.etype = Mono.Cecil.Metadata.ElementType.CModReqD;
		}

		// Token: 0x04000402 RID: 1026
		private TypeReference modifier_type;
	}
}
