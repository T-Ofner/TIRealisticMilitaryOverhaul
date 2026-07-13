using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000871 RID: 2161
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	[Serializable]
	public sealed class DecimalConstantAttribute : Attribute
	{
		// Token: 0x06005454 RID: 21588 RVA: 0x00127764 File Offset: 0x00125964
		[CLSCompliant(false)]
		public DecimalConstantAttribute(byte scale, byte sign, uint hi, uint mid, uint low)
		{
			this.dec = new decimal((int)low, (int)mid, (int)hi, sign > 0, scale);
		}

		// Token: 0x06005455 RID: 21589 RVA: 0x00127764 File Offset: 0x00125964
		public DecimalConstantAttribute(byte scale, byte sign, int hi, int mid, int low)
		{
			this.dec = new decimal(low, mid, hi, sign > 0, scale);
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06005456 RID: 21590 RVA: 0x00127781 File Offset: 0x00125981
		public decimal Value
		{
			get
			{
				return this.dec;
			}
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x0012778C File Offset: 0x0012598C
		internal static decimal GetRawDecimalConstant(CustomAttributeData attr)
		{
			foreach (CustomAttributeNamedArgument customAttributeNamedArgument in attr.NamedArguments)
			{
				if (customAttributeNamedArgument.MemberInfo.Name.Equals("Value"))
				{
					return (decimal)customAttributeNamedArgument.TypedValue.Value;
				}
			}
			ParameterInfo[] parameters = attr.Constructor.GetParameters();
			IList<CustomAttributeTypedArgument> constructorArguments = attr.ConstructorArguments;
			if (parameters[2].ParameterType == typeof(uint))
			{
				int num = (int)((uint)constructorArguments[4].Value);
				int num2 = (int)((uint)constructorArguments[3].Value);
				int num3 = (int)((uint)constructorArguments[2].Value);
				byte b = (byte)constructorArguments[1].Value;
				byte b2 = (byte)constructorArguments[0].Value;
				return new decimal(num, num2, num3, b > 0, b2);
			}
			int num4 = (int)constructorArguments[4].Value;
			int num5 = (int)constructorArguments[3].Value;
			int num6 = (int)constructorArguments[2].Value;
			byte b3 = (byte)constructorArguments[1].Value;
			byte b4 = (byte)constructorArguments[0].Value;
			return new decimal(num4, num5, num6, b3 > 0, b4);
		}

		// Token: 0x04002BC1 RID: 11201
		private decimal dec;
	}
}
