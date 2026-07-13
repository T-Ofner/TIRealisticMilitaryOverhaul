using System;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x020006D7 RID: 1751
	[Serializable]
	internal class MemberHolder
	{
		// Token: 0x06004A0F RID: 18959 RVA: 0x00109188 File Offset: 0x00107388
		internal MemberHolder(Type type, StreamingContext ctx)
		{
			this.memberType = type;
			this.context = ctx;
		}

		// Token: 0x06004A10 RID: 18960 RVA: 0x0010919E File Offset: 0x0010739E
		public override int GetHashCode()
		{
			return this.memberType.GetHashCode();
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x001091AC File Offset: 0x001073AC
		public override bool Equals(object obj)
		{
			if (!(obj is MemberHolder))
			{
				return false;
			}
			MemberHolder memberHolder = (MemberHolder)obj;
			return memberHolder.memberType == this.memberType && memberHolder.context.State == this.context.State;
		}

		// Token: 0x040026B4 RID: 9908
		internal MemberInfo[] members;

		// Token: 0x040026B5 RID: 9909
		internal Type memberType;

		// Token: 0x040026B6 RID: 9910
		internal StreamingContext context;
	}
}
