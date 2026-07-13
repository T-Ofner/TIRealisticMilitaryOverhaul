using System;

namespace FullSerializer.Internal
{
	// Token: 0x02000478 RID: 1144
	public class fsWeakReferenceConverter : fsConverter
	{
		// Token: 0x06001865 RID: 6245 RVA: 0x0007E9F7 File Offset: 0x0007CBF7
		public override bool CanProcess(Type type)
		{
			return type == typeof(WeakReference);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x0007EA09 File Offset: 0x0007CC09
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x0007EA0C File Offset: 0x0007CC0C
		public override bool RequestInheritanceSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0007EA10 File Offset: 0x0007CC10
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			WeakReference weakReference = (WeakReference)instance;
			fsResult fsResult = fsResult.Success;
			serialized = fsData.CreateDictionary();
			if (weakReference.IsAlive)
			{
				fsData fsData;
				fsResult fsResult2;
				fsResult = (fsResult2 = fsResult + this.Serializer.TrySerialize<object>(weakReference.Target, out fsData));
				if (fsResult2.Failed)
				{
					return fsResult;
				}
				serialized.AsDictionary["Target"] = fsData;
				serialized.AsDictionary["TrackResurrection"] = new fsData(weakReference.TrackResurrection);
			}
			return fsResult;
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0007EA90 File Offset: 0x0007CC90
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			fsResult fsResult = fsResult.Success;
			fsResult fsResult2;
			fsResult = (fsResult2 = fsResult + base.CheckType(data, fsDataType.Object));
			if (fsResult2.Failed)
			{
				return fsResult;
			}
			if (data.AsDictionary.ContainsKey("Target"))
			{
				fsData fsData = data.AsDictionary["Target"];
				object obj = null;
				fsResult = (fsResult2 = fsResult + this.Serializer.TryDeserialize(fsData, typeof(object), ref obj));
				if (fsResult2.Failed)
				{
					return fsResult;
				}
				bool flag = false;
				if (data.AsDictionary.ContainsKey("TrackResurrection") && data.AsDictionary["TrackResurrection"].IsBool)
				{
					flag = data.AsDictionary["TrackResurrection"].AsBool;
				}
				instance = new WeakReference(obj, flag);
			}
			return fsResult;
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0007EB61 File Offset: 0x0007CD61
		public override object CreateInstance(fsData data, Type storageType)
		{
			return new WeakReference(null);
		}
	}
}
