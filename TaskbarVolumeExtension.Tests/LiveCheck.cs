using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace TaskbarVolumeExtension;

/// <summary>
/// Uses the real mouse on the real taskbar for a few seconds, and leaves the pointer and the
/// volume as they were.
/// </summary>
/// <remarks>
/// An update of Windows can change how the taskbar is made, and only this finds out.
/// If the installed extension is on, turn it off first: once a minute it gets the mouse before this.
/// </remarks>
internal static partial class LiveCheck
{
    private static readonly WindowsTaskbar Taskbar = new();
    private static readonly SystemVolume Volume = new();
    private static readonly IUIAutomation Automation = UIAutomation.Create();
    private static int _failures;

    public static int Run()
    {
        var taskbars = FindTaskbars();
        if (!taskbars.All(area => Taskbar.Contains(area.At(0.5))))
        {
            Console.WriteLine("The taskbar is covered or hidden. Nothing was done.");
            return 1;
        }

        var position = Pointer.Position;
        var percent = Volume.Percent;
        var isMuted = Volume.IsMuted;

        try
        {
            CheckSpeed();

            // Has the events that the real one lets through, and keeps them from everything else.
            var rest = new Rest();
            using var restHook = new MouseHook(new TaskbarGestures(rest, rest));
            using var hook = new MouseHook(new TaskbarGestures(Taskbar, new WindowsVolume()));

            foreach (var area in taskbars)
            {
                Console.WriteLine($"Taskbar at {area}");
                CheckWheel(area, rest);
                CheckMiddleButton(area, rest);
            }
        }
        finally
        {
            Volume.Percent = percent;
            Volume.IsMuted = isMuted;
            Pointer.Position = position;
        }

        return _failures;
    }

    private static void CheckSpeed()
    {
        var without = MicrosecondsPerMovement();
        using var hook = new MouseHook(new TaskbarGestures(Taskbar, new WindowsVolume()));
        var with = MicrosecondsPerMovement();

        Report(with - without < 100, $"Each movement of the mouse takes {without:F0} microseconds, and {with:F0} with the extension");
    }

    private static double MicrosecondsPerMovement()
    {
        const int movements = 1000;
        var watch = Stopwatch.StartNew();
        for (var i = 0; i < movements; i++)
        {
            Pointer.Nudge(i % 2 == 0 ? 1 : -1);
        }

        return watch.Elapsed.TotalMicroseconds / movements;
    }

    private static void CheckWheel(Area area, Rest rest)
    {
        Volume.IsMuted = false;
        Volume.Percent = 50;
        rest.Clear();

        var places = Enumerable.Range(0, 21).Select(i => area.At(i / 20.0)).ToList();
        places.AddRange([area.At(0.5, 0), area.At(0.5, 1)]);
        var failed = places.Where(place => !(Turns(place, 120, 52) && Turns(place, -120, 50))).ToList();

        Report(failed.Count == 0, $"The wheel changes the volume in {places.Count - failed.Count} of {places.Count} places {string.Join(' ', failed)}");
        Report(rest.Steps == 0, "and nothing else gets it");

        Pointer.Position = area.JustOutside;
        Pointer.Wheel(120);
        Report(Becomes(() => rest.Steps == 1) && Volume.Percent == 50, "Just outside the taskbar, the wheel goes through");
    }

    private static bool Turns(ScreenPoint place, int delta, int percent)
    {
        Pointer.Position = place;
        Pointer.Wheel(delta);

        return Becomes(() => Volume.Percent == percent);
    }

    private static void CheckMiddleButton(Area area, Rest rest)
    {
        // Every few pixels, to pass by everything that is there.
        var places = Enumerable.Range(0, 300).Select(i => area.At(i / 299.0)).ToLookup(KindAt);
        CheckMutes("an empty area", [.. places[Kind.Empty]], rest);
        CheckMutes("the volume icon", [.. places[Kind.Volume]], rest);

        rest.Clear();
        var isMuted = Volume.IsMuted;
        var others = places[Kind.Other].ToList();
        foreach (var place in others)
        {
            Pointer.Position = place;
            Pointer.MiddleClick();
        }

        Report(Becomes(() => rest.MuteToggles == others.Count) && Volume.IsMuted == isMuted, $"On apps and other icons, the middle button goes through in {rest.MuteToggles} of {others.Count} places");
    }

    private static void CheckMutes(string where, List<ScreenPoint> places, Rest rest)
    {
        if (places.Count == 0)
        {
            Report(false, $"There is no place with {where}");
            return;
        }

        rest.Clear();
        Volume.IsMuted = false;
        Pointer.Position = places[places.Count / 2];

        Pointer.MiddleClick();
        var mutes = Becomes(() => Volume.IsMuted);
        Pointer.MiddleClick();
        var unmutes = Becomes(() => !Volume.IsMuted);

        Report(mutes && unmutes, $"On {where}, from x = {places[0].X} to {places[^1].X}, the middle button turns the sound off and on");
        Report(rest.MuteToggles == 0, "and nothing else gets it");
    }

    private static Kind KindAt(ScreenPoint place)
    {
        Automation.ElementFromPoint(place, out var element);
        var isEmpty = element?.GetText(UIAutomation.AutomationIdProperty) == "TaskbarFrame";

        return isEmpty ? Kind.Empty : Taskbar.IsFreeOrVolume(place) ? Kind.Volume : Kind.Other;
    }

    private static bool Becomes(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition())
        {
            if (watch.ElapsedMilliseconds > 700)
            {
                return false;
            }

            Thread.Sleep(2);
        }

        return true;
    }

    private static void Report(bool passed, string text)
    {
        Console.WriteLine($"{(passed ? "ok    " : "FAILED")} {text}");
        _failures += passed ? 0 : 1;
    }

    private static List<Area> FindTaskbars()
    {
        var areas = new List<Area>();
        foreach (var name in new[] { "Shell_TrayWnd", "Shell_SecondaryTrayWnd" })
        {
            for (var window = FindWindowEx(0, 0, name, null); window != 0; window = FindWindowEx(0, window, name, null))
            {
                GetWindowRect(window, out var area);
                areas.Add(area);
            }
        }

        return areas;
    }

    private enum Kind
    {
        Empty,
        Volume,
        Other,
    }

    [LibraryImport("user32.dll", EntryPoint = "FindWindowExW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint FindWindowEx(nint parent, nint after, string className, string? title);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetWindowRect(nint window, out Area area);

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct Area(int Left, int Top, int Right, int Bottom)
    {
        public ScreenPoint JustOutside => new((Left + Right) / 2, Top - 1);

        public ScreenPoint At(double across, double down = 0.5) =>
            new(Left + (int)((Right - Left - 1) * across), Top + (int)((Bottom - Top - 1) * down));
    }

    private sealed class Rest : ITaskbar, IVolume
    {
        private int _steps;
        private int _muteToggles;

        public int Steps => Volatile.Read(ref _steps);

        public int MuteToggles => Volatile.Read(ref _muteToggles);

        public void Clear() => _steps = _muteToggles = 0;

        public bool Contains(ScreenPoint point) => true;

        public bool IsFreeOrVolume(ScreenPoint point) => true;

        public void Change(int steps) => Interlocked.Add(ref _steps, steps);

        public void ToggleMute() => Interlocked.Increment(ref _muteToggles);
    }
}
