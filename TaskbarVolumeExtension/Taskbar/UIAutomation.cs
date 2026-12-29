using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

// Without this, the compiler can't generate the code that reads the value of a property.
[assembly: DisableRuntimeMarshalling]

namespace TaskbarVolumeExtension;

// The part of UI Automation, from Windows, that says what is under the mouse. The names of the
// methods don't count, only their order, so the ones before those in use have to be here too.
[GeneratedComInterface]
[Guid("30cbe57d-d9d0-452a-ab13-7ac5ac4825ee")]
internal partial interface IUIAutomation
{
    void CompareElements();

    void CompareRuntimeIds();

    void GetRootElement();

    void ElementFromHandle();

    [PreserveSig]
    int ElementFromPoint(ScreenPoint point, out IUIAutomationElement? element);

    void GetFocusedElement();

    void GetRootElementBuildCache();

    void ElementFromHandleBuildCache();

    void ElementFromPointBuildCache();

    void GetFocusedElementBuildCache();

    void CreateTreeWalker();

    void GetControlViewWalker();

    void GetContentViewWalker();

    IUIAutomationTreeWalker GetRawViewWalker();
}

[GeneratedComInterface]
[Guid("4042c624-389c-4afc-a630-9df854a541fc")]
internal partial interface IUIAutomationTreeWalker
{
    void GetParentElement();

    [PreserveSig]
    int GetFirstChildElement(IUIAutomationElement element, out IUIAutomationElement? child);

    void GetLastChildElement();

    [PreserveSig]
    int GetNextSiblingElement(IUIAutomationElement element, out IUIAutomationElement? sibling);
}

[GeneratedComInterface]
[Guid("d22108aa-8ac5-49a5-837b-37bbb3d7591e")]
internal partial interface IUIAutomationElement
{
    void SetFocus();

    void GetRuntimeId();

    void FindFirst();

    void FindAll();

    void FindFirstBuildCache();

    void FindAllBuildCache();

    void BuildUpdatedCache();

    [PreserveSig]
    int GetCurrentPropertyValue(int property, [MarshalAs(UnmanagedType.Struct)] out object? value);
}

internal static partial class UIAutomation
{
    public const int NameProperty = 30005;
    public const int AutomationIdProperty = 30011;

    private const uint InProcessServer = 1;

    private static readonly Guid AutomationClass = new("e22ad333-b25f-460c-83d0-0581107395c9");

    public static IUIAutomation Create()
    {
        Marshal.ThrowExceptionForHR(CoCreateInstance(AutomationClass, 0, InProcessServer, typeof(IUIAutomation).GUID, out var automation));

        return automation;
    }

    /// <summary>
    /// The text of a property, or null when the element doesn't have it or is gone.
    /// </summary>
    public static string? GetText(this IUIAutomationElement element, int property) =>
        element.GetCurrentPropertyValue(property, out var value) >= 0 ? value as string : null;

    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(in Guid type, nint outer, uint context, in Guid interfaceId, out IUIAutomation automation);
}
