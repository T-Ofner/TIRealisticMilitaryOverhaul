using System;

namespace System.Resources
{
	// Token: 0x020002A9 RID: 681
	internal struct ResourceLocator
	{
		// Token: 0x06001F4E RID: 8014 RVA: 0x00079E7E File Offset: 0x0007807E
		internal ResourceLocator(int dataPos, object value)
		{
			this._dataPos = dataPos;
			this._value = value;
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001F4F RID: 8015 RVA: 0x00079E8E File Offset: 0x0007808E
		internal int DataPosition
		{
			get
			{
				return this._dataPos;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x00079E96 File Offset: 0x00078096
		// (set) Token: 0x06001F51 RID: 8017 RVA: 0x00079E9E File Offset: 0x0007809E
		internal object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x00079EA7 File Offset: 0x000780A7
		internal static bool CanCache(ResourceTypeCode value)
		{
			return value <= ResourceTypeCode.TimeSpan;
		}

		// Token: 0x040010E7 RID: 4327
		internal object _value;

		// Token: 0x040010E8 RID: 4328
		internal int _dataPos;
	}
}
