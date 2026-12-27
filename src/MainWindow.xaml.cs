using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Mastonet;
using IceAge.Pages;
using Windows.Graphics;
using Microsoft.UI.Xaml.Media.Animation;
using IceAge.Interop;
using Windows.UI.Popups;
using System.Diagnostics;
using IceAge.ViewModels;
using Microsoft.Windows.ApplicationModel.Resources;
using System.Collections.ObjectModel;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace IceAge;
/// <summary>
/// An empty window that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class MainWindow : Window
{
    private readonly ResourceLoader _resourceLoader;

    public App App => App.Current;
    public MastodonInterop MastodonInterop { get; }

    public static readonly Dictionary<string, Type> NavigationPageDictionary = new()
    {
        { "Home", typeof(TimelinePage) },
        { "Notifications", typeof(NotificationsPage) },
        { "Local", typeof(LocalPage) },
        { "Federated", typeof(FederatedPage) },
        { "Explore", typeof(ExplorePage) },
        { "Settings", typeof(SettingsPage) }
    };

    public MainWindow(MastodonInterop mastodonInterop)
    {
        MastodonInterop = mastodonInterop;
        this._resourceLoader = new ResourceLoader();
        this.InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        SystemBackdrop = new MicaBackdrop();

        this.AppWindow.Closing += async (s, e) =>
        {
            // TODO Prevent this if window is maximized.
            if (App.Settings.SaveWindowSizeAndPosition
                && AppWindow.Size.Width > 0
                && AppWindow.Size.Height > 0)
            {
                var rect = new RectInt32(AppWindow.Position.X, AppWindow.Position.Y, AppWindow.Size.Width, AppWindow.Size.Height);
                App.Settings.WindowSizeAndPosition = rect;
            }

            await App.Settings.SaveAsync();
            MastodonInterop.HttpClient.Dispose();
        };

        if (App.Settings.SaveWindowSizeAndPosition
            && App.Settings.WindowSizeAndPosition.Width > 0
            && App.Settings.WindowSizeAndPosition.Height > 0)
        {
            AppWindow.MoveAndResize(App.Settings.WindowSizeAndPosition);
        }
    }

    public void Navigate(Type typeToNavigateTo, NavigationTransitionInfo transitionInfo = null)
    {
        Type typeBeforeNavigation = ContentFrame.CurrentSourcePageType;

        if (typeToNavigateTo is not null && !Type.Equals(typeBeforeNavigation, typeToNavigateTo))
        {
            if (transitionInfo == null)
                ContentFrame.Navigate(typeToNavigateTo);
            else
                ContentFrame.Navigate(typeToNavigateTo, null, transitionInfo);
        }
    }

    public void NavigateToProfile(string accountId)
    {
        ContentFrame.Navigate(typeof(ExternalProfilePage), accountId);
    }

    public bool TryGoBack()
    {
        if (!ContentFrame.CanGoBack)
            return false;

        if (MainNavigationView.IsPaneOpen && (
            MainNavigationView.DisplayMode == NavigationViewDisplayMode.Compact || MainNavigationView.DisplayMode == NavigationViewDisplayMode.Minimal))
        {
            return false;
        }

        ContentFrame.GoBack();
        return true;
    }

    private async void NewTootButton_Tapped(object sender, TappedRoutedEventArgs e)
    {
        var viewModel = await NewTootViewModel.CreateAsync(MastodonInterop);
        var newWindow = new NewTootWindow(viewModel)
        {
            SystemBackdrop = new MicaBackdrop(),
            Title = _resourceLoader.GetString("NewToot")
        };
        newWindow.AppWindow.SetIcon(@"Assets\New-Toot.ico");
        newWindow.AppWindow.ResizeClient(new SizeInt32(640, 320));
        newWindow.Activate();
    }

    private void MainNavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.IsSettingsSelected)
        {
            Navigate(typeof(SettingsPage), args.RecommendedNavigationTransitionInfo);
        }
        else if (args.SelectedItemContainer != null)
        {
            Type pageType;
            if (NavigationPageDictionary.TryGetValue(args.SelectedItemContainer.Name, out pageType))
            {
                Navigate(pageType, args.RecommendedNavigationTransitionInfo);
            }
            else
            {
                string msg = $"No page type matching \"{args.SelectedItemContainer.Name}\"";
#if DEBUG
                Debug.WriteLine(msg);
#else
                throw new ArgumentException(msg);
#endif
            }
        }
    }

    private void MainNavigationView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args) =>
        _ = TryGoBack();

    private void ContentFrame_NavigationFailed(object sender, NavigationFailedEventArgs e)
    {
        throw new ArgumentException($"Failed to load page: {e.SourcePageType.FullName}");
    }

    private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
    {
        MainNavigationView.IsBackEnabled = ContentFrame.CanGoBack;

        if (ContentFrame.SourcePageType == typeof(SettingsPage))
        {
            MainNavigationView.SelectedItem = MainNavigationView.SettingsItem;
        }
        else if (ContentFrame.SourcePageType is not null)
        {
            string key = NavigationPageDictionary.FirstOrDefault(kv => kv.Value == ContentFrame.SourcePageType).Key;
            if (key != null)
            {
                MainNavigationView.SelectedItem = MainNavigationView.MenuItems
                .OfType<NavigationViewItem>()
                .FirstOrDefault(i => i.Name == key);
            }
        }
    }

    private void ContentFrame_Loaded(object sender, RoutedEventArgs e)
    {
        if (App.Settings.Auth != null)
        {
            MastodonInterop.MastodonClient = new MastodonClient(
                App.Settings.AppRegistration.Instance,
                App.Settings.Auth.AccessToken,
                MastodonInterop.HttpClient);
            MastodonInterop.RefreshCurrentFollowers();
            Navigate(typeof(TimelinePage), new EntranceNavigationTransitionInfo());
        }
        else
        {
            Navigate(typeof(LoginPage));
        }
    }
}
