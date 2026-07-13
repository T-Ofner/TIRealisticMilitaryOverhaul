using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ModestTree
{
	// Token: 0x02000008 RID: 8
	public static class TypeExtensions
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00002CC3 File Offset: 0x00000EC3
		public static bool DerivesFrom<T>(this Type a)
		{
			return a.DerivesFrom(typeof(T));
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002CD5 File Offset: 0x00000ED5
		public static bool DerivesFrom(this Type a, Type b)
		{
			return b != a && a.DerivesFromOrEqual(b);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002CE9 File Offset: 0x00000EE9
		public static bool DerivesFromOrEqual<T>(this Type a)
		{
			return a.DerivesFromOrEqual(typeof(T));
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002CFB File Offset: 0x00000EFB
		public static bool DerivesFromOrEqual(this Type a, Type b)
		{
			return b == a || b.IsAssignableFrom(a);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002D10 File Offset: 0x00000F10
		public static bool IsAssignableToGenericType(Type givenType, Type genericType)
		{
			foreach (Type type in givenType.GetInterfaces())
			{
				if (type.IsGenericType && type.GetGenericTypeDefinition() == genericType)
				{
					return true;
				}
			}
			if (givenType.IsGenericType && givenType.GetGenericTypeDefinition() == genericType)
			{
				return true;
			}
			Type baseType = givenType.BaseType;
			return !(baseType == null) && TypeExtensions.IsAssignableToGenericType(baseType, genericType);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002D7F File Offset: 0x00000F7F
		public static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002D87 File Offset: 0x00000F87
		public static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002D8F File Offset: 0x00000F8F
		public static MethodInfo[] DeclaredInstanceMethods(this Type type)
		{
			return type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002D99 File Offset: 0x00000F99
		public static PropertyInfo[] DeclaredInstanceProperties(this Type type)
		{
			return type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002DA3 File Offset: 0x00000FA3
		public static FieldInfo[] DeclaredInstanceFields(this Type type)
		{
			return type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002DAD File Offset: 0x00000FAD
		public static Type BaseType(this Type type)
		{
			return type.BaseType;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002DB5 File Offset: 0x00000FB5
		public static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002DBD File Offset: 0x00000FBD
		public static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002DC5 File Offset: 0x00000FC5
		public static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002DCD File Offset: 0x00000FCD
		public static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00002DD5 File Offset: 0x00000FD5
		public static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002DDD File Offset: 0x00000FDD
		public static MethodInfo Method(this Delegate del)
		{
			return del.Method;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002DE5 File Offset: 0x00000FE5
		public static Type[] GenericArguments(this Type type)
		{
			return type.GetGenericArguments();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002DED File Offset: 0x00000FED
		public static Type[] Interfaces(this Type type)
		{
			return type.GetInterfaces();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002DF5 File Offset: 0x00000FF5
		public static ConstructorInfo[] Constructors(this Type type)
		{
			return type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002DFF File Offset: 0x00000FFF
		public static object GetDefaultValue(this Type type)
		{
			if (type.IsValueType())
			{
				return Activator.CreateInstance(type);
			}
			return null;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00002E14 File Offset: 0x00001014
		public static string GetSimpleName(this Type type)
		{
			string name = type.Name;
			int num = name.IndexOf("`");
			if (num == -1)
			{
				return name;
			}
			return name.Substring(0, num);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002E42 File Offset: 0x00001042
		public static IEnumerable<Type> GetParentTypes(this Type type)
		{
			if (type == null || type.BaseType() == null || type == typeof(object) || type.BaseType() == typeof(object))
			{
				yield break;
			}
			yield return type.BaseType();
			foreach (Type type2 in type.BaseType().GetParentTypes())
			{
				yield return type2;
			}
			IEnumerator<Type> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00002E52 File Offset: 0x00001052
		public static bool IsClosedGenericType(this Type type)
		{
			return type.IsGenericType() && type != type.GetGenericTypeDefinition();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002E6A File Offset: 0x0000106A
		public static bool IsOpenGenericType(this Type type)
		{
			return type.IsGenericType() && type == type.GetGenericTypeDefinition();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002E82 File Offset: 0x00001082
		public static IEnumerable<FieldInfo> GetAllInstanceFields(this Type type)
		{
			foreach (FieldInfo fieldInfo in type.DeclaredInstanceFields())
			{
				yield return fieldInfo;
			}
			FieldInfo[] array = null;
			if (type.BaseType() != null && type.BaseType() != typeof(object))
			{
				foreach (FieldInfo fieldInfo2 in type.BaseType().GetAllInstanceFields())
				{
					yield return fieldInfo2;
				}
				IEnumerator<FieldInfo> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00002E92 File Offset: 0x00001092
		public static IEnumerable<PropertyInfo> GetAllInstanceProperties(this Type type)
		{
			foreach (PropertyInfo propertyInfo in type.DeclaredInstanceProperties())
			{
				yield return propertyInfo;
			}
			PropertyInfo[] array = null;
			if (type.BaseType() != null && type.BaseType() != typeof(object))
			{
				foreach (PropertyInfo propertyInfo2 in type.BaseType().GetAllInstanceProperties())
				{
					yield return propertyInfo2;
				}
				IEnumerator<PropertyInfo> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00002EA2 File Offset: 0x000010A2
		public static IEnumerable<MethodInfo> GetAllInstanceMethods(this Type type)
		{
			foreach (MethodInfo methodInfo in type.DeclaredInstanceMethods())
			{
				yield return methodInfo;
			}
			MethodInfo[] array = null;
			if (type.BaseType() != null && type.BaseType() != typeof(object))
			{
				foreach (MethodInfo methodInfo2 in type.BaseType().GetAllInstanceMethods())
				{
					yield return methodInfo2;
				}
				IEnumerator<MethodInfo> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00002EB4 File Offset: 0x000010B4
		public static string Name(this Type type)
		{
			if (type.IsArray)
			{
				return string.Format("{0}[]", type.GetElementType().Name());
			}
			return ((type.DeclaringType == null) ? "" : (type.DeclaringType.Name() + ".")) + TypeExtensions.GetCSharpTypeName(type.Name);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002F1C File Offset: 0x0000111C
		private static string GetCSharpTypeName(string typeName)
		{
			if (typeName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(typeName);
				if (num <= 2711245919U)
				{
					if (num <= 765439473U)
					{
						if (num != 697196164U)
						{
							if (num != 765439473U)
							{
								return typeName;
							}
							if (!(typeName == "Int16"))
							{
								return typeName;
							}
							return "short";
						}
						else
						{
							if (!(typeName == "Int64"))
							{
								return typeName;
							}
							return "long";
						}
					}
					else if (num != 1615808600U)
					{
						if (num != 2386971688U)
						{
							if (num != 2711245919U)
							{
								return typeName;
							}
							if (!(typeName == "Int32"))
							{
								return typeName;
							}
							return "int";
						}
						else if (!(typeName == "Double"))
						{
							return typeName;
						}
					}
					else if (!(typeName == "String"))
					{
						return typeName;
					}
				}
				else if (num <= 3409549631U)
				{
					if (num != 2779444460U)
					{
						if (num != 3370340735U)
						{
							if (num != 3409549631U)
							{
								return typeName;
							}
							if (!(typeName == "Byte"))
							{
								return typeName;
							}
						}
						else if (!(typeName == "Void"))
						{
							return typeName;
						}
					}
					else if (!(typeName == "Decimal"))
					{
						return typeName;
					}
				}
				else if (num != 3851314394U)
				{
					if (num != 3969205087U)
					{
						if (num != 4051133705U)
						{
							return typeName;
						}
						if (!(typeName == "Single"))
						{
							return typeName;
						}
						return "float";
					}
					else
					{
						if (!(typeName == "Boolean"))
						{
							return typeName;
						}
						return "bool";
					}
				}
				else if (!(typeName == "Object"))
				{
					return typeName;
				}
				return typeName.ToLower();
			}
			return typeName;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000030AF File Offset: 0x000012AF
		public static T GetAttribute<T>(this MemberInfo provider) where T : Attribute
		{
			return provider.AllAttributes<T>().Single<T>();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000030BC File Offset: 0x000012BC
		public static T TryGetAttribute<T>(this MemberInfo provider) where T : Attribute
		{
			return provider.AllAttributes<T>().OnlyOrDefault<T>();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000030C9 File Offset: 0x000012C9
		public static bool HasAttribute(this MemberInfo provider, params Type[] attributeTypes)
		{
			return provider.AllAttributes(attributeTypes).Any<Attribute>();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000030D7 File Offset: 0x000012D7
		public static bool HasAttribute<T>(this MemberInfo provider) where T : Attribute
		{
			return provider.AllAttributes(new Type[] { typeof(T) }).Any<Attribute>();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000030F7 File Offset: 0x000012F7
		public static IEnumerable<T> AllAttributes<T>(this MemberInfo provider) where T : Attribute
		{
			return provider.AllAttributes(new Type[] { typeof(T) }).Cast<T>();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003118 File Offset: 0x00001318
		public static IEnumerable<Attribute> AllAttributes(this MemberInfo provider, params Type[] attributeTypes)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(provider, typeof(Attribute), true);
			if (attributeTypes.Length == 0)
			{
				return customAttributes;
			}
			return customAttributes.Where<Attribute>((Attribute a) => attributeTypes.Any<Type>((Type x) => a.GetType().DerivesFromOrEqual(x)));
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003161 File Offset: 0x00001361
		public static bool HasAttribute(this ParameterInfo provider, params Type[] attributeTypes)
		{
			return provider.AllAttributes(attributeTypes).Any<Attribute>();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000316F File Offset: 0x0000136F
		public static bool HasAttribute<T>(this ParameterInfo provider) where T : Attribute
		{
			return provider.AllAttributes(new Type[] { typeof(T) }).Any<Attribute>();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000318F File Offset: 0x0000138F
		public static IEnumerable<T> AllAttributes<T>(this ParameterInfo provider) where T : Attribute
		{
			return provider.AllAttributes(new Type[] { typeof(T) }).Cast<T>();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000031B0 File Offset: 0x000013B0
		public static IEnumerable<Attribute> AllAttributes(this ParameterInfo provider, params Type[] attributeTypes)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(provider, typeof(Attribute), true);
			if (attributeTypes.Length == 0)
			{
				return customAttributes;
			}
			return customAttributes.Where<Attribute>((Attribute a) => attributeTypes.Any<Type>((Type x) => a.GetType().DerivesFromOrEqual(x)));
		}
	}
}
