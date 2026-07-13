using System;
using System.Collections.Generic;

namespace FullSerializer
{
	// Token: 0x0200045F RID: 1119
	public abstract class fsDirectConverter<TModel> : fsDirectConverter
	{
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x0007A9DF File Offset: 0x00078BDF
		public override Type ModelType
		{
			get
			{
				return typeof(TModel);
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0007A9EC File Offset: 0x00078BEC
		public sealed override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			Dictionary<string, fsData> dictionary = new Dictionary<string, fsData>();
			fsResult fsResult = this.DoSerialize((TModel)((object)instance), dictionary);
			serialized = new fsData(dictionary);
			return fsResult;
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x0007AA14 File Offset: 0x00078C14
		public sealed override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			fsResult fsResult = fsResult.Success;
			fsResult fsResult2;
			fsResult = (fsResult2 = fsResult + base.CheckType(data, fsDataType.Object));
			if (fsResult2.Failed)
			{
				return fsResult;
			}
			TModel tmodel = (TModel)((object)instance);
			fsResult += this.DoDeserialize(data.AsDictionary, ref tmodel);
			instance = tmodel;
			return fsResult;
		}

		// Token: 0x060017A6 RID: 6054
		protected abstract fsResult DoSerialize(TModel model, Dictionary<string, fsData> serialized);

		// Token: 0x060017A7 RID: 6055
		protected abstract fsResult DoDeserialize(Dictionary<string, fsData> data, ref TModel model);
	}
}
