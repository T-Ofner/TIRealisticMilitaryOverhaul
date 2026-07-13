using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace ModestTree.Util
{
	// Token: 0x02000014 RID: 20
	public static class ReflectionUtil
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00003201 File Offset: 0x00001401
		public static bool IsGenericList(Type type)
		{
			return type.IsGenericType() && (type.GetGenericTypeDefinition() == typeof(List<>) || type.GetGenericTypeDefinition() == typeof(IList<>));
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000323B File Offset: 0x0000143B
		public static bool IsGenericList(Type type, out Type contentsType)
		{
			if (ReflectionUtil.IsGenericList(type))
			{
				contentsType = type.GenericArguments().Single<Type>();
				return true;
			}
			contentsType = null;
			return false;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003258 File Offset: 0x00001458
		public static IList CreateGenericList(Type elementType, object[] contentsAsObj)
		{
			IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(new Type[] { elementType }));
			foreach (object obj in contentsAsObj)
			{
				if (obj != null)
				{
					bool flag = obj.GetType().DerivesFromOrEqual(elementType);
					string[] array = new string[5];
					array[0] = "Wrong type when creating generic list, expected something assignable from '";
					array[1] = ((elementType != null) ? elementType.ToString() : null);
					array[2] = "', but found '";
					int num = 3;
					Type type = obj.GetType();
					array[num] = ((type != null) ? type.ToString() : null);
					array[4] = "'";
					Assert.That(flag, string.Concat(array));
				}
				list.Add(obj);
			}
			return list;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00003304 File Offset: 0x00001504
		public static IDictionary CreateGenericDictionary(Type keyType, Type valueType, object[] keysAsObj, object[] valuesAsObj)
		{
			Assert.That(keysAsObj.Length == valuesAsObj.Length);
			IDictionary dictionary = (IDictionary)Activator.CreateInstance(typeof(Dictionary<, >).MakeGenericType(new Type[] { keyType, valueType }));
			for (int i = 0; i < keysAsObj.Length; i++)
			{
				dictionary.Add(keysAsObj[i], valuesAsObj[i]);
			}
			return dictionary;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00003364 File Offset: 0x00001564
		public static object DowncastList<TFrom, TTo>(IEnumerable<TFrom> fromList) where TTo : class, TFrom
		{
			List<TTo> list = new List<TTo>();
			foreach (TFrom tfrom in fromList)
			{
				list.Add(tfrom as TTo);
			}
			return list;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000033C4 File Offset: 0x000015C4
		public static IEnumerable<ReflectionUtil.IMemberInfo> GetFieldsAndProperties<T>(BindingFlags flags)
		{
			return ReflectionUtil.GetFieldsAndProperties(typeof(T), flags);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000033D6 File Offset: 0x000015D6
		public static IEnumerable<ReflectionUtil.IMemberInfo> GetFieldsAndProperties(Type type, BindingFlags flags)
		{
			foreach (PropertyInfo propertyInfo in type.GetProperties(flags))
			{
				yield return new ReflectionUtil.PropertyMemberInfo(propertyInfo);
			}
			PropertyInfo[] array = null;
			foreach (FieldInfo fieldInfo in type.GetFields(flags))
			{
				yield return new ReflectionUtil.FieldMemberInfo(fieldInfo);
			}
			FieldInfo[] array2 = null;
			yield break;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000033ED File Offset: 0x000015ED
		public static string ToDebugString(this MethodInfo method)
		{
			return "{0}.{1}".Fmt(new object[]
			{
				method.DeclaringType.Name(),
				method.Name
			});
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00003416 File Offset: 0x00001616
		public static string ToDebugString(this Action action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003423 File Offset: 0x00001623
		public static string ToDebugString<TParam1>(this Action<TParam1> action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00003430 File Offset: 0x00001630
		public static string ToDebugString<TParam1, TParam2>(this Action<TParam1, TParam2> action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000343D File Offset: 0x0000163D
		public static string ToDebugString<TParam1, TParam2, TParam3>(this Action<TParam1, TParam2, TParam3> action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000344A File Offset: 0x0000164A
		public static string ToDebugString<TParam1, TParam2, TParam3, TParam4>(this Action<TParam1, TParam2, TParam3, TParam4> action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00003457 File Offset: 0x00001657
		public static string ToDebugString<TParam1, TParam2, TParam3, TParam4, TParam5>(this Action<TParam1, TParam2, TParam3, TParam4, TParam5> action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003464 File Offset: 0x00001664
		public static string ToDebugString<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6>(this Action<TParam1, TParam2, TParam3, TParam4, TParam5, TParam6> action)
		{
			return action.Method.ToDebugString();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003471 File Offset: 0x00001671
		public static string ToDebugString<TParam1>(this Func<TParam1> func)
		{
			return func.Method.ToDebugString();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000347E File Offset: 0x0000167E
		public static string ToDebugString<TParam1, TParam2>(this Func<TParam1, TParam2> func)
		{
			return func.Method.ToDebugString();
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000348B File Offset: 0x0000168B
		public static string ToDebugString<TParam1, TParam2, TParam3>(this Func<TParam1, TParam2, TParam3> func)
		{
			return func.Method.ToDebugString();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003498 File Offset: 0x00001698
		public static string ToDebugString<TParam1, TParam2, TParam3, TParam4>(this Func<TParam1, TParam2, TParam3, TParam4> func)
		{
			return func.Method.ToDebugString();
		}

		// Token: 0x02000192 RID: 402
		public interface IMemberInfo
		{
			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000846 RID: 2118
			Type MemberType { get; }

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000847 RID: 2119
			string MemberName { get; }

			// Token: 0x06000848 RID: 2120
			object GetValue(object instance);

			// Token: 0x06000849 RID: 2121
			void SetValue(object instance, object value);
		}

		// Token: 0x02000193 RID: 403
		public class PropertyMemberInfo : ReflectionUtil.IMemberInfo
		{
			// Token: 0x0600084A RID: 2122 RVA: 0x00016258 File Offset: 0x00014458
			public PropertyMemberInfo(PropertyInfo propInfo)
			{
				this._propInfo = propInfo;
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x0600084B RID: 2123 RVA: 0x00016267 File Offset: 0x00014467
			public Type MemberType
			{
				get
				{
					return this._propInfo.PropertyType;
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600084C RID: 2124 RVA: 0x00016274 File Offset: 0x00014474
			public string MemberName
			{
				get
				{
					return this._propInfo.Name;
				}
			}

			// Token: 0x0600084D RID: 2125 RVA: 0x00016284 File Offset: 0x00014484
			public object GetValue(object instance)
			{
				object obj;
				try
				{
					if (Application.platform == RuntimePlatform.WebGLPlayer)
					{
						obj = this._propInfo.GetGetMethod().Invoke(instance, null);
					}
					else
					{
						obj = this._propInfo.GetValue(instance, null);
					}
				}
				catch (Exception ex)
				{
					throw new Exception("Error occurred while accessing property '{0}'".Fmt(new object[] { this._propInfo.Name }), ex);
				}
				return obj;
			}

			// Token: 0x0600084E RID: 2126 RVA: 0x000162F8 File Offset: 0x000144F8
			public void SetValue(object instance, object value)
			{
				this._propInfo.SetValue(instance, value, null);
			}

			// Token: 0x04000271 RID: 625
			private PropertyInfo _propInfo;
		}

		// Token: 0x02000194 RID: 404
		public class FieldMemberInfo : ReflectionUtil.IMemberInfo
		{
			// Token: 0x0600084F RID: 2127 RVA: 0x00016308 File Offset: 0x00014508
			public FieldMemberInfo(FieldInfo fieldInfo)
			{
				this._fieldInfo = fieldInfo;
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000850 RID: 2128 RVA: 0x00016317 File Offset: 0x00014517
			public Type MemberType
			{
				get
				{
					return this._fieldInfo.FieldType;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000851 RID: 2129 RVA: 0x00016324 File Offset: 0x00014524
			public string MemberName
			{
				get
				{
					return this._fieldInfo.Name;
				}
			}

			// Token: 0x06000852 RID: 2130 RVA: 0x00016331 File Offset: 0x00014531
			public object GetValue(object instance)
			{
				return this._fieldInfo.GetValue(instance);
			}

			// Token: 0x06000853 RID: 2131 RVA: 0x0001633F File Offset: 0x0001453F
			public void SetValue(object instance, object value)
			{
				this._fieldInfo.SetValue(instance, value);
			}

			// Token: 0x04000272 RID: 626
			private FieldInfo _fieldInfo;
		}
	}
}
