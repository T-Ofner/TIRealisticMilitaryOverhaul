using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;

namespace HarmonyLib
{
	// Token: 0x020000AA RID: 170
	public static class AccessToolsExtensions
	{
		// Token: 0x0600037F RID: 895 RVA: 0x00012CF9 File Offset: 0x00010EF9
		public static IEnumerable<Type> InnerTypes(this Type type)
		{
			return AccessTools.InnerTypes(type);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00012D01 File Offset: 0x00010F01
		public static T FindIncludingBaseTypes<T>(this Type type, Func<Type, T> func) where T : class
		{
			return AccessTools.FindIncludingBaseTypes<T>(type, func);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00012D0A File Offset: 0x00010F0A
		public static T FindIncludingInnerTypes<T>(this Type type, Func<Type, T> func) where T : class
		{
			return AccessTools.FindIncludingInnerTypes<T>(type, func);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00012D13 File Offset: 0x00010F13
		public static FieldInfo DeclaredField(this Type type, string name)
		{
			return AccessTools.DeclaredField(type, name);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00012D1C File Offset: 0x00010F1C
		public static FieldInfo Field(this Type type, string name)
		{
			return AccessTools.Field(type, name);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00012D25 File Offset: 0x00010F25
		public static FieldInfo DeclaredField(this Type type, int idx)
		{
			return AccessTools.DeclaredField(type, idx);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00012D2E File Offset: 0x00010F2E
		public static PropertyInfo DeclaredProperty(this Type type, string name)
		{
			return AccessTools.DeclaredProperty(type, name);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00012D37 File Offset: 0x00010F37
		public static PropertyInfo DeclaredIndexer(this Type type, Type[] parameters = null)
		{
			return AccessTools.DeclaredIndexer(type, parameters);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00012D40 File Offset: 0x00010F40
		public static MethodInfo DeclaredPropertyGetter(this Type type, string name)
		{
			return AccessTools.DeclaredPropertyGetter(type, name);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00012D49 File Offset: 0x00010F49
		public static MethodInfo DeclaredIndexerGetter(this Type type, Type[] parameters = null)
		{
			return AccessTools.DeclaredIndexerGetter(type, parameters);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00012D52 File Offset: 0x00010F52
		public static MethodInfo DeclaredPropertySetter(this Type type, string name)
		{
			return AccessTools.DeclaredPropertySetter(type, name);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00012D5B File Offset: 0x00010F5B
		public static MethodInfo DeclaredIndexerSetter(this Type type, Type[] parameters)
		{
			return AccessTools.DeclaredIndexerSetter(type, parameters);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00012D64 File Offset: 0x00010F64
		public static PropertyInfo Property(this Type type, string name)
		{
			return AccessTools.Property(type, name);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00012D6D File Offset: 0x00010F6D
		public static PropertyInfo Indexer(this Type type, Type[] parameters = null)
		{
			return AccessTools.Indexer(type, parameters);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00012D76 File Offset: 0x00010F76
		public static MethodInfo PropertyGetter(this Type type, string name)
		{
			return AccessTools.PropertyGetter(type, name);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00012D7F File Offset: 0x00010F7F
		public static MethodInfo IndexerGetter(this Type type, Type[] parameters = null)
		{
			return AccessTools.IndexerGetter(type, parameters);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00012D88 File Offset: 0x00010F88
		public static MethodInfo PropertySetter(this Type type, string name)
		{
			return AccessTools.PropertySetter(type, name);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00012D91 File Offset: 0x00010F91
		public static MethodInfo IndexerSetter(this Type type, Type[] parameters = null)
		{
			return AccessTools.IndexerSetter(type, parameters);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00012D9A File Offset: 0x00010F9A
		public static MethodInfo DeclaredMethod(this Type type, string name, Type[] parameters = null, Type[] generics = null)
		{
			return AccessTools.DeclaredMethod(type, name, parameters, generics);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00012DA5 File Offset: 0x00010FA5
		public static MethodInfo Method(this Type type, string name, Type[] parameters = null, Type[] generics = null)
		{
			return AccessTools.Method(type, name, parameters, generics);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00012DB0 File Offset: 0x00010FB0
		public static List<string> GetMethodNames(this Type type)
		{
			return AccessTools.GetMethodNames(type);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00012DB8 File Offset: 0x00010FB8
		public static List<string> GetFieldNames(this Type type)
		{
			return AccessTools.GetFieldNames(type);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00012DC0 File Offset: 0x00010FC0
		public static List<string> GetPropertyNames(this Type type)
		{
			return AccessTools.GetPropertyNames(type);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00012DC8 File Offset: 0x00010FC8
		public static ConstructorInfo DeclaredConstructor(this Type type, Type[] parameters = null, bool searchForStatic = false)
		{
			return AccessTools.DeclaredConstructor(type, parameters, searchForStatic);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00012DD2 File Offset: 0x00010FD2
		public static ConstructorInfo Constructor(this Type type, Type[] parameters = null, bool searchForStatic = false)
		{
			return AccessTools.Constructor(type, parameters, searchForStatic);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00012DDC File Offset: 0x00010FDC
		public static List<ConstructorInfo> GetDeclaredConstructors(this Type type, bool? searchForStatic = null)
		{
			return AccessTools.GetDeclaredConstructors(type, searchForStatic);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00012DE5 File Offset: 0x00010FE5
		public static List<MethodInfo> GetDeclaredMethods(this Type type)
		{
			return AccessTools.GetDeclaredMethods(type);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00012DED File Offset: 0x00010FED
		public static List<PropertyInfo> GetDeclaredProperties(this Type type)
		{
			return AccessTools.GetDeclaredProperties(type);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00012DF5 File Offset: 0x00010FF5
		public static List<FieldInfo> GetDeclaredFields(this Type type)
		{
			return AccessTools.GetDeclaredFields(type);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00012DFD File Offset: 0x00010FFD
		public static Type Inner(this Type type, string name)
		{
			return AccessTools.Inner(type, name);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00012E06 File Offset: 0x00011006
		public static Type FirstInner(this Type type, Func<Type, bool> predicate)
		{
			return AccessTools.FirstInner(type, predicate);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00012E0F File Offset: 0x0001100F
		public static MethodInfo FirstMethod(this Type type, Func<MethodInfo, bool> predicate)
		{
			return AccessTools.FirstMethod(type, predicate);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00012E18 File Offset: 0x00011018
		public static ConstructorInfo FirstConstructor(this Type type, Func<ConstructorInfo, bool> predicate)
		{
			return AccessTools.FirstConstructor(type, predicate);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00012E21 File Offset: 0x00011021
		public static PropertyInfo FirstProperty(this Type type, Func<PropertyInfo, bool> predicate)
		{
			return AccessTools.FirstProperty(type, predicate);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00012E2A File Offset: 0x0001102A
		public static AccessTools.FieldRef<object, F> FieldRefAccess<F>(this Type type, string fieldName)
		{
			return AccessTools.FieldRefAccess<F>(type, fieldName);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00012E33 File Offset: 0x00011033
		public static ref F StaticFieldRefAccess<F>(this Type type, string fieldName)
		{
			return AccessTools.StaticFieldRefAccess<F>(type, fieldName);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00012E3C File Offset: 0x0001103C
		public static void ThrowMissingMemberException(this Type type, params string[] names)
		{
			AccessTools.ThrowMissingMemberException(type, names);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00012E45 File Offset: 0x00011045
		public static object GetDefaultValue(this Type type)
		{
			return AccessTools.GetDefaultValue(type);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00012E4D File Offset: 0x0001104D
		public static object CreateInstance(this Type type)
		{
			return AccessTools.CreateInstance(type);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00012E55 File Offset: 0x00011055
		public static bool IsStruct(this Type type)
		{
			return AccessTools.IsStruct(type);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00012E5D File Offset: 0x0001105D
		public static bool IsClass(this Type type)
		{
			return AccessTools.IsClass(type);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00012E65 File Offset: 0x00011065
		public static bool IsValue(this Type type)
		{
			return AccessTools.IsValue(type);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00012E6D File Offset: 0x0001106D
		public static bool IsInteger(this Type type)
		{
			return AccessTools.IsInteger(type);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00012E75 File Offset: 0x00011075
		public static bool IsFloatingPoint(this Type type)
		{
			return AccessTools.IsFloatingPoint(type);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00012E7D File Offset: 0x0001107D
		public static bool IsNumber(this Type type)
		{
			return AccessTools.IsNumber(type);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00012E85 File Offset: 0x00011085
		public static bool IsVoid(this Type type)
		{
			return AccessTools.IsVoid(type);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00012E8D File Offset: 0x0001108D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool IsStatic(this Type type)
		{
			return AccessTools.IsStatic(type);
		}
	}
}
