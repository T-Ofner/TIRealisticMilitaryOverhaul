using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006CB RID: 1739
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public abstract class Formatter : IFormatter
	{
		// Token: 0x060049A0 RID: 18848 RVA: 0x001082D5 File Offset: 0x001064D5
		protected Formatter()
		{
			this.m_objectQueue = new Queue();
			this.m_idGenerator = new ObjectIDGenerator();
		}

		// Token: 0x060049A1 RID: 18849
		public abstract object Deserialize(Stream serializationStream);

		// Token: 0x060049A2 RID: 18850 RVA: 0x001082F4 File Offset: 0x001064F4
		protected virtual object GetNext(out long objID)
		{
			if (this.m_objectQueue.Count == 0)
			{
				objID = 0L;
				return null;
			}
			object obj = this.m_objectQueue.Dequeue();
			bool flag;
			objID = this.m_idGenerator.HasId(obj, out flag);
			if (flag)
			{
				throw new SerializationException(Environment.GetResourceString("Object has never been assigned an objectID."));
			}
			return obj;
		}

		// Token: 0x060049A3 RID: 18851 RVA: 0x00108344 File Offset: 0x00106544
		protected virtual long Schedule(object obj)
		{
			if (obj == null)
			{
				return 0L;
			}
			bool flag;
			long id = this.m_idGenerator.GetId(obj, out flag);
			if (flag)
			{
				this.m_objectQueue.Enqueue(obj);
			}
			return id;
		}

		// Token: 0x060049A4 RID: 18852
		public abstract void Serialize(Stream serializationStream, object graph);

		// Token: 0x060049A5 RID: 18853
		protected abstract void WriteArray(object obj, string name, Type memberType);

		// Token: 0x060049A6 RID: 18854
		protected abstract void WriteBoolean(bool val, string name);

		// Token: 0x060049A7 RID: 18855
		protected abstract void WriteByte(byte val, string name);

		// Token: 0x060049A8 RID: 18856
		protected abstract void WriteChar(char val, string name);

		// Token: 0x060049A9 RID: 18857
		protected abstract void WriteDateTime(DateTime val, string name);

		// Token: 0x060049AA RID: 18858
		protected abstract void WriteDecimal(decimal val, string name);

		// Token: 0x060049AB RID: 18859
		protected abstract void WriteDouble(double val, string name);

		// Token: 0x060049AC RID: 18860
		protected abstract void WriteInt16(short val, string name);

		// Token: 0x060049AD RID: 18861
		protected abstract void WriteInt32(int val, string name);

		// Token: 0x060049AE RID: 18862
		protected abstract void WriteInt64(long val, string name);

		// Token: 0x060049AF RID: 18863
		protected abstract void WriteObjectRef(object obj, string name, Type memberType);

		// Token: 0x060049B0 RID: 18864 RVA: 0x00108374 File Offset: 0x00106574
		protected virtual void WriteMember(string memberName, object data)
		{
			if (data == null)
			{
				this.WriteObjectRef(data, memberName, typeof(object));
				return;
			}
			Type type = data.GetType();
			if (type == typeof(bool))
			{
				this.WriteBoolean(Convert.ToBoolean(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(char))
			{
				this.WriteChar(Convert.ToChar(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(sbyte))
			{
				this.WriteSByte(Convert.ToSByte(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(byte))
			{
				this.WriteByte(Convert.ToByte(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(short))
			{
				this.WriteInt16(Convert.ToInt16(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(int))
			{
				this.WriteInt32(Convert.ToInt32(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(long))
			{
				this.WriteInt64(Convert.ToInt64(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(float))
			{
				this.WriteSingle(Convert.ToSingle(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(double))
			{
				this.WriteDouble(Convert.ToDouble(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(DateTime))
			{
				this.WriteDateTime(Convert.ToDateTime(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(decimal))
			{
				this.WriteDecimal(Convert.ToDecimal(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(ushort))
			{
				this.WriteUInt16(Convert.ToUInt16(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(uint))
			{
				this.WriteUInt32(Convert.ToUInt32(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type == typeof(ulong))
			{
				this.WriteUInt64(Convert.ToUInt64(data, CultureInfo.InvariantCulture), memberName);
				return;
			}
			if (type.IsArray)
			{
				this.WriteArray(data, memberName, type);
				return;
			}
			if (type.IsValueType)
			{
				this.WriteValueType(data, memberName, type);
				return;
			}
			this.WriteObjectRef(data, memberName, type);
		}

		// Token: 0x060049B1 RID: 18865
		[CLSCompliant(false)]
		protected abstract void WriteSByte(sbyte val, string name);

		// Token: 0x060049B2 RID: 18866
		protected abstract void WriteSingle(float val, string name);

		// Token: 0x060049B3 RID: 18867
		protected abstract void WriteTimeSpan(TimeSpan val, string name);

		// Token: 0x060049B4 RID: 18868
		[CLSCompliant(false)]
		protected abstract void WriteUInt16(ushort val, string name);

		// Token: 0x060049B5 RID: 18869
		[CLSCompliant(false)]
		protected abstract void WriteUInt32(uint val, string name);

		// Token: 0x060049B6 RID: 18870
		[CLSCompliant(false)]
		protected abstract void WriteUInt64(ulong val, string name);

		// Token: 0x060049B7 RID: 18871
		protected abstract void WriteValueType(object obj, string name, Type memberType);

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060049B8 RID: 18872
		// (set) Token: 0x060049B9 RID: 18873
		public abstract ISurrogateSelector SurrogateSelector { get; set; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060049BA RID: 18874
		// (set) Token: 0x060049BB RID: 18875
		public abstract SerializationBinder Binder { get; set; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x060049BC RID: 18876
		// (set) Token: 0x060049BD RID: 18877
		public abstract StreamingContext Context { get; set; }

		// Token: 0x040026AB RID: 9899
		protected ObjectIDGenerator m_idGenerator;

		// Token: 0x040026AC RID: 9900
		protected Queue m_objectQueue;
	}
}
