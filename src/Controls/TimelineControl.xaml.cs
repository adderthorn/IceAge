using System.ComponentModel;
using IceAge.TimelineFetcher;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace IceAge.Controls;
public sealed partial class TimelineControl : UserControl, INotifyPropertyChanged
{
    private TimelineFetcherBase _fetcher;

    public TimelineFetcherBase Fetcher
    {
        get => _fetcher;
        set
        {
            if (value != _fetcher)
            {
                _fetcher = value;
                NotifyPropertyChanged(nameof(Fetcher));
            }
        }
    }

    public TimelineControl()
    {
        this.InitializeComponent();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private async void ScrollViewer_ViewChangedAsync(object sender, ScrollViewerViewChangedEventArgs e)
    {
        var scrollViewer = sender as ScrollViewer;
        if ((scrollViewer.VerticalOffset + 1600) >= scrollViewer.ScrollableHeight)
        {
            await Fetcher.FetchNextTimelinePageAsync();
        }
    }

    private void NotifyPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
