using System.Diagnostics;
using Waffle.Presentation;

namespace Waffle.Views;

/// <summary>Why a file the user chose couldn't be saved — exported settings, a copy of the log — in the interface's words.</summary>
internal static class SaveFailureWords
{
    public static string Message(Strings words, SaveFailure failure) => failure switch
    {
        SaveFailure.NoPermission => words.T("You can't save to this location. You may not have permission, or it may be read-only. Choose another location."),
        SaveFailure.OutOfSpace => words.T("There isn't enough space on the disk. Free up some space or choose another location."),
        SaveFailure.Other => words.T("The file couldn't be written. Try saving it to another location."),
        _ => throw new UnreachableException(),
    };
}
