using System.Net;
using System.Net.Sockets;

namespace WakeOnLan.Helpers
{
    public static class WakeOnLanHelper
    {
        /// <summary>
        /// Sends a Wake-on-LAN magic packet to the given MAC address (async).
        /// </summary>
        /// <param name="macAddress">MAC address (any common format, e.g. "00:11:22:33:44:55" or "001122334455").</param>
        /// <param name="broadcastAddress">Broadcast address to send to (defaults to 255.255.255.255).</param>
        /// <param name="port">UDP port to send to (defaults to 9).</param>
        public static async Task<bool> SendWakeOnLanAsync(string macAddress, string broadcastAddress = "255.255.255.255", int port = 9)
        {
            if (string.IsNullOrWhiteSpace(macAddress)) throw new ArgumentNullException(nameof(macAddress));

            var mac = ParseMac(macAddress);
            var packet = BuildMagicPacket(mac);

            using var client = new UdpClient();
            client.EnableBroadcast = true;

            var endpoint = new IPEndPoint(IPAddress.Parse(broadcastAddress), port);
            var result = await client.SendAsync(packet, packet.Length, endpoint).ConfigureAwait(false);

            return result == packet.Length;
        }

        private static byte[] ParseMac(string mac)
        {
            // Keep only hex digits
            var cleaned = new string(mac.Where(char.IsLetterOrDigit).ToArray());
            if (cleaned.Length != 12) throw new FormatException("MAC address must contain 12 hexadecimal digits.");

            var bytes = new byte[6];
            for (int i = 0; i < 6; i++)
            {
                bytes[i] = Convert.ToByte(cleaned.Substring(i * 2, 2), 16);
            }

            return bytes;
        }

        private static byte[] BuildMagicPacket(byte[] macBytes)
        {
            if (macBytes == null || macBytes.Length != 6) throw new ArgumentException("MAC must be 6 bytes.", nameof(macBytes));

            var packet = new byte[6 + 16 * 6];
            // 6 bytes of 0xFF
            for (int i = 0; i < 6; i++)
            {
                packet[i] = 0xFF;
            }

            // 16 repetitions of the MAC
            for (int i = 0; i < 16; i++)
            {
                Buffer.BlockCopy(macBytes, 0, packet, 6 + i * 6, 6);
            }

            return packet;
        }
    }
}