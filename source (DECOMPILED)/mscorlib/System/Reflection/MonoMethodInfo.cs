using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000329 RID: 809
	internal struct MonoMethodInfo
	{
		// Token: 0x0600238D RID: 9101
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_method_info(IntPtr handle, out MonoMethodInfo info);

		// Token: 0x0600238E RID: 9102
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int get_method_attributes(IntPtr handle);

		// Token: 0x0600238F RID: 9103 RVA: 0x00082B24 File Offset: 0x00080D24
		internal static MonoMethodInfo GetMethodInfo(IntPtr handle)
		{
			MonoMethodInfo monoMethodInfo;
			MonoMethodInfo.get_method_info(handle, out monoMethodInfo);
			return monoMethodInfo;
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x00082B3A File Offset: 0x00080D3A
		internal static Type GetDeclaringType(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).parent;
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x00082B47 File Offset: 0x00080D47
		internal static Type GetReturnType(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).ret;
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x00082B54 File Offset: 0x00080D54
		internal static MethodAttributes GetAttributes(IntPtr handle)
		{
			return (MethodAttributes)MonoMethodInfo.get_method_attributes(handle);
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x00082B5C File Offset: 0x00080D5C
		internal static CallingConventions GetCallingConvention(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).callconv;
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x00082B69 File Offset: 0x00080D69
		internal static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).iattrs;
		}

		// Token: 0x06002395 RID: 9109
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ParameterInfo[] get_parameter_info(IntPtr handle, MemberInfo member);

		// Token: 0x06002396 RID: 9110 RVA: 0x00082B76 File Offset: 0x00080D76
		internal static ParameterInfo[] GetParametersInfo(IntPtr handle, MemberInfo member)
		{
			return MonoMethodInfo.get_parameter_info(handle, member);
		}

		// Token: 0x06002397 RID: 9111
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern MarshalAsAttribute get_retval_marshal(IntPtr handle);

		// Token: 0x06002398 RID: 9112 RVA: 0x00082B7F File Offset: 0x00080D7F
		internal static ParameterInfo GetReturnParameterInfo(MonoMethod method)
		{
			return ParameterInfo.New(MonoMethodInfo.GetReturnType(method.mhandle), method, MonoMethodInfo.get_retval_marshal(method.mhandle));
		}

		// Token: 0x0400134A RID: 4938
		private Type parent;

		// Token: 0x0400134B RID: 4939
		private Type ret;

		// Token: 0x0400134C RID: 4940
		internal MethodAttributes attrs;

		// Token: 0x0400134D RID: 4941
		internal MethodImplAttributes iattrs;

		// Token: 0x0400134E RID: 4942
		private CallingConventions callconv;
	}
}
