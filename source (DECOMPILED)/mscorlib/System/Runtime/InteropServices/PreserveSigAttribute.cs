using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008C1 RID: 2241
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	public sealed class PreserveSigAttribute : Attribute
	{
		// Token: 0x0600550D RID: 21773 RVA: 0x001288E5 File Offset: 0x00126AE5
		internal static Attribute GetCustomAttribute(RuntimeMethodInfo method)
		{
			if ((method.GetMethodImplementationFlags() & MethodImplAttributes.PreserveSig) == MethodImplAttributes.IL)
			{
				return null;
			}
			return new PreserveSigAttribute();
		}

		// Token: 0x0600550E RID: 21774 RVA: 0x001288FC File Offset: 0x00126AFC
		internal static bool IsDefined(RuntimeMethodInfo method)
		{
			return (method.GetMethodImplementationFlags() & MethodImplAttributes.PreserveSig) > MethodImplAttributes.IL;
		}
	}
}
