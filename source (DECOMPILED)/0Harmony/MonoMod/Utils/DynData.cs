using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x0200087C RID: 2172
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class DynData<TTarget> : IDisposable where TTarget : class
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06002C0E RID: 11278 RVA: 0x00094A34 File Offset: 0x00092C34
		// (remove) Token: 0x06002C0F RID: 11279 RVA: 0x00094A68 File Offset: 0x00092C68
		[Nullable(new byte[] { 2, 1, 1, 2 })]
		[field: Nullable(new byte[] { 2, 1, 1, 2 })]
		public static event Action<DynData<TTarget>, TTarget> OnInitialize;

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06002C10 RID: 11280 RVA: 0x00094A9B File Offset: 0x00092C9B
		[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
		public Dictionary<string, Func<TTarget, object>> Getters
		{
			[return: Nullable(new byte[] { 1, 1, 1, 1, 2 })]
			get
			{
				return this._Data.Getters;
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x00094AA8 File Offset: 0x00092CA8
		[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
		public Dictionary<string, Action<TTarget, object>> Setters
		{
			[return: Nullable(new byte[] { 1, 1, 1, 1, 2 })]
			get
			{
				return this._Data.Setters;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06002C12 RID: 11282 RVA: 0x00094AB5 File Offset: 0x00092CB5
		[Nullable(new byte[] { 1, 1, 2 })]
		public Dictionary<string, object> Data
		{
			[return: Nullable(new byte[] { 1, 1, 2 })]
			get
			{
				return this._Data.Data;
			}
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x00094AC4 File Offset: 0x00092CC4
		static DynData()
		{
			FieldInfo[] fields = typeof(TTarget).GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < fields.Length; i++)
			{
				FieldInfo field = fields[i];
				string name = field.Name;
				DynData<TTarget>._SpecialGetters[name] = (TTarget obj) => field.GetValue(obj);
				DynData<TTarget>._SpecialSetters[name] = delegate(TTarget obj, [Nullable(2)] object value)
				{
					field.SetValue(obj, value);
				};
			}
			PropertyInfo[] properties = typeof(TTarget).GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < properties.Length; i++)
			{
				PropertyInfo propertyInfo = properties[i];
				string name2 = propertyInfo.Name;
				MethodInfo get = propertyInfo.GetGetMethod(true);
				if (get != null)
				{
					DynData<TTarget>._SpecialGetters[name2] = (TTarget obj) => get.Invoke(obj, ArrayEx.Empty<object>());
				}
				MethodInfo set = propertyInfo.GetSetMethod(true);
				if (set != null)
				{
					DynData<TTarget>._SpecialSetters[name2] = delegate(TTarget obj, [Nullable(2)] object value)
					{
						set.Invoke(obj, new object[] { value });
					};
				}
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06002C14 RID: 11284 RVA: 0x00094C0E File Offset: 0x00092E0E
		public bool IsAlive
		{
			get
			{
				return this.Weak == null || this.Weak.SafeGetIsAlive();
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x00094C25 File Offset: 0x00092E25
		public TTarget Target
		{
			get
			{
				WeakReference weak = this.Weak;
				return (TTarget)((object)((weak != null) ? weak.SafeGetTarget() : null));
			}
		}

		// Token: 0x17000812 RID: 2066
		[Nullable(2)]
		public object this[string name]
		{
			[return: Nullable(2)]
			get
			{
				Func<TTarget, object> func;
				if (DynData<TTarget>._SpecialGetters.TryGetValue(name, out func) || this.Getters.TryGetValue(name, out func))
				{
					return func(this.Target);
				}
				object obj;
				if (this.Data.TryGetValue(name, out obj))
				{
					return obj;
				}
				return null;
			}
			[param: Nullable(2)]
			set
			{
				Action<TTarget, object> action;
				if (DynData<TTarget>._SpecialSetters.TryGetValue(name, out action) || this.Setters.TryGetValue(name, out action))
				{
					action(this.Target, value);
					return;
				}
				object obj;
				if (this._Data.Disposable.Contains(name) && (obj = this[name]) != null)
				{
					IDisposable disposable = obj as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				this.Data[name] = value;
			}
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x00094D04 File Offset: 0x00092F04
		public DynData()
			: this(default(TTarget), false)
		{
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x00094D21 File Offset: 0x00092F21
		[NullableContext(2)]
		public DynData(TTarget obj)
			: this(obj, true)
		{
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x00094D2C File Offset: 0x00092F2C
		[NullableContext(2)]
		public DynData(TTarget obj, bool keepAlive)
		{
			if (obj != null)
			{
				WeakReference weakReference = new WeakReference(obj);
				object obj2 = obj;
				DynData<TTarget>._Data_ data_;
				if (!DynData<TTarget>._DataMap.TryGetValue(obj2, out data_))
				{
					data_ = new DynData<TTarget>._Data_();
					DynData<TTarget>._DataMap.Add(obj2, data_);
				}
				this._Data = data_;
				this.Weak = weakReference;
				if (keepAlive)
				{
					this.KeepAlive = obj;
				}
			}
			else
			{
				this._Data = DynData<TTarget>._DataStatic;
			}
			Action<DynData<TTarget>, TTarget> onInitialize = DynData<TTarget>.OnInitialize;
			if (onInitialize == null)
			{
				return;
			}
			onInitialize(this, obj);
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x00094DB1 File Offset: 0x00092FB1
		[NullableContext(2)]
		public T Get<T>([Nullable(1)] string name)
		{
			return (T)((object)this[name]);
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x00094DBF File Offset: 0x00092FBF
		public void Set<[Nullable(2)] T>(string name, T value)
		{
			this[name] = value;
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x00094DCE File Offset: 0x00092FCE
		public void RegisterProperty(string name, [Nullable(new byte[] { 1, 1, 2 })] Func<TTarget, object> getter, [Nullable(new byte[] { 1, 1, 2 })] Action<TTarget, object> setter)
		{
			this.Getters[name] = getter;
			this.Setters[name] = setter;
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x00094DEA File Offset: 0x00092FEA
		public void UnregisterProperty(string name)
		{
			this.Getters.Remove(name);
			this.Setters.Remove(name);
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x00094E06 File Offset: 0x00093006
		private void Dispose(bool disposing)
		{
			this.KeepAlive = default(TTarget);
			if (disposing)
			{
				this._Data.Dispose();
			}
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x00094E24 File Offset: 0x00093024
		~DynData()
		{
			this.Dispose(false);
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x00094E54 File Offset: 0x00093054
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04003A0B RID: 14859
		[Nullable(new byte[] { 1, 0 })]
		private static readonly DynData<TTarget>._Data_ _DataStatic = new DynData<TTarget>._Data_();

		// Token: 0x04003A0C RID: 14860
		[Nullable(new byte[] { 1, 1, 1, 0 })]
		private static readonly ConditionalWeakTable<object, DynData<TTarget>._Data_> _DataMap = new ConditionalWeakTable<object, DynData<TTarget>._Data_>();

		// Token: 0x04003A0D RID: 14861
		[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
		private static readonly Dictionary<string, Func<TTarget, object>> _SpecialGetters = new Dictionary<string, Func<TTarget, object>>();

		// Token: 0x04003A0E RID: 14862
		[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
		private static readonly Dictionary<string, Action<TTarget, object>> _SpecialSetters = new Dictionary<string, Action<TTarget, object>>();

		// Token: 0x04003A0F RID: 14863
		[Nullable(2)]
		private readonly WeakReference Weak;

		// Token: 0x04003A10 RID: 14864
		[Nullable(2)]
		private TTarget KeepAlive;

		// Token: 0x04003A11 RID: 14865
		[Nullable(new byte[] { 1, 0 })]
		private readonly DynData<TTarget>._Data_ _Data;

		// Token: 0x0200087D RID: 2173
		[NullableContext(0)]
		private class _Data_ : IDisposable
		{
			// Token: 0x06002C22 RID: 11298 RVA: 0x00094E64 File Offset: 0x00093064
			~_Data_()
			{
				this.Dispose();
			}

			// Token: 0x06002C23 RID: 11299 RVA: 0x00094E90 File Offset: 0x00093090
			public void Dispose()
			{
				Dictionary<string, object> data = this.Data;
				lock (data)
				{
					if (this.Data.Count == 0)
					{
						return;
					}
					foreach (string text in this.Disposable)
					{
						object obj;
						if (this.Data.TryGetValue(text, out obj))
						{
							IDisposable disposable = obj as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
					this.Disposable.Clear();
					this.Data.Clear();
				}
				GC.SuppressFinalize(this);
			}

			// Token: 0x04003A12 RID: 14866
			[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
			public readonly Dictionary<string, Func<TTarget, object>> Getters = new Dictionary<string, Func<TTarget, object>>();

			// Token: 0x04003A13 RID: 14867
			[Nullable(new byte[] { 1, 1, 1, 1, 2 })]
			public readonly Dictionary<string, Action<TTarget, object>> Setters = new Dictionary<string, Action<TTarget, object>>();

			// Token: 0x04003A14 RID: 14868
			[Nullable(new byte[] { 1, 1, 2 })]
			public readonly Dictionary<string, object> Data = new Dictionary<string, object>();

			// Token: 0x04003A15 RID: 14869
			[Nullable(1)]
			public readonly HashSet<string> Disposable = new HashSet<string>();
		}
	}
}
