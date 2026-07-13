using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006EB RID: 1771
	public sealed class Tuple
	{
		// Token: 0x060029B4 RID: 10676 RVA: 0x000E252C File Offset: 0x000E072C
		public Tuple(string newId = "", int capacity = 4)
		{
			this.data = new List<Tuple.TupleValue>(capacity);
			this.Id = newId;
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x000E25C2 File Offset: 0x000E07C2
		// (set) Token: 0x060029B6 RID: 10678 RVA: 0x000E25CA File Offset: 0x000E07CA
		public string Id { get; private set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060029B7 RID: 10679 RVA: 0x000E25D3 File Offset: 0x000E07D3
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000E25E0 File Offset: 0x000E07E0
		public T? Get<T>(int index) where T : struct
		{
			if (index < 0 || index >= this.data.Count)
			{
				return null;
			}
			Type typeFromHandle = typeof(T);
			if (Nullable.GetUnderlyingType(typeFromHandle) != null)
			{
				return null;
			}
			Tuple.TupleValue tupleValue = this.data[index];
			if (typeFromHandle != tupleValue.type)
			{
				return null;
			}
			object obj = null;
			if (typeFromHandle == this.boolType)
			{
				obj = tupleValue.b;
			}
			else if (typeFromHandle == this.intType)
			{
				obj = tupleValue.i;
			}
			else if (typeFromHandle == this.floatType)
			{
				obj = tupleValue.f;
			}
			else if (typeFromHandle == this.doubleType)
			{
				obj = tupleValue.d;
			}
			else if (typeFromHandle == this.stringType)
			{
				obj = tupleValue.s;
			}
			else if (typeFromHandle == this.objectType)
			{
				obj = tupleValue.o;
			}
			else if (typeFromHandle == this.listType)
			{
				obj = tupleValue.l;
			}
			return new T?((T)((object)obj));
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000E2714 File Offset: 0x000E0914
		public int? Add<T>(int index, T value) where T : struct
		{
			if (index < 0)
			{
				return null;
			}
			Type typeFromHandle = typeof(T);
			Tuple.TupleValue tupleValue = default(Tuple.TupleValue);
			if (typeFromHandle == this.boolType || typeFromHandle == this.intType || typeFromHandle == this.floatType || typeFromHandle == this.doubleType || typeFromHandle == this.stringType || typeFromHandle == this.objectType || typeFromHandle == this.listType)
			{
				tupleValue.o = value;
				tupleValue.type = typeFromHandle;
				this.data.Add(tupleValue);
				return new int?(this.data.Count);
			}
			return null;
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x000E27E0 File Offset: 0x000E09E0
		public bool Set<T>(int index, T value) where T : struct
		{
			if (index < 0 || index >= this.data.Count)
			{
				return false;
			}
			Type typeFromHandle = typeof(T);
			Tuple.TupleValue tupleValue = default(Tuple.TupleValue);
			if (typeFromHandle == this.boolType || typeFromHandle == this.intType || typeFromHandle == this.floatType || typeFromHandle == this.doubleType || typeFromHandle == this.stringType || typeFromHandle == this.objectType || typeFromHandle == this.listType)
			{
				tupleValue.o = value;
				tupleValue.type = typeFromHandle;
				this.data[index] = tupleValue;
				return true;
			}
			return false;
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x000E289B File Offset: 0x000E0A9B
		public Type GetType(int index)
		{
			if (index < 0 || index >= this.data.Count)
			{
				return null;
			}
			return this.data[index].type;
		}

		// Token: 0x04001FD4 RID: 8148
		private Type boolType = typeof(bool?);

		// Token: 0x04001FD5 RID: 8149
		private Type intType = typeof(int?);

		// Token: 0x04001FD6 RID: 8150
		private Type floatType = typeof(float?);

		// Token: 0x04001FD7 RID: 8151
		private Type doubleType = typeof(double?);

		// Token: 0x04001FD8 RID: 8152
		private Type stringType = typeof(string);

		// Token: 0x04001FD9 RID: 8153
		private Type objectType = typeof(object);

		// Token: 0x04001FDA RID: 8154
		private Type listType = typeof(List<object>);

		// Token: 0x04001FDB RID: 8155
		private List<Tuple.TupleValue> data;

		// Token: 0x02000D0D RID: 3341
		[StructLayout(LayoutKind.Explicit, Size = 16)]
		private struct TupleValue
		{
			// Token: 0x04004FE2 RID: 20450
			[FieldOffset(0)]
			public bool? b;

			// Token: 0x04004FE3 RID: 20451
			[FieldOffset(0)]
			public int? i;

			// Token: 0x04004FE4 RID: 20452
			[FieldOffset(0)]
			public float? f;

			// Token: 0x04004FE5 RID: 20453
			[FieldOffset(0)]
			public double? d;

			// Token: 0x04004FE6 RID: 20454
			[FieldOffset(0)]
			public string s;

			// Token: 0x04004FE7 RID: 20455
			[FieldOffset(0)]
			public object o;

			// Token: 0x04004FE8 RID: 20456
			[FieldOffset(0)]
			public List<object> l;

			// Token: 0x04004FE9 RID: 20457
			[FieldOffset(8)]
			public Type type;
		}
	}
}
