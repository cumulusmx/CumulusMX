using System;
using System.Collections.Generic;
using System.Text;

namespace CumulusMX
{
	public sealed class RainCounterAccumulator(double maxDelta)
	{
		public double RainCounter { get; set; }
		public double? LastTotalRainfall { get; private set; }

		// Tune this for your station resolution (e.g., 0.2 mm per tip)
		public double MaxPlausibleDelta { get; set; } = maxDelta;

		/// <summary>
		/// Process an absolute rainfall total reported by the station (e.g. a Davis annual total).
		/// The first reading after start-up, or after an increment has been applied, only sets the baseline.
		/// </summary>
		public void ProcessReading(double totalRainfall)
		{
			if (LastTotalRainfall is not null)
			{
				double delta = totalRainfall - LastTotalRainfall.Value;

				if (delta >= 0 && delta <= MaxPlausibleDelta)
				{
					RainCounter += delta;
				}
				else
				{
					var format = Program.cumulus.RainFormat;
					if (delta < 0)
					{
						Program.cumulus.LogMessage($"Rain Counter: station total has decreased (reset?), re-basing. Previous={LastTotalRainfall.Value.ToString(format)}, New={totalRainfall.ToString(format)}");
					}
					else
					{
						Program.cumulus.LogWarningMessage($"Rain Counter has jumped by {delta.ToString(format)}. Previous={LastTotalRainfall.Value.ToString(format)}, New={totalRainfall.ToString(format)}, Limit={MaxPlausibleDelta:F2}");
					}
				}
			}

			LastTotalRainfall = totalRainfall;
		}

		/// <summary>
		/// Add a rainfall increment (e.g. the rain from an archive record or a per-observation amount).
		/// The station's absolute total is unknown here, so the next call to ProcessReading will re-establish the baseline.
		/// </summary>
		public void AddIncrement(double increment)
		{
			if (increment > 0)
			{
				RainCounter += increment;
			}
			else if (increment < 0)
			{
				Program.cumulus.LogWarningMessage($"Rain Counter: ignoring negative rainfall increment {increment.ToString(Program.cumulus.RainFormat)}");
			}

			LastTotalRainfall = null;
		}
	}
}
