using AuditNow.Web;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

using System.Diagnostics.CodeAnalysis;

namespace Julia.Components.Replica;

public partial class ModalDialog<T> : ComponentBase
{
    [Inject]
    private JSInterOp JSI { get; set; } = default!;

    [Inject]
    private ILogger<ModalDialog<T>> TS { get; set; } = default!;

    [Parameter]
    public string? Title { get; set; }

    [Parameter]
    public bool DefaultButtons { get; set; }

    [Parameter]
    public bool BodyFlushFit { get; set; }

    [Parameter]
    public ReplicaModalDialog.Size Size { get; set; }

    [Parameter]
    public ReplicaModalDialog.FullScreen FullScreen { get; set; }

    [Parameter]
    public RenderFragment<T>? BodyContent { get; set; }

    [Parameter]
    public RenderFragment<ReplicaModalDialog.ButtonClickHandler>? BeginAlignedButtons { get; set; }

    [Parameter]
    public RenderFragment<ReplicaModalDialog.ButtonClickHandler>? EndAlignedButtons { get; set; }

    [Parameter]
    public EventCallback<ValidateActionEventArgs<T>> OnValidateAction { get; set; }

    public T? Data { get; private set; }

    public IEnumerable<ReplicaModalDialog.ButtonDefinition>? ActionButtonList { get; private set; }

    [MemberNotNullWhen(true, nameof(BodyContent))]
    public bool IsParameterSet { get; private set; }

    private ElementReference mModalDialogElement;
    private T? mStaleData;
    private ValidateActionEventArgs<T>? mValidateActionResult;
    private string mTitleId = BuildTitleId();

    protected override Task OnParametersSetAsync()
    {
        IsParameterSet = BodyContent is not null;

        if(Title is not null)
            mTitleId = BuildTitleId();

        return base.OnParametersSetAsync();
    }

    private async Task ActionButton_OnClick(MouseEventArgs e, string actionKey)
    {
        if(Data is null) return;

        mValidateActionResult = null;

        if(OnValidateAction.HasDelegate)
        {
            ValidateActionEventArgs<T> tArgs = new(Data, actionKey);
            try
            {
                await OnValidateAction.InvokeAsync(tArgs);
            }
            catch(Exception ex)
            {
                tArgs.RegisterFailure("Validation Failed!", ex);
            }
            mValidateActionResult = tArgs;
            if(tArgs.IsSuccess)
            {
                await JSI.HideModal(mModalDialogElement);

                mStaleData = Data;
                Data = default;
            }
        }
        else
        {
            await JSI.HideModal(mModalDialogElement);

            mStaleData = Data;
            Data = default;
        }
    }

    public Task Show(T data, params ReplicaModalDialog.ButtonDefinition[] actionButtons) => Show(data, (IEnumerable<ReplicaModalDialog.ButtonDefinition>?)actionButtons);
    public Task Show(string title, T data, params ReplicaModalDialog.ButtonDefinition[] actionButtons) => Show(title, data, (IEnumerable<ReplicaModalDialog.ButtonDefinition>?)actionButtons);

    public async Task HideAsync()
    {
        if(IsParameterSet)
        {
            await JSI.HideModal(mModalDialogElement);
        }
    }

    public async Task Show(T data, IEnumerable<ReplicaModalDialog.ButtonDefinition>? actionButtonList = null)
    {
        if(IsParameterSet)
        {
            mStaleData = default;
            Data = data;
            ActionButtonList = actionButtonList;

            mValidateActionResult = null;

            await InvokeAsync(StateHasChanged);

            await JSI.ShowModal(mModalDialogElement);
        }
    }

    public async Task Show(string title, T data, IEnumerable<ReplicaModalDialog.ButtonDefinition>? actionButtonList = null)
    {
        if(IsParameterSet)
        {
            Title = title;
            mTitleId = BuildTitleId();

            mStaleData = default;
            Data = data;
            ActionButtonList = actionButtonList;

            mValidateActionResult = null;

            await InvokeAsync(StateHasChanged);

            await JSI.ShowModal(mModalDialogElement);
        }
    }

    private string BuildDialogClassAttribute()
    {
        List<string> tDialogClassList = ["modal-dialog"];
        if(Size != default) tDialogClassList.Add(Size.ToClass());
        if(FullScreen != default) tDialogClassList.Add(FullScreen.ToClass());
        tDialogClassList.Add("modal-dialog-centered");
        tDialogClassList.Add("modal-dialog-scrollable");

        return string.Join(" ", tDialogClassList.Where(s => !string.IsNullOrWhiteSpace(s)));
    }

    private string BuildBodyClassAttribute()
    {
        List<string> tBodyClassList = ["modal-body"];
        if(BodyFlushFit) tBodyClassList.Add("p-0");

        return string.Join(" ", tBodyClassList);
    }

    private static string BuildButtonClass(string? buttonCss, bool addMargin)
    {
        List<string> tClasses = [];
        if(!string.IsNullOrWhiteSpace(buttonCss)) tClasses.Add(buttonCss);
        if(addMargin) tClasses.Add("ms-2");

        return string.Join(" ", tClasses);
    }

    private static string BuildTitleId() => $"Id_{Guid.NewGuid():N}_Title";
}

public static class ReplicaModalDialog
{
    public record ButtonDefinition(string ActionKey, string Text, string? ButtonCSS, bool AlignLeft = false);

    public delegate Task ButtonClickHandler(MouseEventArgs e, string actionKey);

    public const string OkActionKey = "Ok";
    public const string CancelActionKey = "Cancel";
    public const string DeleteActionKey = "Delete";

    public enum Size
    {
        Small = -1, Medium = 0, Large = 1, ExtraLarge = 2
    }

    public enum FullScreen
    {
        Never, Always, BelowSmall, BelowMedium, BelowLarge, BelowExtraLarge, BelowExtraExtraLarge
    }

    public static string ToClass(this Size size)
    {
        return size switch
        {
            Size.Small => "modal-sm",
            Size.Medium => "",
            Size.Large => "modal-lg",
            Size.ExtraLarge => "modal-xl",
            _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Invalid Size Setting for Modal-Dialog!")
        };
    }

    public static string ToClass(this FullScreen fullScreen)
    {
        return fullScreen switch
        {
            FullScreen.Never => "",
            FullScreen.Always => "modal-fullscreen",
            FullScreen.BelowSmall => "modal-fullscreen-sm-down",
            FullScreen.BelowMedium => "modal-fullscreen-md-down",
            FullScreen.BelowLarge => "modal-fullscreen-lg-down",
            FullScreen.BelowExtraLarge => "modal-fullscreen-xl-down",
            FullScreen.BelowExtraExtraLarge => "modal-fullscreen-xxl-down",
            _ => throw new ArgumentOutOfRangeException(nameof(fullScreen), fullScreen, "Invalid Full-Screen Setting for Modal-Dialog!")
        };
    }
}
