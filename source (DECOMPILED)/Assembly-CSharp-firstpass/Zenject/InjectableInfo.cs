using System;

namespace Zenject
{
	// Token: 0x020000A2 RID: 162
	public class InjectableInfo
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x00009EB4 File Offset: 0x000080B4
		public InjectableInfo(bool optional, object identifier, string memberName, Type memberType, Type objectType, Action<object, object> setter, object defaultValue, InjectSources sourceType)
		{
			this.Optional = optional;
			this.Setter = setter;
			this.ObjectType = objectType;
			this.MemberType = memberType;
			this.MemberName = memberName;
			this.Identifier = identifier;
			this.DefaultValue = defaultValue;
			this.SourceType = sourceType;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00009F04 File Offset: 0x00008104
		public InjectContext CreateInjectContext(DiContainer container, InjectContext currentContext, object targetInstance, object concreteIdentifier)
		{
			return new InjectContext
			{
				MemberType = this.MemberType,
				Container = container,
				ObjectType = this.ObjectType,
				ParentContext = currentContext,
				ObjectInstance = targetInstance,
				Identifier = this.Identifier,
				ConcreteIdentifier = concreteIdentifier,
				MemberName = this.MemberName,
				Optional = this.Optional,
				SourceType = this.SourceType,
				FallBackValue = this.DefaultValue
			};
		}

		// Token: 0x04000087 RID: 135
		public readonly bool Optional;

		// Token: 0x04000088 RID: 136
		public readonly object Identifier;

		// Token: 0x04000089 RID: 137
		public readonly InjectSources SourceType;

		// Token: 0x0400008A RID: 138
		public readonly string MemberName;

		// Token: 0x0400008B RID: 139
		public readonly Type MemberType;

		// Token: 0x0400008C RID: 140
		public readonly Type ObjectType;

		// Token: 0x0400008D RID: 141
		public readonly Action<object, object> Setter;

		// Token: 0x0400008E RID: 142
		public readonly object DefaultValue;
	}
}
