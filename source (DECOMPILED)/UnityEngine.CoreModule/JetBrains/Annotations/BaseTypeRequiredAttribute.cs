using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000AC RID: 172
	[BaseTypeRequired(typeof(Attribute))]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class BaseTypeRequiredAttribute : Attribute
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x000056C9 File Offset: 0x000038C9
		public BaseTypeRequiredAttribute([NotNull] Type baseType)
		{
			this.BaseType = baseType;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x000056DA File Offset: 0x000038DA
		[NotNull]
		public Type BaseType { get; }
	}
}
