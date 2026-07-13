using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000870 RID: 2160
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class DateTimeConstantAttribute : CustomConstantAttribute
	{
		// Token: 0x06005451 RID: 21585 RVA: 0x001276A4 File Offset: 0x001258A4
		public DateTimeConstantAttribute(long ticks)
		{
			this.date = new DateTime(ticks);
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06005452 RID: 21586 RVA: 0x001276B8 File Offset: 0x001258B8
		public override object Value
		{
			get
			{
				return this.date;
			}
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x001276C8 File Offset: 0x001258C8
		internal static DateTime GetRawDateTimeConstant(CustomAttributeData attr)
		{
			foreach (CustomAttributeNamedArgument customAttributeNamedArgument in attr.NamedArguments)
			{
				if (customAttributeNamedArgument.MemberInfo.Name.Equals("Value"))
				{
					return new DateTime((long)customAttributeNamedArgument.TypedValue.Value);
				}
			}
			return new DateTime((long)attr.ConstructorArguments[0].Value);
		}

		// Token: 0x04002BC0 RID: 11200
		private DateTime date;
	}
}
