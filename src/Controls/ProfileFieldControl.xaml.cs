using CommunityToolkit.Mvvm.ComponentModel;
using IceAge.Interop;
using IceAge.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace IceAge.Controls;

public sealed partial class ProfileFieldControl : UserControl, INotifyPropertyChanged
{
    private RichTextInterop _interop;
    private ProfileFieldViewModel _viewModel;

    public event PropertyChangedEventHandler PropertyChanged;

    public ProfileFieldViewModel ViewModel
    {
        get => _viewModel;
        set
        {
            if (_viewModel != value)
            {
                _viewModel = value;
                _interop?.Dispose();
                _interop = new RichTextInterop(ContentBlock, value, App.Current.Settings.ShortenHyperlinks);
                OnPropertyChanged(nameof(ViewModel));
            }
        }
    }

    public ProfileFieldControl()
    {
        InitializeComponent();
    }

    private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
