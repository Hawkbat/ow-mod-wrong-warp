using UnityEngine;

namespace WrongWarp.Components
{
    public class FarCullGroup : CullGroup
    {
        public Sector Sector;

        Light[] lights;
        bool inMapView;

        public override void Awake()
        {
            base.Awake();
            lights = GetComponentsInChildren<Light>();
            Sector.OnSectorOccupantsUpdated += UpdateVisibility;
            GlobalMessenger.AddListener("EnterMapView", OnEnterMapView);
            GlobalMessenger.AddListener("ExitMapView", OnExitMapView);
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            Sector.OnSectorOccupantsUpdated -= UpdateVisibility;
            GlobalMessenger.RemoveListener("EnterMapView", OnEnterMapView);
            GlobalMessenger.RemoveListener("ExitMapView", OnExitMapView);
        }

        void OnEnterMapView()
        {
            inMapView = true;
            UpdateVisibility();
        }

        void OnExitMapView()
        {
            inMapView = false;
            UpdateVisibility();
        }

        void UpdateVisibility()
        {
            var visible = (Sector is not GatedSector gated || gated.IsOpen) && (inMapView || !Sector.ContainsAnyOccupants(DynamicOccupant.Player | DynamicOccupant.Probe));
            if (visible == IsVisible()) return;
            SetVisible(visible, true);
            foreach (var light in lights) light.enabled = visible;
        }
    }
}
