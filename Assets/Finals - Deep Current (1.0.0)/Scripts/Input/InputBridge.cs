using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DeepCurrent
{
    // Things to remember:
    //  The HTML build read one input object every frame; this is the same object.
    //  Nothing else in the game calls Input.GetKey, so the mapping can be changed here only.
    //    Move  W A S D / arrows      Aim  mouse.
    //    Fire  hold LMB, SPACE or J  Pause P / ESC   Mute M   Start / re-dive ENTER.
    public class InputBridge : Singleton<InputBridge>
    {
        public Vector2 MoveAxis { get; private set; }
        public Vector2 MouseScreenPos { get; private set; }
        public bool MouseHeld { get; private set; }
        public bool KeyFireHeld { get; private set; }
        public bool PausePressed { get; private set; }
        public bool MutePressed { get; private set; }
        public bool EnterPressed { get; private set; }

        public bool FireHeld { get { return MouseHeld || KeyFireHeld; } }

        protected override void Awake()
        {
            base.Awake();
        }

        void Update()
        {
            PausePressed = false;
            MutePressed = false;
            EnterPressed = false;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            ReadNewInput();
#else
            ReadLegacyInput();
#endif
        }

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        void ReadNewInput()
        {
            float x = 0f, y = 0f;
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                if (keys.wKey.isPressed || keys.upArrowKey.isPressed) y += 1f;
                if (keys.sKey.isPressed || keys.downArrowKey.isPressed) y -= 1f;
                if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) x -= 1f;
                if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) x += 1f;

                PausePressed = keys.pKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame;
                MutePressed = keys.mKey.wasPressedThisFrame;
                EnterPressed = keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame;
                KeyFireHeld = keys.spaceKey.isPressed || keys.jKey.isPressed;
            }

            Mouse pointer = Mouse.current;
            if (pointer != null)
            {
                MouseHeld = pointer.leftButton.isPressed;
                MouseScreenPos = pointer.position.ReadValue();
            }

            MoveAxis = new Vector2(x, y);
        }
#else
        void ReadLegacyInput()
        {
            float x = 0f, y = 0f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;

            PausePressed = Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape);
            MutePressed = Input.GetKeyDown(KeyCode.M);
            EnterPressed = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);

            MouseScreenPos = Input.mousePosition;
            MouseHeld = Input.GetMouseButton(0);
            KeyFireHeld = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.J);

            MoveAxis = new Vector2(x, y);
        }
#endif

        // True while the pointer sits on a button, so aiming never fires through the UI.
        public bool PointerOverUI()
        {
            var eventSystem = UnityEngine.EventSystems.EventSystem.current;
            return eventSystem != null && eventSystem.IsPointerOverGameObject();
        }
    }
}
