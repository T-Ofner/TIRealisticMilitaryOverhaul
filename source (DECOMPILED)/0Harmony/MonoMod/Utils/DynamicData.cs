using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x02000862 RID: 2146
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DynamicData : DynamicObject, IDisposable, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06002B6B RID: 11115 RVA: 0x00091D74 File Offset: 0x0008FF74
		// (remove) Token: 0x06002B6C RID: 11116 RVA: 0x00091DA8 File Offset: 0x0008FFA8
		[Nullable(new byte[] { 2, 1, 1, 2 })]
		[field: Nullable(new byte[] { 2, 1, 1, 2 })]
		public static event Action<DynamicData, Type, object> OnInitialize;

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x00091DDB File Offset: 0x0008FFDB
		[Nullable(new byte[] { 1, 1, 1, 2, 2 })]
		public Dictionary<string, Func<object, object>> Getters
		{
			[return: Nullable(new byte[] { 1, 1, 1, 2, 2 })]
			get
			{
				return this._Data.Getters;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06002B6E RID: 11118 RVA: 0x00091DE8 File Offset: 0x0008FFE8
		[Nullable(new byte[] { 1, 1, 1, 2, 2 })]
		public Dictionary<string, Action<object, object>> Setters
		{
			[return: Nullable(new byte[] { 1, 1, 1, 2, 2 })]
			get
			{
				return this._Data.Setters;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x00091DF5 File Offset: 0x0008FFF5
		[Nullable(new byte[] { 1, 1, 1, 2, 2, 2, 2 })]
		public Dictionary<string, Func<object, object[], object>> Methods
		{
			[return: Nullable(new byte[] { 1, 1, 1, 2, 2, 2, 2 })]
			get
			{
				return this._Data.Methods;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06002B70 RID: 11120 RVA: 0x00091E02 File Offset: 0x00090002
		[Nullable(new byte[] { 1, 1, 2 })]
		public Dictionary<string, object> Data
		{
			[return: Nullable(new byte[] { 1, 1, 2 })]
			get
			{
				return this._Data.Data;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x00091E0F File Offset: 0x0009000F
		public bool IsAlive
		{
			get
			{
				return this.Weak == null || this.Weak.SafeGetIsAlive();
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06002B72 RID: 11122 RVA: 0x00091E26 File Offset: 0x00090026
		[Nullable(2)]
		public object Target
		{
			[NullableContext(2)]
			get
			{
				WeakReference weak = this.Weak;
				if (weak == null)
				{
					return null;
				}
				return weak.SafeGetTarget();
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x00091E39 File Offset: 0x00090039
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x00091E41 File Offset: 0x00090041
		public Type TargetType { get; private set; }

		// Token: 0x06002B75 RID: 11125 RVA: 0x00091E4A File Offset: 0x0009004A
		public DynamicData(Type type)
			: this(type, null, false)
		{
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x00091E55 File Offset: 0x00090055
		public DynamicData(object obj)
			: this(Helpers.ThrowIfNull<object>(obj, "obj").GetType(), obj, true)
		{
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x00091E6F File Offset: 0x0009006F
		public DynamicData(Type type, [Nullable(2)] object obj)
			: this(type, obj, true)
		{
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x00091E7C File Offset: 0x0009007C
		public DynamicData(Type type, [Nullable(2)] object obj, bool keepAlive)
		{
			this.TargetType = type;
			Dictionary<Type, DynamicData._Cache_> cacheMap = DynamicData._CacheMap;
			lock (cacheMap)
			{
				DynamicData._Cache_ cache_;
				if (!DynamicData._CacheMap.TryGetValue(type, out cache_))
				{
					cache_ = new DynamicData._Cache_(type);
					DynamicData._CacheMap.Add(type, cache_);
				}
				this._Cache = cache_;
			}
			if (obj != null)
			{
				ConditionalWeakTable<object, DynamicData._Data_> dataMap = DynamicData._DataMap;
				lock (dataMap)
				{
					DynamicData._Data_ data_;
					if (!DynamicData._DataMap.TryGetValue(obj, out data_))
					{
						data_ = new DynamicData._Data_(type);
						DynamicData._DataMap.Add(obj, data_);
					}
					this._Data = data_;
				}
				this.Weak = new WeakReference(obj);
				if (keepAlive)
				{
					this.KeepAlive = obj;
				}
			}
			else
			{
				Dictionary<Type, DynamicData._Data_> dataStaticMap = DynamicData._DataStaticMap;
				lock (dataStaticMap)
				{
					DynamicData._Data_ data_2;
					if (!DynamicData._DataStaticMap.TryGetValue(type, out data_2))
					{
						data_2 = new DynamicData._Data_(type);
						DynamicData._DataStaticMap.Add(type, data_2);
					}
					this._Data = data_2;
				}
			}
			Action<DynamicData, Type, object> onInitialize = DynamicData.OnInitialize;
			if (onInitialize == null)
			{
				return;
			}
			onInitialize(this, type, obj);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x00091FC4 File Offset: 0x000901C4
		public static DynamicData For(object obj)
		{
			ConditionalWeakTable<object, DynamicData> dynamicDataMap = DynamicData._DynamicDataMap;
			DynamicData dynamicData2;
			lock (dynamicDataMap)
			{
				DynamicData dynamicData;
				if (!DynamicData._DynamicDataMap.TryGetValue(obj, out dynamicData))
				{
					dynamicData = new DynamicData(obj);
					DynamicData._DynamicDataMap.Add(obj, dynamicData);
				}
				dynamicData2 = dynamicData;
			}
			return dynamicData2;
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x00092024 File Offset: 0x00090224
		[return: Nullable(new byte[] { 1, 1, 2 })]
		public static Func<object, T> New<T>(params object[] args)
		{
			T target = (T)((object)Activator.CreateInstance(typeof(T), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, args, null));
			return (object other) => DynamicData.Set<T>(target, other);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x00092055 File Offset: 0x00090255
		[return: Nullable(new byte[] { 1, 1, 2 })]
		public static Func<object, object> New(Type type, params object[] args)
		{
			object target = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, args, null);
			return (object other) => DynamicData.Set(target, other);
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x00092078 File Offset: 0x00090278
		[return: Dynamic(new bool[] { false, false, true })]
		public static Func<object, dynamic> NewWrap<[Nullable(2)] T>(params object[] args)
		{
			T target = (T)((object)Activator.CreateInstance(typeof(T), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, args, null));
			return (object other) => DynamicData.Wrap(target, other);
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000920A9 File Offset: 0x000902A9
		[return: Dynamic(new bool[] { false, false, true })]
		public static Func<object, dynamic> NewWrap(Type type, params object[] args)
		{
			object target = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, args, null);
			return (object other) => DynamicData.Wrap(target, other);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000920CC File Offset: 0x000902CC
		[return: Dynamic]
		public static dynamic Wrap(object target, [Nullable(2)] object other = null)
		{
			DynamicData dynamicData = new DynamicData(target);
			dynamicData.CopyFrom(other);
			return dynamicData;
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000920DB File Offset: 0x000902DB
		[return: Nullable(2)]
		public static T Set<T>(T target, [Nullable(2)] object other = null)
		{
			return (T)((object)DynamicData.Set(target, other));
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000920F0 File Offset: 0x000902F0
		[NullableContext(2)]
		public static object Set([Nullable(1)] object target, object other = null)
		{
			object target2;
			using (DynamicData dynamicData = new DynamicData(target))
			{
				dynamicData.CopyFrom(other);
				target2 = dynamicData.Target;
			}
			return target2;
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x00092130 File Offset: 0x00090330
		public void RegisterProperty(string name, [Nullable(new byte[] { 1, 2, 2 })] Func<object, object> getter, [Nullable(new byte[] { 1, 2, 2 })] Action<object, object> setter)
		{
			this.Getters[name] = getter;
			this.Setters[name] = setter;
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x0009214C File Offset: 0x0009034C
		public void UnregisterProperty(string name)
		{
			this.Getters.Remove(name);
			this.Setters.Remove(name);
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x00092168 File Offset: 0x00090368
		public void RegisterMethod(string name, [Nullable(new byte[] { 1, 2, 2, 2, 2 })] Func<object, object[], object> cb)
		{
			this.Methods[name] = cb;
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x00092177 File Offset: 0x00090377
		public void UnregisterMethod(string name)
		{
			this.Methods.Remove(name);
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x00092188 File Offset: 0x00090388
		[NullableContext(2)]
		public void CopyFrom(object other)
		{
			if (other == null)
			{
				return;
			}
			foreach (PropertyInfo propertyInfo in other.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
			{
				this.Set(propertyInfo.Name, propertyInfo.GetValue(other, null));
			}
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000921D0 File Offset: 0x000903D0
		[return: Nullable(2)]
		public object Get(string name)
		{
			object obj;
			this.TryGet(name, out obj);
			return obj;
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000921E8 File Offset: 0x000903E8
		public bool TryGet(string name, [Nullable(2)] out object value)
		{
			object target = this.Target;
			Func<object, object> func;
			if (this._Data.Getters.TryGetValue(name, out func))
			{
				value = func(target);
				return true;
			}
			if (this._Cache.Getters.TryGetValue(name, out func))
			{
				value = func(target);
				return true;
			}
			return this._Data.Data.TryGetValue(name, out value);
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x00092253 File Offset: 0x00090453
		[NullableContext(2)]
		public T Get<T>([Nullable(1)] string name)
		{
			return (T)((object)this.Get(name));
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x00092264 File Offset: 0x00090464
		public bool TryGet<[Nullable(2)] T>(string name, [MaybeNullWhen(false)] out T value)
		{
			object obj;
			bool flag = this.TryGet(name, out obj);
			value = (T)((object)obj);
			return flag;
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x00092288 File Offset: 0x00090488
		public void Set(string name, [Nullable(2)] object value)
		{
			object target = this.Target;
			Action<object, object> action;
			if (this._Data.Setters.TryGetValue(name, out action))
			{
				action(target, value);
				return;
			}
			if (this._Cache.Setters.TryGetValue(name, out action))
			{
				action(target, value);
				return;
			}
			this.Data[name] = value;
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x000922E5 File Offset: 0x000904E5
		public void Add([Nullable(new byte[] { 0, 1, 1 })] KeyValuePair<string, object> kvp)
		{
			this.Set(kvp.Key, kvp.Value);
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x000922FB File Offset: 0x000904FB
		public void Add(string key, object value)
		{
			this.Set(key, value);
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x00092308 File Offset: 0x00090508
		[return: Nullable(2)]
		public object Invoke(string name, params object[] args)
		{
			object obj;
			this.TryInvoke(name, args, out obj);
			return obj;
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x00092324 File Offset: 0x00090524
		[NullableContext(2)]
		public bool TryInvoke([Nullable(1)] string name, object[] args, out object result)
		{
			Func<object, object[], object> func;
			if (this._Data.Methods.TryGetValue(name, out func))
			{
				result = func(this.Target, args);
				return true;
			}
			if (this._Cache.Methods.TryGetValue(name, out func))
			{
				result = func(this.Target, args);
				return true;
			}
			result = null;
			return false;
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x00092381 File Offset: 0x00090581
		[return: Nullable(2)]
		public T Invoke<[Nullable(2)] T>(string name, params object[] args)
		{
			return (T)((object)this.Invoke(name, args));
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x00092390 File Offset: 0x00090590
		public bool TryInvoke<[Nullable(2)] T>(string name, object[] args, [MaybeNullWhen(false)] out T result)
		{
			object obj;
			bool flag = this.TryInvoke(name, args, out obj);
			result = (T)((object)obj);
			return flag;
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000923B3 File Offset: 0x000905B3
		private void Dispose(bool disposing)
		{
			this.KeepAlive = null;
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000923BC File Offset: 0x000905BC
		~DynamicData()
		{
			this.Dispose(false);
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x000923EC File Offset: 0x000905EC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x000923FC File Offset: 0x000905FC
		public override IEnumerable<string> GetDynamicMemberNames()
		{
			return this._Data.Data.Keys.Union<string>(this._Data.Getters.Keys).Union<string>(this._Data.Setters.Keys).Union<string>(this._Data.Methods.Keys)
				.Union<string>(this._Cache.Getters.Keys)
				.Union<string>(this._Cache.Setters.Keys)
				.Union<string>(this._Cache.Methods.Keys);
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x00092498 File Offset: 0x00090698
		public override bool TryConvert(ConvertBinder binder, [Nullable(2)] out object result)
		{
			Helpers.ThrowIfArgumentNull<ConvertBinder>(binder, "binder");
			if (this.TargetType.IsCompatible(binder.Type) || this.TargetType.IsCompatible(binder.ReturnType) || binder.Type == typeof(object) || binder.ReturnType == typeof(object))
			{
				result = this.Target;
				return true;
			}
			if (typeof(DynamicData).IsCompatible(binder.Type) || typeof(DynamicData).IsCompatible(binder.ReturnType))
			{
				result = this;
				return true;
			}
			result = null;
			return false;
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x00092545 File Offset: 0x00090745
		public override bool TryGetMember(GetMemberBinder binder, [Nullable(2)] out object result)
		{
			Helpers.ThrowIfArgumentNull<GetMemberBinder>(binder, "binder");
			if (this.Methods.ContainsKey(binder.Name))
			{
				result = null;
				return false;
			}
			result = this.Get(binder.Name);
			return true;
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x00092579 File Offset: 0x00090779
		public override bool TrySetMember(SetMemberBinder binder, [Nullable(2)] object value)
		{
			Helpers.ThrowIfArgumentNull<SetMemberBinder>(binder, "binder");
			this.Set(binder.Name, value);
			return true;
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x00092594 File Offset: 0x00090794
		[NullableContext(2)]
		public override bool TryInvokeMember([Nullable(1)] InvokeMemberBinder binder, object[] args, out object result)
		{
			Helpers.ThrowIfArgumentNull<InvokeMemberBinder>(binder, "binder");
			return this.TryInvoke(binder.Name, args, out result);
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000925AF File Offset: 0x000907AF
		[return: Nullable(new byte[] { 1, 0, 1, 2 })]
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			foreach (string text in this._Data.Data.Keys.Union<string>(this._Data.Getters.Keys).Union<string>(this._Data.Setters.Keys).Union<string>(this._Cache.Getters.Keys)
				.Union<string>(this._Cache.Setters.Keys))
			{
				yield return new KeyValuePair<string, object>(text, this.Get(text));
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000925BE File Offset: 0x000907BE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040039BC RID: 14780
		[Nullable(new byte[] { 1, 2 })]
		private static readonly object[] _NoArgs = ArrayEx.Empty<object>();

		// Token: 0x040039BE RID: 14782
		private static readonly Dictionary<Type, DynamicData._Cache_> _CacheMap = new Dictionary<Type, DynamicData._Cache_>();

		// Token: 0x040039BF RID: 14783
		private static readonly Dictionary<Type, DynamicData._Data_> _DataStaticMap = new Dictionary<Type, DynamicData._Data_>();

		// Token: 0x040039C0 RID: 14784
		private static readonly ConditionalWeakTable<object, DynamicData._Data_> _DataMap = new ConditionalWeakTable<object, DynamicData._Data_>();

		// Token: 0x040039C1 RID: 14785
		private static readonly ConditionalWeakTable<object, DynamicData> _DynamicDataMap = new ConditionalWeakTable<object, DynamicData>();

		// Token: 0x040039C2 RID: 14786
		[Nullable(2)]
		private readonly WeakReference Weak;

		// Token: 0x040039C3 RID: 14787
		[Nullable(2)]
		private object KeepAlive;

		// Token: 0x040039C4 RID: 14788
		private readonly DynamicData._Cache_ _Cache;

		// Token: 0x040039C5 RID: 14789
		private readonly DynamicData._Data_ _Data;

		// Token: 0x02000863 RID: 2147
		[NullableContext(0)]
		private class _Cache_
		{
			// Token: 0x06002B9C RID: 11164 RVA: 0x000925FC File Offset: 0x000907FC
			[NullableContext(2)]
			public _Cache_(Type targetType)
			{
				bool flag = true;
				while (targetType != null && targetType != targetType.BaseType)
				{
					foreach (FieldInfo fieldInfo in targetType.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
					{
						string name = fieldInfo.Name;
						if (!this.Getters.ContainsKey(name) && !this.Setters.ContainsKey(name))
						{
							try
							{
								FastReflectionHelper.FastInvoker fastInvoker2 = fieldInfo.GetFastInvoker();
								this.Getters[name] = (object obj) => fastInvoker2(obj, new object[0]);
								this.Setters[name] = delegate(object obj, object value)
								{
									fastInvoker2(obj, new object[] { value });
								};
							}
							catch
							{
								this.Getters[name] = new Func<object, object>(fieldInfo.GetValue);
								this.Setters[name] = new Action<object, object>(fieldInfo.SetValue);
							}
						}
					}
					PropertyInfo[] properties = targetType.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
					for (int i = 0; i < properties.Length; i++)
					{
						PropertyInfo propertyInfo = properties[i];
						string name2 = propertyInfo.Name;
						MethodInfo get = propertyInfo.GetGetMethod(true);
						if (get != null && !this.Getters.ContainsKey(name2))
						{
							try
							{
								FastReflectionHelper.FastInvoker fastInvoker3 = get.GetFastInvoker();
								this.Getters[name2] = (object obj) => fastInvoker3(obj, new object[0]);
							}
							catch
							{
								this.Getters[name2] = (object obj) => get.Invoke(obj, DynamicData._NoArgs);
							}
						}
						MethodInfo set = propertyInfo.GetSetMethod(true);
						if (set != null && !this.Setters.ContainsKey(name2))
						{
							try
							{
								FastReflectionHelper.FastInvoker fastInvoker = set.GetFastInvoker();
								this.Setters[name2] = delegate(object obj, object value)
								{
									fastInvoker(obj, new object[] { value });
								};
							}
							catch
							{
								this.Setters[name2] = delegate(object obj, object value)
								{
									set.Invoke(obj, new object[] { value });
								};
							}
						}
					}
					Dictionary<string, MethodInfo> dictionary = new Dictionary<string, MethodInfo>();
					foreach (MethodInfo methodInfo in targetType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
					{
						string name3 = methodInfo.Name;
						if (flag || !this.Methods.ContainsKey(name3))
						{
							if (dictionary.ContainsKey(name3))
							{
								dictionary[name3] = null;
							}
							else
							{
								dictionary[name3] = methodInfo;
							}
						}
					}
					foreach (KeyValuePair<string, MethodInfo> keyValuePair in dictionary)
					{
						if (!(keyValuePair.Value == null) && !keyValuePair.Value.IsGenericMethod)
						{
							try
							{
								FastReflectionHelper.FastInvoker cb = keyValuePair.Value.GetFastInvoker();
								this.Methods[keyValuePair.Key] = (object target, object[] args) => cb(target, args);
							}
							catch
							{
								this.Methods[keyValuePair.Key] = new Func<object, object[], object>(keyValuePair.Value.Invoke);
							}
						}
					}
					flag = false;
					targetType = targetType.BaseType;
				}
			}

			// Token: 0x040039C7 RID: 14791
			[Nullable(new byte[] { 1, 1, 1, 2, 2 })]
			public readonly Dictionary<string, Func<object, object>> Getters = new Dictionary<string, Func<object, object>>();

			// Token: 0x040039C8 RID: 14792
			[Nullable(new byte[] { 1, 1, 1, 2, 2 })]
			public readonly Dictionary<string, Action<object, object>> Setters = new Dictionary<string, Action<object, object>>();

			// Token: 0x040039C9 RID: 14793
			[Nullable(new byte[] { 1, 1, 1, 2, 2, 2, 2 })]
			public readonly Dictionary<string, Func<object, object[], object>> Methods = new Dictionary<string, Func<object, object[], object>>();
		}

		// Token: 0x02000869 RID: 2153
		[NullableContext(0)]
		private class _Data_
		{
			// Token: 0x06002BA9 RID: 11177 RVA: 0x00092A4D File Offset: 0x00090C4D
			[NullableContext(1)]
			public _Data_(Type type)
			{
				type == null;
			}

			// Token: 0x040039D0 RID: 14800
			[Nullable(new byte[] { 1, 1, 1, 2, 2 })]
			public readonly Dictionary<string, Func<object, object>> Getters = new Dictionary<string, Func<object, object>>();

			// Token: 0x040039D1 RID: 14801
			[Nullable(new byte[] { 1, 1, 1, 2, 2 })]
			public readonly Dictionary<string, Action<object, object>> Setters = new Dictionary<string, Action<object, object>>();

			// Token: 0x040039D2 RID: 14802
			[Nullable(new byte[] { 1, 1, 1, 2, 2, 2, 2 })]
			public readonly Dictionary<string, Func<object, object[], object>> Methods = new Dictionary<string, Func<object, object[], object>>();

			// Token: 0x040039D3 RID: 14803
			[Nullable(new byte[] { 1, 1, 2 })]
			public readonly Dictionary<string, object> Data = new Dictionary<string, object>();
		}
	}
}
