using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C2 RID: 2242
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	public sealed class InAttribute : Attribute
	{
		// Token: 0x06005510 RID: 21776 RVA: 0x0012890D File Offset: 0x00126B0D
		internal static Attribute GetCustomAttribute(RuntimeParameterInfo parameter)
		{
			if (!parameter.IsIn)
			{
				return null;
			}
			return new InAttribute();
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x0012891E File Offset: 0x00126B1E
		internal static bool IsDefined(RuntimeParameterInfo parameter)
		{
			return parameter.IsIn;
		}
	}
}
