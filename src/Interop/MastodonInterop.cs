using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Mastonet;
using Mastonet.Entities;

namespace IceAge.Interop;
public class MastodonInterop
{
    public HttpClient HttpClient { get; }
    
    public MastodonClient MastodonClient { get; set; }
    public ObservableCollection<string> FollowedAccounts { get; private set; }

    public MastodonInterop()
    {
        HttpClient = new HttpClient();
    }

    public async void RefreshCurrentFollowers()
    {
        if (MastodonClient != null)
        {
            var currentUser = await MastodonClient.GetCurrentUser();
            var following = await MastodonClient.GetAccountFollowing(currentUser.Id);
            FollowedAccounts = new ObservableCollection<string>(following.Select(a => a.Id));
        }
    }
}
