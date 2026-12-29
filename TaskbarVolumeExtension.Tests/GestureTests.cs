using System;
using System.Threading;

namespace TaskbarVolumeExtension;

/// <summary>
/// The rules of <see cref="TaskbarGestures"/>, on a taskbar and a volume that are not the real ones.
/// </summary>
internal static class GestureTests
{
    private static readonly ScreenPoint Outside = new(0, 0);
    private static readonly ScreenPoint EmptyArea = new(1, 0);
    private static readonly ScreenPoint App = new(2, 0);

    public static void ANotchUpRaisesTheVolume() => Check((gestures, _, volume) =>
    {
        Expect.Equal(true, gestures.OnWheel(App, 120));
        Expect.Equal(1, volume.Steps);
    });

    public static void ANotchDownLowersTheVolume() => Check((gestures, _, volume) =>
    {
        Expect.Equal(true, gestures.OnWheel(EmptyArea, -120));
        Expect.Equal(-1, volume.Steps);
    });

    public static void TheSettingSaysHowMuchANotchChanges() => Check((gestures, _, volume) =>
    {
        gestures.StepsPerNotch = 5;
        gestures.OnWheel(EmptyArea, 120);
        gestures.OnWheel(EmptyArea, -240);
        Expect.Equal(5 - 10, volume.Steps);
    });

    public static void TheWheelOutsideTheTaskbarIsNotUsed() => Check((gestures, _, volume) =>
    {
        Expect.Equal(false, gestures.OnWheel(Outside, 120));
        Expect.Equal(0, volume.Steps);
    });

    public static void SmallMovementsAddUpToANotch() => Check((gestures, _, volume) =>
    {
        for (var i = 0; i < 7; i++)
        {
            Expect.Equal(true, gestures.OnWheel(EmptyArea, 15));
        }

        Expect.Equal(0, volume.Steps);
        gestures.OnWheel(EmptyArea, 15);
        Expect.Equal(1, volume.Steps);
        gestures.OnWheel(EmptyArea, 120);
        Expect.Equal(2, volume.Steps);
    });

    public static void TurningBackStartsOver() => Check((gestures, _, volume) =>
    {
        gestures.OnWheel(EmptyArea, 110);
        gestures.OnWheel(EmptyArea, -110);
        Expect.Equal(0, volume.Steps);
        gestures.OnWheel(EmptyArea, -10);
        Expect.Equal(-1, volume.Steps);
    });

    public static void TheMiddleButtonMutesOnAnEmptyArea() => Check((gestures, _, volume) =>
    {
        Expect.Equal(true, gestures.OnMiddleButtonDown(EmptyArea));
        Expect.Equal(true, gestures.OnMiddleButtonUp());
        Expect.Equal(1, volume.MuteToggles);
    });

    public static void TheMiddleButtonOnAnAppGoesThrough() => Check((gestures, _, volume) =>
    {
        Expect.Equal(false, gestures.OnMiddleButtonDown(App));
        Expect.Equal(false, gestures.OnMiddleButtonUp());
        Expect.Equal(0, volume.MuteToggles);
    });

    public static void TheMiddleButtonOutsideTheTaskbarGoesThroughAtOnce() => Check((gestures, taskbar, _) =>
    {
        Expect.Equal(false, gestures.OnMiddleButtonDown(Outside));
        Expect.Equal(false, gestures.OnMiddleButtonUp());
        Expect.Equal(0, taskbar.Lookups);
    });

    public static void EachUseOfTheMiddleButtonTakesOneRelease() => Check((gestures, _, _) =>
    {
        gestures.OnMiddleButtonDown(EmptyArea);
        Expect.Equal(true, gestures.OnMiddleButtonUp());
        Expect.Equal(false, gestures.OnMiddleButtonUp());
    });

    public static void TheSettingTurnsTheMiddleButtonOff() => Check((gestures, taskbar, volume) =>
    {
        gestures.MutesOnMiddleClick = false;
        Expect.Equal(false, gestures.OnMiddleButtonDown(EmptyArea));
        Expect.Equal(false, gestures.OnMiddleButtonUp());
        Expect.Equal(0, taskbar.Lookups + volume.MuteToggles);
    });

    public static void ASlowExplorerDoesNotHoldTheMouse() => Check((gestures, taskbar, volume) =>
    {
        using var answer = new ManualResetEventSlim();
        taskbar.Answer = answer;

        var start = Environment.TickCount64;
        Expect.Equal(false, gestures.OnMiddleButtonDown(EmptyArea));
        Expect.Equal(false, gestures.OnMiddleButtonUp());
        Expect.Equal(true, Environment.TickCount64 - start < 250);
        Expect.Equal(0, volume.MuteToggles);

        answer.Set();
        Expect.Equal(true, SpinWait.SpinUntil(() => volume.MuteToggles == 1, 2000));
    });

    public static void AFailedLookupLetsTheClickThrough() => Check((gestures, taskbar, volume) =>
    {
        taskbar.Fails = true;
        Expect.Equal(false, gestures.OnMiddleButtonDown(EmptyArea));
        Expect.Equal(false, gestures.OnMiddleButtonUp());
        Expect.Equal(0, volume.MuteToggles);
    });

    private static void Check(Action<TaskbarGestures, FakeTaskbar, FakeVolume> test)
    {
        var taskbar = new FakeTaskbar();
        var volume = new FakeVolume();
        test(new TaskbarGestures(taskbar, volume), taskbar, volume);
    }

    private sealed class FakeTaskbar : ITaskbar
    {
        private int _lookups;

        public int Lookups => _lookups;

        public ManualResetEventSlim? Answer { get; set; }

        public bool Fails { get; set; }

        public bool Contains(ScreenPoint point) => point != Outside;

        public bool IsFreeOrVolume(ScreenPoint point)
        {
            Interlocked.Increment(ref _lookups);
            Answer?.Wait();

            return Fails ? throw new TimeoutException() : point == EmptyArea;
        }
    }

    private sealed class FakeVolume : IVolume
    {
        private int _muteToggles;

        public int Steps { get; private set; }

        public int MuteToggles => Volatile.Read(ref _muteToggles);

        public void Change(int steps) => Steps += steps;

        public void ToggleMute() => Interlocked.Increment(ref _muteToggles);
    }
}
