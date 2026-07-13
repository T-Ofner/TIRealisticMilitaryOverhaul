using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000372 RID: 882
	[ComVisible(true)]
	public class OpCodes
	{
		// Token: 0x06002856 RID: 10326 RVA: 0x00002111 File Offset: 0x00000311
		internal OpCodes()
		{
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x0008F6C8 File Offset: 0x0008D8C8
		public static bool TakesSingleByteArgument(OpCode inst)
		{
			OperandType operandType = inst.OperandType;
			return operandType == OperandType.ShortInlineBrTarget || operandType == OperandType.ShortInlineI || operandType == OperandType.ShortInlineR || operandType == OperandType.ShortInlineVar;
		}

		// Token: 0x040014B6 RID: 5302
		public static readonly OpCode Nop = new OpCode(1179903, 84215041);

		// Token: 0x040014B7 RID: 5303
		public static readonly OpCode Break = new OpCode(1180159, 17106177);

		// Token: 0x040014B8 RID: 5304
		public static readonly OpCode Ldarg_0 = new OpCode(1245951, 84214017);

		// Token: 0x040014B9 RID: 5305
		public static readonly OpCode Ldarg_1 = new OpCode(1246207, 84214017);

		// Token: 0x040014BA RID: 5306
		public static readonly OpCode Ldarg_2 = new OpCode(1246463, 84214017);

		// Token: 0x040014BB RID: 5307
		public static readonly OpCode Ldarg_3 = new OpCode(1246719, 84214017);

		// Token: 0x040014BC RID: 5308
		public static readonly OpCode Ldloc_0 = new OpCode(1246975, 84214017);

		// Token: 0x040014BD RID: 5309
		public static readonly OpCode Ldloc_1 = new OpCode(1247231, 84214017);

		// Token: 0x040014BE RID: 5310
		public static readonly OpCode Ldloc_2 = new OpCode(1247487, 84214017);

		// Token: 0x040014BF RID: 5311
		public static readonly OpCode Ldloc_3 = new OpCode(1247743, 84214017);

		// Token: 0x040014C0 RID: 5312
		public static readonly OpCode Stloc_0 = new OpCode(17959679, 84214017);

		// Token: 0x040014C1 RID: 5313
		public static readonly OpCode Stloc_1 = new OpCode(17959935, 84214017);

		// Token: 0x040014C2 RID: 5314
		public static readonly OpCode Stloc_2 = new OpCode(17960191, 84214017);

		// Token: 0x040014C3 RID: 5315
		public static readonly OpCode Stloc_3 = new OpCode(17960447, 84214017);

		// Token: 0x040014C4 RID: 5316
		public static readonly OpCode Ldarg_S = new OpCode(1249023, 85065985);

		// Token: 0x040014C5 RID: 5317
		public static readonly OpCode Ldarga_S = new OpCode(1380351, 85065985);

		// Token: 0x040014C6 RID: 5318
		public static readonly OpCode Starg_S = new OpCode(17961215, 85065985);

		// Token: 0x040014C7 RID: 5319
		public static readonly OpCode Ldloc_S = new OpCode(1249791, 85065985);

		// Token: 0x040014C8 RID: 5320
		public static readonly OpCode Ldloca_S = new OpCode(1381119, 85065985);

		// Token: 0x040014C9 RID: 5321
		public static readonly OpCode Stloc_S = new OpCode(17961983, 85065985);

		// Token: 0x040014CA RID: 5322
		public static readonly OpCode Ldnull = new OpCode(1643775, 84215041);

		// Token: 0x040014CB RID: 5323
		public static readonly OpCode Ldc_I4_M1 = new OpCode(1381887, 84214017);

		// Token: 0x040014CC RID: 5324
		public static readonly OpCode Ldc_I4_0 = new OpCode(1382143, 84214017);

		// Token: 0x040014CD RID: 5325
		public static readonly OpCode Ldc_I4_1 = new OpCode(1382399, 84214017);

		// Token: 0x040014CE RID: 5326
		public static readonly OpCode Ldc_I4_2 = new OpCode(1382655, 84214017);

		// Token: 0x040014CF RID: 5327
		public static readonly OpCode Ldc_I4_3 = new OpCode(1382911, 84214017);

		// Token: 0x040014D0 RID: 5328
		public static readonly OpCode Ldc_I4_4 = new OpCode(1383167, 84214017);

		// Token: 0x040014D1 RID: 5329
		public static readonly OpCode Ldc_I4_5 = new OpCode(1383423, 84214017);

		// Token: 0x040014D2 RID: 5330
		public static readonly OpCode Ldc_I4_6 = new OpCode(1383679, 84214017);

		// Token: 0x040014D3 RID: 5331
		public static readonly OpCode Ldc_I4_7 = new OpCode(1383935, 84214017);

		// Token: 0x040014D4 RID: 5332
		public static readonly OpCode Ldc_I4_8 = new OpCode(1384191, 84214017);

		// Token: 0x040014D5 RID: 5333
		public static readonly OpCode Ldc_I4_S = new OpCode(1384447, 84934913);

		// Token: 0x040014D6 RID: 5334
		public static readonly OpCode Ldc_I4 = new OpCode(1384703, 84018433);

		// Token: 0x040014D7 RID: 5335
		public static readonly OpCode Ldc_I8 = new OpCode(1450495, 84083969);

		// Token: 0x040014D8 RID: 5336
		public static readonly OpCode Ldc_R4 = new OpCode(1516287, 85001473);

		// Token: 0x040014D9 RID: 5337
		public static readonly OpCode Ldc_R8 = new OpCode(1582079, 84346113);

		// Token: 0x040014DA RID: 5338
		public static readonly OpCode Dup = new OpCode(18097663, 84215041);

		// Token: 0x040014DB RID: 5339
		public static readonly OpCode Pop = new OpCode(17966847, 84215041);

		// Token: 0x040014DC RID: 5340
		public static readonly OpCode Jmp = new OpCode(1189887, 33817857);

		// Token: 0x040014DD RID: 5341
		public static readonly OpCode Call = new OpCode(437987583, 33817857);

		// Token: 0x040014DE RID: 5342
		public static readonly OpCode Calli = new OpCode(437987839, 34145537);

		// Token: 0x040014DF RID: 5343
		public static readonly OpCode Ret = new OpCode(437398271, 117769473);

		// Token: 0x040014E0 RID: 5344
		public static readonly OpCode Br_S = new OpCode(1190911, 983297);

		// Token: 0x040014E1 RID: 5345
		public static readonly OpCode Brfalse_S = new OpCode(51522815, 51314945);

		// Token: 0x040014E2 RID: 5346
		public static readonly OpCode Brtrue_S = new OpCode(51523071, 51314945);

		// Token: 0x040014E3 RID: 5347
		public static readonly OpCode Beq_S = new OpCode(34746111, 51314945);

		// Token: 0x040014E4 RID: 5348
		public static readonly OpCode Bge_S = new OpCode(34746367, 51314945);

		// Token: 0x040014E5 RID: 5349
		public static readonly OpCode Bgt_S = new OpCode(34746623, 51314945);

		// Token: 0x040014E6 RID: 5350
		public static readonly OpCode Ble_S = new OpCode(34746879, 51314945);

		// Token: 0x040014E7 RID: 5351
		public static readonly OpCode Blt_S = new OpCode(34747135, 51314945);

		// Token: 0x040014E8 RID: 5352
		public static readonly OpCode Bne_Un_S = new OpCode(34747391, 51314945);

		// Token: 0x040014E9 RID: 5353
		public static readonly OpCode Bge_Un_S = new OpCode(34747647, 51314945);

		// Token: 0x040014EA RID: 5354
		public static readonly OpCode Bgt_Un_S = new OpCode(34747903, 51314945);

		// Token: 0x040014EB RID: 5355
		public static readonly OpCode Ble_Un_S = new OpCode(34748159, 51314945);

		// Token: 0x040014EC RID: 5356
		public static readonly OpCode Blt_Un_S = new OpCode(34748415, 51314945);

		// Token: 0x040014ED RID: 5357
		public static readonly OpCode Br = new OpCode(1194239, 1281);

		// Token: 0x040014EE RID: 5358
		public static readonly OpCode Brfalse = new OpCode(51526143, 50332929);

		// Token: 0x040014EF RID: 5359
		public static readonly OpCode Brtrue = new OpCode(51526399, 50332929);

		// Token: 0x040014F0 RID: 5360
		public static readonly OpCode Beq = new OpCode(34749439, 50331905);

		// Token: 0x040014F1 RID: 5361
		public static readonly OpCode Bge = new OpCode(34749695, 50331905);

		// Token: 0x040014F2 RID: 5362
		public static readonly OpCode Bgt = new OpCode(34749951, 50331905);

		// Token: 0x040014F3 RID: 5363
		public static readonly OpCode Ble = new OpCode(34750207, 50331905);

		// Token: 0x040014F4 RID: 5364
		public static readonly OpCode Blt = new OpCode(34750463, 50331905);

		// Token: 0x040014F5 RID: 5365
		public static readonly OpCode Bne_Un = new OpCode(34750719, 50331905);

		// Token: 0x040014F6 RID: 5366
		public static readonly OpCode Bge_Un = new OpCode(34750975, 50331905);

		// Token: 0x040014F7 RID: 5367
		public static readonly OpCode Bgt_Un = new OpCode(34751231, 50331905);

		// Token: 0x040014F8 RID: 5368
		public static readonly OpCode Ble_Un = new OpCode(34751487, 50331905);

		// Token: 0x040014F9 RID: 5369
		public static readonly OpCode Blt_Un = new OpCode(34751743, 50331905);

		// Token: 0x040014FA RID: 5370
		public static readonly OpCode Switch = new OpCode(51529215, 51053825);

		// Token: 0x040014FB RID: 5371
		public static readonly OpCode Ldind_I1 = new OpCode(51726079, 84215041);

		// Token: 0x040014FC RID: 5372
		public static readonly OpCode Ldind_U1 = new OpCode(51726335, 84215041);

		// Token: 0x040014FD RID: 5373
		public static readonly OpCode Ldind_I2 = new OpCode(51726591, 84215041);

		// Token: 0x040014FE RID: 5374
		public static readonly OpCode Ldind_U2 = new OpCode(51726847, 84215041);

		// Token: 0x040014FF RID: 5375
		public static readonly OpCode Ldind_I4 = new OpCode(51727103, 84215041);

		// Token: 0x04001500 RID: 5376
		public static readonly OpCode Ldind_U4 = new OpCode(51727359, 84215041);

		// Token: 0x04001501 RID: 5377
		public static readonly OpCode Ldind_I8 = new OpCode(51793151, 84215041);

		// Token: 0x04001502 RID: 5378
		public static readonly OpCode Ldind_I = new OpCode(51727871, 84215041);

		// Token: 0x04001503 RID: 5379
		public static readonly OpCode Ldind_R4 = new OpCode(51859199, 84215041);

		// Token: 0x04001504 RID: 5380
		public static readonly OpCode Ldind_R8 = new OpCode(51924991, 84215041);

		// Token: 0x04001505 RID: 5381
		public static readonly OpCode Ldind_Ref = new OpCode(51990783, 84215041);

		// Token: 0x04001506 RID: 5382
		public static readonly OpCode Stind_Ref = new OpCode(85086719, 84215041);

		// Token: 0x04001507 RID: 5383
		public static readonly OpCode Stind_I1 = new OpCode(85086975, 84215041);

		// Token: 0x04001508 RID: 5384
		public static readonly OpCode Stind_I2 = new OpCode(85087231, 84215041);

		// Token: 0x04001509 RID: 5385
		public static readonly OpCode Stind_I4 = new OpCode(85087487, 84215041);

		// Token: 0x0400150A RID: 5386
		public static readonly OpCode Stind_I8 = new OpCode(101864959, 84215041);

		// Token: 0x0400150B RID: 5387
		public static readonly OpCode Stind_R4 = new OpCode(135419647, 84215041);

		// Token: 0x0400150C RID: 5388
		public static readonly OpCode Stind_R8 = new OpCode(152197119, 84215041);

		// Token: 0x0400150D RID: 5389
		public static readonly OpCode Add = new OpCode(34822399, 84215041);

		// Token: 0x0400150E RID: 5390
		public static readonly OpCode Sub = new OpCode(34822655, 84215041);

		// Token: 0x0400150F RID: 5391
		public static readonly OpCode Mul = new OpCode(34822911, 84215041);

		// Token: 0x04001510 RID: 5392
		public static readonly OpCode Div = new OpCode(34823167, 84215041);

		// Token: 0x04001511 RID: 5393
		public static readonly OpCode Div_Un = new OpCode(34823423, 84215041);

		// Token: 0x04001512 RID: 5394
		public static readonly OpCode Rem = new OpCode(34823679, 84215041);

		// Token: 0x04001513 RID: 5395
		public static readonly OpCode Rem_Un = new OpCode(34823935, 84215041);

		// Token: 0x04001514 RID: 5396
		public static readonly OpCode And = new OpCode(34824191, 84215041);

		// Token: 0x04001515 RID: 5397
		public static readonly OpCode Or = new OpCode(34824447, 84215041);

		// Token: 0x04001516 RID: 5398
		public static readonly OpCode Xor = new OpCode(34824703, 84215041);

		// Token: 0x04001517 RID: 5399
		public static readonly OpCode Shl = new OpCode(34824959, 84215041);

		// Token: 0x04001518 RID: 5400
		public static readonly OpCode Shr = new OpCode(34825215, 84215041);

		// Token: 0x04001519 RID: 5401
		public static readonly OpCode Shr_Un = new OpCode(34825471, 84215041);

		// Token: 0x0400151A RID: 5402
		public static readonly OpCode Neg = new OpCode(18048511, 84215041);

		// Token: 0x0400151B RID: 5403
		public static readonly OpCode Not = new OpCode(18048767, 84215041);

		// Token: 0x0400151C RID: 5404
		public static readonly OpCode Conv_I1 = new OpCode(18180095, 84215041);

		// Token: 0x0400151D RID: 5405
		public static readonly OpCode Conv_I2 = new OpCode(18180351, 84215041);

		// Token: 0x0400151E RID: 5406
		public static readonly OpCode Conv_I4 = new OpCode(18180607, 84215041);

		// Token: 0x0400151F RID: 5407
		public static readonly OpCode Conv_I8 = new OpCode(18246399, 84215041);

		// Token: 0x04001520 RID: 5408
		public static readonly OpCode Conv_R4 = new OpCode(18312191, 84215041);

		// Token: 0x04001521 RID: 5409
		public static readonly OpCode Conv_R8 = new OpCode(18377983, 84215041);

		// Token: 0x04001522 RID: 5410
		public static readonly OpCode Conv_U4 = new OpCode(18181631, 84215041);

		// Token: 0x04001523 RID: 5411
		public static readonly OpCode Conv_U8 = new OpCode(18247423, 84215041);

		// Token: 0x04001524 RID: 5412
		public static readonly OpCode Callvirt = new OpCode(438005759, 33817345);

		// Token: 0x04001525 RID: 5413
		public static readonly OpCode Cpobj = new OpCode(85094655, 84738817);

		// Token: 0x04001526 RID: 5414
		public static readonly OpCode Ldobj = new OpCode(51606015, 84738817);

		// Token: 0x04001527 RID: 5415
		public static readonly OpCode Ldstr = new OpCode(1667839, 84542209);

		// Token: 0x04001528 RID: 5416
		public static readonly OpCode Newobj = new OpCode(437875711, 33817345);

		// Token: 0x04001529 RID: 5417
		[ComVisible(true)]
		public static readonly OpCode Castclass = new OpCode(169440511, 84738817);

		// Token: 0x0400152A RID: 5418
		public static readonly OpCode Isinst = new OpCode(169178623, 84738817);

		// Token: 0x0400152B RID: 5419
		public static readonly OpCode Conv_R_Un = new OpCode(18380543, 84215041);

		// Token: 0x0400152C RID: 5420
		public static readonly OpCode Unbox = new OpCode(169179647, 84739329);

		// Token: 0x0400152D RID: 5421
		public static readonly OpCode Throw = new OpCode(168983295, 134546177);

		// Token: 0x0400152E RID: 5422
		public static readonly OpCode Ldfld = new OpCode(169049087, 83952385);

		// Token: 0x0400152F RID: 5423
		public static readonly OpCode Ldflda = new OpCode(169180415, 83952385);

		// Token: 0x04001530 RID: 5424
		public static readonly OpCode Stfld = new OpCode(185761279, 83952385);

		// Token: 0x04001531 RID: 5425
		public static readonly OpCode Ldsfld = new OpCode(1277695, 83952385);

		// Token: 0x04001532 RID: 5426
		public static readonly OpCode Ldsflda = new OpCode(1409023, 83952385);

		// Token: 0x04001533 RID: 5427
		public static readonly OpCode Stsfld = new OpCode(17989887, 83952385);

		// Token: 0x04001534 RID: 5428
		public static readonly OpCode Stobj = new OpCode(68321791, 84739329);

		// Token: 0x04001535 RID: 5429
		public static readonly OpCode Conv_Ovf_I1_Un = new OpCode(18187007, 84215041);

		// Token: 0x04001536 RID: 5430
		public static readonly OpCode Conv_Ovf_I2_Un = new OpCode(18187263, 84215041);

		// Token: 0x04001537 RID: 5431
		public static readonly OpCode Conv_Ovf_I4_Un = new OpCode(18187519, 84215041);

		// Token: 0x04001538 RID: 5432
		public static readonly OpCode Conv_Ovf_I8_Un = new OpCode(18253311, 84215041);

		// Token: 0x04001539 RID: 5433
		public static readonly OpCode Conv_Ovf_U1_Un = new OpCode(18188031, 84215041);

		// Token: 0x0400153A RID: 5434
		public static readonly OpCode Conv_Ovf_U2_Un = new OpCode(18188287, 84215041);

		// Token: 0x0400153B RID: 5435
		public static readonly OpCode Conv_Ovf_U4_Un = new OpCode(18188543, 84215041);

		// Token: 0x0400153C RID: 5436
		public static readonly OpCode Conv_Ovf_U8_Un = new OpCode(18254335, 84215041);

		// Token: 0x0400153D RID: 5437
		public static readonly OpCode Conv_Ovf_I_Un = new OpCode(18189055, 84215041);

		// Token: 0x0400153E RID: 5438
		public static readonly OpCode Conv_Ovf_U_Un = new OpCode(18189311, 84215041);

		// Token: 0x0400153F RID: 5439
		public static readonly OpCode Box = new OpCode(18451711, 84739329);

		// Token: 0x04001540 RID: 5440
		public static readonly OpCode Newarr = new OpCode(52006399, 84738817);

		// Token: 0x04001541 RID: 5441
		public static readonly OpCode Ldlen = new OpCode(169185023, 84214529);

		// Token: 0x04001542 RID: 5442
		public static readonly OpCode Ldelema = new OpCode(202739711, 84738817);

		// Token: 0x04001543 RID: 5443
		public static readonly OpCode Ldelem_I1 = new OpCode(202739967, 84214529);

		// Token: 0x04001544 RID: 5444
		public static readonly OpCode Ldelem_U1 = new OpCode(202740223, 84214529);

		// Token: 0x04001545 RID: 5445
		public static readonly OpCode Ldelem_I2 = new OpCode(202740479, 84214529);

		// Token: 0x04001546 RID: 5446
		public static readonly OpCode Ldelem_U2 = new OpCode(202740735, 84214529);

		// Token: 0x04001547 RID: 5447
		public static readonly OpCode Ldelem_I4 = new OpCode(202740991, 84214529);

		// Token: 0x04001548 RID: 5448
		public static readonly OpCode Ldelem_U4 = new OpCode(202741247, 84214529);

		// Token: 0x04001549 RID: 5449
		public static readonly OpCode Ldelem_I8 = new OpCode(202807039, 84214529);

		// Token: 0x0400154A RID: 5450
		public static readonly OpCode Ldelem_I = new OpCode(202741759, 84214529);

		// Token: 0x0400154B RID: 5451
		public static readonly OpCode Ldelem_R4 = new OpCode(202873087, 84214529);

		// Token: 0x0400154C RID: 5452
		public static readonly OpCode Ldelem_R8 = new OpCode(202938879, 84214529);

		// Token: 0x0400154D RID: 5453
		public static readonly OpCode Ldelem_Ref = new OpCode(203004671, 84214529);

		// Token: 0x0400154E RID: 5454
		public static readonly OpCode Stelem_I = new OpCode(219323391, 84214529);

		// Token: 0x0400154F RID: 5455
		public static readonly OpCode Stelem_I1 = new OpCode(219323647, 84214529);

		// Token: 0x04001550 RID: 5456
		public static readonly OpCode Stelem_I2 = new OpCode(219323903, 84214529);

		// Token: 0x04001551 RID: 5457
		public static readonly OpCode Stelem_I4 = new OpCode(219324159, 84214529);

		// Token: 0x04001552 RID: 5458
		public static readonly OpCode Stelem_I8 = new OpCode(236101631, 84214529);

		// Token: 0x04001553 RID: 5459
		public static readonly OpCode Stelem_R4 = new OpCode(252879103, 84214529);

		// Token: 0x04001554 RID: 5460
		public static readonly OpCode Stelem_R8 = new OpCode(269656575, 84214529);

		// Token: 0x04001555 RID: 5461
		public static readonly OpCode Stelem_Ref = new OpCode(286434047, 84214529);

		// Token: 0x04001556 RID: 5462
		public static readonly OpCode Ldelem = new OpCode(202613759, 84738817);

		// Token: 0x04001557 RID: 5463
		public static readonly OpCode Stelem = new OpCode(470983935, 84738817);

		// Token: 0x04001558 RID: 5464
		public static readonly OpCode Unbox_Any = new OpCode(169059839, 84738817);

		// Token: 0x04001559 RID: 5465
		public static readonly OpCode Conv_Ovf_I1 = new OpCode(18199551, 84215041);

		// Token: 0x0400155A RID: 5466
		public static readonly OpCode Conv_Ovf_U1 = new OpCode(18199807, 84215041);

		// Token: 0x0400155B RID: 5467
		public static readonly OpCode Conv_Ovf_I2 = new OpCode(18200063, 84215041);

		// Token: 0x0400155C RID: 5468
		public static readonly OpCode Conv_Ovf_U2 = new OpCode(18200319, 84215041);

		// Token: 0x0400155D RID: 5469
		public static readonly OpCode Conv_Ovf_I4 = new OpCode(18200575, 84215041);

		// Token: 0x0400155E RID: 5470
		public static readonly OpCode Conv_Ovf_U4 = new OpCode(18200831, 84215041);

		// Token: 0x0400155F RID: 5471
		public static readonly OpCode Conv_Ovf_I8 = new OpCode(18266623, 84215041);

		// Token: 0x04001560 RID: 5472
		public static readonly OpCode Conv_Ovf_U8 = new OpCode(18266879, 84215041);

		// Token: 0x04001561 RID: 5473
		public static readonly OpCode Refanyval = new OpCode(18203391, 84739329);

		// Token: 0x04001562 RID: 5474
		public static readonly OpCode Ckfinite = new OpCode(18400255, 84215041);

		// Token: 0x04001563 RID: 5475
		public static readonly OpCode Mkrefany = new OpCode(51627775, 84739329);

		// Token: 0x04001564 RID: 5476
		public static readonly OpCode Ldtoken = new OpCode(1429759, 84673793);

		// Token: 0x04001565 RID: 5477
		public static readonly OpCode Conv_U2 = new OpCode(18207231, 84215041);

		// Token: 0x04001566 RID: 5478
		public static readonly OpCode Conv_U1 = new OpCode(18207487, 84215041);

		// Token: 0x04001567 RID: 5479
		public static readonly OpCode Conv_I = new OpCode(18207743, 84215041);

		// Token: 0x04001568 RID: 5480
		public static readonly OpCode Conv_Ovf_I = new OpCode(18207999, 84215041);

		// Token: 0x04001569 RID: 5481
		public static readonly OpCode Conv_Ovf_U = new OpCode(18208255, 84215041);

		// Token: 0x0400156A RID: 5482
		public static readonly OpCode Add_Ovf = new OpCode(34854655, 84215041);

		// Token: 0x0400156B RID: 5483
		public static readonly OpCode Add_Ovf_Un = new OpCode(34854911, 84215041);

		// Token: 0x0400156C RID: 5484
		public static readonly OpCode Mul_Ovf = new OpCode(34855167, 84215041);

		// Token: 0x0400156D RID: 5485
		public static readonly OpCode Mul_Ovf_Un = new OpCode(34855423, 84215041);

		// Token: 0x0400156E RID: 5486
		public static readonly OpCode Sub_Ovf = new OpCode(34855679, 84215041);

		// Token: 0x0400156F RID: 5487
		public static readonly OpCode Sub_Ovf_Un = new OpCode(34855935, 84215041);

		// Token: 0x04001570 RID: 5488
		public static readonly OpCode Endfinally = new OpCode(1236223, 117769473);

		// Token: 0x04001571 RID: 5489
		public static readonly OpCode Leave = new OpCode(1236479, 1281);

		// Token: 0x04001572 RID: 5490
		public static readonly OpCode Leave_S = new OpCode(1236735, 984321);

		// Token: 0x04001573 RID: 5491
		public static readonly OpCode Stind_I = new OpCode(85123071, 84215041);

		// Token: 0x04001574 RID: 5492
		public static readonly OpCode Conv_U = new OpCode(18211071, 84215041);

		// Token: 0x04001575 RID: 5493
		public static readonly OpCode Prefix7 = new OpCode(1243391, 67437057);

		// Token: 0x04001576 RID: 5494
		public static readonly OpCode Prefix6 = new OpCode(1243647, 67437057);

		// Token: 0x04001577 RID: 5495
		public static readonly OpCode Prefix5 = new OpCode(1243903, 67437057);

		// Token: 0x04001578 RID: 5496
		public static readonly OpCode Prefix4 = new OpCode(1244159, 67437057);

		// Token: 0x04001579 RID: 5497
		public static readonly OpCode Prefix3 = new OpCode(1244415, 67437057);

		// Token: 0x0400157A RID: 5498
		public static readonly OpCode Prefix2 = new OpCode(1244671, 67437057);

		// Token: 0x0400157B RID: 5499
		public static readonly OpCode Prefix1 = new OpCode(1244927, 67437057);

		// Token: 0x0400157C RID: 5500
		public static readonly OpCode Prefixref = new OpCode(1245183, 67437057);

		// Token: 0x0400157D RID: 5501
		public static readonly OpCode Arglist = new OpCode(1376510, 84215042);

		// Token: 0x0400157E RID: 5502
		public static readonly OpCode Ceq = new OpCode(34931198, 84215042);

		// Token: 0x0400157F RID: 5503
		public static readonly OpCode Cgt = new OpCode(34931454, 84215042);

		// Token: 0x04001580 RID: 5504
		public static readonly OpCode Cgt_Un = new OpCode(34931710, 84215042);

		// Token: 0x04001581 RID: 5505
		public static readonly OpCode Clt = new OpCode(34931966, 84215042);

		// Token: 0x04001582 RID: 5506
		public static readonly OpCode Clt_Un = new OpCode(34932222, 84215042);

		// Token: 0x04001583 RID: 5507
		public static readonly OpCode Ldftn = new OpCode(1378046, 84149506);

		// Token: 0x04001584 RID: 5508
		public static readonly OpCode Ldvirtftn = new OpCode(169150462, 84149506);

		// Token: 0x04001585 RID: 5509
		public static readonly OpCode Ldarg = new OpCode(1247742, 84804866);

		// Token: 0x04001586 RID: 5510
		public static readonly OpCode Ldarga = new OpCode(1379070, 84804866);

		// Token: 0x04001587 RID: 5511
		public static readonly OpCode Starg = new OpCode(17959934, 84804866);

		// Token: 0x04001588 RID: 5512
		public static readonly OpCode Ldloc = new OpCode(1248510, 84804866);

		// Token: 0x04001589 RID: 5513
		public static readonly OpCode Ldloca = new OpCode(1379838, 84804866);

		// Token: 0x0400158A RID: 5514
		public static readonly OpCode Stloc = new OpCode(17960702, 84804866);

		// Token: 0x0400158B RID: 5515
		public static readonly OpCode Localloc = new OpCode(51711998, 84215042);

		// Token: 0x0400158C RID: 5516
		public static readonly OpCode Endfilter = new OpCode(51515902, 117769474);

		// Token: 0x0400158D RID: 5517
		public static readonly OpCode Unaligned = new OpCode(1184510, 68158466);

		// Token: 0x0400158E RID: 5518
		public static readonly OpCode Volatile = new OpCode(1184766, 67437570);

		// Token: 0x0400158F RID: 5519
		public static readonly OpCode Tailcall = new OpCode(1185022, 67437570);

		// Token: 0x04001590 RID: 5520
		public static readonly OpCode Initobj = new OpCode(51516926, 84738818);

		// Token: 0x04001591 RID: 5521
		public static readonly OpCode Constrained = new OpCode(1185534, 67961858);

		// Token: 0x04001592 RID: 5522
		public static readonly OpCode Cpblk = new OpCode(118626302, 84215042);

		// Token: 0x04001593 RID: 5523
		public static readonly OpCode Initblk = new OpCode(118626558, 84215042);

		// Token: 0x04001594 RID: 5524
		public static readonly OpCode Rethrow = new OpCode(1186558, 134546178);

		// Token: 0x04001595 RID: 5525
		public static readonly OpCode Sizeof = new OpCode(1383678, 84739330);

		// Token: 0x04001596 RID: 5526
		public static readonly OpCode Refanytype = new OpCode(18161150, 84215042);

		// Token: 0x04001597 RID: 5527
		public static readonly OpCode Readonly = new OpCode(1187582, 67437570);
	}
}
