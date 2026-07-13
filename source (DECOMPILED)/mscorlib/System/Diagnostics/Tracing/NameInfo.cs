using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AAC RID: 2732
	internal sealed class NameInfo : ConcurrentSetItem<KeyValuePair<string, EventTags>, NameInfo>
	{
		// Token: 0x0600633F RID: 25407 RVA: 0x001434FC File Offset: 0x001416FC
		internal static void ReserveEventIDsBelow(int eventId)
		{
			int num;
			int num2;
			do
			{
				num = NameInfo.lastIdentity;
				num2 = (NameInfo.lastIdentity & -16777216) + eventId;
				num2 = Math.Max(num2, num);
			}
			while (Interlocked.CompareExchange(ref NameInfo.lastIdentity, num2, num) != num);
		}

		// Token: 0x06006340 RID: 25408 RVA: 0x00143534 File Offset: 0x00141734
		public NameInfo(string name, EventTags tags, int typeMetadataSize)
		{
			this.name = name;
			this.tags = tags & (EventTags)268435455;
			this.identity = Interlocked.Increment(ref NameInfo.lastIdentity);
			int num = 0;
			Statics.EncodeTags((int)this.tags, ref num, null);
			this.nameMetadata = Statics.MetadataForString(name, num, 0, typeMetadataSize);
			num = 2;
			Statics.EncodeTags((int)this.tags, ref num, this.nameMetadata);
		}

		// Token: 0x06006341 RID: 25409 RVA: 0x0014359F File Offset: 0x0014179F
		public override int Compare(NameInfo other)
		{
			return this.Compare(other.name, other.tags);
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x001435B3 File Offset: 0x001417B3
		public override int Compare(KeyValuePair<string, EventTags> key)
		{
			return this.Compare(key.Key, key.Value & (EventTags)268435455);
		}

		// Token: 0x06006343 RID: 25411 RVA: 0x001435D0 File Offset: 0x001417D0
		private int Compare(string otherName, EventTags otherTags)
		{
			int num = StringComparer.Ordinal.Compare(this.name, otherName);
			if (num == 0 && this.tags != otherTags)
			{
				num = ((this.tags < otherTags) ? (-1) : 1);
			}
			return num;
		}

		// Token: 0x04003179 RID: 12665
		private static int lastIdentity = 184549376;

		// Token: 0x0400317A RID: 12666
		internal readonly string name;

		// Token: 0x0400317B RID: 12667
		internal readonly EventTags tags;

		// Token: 0x0400317C RID: 12668
		internal readonly int identity;

		// Token: 0x0400317D RID: 12669
		internal readonly byte[] nameMetadata;
	}
}
