using System;
using System.Diagnostics;
using IceAge.TimelineFetcher;
using Mastonet;
using Windows.Storage;

namespace IceAge.ViewModels;
public abstract class StreamingTimelineViewModel
{
    private TimelineFetcherBase _fetcher;

    protected void Initialize(TimelineFetcherBase fetcher, Func<StorageFolder> getCacheFolder, string fileName)
    {
        _fetcher = fetcher;
        fetcher.Streaming.OnUpdate += Streaming_OnUpdateAsync;
        fetcher.CacheFile = getCacheFolder().CreateFileAsync(fileName, CreationCollisionOption.OpenIfExists).AsTask();
    }

    private async void Streaming_OnUpdateAsync(object sender, StreamUpdateEventArgs e)
    {
        try
        {
            await _fetcher.InsertAsync(0, e.Status);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error updating timeline: {ex.Message}");
        }
    }
}
