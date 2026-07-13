using System;
using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F1 RID: 1777
	[ComVisible(true)]
	public sealed class SerializationInfoEnumerator : IEnumerator
	{
		// Token: 0x06004AFB RID: 19195 RVA: 0x0010C481 File Offset: 0x0010A681
		internal SerializationInfoEnumerator(string[] members, object[] info, Type[] types, int numItems)
		{
			this.m_members = members;
			this.m_data = info;
			this.m_types = types;
			this.m_numItems = numItems - 1;
			this.m_currItem = -1;
			this.m_current = false;
		}

		// Token: 0x06004AFC RID: 19196 RVA: 0x0010C4B6 File Offset: 0x0010A6B6
		public bool MoveNext()
		{
			if (this.m_currItem < this.m_numItems)
			{
				this.m_currItem++;
				this.m_current = true;
			}
			else
			{
				this.m_current = false;
			}
			return this.m_current;
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06004AFD RID: 19197 RVA: 0x0010C4EC File Offset: 0x0010A6EC
		object IEnumerator.Current
		{
			get
			{
				if (!this.m_current)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
				}
				return new SerializationEntry(this.m_members[this.m_currItem], this.m_data[this.m_currItem], this.m_types[this.m_currItem]);
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06004AFE RID: 19198 RVA: 0x0010C544 File Offset: 0x0010A744
		public SerializationEntry Current
		{
			get
			{
				if (!this.m_current)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
				}
				return new SerializationEntry(this.m_members[this.m_currItem], this.m_data[this.m_currItem], this.m_types[this.m_currItem]);
			}
		}

		// Token: 0x06004AFF RID: 19199 RVA: 0x0010C595 File Offset: 0x0010A795
		public void Reset()
		{
			this.m_currItem = -1;
			this.m_current = false;
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06004B00 RID: 19200 RVA: 0x0010C5A5 File Offset: 0x0010A7A5
		public string Name
		{
			get
			{
				if (!this.m_current)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
				}
				return this.m_members[this.m_currItem];
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06004B01 RID: 19201 RVA: 0x0010C5CC File Offset: 0x0010A7CC
		public object Value
		{
			get
			{
				if (!this.m_current)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
				}
				return this.m_data[this.m_currItem];
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06004B02 RID: 19202 RVA: 0x0010C5F3 File Offset: 0x0010A7F3
		public Type ObjectType
		{
			get
			{
				if (!this.m_current)
				{
					throw new InvalidOperationException(Environment.GetResourceString("Enumeration has either not started or has already finished."));
				}
				return this.m_types[this.m_currItem];
			}
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal SerializationInfoEnumerator()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400271D RID: 10013
		private string[] m_members;

		// Token: 0x0400271E RID: 10014
		private object[] m_data;

		// Token: 0x0400271F RID: 10015
		private Type[] m_types;

		// Token: 0x04002720 RID: 10016
		private int m_numItems;

		// Token: 0x04002721 RID: 10017
		private int m_currItem;

		// Token: 0x04002722 RID: 10018
		private bool m_current;
	}
}
