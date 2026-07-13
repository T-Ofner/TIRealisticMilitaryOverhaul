using System;
using UnityEngine;

namespace Pixelplacement
{
	// Token: 0x02000513 RID: 1299
	[ExecuteInEditMode]
	public class SplineAnchor : MonoBehaviour
	{
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x000A6A18 File Offset: 0x000A4C18
		// (set) Token: 0x06002004 RID: 8196 RVA: 0x000A6A20 File Offset: 0x000A4C20
		public bool RenderingChange { get; set; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x000A6A29 File Offset: 0x000A4C29
		// (set) Token: 0x06002006 RID: 8198 RVA: 0x000A6A31 File Offset: 0x000A4C31
		public bool Changed { get; set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06002007 RID: 8199 RVA: 0x000A6A3A File Offset: 0x000A4C3A
		// (set) Token: 0x06002008 RID: 8200 RVA: 0x000A6A50 File Offset: 0x000A4C50
		public Transform Anchor
		{
			get
			{
				if (!this._initialized)
				{
					this.Initialize();
				}
				return this._anchor;
			}
			private set
			{
				this._anchor = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000A6A59 File Offset: 0x000A4C59
		// (set) Token: 0x0600200A RID: 8202 RVA: 0x000A6A6F File Offset: 0x000A4C6F
		public Transform InTangent
		{
			get
			{
				if (!this._initialized)
				{
					this.Initialize();
				}
				return this._inTangent;
			}
			private set
			{
				this._inTangent = value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x000A6A78 File Offset: 0x000A4C78
		// (set) Token: 0x0600200C RID: 8204 RVA: 0x000A6A8E File Offset: 0x000A4C8E
		public Transform OutTangent
		{
			get
			{
				if (!this._initialized)
				{
					this.Initialize();
				}
				return this._outTangent;
			}
			private set
			{
				this._outTangent = value;
			}
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000A6A97 File Offset: 0x000A4C97
		private void Awake()
		{
			this.Initialize();
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000A6AA0 File Offset: 0x000A4CA0
		private void Update()
		{
			base.transform.localScale = Vector3.one;
			if (!this._initialized)
			{
				this.Initialize();
			}
			this.Anchor.localPosition = Vector3.zero;
			if (this._previousAnchorPosition != base.transform.position)
			{
				this.Changed = true;
				this.RenderingChange = true;
				this._previousAnchorPosition = base.transform.position;
			}
			if (this._previousTangentMode != this.tangentMode)
			{
				this.Changed = true;
				this.RenderingChange = true;
				this.TangentChanged();
				this._previousTangentMode = this.tangentMode;
			}
			if (this.InTangent.localPosition != this._previousInPosition)
			{
				this.Changed = true;
				this.RenderingChange = true;
				this._previousInPosition = this.InTangent.localPosition;
				this._masterTangent = this.InTangent;
				this._slaveTangent = this.OutTangent;
				this.TangentChanged();
				return;
			}
			if (this.OutTangent.localPosition != this._previousOutPosition)
			{
				this.Changed = true;
				this.RenderingChange = true;
				this._previousOutPosition = this.OutTangent.localPosition;
				this._masterTangent = this.OutTangent;
				this._slaveTangent = this.InTangent;
				this.TangentChanged();
				return;
			}
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000A6BEC File Offset: 0x000A4DEC
		private void TangentChanged()
		{
			switch (this.tangentMode)
			{
			case TangentMode.Mirrored:
			{
				Vector3 vector = this._masterTangent.position - base.transform.position;
				this._slaveTangent.position = base.transform.position - vector;
				break;
			}
			case TangentMode.Aligned:
			{
				float num = Vector3.Distance(this._slaveTangent.position, base.transform.position);
				Vector3 normalized = (this._masterTangent.position - base.transform.position).normalized;
				this._slaveTangent.position = base.transform.position - normalized * num;
				break;
			}
			}
			this._previousInPosition = this.InTangent.localPosition;
			this._previousOutPosition = this.OutTangent.localPosition;
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000A6CD8 File Offset: 0x000A4ED8
		private void Initialize()
		{
			this._initialized = true;
			this.InTangent = base.transform.GetChild(0);
			this.OutTangent = base.transform.GetChild(1);
			this.Anchor = base.transform.GetChild(2);
			this._masterTangent = this.InTangent;
			this._slaveTangent = this.OutTangent;
			this.Anchor.hideFlags = HideFlags.HideInHierarchy;
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				if (Application.isEditor)
				{
					renderer.sharedMaterial.hideFlags = HideFlags.HideInInspector;
				}
				else
				{
					global::UnityEngine.Object.Destroy(renderer);
				}
			}
			foreach (MeshFilter meshFilter in base.GetComponentsInChildren<MeshFilter>())
			{
				if (Application.isEditor)
				{
					meshFilter.hideFlags = HideFlags.HideInInspector;
				}
				else
				{
					global::UnityEngine.Object.Destroy(meshFilter);
				}
			}
			foreach (MeshRenderer meshRenderer in base.GetComponentsInChildren<MeshRenderer>())
			{
				if (Application.isEditor)
				{
					meshRenderer.hideFlags = HideFlags.HideInInspector;
				}
				else
				{
					global::UnityEngine.Object.Destroy(meshRenderer);
				}
			}
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in base.GetComponentsInChildren<SkinnedMeshRenderer>())
			{
				if (Application.isEditor)
				{
					skinnedMeshRenderer.hideFlags = HideFlags.HideInInspector;
				}
			}
			this._previousTangentMode = this.tangentMode;
			this._previousInPosition = this.InTangent.localPosition;
			this._previousOutPosition = this.OutTangent.localPosition;
			this._previousAnchorPosition = base.transform.position;
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000A6E4C File Offset: 0x000A504C
		public void SetTangentStatus(bool inStatus, bool outStatus)
		{
			this.InTangent.gameObject.SetActive(inStatus);
			this.OutTangent.gameObject.SetActive(outStatus);
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000A6E70 File Offset: 0x000A5070
		public void Tilt(Vector3 angles)
		{
			Quaternion localRotation = base.transform.localRotation;
			base.transform.Rotate(angles);
			Vector3 position = this.InTangent.position;
			Vector3 position2 = this.OutTangent.position;
			this.InTangent.position = position;
			this.OutTangent.position = position2;
		}

		// Token: 0x0400187D RID: 6269
		public TangentMode tangentMode;

		// Token: 0x04001880 RID: 6272
		private bool _initialized;

		// Token: 0x04001881 RID: 6273
		[SerializeField]
		[HideInInspector]
		private Transform _masterTangent;

		// Token: 0x04001882 RID: 6274
		[SerializeField]
		[HideInInspector]
		private Transform _slaveTangent;

		// Token: 0x04001883 RID: 6275
		private TangentMode _previousTangentMode;

		// Token: 0x04001884 RID: 6276
		private Vector3 _previousInPosition;

		// Token: 0x04001885 RID: 6277
		private Vector3 _previousOutPosition;

		// Token: 0x04001886 RID: 6278
		private Vector3 _previousAnchorPosition;

		// Token: 0x04001887 RID: 6279
		private Bounds _skinnedBounds;

		// Token: 0x04001888 RID: 6280
		private Transform _anchor;

		// Token: 0x04001889 RID: 6281
		private Transform _inTangent;

		// Token: 0x0400188A RID: 6282
		private Transform _outTangent;
	}
}
