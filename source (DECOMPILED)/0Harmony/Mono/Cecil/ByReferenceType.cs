using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x02000273 RID: 627
	internal sealed class ByReferenceType : TypeSpecification
	{
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0002EE32 File Offset: 0x0002D032
		public override string Name
		{
			get
			{
				return base.Name + "&";
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0002EE44 File Offset: 0x0002D044
		public override string FullName
		{
			get
			{
				return base.FullName + "&";
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000F4F RID: 3919 RVA: 0x00019722 File Offset: 0x00017922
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

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsByReference
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0002EE56 File Offset: 0x0002D056
		public ByReferenceType(TypeReference type)
			: base(type)
		{
			Mixin.CheckType(type);
			this.etype = Mono.Cecil.Metadata.ElementType.ByRef;
		}
	}
}
