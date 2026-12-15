using System;
using System.Diagnostics;
using System.Threading;

namespace CumulusMX.Stations
{
	/// <summary>
	/// Reads fixed length LOOP/LOOP2 packets from a byte stream, coping with packets that arrive late or in pieces,
	/// and realigning to the start of the next packet if bytes have been lost or added.
	/// </summary>
	/// <param name="available">Returns the number of bytes that can be read without blocking</param>
	/// <param name="read">Reads up to count bytes into the buffer at the offset, returns the number read</param>
	/// <param name="crcOk">Checks the CRC of a complete packet</param>
	/// <param name="cancelled">Returns true if the read should be abandoned</param>
	/// <param name="logWarning">Logs a warning message</param>
	/// <param name="logData">Logs the raw data of each packet</param>
	internal class DavisLoopReader(Func<int> available, Func<byte[], int, int, int> read, Func<byte[], bool> crcOk, Func<bool> cancelled, Action<string> logWarning, Action<byte[]> logData)
	{
		public const int PacketLength = 99;

		// LOOP packets are normally sent every 2 seconds, but the console can be over 2 seconds late sending one
		public const int DefaultTimeoutMs = 6000;

		private const int MaxRealigns = 3;

		public enum Result
		{
			/// <summary>The packet is valid</summary>
			Good,
			/// <summary>A complete packet was not received in time</summary>
			TimedOut,
			/// <summary>The packet has the correct header but is corrupt, the stream still appears to be aligned</summary>
			CrcError,
			/// <summary>The data is not a packet of the expected type, and the stream could not be realigned</summary>
			Invalid,
			/// <summary>The read was abandoned</summary>
			Cancelled
		}

		/// <summary>
		/// Reads the next packet
		/// </summary>
		/// <param name="packetType">Expected packet type: 0 = LOOP, 1 = LOOP2</param>
		/// <param name="packet">The packet, only valid if the result is Good</param>
		/// <param name="timeoutMs">Time to wait for a packet to be completed</param>
		public Result ReadPacket(byte packetType, out byte[] packet, int timeoutMs = DefaultTimeoutMs)
		{
			packet = new byte[PacketLength];
			var count = 0;

			for (var realigns = 0; ; realigns++)
			{
				// Keep adding to what we already have until the packet is complete, never discard a partial packet
				var timer = Stopwatch.StartNew();
				while (count < PacketLength)
				{
					if (cancelled())
					{
						return Result.Cancelled;
					}

					var ready = available();
					if (ready > 0)
					{
						count += read(packet, count, Math.Min(ready, PacketLength - count));
					}
					else if (timer.ElapsedMilliseconds >= timeoutMs)
					{
						logWarning($"Timed out waiting for data, expected {PacketLength} bytes, received = {count}");
						return Result.TimedOut;
					}
					else
					{
						Thread.Sleep(10);
					}
				}

				logData(packet);

				var headerOk = StartsWithLoo(packet, 0) && packet[4] == packetType;

				if (headerOk && crcOk(packet))
				{
					return Result.Good;
				}

				// Look for the start of another packet in the data
				var start = 1;
				while (start < PacketLength && !StartsWithLoo(packet, start))
				{
					start++;
				}

				if (start == PacketLength || realigns == MaxRealigns)
				{
					return headerOk ? Result.CrcError : Result.Invalid;
				}

				logWarning($"Invalid packet, discarding {start} bytes to realign with the next packet");
				count = PacketLength - start;
				Array.Copy(packet, start, packet, 0, count);
			}
		}

		/// <summary>
		/// Discards input until nothing has been received for the quiet period
		/// </summary>
		/// <returns>The number of bytes discarded</returns>
		public int DiscardUntilQuiet(int quietMs = 200, int maxMs = 2000)
		{
			var buffer = new byte[PacketLength];
			var discarded = 0;
			var total = Stopwatch.StartNew();
			var quiet = Stopwatch.StartNew();

			while (quiet.ElapsedMilliseconds < quietMs && total.ElapsedMilliseconds < maxMs && !cancelled())
			{
				var ready = available();
				if (ready > 0)
				{
					discarded += read(buffer, 0, Math.Min(ready, buffer.Length));
					quiet.Restart();
				}
				else
				{
					Thread.Sleep(10);
				}
			}

			return discarded;
		}

		// Matches "LOO" at the position, or as much of it as there is before the end of the data
		private static bool StartsWithLoo(byte[] data, int position)
		{
			return data[position] == 'L' &&
				(position + 1 >= data.Length || data[position + 1] == 'O') &&
				(position + 2 >= data.Length || data[position + 2] == 'O');
		}
	}
}
