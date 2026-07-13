using System;
using System.Collections;
using System.Collections.Generic;

namespace FullSerializer.Internal
{
	// Token: 0x0200046C RID: 1132
	public class fsArrayConverter : fsConverter
	{
		// Token: 0x06001811 RID: 6161 RVA: 0x0007D06B File Offset: 0x0007B26B
		public override bool CanProcess(Type type)
		{
			return type.IsArray;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0007D073 File Offset: 0x0007B273
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0007D076 File Offset: 0x0007B276
		public override bool RequestInheritanceSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0007D07C File Offset: 0x0007B27C
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			IList list = (Array)instance;
			Type elementType = storageType.GetElementType();
			fsResult success = fsResult.Success;
			serialized = fsData.CreateList(list.Count);
			List<fsData> asList = serialized.AsList;
			for (int i = 0; i < list.Count; i++)
			{
				object obj = list[i];
				fsData fsData;
				fsResult fsResult = this.Serializer.TrySerialize(elementType, obj, out fsData);
				success.AddMessages(fsResult);
				if (!fsResult.Failed)
				{
					asList.Add(fsData);
				}
			}
			return success;
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0007D100 File Offset: 0x0007B300
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			fsResult fsResult = fsResult.Success;
			fsResult fsResult2;
			fsResult = (fsResult2 = fsResult + base.CheckType(data, fsDataType.Array));
			if (fsResult2.Failed)
			{
				return fsResult;
			}
			Type elementType = storageType.GetElementType();
			List<fsData> asList = data.AsList;
			ArrayList arrayList = new ArrayList(asList.Count);
			int count = arrayList.Count;
			for (int i = 0; i < asList.Count; i++)
			{
				fsData fsData = asList[i];
				object obj = null;
				if (i < count)
				{
					obj = arrayList[i];
				}
				fsResult fsResult3 = this.Serializer.TryDeserialize(fsData, elementType, ref obj);
				fsResult.AddMessages(fsResult3);
				if (!fsResult3.Failed)
				{
					if (i < count)
					{
						arrayList[i] = obj;
					}
					else
					{
						arrayList.Add(obj);
					}
				}
			}
			instance = arrayList.ToArray(elementType);
			return fsResult;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x0007D1CD File Offset: 0x0007B3CD
		public override object CreateInstance(fsData data, Type storageType)
		{
			return fsMetaType.Get(this.Serializer.Config, storageType).CreateInstance();
		}
	}
}
