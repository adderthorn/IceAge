using CommunityToolkit.Mvvm.ComponentModel;
using IceAge.Interop;
using IceAge.Controls;
using Mastonet.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Linq;
using Microsoft.UI.Xaml;

namespace IceAge.ViewModels;

public partial class ExternalProfileViewModel : ObservableObject, IContentViewModel
{
    private readonly MastodonInterop _mastodonInterop;

    [ObservableProperty]
    public partial string AccountId { get; set; }
    [ObservableProperty]
    public partial Account Account { get; private set; }
    [ObservableProperty]
    public partial string? ProfileImageUrl { get; private set; }
    [ObservableProperty]
    public partial string? BannerUrl { get; private set; }
    [ObservableProperty]
    public partial string DisplayName { get; private set; }
    [ObservableProperty]
    public partial string Username { get; private set; }
    [ObservableProperty]
    public partial string FollowersCount { get; private set; }
    [ObservableProperty]
    public partial string FollowingCount { get; private set; }
    [ObservableProperty]
    public partial string StatusesCount { get; private set; }
    [ObservableProperty]
    public partial string JoinedDate { get; private set; }
    [ObservableProperty]
    public partial string Content { get; private set; }
    [ObservableProperty]
    public partial bool IsFollowing { get; private set; }
    [ObservableProperty]
    public partial bool NotIsFollowing { get; private set; }
    public ObservableCollection<ProfileFieldControl> FieldControls { get; private set; }

    public ExternalProfileViewModel(MastodonInterop mastodonInterop)
    {
        _mastodonInterop = mastodonInterop;
        BannerUrl = null;
        ProfileImageUrl = null;
        FieldControls = new();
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
        Username = $"@{value.AccountName}";
        FollowersCount = value.FollowersCount.ToCompactString();
        FollowingCount = value.FollowingCount.ToCompactString();
        StatusesCount = value.StatusesCount.ToCompactString();
        JoinedDate = value.CreatedAt.ToShortDateString();
        IsFollowing = _mastodonInterop.FollowedAccounts.Any(a => a == value.Id);
        Content = value.Note;
        FieldControls.Clear();
        foreach (var field in value.Fields)
        {
            FieldControls.Add(new ProfileFieldControl(new ProfileFieldViewModel(field), App.Current.Settings.ShortenHyperlinks));
        }
    }

    partial void OnIsFollowingChanged(bool value)
    {
        NotIsFollowing = !value;
    }
}
