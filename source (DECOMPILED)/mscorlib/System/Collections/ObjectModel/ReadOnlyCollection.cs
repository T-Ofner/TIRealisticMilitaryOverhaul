using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Collections.ObjectModel
{
	// Token: 0x020009F0 RID: 2544
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(Mscorlib_CollectionDebugView<>))]
	[ComVisible(false)]
	[Serializable]
	public class ReadOnlyCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		// Token: 0x06005E38 RID: 24120 RVA: 0x00137162 File Offset: 0x00135362
		public ReadOnlyCollection(IList<T> list)
		{
			if (list == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.list);
			}
			this.list = list;
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06005E39 RID: 24121 RVA: 0x0013717A File Offset: 0x0013537A
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x170010B5 RID: 4277
		public T this[int index]
		{
			get
			{
				return this.list[index];
			}
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x00137195 File Offset: 0x00135395
		public bool Contains(T value)
		{
			return this.list.Contains(value);
		}

		// Token: 0x06005E3C RID: 24124 RVA: 0x001371A3 File Offset: 0x001353A3
		public void CopyTo(T[] array, int index)
		{
			this.list.CopyTo(array, index);
		}

		// Token: 0x06005E3D RID: 24125 RVA: 0x001371B2 File Offset: 0x001353B2
		public IEnumerator<T> GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x06005E3E RID: 24126 RVA: 0x001371BF File Offset: 0x001353BF
		public int IndexOf(T value)
		{
			return this.list.IndexOf(value);
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06005E3F RID: 24127 RVA: 0x001371CD File Offset: 0x001353CD
		protected IList<T> Items
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06005E40 RID: 24128 RVA: 0x00003B29 File Offset: 0x00001D29
		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170010B8 RID: 4280
		T IList<T>.this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}
		}

		// Token: 0x06005E43 RID: 24131 RVA: 0x001371D5 File Offset: 0x001353D5
		void ICollection<T>.Add(T value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E44 RID: 24132 RVA: 0x001371D5 File Offset: 0x001353D5
		void ICollection<T>.Clear()
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E45 RID: 24133 RVA: 0x001371D5 File Offset: 0x001353D5
		void IList<T>.Insert(int index, T value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E46 RID: 24134 RVA: 0x001371DE File Offset: 0x001353DE
		bool ICollection<T>.Remove(T value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			return false;
		}

		// Token: 0x06005E47 RID: 24135 RVA: 0x001371D5 File Offset: 0x001353D5
		void IList<T>.RemoveAt(int index)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E48 RID: 24136 RVA: 0x001371E8 File Offset: 0x001353E8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06005E49 RID: 24137 RVA: 0x00015ED5 File Offset: 0x000140D5
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06005E4A RID: 24138 RVA: 0x001371F8 File Offset: 0x001353F8
		object ICollection.SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					ICollection collection = this.list as ICollection;
					if (collection != null)
					{
						this._syncRoot = collection.SyncRoot;
					}
					else
					{
						Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
					}
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06005E4B RID: 24139 RVA: 0x00137244 File Offset: 0x00135444
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			if (array.Rank != 1)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
			}
			if (array.GetLowerBound(0) != 0)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_NonZeroLowerBound);
			}
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - index < this.Count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			T[] array2 = array as T[];
			if (array2 != null)
			{
				this.list.CopyTo(array2, index);
				return;
			}
			Type elementType = array.GetType().GetElementType();
			Type typeFromHandle = typeof(T);
			if (!elementType.IsAssignableFrom(typeFromHandle) && !typeFromHandle.IsAssignableFrom(elementType))
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
			object[] array3 = array as object[];
			if (array3 == null)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
			int count = this.list.Count;
			try
			{
				for (int i = 0; i < count; i++)
				{
					array3[index++] = this.list[i];
				}
			}
			catch (ArrayTypeMismatchException)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06005E4C RID: 24140 RVA: 0x00003B29 File Offset: 0x00001D29
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06005E4D RID: 24141 RVA: 0x00003B29 File Offset: 0x00001D29
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170010BD RID: 4285
		object IList.this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			}
		}

		// Token: 0x06005E50 RID: 24144 RVA: 0x0013735B File Offset: 0x0013555B
		int IList.Add(object value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
			return -1;
		}

		// Token: 0x06005E51 RID: 24145 RVA: 0x001371D5 File Offset: 0x001353D5
		void IList.Clear()
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E52 RID: 24146 RVA: 0x00137368 File Offset: 0x00135568
		private static bool IsCompatibleObject(object value)
		{
			return value is T || (value == null && default(T) == null);
		}

		// Token: 0x06005E53 RID: 24147 RVA: 0x00137395 File Offset: 0x00135595
		bool IList.Contains(object value)
		{
			return ReadOnlyCollection<T>.IsCompatibleObject(value) && this.Contains((T)((object)value));
		}

		// Token: 0x06005E54 RID: 24148 RVA: 0x001373AD File Offset: 0x001355AD
		int IList.IndexOf(object value)
		{
			if (ReadOnlyCollection<T>.IsCompatibleObject(value))
			{
				return this.IndexOf((T)((object)value));
			}
			return -1;
		}

		// Token: 0x06005E55 RID: 24149 RVA: 0x001371D5 File Offset: 0x001353D5
		void IList.Insert(int index, object value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E56 RID: 24150 RVA: 0x001371D5 File Offset: 0x001353D5
		void IList.Remove(object value)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x06005E57 RID: 24151 RVA: 0x001371D5 File Offset: 0x001353D5
		void IList.RemoveAt(int index)
		{
			ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ReadOnlyCollection);
		}

		// Token: 0x04002FBE RID: 12222
		private IList<T> list;

		// Token: 0x04002FBF RID: 12223
		[NonSerialized]
		private object _syncRoot;
	}
}
