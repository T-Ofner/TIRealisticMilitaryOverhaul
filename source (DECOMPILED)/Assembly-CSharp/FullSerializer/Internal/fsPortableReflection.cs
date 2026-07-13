using System;
using System.Collections.Generic;
using System.Reflection;

namespace FullSerializer.Internal
{
	// Token: 0x0200047C RID: 1148
	public static class fsPortableReflection
	{
		// Token: 0x06001879 RID: 6265 RVA: 0x0007ED42 File Offset: 0x0007CF42
		public static bool HasAttribute<TAttribute>(MemberInfo element)
		{
			return fsPortableReflection.HasAttribute(element, typeof(TAttribute));
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x0007ED54 File Offset: 0x0007CF54
		public static bool HasAttribute<TAttribute>(MemberInfo element, bool shouldCache)
		{
			return fsPortableReflection.HasAttribute(element, typeof(TAttribute), shouldCache);
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0007ED67 File Offset: 0x0007CF67
		public static bool HasAttribute(MemberInfo element, Type attributeType)
		{
			return fsPortableReflection.HasAttribute(element, attributeType, true);
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0007ED71 File Offset: 0x0007CF71
		public static bool HasAttribute(MemberInfo element, Type attributeType, bool shouldCache)
		{
			return element.IsDefined(attributeType, true);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0007ED7C File Offset: 0x0007CF7C
		public static Attribute GetAttribute(MemberInfo element, Type attributeType, bool shouldCache)
		{
			fsPortableReflection.AttributeQuery attributeQuery = new fsPortableReflection.AttributeQuery
			{
				MemberInfo = element,
				AttributeType = attributeType
			};
			Attribute attribute;
			if (!fsPortableReflection._cachedAttributeQueries.TryGetValue(attributeQuery, out attribute))
			{
				object[] customAttributes = element.GetCustomAttributes(attributeType, true);
				if (customAttributes.Length != 0)
				{
					attribute = (Attribute)customAttributes[0];
				}
				if (shouldCache)
				{
					fsPortableReflection._cachedAttributeQueries[attributeQuery] = attribute;
				}
			}
			return attribute;
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0007EDD8 File Offset: 0x0007CFD8
		public static TAttribute GetAttribute<TAttribute>(MemberInfo element, bool shouldCache) where TAttribute : Attribute
		{
			return (TAttribute)((object)fsPortableReflection.GetAttribute(element, typeof(TAttribute), shouldCache));
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0007EDF0 File Offset: 0x0007CFF0
		public static TAttribute GetAttribute<TAttribute>(MemberInfo element) where TAttribute : Attribute
		{
			return fsPortableReflection.GetAttribute<TAttribute>(element, true);
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0007EDFC File Offset: 0x0007CFFC
		public static PropertyInfo GetDeclaredProperty(this Type type, string propertyName)
		{
			PropertyInfo[] declaredProperties = type.GetDeclaredProperties();
			for (int i = 0; i < declaredProperties.Length; i++)
			{
				if (declaredProperties[i].Name == propertyName)
				{
					return declaredProperties[i];
				}
			}
			return null;
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0007EE34 File Offset: 0x0007D034
		public static MethodInfo GetDeclaredMethod(this Type type, string methodName)
		{
			MethodInfo[] declaredMethods = type.GetDeclaredMethods();
			for (int i = 0; i < declaredMethods.Length; i++)
			{
				if (declaredMethods[i].Name == methodName)
				{
					return declaredMethods[i];
				}
			}
			return null;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0007EE6C File Offset: 0x0007D06C
		public static ConstructorInfo GetDeclaredConstructor(this Type type, Type[] parameters)
		{
			foreach (ConstructorInfo constructorInfo in type.GetDeclaredConstructors())
			{
				ParameterInfo[] parameters2 = constructorInfo.GetParameters();
				if (parameters.Length == parameters2.Length)
				{
					for (int j = 0; j < parameters2.Length; j++)
					{
						parameters2[j].ParameterType != parameters[j];
					}
					return constructorInfo;
				}
			}
			return null;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x0007EEC9 File Offset: 0x0007D0C9
		public static ConstructorInfo[] GetDeclaredConstructors(this Type type)
		{
			return type.GetConstructors(fsPortableReflection.DeclaredFlags);
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0007EED8 File Offset: 0x0007D0D8
		public static MemberInfo[] GetFlattenedMember(this Type type, string memberName)
		{
			List<MemberInfo> list = new List<MemberInfo>();
			while (type != null)
			{
				MemberInfo[] declaredMembers = type.GetDeclaredMembers();
				for (int i = 0; i < declaredMembers.Length; i++)
				{
					if (declaredMembers[i].Name == memberName)
					{
						list.Add(declaredMembers[i]);
					}
				}
				type = type.Resolve().BaseType;
			}
			return list.ToArray();
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0007EF38 File Offset: 0x0007D138
		public static MethodInfo GetFlattenedMethod(this Type type, string methodName)
		{
			while (type != null)
			{
				MethodInfo[] declaredMethods = type.GetDeclaredMethods();
				for (int i = 0; i < declaredMethods.Length; i++)
				{
					if (declaredMethods[i].Name == methodName)
					{
						return declaredMethods[i];
					}
				}
				type = type.Resolve().BaseType;
			}
			return null;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0007EF87 File Offset: 0x0007D187
		public static IEnumerable<MethodInfo> GetFlattenedMethods(this Type type, string methodName)
		{
			while (type != null)
			{
				MethodInfo[] methods = type.GetDeclaredMethods();
				int num;
				for (int i = 0; i < methods.Length; i = num)
				{
					if (methods[i].Name == methodName)
					{
						yield return methods[i];
					}
					num = i + 1;
				}
				type = type.Resolve().BaseType;
				methods = null;
			}
			yield break;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x0007EFA0 File Offset: 0x0007D1A0
		public static PropertyInfo GetFlattenedProperty(this Type type, string propertyName)
		{
			while (type != null)
			{
				PropertyInfo[] declaredProperties = type.GetDeclaredProperties();
				for (int i = 0; i < declaredProperties.Length; i++)
				{
					if (declaredProperties[i].Name == propertyName)
					{
						return declaredProperties[i];
					}
				}
				type = type.Resolve().BaseType;
			}
			return null;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x0007EFF0 File Offset: 0x0007D1F0
		public static MemberInfo GetDeclaredMember(this Type type, string memberName)
		{
			MemberInfo[] declaredMembers = type.GetDeclaredMembers();
			for (int i = 0; i < declaredMembers.Length; i++)
			{
				if (declaredMembers[i].Name == memberName)
				{
					return declaredMembers[i];
				}
			}
			return null;
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0007F027 File Offset: 0x0007D227
		public static MethodInfo[] GetDeclaredMethods(this Type type)
		{
			return type.GetMethods(fsPortableReflection.DeclaredFlags);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x0007F034 File Offset: 0x0007D234
		public static PropertyInfo[] GetDeclaredProperties(this Type type)
		{
			return type.GetProperties(fsPortableReflection.DeclaredFlags);
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0007F041 File Offset: 0x0007D241
		public static FieldInfo[] GetDeclaredFields(this Type type)
		{
			return type.GetFields(fsPortableReflection.DeclaredFlags);
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x0007F04E File Offset: 0x0007D24E
		public static MemberInfo[] GetDeclaredMembers(this Type type)
		{
			return type.GetMembers(fsPortableReflection.DeclaredFlags);
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x0007F05B File Offset: 0x0007D25B
		public static MemberInfo AsMemberInfo(Type type)
		{
			return type;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0007F05E File Offset: 0x0007D25E
		public static bool IsType(MemberInfo member)
		{
			return member is Type;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0007F069 File Offset: 0x0007D269
		public static Type AsType(MemberInfo member)
		{
			return (Type)member;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0007F071 File Offset: 0x0007D271
		public static Type Resolve(this Type type)
		{
			return type;
		}

		// Token: 0x040015AA RID: 5546
		public static Type[] EmptyTypes = new Type[0];

		// Token: 0x040015AB RID: 5547
		private static IDictionary<fsPortableReflection.AttributeQuery, Attribute> _cachedAttributeQueries = new Dictionary<fsPortableReflection.AttributeQuery, Attribute>(new fsPortableReflection.AttributeQueryComparator());

		// Token: 0x040015AC RID: 5548
		private static BindingFlags DeclaredFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x02000C4B RID: 3147
		private struct AttributeQuery
		{
			// Token: 0x04004D6C RID: 19820
			public MemberInfo MemberInfo;

			// Token: 0x04004D6D RID: 19821
			public Type AttributeType;
		}

		// Token: 0x02000C4C RID: 3148
		private class AttributeQueryComparator : IEqualityComparer<fsPortableReflection.AttributeQuery>
		{
			// Token: 0x06006BD9 RID: 27609 RVA: 0x002FAE3B File Offset: 0x002F903B
			public bool Equals(fsPortableReflection.AttributeQuery x, fsPortableReflection.AttributeQuery y)
			{
				return x.MemberInfo == y.MemberInfo && x.AttributeType == y.AttributeType;
			}

			// Token: 0x06006BDA RID: 27610 RVA: 0x002FAE63 File Offset: 0x002F9063
			public int GetHashCode(fsPortableReflection.AttributeQuery obj)
			{
				return obj.MemberInfo.GetHashCode() + 17 * obj.AttributeType.GetHashCode();
			}
		}
	}
}
