// File: AutoStartPathTests.cs
// Description: Unit tests for the "Open with Windows" path repair decision.
// Author: Jose-Jorge HERNANDEZ
// Company: Parlee Conseiller, Inc.
// Date: 2026-12-31
// Last edit date: 2026-12-31
// Version: 1.0.0

using DiscordStatusUpdater.Services;
using Xunit;

namespace DiscordStatusUpdater.Tests;

public class AutoStartPathTests
{
    // Quoted, quoted with arguments, unquoted with spaces, and unquoted with arguments.
    [Theory]
    [InlineData("\"C:\\My Apps\\a.exe\"", "C:\\My Apps\\a.exe")]
    [InlineData("\"C:\\My Apps\\a.exe\" --x", "C:\\My Apps\\a.exe")]
    [InlineData("C:\\My Apps\\a.exe", "C:\\My Apps\\a.exe")]
    [InlineData("C:\\My Apps\\a.EXE --x", "C:\\My Apps\\a.EXE")]
    public void ParseExe_extracts_the_path(string command, string expected)
        => Assert.Equal(expected, AutoStartPath.ParseExe(command));

    // Autostart is off: starting the app must never switch it on.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void No_entry_is_left_alone(string? command)
        => Assert.False(AutoStartPath.NeedsRepair(command, _ => false));

    // The registered copy still exists: a dev build must not steal the entry.
    [Fact]
    public void Existing_target_is_left_alone()
        => Assert.False(AutoStartPath.NeedsRepair("\"C:\\a.exe\"", _ => true));

    // The app was moved: the entry points at nothing.
    [Fact]
    public void Missing_target_is_repaired()
        => Assert.True(AutoStartPath.NeedsRepair("\"C:\\a.exe\"", _ => false));
}
