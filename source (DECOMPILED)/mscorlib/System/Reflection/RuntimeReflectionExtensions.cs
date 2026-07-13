using System;
using System.Collections.Generic;

namespace System.Reflection
{
	// Token: 0x020002BF RID: 703
	public static class RuntimeReflectionExtensions
	{
		// Token: 0x06002012 RID: 8210 RVA: 0x0007DF8A File Offset: 0x0007C18A
		private static void CheckAndThrow(Type t)
		{
			if (t == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!(t is RuntimeType))
			{
				throw new ArgumentException(Environment.GetResourceString("Type must be a runtime Type object."));
			}
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0007DFB8 File Offset: 0x0007C1B8
		private static void CheckAndThrow(MethodInfo m)
		{
			if (m == null)
			{
				throw new ArgumentNullException("method");
			}
			if (!(m is RuntimeMethodInfo))
			{
				throw new ArgumentException(Environment.GetResourceString("MethodInfo must be a runtime MethodInfo object."));
			}
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0007DFE6 File Offset: 0x0007C1E6
		public static IEnumerable<PropertyInfo> GetRuntimeProperties(this Type type)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x0007DFF6 File Offset: 0x0007C1F6
		public static IEnumerable<EventInfo> GetRuntimeEvents(this Type type)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetEvents(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0007E006 File Offset: 0x0007C206
		public static IEnumerable<MethodInfo> GetRuntimeMethods(this Type type)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0007E016 File Offset: 0x0007C216
		public static IEnumerable<FieldInfo> GetRuntimeFields(this Type type)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x0007E026 File Offset: 0x0007C226
		public static PropertyInfo GetRuntimeProperty(this Type type, string name)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetProperty(name);
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x0007E035 File Offset: 0x0007C235
		public static EventInfo GetRuntimeEvent(this Type type, string name)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetEvent(name);
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x0007E044 File Offset: 0x0007C244
		public static MethodInfo GetRuntimeMethod(this Type type, string name, Type[] parameters)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetMethod(name, parameters);
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x0007E054 File Offset: 0x0007C254
		public static FieldInfo GetRuntimeField(this Type type, string name)
		{
			RuntimeReflectionExtensions.CheckAndThrow(type);
			return type.GetField(name);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x0007E063 File Offset: 0x0007C263
		public static MethodInfo GetRuntimeBaseDefinition(this MethodInfo method)
		{
			RuntimeReflectionExtensions.CheckAndThrow(method);
			return method.GetBaseDefinition();
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x0007E071 File Offset: 0x0007C271
		public static InterfaceMapping GetRuntimeInterfaceMap(this TypeInfo typeInfo, Type interfaceType)
		{
			if (typeInfo == null)
			{
				throw new ArgumentNullException("typeInfo");
			}
			if (!(typeInfo is RuntimeType))
			{
				throw new ArgumentException(Environment.GetResourceString("Type must be a runtime Type object."));
			}
			return typeInfo.GetInterfaceMap(interfaceType);
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x0007E0A6 File Offset: 0x0007C2A6
		public static MethodInfo GetMethodInfo(this Delegate del)
		{
			if (del == null)
			{
				throw new ArgumentNullException("del");
			}
			return del.Method;
		}

		// Token: 0x04001163 RID: 4451
		private const BindingFlags everything = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
	}
}
