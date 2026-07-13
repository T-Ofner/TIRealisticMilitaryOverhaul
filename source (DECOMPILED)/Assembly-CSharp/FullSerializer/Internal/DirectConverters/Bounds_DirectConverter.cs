using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters
{
	// Token: 0x02000486 RID: 1158
	public class Bounds_DirectConverter : fsDirectConverter<Bounds>
	{
		// Token: 0x060018CE RID: 6350 RVA: 0x0007FC79 File Offset: 0x0007DE79
		protected override fsResult DoSerialize(Bounds model, Dictionary<string, fsData> serialized)
		{
			return fsResult.Success + base.SerializeMember<Vector3>(serialized, null, "center", model.center) + base.SerializeMember<Vector3>(serialized, null, "size", model.size);
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x0007FCB4 File Offset: 0x0007DEB4
		protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Bounds model)
		{
			fsResult success = fsResult.Success;
			Vector3 center = model.center;
			fsResult fsResult = success + base.DeserializeMember<Vector3>(data, null, "center", out center);
			model.center = center;
			Vector3 size = model.size;
			fsResult fsResult2 = fsResult + base.DeserializeMember<Vector3>(data, null, "size", out size);
			model.size = size;
			return fsResult2;
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0007FD0C File Offset: 0x0007DF0C
		public override object CreateInstance(fsData data, Type storageType)
		{
			return default(Bounds);
		}
	}
}
