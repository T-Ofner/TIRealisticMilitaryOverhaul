using System;

namespace FullSerializer.Internal
{
	// Token: 0x0200047A RID: 1146
	public struct fsOption<T>
	{
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x0007ECFC File Offset: 0x0007CEFC
		public bool HasValue
		{
			get
			{
				return this._hasValue;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x0007ED04 File Offset: 0x0007CF04
		public bool IsEmpty
		{
			get
			{
				return !this._hasValue;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x0007ED0F File Offset: 0x0007CF0F
		public T Value
		{
			get
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException("fsOption is empty");
				}
				return this._value;
			}
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x0007ED2A File Offset: 0x0007CF2A
		public fsOption(T value)
		{
			this._hasValue = true;
			this._value = value;
		}

		// Token: 0x040015A7 RID: 5543
		private bool _hasValue;

		// Token: 0x040015A8 RID: 5544
		private T _value;

		// Token: 0x040015A9 RID: 5545
		public static fsOption<T> Empty;
	}
}
