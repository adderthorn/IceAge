using IceAge.TimelineFetcher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mastonet;
using Mastonet.Entities;
using Windows.Storage;
using System.Diagnostics;

namespace IceAge.ViewModels;
public class TimelineViewModel : StreamingTimelineViewModel
{
    private const string kFileName = "timeline.json";

    public HomeTimelineFetcher Fetcher { get; }

    public TimelineViewModel(HomeTimelineFetcher fetcher)
    { 
        Fetcher = fetcher;
        Initialize(fetcher, () => ApplicationData.Current.LocalFolder, kFileName);
    }
}
