using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IceAge.TimelineFetcher;
using Windows.Storage;

namespace IceAge.ViewModels;
public class LocalViewModel : StreamingTimelineViewModel
{
    private const string kFileName = "local.json";

    public LocalTimelineFetcher Fetcher { get; }

    public LocalViewModel(LocalTimelineFetcher fetcher)
    {
        Fetcher = fetcher;
        Initialize(fetcher, () => ApplicationData.Current.LocalFolder, kFileName);
    }
}
