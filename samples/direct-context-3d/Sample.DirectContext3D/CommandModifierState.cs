// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Ben Preston and BLT SMRT, LLC

using System.Windows.Input;

namespace Sample.DirectContext3D;

internal readonly record struct CommandModifierState(
    bool CtrlPressed,
    bool AltPressed,
    bool ShiftPressed)
{
    public static CommandModifierState Current => new(
        Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl),
        Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt),
        Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift));
}
