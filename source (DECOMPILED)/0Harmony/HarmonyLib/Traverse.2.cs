using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib
{
	// Token: 0x020001AF RID: 431
	public class Traverse
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x00017FB8 File Offset: 0x000161B8
		[MethodImpl(MethodImplOptions.Synchronized)]
		static Traverse()
		{
			if (Traverse.Cache == null)
			{
				Traverse.Cache = new AccessCache();
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00017FE0 File Offset: 0x000161E0
		public static Traverse Create(Type type)
		{
			return new Traverse(type);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00017FE8 File Offset: 0x000161E8
		public static Traverse Create<T>()
		{
			return Traverse.Create(typeof(T));
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00017FF9 File Offset: 0x000161F9
		public static Traverse Create(object root)
		{
			return new Traverse(root);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00018001 File Offset: 0x00016201
		public static Traverse CreateWithType(string name)
		{
			return new Traverse(AccessTools.TypeByName(name));
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00002B15 File Offset: 0x00000D15
		private Traverse()
		{
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0001800E File Offset: 0x0001620E
		public Traverse(Type type)
		{
			this._type = type;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0001801D File Offset: 0x0001621D
		public Traverse(object root)
		{
			this._root = root;
			this._type = ((root != null) ? root.GetType() : null);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0001803E File Offset: 0x0001623E
		private Traverse(object root, MemberInfo info, object[] index)
		{
			this._root = root;
			this._type = ((root != null) ? root.GetType() : null) ?? info.GetUnderlyingType();
			this._info = info;
			this._params = index;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00018077 File Offset: 0x00016277
		private Traverse(object root, MethodInfo method, object[] parameter)
		{
			this._root = root;
			this._type = method.ReturnType;
			this._method = method;
			this._params = parameter;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000180A0 File Offset: 0x000162A0
		public object GetValue()
		{
			if (this._info is FieldInfo)
			{
				return ((FieldInfo)this._info).GetValue(this._root);
			}
			if (this._info is PropertyInfo)
			{
				return ((PropertyInfo)this._info).GetValue(this._root, AccessTools.all, null, this._params, CultureInfo.CurrentCulture);
			}
			if (this._method != null)
			{
				return this._method.Invoke(this._root, this._params);
			}
			if (this._root == null && this._type != null)
			{
				return this._type;
			}
			return this._root;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00018144 File Offset: 0x00016344
		public T GetValue<T>()
		{
			object value = this.GetValue();
			if (value == null)
			{
				return default(T);
			}
			return (T)((object)value);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0001816B File Offset: 0x0001636B
		public object GetValue(params object[] arguments)
		{
			if (this._method == null)
			{
				throw new Exception("cannot get method value without method");
			}
			return this._method.Invoke(this._root, arguments);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00018192 File Offset: 0x00016392
		public T GetValue<T>(params object[] arguments)
		{
			if (this._method == null)
			{
				throw new Exception("cannot get method value without method");
			}
			return (T)((object)this._method.Invoke(this._root, arguments));
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000181C0 File Offset: 0x000163C0
		public Traverse SetValue(object value)
		{
			if (this._info is FieldInfo)
			{
				((FieldInfo)this._info).SetValue(this._root, value, AccessTools.all, null, CultureInfo.CurrentCulture);
			}
			if (this._info is PropertyInfo)
			{
				((PropertyInfo)this._info).SetValue(this._root, value, AccessTools.all, null, this._params, CultureInfo.CurrentCulture);
			}
			if (this._method != null)
			{
				throw new Exception("cannot set value of method " + this._method.FullDescription());
			}
			return this;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00018255 File Offset: 0x00016455
		public Type GetValueType()
		{
			if (this._info is FieldInfo)
			{
				return ((FieldInfo)this._info).FieldType;
			}
			if (this._info is PropertyInfo)
			{
				return ((PropertyInfo)this._info).PropertyType;
			}
			return null;
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00018294 File Offset: 0x00016494
		public bool IsField
		{
			get
			{
				return this._info is FieldInfo;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x000182A4 File Offset: 0x000164A4
		public bool IsProperty
		{
			get
			{
				return this._info is PropertyInfo;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x000182B4 File Offset: 0x000164B4
		public bool IsWriteable
		{
			get
			{
				FieldInfo fieldInfo = this._info as FieldInfo;
				if (fieldInfo != null)
				{
					bool flag = fieldInfo.IsLiteral && !fieldInfo.IsInitOnly && fieldInfo.IsStatic;
					bool flag2 = !fieldInfo.IsLiteral && fieldInfo.IsInitOnly && fieldInfo.IsStatic;
					return !flag && !flag2;
				}
				PropertyInfo propertyInfo = this._info as PropertyInfo;
				return propertyInfo != null && propertyInfo.CanWrite;
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00018328 File Offset: 0x00016528
		private Traverse Resolve()
		{
			if (this._root == null)
			{
				FieldInfo fieldInfo = this._info as FieldInfo;
				if (fieldInfo != null && fieldInfo.IsStatic)
				{
					return new Traverse(this.GetValue());
				}
				PropertyInfo propertyInfo = this._info as PropertyInfo;
				if (propertyInfo != null && propertyInfo.GetGetMethod().IsStatic)
				{
					return new Traverse(this.GetValue());
				}
				if (this._method != null && this._method.IsStatic)
				{
					return new Traverse(this.GetValue());
				}
				if (this._type != null)
				{
					return this;
				}
			}
			return new Traverse(this.GetValue());
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x000183C0 File Offset: 0x000165C0
		public Traverse Type(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (this._type == null)
			{
				return new Traverse();
			}
			Type type = AccessTools.Inner(this._type, name);
			if (type == null)
			{
				return new Traverse();
			}
			return new Traverse(type);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00018408 File Offset: 0x00016608
		public Traverse Field(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Traverse traverse = this.Resolve();
			if (traverse._type == null)
			{
				return new Traverse();
			}
			FieldInfo fieldInfo = Traverse.Cache.GetFieldInfo(traverse._type, name, AccessCache.MemberType.Any, false);
			if (fieldInfo == null)
			{
				return new Traverse();
			}
			if (!fieldInfo.IsStatic && traverse._root == null)
			{
				return new Traverse();
			}
			return new Traverse(traverse._root, fieldInfo, null);
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00018478 File Offset: 0x00016678
		public Traverse<T> Field<T>(string name)
		{
			return new Traverse<T>(this.Field(name));
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00018488 File Offset: 0x00016688
		public List<string> Fields()
		{
			Traverse traverse = this.Resolve();
			return AccessTools.GetFieldNames(traverse._type);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x000184A8 File Offset: 0x000166A8
		public Traverse Property(string name, object[] index = null)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Traverse traverse = this.Resolve();
			if (traverse._type == null)
			{
				return new Traverse();
			}
			PropertyInfo propertyInfo = Traverse.Cache.GetPropertyInfo(traverse._type, name, AccessCache.MemberType.Any, false);
			if (propertyInfo == null)
			{
				return new Traverse();
			}
			return new Traverse(traverse._root, propertyInfo, index);
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00018502 File Offset: 0x00016702
		public Traverse<T> Property<T>(string name, object[] index = null)
		{
			return new Traverse<T>(this.Property(name, index));
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00018514 File Offset: 0x00016714
		public List<string> Properties()
		{
			Traverse traverse = this.Resolve();
			return AccessTools.GetPropertyNames(traverse._type);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00018534 File Offset: 0x00016734
		public Traverse Method(string name, params object[] arguments)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Traverse traverse = this.Resolve();
			if (traverse._type == null)
			{
				return new Traverse();
			}
			Type[] types = AccessTools.GetTypes(arguments);
			MethodBase methodInfo = Traverse.Cache.GetMethodInfo(traverse._type, name, types, AccessCache.MemberType.Any, false);
			if (methodInfo == null)
			{
				return new Traverse();
			}
			return new Traverse(traverse._root, (MethodInfo)methodInfo, arguments);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0001859C File Offset: 0x0001679C
		public Traverse Method(string name, Type[] paramTypes, object[] arguments = null)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			Traverse traverse = this.Resolve();
			if (traverse._type == null)
			{
				return new Traverse();
			}
			MethodBase methodInfo = Traverse.Cache.GetMethodInfo(traverse._type, name, paramTypes, AccessCache.MemberType.Any, false);
			if (methodInfo == null)
			{
				return new Traverse();
			}
			return new Traverse(traverse._root, (MethodInfo)methodInfo, arguments);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000185FC File Offset: 0x000167FC
		public List<string> Methods()
		{
			Traverse traverse = this.Resolve();
			return AccessTools.GetMethodNames(traverse._type);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0001861B File Offset: 0x0001681B
		public bool FieldExists()
		{
			return this._info != null && this._info is FieldInfo;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00018635 File Offset: 0x00016835
		public bool PropertyExists()
		{
			return this._info != null && this._info is PropertyInfo;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001864F File Offset: 0x0001684F
		public bool MethodExists()
		{
			return this._method != null;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001865D File Offset: 0x0001685D
		public bool TypeExists()
		{
			return this._type != null;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0001866C File Offset: 0x0001686C
		public static void IterateFields(object source, Action<Traverse> action)
		{
			Traverse sourceTrv = Traverse.Create(source);
			AccessTools.GetFieldNames(source).ForEach(delegate(string f)
			{
				action(sourceTrv.Field(f));
			});
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000186AC File Offset: 0x000168AC
		public static void IterateFields(object source, object target, Action<Traverse, Traverse> action)
		{
			Traverse sourceTrv = Traverse.Create(source);
			Traverse targetTrv = Traverse.Create(target);
			AccessTools.GetFieldNames(source).ForEach(delegate(string f)
			{
				action(sourceTrv.Field(f), targetTrv.Field(f));
			});
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000186F8 File Offset: 0x000168F8
		public static void IterateFields(object source, object target, Action<string, Traverse, Traverse> action)
		{
			Traverse sourceTrv = Traverse.Create(source);
			Traverse targetTrv = Traverse.Create(target);
			AccessTools.GetFieldNames(source).ForEach(delegate(string f)
			{
				action(f, sourceTrv.Field(f), targetTrv.Field(f));
			});
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00018744 File Offset: 0x00016944
		public static void IterateProperties(object source, Action<Traverse> action)
		{
			Traverse sourceTrv = Traverse.Create(source);
			AccessTools.GetPropertyNames(source).ForEach(delegate(string f)
			{
				action(sourceTrv.Property(f, null));
			});
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00018784 File Offset: 0x00016984
		public static void IterateProperties(object source, object target, Action<Traverse, Traverse> action)
		{
			Traverse sourceTrv = Traverse.Create(source);
			Traverse targetTrv = Traverse.Create(target);
			AccessTools.GetPropertyNames(source).ForEach(delegate(string f)
			{
				action(sourceTrv.Property(f, null), targetTrv.Property(f, null));
			});
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x000187D0 File Offset: 0x000169D0
		public static void IterateProperties(object source, object target, Action<string, Traverse, Traverse> action)
		{
			Traverse sourceTrv = Traverse.Create(source);
			Traverse targetTrv = Traverse.Create(target);
			AccessTools.GetPropertyNames(source).ForEach(delegate(string f)
			{
				action(f, sourceTrv.Property(f, null), targetTrv.Property(f, null));
			});
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0001881C File Offset: 0x00016A1C
		public override string ToString()
		{
			object obj = this._method ?? this.GetValue();
			if (obj == null)
			{
				return null;
			}
			return obj.ToString();
		}

		// Token: 0x04000233 RID: 563
		private static readonly AccessCache Cache;

		// Token: 0x04000234 RID: 564
		private readonly Type _type;

		// Token: 0x04000235 RID: 565
		private readonly object _root;

		// Token: 0x04000236 RID: 566
		private readonly MemberInfo _info;

		// Token: 0x04000237 RID: 567
		private readonly MethodBase _method;

		// Token: 0x04000238 RID: 568
		private readonly object[] _params;

		// Token: 0x04000239 RID: 569
		public static Action<Traverse, Traverse> CopyFields = delegate(Traverse from, Traverse to)
		{
			if (to.IsWriteable)
			{
				to.SetValue(from.GetValue());
			}
		};
	}
}
