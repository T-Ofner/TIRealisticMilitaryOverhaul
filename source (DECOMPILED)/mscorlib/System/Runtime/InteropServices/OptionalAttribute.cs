using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C4 RID: 2244
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
	[ComVisible(true)]
	public sealed class OptionalAttribute : Attribute
	{
		// Token: 0x06005516 RID: 21782 RVA: 0x0012893F File Offset: 0x00126B3F
		internal static Attribute GetCustomAttribute(RuntimeParameterInfo parameter)
		{
			if (!parameter.IsOptional)
			{
				return null;
			}
			return new OptionalAttribute();
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x00128950 File Offset: 0x00126B50
		internal static bool IsDefined(RuntimeParameterInfo parameter)
		{
			return parameter.IsOptional;
		}
	}
}
