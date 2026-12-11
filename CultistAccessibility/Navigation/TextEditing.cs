using CultistAccessibility.Core;
using TMPro;
using UnityEngine.InputSystem;

namespace CultistAccessibility.Navigation
{
    /// <summary>
    /// A text field the player is typing into (the character's name). The game's TMP_InputField gives a screen
    /// reader nothing, so typed and deleted characters are echoed, the caret's character is read when it moves, and
    /// Up/Down read the whole text. Enter confirms and Escape cancels, as the field does for a sighted player; the
    /// frame that ends editing is kept from the navigators, or the same Enter would open the field again.
    /// </summary>
    internal static class TextEditing
    {
        private static TMP_InputField _field;
        private static string _text;
        private static int _caret;

        /// <summary>True while a field opened by the mod is being edited, including the frame that ends it.</summary>
        public static bool Active => _field != null;

        public static void Begin(TMP_InputField field)
        {
            if (field == null) return;
            UiActions.Select(field.gameObject);
            field.ActivateInputField();
            _field = field;
            _text = field.text ?? "";
            _caret = _text.Length;
            string current = TextCleaner.Clean(_text);
            Speech.Say(Strings.EditingField + " " + (current.Length > 0 ? Strings.EditCurrent(current) : Strings.EditBlank));
        }

        // 0: typing; 1: Enter pressed, 2: Escape pressed (settled on the next frame, once the field has handled it).
        private static int _ending;
        private static int _wholeReadFrame = -10;

        /// <summary>Call every frame before the navigators read keys; true when this frame's keys belong to the field.</summary>
        public static bool Update()
        {
            if (_field == null) return false;
            if (!_field || !_field.isActiveAndEnabled)
            {
                _field = null;
                _ending = 0;
                return false;
            }
            if (_ending != 0)
            {
                Finish(confirmed: _ending == 1);
                return false;
            }
            if (KeyInput.Pressed(Key.Enter) || KeyInput.Pressed(Key.NumpadEnter) || KeyInput.Pressed(Key.Escape))
            {
                // The field handles the key itself, earlier or later in this frame; the navigators must not see it.
                _ending = KeyInput.Pressed(Key.Escape) ? 2 : 1;
                return true;
            }
            if (!_field.isFocused)
            {
                // Focus lost some other way (a click elsewhere, the field disabled): the game keeps what it shows.
                _field = null;
                return false;
            }
            Echo();
            if (KeyInput.Pressed(Key.UpArrow) || KeyInput.Pressed(Key.DownArrow))
            {
                // Up and down also move the caret of a one-line field: that move is not read over the text.
                _wholeReadFrame = UnityEngine.Time.frameCount;
                string all = TextCleaner.Clean(_field.text ?? "");
                Speech.SayFocus(all.Length > 0 ? all : Strings.EditBlank);
            }
            return true;
        }

        private static void Finish(bool confirmed)
        {
            var field = _field;
            _field = null;
            _ending = 0;
            if (field.isFocused) field.DeactivateInputField();
            string text = TextCleaner.Clean(field.text ?? "");
            if (confirmed)
            {
                // The status bar's own handler (the field's end-of-edit event), in case the field did not call it.
                var bar = field.GetComponentInParent<StatusBar>();
                if (bar != null && !string.IsNullOrEmpty(field.text)) bar.ChangeCharacterName(field.text);
                Speech.Say(Strings.EditConfirmed(text.Length > 0 ? text : Strings.EditBlank));
            }
            else Speech.Say(Strings.EditCancelled(text.Length > 0 ? text : Strings.EditBlank));
        }

        /// <summary>Compares the field with the last frame: inserted or deleted text, else a caret move.</summary>
        private static void Echo()
        {
            string now = _field.text ?? "";
            int caret = _field.stringPosition;
            if (now != _text)
            {
                int prefix = 0;
                while (prefix < now.Length && prefix < _text.Length && now[prefix] == _text[prefix]) prefix++;
                int suffix = 0;
                while (suffix < now.Length - prefix && suffix < _text.Length - prefix
                    && now[now.Length - 1 - suffix] == _text[_text.Length - 1 - suffix]) suffix++;
                string inserted = now.Substring(prefix, now.Length - prefix - suffix);
                string deleted = _text.Substring(prefix, _text.Length - prefix - suffix);
                string said = inserted.Length > 0 ? inserted : deleted;
                if (said.Length > 0) Speech.SayFocus(Spoken(said));
            }
            else if (caret != _caret && UnityEngine.Time.frameCount - _wholeReadFrame > 3)
            {
                Speech.SayFocus(caret >= now.Length ? Strings.EditBlank : Spoken(now.Substring(caret, 1)));
            }
            _text = now;
            _caret = caret;
        }

        private static string Spoken(string s)
        {
            if (s == " ") return Strings.EditSpace;
            return s.Trim().Length == 0 ? Strings.EditSpace : s;
        }
    }
}
