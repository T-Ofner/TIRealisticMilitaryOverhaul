using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008BF RID: 2239
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComImportAttribute : Attribute
	{
		// Token: 0x06005508 RID: 21768 RVA: 0x001288A6 File Offset: 0x00126AA6
		internal static Attribute GetCustomAttribute(RuntimeType type)
		{
			if ((type.Attributes & TypeAttributes.Import) == TypeAttributes.NotPublic)
			{
				return null;
			}
			return new ComImportAttribute();
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x001288BD File Offset: 0x00126ABD
		internal static bool IsDefined(RuntimeType type)
		{
			return (type.Attributes & TypeAttributes.Import) > TypeAttributes.NotPublic;
		}
	}
}
