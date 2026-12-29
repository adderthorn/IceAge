using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IceAge.TimelineFetcher;
using Mastonet;
using Windows.Storage;

namespace IceAge.ViewModels;
public class FederatedViewModel : StreamingTimelineViewModel
{
    private const string kFileName = "federated.json";

    public FederatedTimelineFetcher Fetcher { get; }

    public FederatedViewModel(FederatedTimelineFetcher fetcher)
    {
        Fetcher = fetcher;
        Initialize(fetcher, () => ApplicationData.Current.LocalCacheFolder, kFileName);
    }
}
