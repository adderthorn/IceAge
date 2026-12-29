using Blurhash;
using IceAge.Interop;
using IceAge.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace IceAge.Pages;
/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class ExternalProfilePage : Page
{
    private readonly RichTextInterop _interop;
    private int _previousIndex = 0;
    public string AccountId { get; private set; }
    public ExternalProfileViewModel ViewModel { get; }

    public ExternalProfilePage()
    {
        InitializeComponent();
        ViewModel = App.Current.Services.GetService<ExternalProfileViewModel>();
        _interop = new RichTextInterop(ContentBlock, ViewModel, shortenHyperlinks: true);
        Unloaded += (_, _) => _interop.Dispose();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is string accountId)
        {
            AccountId = accountId;
            ViewModel.AccountId = accountId;
        }
        else
        {
            throw new ArgumentException("Parameter must be a string representing the account ID.", nameof(e.Parameter));
        }
    }

    private async void FollowButton_Tapped(object sender, TappedRoutedEventArgs e)
    {
        await ViewModel.FollowAsync();
    }

    private async void UnfollowButton_Tapped(object sender, TappedRoutedEventArgs e)
    {
        await ViewModel.UnfollowAsync();
    }

    private void FeedSelectorBar_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
    {
        var currentlySelectedItem = sender.SelectedItem;
        int index = sender.Items.IndexOf(currentlySelectedItem);
        Type pageType;
        switch (currentlySelectedItem.Name)
        {
            case "Feed":
                pageType = typeof(ExternalProfileTimelinePage);
                break;
            case "Media":
                pageType = typeof(ExternalProfileMediaPage);
                break;
            default:
                throw new ArgumentException($"Unexpected selected item: {currentlySelectedItem.Name}");
        }
        var slidingNavTransisionEffect = index - _previousIndex > 0 ? SlideNavigationTransitionEffect.FromRight : SlideNavigationTransitionEffect.FromLeft;
        ContentFrame.Navigate(pageType, null, new SlideNavigationTransitionInfo() { Effect = slidingNavTransisionEffect });
        _previousIndex = index;
    }
}
