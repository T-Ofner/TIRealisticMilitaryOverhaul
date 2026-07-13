using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Threading;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace MonoMod.Utils
{
	// Token: 0x02000876 RID: 2166
	[NullableContext(1)]
	[Nullable(0)]
	internal static class DynamicReferenceManager
	{
		// Token: 0x06002BE8 RID: 11240 RVA: 0x0009411C File Offset: 0x0009231C
		[NullableContext(0)]
		private static DataScope<DynamicReferenceCell> AllocReferenceCore([Nullable(1)] DynamicReferenceManager.Cell cell, out DynamicReferenceCell cellRef)
		{
			cellRef = default(DynamicReferenceCell);
			bool flag = false;
			try
			{
				DynamicReferenceManager.writeLock.Enter(ref flag);
				DynamicReferenceManager.Cell[] array = DynamicReferenceManager.cells;
				int num = DynamicReferenceManager.firstEmptyCell;
				if (num >= array.Length)
				{
					DynamicReferenceManager.Cell[] array2 = new DynamicReferenceManager.Cell[array.Length * 2];
					Array.Copy(array, array2, array.Length);
					array = (DynamicReferenceManager.cells = array2);
				}
				int num2 = num++;
				while (num < array.Length && array[num] != null)
				{
					num++;
				}
				DynamicReferenceManager.firstEmptyCell = num;
				Volatile.Write<DynamicReferenceManager.Cell>(ref array[num2], cell);
				cellRef = new DynamicReferenceCell(num2, cell.GetHashCode());
			}
			finally
			{
				if (flag)
				{
					DynamicReferenceManager.writeLock.Exit();
				}
			}
			return new DataScope<DynamicReferenceCell>(DynamicReferenceManager.ScopeHandler.Instance, cellRef);
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000941E4 File Offset: 0x000923E4
		[NullableContext(0)]
		private static DataScope<DynamicReferenceCell> AllocReferenceClass([Nullable(2)] object value, out DynamicReferenceCell cellRef)
		{
			return DynamicReferenceManager.AllocReferenceCore(new DynamicReferenceManager.RefCell
			{
				Value = value
			}, out cellRef);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000941F8 File Offset: 0x000923F8
		[NullableContext(0)]
		private static DataScope<DynamicReferenceCell> AllocReferenceStruct<[Nullable(2)] T>([Nullable(1)] in T value, out DynamicReferenceCell cellRef)
		{
			return DynamicReferenceManager.AllocReferenceCore(new DynamicReferenceManager.ValueCell<T>
			{
				Value = value
			}, out cellRef);
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x00094211 File Offset: 0x00092411
		[NullableContext(2)]
		[MethodImpl((MethodImplOptions)512)]
		[return: Nullable(0)]
		public unsafe static DataScope<DynamicReferenceCell> AllocReference<T>(in T value, out DynamicReferenceCell cellRef)
		{
			if (!typeof(T).IsValueType)
			{
				return DynamicReferenceManager.AllocReferenceClass(*Unsafe.As<T, object>(Unsafe.AsRef<T>(in value)), out cellRef);
			}
			return DynamicReferenceManager.AllocReferenceStruct<T>(in value, out cellRef);
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x00094240 File Offset: 0x00092440
		private static DynamicReferenceManager.Cell GetCell(DynamicReferenceCell cellRef)
		{
			DynamicReferenceManager.Cell cell = Volatile.Read<DynamicReferenceManager.Cell>(ref DynamicReferenceManager.cells[cellRef.Index]);
			if (cell == null || cell.GetHashCode() != cellRef.Hash)
			{
				throw new ArgumentException("Referenced cell no longer exists", "cellRef");
			}
			return cell;
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x0009428C File Offset: 0x0009248C
		[NullableContext(2)]
		public static object GetValue(DynamicReferenceCell cellRef)
		{
			DynamicReferenceManager.Cell cell = DynamicReferenceManager.GetCell(cellRef);
			ulong num = (ulong)cell.Type;
			if (num == 0UL)
			{
				return Unsafe.As<DynamicReferenceManager.RefCell>(cell).Value;
			}
			if (num != 1UL)
			{
				throw new InvalidOperationException("Cell is not of valid type");
			}
			return Unsafe.As<DynamicReferenceManager.ValueCellBase>(cell).BoxValue();
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000942D4 File Offset: 0x000924D4
		[NullableContext(2)]
		[MethodImpl((MethodImplOptions)512)]
		private static ref T GetValueRef<T>(DynamicReferenceCell cellRef)
		{
			DynamicReferenceManager.Cell cell = DynamicReferenceManager.GetCell(cellRef);
			ulong num = (ulong)cell.Type;
			if (num == 0UL)
			{
				Helpers.Assert(!typeof(T).IsValueType, null, "!typeof(T).IsValueType");
				DynamicReferenceManager.RefCell refCell = Unsafe.As<DynamicReferenceManager.RefCell>(cell);
				object value = refCell.Value;
				bool flag = value == null || value is T;
				Helpers.Assert(flag, null, "c.Value is null or T");
				return Unsafe.As<object, T>(ref refCell.Value);
			}
			if (num != 1UL)
			{
				throw new InvalidOperationException("Cell is not of valid type");
			}
			Helpers.Assert(typeof(T).IsValueType, null, "typeof(T).IsValueType");
			return ref ((DynamicReferenceManager.ValueCell<T>)cell).Value;
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0009437C File Offset: 0x0009257C
		[NullableContext(2)]
		[MethodImpl((MethodImplOptions)512)]
		private static ref T GetValueRefUnsafe<T>(DynamicReferenceCell cellRef)
		{
			DynamicReferenceManager.Cell cell = DynamicReferenceManager.GetCell(cellRef);
			if (default(T) == null)
			{
				return Unsafe.As<object, T>(ref Unsafe.As<DynamicReferenceManager.RefCell>(cell).Value);
			}
			return ref Unsafe.As<DynamicReferenceManager.ValueCell<T>>(cell).Value;
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000943BC File Offset: 0x000925BC
		[NullableContext(2)]
		public unsafe static T GetValue<T>(DynamicReferenceCell cellRef)
		{
			return *DynamicReferenceManager.GetValueRef<T>(cellRef);
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000943C9 File Offset: 0x000925C9
		[NullableContext(2)]
		internal static object GetValue(int index, int hash)
		{
			return DynamicReferenceManager.GetValue(new DynamicReferenceCell(index, hash));
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000943D7 File Offset: 0x000925D7
		[NullableContext(2)]
		internal static T GetValueT<T>(int index, int hash)
		{
			return DynamicReferenceManager.GetValue<T>(new DynamicReferenceCell(index, hash));
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000943E5 File Offset: 0x000925E5
		[NullableContext(2)]
		internal unsafe static T GetValueTUnsafe<T>(int index, int hash)
		{
			return *DynamicReferenceManager.GetValueRefUnsafe<T>(new DynamicReferenceCell(index, hash));
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000943F8 File Offset: 0x000925F8
		[NullableContext(2)]
		public unsafe static void SetValue<T>(DynamicReferenceCell cellRef, in T value)
		{
			*DynamicReferenceManager.GetValueRef<T>(cellRef) = value;
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x0009440C File Offset: 0x0009260C
		public static void EmitLoadReference(this ILProcessor il, DynamicReferenceCell cellRef)
		{
			Helpers.ThrowIfArgumentNull<ILProcessor>(il, "il");
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(Mono.Cecil.Cil.OpCodes.Call, il.Body.Method.Module.ImportReference(DynamicReferenceManager.Self_GetValue_ii));
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x00094470 File Offset: 0x00092670
		public static void EmitLoadReference(this ILCursor il, DynamicReferenceCell cellRef)
		{
			Helpers.ThrowIfArgumentNull<ILCursor>(il, "il");
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(Mono.Cecil.Cil.OpCodes.Call, il.Body.Method.Module.ImportReference(DynamicReferenceManager.Self_GetValue_ii));
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000944D4 File Offset: 0x000926D4
		public static void EmitLoadReference(this ILGenerator il, DynamicReferenceCell cellRef)
		{
			Helpers.ThrowIfArgumentNull<ILGenerator>(il, "il");
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(global::System.Reflection.Emit.OpCodes.Call, DynamicReferenceManager.Self_GetValue_ii);
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x00094520 File Offset: 0x00092720
		public static void EmitLoadTypedReference(this ILProcessor il, DynamicReferenceCell cellRef, Type type)
		{
			Helpers.ThrowIfArgumentNull<ILProcessor>(il, "il");
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(Mono.Cecil.Cil.OpCodes.Call, il.Body.Method.Module.ImportReference(DynamicReferenceManager.Self_GetValueT_ii.MakeGenericMethod(new Type[] { type })));
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x00094590 File Offset: 0x00092790
		public static void EmitLoadTypedReference(this ILCursor il, DynamicReferenceCell cellRef, Type type)
		{
			Helpers.ThrowIfArgumentNull<ILCursor>(il, "il");
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(Mono.Cecil.Cil.OpCodes.Call, il.Body.Method.Module.ImportReference(DynamicReferenceManager.Self_GetValueT_ii.MakeGenericMethod(new Type[] { type })));
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x00094604 File Offset: 0x00092804
		public static void EmitLoadTypedReference(this ILGenerator il, DynamicReferenceCell cellRef, Type type)
		{
			Helpers.ThrowIfArgumentNull<ILGenerator>(il, "il");
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(global::System.Reflection.Emit.OpCodes.Call, DynamicReferenceManager.Self_GetValueT_ii.MakeGenericMethod(new Type[] { type }));
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x00094660 File Offset: 0x00092860
		internal static void EmitLoadTypedReferenceUnsafe(this ILProcessor il, DynamicReferenceCell cellRef, Type type)
		{
			Helpers.ThrowIfArgumentNull<ILProcessor>(il, "il");
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(Mono.Cecil.Cil.OpCodes.Call, il.Body.Method.Module.ImportReference(DynamicReferenceManager.Self_GetValueTUnsafe_ii.MakeGenericMethod(new Type[] { type })));
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000946D0 File Offset: 0x000928D0
		internal static void EmitLoadTypedReferenceUnsafe(this ILCursor il, DynamicReferenceCell cellRef, Type type)
		{
			Helpers.ThrowIfArgumentNull<ILCursor>(il, "il");
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(Mono.Cecil.Cil.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(Mono.Cecil.Cil.OpCodes.Call, il.Body.Method.Module.ImportReference(DynamicReferenceManager.Self_GetValueTUnsafe_ii.MakeGenericMethod(new Type[] { type })));
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x00094744 File Offset: 0x00092944
		internal static void EmitLoadTypedReferenceUnsafe(this ILGenerator il, DynamicReferenceCell cellRef, Type type)
		{
			Helpers.ThrowIfArgumentNull<ILGenerator>(il, "il");
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, cellRef.Index);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, cellRef.Hash);
			il.Emit(global::System.Reflection.Emit.OpCodes.Call, DynamicReferenceManager.Self_GetValueTUnsafe_ii.MakeGenericMethod(new Type[] { type }));
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x0009479F File Offset: 0x0009299F
		[NullableContext(0)]
		public static DataScope<DynamicReferenceCell> EmitNewReference([Nullable(1)] this ILProcessor il, [Nullable(2)] object value, out DynamicReferenceCell cellRef)
		{
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<object>(in value, out cellRef);
			il.EmitLoadReference(cellRef);
			return dataScope;
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000947B5 File Offset: 0x000929B5
		[NullableContext(0)]
		public static DataScope<DynamicReferenceCell> EmitNewReference([Nullable(1)] this ILCursor il, [Nullable(2)] object value, out DynamicReferenceCell cellRef)
		{
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<object>(in value, out cellRef);
			il.EmitLoadReference(cellRef);
			return dataScope;
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000947CB File Offset: 0x000929CB
		[NullableContext(0)]
		public static DataScope<DynamicReferenceCell> EmitNewReference([Nullable(1)] this ILGenerator il, [Nullable(2)] object value, out DynamicReferenceCell cellRef)
		{
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<object>(in value, out cellRef);
			il.EmitLoadReference(cellRef);
			return dataScope;
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x000947E1 File Offset: 0x000929E1
		[NullableContext(2)]
		[return: Nullable(0)]
		public static DataScope<DynamicReferenceCell> EmitNewTypedReference<T>([Nullable(1)] this ILProcessor il, T value, out DynamicReferenceCell cellRef)
		{
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<T>(in value, out cellRef);
			il.EmitLoadTypedReferenceUnsafe(cellRef, typeof(T));
			return dataScope;
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x00094801 File Offset: 0x00092A01
		[NullableContext(2)]
		[return: Nullable(0)]
		public static DataScope<DynamicReferenceCell> EmitNewTypedReference<T>([Nullable(1)] this ILCursor il, T value, out DynamicReferenceCell cellRef)
		{
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<T>(in value, out cellRef);
			il.EmitLoadTypedReferenceUnsafe(cellRef, typeof(T));
			return dataScope;
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x00094821 File Offset: 0x00092A21
		[NullableContext(2)]
		[return: Nullable(0)]
		public static DataScope<DynamicReferenceCell> EmitNewTypedReference<T>([Nullable(1)] this ILGenerator il, T value, out DynamicReferenceCell cellRef)
		{
			DataScope<DynamicReferenceCell> dataScope = DynamicReferenceManager.AllocReference<T>(in value, out cellRef);
			il.EmitLoadTypedReferenceUnsafe(cellRef, typeof(T));
			return dataScope;
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x00094844 File Offset: 0x00092A44
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicReferenceManager()
		{
			MethodInfo method = typeof(DynamicReferenceManager).GetMethod("GetValue", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(int),
				typeof(int)
			}, null);
			if (method == null)
			{
				throw new InvalidOperationException("GetValue doesn't exist?!?!?!?");
			}
			DynamicReferenceManager.Self_GetValue_ii = method;
			MethodInfo method2 = typeof(DynamicReferenceManager).GetMethod("GetValueT", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(int),
				typeof(int)
			}, null);
			if (method2 == null)
			{
				throw new InvalidOperationException("GetValueT doesn't exist?!?!?!?");
			}
			DynamicReferenceManager.Self_GetValueT_ii = method2;
			MethodInfo method3 = typeof(DynamicReferenceManager).GetMethod("GetValueTUnsafe", BindingFlags.Static | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(int),
				typeof(int)
			}, null);
			if (method3 == null)
			{
				throw new InvalidOperationException("GetValueTUnsafe doesn't exist?!?!?!?");
			}
			DynamicReferenceManager.Self_GetValueTUnsafe_ii = method3;
		}

		// Token: 0x040039FE RID: 14846
		[NativeInteger]
		private const UIntPtr RefValueCell = 0;

		// Token: 0x040039FF RID: 14847
		[NativeInteger]
		private const UIntPtr ValueTypeCell = 1;

		// Token: 0x04003A00 RID: 14848
		private static SpinLock writeLock = new SpinLock(false);

		// Token: 0x04003A01 RID: 14849
		[Nullable(new byte[] { 1, 2 })]
		private static volatile DynamicReferenceManager.Cell[] cells = new DynamicReferenceManager.Cell[16];

		// Token: 0x04003A02 RID: 14850
		private static volatile int firstEmptyCell;

		// Token: 0x04003A03 RID: 14851
		private static readonly MethodInfo Self_GetValue_ii;

		// Token: 0x04003A04 RID: 14852
		private static readonly MethodInfo Self_GetValueT_ii;

		// Token: 0x04003A05 RID: 14853
		private static readonly MethodInfo Self_GetValueTUnsafe_ii;

		// Token: 0x02000877 RID: 2167
		[NullableContext(0)]
		private abstract class Cell
		{
			// Token: 0x06002C05 RID: 11269 RVA: 0x0009494E File Offset: 0x00092B4E
			protected Cell([NativeInteger] UIntPtr type)
			{
				this.Type = type;
			}

			// Token: 0x04003A06 RID: 14854
			[NativeInteger]
			public readonly UIntPtr Type;
		}

		// Token: 0x02000878 RID: 2168
		[NullableContext(0)]
		private class RefCell : DynamicReferenceManager.Cell
		{
			// Token: 0x06002C06 RID: 11270 RVA: 0x0009495D File Offset: 0x00092B5D
			public RefCell()
				: base((UIntPtr)((IntPtr)0))
			{
			}

			// Token: 0x04003A07 RID: 14855
			[Nullable(2)]
			public object Value;
		}

		// Token: 0x02000879 RID: 2169
		[NullableContext(0)]
		private abstract class ValueCellBase : DynamicReferenceManager.Cell
		{
			// Token: 0x06002C07 RID: 11271 RVA: 0x00094967 File Offset: 0x00092B67
			public ValueCellBase()
				: base((UIntPtr)((IntPtr)1))
			{
			}

			// Token: 0x06002C08 RID: 11272
			[NullableContext(2)]
			public abstract object BoxValue();
		}

		// Token: 0x0200087A RID: 2170
		[NullableContext(2)]
		[Nullable(0)]
		private class ValueCell<T> : DynamicReferenceManager.ValueCellBase
		{
			// Token: 0x06002C09 RID: 11273 RVA: 0x00094971 File Offset: 0x00092B71
			public override object BoxValue()
			{
				return this.Value;
			}

			// Token: 0x04003A08 RID: 14856
			public T Value;
		}

		// Token: 0x0200087B RID: 2171
		[NullableContext(0)]
		private sealed class ScopeHandler : ScopeHandlerBase<DynamicReferenceCell>
		{
			// Token: 0x06002C0B RID: 11275 RVA: 0x00094988 File Offset: 0x00092B88
			public override void EndScope(DynamicReferenceCell data)
			{
				bool flag = false;
				try
				{
					DynamicReferenceManager.writeLock.Enter(ref flag);
					DynamicReferenceManager.Cell[] cells = DynamicReferenceManager.cells;
					DynamicReferenceManager.Cell cell = Volatile.Read<DynamicReferenceManager.Cell>(ref cells[data.Index]);
					if (cell != null && cell.GetHashCode() == data.Hash)
					{
						Volatile.Write<DynamicReferenceManager.Cell>(ref cells[data.Index], null);
						DynamicReferenceManager.firstEmptyCell = Math.Min(DynamicReferenceManager.firstEmptyCell, data.Index);
					}
				}
				finally
				{
					if (flag)
					{
						DynamicReferenceManager.writeLock.Exit();
					}
				}
			}

			// Token: 0x04003A09 RID: 14857
			[Nullable(1)]
			public static readonly DynamicReferenceManager.ScopeHandler Instance = new DynamicReferenceManager.ScopeHandler();
		}
	}
}
