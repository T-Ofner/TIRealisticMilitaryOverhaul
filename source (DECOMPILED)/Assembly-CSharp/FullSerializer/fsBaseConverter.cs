using System;
using System.Collections.Generic;
using System.Linq;
using FullSerializer.Internal;

namespace FullSerializer
{
	// Token: 0x02000457 RID: 1111
	public abstract class fsBaseConverter
	{
		// Token: 0x0600176A RID: 5994 RVA: 0x0007A0D0 File Offset: 0x000782D0
		public virtual object CreateInstance(fsData data, Type storageType)
		{
			if (this.RequestCycleSupport(storageType))
			{
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Please override CreateInstance for ",
					base.GetType().FullName,
					"; the object graph for ",
					(storageType != null) ? storageType.ToString() : null,
					" can contain potentially contain cycles, so separated instance creation is needed"
				}));
			}
			return storageType;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0007A12E File Offset: 0x0007832E
		public virtual bool RequestCycleSupport(Type storageType)
		{
			return !(storageType == typeof(string)) && (storageType.Resolve().IsClass || storageType.Resolve().IsInterface);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0007A15E File Offset: 0x0007835E
		public virtual bool RequestInheritanceSupport(Type storageType)
		{
			return !storageType.Resolve().IsSealed;
		}

		// Token: 0x0600176D RID: 5997
		public abstract fsResult TrySerialize(object instance, out fsData serialized, Type storageType);

		// Token: 0x0600176E RID: 5998
		public abstract fsResult TryDeserialize(fsData data, ref object instance, Type storageType);

		// Token: 0x0600176F RID: 5999 RVA: 0x0007A170 File Offset: 0x00078370
		protected fsResult FailExpectedType(fsData data, params fsDataType[] types)
		{
			string[] array = new string[7];
			array[0] = base.GetType().Name;
			array[1] = " expected one of ";
			array[2] = string.Join(", ", types.Select<fsDataType, string>((fsDataType t) => t.ToString()).ToArray<string>());
			array[3] = " but got ";
			array[4] = data.Type.ToString();
			array[5] = " in ";
			array[6] = ((data != null) ? data.ToString() : null);
			return fsResult.Fail(string.Concat(array));
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x0007A214 File Offset: 0x00078414
		protected fsResult CheckType(fsData data, fsDataType type)
		{
			if (data.Type != type)
			{
				return fsResult.Fail(string.Concat(new string[]
				{
					base.GetType().Name,
					" expected ",
					type.ToString(),
					" but got ",
					data.Type.ToString(),
					" in ",
					(data != null) ? data.ToString() : null
				}));
			}
			return fsResult.Success;
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0007A29D File Offset: 0x0007849D
		protected fsResult CheckKey(fsData data, string key, out fsData subitem)
		{
			return this.CheckKey(data.AsDictionary, key, out subitem);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0007A2B0 File Offset: 0x000784B0
		protected fsResult CheckKey(Dictionary<string, fsData> data, string key, out fsData subitem)
		{
			if (!data.TryGetValue(key, out subitem))
			{
				return fsResult.Fail(string.Concat(new string[]
				{
					base.GetType().Name,
					" requires a <",
					key,
					"> key in the data ",
					(data != null) ? data.ToString() : null
				}));
			}
			return fsResult.Success;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x0007A310 File Offset: 0x00078510
		protected fsResult SerializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, T value)
		{
			fsData fsData;
			fsResult fsResult = this.Serializer.TrySerialize(typeof(T), overrideConverterType, value, out fsData);
			if (fsResult.Succeeded)
			{
				data[name] = fsData;
			}
			return fsResult;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0007A350 File Offset: 0x00078550
		protected fsResult DeserializeMember<T>(Dictionary<string, fsData> data, Type overrideConverterType, string name, out T value)
		{
			fsData fsData;
			if (!data.TryGetValue(name, out fsData))
			{
				value = default(T);
				return fsResult.Fail("Unable to find member \"" + name + "\"");
			}
			object obj = null;
			fsResult fsResult = this.Serializer.TryDeserialize(fsData, typeof(T), overrideConverterType, ref obj);
			value = (T)((object)obj);
			return fsResult;
		}

		// Token: 0x04001562 RID: 5474
		public fsSerializer Serializer;
	}
}
