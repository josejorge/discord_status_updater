// File: AutoStartPath.cs
// Description: Pure logic that decides when the "Open with Windows" registry entry must be re-pointed at the current exe.
// Author: Jose-Jorge HERNANDEZ
// Company: Parlee Conseiller, Inc.
// Date: 2026-12-31
// Last edit date: 2026-12-31
// Version: 1.0.0

using System.IO;

namespace DiscordStatusUpdater.Services;

/// <summary>
/// The Run entry stores a full path, so moving the app folder leaves it pointing at a file that no longer exists
/// and Windows silently stops launching the app. Kept free of registry calls so it can be unit tested.
/// </summary>
public static class AutoStartPath
{
    /// <summary>Extracts the exe path from a Run command, with or without quotes and arguments.</summary>
    public static string ParseExe(string command)
    {
        command = command.Trim();
        if (command.StartsWith('"'))
        {
            // Quoted form (the one this app writes): the path is everything up to the closing quote.
            var end = command.IndexOf('"', 1);
            return end > 0 ? command[1..end] : command[1..];
        }

        // Unquoted form (hand-edited): cut after ".exe" because the path itself may contain spaces.
        var exe = command.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
        return exe >= 0 ? command[..(exe + 4)] : command;
    }

    /// <summary>
    /// True only when an entry exists and its exe is gone. No entry means the user has autostart off; an exe that
    /// still exists means this is a second copy (e.g. a dev build), which must not take over the autostart.
    /// </summary>
    public static bool NeedsRepair(string? registeredCommand, Func<string, bool>? fileExists = null)
        => !string.IsNullOrWhiteSpace(registeredCommand)
           && !(fileExists ?? File.Exists)(ParseExe(registeredCommand));
}
