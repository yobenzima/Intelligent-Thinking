using System.Diagnostics.CodeAnalysis;
using System.Text;

using AuditNow.Core;

using Microsoft.AspNetCore.Components;

namespace AuditNow.Web;

public static class Common
{
    /// <summary>
    /// Generate Unique Id using the Component's Type and Instance Hash Codes ()
    /// </summary>
    /// <param name="component"></param>
    /// <param name="localFragments"></param>
    /// <returns></returns>
    public static string HtmlId(this ComponentBase component, params string[] localFragments)
    {
        Type tType = component.GetType();
        string? tName = tType.FullName;
        if(tName is null)
            throw new ArgumentException($"HTML Id Generation Failed for {tType.Name} (Full Type Name Not Available)!", nameof(component));
        byte[] tTypeHash = HashHelper.ComputeMurmur32Hash(Encoding.ASCII.GetBytes(tName));

        string tInstanceHash = BitConverter.GetBytes(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(component)).ToHexString(false);

        return String.Format("Id_{0}_{1}_{2}", tTypeHash.ToHexString(false), CommonHelper.Join("_", localFragments), tInstanceHash);
    }
}

public record ButtonDefinition(string ActionKey, string Text, string? ButtonCSS, bool AlignLeft = false);


public record ValueDisplayPair<T>(T? Value, string Display);

public class EditorEventData<T>
{
    public EditorEventData(string action, string? text, T? value, T? lastValue)
    {
        Action = action;
        Text = text;
        Value = value;
        LastValue = lastValue;
    }

    public void UpdateAction(string action)
    {
        Action = action;
    }
    public void UpdateValue(T? value)
    {
        Value = value;
    }

    public void SetError(Exception? validationException)
    {
        Exception = validationException;
    }

    public string Action { get; private set; }
    public string? Text { get; }
    public T? Value { get; private set; }
    public T? LastValue { get; }

    public Exception? Exception { get; private set; }

    [MemberNotNullWhen(false, nameof(Exception))]
    public bool IsSuccess { get => Exception is null; }

    public override string ToString()
    {
        return CommonHelper.Join(" ", $"{Action} on '{(LastValue?.ToString() ?? "<null>")}' -> '{(Value?.ToString() ?? "<null>")}' ({(Text ?? "<empty>")})", CommonHelper.Wrap("[", Exception?.Message, "]"));
    }
}

public record FormatEventData<T>(T? Value)
{
    public string? Text { get; set; }
}

public record ParseEventData<T>(string? Text)
{
    public T? Value { get; set; }
}

public interface ISupportStateHasChanged
{
    Task StateHasChanged();
}
