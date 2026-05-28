using System;
using System.Collections.ObjectModel;

namespace AccredX.ViewModels;

public class ChannelDonutViewModel
{
    public ObservableCollection<TrafficChannel> TrafficChannelsData
    {
        get;
        set;
    }
    public Color[] TrafficColors
    {
        get;
        set;
    }
    public ChannelDonutViewModel()
    {
        TrafficChannelsData = new ObservableCollection<TrafficChannel>() {
                new TrafficChannel("Total Members", 150),
                new TrafficChannel("Club Partners", 70),
                new TrafficChannel("Accreditation Print", 25),
                new TrafficChannel("Users", 20)
            };
        TrafficColors = new Color[] {
                Color.FromArgb("#80cbc4"),
                Color.FromArgb("#bcaaa4"),
                Color.FromArgb("#ffab91"),
                Color.FromArgb("#9fa8da"),
            };
    }
}

public class TrafficChannel
{
    public string ChannelName { get; }
    public double Value { get; }

    public TrafficChannel(string channelName, double value)
    {
        ChannelName = channelName;
        Value = value;
    }
}
