using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Mono.Collections.Generic
{
	// Token: 0x020001C2 RID: 450
	internal sealed class ReadOnlyCollection<T> : Collection<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
	{
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00019690 File Offset: 0x00017890
		public static ReadOnlyCollection<T> Empty
		{
			get
			{
				if (ReadOnlyCollection<T>.empty != null)
				{
					return ReadOnlyCollection<T>.empty;
				}
				Interlocked.CompareExchange<ReadOnlyCollection<T>>(ref ReadOnlyCollection<T>.empty, new ReadOnlyCollection<T>(), null);
				return ReadOnlyCollection<T>.empty;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x000196B5 File Offset: 0x000178B5
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x000196B5 File Offset: 0x000178B5
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x000196B5 File Offset: 0x000178B5
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000196B8 File Offset: 0x000178B8
		private ReadOnlyCollection()
		{
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x000196C0 File Offset: 0x000178C0
		public ReadOnlyCollection(T[] array)
		{
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			this.Initialize(array, array.Length);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000196DB File Offset: 0x000178DB
		public ReadOnlyCollection(Collection<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException();
			}
			this.Initialize(collection.items, collection.size);
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x000196FE File Offset: 0x000178FE
		private void Initialize(T[] items, int size)
		{
			this.items = new T[size];
			Array.Copy(items, 0, this.items, 0, size);
			this.size = size;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00019722 File Offset: 0x00017922
		internal override void Grow(int desired)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00019722 File Offset: 0x00017922
		protected override void OnAdd(T item, int index)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00019722 File Offset: 0x00017922
		protected override void OnClear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00019722 File Offset: 0x00017922
		protected override void OnInsert(T item, int index)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00019722 File Offset: 0x00017922
		protected override void OnRemove(T item, int index)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00019722 File Offset: 0x00017922
		protected override void OnSet(T item, int index)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0400025B RID: 603
		private static ReadOnlyCollection<T> empty;
	}
}
