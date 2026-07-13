using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace System.Collections.Concurrent
{
	// Token: 0x02000A02 RID: 2562
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView<>))]
	[Serializable]
	public class ConcurrentStack<T> : IProducerConsumerCollection<T>, IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		// Token: 0x06005F2C RID: 24364 RVA: 0x00002111 File Offset: 0x00000311
		public ConcurrentStack()
		{
		}

		// Token: 0x06005F2D RID: 24365 RVA: 0x0013A1BB File Offset: 0x001383BB
		public ConcurrentStack(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.InitializeFromCollection(collection);
		}

		// Token: 0x06005F2E RID: 24366 RVA: 0x0013A1D8 File Offset: 0x001383D8
		private void InitializeFromCollection(IEnumerable<T> collection)
		{
			ConcurrentStack<T>.Node node = null;
			foreach (T t in collection)
			{
				node = new ConcurrentStack<T>.Node(t)
				{
					_next = node
				};
			}
			this._head = node;
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06005F2F RID: 24367 RVA: 0x0013A230 File Offset: 0x00138430
		public bool IsEmpty
		{
			get
			{
				return this._head == null;
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06005F30 RID: 24368 RVA: 0x0013A240 File Offset: 0x00138440
		public int Count
		{
			get
			{
				int num = 0;
				for (ConcurrentStack<T>.Node node = this._head; node != null; node = node._next)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06005F31 RID: 24369 RVA: 0x00015ED5 File Offset: 0x000140D5
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06005F32 RID: 24370 RVA: 0x00138BF0 File Offset: 0x00136DF0
		object ICollection.SyncRoot
		{
			get
			{
				throw new NotSupportedException("The SyncRoot property may not be used for the synchronization of concurrent collections.");
			}
		}

		// Token: 0x06005F33 RID: 24371 RVA: 0x0013A269 File Offset: 0x00138469
		public void Clear()
		{
			this._head = null;
		}

		// Token: 0x06005F34 RID: 24372 RVA: 0x0013A274 File Offset: 0x00138474
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			((ICollection)this.ToList()).CopyTo(array, index);
		}

		// Token: 0x06005F35 RID: 24373 RVA: 0x0013A291 File Offset: 0x00138491
		public void CopyTo(T[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			this.ToList().CopyTo(array, index);
		}

		// Token: 0x06005F36 RID: 24374 RVA: 0x0013A2B0 File Offset: 0x001384B0
		public void Push(T item)
		{
			ConcurrentStack<T>.Node node = new ConcurrentStack<T>.Node(item);
			node._next = this._head;
			if (Interlocked.CompareExchange<ConcurrentStack<T>.Node>(ref this._head, node, node._next) == node._next)
			{
				return;
			}
			this.PushCore(node, node);
		}

		// Token: 0x06005F37 RID: 24375 RVA: 0x0013A2F5 File Offset: 0x001384F5
		public void PushRange(T[] items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			this.PushRange(items, 0, items.Length);
		}

		// Token: 0x06005F38 RID: 24376 RVA: 0x0013A310 File Offset: 0x00138510
		public void PushRange(T[] items, int startIndex, int count)
		{
			ConcurrentStack<T>.ValidatePushPopRangeInput(items, startIndex, count);
			if (count == 0)
			{
				return;
			}
			ConcurrentStack<T>.Node node2;
			ConcurrentStack<T>.Node node = (node2 = new ConcurrentStack<T>.Node(items[startIndex]));
			for (int i = startIndex + 1; i < startIndex + count; i++)
			{
				node2 = new ConcurrentStack<T>.Node(items[i])
				{
					_next = node2
				};
			}
			node._next = this._head;
			if (Interlocked.CompareExchange<ConcurrentStack<T>.Node>(ref this._head, node2, node._next) == node._next)
			{
				return;
			}
			this.PushCore(node2, node);
		}

		// Token: 0x06005F39 RID: 24377 RVA: 0x0013A390 File Offset: 0x00138590
		private void PushCore(ConcurrentStack<T>.Node head, ConcurrentStack<T>.Node tail)
		{
			SpinWait spinWait = default(SpinWait);
			do
			{
				spinWait.SpinOnce();
				tail._next = this._head;
			}
			while (Interlocked.CompareExchange<ConcurrentStack<T>.Node>(ref this._head, head, tail._next) != tail._next);
			if (CDSCollectionETWBCLProvider.Log.IsEnabled())
			{
				CDSCollectionETWBCLProvider.Log.ConcurrentStack_FastPushFailed(spinWait.Count);
			}
		}

		// Token: 0x06005F3A RID: 24378 RVA: 0x0013A3F4 File Offset: 0x001385F4
		private static void ValidatePushPopRangeInput(T[] items, int startIndex, int count)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "The count argument must be greater than or equal to zero.");
			}
			int num = items.Length;
			if (startIndex >= num || startIndex < 0)
			{
				throw new ArgumentOutOfRangeException("startIndex", "The startIndex argument must be greater than or equal to zero.");
			}
			if (num - count < startIndex)
			{
				throw new ArgumentException("The sum of the startIndex and count arguments must be less than or equal to the collection's Count.");
			}
		}

		// Token: 0x06005F3B RID: 24379 RVA: 0x0013A450 File Offset: 0x00138650
		bool IProducerConsumerCollection<T>.TryAdd(T item)
		{
			this.Push(item);
			return true;
		}

		// Token: 0x06005F3C RID: 24380 RVA: 0x0013A45C File Offset: 0x0013865C
		public bool TryPeek(out T result)
		{
			ConcurrentStack<T>.Node head = this._head;
			if (head == null)
			{
				result = default(T);
				return false;
			}
			result = head._value;
			return true;
		}

		// Token: 0x06005F3D RID: 24381 RVA: 0x0013A48C File Offset: 0x0013868C
		public bool TryPop(out T result)
		{
			ConcurrentStack<T>.Node head = this._head;
			if (head == null)
			{
				result = default(T);
				return false;
			}
			if (Interlocked.CompareExchange<ConcurrentStack<T>.Node>(ref this._head, head._next, head) == head)
			{
				result = head._value;
				return true;
			}
			return this.TryPopCore(out result);
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x0013A4D8 File Offset: 0x001386D8
		public int TryPopRange(T[] items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			return this.TryPopRange(items, 0, items.Length);
		}

		// Token: 0x06005F3F RID: 24383 RVA: 0x0013A4F4 File Offset: 0x001386F4
		public int TryPopRange(T[] items, int startIndex, int count)
		{
			ConcurrentStack<T>.ValidatePushPopRangeInput(items, startIndex, count);
			if (count == 0)
			{
				return 0;
			}
			ConcurrentStack<T>.Node node;
			int num = this.TryPopCore(count, out node);
			if (num > 0)
			{
				ConcurrentStack<T>.CopyRemovedItems(node, items, startIndex, num);
			}
			return num;
		}

		// Token: 0x06005F40 RID: 24384 RVA: 0x0013A528 File Offset: 0x00138728
		private bool TryPopCore(out T result)
		{
			ConcurrentStack<T>.Node node;
			if (this.TryPopCore(1, out node) == 1)
			{
				result = node._value;
				return true;
			}
			result = default(T);
			return false;
		}

		// Token: 0x06005F41 RID: 24385 RVA: 0x0013A558 File Offset: 0x00138758
		private int TryPopCore(int count, out ConcurrentStack<T>.Node poppedHead)
		{
			SpinWait spinWait = default(SpinWait);
			int num = 1;
			Random random = null;
			ConcurrentStack<T>.Node head;
			int num2;
			for (;;)
			{
				head = this._head;
				if (head == null)
				{
					break;
				}
				ConcurrentStack<T>.Node node = head;
				num2 = 1;
				while (num2 < count && node._next != null)
				{
					node = node._next;
					num2++;
				}
				if (Interlocked.CompareExchange<ConcurrentStack<T>.Node>(ref this._head, node._next, head) == head)
				{
					goto Block_5;
				}
				for (int i = 0; i < num; i++)
				{
					spinWait.SpinOnce();
				}
				if (spinWait.NextSpinWillYield)
				{
					if (random == null)
					{
						random = new Random();
					}
					num = random.Next(1, 8);
				}
				else
				{
					num *= 2;
				}
			}
			if (count == 1 && CDSCollectionETWBCLProvider.Log.IsEnabled())
			{
				CDSCollectionETWBCLProvider.Log.ConcurrentStack_FastPopFailed(spinWait.Count);
			}
			poppedHead = null;
			return 0;
			Block_5:
			if (count == 1 && CDSCollectionETWBCLProvider.Log.IsEnabled())
			{
				CDSCollectionETWBCLProvider.Log.ConcurrentStack_FastPopFailed(spinWait.Count);
			}
			poppedHead = head;
			return num2;
		}

		// Token: 0x06005F42 RID: 24386 RVA: 0x0013A644 File Offset: 0x00138844
		private static void CopyRemovedItems(ConcurrentStack<T>.Node head, T[] collection, int startIndex, int nodesCount)
		{
			ConcurrentStack<T>.Node node = head;
			for (int i = startIndex; i < startIndex + nodesCount; i++)
			{
				collection[i] = node._value;
				node = node._next;
			}
		}

		// Token: 0x06005F43 RID: 24387 RVA: 0x0013A675 File Offset: 0x00138875
		bool IProducerConsumerCollection<T>.TryTake(out T item)
		{
			return this.TryPop(out item);
		}

		// Token: 0x06005F44 RID: 24388 RVA: 0x0013A680 File Offset: 0x00138880
		public T[] ToArray()
		{
			ConcurrentStack<T>.Node head = this._head;
			if (head != null)
			{
				return this.ToList(head).ToArray();
			}
			return Array.Empty<T>();
		}

		// Token: 0x06005F45 RID: 24389 RVA: 0x0013A6AB File Offset: 0x001388AB
		private List<T> ToList()
		{
			return this.ToList(this._head);
		}

		// Token: 0x06005F46 RID: 24390 RVA: 0x0013A6BC File Offset: 0x001388BC
		private List<T> ToList(ConcurrentStack<T>.Node curr)
		{
			List<T> list = new List<T>();
			while (curr != null)
			{
				list.Add(curr._value);
				curr = curr._next;
			}
			return list;
		}

		// Token: 0x06005F47 RID: 24391 RVA: 0x0013A6E9 File Offset: 0x001388E9
		public IEnumerator<T> GetEnumerator()
		{
			return this.GetEnumerator(this._head);
		}

		// Token: 0x06005F48 RID: 24392 RVA: 0x0013A6F9 File Offset: 0x001388F9
		private IEnumerator<T> GetEnumerator(ConcurrentStack<T>.Node head)
		{
			for (ConcurrentStack<T>.Node current = head; current != null; current = current._next)
			{
				yield return current._value;
			}
			yield break;
		}

		// Token: 0x06005F49 RID: 24393 RVA: 0x0013940F File Offset: 0x0013760F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<T>)this).GetEnumerator();
		}

		// Token: 0x04003005 RID: 12293
		private volatile ConcurrentStack<T>.Node _head;

		// Token: 0x04003006 RID: 12294
		private const int BACKOFF_MAX_YIELDS = 8;

		// Token: 0x02000A03 RID: 2563
		[Serializable]
		private class Node
		{
			// Token: 0x06005F4A RID: 24394 RVA: 0x0013A708 File Offset: 0x00138908
			internal Node(T value)
			{
				this._value = value;
				this._next = null;
			}

			// Token: 0x04003007 RID: 12295
			internal readonly T _value;

			// Token: 0x04003008 RID: 12296
			internal ConcurrentStack<T>.Node _next;
		}
	}
}
