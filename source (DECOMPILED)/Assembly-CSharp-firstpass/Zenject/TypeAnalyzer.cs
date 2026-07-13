using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000172 RID: 370
	public static class TypeAnalyzer
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x00013FD3 File Offset: 0x000121D3
		public static ZenjectTypeInfo GetInfo<T>()
		{
			return TypeAnalyzer.GetInfo(typeof(T));
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00013FE4 File Offset: 0x000121E4
		public static ZenjectTypeInfo GetInfo(Type type)
		{
			Assert.That(!type.IsAbstract(), "Tried to analyze abstract type '{0}'.  This is not currently allowed.", type);
			ZenjectTypeInfo zenjectTypeInfo;
			if (!TypeAnalyzer._typeInfo.TryGetValue(type, out zenjectTypeInfo))
			{
				zenjectTypeInfo = TypeAnalyzer.CreateTypeInfo(type);
				TypeAnalyzer._typeInfo.Add(type, zenjectTypeInfo);
			}
			return zenjectTypeInfo;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00014028 File Offset: 0x00012228
		private static ZenjectTypeInfo CreateTypeInfo(Type type)
		{
			ConstructorInfo injectConstructor = TypeAnalyzer.GetInjectConstructor(type);
			return new ZenjectTypeInfo(type, TypeAnalyzer.GetPostInjectMethods(type), injectConstructor, TypeAnalyzer.GetFieldInjectables(type).ToList<InjectableInfo>(), TypeAnalyzer.GetPropertyInjectables(type).ToList<InjectableInfo>(), TypeAnalyzer.GetConstructorInjectables(type, injectConstructor).ToList<InjectableInfo>());
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0001406C File Offset: 0x0001226C
		private static IEnumerable<InjectableInfo> GetConstructorInjectables(Type parentType, ConstructorInfo constructorInfo)
		{
			if (constructorInfo == null)
			{
				return Enumerable.Empty<InjectableInfo>();
			}
			return from paramInfo in constructorInfo.GetParameters()
				select TypeAnalyzer.CreateInjectableInfoForParam(parentType, paramInfo);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000140AC File Offset: 0x000122AC
		private static InjectableInfo CreateInjectableInfoForParam(Type parentType, ParameterInfo paramInfo)
		{
			List<InjectAttributeBase> list = paramInfo.AllAttributes<InjectAttributeBase>().ToList<InjectAttributeBase>();
			Assert.That(list.Count <= 1, "Found multiple 'Inject' attributes on type parameter '{0}' of type '{1}'.  Parameter should only have one", paramInfo.Name, parentType);
			InjectAttributeBase injectAttributeBase = list.SingleOrDefault<InjectAttributeBase>();
			object obj = null;
			bool flag = false;
			InjectSources injectSources = InjectSources.Any;
			if (injectAttributeBase != null)
			{
				obj = injectAttributeBase.Id;
				flag = injectAttributeBase.Optional;
				injectSources = injectAttributeBase.Source;
			}
			bool flag2 = (paramInfo.Attributes & ParameterAttributes.HasDefault) == ParameterAttributes.HasDefault;
			return new InjectableInfo(flag2 || flag, obj, paramInfo.Name, paramInfo.ParameterType, parentType, null, flag2 ? paramInfo.DefaultValue : null, injectSources);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00014140 File Offset: 0x00012340
		private static List<PostInjectableInfo> GetPostInjectMethods(Type type)
		{
			IEnumerable<MethodInfo> enumerable = (from x in type.GetAllInstanceMethods()
				where x.GetCustomAttributes(typeof(InjectAttribute), false).Any<object>()
				select x).ToList<MethodInfo>();
			List<Type> heirarchyList = type.Yield<Type>().Concat<Type>(type.GetParentTypes()).Reverse<Type>()
				.ToList<Type>();
			IEnumerable<MethodInfo> enumerable2 = enumerable.OrderBy<MethodInfo, int>((MethodInfo x) => heirarchyList.IndexOf(x.DeclaringType));
			List<PostInjectableInfo> list = new List<PostInjectableInfo>();
			Func<ParameterInfo, InjectableInfo> <>9__2;
			foreach (MethodInfo methodInfo in enumerable2)
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				InjectAttribute injectAttribute = methodInfo.AllAttributes<InjectAttribute>().Single<InjectAttribute>();
				Assert.That(!injectAttribute.Optional && injectAttribute.Id == null && injectAttribute.Source == InjectSources.Any, "Parameters of InjectAttribute do not apply to constructors and methods");
				List<PostInjectableInfo> list2 = list;
				MethodInfo methodInfo2 = methodInfo;
				IEnumerable<ParameterInfo> enumerable3 = parameters;
				Func<ParameterInfo, InjectableInfo> func;
				if ((func = <>9__2) == null)
				{
					func = (<>9__2 = (ParameterInfo paramInfo) => TypeAnalyzer.CreateInjectableInfoForParam(type, paramInfo));
				}
				list2.Add(new PostInjectableInfo(methodInfo2, enumerable3.Select<ParameterInfo, InjectableInfo>(func).ToList<InjectableInfo>()));
			}
			return list;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00014280 File Offset: 0x00012480
		private static IEnumerable<InjectableInfo> GetPropertyInjectables(Type type)
		{
			IEnumerable<PropertyInfo> enumerable = from x in type.GetAllInstanceProperties()
				where x.HasAttribute(new Type[] { typeof(InjectAttributeBase) })
				select x;
			foreach (PropertyInfo propertyInfo in enumerable)
			{
				yield return TypeAnalyzer.CreateForMember(propertyInfo, type);
			}
			IEnumerator<PropertyInfo> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00014290 File Offset: 0x00012490
		private static IEnumerable<InjectableInfo> GetFieldInjectables(Type type)
		{
			IEnumerable<FieldInfo> enumerable = from x in type.GetAllInstanceFields()
				where x.HasAttribute(new Type[] { typeof(InjectAttributeBase) })
				select x;
			foreach (FieldInfo fieldInfo in enumerable)
			{
				yield return TypeAnalyzer.CreateForMember(fieldInfo, type);
			}
			IEnumerator<FieldInfo> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000142A0 File Offset: 0x000124A0
		private static IEnumerable<FieldInfo> GetAllFields(Type t, BindingFlags flags)
		{
			if (t == null)
			{
				return Enumerable.Empty<FieldInfo>();
			}
			return t.GetFields(flags).Concat<FieldInfo>(TypeAnalyzer.GetAllFields(t.BaseType, flags)).Distinct<FieldInfo>();
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000142D0 File Offset: 0x000124D0
		private static Action<object, object> GetOnlyPropertySetter(Type parentType, string propertyName)
		{
			Assert.That(parentType != null);
			Assert.That(!string.IsNullOrEmpty(propertyName));
			List<FieldInfo> list = TypeAnalyzer.GetAllFields(parentType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).ToList<FieldInfo>();
			List<FieldInfo> writeableFields = list.Where<FieldInfo>((FieldInfo f) => f.Name == string.Format("<{0}>k__BackingField", propertyName)).ToList<FieldInfo>();
			if (!writeableFields.Any<FieldInfo>())
			{
				throw new ZenjectException(string.Format("Can't find backing field for get only property {0} on {1}.\r\n{2}", propertyName, parentType.FullName, string.Join(";", list.Select<FieldInfo, string>((FieldInfo f) => f.Name).ToArray<string>())));
			}
			return delegate(object injectable, object value)
			{
				writeableFields.ForEach(delegate(FieldInfo f)
				{
					f.SetValue(injectable, value);
				});
			};
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000143A0 File Offset: 0x000125A0
		private static InjectableInfo CreateForMember(MemberInfo memInfo, Type parentType)
		{
			List<InjectAttributeBase> list = memInfo.AllAttributes<InjectAttributeBase>().ToList<InjectAttributeBase>();
			Assert.That(list.Count <= 1, "Found multiple 'Inject' attributes on type field '{0}' of type '{1}'.  Field should only container one Inject attribute", memInfo.Name, parentType);
			InjectAttributeBase injectAttributeBase = list.SingleOrDefault<InjectAttributeBase>();
			object obj = null;
			bool flag = false;
			InjectSources injectSources = InjectSources.Any;
			if (injectAttributeBase != null)
			{
				obj = injectAttributeBase.Id;
				flag = injectAttributeBase.Optional;
				injectSources = injectAttributeBase.Source;
			}
			Action<object, object> action;
			Type type;
			if (memInfo is FieldInfo)
			{
				FieldInfo fieldInfo = (FieldInfo)memInfo;
				action = delegate(object injectable, object value)
				{
					fieldInfo.SetValue(injectable, value);
				};
				type = fieldInfo.FieldType;
			}
			else
			{
				Assert.That(memInfo is PropertyInfo);
				PropertyInfo propInfo = (PropertyInfo)memInfo;
				type = propInfo.PropertyType;
				if (propInfo.CanWrite)
				{
					action = delegate(object injectable, object value)
					{
						propInfo.SetValue(injectable, value, null);
					};
				}
				else
				{
					action = TypeAnalyzer.GetOnlyPropertySetter(parentType, propInfo.Name);
				}
			}
			return new InjectableInfo(flag, obj, memInfo.Name, type, parentType, action, null, injectSources);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x000144A8 File Offset: 0x000126A8
		private static ConstructorInfo GetInjectConstructor(Type parentType)
		{
			ConstructorInfo[] array = parentType.Constructors();
			if (array.IsEmpty<ConstructorInfo>())
			{
				return null;
			}
			if (!array.HasMoreThan<ConstructorInfo>(1))
			{
				return array[0];
			}
			ConstructorInfo constructorInfo = array.Where<ConstructorInfo>((ConstructorInfo c) => c.HasAttribute<InjectAttribute>()).SingleOrDefault<ConstructorInfo>();
			if (constructorInfo != null)
			{
				return constructorInfo;
			}
			ConstructorInfo constructorInfo2 = array.Where<ConstructorInfo>((ConstructorInfo x) => !x.IsPrivate).OnlyOrDefault<ConstructorInfo>();
			if (constructorInfo2 != null)
			{
				return constructorInfo2;
			}
			return null;
		}

		// Token: 0x040001EC RID: 492
		private static Dictionary<Type, ZenjectTypeInfo> _typeInfo = new Dictionary<Type, ZenjectTypeInfo>();
	}
}
