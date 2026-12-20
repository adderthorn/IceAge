using CommunityToolkit.Mvvm.ComponentModel;
using IceAge.Interop;
using Mastonet.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IceAge.ViewModels;

public partial class ExternalProfileViewModel : ObservableObject
{
    private readonly MastodonInterop _mastodonInterop;

    [ObservableProperty]
    public partial string AccountId { get; set; }
    [ObservableProperty]
    public partial Account Account { get; private set; }
    [ObservableProperty]
    public partial string? ProfileImageUrl { get; set; }
    [ObservableProperty]
    public partial string? BannerUrl { get; set; }
    [ObservableProperty]
    public partial string DisplayName { get; set; }

    public ExternalProfileViewModel(MastodonInterop mastodonInterop)
    {
        _mastodonInterop = mastodonInterop;
        BannerUrl = null;
        ProfileImageUrl = null;
    }

    partial async void OnAccountIdChanged(string value)
    {
        Account = await _mastodonInterop.MastodonClient.GetAccount(value);
    }

    async partial void OnAccountChanged(Account value)
    {
        BannerUrl = value.HeaderUrl;
        DisplayName = value.DisplayName;
        ProfileImageUrl = value.AvatarUrl;
    }
}
