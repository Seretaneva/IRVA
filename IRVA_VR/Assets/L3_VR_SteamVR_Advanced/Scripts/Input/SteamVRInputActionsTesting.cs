using UnityEngine;
#if UNITY_STANDALONE
using Valve.VR;
#endif

namespace L3_VR_SteamVR_Advanced.Scripts.Input
{
    public class SteamVRInputActionsTesting : MonoBehaviour
    {
#if UNITY_STANDALONE
        private void OnEnable()
        {
            var actions = SteamVR_Actions._default;
            // TODO 1 : Setup input for the already-defined `GrabPinch` action.
            //          Write a message in the console which signifies this input is correctly read.
            //          Use either the polling method or an event-based mechanism.
            Subscribe(actions.GrabPinch);
            Subscribe(actions.GrabGrip);

            // TODO 2 : Setup input for the `TouchTrigger` action (you'll have to first create it & bind it accordingly)
            //          Write a message in the console which signifies this input is correctly read.
            //          Use either the polling method or an event-based mechanism.
            Subscribe(actions.TouchTrigger);

            var joystick = actions.JoystickPosition;
            joystick.AddOnChangeListener(OnJoystickChanged, SteamVR_Input_Sources.LeftHand);
            joystick.AddOnChangeListener(OnJoystickChanged, SteamVR_Input_Sources.RightHand);
        }

        private void OnDisable()
        {
            var actions = SteamVR_Actions._default;
            Unsubscribe(actions.GrabPinch);
            Unsubscribe(actions.GrabGrip);
            Unsubscribe(actions.TouchTrigger);

            var joystick = actions.JoystickPosition;
            joystick.RemoveOnChangeListener(OnJoystickChanged, SteamVR_Input_Sources.LeftHand);
            joystick.RemoveOnChangeListener(OnJoystickChanged, SteamVR_Input_Sources.RightHand);
        }

        private void Subscribe(SteamVR_Action_Boolean action)
        {
            action.AddOnChangeListener(OnActionChanged, SteamVR_Input_Sources.LeftHand);
            action.AddOnChangeListener(OnActionChanged, SteamVR_Input_Sources.RightHand);
        }

        private void Unsubscribe(SteamVR_Action_Boolean action)
        {
            action.RemoveOnChangeListener(OnActionChanged, SteamVR_Input_Sources.LeftHand);
            action.RemoveOnChangeListener(OnActionChanged, SteamVR_Input_Sources.RightHand);
        }

        private void OnActionChanged(SteamVR_Action_Boolean action, SteamVR_Input_Sources source, bool state)
        {
            Debug.Log($"[SteamVRInputActionsTesting] {action.GetShortName()} | {source} | {state}", this);
        }

        private void OnJoystickChanged(SteamVR_Action_Vector2 action, SteamVR_Input_Sources source, Vector2 axis, Vector2 delta)
        {
            Debug.Log($"[SteamVRInputActionsTesting] {action.GetShortName()} | {source} | X={axis.x:F2} | Y={axis.y:F2}", this);
        }
#endif
    }
}
