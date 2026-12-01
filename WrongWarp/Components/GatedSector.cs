using UnityEngine;

namespace WrongWarp.Components
{
    public class GatedSector : Sector
    {
        bool isOpen = true;

        public bool IsOpen => isOpen;

        public override void Awake()
        {
            base.Awake();
            _owTriggerVolume.OnEntry -= OnEntry;
            _owTriggerVolume.OnEntry += OnGatedEntry;
        }

        public void SetOpen(bool open)
        {
            if (isOpen == open) return;
            isOpen = open;
            if (isOpen)
            {
                foreach (var obj in _owTriggerVolume.getTrackedObjects()) OnEntry(obj);
            }
            else
            {
                for (var i = _dynamicOccupants.Count - 1; i >= 0; i--) RemoveOccupant(_dynamicOccupants[i]);
            }
            OnSectorOccupantsUpdated.Invoke();
            foreach (var group in GetComponentsInChildren<CullGroup>())
            {
                if (group.IsCrossfading()) group.SetVisible(group.IsVisible(), true);
            }
            foreach (var group in GetComponentsInChildren<LightsCullGroup>())
            {
                if (group.IsCrossfading()) group.SetShining(group.IsShining());
            }
        }

        void OnGatedEntry(GameObject hitObj)
        {
            if (isOpen) OnEntry(hitObj);
        }
    }
}
