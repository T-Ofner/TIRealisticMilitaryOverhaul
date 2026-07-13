using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000313 RID: 787
	[ComVisible(true)]
	[Serializable]
	public struct CustomAttributeNamedArgument
	{
		// Token: 0x0600226B RID: 8811 RVA: 0x0008179C File Offset: 0x0007F99C
		public CustomAttributeNamedArgument(MemberInfo memberInfo, object value)
		{
			this.memberInfo = memberInfo;
			this.typedArgument = (CustomAttributeTypedArgument)value;
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x000817B1 File Offset: 0x0007F9B1
		public CustomAttributeNamedArgument(MemberInfo memberInfo, CustomAttributeTypedArgument typedArgument)
		{
			this.memberInfo = memberInfo;
			this.typedArgument = typedArgument;
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x0600226D RID: 8813 RVA: 0x000817C1 File Offset: 0x0007F9C1
		public MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x000817C9 File Offset: 0x0007F9C9
		public CustomAttributeTypedArgument TypedValue
		{
			get
			{
				return this.typedArgument;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600226F RID: 8815 RVA: 0x000817D1 File Offset: 0x0007F9D1
		public bool IsField
		{
			get
			{
				return this.memberInfo.MemberType == MemberTypes.Field;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x000817E1 File Offset: 0x0007F9E1
		public string MemberName
		{
			get
			{
				return this.memberInfo.Name;
			}
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000817EE File Offset: 0x0007F9EE
		public override string ToString()
		{
			return this.memberInfo.Name + " = " + this.typedArgument.ToString();
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x00081818 File Offset: 0x0007FA18
		public override bool Equals(object obj)
		{
			if (!(obj is CustomAttributeNamedArgument))
			{
				return false;
			}
			CustomAttributeNamedArgument customAttributeNamedArgument = (CustomAttributeNamedArgument)obj;
			return customAttributeNamedArgument.memberInfo == this.memberInfo && this.typedArgument.Equals(customAttributeNamedArgument.typedArgument);
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x00081867 File Offset: 0x0007FA67
		public override int GetHashCode()
		{
			return (this.memberInfo.GetHashCode() << 16) + this.typedArgument.GetHashCode();
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x00081889 File Offset: 0x0007FA89
		public static bool operator ==(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x0008189E File Offset: 0x0007FA9E
		public static bool operator !=(CustomAttributeNamedArgument left, CustomAttributeNamedArgument right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001313 RID: 4883
		private CustomAttributeTypedArgument typedArgument;

		// Token: 0x04001314 RID: 4884
		private MemberInfo memberInfo;
	}
}
