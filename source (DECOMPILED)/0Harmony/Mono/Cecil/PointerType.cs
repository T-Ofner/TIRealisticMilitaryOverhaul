using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x0200026E RID: 622
	internal sealed class PointerType : TypeSpecification
	{
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0002E955 File Offset: 0x0002CB55
		public override string Name
		{
			get
			{
				return base.Name + "*";
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0002E967 File Offset: 0x0002CB67
		public override string FullName
		{
			get
			{
				return base.FullName + "*";
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00019722 File Offset: 0x00017922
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

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsPointer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0002E979 File Offset: 0x0002CB79
		public PointerType(TypeReference type)
			: base(type)
		{
			Mixin.CheckType(type);
			this.etype = Mono.Cecil.Metadata.ElementType.Ptr;
		}
	}
}
