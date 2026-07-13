using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x0200003D RID: 61
	internal class TMP_ObjectPool<T> where T : new()
	{
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00011619 File Offset: 0x0000F819
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00011621 File Offset: 0x0000F821
		public int countAll { get; private set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0001162A File Offset: 0x0000F82A
		public int countActive
		{
			get
			{
				return this.countAll - this.countInactive;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00011639 File Offset: 0x0000F839
		public int countInactive
		{
			get
			{
				return this.m_Stack.Count;
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00011646 File Offset: 0x0000F846
		public TMP_ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
		{
			this.m_ActionOnGet = actionOnGet;
			this.m_ActionOnRelease = actionOnRelease;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00011668 File Offset: 0x0000F868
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

		// Token: 0x060002D5 RID: 725 RVA: 0x000116BC File Offset: 0x0000F8BC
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

		// Token: 0x040001D3 RID: 467
		private readonly Stack<T> m_Stack = new Stack<T>();

		// Token: 0x040001D4 RID: 468
		private readonly UnityAction<T> m_ActionOnGet;

		// Token: 0x040001D5 RID: 469
		private readonly UnityAction<T> m_ActionOnRelease;
	}
}
