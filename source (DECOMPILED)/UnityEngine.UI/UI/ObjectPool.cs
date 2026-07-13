using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	// Token: 0x0200003D RID: 61
	internal class ObjectPool<T> where T : new()
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00015AD9 File Offset: 0x00013CD9
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00015AE1 File Offset: 0x00013CE1
		public int countAll { get; private set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00015AEA File Offset: 0x00013CEA
		public int countActive
		{
			get
			{
				return this.countAll - this.countInactive;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00015AF9 File Offset: 0x00013CF9
		public int countInactive
		{
			get
			{
				return this.m_Stack.Count;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00015B06 File Offset: 0x00013D06
		public ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
		{
			this.m_ActionOnGet = actionOnGet;
			this.m_ActionOnRelease = actionOnRelease;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00015B28 File Offset: 0x00013D28
		public T Get()
		{
			T t;
			if (this.m_Stack.Count == 0)
			{
				t = new T();
				int countAll = this.countAll;
				this.countAll = countAll + 1;
			}
			else
			{
				t = this.m_Stack.Pop();
			}
			if (this.m_ActionOnGet != null)
			{
				this.m_ActionOnGet(t);
			}
			return t;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00015B7C File Offset: 0x00013D7C
		public void Release(T element)
		{
			if (this.m_Stack.Count > 0 && this.m_Stack.Peek() == element)
			{
				Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
			}
			if (this.m_ActionOnRelease != null)
			{
				this.m_ActionOnRelease(element);
			}
			this.m_Stack.Push(element);
		}

		// Token: 0x0400017D RID: 381
		private readonly Stack<T> m_Stack = new Stack<T>();

		// Token: 0x0400017E RID: 382
		private readonly UnityAction<T> m_ActionOnGet;

		// Token: 0x0400017F RID: 383
		private readonly UnityAction<T> m_ActionOnRelease;
	}
}
