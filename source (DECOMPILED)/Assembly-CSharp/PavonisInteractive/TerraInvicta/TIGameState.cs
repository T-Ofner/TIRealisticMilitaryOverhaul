using System;
using System.Collections.Generic;
using System.Reflection;
using FullSerializer;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007CD RID: 1997
	[fsObject(Converter = typeof(TIGameStateConverter))]
	public abstract class TIGameState : TIDataClass, IEquatable<TIGameState>, IComparable<TIGameState>
	{
		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x060047AA RID: 18346 RVA: 0x001D932B File Offset: 0x001D752B
		// (set) Token: 0x060047AB RID: 18347 RVA: 0x001D9333 File Offset: 0x001D7533
		public bool archived { get; private set; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x060047AC RID: 18348 RVA: 0x001D933C File Offset: 0x001D753C
		// (set) Token: 0x060047AD RID: 18349 RVA: 0x001D9344 File Offset: 0x001D7544
		public GameStateID ID { get; set; }

		// Token: 0x060047AE RID: 18350 RVA: 0x001D934D File Offset: 0x001D754D
		public TIGameState()
		{
		}

		// Token: 0x060047AF RID: 18351 RVA: 0x001D935C File Offset: 0x001D755C
		public TIGameState(GameStateID ID)
		{
			this.ID = ID;
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x001D9372 File Offset: 0x001D7572
		public virtual bool Initialize()
		{
			return true;
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x001D9375 File Offset: 0x001D7575
		public void SetTemplate<T>(TIDataTemplate template) where T : TIDataTemplate
		{
			this.template = template;
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x001D937E File Offset: 0x001D757E
		public virtual T GetMyTemplate<T>() where T : TIDataTemplate
		{
			if (this.template == null && this.templateName != null)
			{
				this.template = TemplateManager.Find<T>(this.templateName, true);
			}
			return this.template as T;
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x001D93B8 File Offset: 0x001D75B8
		public TIDataTemplate GetMyTemplate()
		{
			PropertyInfo property = base.GetType().GetProperty("template", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			if (property == null)
			{
				string text = "Attempted to get template without a type, define a template property in ";
				Type type = base.GetType();
				Debug.LogError(text + ((type != null) ? type.ToString() : null));
				return null;
			}
			return property.GetGetMethod().Invoke(this, null) as TIDataTemplate;
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x001D9416 File Offset: 0x001D7616
		public virtual void InitWithTemplate(TIDataTemplate template)
		{
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x001D9418 File Offset: 0x001D7618
		public virtual string GetDisplayName(TIFactionState faction)
		{
			return this.displayName;
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x001D9420 File Offset: 0x001D7620
		public virtual void PostGameStateCreateInit_OnCreationOnly_1()
		{
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x001D9422 File Offset: 0x001D7622
		public virtual void PostGlobalGameStateCreateInit_2()
		{
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x001D9424 File Offset: 0x001D7624
		public virtual void PostCanvasManagerCreateInit_3()
		{
		}

		// Token: 0x060047B9 RID: 18361 RVA: 0x001D9426 File Offset: 0x001D7626
		public virtual void PostInitializationInit_4()
		{
		}

		// Token: 0x060047BA RID: 18362 RVA: 0x001D9428 File Offset: 0x001D7628
		public virtual void PostAllStartUpInit_5()
		{
		}

		// Token: 0x060047BB RID: 18363 RVA: 0x001D942A File Offset: 0x001D762A
		public virtual void PostVisualizerCreationInit_6()
		{
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x001D942C File Offset: 0x001D762C
		public virtual void PostVisualizerCreationInit_7()
		{
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x001D942E File Offset: 0x001D762E
		public virtual void PostEverythingSaveRepair_8()
		{
		}

		// Token: 0x060047BE RID: 18366 RVA: 0x001D9430 File Offset: 0x001D7630
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}", base.GetType().Name, this.ID, this.displayName + " (" + this.GetDisplayName(GameControl.control.activePlayer)) + " )";
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x001D9487 File Offset: 0x001D7687
		public void DeArchiveState()
		{
			this.archived = false;
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x001D9490 File Offset: 0x001D7690
		public void ArchiveState(bool trigger = true)
		{
			this.archived = true;
			if (trigger)
			{
				GameControl.eventManager.TriggerEvent(new GameStateArchived(this), null, new object[] { this });
			}
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x001D94B7 File Offset: 0x001D76B7
		public virtual void SetDisplayName(string name)
		{
			this.displayName = name;
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x001D94C0 File Offset: 0x001D76C0
		public bool Equals(TIGameState other)
		{
			return other != null && (this == other || this.ID.Equals(other.ID));
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x001D94EC File Offset: 0x001D76EC
		public int CompareTo(TIGameState other)
		{
			return this.ID.CompareTo(other.ID);
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x001D950D File Offset: 0x001D770D
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((TIGameState)obj)));
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x001D953C File Offset: 0x001D773C
		public override int GetHashCode()
		{
			return this.ID.GetHashCode();
		}

		// Token: 0x060047C6 RID: 18374 RVA: 0x001D955D File Offset: 0x001D775D
		public static bool operator ==(TIGameState left, TIGameState right)
		{
			return object.Equals(left, right);
		}

		// Token: 0x060047C7 RID: 18375 RVA: 0x001D9566 File Offset: 0x001D7766
		public static bool operator !=(TIGameState left, TIGameState right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x060047C8 RID: 18376 RVA: 0x001D9572 File Offset: 0x001D7772
		public bool deleted
		{
			get
			{
				return !this.exists;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x060047C9 RID: 18377 RVA: 0x001D957D File Offset: 0x001D777D
		// (set) Token: 0x060047CA RID: 18378 RVA: 0x001D9585 File Offset: 0x001D7785
		public bool exists { get; set; }

		// Token: 0x060047CB RID: 18379 RVA: 0x001D958E File Offset: 0x001D778E
		public static bool Valid(TIGameState gameState)
		{
			return gameState != null && gameState.exists;
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x060047CC RID: 18380 RVA: 0x001D95A1 File Offset: 0x001D77A1
		public virtual bool isRegionState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x060047CD RID: 18381 RVA: 0x001D95A4 File Offset: 0x001D77A4
		public virtual bool isNationState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060047CE RID: 18382 RVA: 0x001D95A7 File Offset: 0x001D77A7
		public virtual bool isFactionState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060047CF RID: 18383 RVA: 0x001D95AA File Offset: 0x001D77AA
		public virtual bool isHabState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060047D0 RID: 18384 RVA: 0x001D95AD File Offset: 0x001D77AD
		public virtual bool isHabSiteState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060047D1 RID: 18385 RVA: 0x001D95B0 File Offset: 0x001D77B0
		public virtual bool isOrbitState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060047D2 RID: 18386 RVA: 0x001D95B3 File Offset: 0x001D77B3
		public virtual bool isSpaceFleetState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060047D3 RID: 18387 RVA: 0x001D95B6 File Offset: 0x001D77B6
		public virtual bool isCouncilorState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060047D4 RID: 18388 RVA: 0x001D95B9 File Offset: 0x001D77B9
		public virtual bool isArmyState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060047D5 RID: 18389 RVA: 0x001D95BC File Offset: 0x001D77BC
		public virtual bool isSpaceObjectState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060047D6 RID: 18390 RVA: 0x001D95BF File Offset: 0x001D77BF
		public virtual bool isSpaceGameState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060047D7 RID: 18391 RVA: 0x001D95C2 File Offset: 0x001D77C2
		public virtual bool isNaturalSpaceObjectState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060047D8 RID: 18392 RVA: 0x001D95C5 File Offset: 0x001D77C5
		public virtual bool isSpaceBodyState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060047D9 RID: 18393 RVA: 0x001D95C8 File Offset: 0x001D77C8
		public virtual bool isLagrangePointState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060047DA RID: 18394 RVA: 0x001D95CB File Offset: 0x001D77CB
		public virtual bool isSpaceAssetState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060047DB RID: 18395 RVA: 0x001D95CE File Offset: 0x001D77CE
		public virtual bool isSpaceShipState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060047DC RID: 18396 RVA: 0x001D95D1 File Offset: 0x001D77D1
		public virtual bool isHabModuleState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060047DD RID: 18397 RVA: 0x001D95D4 File Offset: 0x001D77D4
		public virtual bool isControlPointState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060047DE RID: 18398 RVA: 0x001D95D7 File Offset: 0x001D77D7
		public virtual bool isRegionAlienEntity
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060047DF RID: 18399 RVA: 0x001D95DA File Offset: 0x001D77DA
		public virtual bool isRegionSpaceFacility
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060047E0 RID: 18400 RVA: 0x001D95DD File Offset: 0x001D77DD
		public virtual bool isRegionAlienAsset
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060047E1 RID: 18401 RVA: 0x001D95E0 File Offset: 0x001D77E0
		public virtual bool isRegionUFOCrashdown
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060047E2 RID: 18402 RVA: 0x001D95E3 File Offset: 0x001D77E3
		public virtual bool isRegionXenoformingState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060047E3 RID: 18403 RVA: 0x001D95E6 File Offset: 0x001D77E6
		public virtual bool isRegionLandedUFO
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060047E4 RID: 18404 RVA: 0x001D95E9 File Offset: 0x001D77E9
		public virtual bool isRegionAlienFacility
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060047E5 RID: 18405 RVA: 0x001D95EC File Offset: 0x001D77EC
		public virtual bool isRegionAlienActivity
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060047E6 RID: 18406 RVA: 0x001D95EF File Offset: 0x001D77EF
		public virtual bool isWarState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060047E7 RID: 18407 RVA: 0x001D95F2 File Offset: 0x001D77F2
		public virtual bool isOrgState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060047E8 RID: 18408 RVA: 0x001D95F5 File Offset: 0x001D77F5
		public virtual bool isOfficerState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060047E9 RID: 18409 RVA: 0x001D95F8 File Offset: 0x001D77F8
		public virtual Searchable searchable
		{
			get
			{
				return Searchable.never;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060047EA RID: 18410 RVA: 0x001D95FB File Offset: 0x001D77FB
		public TIGameState ref_gameState
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060047EB RID: 18411 RVA: 0x001D95FE File Offset: 0x001D77FE
		public virtual TIRegionState ref_region
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060047EC RID: 18412 RVA: 0x001D9601 File Offset: 0x001D7801
		public virtual TINationState ref_nation
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x060047ED RID: 18413 RVA: 0x001D9604 File Offset: 0x001D7804
		public virtual TIFactionState ref_faction
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x060047EE RID: 18414 RVA: 0x001D9607 File Offset: 0x001D7807
		public virtual List<TIFactionState> ref_factions
		{
			get
			{
				if (!(this.ref_faction != null))
				{
					return new List<TIFactionState>();
				}
				return new List<TIFactionState>(1) { this.ref_faction };
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x060047EF RID: 18415 RVA: 0x001D962F File Offset: 0x001D782F
		public virtual TIHabState ref_hab
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x060047F0 RID: 18416 RVA: 0x001D9632 File Offset: 0x001D7832
		public virtual TIHabSiteState ref_habSite
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x060047F1 RID: 18417 RVA: 0x001D9635 File Offset: 0x001D7835
		public virtual TIOrbitState ref_orbit
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x060047F2 RID: 18418 RVA: 0x001D9638 File Offset: 0x001D7838
		public virtual TISpaceFleetState ref_fleet
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x060047F3 RID: 18419 RVA: 0x001D963B File Offset: 0x001D783B
		public virtual TICouncilorState ref_councilor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x060047F4 RID: 18420 RVA: 0x001D963E File Offset: 0x001D783E
		public virtual TIArmyState ref_army
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060047F5 RID: 18421 RVA: 0x001D9641 File Offset: 0x001D7841
		public virtual TISpaceObjectState ref_spaceObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x060047F6 RID: 18422 RVA: 0x001D9644 File Offset: 0x001D7844
		public virtual TINaturalSpaceObjectState ref_naturalSpaceObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x060047F7 RID: 18423 RVA: 0x001D9647 File Offset: 0x001D7847
		public virtual TILagrangePointState ref_lagrangePoint
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060047F8 RID: 18424 RVA: 0x001D964A File Offset: 0x001D784A
		public virtual TISpaceBodyState ref_spaceBody
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x060047F9 RID: 18425 RVA: 0x001D964D File Offset: 0x001D784D
		public virtual TISpaceAssetState ref_spaceAsset
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x060047FA RID: 18426 RVA: 0x001D9650 File Offset: 0x001D7850
		public virtual TISpaceShipState ref_ship
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x060047FB RID: 18427 RVA: 0x001D9653 File Offset: 0x001D7853
		public virtual TIHabModuleState ref_habModule
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060047FC RID: 18428 RVA: 0x001D9656 File Offset: 0x001D7856
		public virtual TIControlPoint ref_controlPoint
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x060047FD RID: 18429 RVA: 0x001D9659 File Offset: 0x001D7859
		public virtual TIRegionAlienEntityState ref_regionAlienEntity
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x060047FE RID: 18430 RVA: 0x001D965C File Offset: 0x001D785C
		public virtual TIRegionSpaceFacilityState ref_regionSpaceFacility
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x060047FF RID: 18431 RVA: 0x001D965F File Offset: 0x001D785F
		public virtual TIRegionAlienAssetState ref_regionAlienAsset
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06004800 RID: 18432 RVA: 0x001D9662 File Offset: 0x001D7862
		public virtual TIRegionXenoformingState ref_xenoforming
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06004801 RID: 18433 RVA: 0x001D9665 File Offset: 0x001D7865
		public virtual TIRegionUFOLandingState ref_UFOLanding
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06004802 RID: 18434 RVA: 0x001D9668 File Offset: 0x001D7868
		public virtual TIRegionUFOCrashdownState ref_UFOCrashdown
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06004803 RID: 18435 RVA: 0x001D966B File Offset: 0x001D786B
		public virtual TIRegionAlienFacilityState ref_alienFacility
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06004804 RID: 18436 RVA: 0x001D966E File Offset: 0x001D786E
		public virtual TIRegionAlienActivityState ref_regionAlienActivity
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06004805 RID: 18437 RVA: 0x001D9671 File Offset: 0x001D7871
		public virtual TIOrgState ref_org
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06004806 RID: 18438 RVA: 0x001D9674 File Offset: 0x001D7874
		public virtual TIOfficerState ref_officer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06004807 RID: 18439 RVA: 0x001D9677 File Offset: 0x001D7877
		public TISpaceBodyState ref_system
		{
			get
			{
				TINaturalSpaceObjectState ref_naturalSpaceObject = this.ref_naturalSpaceObject;
				if (ref_naturalSpaceObject == null)
				{
					return null;
				}
				TISpaceObjectState getSunOrbitingRelatedObject = ref_naturalSpaceObject.GetSunOrbitingRelatedObject;
				if (getSunOrbitingRelatedObject == null)
				{
					return null;
				}
				return getSunOrbitingRelatedObject.ref_spaceBody;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06004808 RID: 18440 RVA: 0x001D9695 File Offset: 0x001D7895
		public virtual TIWarState ref_war
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06004809 RID: 18441 RVA: 0x001D9698 File Offset: 0x001D7898
		public virtual bool hasMapObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x0600480A RID: 18442 RVA: 0x001D969B File Offset: 0x001D789B
		public virtual bool hasEarthMapObject
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x0600480B RID: 18443 RVA: 0x001D969E File Offset: 0x001D789E
		public virtual bool inSpace
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x0600480C RID: 18444 RVA: 0x001D96A1 File Offset: 0x001D78A1
		// (set) Token: 0x0600480D RID: 18445 RVA: 0x001D96A9 File Offset: 0x001D78A9
		public virtual int finderSortOverride { get; set; } = -1;

		// Token: 0x04002926 RID: 10534
		public string templateName;

		// Token: 0x04002927 RID: 10535
		public string displayName;

		// Token: 0x04002928 RID: 10536
		private TIDataTemplate template;
	}
}
