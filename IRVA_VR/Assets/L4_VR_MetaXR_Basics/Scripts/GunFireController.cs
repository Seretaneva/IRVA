using System;
using NaughtyAttributes;
using UnityEngine;
using static L4_VR_MetaXR_Basics.Scripts.Utils;

namespace L4_VR_MetaXR_Basics.Scripts
{
    /// <summary>
    /// Script used to control gun firing based on trigger presses.
    /// </summary>
    public class GunFireController : MonoBehaviour
    {
        [SerializeField]
        [BoxGroup("Gun components")]
        private GunFingerCurlController gunFingerCurlController;

        [SerializeField]
        [BoxGroup("Settings")]
        private GunFireMode gunFireMode = GunFireMode.SemiAutomatic;

        // In semi-automatic mode, this flag ensures the gun can only fire once per trigger press.
        private bool _canFire = true;

        public event Action OnGunFired;

        private void OnEnable()
        {
            gunFingerCurlController.OnTriggerPressed  += HandleTriggerPressed;
            gunFingerCurlController.OnTriggerReleased += HandleTriggerReleased;
        }

        private void OnDisable()
        {
            gunFingerCurlController.OnTriggerPressed  -= HandleTriggerPressed;
            gunFingerCurlController.OnTriggerReleased -= HandleTriggerReleased;
        }

        private void HandleTriggerPressed()
        {
            if (gunFireMode == GunFireMode.SemiAutomatic)
            {
                if (_canFire)
                {
                    FireGun();
                    _canFire = false;
                }
            }
        }

        private void HandleTriggerReleased()
        {
            if (gunFireMode == GunFireMode.SemiAutomatic)
            {
                _canFire = true;
            }
        }

        private void FireGun()
        {
            Debug.Log("[GunFireController] Gun fired!");
            OnGunFired?.Invoke();
        }
    }
}
