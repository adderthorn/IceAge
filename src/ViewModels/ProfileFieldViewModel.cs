using CommunityToolkit.Mvvm.ComponentModel;
using IceAge.Interop;
using Mastonet.Entities;
using Microsoft.Windows.ApplicationModel.Resources;
using System;
using System.Collections.Generic;
using System.Text;

namespace IceAge.ViewModels;

public partial class ProfileFieldViewModel : ObservableObject, IContentViewModel
{
    private readonly ResourceLoader _resourceLoader;

    [ObservableProperty]
    public partial Field Field { get; set; }
    [ObservableProperty]
    public partial string Name { get; private set; }
    [ObservableProperty]
    public partial bool IsVerified { get; private set; }
    [ObservableProperty]
    public partial string VerifiedToolTip { get; private set; }
    [ObservableProperty]
    public partial string Content { get; private set; }

    public ProfileFieldViewModel(Field Field)
    {
        _resourceLoader = new ResourceLoader();
        this.Field = Field;
    }

    partial void OnFieldChanged(Field value)
    {
        Name = value.Name;
        IsVerified = value.VerifiedAt.HasValue;
        VerifiedToolTip = value.VerifiedAt.HasValue
            ? string.Format("{0} {1:g}", _resourceLoader.GetString("ProfileField/Verified"), value.VerifiedAt.Value)
            : string.Empty;
        Content = value.Value;
    }
}
