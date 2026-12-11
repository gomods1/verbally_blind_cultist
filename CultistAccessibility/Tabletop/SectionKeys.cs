using CultistAccessibility.Core;
using SecretHistories.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CultistAccessibility.Tabletop
{
    /// <summary>
    /// The player's card sections from the keyboard, shared by the Cards group and the card lists of a slot (Picker):
    /// a plain number key (0 to 9), or Ctrl held + up to two digits (0 to 99) used when Ctrl is released.
    /// </summary>
    internal static class SectionKeys
    {
        private static readonly Key[] DigitKeys =
        {
            Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };

        private static readonly Key[] NumpadKeys =
        {
            Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
        };

        private static int? DigitPressed(bool withCtrl)
        {
            for (int i = 0; i < DigitKeys.Length; i++)
                if (withCtrl ? KeyInput.Pressed(DigitKeys[i]) || KeyInput.Pressed(NumpadKeys[i])
                    : KeyInput.Hotkey(DigitKeys[i]) || KeyInput.Hotkey(NumpadKeys[i])) return i;
            return null;
        }

        private static string _digits;
        private static int _entryFrame = -10;

        /// <summary>
        /// The section number chosen this frame, or null. Call once per frame from the list that reads keys; an entry
        /// is dropped when no list read keys meanwhile (a modal opened, the mode changed).
        /// </summary>
        public static int? Read()
        {
            if (KeyInput.Ctrl && !KeyInput.Alt)
            {
                if (_digits != null && _entryFrame < Time.frameCount - 1) _digits = null;
                _entryFrame = Time.frameCount;
                if (DigitPressed(true) is int d)
                {
                    if (_digits == null) _digits = "";
                    if (_digits.Length < 2) _digits += d;
                    Speech.Say(int.Parse(_digits).ToString());
                }
                return null;
            }
            if (_digits != null)
            {
                string digits = _digits;
                _digits = null;
                if (_entryFrame >= Time.frameCount - 1) return int.Parse(digits);
            }
            return DigitPressed(false);
        }

        /// <summary>
        /// 1 to 99 puts every card of that kind (same id, same name) in the player's numbered section; 0 gives it back
        /// to its automatic section. Speaks the result; true when the sections changed.
        /// </summary>
        public static bool Assign(Token card, int number)
        {
            if (card == null || card.Defunct)
            {
                Speech.Say(Strings.SectionNeedsCard);
                return false;
            }
            if (card.Payload.IsShrouded)
            {
                Speech.Say(Strings.SectionFaceDownRefused);
                return false;
            }
            string id = card.Payload.EntityId;
            string name = Describer.CardName(card);
            int current = CardSections.CustomSectionOf(id);
            if (number == current)
            {
                Speech.Say(number == 0 ? Strings.SectionAlreadyAutomatic(name, CardSections.AutomaticName(card))
                    : Strings.SectionAlreadyIn(name, Strings.SectionCustom(number)));
                return false;
            }
            CardSections.Assign(id, number);
            string section = number == 0 ? CardSections.AutomaticName(card) : Strings.SectionCustom(number);
            Speech.Say(Strings.SectionMoved(name, section));
            return true;
        }
    }
}
