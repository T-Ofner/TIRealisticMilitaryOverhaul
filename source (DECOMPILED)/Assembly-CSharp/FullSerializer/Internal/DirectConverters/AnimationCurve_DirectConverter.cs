using System;
using System.Collections.Generic;
using UnityEngine;

namespace FullSerializer.Internal.DirectConverters
{
	// Token: 0x02000485 RID: 1157
	public class AnimationCurve_DirectConverter : fsDirectConverter<AnimationCurve>
	{
		// Token: 0x060018CA RID: 6346 RVA: 0x0007FB90 File Offset: 0x0007DD90
		protected override fsResult DoSerialize(AnimationCurve model, Dictionary<string, fsData> serialized)
		{
			return fsResult.Success + base.SerializeMember<Keyframe[]>(serialized, null, "keys", model.keys) + base.SerializeMember<WrapMode>(serialized, null, "preWrapMode", model.preWrapMode) + base.SerializeMember<WrapMode>(serialized, null, "postWrapMode", model.postWrapMode);
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0007FBEC File Offset: 0x0007DDEC
		protected override fsResult DoDeserialize(Dictionary<string, fsData> data, ref AnimationCurve model)
		{
			fsResult success = fsResult.Success;
			Keyframe[] keys = model.keys;
			fsResult fsResult = success + base.DeserializeMember<Keyframe[]>(data, null, "keys", out keys);
			model.keys = keys;
			WrapMode preWrapMode = model.preWrapMode;
			fsResult fsResult2 = fsResult + base.DeserializeMember<WrapMode>(data, null, "preWrapMode", out preWrapMode);
			model.preWrapMode = preWrapMode;
			WrapMode postWrapMode = model.postWrapMode;
			fsResult fsResult3 = fsResult2 + base.DeserializeMember<WrapMode>(data, null, "postWrapMode", out postWrapMode);
			model.postWrapMode = postWrapMode;
			return fsResult3;
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0007FC6A File Offset: 0x0007DE6A
		public override object CreateInstance(fsData data, Type storageType)
		{
			return new AnimationCurve();
		}
	}
}
