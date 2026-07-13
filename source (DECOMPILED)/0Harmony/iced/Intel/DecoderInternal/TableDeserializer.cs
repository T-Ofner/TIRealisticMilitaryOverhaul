using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Iced.Intel.Internal;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020007A6 RID: 1958
	[NullableContext(1)]
	[Nullable(0)]
	internal ref struct TableDeserializer
	{
		// Token: 0x0600252C RID: 9516 RVA: 0x0008037F File Offset: 0x0007E57F
		[NullableContext(0)]
		public TableDeserializer([Nullable(1)] OpCodeHandlerReader handlerReader, int maxIds, global::System.ReadOnlySpan<byte> data)
		{
			this.handlerReader = handlerReader;
			this.reader = new DataReader(data);
			this.idToHandler = new List<HandlerInfo>(maxIds);
			this.handlerArray = new OpCodeHandler[1];
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x000803AC File Offset: 0x0007E5AC
		public void Deserialize()
		{
			while (this.reader.CanRead)
			{
				SerializedDataKind serializedDataKind = (SerializedDataKind)this.reader.ReadByte();
				if (serializedDataKind != SerializedDataKind.HandlerReference)
				{
					if (serializedDataKind != SerializedDataKind.ArrayReference)
					{
						throw new InvalidOperationException();
					}
					this.idToHandler.Add(new HandlerInfo(this.ReadHandlers((int)this.reader.ReadCompressedUInt32())));
				}
				else
				{
					this.idToHandler.Add(new HandlerInfo(this.ReadHandler()));
				}
			}
			if (this.reader.CanRead)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x00080431 File Offset: 0x0007E631
		public LegacyOpCodeHandlerKind ReadLegacyOpCodeHandlerKind()
		{
			return (LegacyOpCodeHandlerKind)this.reader.ReadByte();
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x00080431 File Offset: 0x0007E631
		public VexOpCodeHandlerKind ReadVexOpCodeHandlerKind()
		{
			return (VexOpCodeHandlerKind)this.reader.ReadByte();
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x00080431 File Offset: 0x0007E631
		public EvexOpCodeHandlerKind ReadEvexOpCodeHandlerKind()
		{
			return (EvexOpCodeHandlerKind)this.reader.ReadByte();
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x0008043E File Offset: 0x0007E63E
		public Code ReadCode()
		{
			return (Code)this.reader.ReadCompressedUInt32();
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x00080431 File Offset: 0x0007E631
		public Register ReadRegister()
		{
			return (Register)this.reader.ReadByte();
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x0008043E File Offset: 0x0007E63E
		public DecoderOptions ReadDecoderOptions()
		{
			return (DecoderOptions)this.reader.ReadCompressedUInt32();
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x0008043E File Offset: 0x0007E63E
		public HandlerFlags ReadHandlerFlags()
		{
			return (HandlerFlags)this.reader.ReadCompressedUInt32();
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x0008043E File Offset: 0x0007E63E
		public LegacyHandlerFlags ReadLegacyHandlerFlags()
		{
			return (LegacyHandlerFlags)this.reader.ReadCompressedUInt32();
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x00080431 File Offset: 0x0007E631
		public TupleType ReadTupleType()
		{
			return (TupleType)this.reader.ReadByte();
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x0008044B File Offset: 0x0007E64B
		public bool ReadBoolean()
		{
			return this.reader.ReadByte() > 0;
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x0008043E File Offset: 0x0007E63E
		public int ReadInt32()
		{
			return (int)this.reader.ReadCompressedUInt32();
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x0008045B File Offset: 0x0007E65B
		public OpCodeHandler ReadHandler()
		{
			OpCodeHandler opCodeHandler = this.ReadHandlerOrNull();
			if (opCodeHandler == null)
			{
				throw new InvalidOperationException();
			}
			return opCodeHandler;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x0008046D File Offset: 0x0007E66D
		[NullableContext(2)]
		public OpCodeHandler ReadHandlerOrNull()
		{
			if (this.handlerReader.ReadHandlers(ref this, this.handlerArray, 0) != 1)
			{
				throw new InvalidOperationException();
			}
			return this.handlerArray[0];
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x00080494 File Offset: 0x0007E694
		[return: Nullable(new byte[] { 1, 2 })]
		public OpCodeHandler[] ReadHandlers(int count)
		{
			OpCodeHandler[] array = new OpCodeHandler[count];
			int num;
			for (int i = 0; i < array.Length; i += num)
			{
				num = this.handlerReader.ReadHandlers(ref this, array, i);
				if (num <= 0 || i + num > array.Length)
				{
					throw new InvalidOperationException();
				}
			}
			return array;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x000804D8 File Offset: 0x0007E6D8
		public OpCodeHandler ReadHandlerReference()
		{
			uint num = (uint)this.reader.ReadByte();
			OpCodeHandler handler = this.idToHandler[(int)num].handler;
			if (handler == null)
			{
				throw new InvalidOperationException();
			}
			return handler;
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x0008050C File Offset: 0x0007E70C
		public OpCodeHandler[] ReadArrayReference(uint kind)
		{
			if ((uint)this.reader.ReadByte() != kind)
			{
				throw new InvalidOperationException();
			}
			return this.GetTable((uint)this.reader.ReadByte());
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x00080533 File Offset: 0x0007E733
		public OpCodeHandler[] GetTable(uint index)
		{
			OpCodeHandler[] handlers = this.idToHandler[(int)index].handlers;
			if (handlers == null)
			{
				throw new InvalidOperationException();
			}
			return handlers;
		}

		// Token: 0x0400382D RID: 14381
		private DataReader reader;

		// Token: 0x0400382E RID: 14382
		private readonly OpCodeHandlerReader handlerReader;

		// Token: 0x0400382F RID: 14383
		private readonly List<HandlerInfo> idToHandler;

		// Token: 0x04003830 RID: 14384
		private readonly OpCodeHandler[] handlerArray;
	}
}
