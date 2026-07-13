using System;

namespace Mono.Cecil
{
	// Token: 0x0200021C RID: 540
	internal class FieldReference : MemberReference
	{
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00028620 File Offset: 0x00026820
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x00028628 File Offset: 0x00026828
		public TypeReference FieldType
		{
			get
			{
				return this.field_type;
			}
			set
			{
				this.field_type = value;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00028631 File Offset: 0x00026831
		public override string FullName
		{
			get
			{
				return this.field_type.FullName + " " + base.MemberFullName();
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0002864E File Offset: 0x0002684E
		public override bool ContainsGenericParameter
		{
			get
			{
				return this.field_type.ContainsGenericParameter || base.ContainsGenericParameter;
			}
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00028665 File Offset: 0x00026865
		internal FieldReference()
		{
			this.token = new MetadataToken(TokenType.MemberRef);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0002867D File Offset: 0x0002687D
		public FieldReference(string name, TypeReference fieldType)
			: base(name)
		{
			Mixin.CheckType(fieldType, Mixin.Argument.fieldType);
			this.field_type = fieldType;
			this.token = new MetadataToken(TokenType.MemberRef);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x000286A5 File Offset: 0x000268A5
		public FieldReference(string name, TypeReference fieldType, TypeReference declaringType)
			: this(name, fieldType)
		{
			Mixin.CheckType(declaringType, Mixin.Argument.declaringType);
			this.DeclaringType = declaringType;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000286BE File Offset: 0x000268BE
		protected override IMemberDefinition ResolveDefinition()
		{
			return this.Resolve();
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000286C6 File Offset: 0x000268C6
		public new virtual FieldDefinition Resolve()
		{
			ModuleDefinition module = this.Module;
			if (module == null)
			{
				throw new NotSupportedException();
			}
			return module.Resolve(this);
		}

		// Token: 0x04000342 RID: 834
		private TypeReference field_type;
	}
}
