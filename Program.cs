// See https://aka.ms/new-console-template for more information
using WakeOnLan.Helpers;

const string nasMacAddress = "6c:bf:b5:02:9d:77";

var success = await WakeOnLanHelper.SendWakeOnLanAsync(nasMacAddress);

Console.WriteLine(success
    ? "Wake-on-LAN packet sent successfully."
    : "Failed to send Wake-on-LAN packet.");