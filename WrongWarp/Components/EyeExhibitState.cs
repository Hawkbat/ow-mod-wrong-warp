using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WrongWarp.Components
{
    public class EyeExhibitState : VisibilityObject
    {
        public QuantumExhibit QuantumExhibit;

        [SerializeField] GatedSector gatedSector;
        [SerializeField] bool controlsReferenceFrame;

        GravityVolume gravityWell;
        QuantumSocket socket;
        OWRigidbody body;
        bool wasStateActive = true;

        public QuantumSocket QuantumSocket => socket;
        public bool IsStateActive() => socket.GetOccupant() != null;

        public override void Awake()
        {
            base.Awake();
            gravityWell = transform.root.Find("GravityWell").GetComponent<GravityVolume>();
            socket = GetComponent<QuantumSocket>();
            if (socket._visibilityObject == this)
            {
                GetSector().OnSectorOccupantsUpdated -= socket.OnSectorOccupantsUpdated;
            }
            SetSector(null);
            CheckEnabled();
            WrongWarpMod.Instance.QuantumExhibit.RegisterExhibitState(this);
        }

        protected void Start()
        {
            socket.enabled = true;
            body = gameObject.GetAttachedOWRigidbody();

            // Quantum exhibit starts as a child, so its visibility trackers get picked up from GetComponentsInChildren
            _visibilityTrackers = _visibilityTrackers.Except(WrongWarpMod.Instance.QuantumExhibit.GetQuantumExhibit()._visibilityTrackers).ToArray();
        }

        public override void Update()
        {
            base.Update();
            if (gravityWell != null && gravityWell.IsVolumeActive() != IsStateActive())
            {
                gravityWell.SetVolumeActivation(IsStateActive());
            }
        }

        protected void LateUpdate()
        {
            var isStateActive = IsStateActive();
            if (isStateActive == wasStateActive) return;
            wasStateActive = isStateActive;
            gatedSector.SetOpen(isStateActive);
            if (controlsReferenceFrame)
            {
                body._attachedRFVolume.gameObject.SetActive(isStateActive);
                body.SetIsTargetable(isStateActive);
                // This tells the reference frame tracker to drop locks on the specified body
                GlobalMessenger<OWRigidbody>.FireEvent("QuantumMoonChangeState", body);
            }
        }
    }
}
