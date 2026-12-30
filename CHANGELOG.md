# Changelog

All notable changes to this project will be documented in this file.

Additional notes are available on the [forum release thread](https://cumulus.hosiene.co.uk/viewtopic.php?t=24075)

This file is formatted as [markdown](https://www.markdownguide.org/), any decent editor should display it correctly formatted.<br>
Alternatively view it [online on GitHub](https://github.com/cumulusmx/CumulusMX/blob/main/CHANGELOG.md)

---
---

## [5.3.4 \[b5035\] - 2026-12-??][44]

### Security

- Anyone who could reach the Cumulus MX interface could read any file on its computer that Cumulus MX can read, including `Cumulus.ini` and `UniqueId.txt`, without the settings login. **All users should upgrade**, and if your interface can be reached from the internet, change the passwords you have entered in Cumulus MX

### Fixed

- Small fix Heat Index calculation - affects the extremes by 1C
- Fix 24h temp used in SLP calculations
- Adds Storm Rain decoding to the Davis Cloud Station current data
- Ecowitt HTTP API station hanging at start-up during SD card catch-up, when the last record in one log file and the first record in the next fall in the same logging interval
- Ecowitt HTTP API station SD card catch-up now skips a log file it cannot read and processes the others, and no longer retries forever if a file has a malformed header

---

## [5.3.3 \[b5034\] - 2026-12-15][43]

### Security

- The PHP upload script `upload.php` has been hardened. **All users of PHP uploads should replace the copy on their web server with the new version** (remember to set your secret again)
	- A failed signature check no longer returns the expected signature, which could have been used to upload any file without knowing the secret
	- No files or folders are created until the request has been authenticated
	- Fixed ways of escaping the script folder using `..` paths, absolute paths, and folders with a similar name to the script folder
	- Signatures are now compared in constant time
	- Uploaded data is limited to 10 MB, both as received and after decompression
	- Server-side script and config files (.php, .phtml, .phar, .htaccess, .user.ini etc) can no longer be uploaded. If you upload your own PHP files via Extra Files, set `$blockScripts = false` in upload.php - at your own risk
	- Debug output is only shown for authenticated requests, responses are sent as plain text, and new folders are created with 0755 permissions

### Changed

- The Neverin upload protocol has been updated to differentiate between sensors that provide a percentage value (Ecowitt), and an index 0-15 (Davis)
- PHP uploads now require the upload script to confirm the file was written, a HTTP 200 response alone is no longer treated as success
- `upload.php` now writes files atomically, so web visitors no longer see empty or partially written files, and uploads to the same file are serialised

### Fixed

- Davis VP2 (serial/USB and IP loggers): a LOOP packet that arrives late or in pieces no longer puts Cumulus MX out of sync with the console, or causes unnecessary reconnects
- Davis VP2 (serial/USB loggers): the console clock would have been read as 1963 from the year 2028 onwards
- Fix MX log file size and defaults from CumulusMX.runtimeconfig.json
- `upload.php`: appending graph data no longer fails when a data series is new, or the first series is empty, and multi-line JSON files are read correctly
- `upload.php`: writing an empty file is no longer reported as a failure

---

## [5.3.2 \[b5033\] - 2026-12-08][42]

### Fixed

- Fix for multiple Davis WLL devices on the same network as CumulusMX
- Fix for multiple ISS suites connected to a single Davis WLL
- Numerous record type web tags that could return values like 9999 or -9999, now return the null value "-"
- Fix reading the Station Pressure offset from Cumulus.ini

---

## [5.3.1 \[b5032\] - 2026-12-05][41]

### Fixed

- Davis VP2 rainfall jump after catch-up introduced in v5.3.0
- The web tags AllYearsXXXX logging an error in MXdiags if insufficient data is found to create a result
- Fixed some DST transition issues when prepopulating data from the logs at start-up, and Davis VP2 catch-up over the transition off DST
- PHP uploads of extra sensor graph data files (extra temp/hum/dew point, soil temp/moisture/EC, leaf wetness, user temp, CO₂, laser depth) failing with "No valid JSON data" errors when all the series for that graph are hidden on the web site. These files are now skipped instead of uploading empty data
- Fixed in Neverin: the leaf wetness format, the soil moisture unit index (off by one sensor), the lightning distance conversion, the extra humidity's culture
- Fixed in WOW-BE: the soil moisture unit index (off by one sensor)

---

## [5.3.0 \[b5031\] - 2026-11-30][40]

### New

- Adds two new web tags:
	 `<#DaylightState>` - returns: 0 = Daylight, 1 = Dawn or Dusk, 2 = Night
	 `<#IsMoonUp>` - returns: 0 = Below horizon, 1 = Above horizon

- Adds support for Third Party uploads to the Neverin service

### Changed

- Removed Third Party uploads to the Met Office WOW service (WOW-BE uploads are unaffected)
- MQTT templates can now optionally have a full path to the template files
- Improvements to the wind direction chart plots
- Battery Low alarms now include a list of the device(s) currently reporting a low battery - from the main station and any extra sensor stations - in the log, email, and Bluesky alarm messages
	- The `<#LowBatteryList>` web tag now also includes devices from extra sensor stations
	- Low battery devices are now reported for Ecowitt HTTP (custom server), Ambient HTTP, Tempest, WMR100, and WMR928 stations
	- The Battery Low alarm is now set/cleared using the combined low battery list from all stations, so one station no longer clears an alarm raised by another

### Fixed

- Ecowitt Cloud station always cleared the Battery Low alarm immediately after setting it
- Ecowitt TCP API station live data battery checks cleared Battery Low alarms raised from the sensor info battery data
- Davis VP2 transmitter low battery states were not being added to the low battery list
- Davis WLL with a data logger key was clearing the low battery list on every current data update
- Moon rise/set times when there is no rise/set/both events during the day
- Fix a bug in Davis WLL handling that queues listeners on the UDP port when broadcasts stop being received
- RecentRain, MonthRainfall, MonthAvgTotalWindRun web tags unit conversion

### Package Updates

None

---

## [5.2.2 \[b5029\] - 2026-11-22][39]

### Fixed

- PurpleAir polling time and allowed timeout
- Tempest station sea level pressure

### Package Updates

- MailKit
- Microsoft.Win32.SystemEvents
- MySqlConnector
- NLog.Extensions.Logging
- SSH.NET
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [5.2.1 \[b5027\] - 2026-11-17][38]

### New

- Adds Solar Noon to the BlueSky variable posting time options

### Changed

Nothing

### Fixed

- "Extra Sensor" Solar and UV handling for the following stations: HTTP WUnderground, Tempest, WMR1000, WMR2000
- Saving/reading Custom HTTP uploads JSON state
- Custom HTTP rollover entries 2-10 being added to the Custom Minutes list
- JSON Extra station MQTT credentials (username/password) were not being encrypted in Cumulus.ini
- IMet station windchill always in Celsius rather than user units
- Error in IMet station snow 24h at rollover
- WMR200 catch-up wind run is 3.6 times too large
- WS2300 resets the 9 am values at the first record, whatever the hour
- Fix an error in the Cumulus MX calcutes ET for Davis VP2 station catch-up
- Fix Davis VP2 still using the console clock difference from before the clock reset
- Minor fix in `upload.php` for returned error codes
- The graph file `snow24hdata.json` being empty
- WOW-BE was only uploading the pressure to 1dp of inHg
- Changes to Purple Air polling to avoid clashes with its uploads
- Fix Tempest station pressure calibration not being carried into MSLP calculation

### Package Updates

None

---

## [5.2.0 \[b5026\] - 2026-11-02][37]

### New

- New web tags for average annual values
	- `<#AllYearsTempAvg>` `<#AllYearsRainfallAvg>` `<#AllYearsWindRunAvg>` `<#AllYearsSunshineAvg>`** `<#AllYearsTotalETAvg>` `<#AllYearsTotalChillHoursAvg>`<br>
	`<#AllYearsDryDaysAvg>` `<#AllYearsWetDaysAvg>`<br><br>
	** Note: `<#AllYearsSunshineAvg>` assumes you have had sunshine hours being recorded for your whole history. If this is not the case add a parameter to specify the first **FULL YEAR** of your history that contains solar data `startyear=YYYY`
	- Accept a parameter of `mindays=nnn`, which defines the minimum number of days in a year for it to be included in the averaging. This defaults to 360 days
	- Some diagnostics that give an indication how the averages were arrived at can be displayed by adding the web tag parameter `diags`
- New web tag for solar noon time `<#solarnoon>`
- New web tag for current absolute humidity `<#AbsHum>` which returns the total water content in g/m³
- New simple reports of various weather variables summarised by month and year from your day file.
	- Accessed from Reports -> Simple Reports
	- They default to HTML table format, but you have the option of plain text output

### Changed

- The Extra Web Files functionality has had an overhaul:
	- The settings page is now an Alpaca form with a changed layout. This means that the available settings change to reflect the capabilities of other settings
	- In addition to real-time/interval/eod periods, you can now perform Extra Web File copies/uploads at custom intervals, and perform them at scheduled times
- Web tag parameters which are effectively boolean (accept a "y" or "n" value) can now have the value omitted to default to "y"
	- For example, previously you had to use the parameter `rc=y` to remove commas, now simply adding the parameter `rc` has the same effect
	- The old behaviour of the full key=value format will still continue to function
	- The current parameters to use y/n are: `rc, tc, tcstr, diags, showdate, dateonly`
- Change to how rainfall is handled. CMX now uses a monotonically increasing rainfall counter. This simplifies many things!
- Adds the high rain rate for today to Todays Rain Editor
- Reduced the number of supported runtime environments
- Upload.php has been updated to avoid issues when the brotli package is not available, and compression probing issues
- Moon image updates:
	- If Moon image Copy is enabled, and Upload is Disabled, then the image is now created directly in the copy destination, rather than being created in the /web folder and later copied to the copy destination
	- Updated the base Moon image to a less contrasty version that is better centered on the mean libration position
	- Added a new option to create the Moon image correctly orientated to your local horizon. If this option is enabled, then the Moon image is updated every 30 minutes rather than hourly
	- Softened the transition of the terminator slightly
- The Dashboard Gauges page now attempts to set the locale to the same language as MX is running

### Fixed

- Tempest station not updating the Station and Altimeter pressures during live running
- Ecowitt Soil EC Temperatures not being converted to user units
- The dashboard Extra Sensors page failing to hide the Humidity block when no sensors are enabled
- Fix Cumulus.ini being rewritten at every restart
- Fix calculated wind speed average when the clocks go forward
- Allow for null values in all WLL broadcast fields
- Fix local copy of Moon image if uploads are disabled
- A PHP upload compression test being performed at start-up when uploads are not enabled
- Davis VP2 clock check was still using a 30 secs threshold during normal running

### Package Updates

- FluentFTP
- MailKit
- Microsoft.Win32.SystemEvents
- NLog
- NLog.Extensions.Logging
- SixLabors.ImageSharp
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [5.1.6 \[b5016\] - 2026-09-17][36]

### New

 - Adds support for the latest European Environment Agency - European Air Quality Index (EEA - EAQI)
	- Note this is for pm2.5 and pm10 only, and should really use a 1-hour average PM value. This 1-hour average is only available from the AirLink

### Changed

- The Alternative Interface has been updated to the latest version
- The upload.php script has been updated to avoid future deprecation issues
- Third Party Custom HTTP uploads have had a make-over
	- All can now be configured for both GET or POST
	- The Custom Seconds and Custom Minutes can now have the interval defined per upload
- The Davis VP2 console allowed clock drift reduced from 30 to 15 seconds
- Optimise the loading of Ecowitt SD card files during catch-up
- Add delay in Linux service installer before performing systemctl reload

### Fixed

- Missing PM10 values on the charts for some AQ sensor types
- FTP Exception on connection failure
- Startup PING hanging up the application
- Davis VP2 catch-up will no longer process archive records that are timestamped later than the current time
- HTTP Files direct download to upload of files via FTP
- Fix Davis VP2 THSW index == 255 when reception is lost

### Package Updates

- BouncyCastle.Cryptography
- FluentFTP
- Microsoft.Win32.SystemEvents
- MySqlConnector
- SQLitePCLRaw.bundle_e_sqlite3
- SSH.NET
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [5.1.5 \[b5012\] - 2026-07-22][35]

### New

- Adds translations for the lightning fields on the Extra Sensors page
- A new web tag to provide the WBGT exposure level 1-5 `<#WBGTlevel>`, the tag takes an optional parameter `cat=N` (where N = 0 to 3) - invalid cat=N returns 0
	- The "cat" parameter specifies which category scale to use for the exposure level (see below), it defaults to "cat=0"
	- Categories 1-3 correspond to the US National Weather Service
	- Category 0 is user defined. The user defined range must be specified in Celsius
	- Category 0 default values are based on ACGIH TLV action limits for an unacclimatized person

	| Level | Cat 0 (°C) | Cat 1 (°F) | Cat 2 (°F) | Cat 3 (°F) | Threat Level | Flag   |
	|:-----:|:----------:|:----------:|:----------:|:----------:|:-------------|:-------|
	|   1   |   < 25.0   |   < 76.1   |   < 79.8   |   < 82.0   | Low          | White  |
	|   2   |     25.0   |     76.1   |     79.8   |     82.0   | Moderate     | Green  |
	|   3   |     28.0   |     81.0   |     84.6   |     87.0   | High         | Yellow |
	|   4   |     30.0   |     84.2   |     87.7   |     90.0   | Very High    | Red    |
	|   5   |  >= 32.5   |  >= 86.2   |  >= 89.8   |  >= 92.0   | Extreme      | Black  |

- Adds 'Rain Since Midnight' to 'Today's Rain Editor'

### Changed

- The daily Cumulus upgrade check now only issues a warning message when the alarm is triggered rather than every time the check is performed and a new version is found
- The Cumulus forecast now uses the average wind direction for the last hour rather than the last 10 minutes
- The Cumulus calculated sea level pressure now uses the average temperature for the last 12 hours:
	```
	>(10_min_average_12h_ago + current_10_min_average) / 2
	```

- Comments are now allowed in JSON Station input JSON
- Improved some error logging messages in `upload.php`

### Fixed

- Soil moisture units now set per sensor per station
- Davis Cloud Station saving soil temperature values as soil moisture!
- Fix occasional "System.objectDisposedException" during real-time FTP operations
- Re-fix the `<#daylength>` and `<#daylightlength>` tag outputs when the value is 24 hours
- Yesterdays high BGT/WBGT values not being written to the yesterday.ini
- Fix `<#WbgtH> <#TWbgtH>` web tags not actually being implemented!
- PM 10 data not showing on the Dashboard charts when data is ingested via the JSON station
- Fix error in Ecowitt HTTP station parsing firmware version for OEM stations that do not send the data
- Fix error message if the PHP secret is left blank. A new GUID value is now correctly applied

### Package Updates

- FluentFTP
- MailKit
- Microsoft.Win32.SystemEvents
- MQTTnet
- MySqlConnector
- NLog
- NLog.Extension.Logging
- SQLitePCLRaw.bundle_e_sqlite3
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [5.1.4 \[b5011\] - 2026-06-10][34]

### New

- Add web tag for the Cumulus dashboard/web socket port - `<#CumulusPort>`
- Adds a new station option for Cumulus calculates WBGT
	You can use this if say you have a BGT value from your extra sensors, but want to use the outdoor temperature/humidity from your main station

### Changed

- The dashboard web socket connections are now protocol independent
- Dashboard BGT/WBGT values moved from the Extra Sensors page to the Now page

### Fixed

- The new web tag `<#EcowittRssi>` that currently supports the Ecowitt HTTP API station
- Error decoding Windy error responses
- Fix inconsistent error responses from wl.com causing an exception
- Fix reversion error in FTP Watchdog where the test file was being created in the root FTP folder
- The station forecast string being blanked periodically
- Fix system uptime comparison against the Cumulus Max system uptime for start-up delay
- Fix storing Davis WLL soil moisture tx ids in place of leaf wetness ids in Cumulus.ini

---

## [5.1.3 \[b5010\] - 2026-05-26][33]

Version 5.1.3 also addresses some issues identified in the withdrawn 5.1.2 release

- Davis stations not starting correctly if "Use data logger" is disabled, or WeatherLink.com credentials missing


### New

- Adds a new web tag `<#EcowittRssi>` that currently supports the Ecowitt HTTP API station. It lists the RSSI value for each sensor - if available<br>
	Like the `<#EcowittReception>` web tag it supports a `format=xxx` parameter which affects the output, valid values are "text" or "json". The default is a text string

### Changed

- Softer start to Cumulus calculates average wind speed when number of samples < 10

### Fixed

- Ecowitt HTTP API station reception stats, WH40 was being reported as WH25
- Fix BGT/WBGT today/yesterday web tags
- Non-present WBGT values being written to the dayfile as -999
- Race condition in RealTimeFtpWatchDog and a System.ObjectDisposed Exception after the first disconnect/reconnect
- Fixes Davis VP2/Vue stations not starting and hanging MX if either: Use data logger = disabled, or Today.ini missing (e.g. first clean run of MX)
- JSON station set soil moisture units per sensor as received units

### Package Updates

- Microsoft.Win32.SystemEvents
- NLog
- NLog.Extensions.Logging
- SQLitePCLRaw.bundle_e_sqlite3
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## 5.1.2 [b5009] - 2026-05-25

Withdrawn

---

## [5.1.1 \[b5008\] - 2026-05-17][32]

### New

- Add Locale Strings for the dashboard Today/Yesterday & Records pages
	- The same strings are applied to many chart data series names

### Changed

- Add Ecowitt HTTP API Station to `<#EcowittReception>` web tag


### Fixed

- Spurious "y_temp" after Humidex values in charts tooltips
- Spelling errors of "minimum" in three historic temperature data series
- Updating MySQL when editing monthly log file entries
- Main station not starting correctly when using Ecowitt Cloud station for Extra Sensors
- Add missing rollover processing for BGT/WBGT high values
- Add BGT/WBGT to all time record detection
- Add new web tags for BGT/WBGT all-time record set<br>
	`<#HighBgtRecordSet>` `<#HighWbgtRecordSet>`
- Fix web tags `<#SoilEc6>` and `<#SoilEc15>` returning soil moisture values
- Ecowitt Soil EC values not being read from SD card files during catch-up
- Fix web tags `<#AirQuality10Idx[1-4]>` returning the PM2.5 Index
- Occasional - ERROR Minimum data set of pressure, temperature, and wind is not available - at startup of Ecowitt HTTP API station
- Fix the available languages detection picking up files in /locales/dashboard without a .json suffix
- Failed MySQL commands with embedded control characters failing to display on the Purge MySQL page

---

## [5.1.0 \[b5006\] - 2026-05-07][31]

### Important Notes


- **MySQL Users:** Because the dayfile has some extra fields, you must update your MySQL table for this release. Use the Update Table feature in Cumulus MySQL Settings
- **PHP Upload:** There is an important update to the `upload.php` script


### New

- High records added for BGT and WBGT values
	- Updated dashboard records displays
	- Updated records editors
	- Add to Locale Strings and Display Options
	- Data file editors amended
	- Day file now has four extra fields to store these values and their times
	- MySQL update dayfile table for the new BGT and WBGT high values and times columns
	```
	HighBgt decimal(5,1)
	THighBgt varchar(5)
	HighWbgt decimal (5,1)
	THighWbgt varchar(5)
	```
	- File header files updated
	- Dashboard and default web site Historic charts updated
	- New web tags<br>
	`<#BgtTH>` `<#TBgtTH>`<br>
	`<#BgtYH>` `<#TBgtYH>`<br>
	`<#BgtH>` `<#TBgtH>`<br>
	`<#MonthBgtH>` `<#MonthBgtHT>` `<#MonthBgtHD>`<br>
	`<#YearBgtH>` `<#YearBgtHT>`<br>
	`<#ByMonthBgtH>` `<#ByMonthBgtHT>`<br>
	`<#WbgtTH>` `<#TWbgtTH>`<br>
	`<#WbgtYH>` `<#TWbgtYH>`<br>
	`<#WbgtH>` `<#TWbgtH>`<br>
	`<#MonthWbgtH>` `<#MonthWbgtHT>` `<#MonthWbgtHD>`<br>
	`<#YearWbgtH>` `<#YearWbgtHT>`<br>
	`<#ByMonthWbgtH>` `<#ByMonthWbgtHT>`
- Adds support for Soil Electrical Conductivity to Ecowitt Local HTTP API station, Ecowitt.net cloud station, and Ecowitt HTTP Station
	- Also supported on the following Extra Sensor stations: Ecowitt Cloud and Ecowitt HTTP Station
	- Sixteen new web tags
	`<#SoilEC[1-16]>`
	- Values 1-16 appended to the extra log file
	- Extra log file header updated
	- Add to Locale Strings and Display Options
	- New graph data file - `soilecdata.json`
	- Added to Dashboard Recent, Select-a-Period and Recent Select-a-Chart charts
	- Added to default web site recent charts
- Adds support for the WS3900/WN1800 console built-in CO₂ readings to the Ecowitt HTTP Station

### Changed

- The path setting for the MXdiags folder has been moved to *Program Setting > Path Options*, and stored in the Cumulus.ini file so it will persist across upgrades
- New version of CreateMissing (v3.1.0) to add BGT/WBGT support
- Updated versions of `ImportCumulusFile.php` and `ImportCumulusFile.py`
- Additions to the Interval Data Viewer
	- Extra Temperature 11-16
	- Extra Humidity 11-16
	- Extra Dew Point 11-16
	- Air Quality PM10 values
	- Laser Distance 1-4
	- Soil EC 1-16
	- Current Snowfall in 24 hours value
- FTP logging. To match the main MXdiags log files, the latest Realtime and Interval logs are now always called `ftp-realtime.log` and `ftp-interval.log`. Rolled over logs will have a date/time appended

### Fixed

- Issue with `upload.php` that allowed incrementally appended JSON files to grow without trimming old data
- Fix the standard web file websitedata.json being created in the root folder with a filename prefix of "web". Missed in v5.0.1
- Forecast issues introduced in v5.0.1:
	- Davis station no longer storing the station forecast when primary source is Cumulus or forecast.txt
	- Cumulus forecast and forecast number not being stored if the forecast source was other than Cumulus
	- Forecast string could be uninitialised if the associated web tags were call at start-up and before MX had processed the first forecast event
- Snow hour not saving in Station Settings
- JSON Station MQTT connection reconfigured
	- The on start-up the station now attempts to make the server connection indefinitely
	- Refactored the reconnection on connection loss for better execution and logging
- JSON Station add missing handling of "airquality" PM 10 values
- JSON Station fix error in BGT temperature if no "temperature" object in message
- Fix default web site Humidity Trends charts error
- Fix Simulator crash during write of monthly log file in initial day reset on catch-up
- Missing Air Quality block from the dashboard Extra Sensors page
- Extra Sensors using Ecowitt Cloud Station was not updating Solar & UV-I values
- Fixes multiple web cam URL support
	- Adds the `camera` parameter to the `<#webcam>` and `<#webcamurl>` web tags, if omitted it defaults to "1" the first defined camera
	- Eg `<#webcamurl camera=2>`
- Davis Cloud station error on decoding VP2/Vue originated current data, it also adds the Davis forecast decoding to this model
- Enabling a Purple Air AQ sensor now automatically enables the extra sensor to use AQ feature
- Fix monthly log editor MySQL updates
- Fix exception handling Davis v2 API error responses
- Davis WLL stations now check the subscription level before fetching health data
- Locally created `snow24hdata.json` files were misnamed snow24data.json

### Package Updates

- FluentFTP
- MailKit
- Microsoft.Win32.SystemEvents
- NLog
- System.CodeDom
- System.IO.Ports
- System.Serviceprocess.ServiceController

---

## [5.0.1 \[b5002\] - 2026-04-03][30]

### New

- Adds support for supply external forecast text via a file `forecast.txt` in the root folder
- Adds a new web tag `<#IsDST>` which indicates if the current date/time is in daylight saving time (=1) or not (=0)

### Changed

- Some third party uploads switched from HTTP to HTTPS - AWEKAS, PWS, WindGuru
- The charts in the dashboard and default web site now display tooltip numbers in the station locale format
- Improvements to Chart accessibility on the Dashboard

### Fixed

- Davis WLL Soil/Leaf transmitter exception when receive status = null
- Davis weatherlink.com API fix null wind direction in current data
- Fix numerous issues with the 9am daily rollover when using the 'use 10am in DST' option
- Limit Windy station type field to 100 characters for v2 API
- Fix Windy uploads for locales that do not use colon time separators
- Fix `<#RecentPressure>` web tag - not using UnixTime
- Fix various web tags (eg `<#YearTempAvg>`) erroring when no dayfile entries exist to the period requested
- Chart.js charts not plotting if the Cumulus is running under the Invariant Culture locale - now defaults to en-US for the charts
- Local copies of chart data and realtimegauges.txt files not saving in correct location - going into application root folder with a prefix of "web" to the filename
- Fix web tag `<#ByMonthWindH>` which was using the gust decimals setting

---

## [5.0.0 \[b5001\] - 2026-03-25][29]

### Important Notes

- First build using Visual Studio 2026, and transitioning to .NET 10.0
- The initial log conversion may take some time depending on the host computer. It is recommended to perform the initial run in a console so you can see the progress and any errors
- **Required changes to Ambient Extra Sensor Stations:** If you use an Ambient station as an Extra Sensors station, then after upgrading to this release you MUST check which sensors are enabled in the extra station configuration
- **Required updated for MySQL users:** If you use the standard MySQL uploads, then there are two additional columns in the Monthly table. Please run the table updater in the MySQL settings when you first run this release
- **Required update for existing Windy.com upload users:** This version of MX switches to using the new Windy v2 API, this API requires you to enter the full Station ID in the Windy Settings
- **Check required settings for Extra Sensor Users:** Check if Solar and UV are enabled in the Extra Sensor settings. A bug in previous versions of Cumulus MX meant the main station values were always used even if these options were enabled.
	The bug has been fixed, and if you do not want to use Solar/UV from the extra station, you MUST now disable these options


***IMPORTANT: This release requires .NET 10.0 to run, and WILL alter your log file structures***

### New

- The path for the MXdiags files can now be specified in the CumulusMX.runtimeconfig.json file
- The paths for the data, backup, and reports folders can now be defined in Program Settings
- Custom Rollover MySQL commands now have the option to control being run during catch-up or not
- Adds LASER depth to the Dashboard Recent Charts, Recent Select-a-Chart, and Select-a-Period
- Adds LASER depth to the default web site Trends and Select-a-graph charts
- New .NET 10 versions of ExportToMySQL and CreateMissing (v3) compatible with MX v5.0 log file formats
- New script `/MXutils/windows/CreateFirewallRules.ps1` for creating the required Windows firewall rules
- Add an exponential backoff to failed Email sends (up to 5.6 hours)
- New web tags `<#snowunit>`, `<#CapacitorV>`
- Adds a new Data Logs editor for the Recent Data from the SQLite database
- New option in Extra Sensor Settings under Laser Sensor Options to reset the current snow depth value being used for snowfall accumulation to the current laser depth value. This is used when there has been a large spurious change in the laser depth measurement for any reason. This does not affect the current snow depth measurement
- New Option in Extra Sensor Settings under Laser Sensor Options to specify if a laser is being used as a snow sensor
- Added ImportCumulusFile PHP script to `/MXutils` folder
- New Python script to upload monthly log files and the day file to MySQL - `/MXutils/ImportCumulusFile.py`
- Adds logging of debug snow data via the Program Settings > Logging Options - Logs to `/MXdiags/debug_snowLog[sensornumber].txt`
- Ecowitt HTTP Custom Server auto-configuration for main and extra stations now tries the HTTP Local API to access the station in addition to the TCP API
- Add support for BGT and WBGT to Ecowitt HTTP Local API, HTTP (Ecowitt), and the JSON stations
	- New web tags `<#BlackGlobeTemp>` and `<#WetBulbGlobeTemp>`
	- Two new fields added to the monthly log files and the monthly MySQL table to support these new measurements
	- MySQL fields
	```
	BlackGlobeTemp decimal(4,1)
	WetBulbGlobeTemp decimal(4,1)
	```
- Add support for Ecowitt WH52 EC Soil Moisture Sensors to the Ecowitt HTTP Local API and HTTP (Ecowitt) stations - soil moisture and temperature readings only for now
- Fix ecowitt.net historic data download of PM measurements
- New snow depth filtering mechanism implemented. This is a three-stage filter...
	- **Stage 1** applies a median filter to the raw values - you can specify the length of time in minutes for the median values. This is good for filtering out sudden spikes.
	- **Stage 2** applies a clip to the output of the median filter. The clip limits the step size of the increase/decrease of the output of stage 1 to the value you specify
	- **Stage 3** applies an Exponential Moving Average filter to the output of stage 2. This is essentially time based smoothing
	- The default values are:

		| Laser Units        | mm    | cm    | inch  |
		|:-------------------|:-----:|:-----:|:-----:|
		| median (mins)      ||         10          ||
		| clip (laser units) |  1.0  |  0.1  | 0.04  |
		| EMA time (mins)    ||        12.0         ||

	- Note you can effectively disable any stage by setting: median=1, or clip=10, or EMA=0.1
	- Increasing the filtering also delays the value being updated. The approximate delay is median/1.5 + EMA time/1.5. The defaults will give a 10-12 minute lag
	- You can edit the new smoothing filter values in the Calibration Settings screen
	- Suggested starting Minimum Increments for the new filter: 2-5 mm, 0.2-0.5 cm, 0.08-0.2 inches
- Adds Snowfall 24h charts to the Dashboard and default web site
- New web tags which show the current laser derived snow depth in snow depth units
    `<#LaserSnowLatest[1-4]>`
- Adds the ability to connect a third-party sunshine recorder to Davis WLL Stations
	- Supports connecting a sunshine recorder such as the Instromet to the Rain input of an ISS type transmitter
	- The sunshine recorder must send a pulse for every 1/100th hour of sunshine recorded
- Adds support for Ecowitt WH52 Soil Moistire sensors to HTTP API and Ecowitt.Net stations
- WeatherFlow Tempest stations can now filter live data based on device serial number. You can leave the serial number blank if you only have a single device
- Add LaserDepth1 and LaserSnowLatest1 to `websitedataT.json` along with a last modified date for the file


### Changed

- **Monthly log files have changed format**, the first two values of each record are different to resolve DST transition ambiguities
	- Old format records start: Date,Time,
	- New format records start: Date_Time,Unix_Timestamp,
	- All the data fields retain the same offsets as before
	- The log files will automatically be converted on the first run of v5.0
	- The original files will be backed up to `/backup/ConvertBackup`
	- The Date_Time field is now purely for human readability, Cumulus MX now uses the Unix Timestamp internally
- The main monthly log files now log the final values for Rainfall Today and ET Today in the first record of the following (rain/calendar) day
- The extra monthly log files now log the final snowfall in 24h value in the first record of the following (snow) day
- The dashboard has been converted from using Highcharts to ChartJS, and will now work fully offline
- The default web site has been fully converted from Highcharts to ChartJS, removing the dependency on obtaining a Highcharts licence
- Removes the dependency on ServiceStack.Text for JSON handling, now using the built-in System.Text.Json
- Swaps SQLitePCLRaw.bundle_green for newer SQLitePCLRaw.bundle_e_sqlite3
- Debug and data logging are now fully independent
- Internal change to the date/time storage in the recent data SQLite database (cumulusmx.db)
	- DateTimes are now stored as Unix timestamps to resolve DST transition ambiguities
- Debug Beta builds no longer save the debug & data logging enabled state into the Cumulus.ini file
- FTP/FTPS/SFTP connection management changed to avoid Operating System DNS caching in .NET 10
- The CO₂ Graph data file will now contain null values for missing entries like the other files
- The realtime FTP watchdog file has been renamed from "_cumulusmx_watchdog.txt" to "cumulusmx_watchdog.txt"
- The dashboard now allows user defined pages to be hosted under the `/interface/custom` folder
- Remove retries from WOW uploads
- Changes to MySQL buffer processing (after catch-up or server/network outage). The updates are now committed every 50 statements and are not removed from the queue unless the commit is successful
- Web tags are now case insensitive, as are tag parameter keys. Simple parameter values are also case insensitive. Parameter values for date formats etc are obviously still case sensitive.
- Switches Windy.com uploads to their new v2 API, this now allows upload of solar radiation values
	- You can now use the station password instead of an API key to authenticate
	- **Existing users must add their Station ID to the settings, this is a requirement of the new API**
- The snow 24 hour accumulation is now reset to zero *after* the "snow hour" processing is complete and the extra log file written.
	This means that the true final daily total will be available in the first record of the following snow day the same as the daily rainfall total in the monthly log file
- Now sets the HTTP Referer to the upload site when using PHP Upload, and to https://cumulus.hosiene.co.uk/ for all other HTTP queries
- The Extra Sensors dashboard page is more responsive to screen size and now only shows tables for sensors that are enabled in Display Options
- Davis WLL now catches missed recent gusts in the broadcast data

### Fixed

- Ecowitt HTTP API station using a fixed 5 minute interval for Degree Days during catch-up rather than the log file interval
- Interval uploads now have a locking mechanism like realtime uploads. This should prevent 1-minute intervals accumulating a backlog of failing uploads if the destination server is unavailable
- Changed the handling of Ecowitt SD card log files during catch-up to avoid duplicates over the DST period being dropped
- Prevent multiple copies of the FTP watchdog being started by Internet Settings
- Fix double entry of AirLink Outdoor in Extra Sensor settings
- Sun rise/set dawn/dusk calculations for DST changeover days - note locations near the arctic circle may still show the times in the wrong DST state
- Fix to `websitedataT.json` correcting the 'snowDepth' and 'snow24h' entries to 'snowdepth' and 'snow24hr' and adding 'snowunit'
- The EOD graph data files FTP(S) and SFTP uploads were being flagged as complete whether or not they were successful (PHP was OK)
- Correct wind speed array loading from recent data on start-up to use uncalibrated values
- Correct Windguru to use calibrated wind speeds
- Some fixes and updates to the Query Day File page
- Add retry to daily file backups when a file is in use
- Fix Ecowitt Cloud API Laser conversions of measurements in cm and feet to user units
- Fix Davis WLL station getting in a day reset loop when no historic API details and last run was prior to last rollover
- Fix exception when Ecowitt camera URL fetch hits the rate limit
- Final fix for Tempest station opening the UDP port in shared mode
- Fixes for Davis VP1/2 serial BARREAD and SETTIME commands
- On laser depth baseline changes, realign last snowfall depth to the new value
- Fix snow24h being reset to null at the snow hour if there is a valid laser depth, now set to zero
- Fix a number of issues with using the Ecowitt Cloud Station for extra sensors
- Errors handling null data from PurpleAir sensors
- Fix processing Ecowitt SD card log file when only one record is in scope
- Compass points not being saved in Locale Strings
- Errors saving/loading waxing/waning crescent moon in Locale Strings
- Fix Automated Weather Diary entries not being created for some stations during catch-up - Davis VP2, Davis WLL, Ecowitt Stations
- Fix web tags using year and month parameters to take account of meteo dates and first day of the year/month and add consistent handling
- If Bluesky uploads are rate limited, do not attempt to retry the upload
- PHP uploads failing after first upload in certain configurations
- Fix bug in exception logging if some exception data is null
- More adjustments to real-time FTP error detection and reconnection
- Fix Ecowitt HTTP API and Cloud station types not calculating derived temperature values when an extra T/H sensor is mapped to be primary
- Fix IsRaining alarm being immediately cleared after each trigger when using the Ecowitt "Use Piezo IsRaining" setting
- Fix a major logic error when applying extra sensor data to the main station - affects most stations
- Fix MySQL error handling to prevent buffering of statements with syntax errors
- Fix extra sensor data input via the JSON Station MQTT topic (was using main station config values)
- Add a short delay between fetching Ecowitt SD card files to try and mitigate the zero length/oddly formated files being sent
- Fix JSON Extra Sensor Station CO₂ and Lightning values only being applied when run as the main station
- Fix AQ PM10 Average visibility settings being reset on CMX restart
- Now handles AirLink null data values - represented as 0 values for now
- The HTTP Station (Ecowitt, Ambient, Wund) not repopulating the recent data database on startup

### Package Updates

- DnsClient [NEW]
- FluentFTP
- HidSharp
- MailKit
- Microsoft.Win32.SystemEvents
- MQTTnet
- MySqlConnector
- NLog
- NLog.Extensions.Logging
- ServiceStack.Text [REMOVED]
- SixLabors.ImageSharp
- SSH.NET
- SQLitePCLRaw.bundle_green [REMOVED]
- SQLitePCLRaw.bundle_e_sqlite3 [NEW]
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [4.6.5 \[b4129\] - 2025-10-30][28]

### Fixed

- Improved malformed Ecowitt cloud API response handling for LDS values

---

## [4.6.4 \[b4128\] - 2025-09-30][27]

### Fixed

- Crash caused by EcowittMacAddress=null in Cumulus.ini
- Add additional error handling for dates and date/times with the min val 0001-01-01
- Enable Ecowitt SD card file content reading retries when zero length files are returned

---

## [4.6.3 \[b4127\] - 2025-09-27][26]

### New

- Adds support for Third Party WOW-BE reboot uploads

### Changed

- If you have more than one Ecowitt web camera, the web tags `<#EcowittCameraUrl>` and `<#EcowittVideoUrl>` now accept a parameter of `mac=1A:2B:3C:4D:5E:6F` (eg. `<#EcowittCameraUrl mac=3C:8A:1F:B3:2B:A2>`) to return the matching camera from your account.<br>
	If omitted the parameter defaults to the first (or only camera) found on your account
- HTTP Files now accepts the URL values `<ecowittcameraurl1>` to `<ecowittcameraurl8>` in addition to the original `<ecowittcameraurl>` which downloads the first camera image. `<ecowittcameraurl>` and `<ecowittcameraurl1>` are equivalent

### Fixed

- MQTT connection failures with "Invalid protocol"
- Fix the "navigator" not working correctly on the wind direction charts in the dashboard and default web site
- Ecowitt SD card catch-up re-coded to improve reliability on some systems
- MySQL settings not allowing you to create/update the tables on initial setup
- Tweaks to the Dashboard and default web site
- Fix forum URL being reset to default on Cumulus restarts. The fix requires you to resave the config once after installing this update
- The station TimeZone being reset to default on Cumulus restarts
- MySQL connection issues if you only upload the dayfile once a day and no other uploads
- Issue where Cumulus.ini says it needs to be rewritten at each start-up
- Missing navigation images at the bottom on the Extra Web Files settings page

---

## [4.6.2 \[b4122\] - 2025-09-14][25]

### New

- You can now clear alarms by clicking on them in the main dashboard screen

### Fixed

- Fix Startup MySQL catch-up not working in v4.6.0 and v4.6.1

### Package Updates

- Microsoft.Win32.SystemEvents
- NLog
- NLog.Extensions.Logging
- System.CodeDom
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [4.6.1 \[b4121\] - 2025-09-05][24]

### Fixed

- Davis cloud station not decoding current data

---

## [4.6.0 \[b4120\] - 2025-09-05][23]

### New

- Adds support the Ecowitt WH45/46 CO₂ sensor values on the HTTP API
- Adds support for the Ecowitt WN20 battery status monitoring
- Adds RSSI value (if available) to the Ecowitt sensor list logging
- A new Alarm for Cumulus MX general errors, triggered every time something is written to the Recent Errors log, and cleared when the log is cleared
- Adds Soil Moisture upload to Met Office WOW for stations that report the moisture level as a percentage
- Snow values added to the websitedataT.json file
- Cumulus MX now handles Windows shutdown/restart and console window closure gracefully
- **EARLY DAYS** support for Cumulus MX general localisation of the Dashboard interface. The implementation details may change depending on feedback or tuning etc.
	- AI2 is excluded for now
	- The HTML and scripts strings are in `/locales/dashboard/`
		- There is one strings file per language
	- The settings strings are in `/locales/dashboard/json/{language}`
		- There is a folder per language, and a language strings files for each settings file
	- Change the display language in *Program Settings > Culture Overrides > Display Language*. Only those languages with translation files will be selectable
- New option to force the am/pm time designators to lower case. See *Program Settings > Culture Overrides > AM/PM Format*
- The MySQL settings now has an advanced section where you can force the SSL mode and the TLS versions to use for connections
- Month web tags `<#MonthTempAvg>`, `<#MonthRainfall>`, `<#MonthDryDays>`, `<#MonthWetDays>` will now accept a relative month parameter `r=-N` or `relmon=-N` as an alternative to a specific year and month
	Where: 0 = current month, -1 = last month etc.
- Year web tags `<#YearTempAvg>` and `<#AnnualRainfall>` will now accept a relative year parameter `r=-N` or `relyear=-N` as an alternative to a specific year
- Add lightning data input to JSON Data Station

### Changed

- All dashboard and default web site graph data files now use true UTC time stamps
	- Previously they were "pseudo-UTC" to force the graphs to display the station times rather the viewers time zone
	- Highcharts version used by the dashboard and default web site updated to v12.3.0 to support this
	- The charts will now render correctly at DST changes
	- **IMPORTANT**: You must upload the latest versions of the default web site pages and scripts files to support this change
	- **IMPORTANT**: If you have your own versions of Highcharts scripts, then the relevant change is from:
		```js
		{
			time: {
				useUTC: true
			}
		}
		```
		To (substituting your stations time zone):
		```js
		{
			time: {
				timezone: 'Europe/London'
			}
		}
		```
	- You **must also use a version of Highcharts later than v11.2.0** - Cumulus MX now uses v12.3.0
 	- **IMPORTANT**: If you have your own versions of Highcharts scripts and you find the x-axis times show 12h times and you want 24h, then you need to add:
		```js
		{
			xAxis: {
				minute: '%H:%M',
				hour: '%H:%M'
			}
		}
		```
- There is a new option in *Station Settings > General Settings > Location* to manually change the time zone used in the charts
- Added Davis Cloud API UUID option to the Configuration Wizard
- Add a retry to downloading Ecowitt SD card files on error or if returned file is empty
- The FTP log files have changed naming convention (to work better with the new version of NLog)
	- The latest file (if more than one), will be one with the highest value for NN for today: `ftp-<logtype>_YYYY-MM-DD_NN.log`
	- You will need to manually delete any old log files that use the old naming convention of:
		`ftp-realtime-N.log` or `ftp-interval-N.log`
- CreateMissing updated to v2.1.0 to fix the daily rainfall calculation on rain counter reset at rollover, and add support for evapotranspiration calculation
- Improvements in the Cumulus MX shutdown process - it should now be much faster
- The JSON and Tempest stations now use the same Sea Level Pressure calculation as all other stations
- All logging to log files is now asynchronous. This means a change to log file naming scheme for the main MX diagnostics
	- The latest log file will always have filename: MxDiags.log
	- Archiving:
		- Archived files will have the date/time appended: MxDiags-YYMMDD-HHMMSS.log eg. MxDiags-250726-115412.log
		- Archiving occurs when log files have exceeded 12MB in size
		- Archiving also occurs when you start Cumulus MX, the existing MxDiags.log will be renamed to a timestamped filename
		- The timestamp on archived files is the time of the last entry in the file, not the first
	- The maximum log file size has been decreased to 12MB, but the number of archives retained increased to 20
	- You may notice the logged event times only increment every 16ms, this is an efficiency thing!
- Logging of JSON responses from the Ecowitt Local HTTP API now compacts the output by removing line feeds and tabs from the text
- Improvements to the dashboard Select-a-Period graphing
	- This now uses the meteorological day you have defined, and the pm2.5/ pm10 values are now pulled from the log files rather than the time restricted recent data
- Adds a default User-Agent header to all HTTP requests of "CumulusMX/4.6.0.4107" - or whatever the current version/build is
- The dashboard charts now honour the time format setting in *Program Settings > Culture Over-rides*
	- The new default for the charts is to display in the web browsers TZ settings format
- The system uptime is now obtained differently; this allows the removal of the System.Diagnostics.PerformanceCounter package
- The Dashboard screen now fully reflects your time presentation choices in Cumulus
- The MySQL updates now use a single persistent connection rather than reconnecting for each upload
- A minor change to an error message format in `upload.php`
- Ecowitt SD card catch-up data now has the timestamp for each interval rounded to the SD card logging interval (Ecowitt do not create the log entries according to clock time)

### Fixed

- Bug in Ecowitt.API ApplyHistoricData: AQI = Nullable object must have a value
- AirLink log files being one comma short if only an indoor AirLink is in use
- Unlike the other log files, the monthly log file name generator did not have the check to remove "dots" from the yyyyMM date part of the filename
- Ecowitt HTTP API station not triggering the firmware alarm when new firmware available
- Handling of cached MySQL statements that are in error because of bad syntax or reference errors
- An error in the Ecowitt SD card log file handling that removed the corresponding Allsensors log file from the processing list if the primary file did not contain any dates in the required range
- Ecowitt historic catch-up from SD card was not setting the DataDateTime variable
- Ecowitt Cloud station decoding of CO₂ 24-hour PM values
- Ecowitt Cloud station 24-hour CO₂ PM values are now "kludged" from the 24-hour AQI values supplied by Ecowitt
- JSON Data Station not saving the MQTT server name

### Package Updates

- BouncyCastle.Cryptography
- FluentFTP
- MailKit
- Microsoft.Win32.SystemEvents
- NLog
- NLog.Extensions.Logging
- SixLabors.ImageSharp
- System.CodeDom
- System.Diagnostics.PerformanceCounter [REMOVED]
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [4.5.2 \[b4105\] - 2025-06-21][22]

### New

- Editing rainfall values in the dayfile now automatically updates the yesterday, week, month, year totals without restarting Cumulus MX

### Changed

- FTP watchdog now creates its temp file using the path specified in the Internet Settings

### Fixed

- Fix Davis AirLink badly formed URL when requesting health data for standalone sensors
- Fix Davis VP2 Extra T/H handling
- Fix and improvements to Ecowitt SD card file handling with timestamps
- Error starting v4.5.1 on Windows systems below version 10 - "Unable to find an entry point named 'PowerRegisterSuspendResumeNotification' in DLL 'Powrprof.dll'!"
- Fix Wunderground upload error - TimeSpan overflowed because the duration is too long

---

## [4.5.1 \[b4104\] - 2025-06-14][21]

### New

- Adds some additional detection of resuming from a computer suspension (the clock jumping forward by more than 10 minutes), and aborts the program ready for a restart and catch-up
	- This should only be activated on Linux/MacOS systems, Windows has its own suspend detection

### Changed

- FTP watchdog default interval changed from 1 minute to 5 minutes

### Fixed

- Fix for a number of related issues
	- day rollover sometimes not occurring
	- real-time operations sometimes stopping
	- third party uploads sometimes stopping
- Fixed standby/resume not working when Windows Modern Standby is in use
- Realtime SFTP still not working in v4.5.0 b4103
- Fix for the FTP watchdog not reconnecting on link failure
- Ecowitt HTTP API Station use SD card missing from the Wizard
- Fix incorrect trend and last hour values at rollover for stations using 9am rollover
- Reinstate the page number option on the data file viewer/editors
- Davis WLL Soil Temp/Moist & Leaf Wetness channels not being read from Cumulus.ini correctly
- Fix for incorrect values being returned for the `<#MonthAvgTotalChillHrs>` web tag

---

## [4.5.0 \[b4103\] - 2025-05-31][20]

### New
- By popular demand, implements web tags:
	`<#ExtraTemp[11-16]>`, `<#ExtraHum[11-16]>`, `<#ExtraDP[11-16]>`

### Fixed

- Davis Cloud Station (VP2/Vue) decoding of soil moisture/temp and leaf wetness
- Fix Ecowitt HTTP API station erroneously  mapping an extra humidity sensor to the indoor value
- Add missing 24h AQI to CO₂ sensor values from the Ecowitt HTTP API station and Ecowitt Cloud Station
- Air Quality PM10 sensor names not being saved
- Some basic checking of the PurpleAir response before trying to process it
- Sun rise/set daylength calculation errors now caught and the program continues on error
	- Fixes to the calculations for locations above the Arctic circles
- Realtime SFTP not working in v4.5.0 b4102

---

## [4.5.0 \[b4102\] - 2025-05-26][19]

### New

- Realtime FTP (and FTPS) handling changed
	- MX now runs a watchdog process that regularly checks the FTP connection is functional
- All-new Alternative Interface for the dashboard
- Cumulus now supports the back filling of historic on the first run of new installations
	- If Cumulus detects that it is a new installation, a *Backfill Date* field will be shown in the main station settings section
	- When Cumulus is restarted after setting the station etc, the first run will attempt to backfill the data from the date specified
	- "First run" is defined as:
		- No today.ini file present
		- No Cumulus.ini file present, or Cumulus.ini is present but the [station] type=-1
- New web tag `<#SnowAccumSeason>` - this tag queries the Weather Diary for the current snow season total snow fall
	- The tag takes an optional parameter `y=YYYY` which you can use to specify the snow season starting year for which you want the total
- The Weather Diary now has tick boxes for: Thunder, Hail, Fog, Gales
	- New web tags to fetch these values:
		`<#DiaryThunder>`, `<#DiaryHail>`, `<#DiaryFog>`, `<#DiaryGales>`
	- The tags return "true", "false", or "-" if no diary entry exists. This null value can be overridden with the usual `nv=` parameter
	- All web tags take an optional parameter of the date to be queried `date=YYYY-MM-DD`
- New monthly average web tags
	- These are the average values for a month across all your Cumulus MX history
	- The average excludes any partial month at the start of the history, and the current month, but assumes the data between is complete
	- Defaults to the current month, specify a month using the `mon=NN` tag parameter
	`<#MonthAvgTemp>`
	`<#MonthAvgTempHigh>`
	`<#MonthAvgTempLow>`
	`<#MonthAvgTotalRainfall>`
	`<#MonthAvgTotalWindRun>`
	`<#MonthAvgTotalSunHours>`
	`<#MonthAvgTotalET>`
	`<#MonthAvgTotalChillHrs>`
- Ecowitt stations can now map the values from an Extra Temp/Humidity sensor to the indoor T/H values (previously only outdoor T/H mapping was implemented)
- Locale Strings value for web tag elapsed time, applies to `<#SystemUpTime>` and `<#ProgramUpTime>` web tags
- Locale Strings value for web tag times, applies to 60+ web tags
	- By default, they output the time as 24-hour HH:mm, you can now override this and use 12-hour format as the default
- New *Program Settings > General Options* setting to disable the use of WebSockets in the dashboard and use HTTP polling instead
	- Previously this required manual editing of the Dashboard, Now, and Gauges page scripts
- Ecowitt Cloud Station type now reports individual low battery sensors to the low battery array
- Ecowitt Cloud Station now has an additional option to specify the expected data update rate
- New uptime web tags
	- Davis AirLink: new web tags for uptime and link uptime
		`<#AirLinkUptimeIn> <#AirLinkLinkUptimeIn>`
		`<#AirLinkUptimeOut> <#AirLinkLinkUptimeOut>`
	- Two new web tags for the Station Up-time, and Station Link Up-time as time spans
		`<#StationUptime>`, `<#StationLinkUptime>`
		- Currently only the following stations supply this information:
			Davis WLL - both
			Davis WLC - both
			Ecowitt HTTP API - Uptime only
	- The web tag custom format= parameter for these tags is slightly different from the normal DateTime web tags
		- To get the values for hours use `{0:hh}` (two digits, leading zero) or `{0:%h}` (no leading zero)
		- To get the values for minutes use `{0:mm}` (two digits, leading zero) or `{0:%m}` (no leading zero)
		- A normal the format string can contain free text, for example:
		`format="Uptime is {0:hh} hrs {0:mm} mins"`
- Basic support for live data from PurpleAir sensors
	- It uses the existing AirQuality1-4, AirQualityAvg1-4, and Extra Temp/Hum/Dewpoint sensor web tags
	- It adds pm10 values
		- New web tags to support this:
			`<#AirQuality10_[1-4]>`
			`<#AirQuality10Avg[1-4]>`
			`<#AirQuality10Idx[1-4]>`
			`<#AirQuality10AvgIdx[1-4]>`
		- Adds these AQ pm10 and pm10 average to the extra log file
- Ecowitt Local HTTP API adds support for solar units in "Klux" and "Kfc", in addition to the existing "lux" and "fc"

### Changed

- Davis VP2 IP logger IP address can now be changed and take effect without restarting MX
- Third Party, MQTT, and MySQL password fields now 'reveal' when they receive focus
- Renamed WoW settings screen upload 'PIN' to 'Authentication Key'
- Low Battery Alarms now append the low battery status strings to the message
	- Plus, quite a few internal Alarm code changes
- Number of supported Extra Temperature/Humidity/Dewpoint sensors increased from 10 to 16
	- New web tags to access these new values and the existing sensors 1-10:
		`<#ExtraTemp sensor=N>`, `<#ExtraHum sensor=N>`, `<#ExtraDP sensor=N>`
	- Adds Extra Temp/Hum/DP sensors to extra log file, log file editor, and graph data
- Davis WLL: number of supported extra sensors increased
	- Soil Temperature from 4 to 16
	- Soil Moisture from 4 to 16
	- Leaf Wetness from 2 to 8
	- Extra Temperature/Humidity from 8 to 16
- Station Pressure limits now derived from sea level limits taking station elevation into account
- Station Pressure limits now apply to all stations - previously only Davis VP2 implemented them
- Ecowitt camera web tag warning messages changed to plain messages
- Add support for Timestamp in Ecowitt SD card log files
- The web tags `<#daylength>` and `<#daylightlength>` now have revised format strings. **Please see the uptime tags in the New section above for details**

### Fixed

- Revert 12h time format change in NOAA reports, 12h times now reported as "h:mmtt" rather than "h:mm tt"
- Missing times of Feels Like highs and lows on the dashboard gauges page
- Entry of EMEI codes on the Station Settings and Wizard pages for Ecowitt stations
- Fixed the web tag `<#ProgramUpTimeMs>`, it now returns an integer value as originally intended
- Dashboard Select-a-Period AQ PM2.5 chart only showed data from the last N days - N defined by the recent data setting
- MQTT IP protocol version not saving to Cumulus.ini
- MQTT Protocol version - removed Auto detect as it does not work
- Davis AirLink not writing to the log file during catch-up. Note not all values are available in catch-up
- Fix leaf wetness graph data when null
- CO₂ graphs not using the localised captions
- Ecowitt Camera webtag logic changes
- Ambient Station improved AQ decoding
- Fix AWEKAS only sending soil moisture 1, and leaf wetness 1

### Package Updates

- FluentFTP
- MailKit
- Microsoft.Win32.SystemEvents
- ServiceStack.Text
- SixLabors.ImageSharp
- SSH.NET
- SQLitePCLRaw.bundle_green
- System.CodeDom
- System.Diagnostics.PerformanceCounter
- System.IO.Ports
- System.ServiceProcess.ServiceController

---

## [4.4.5 \[b4088\] - 2025-04-10][18]

### New

- Adds current values for Ecowitt CO₂ sensor pm1 and pm4, and 24-hour averages for pm 2.5, 10, 1, 4 to Ecowitt HTTP API

### Changed

- Removed Cumulus snow accumulation filtering/averaging from laser depth as this is now available in the station

### Fixed

- WeatherUnderground rapid fire no longer uploading in v4.4.5
- Remove spurious messages about non-present HTTP Rollover commands being invalid
- Ecowitt binary API CO₂ sensor causing decode unknown sensor detection and unpredictable decodes
- Rounding error on laser depth increases to snowfall accumulation meant small increments were rounded to zero

---

## [4.4.4 \[b4087\] - 2025-04-01][17]

### New

- Locale Strings has a new Web Tags format for general dates
- Added PM2.5 24 hour value handling to Ecowitt local HTTP API

### Fixed

- NaN error when Wunderground rapid fire is enabled and an upload fails
- Web tag `<#recordsbegandate>` now uses the Locale Strings "General Date" format by default
- Error in dashboard script `locale.js` when setting laser sensor field titles
- Laser unit to snow unit conversion when the units are different
- Fix stack overflow when converting units from Ecowitt SD Card log files

---

## [4.4.3 \[b4086\] - 2025-03-18][16]

### New

- Ecowitt Rainfall Rate now read from SD card log files (if present), previously the field was missing, and the hourly rain figure was used
- Ecowitt SD card log file lightning distance units are now converted if required

### Changed

- MQTT settings now has an Advanced Settings section, this allows you to override the default values for:
	- Using TLS
	- IP version
	- MQTT protocol version
- Ecowitt SD card log file processing removes corresponding extra log file from the processing list if no data is found in the base file
- Changing the PHP Brotli Compression setting now forces the test of supported compressions to be rerun
- Ecowitt Local HTTP API current data decode now uses case insensitive checks on the value units
- Ecowitt SD card log file processing now uses case insensitive checks for all field names

### Fixed

- Exclude possible empty lines from SD card log files
- Fix handing of pressures in mmHg in the Ecowitt HTTP API
- Ecowitt SD card log file decode of LDS Depth values
- Davis WLL was saving the gust direction as the speed when a new daily high gust was detected that had been missed in the broadcast data

---

## [4.4.2 \[b4085\] - 2025-03-12][15]

### New

- New web tag `<#DataDateTime>` which reflects the current date time with respect to the data
	- Use this web tag in things like Custom MySQL INSERT statements to pick up the historic data's date/time rather than the current clock date/time
- Add catch-up option to MySQL Custom Interval Minutes commands - this defaults to disabled

### Fixed

- Fix Ecowitt HTTP Local API not processing temps in Fahrenheit correctly
- Fix the table background colours of the dashboard records editors pages

---

## [4.4.1 \[b4084\] - 2025-03-09][14]

### Fixed

- Fix for FTP Logger errors when FTP logging is not enabled
- Fix for "jumbled" NOAA plain text reports on the default web site
	- Updated `websitedataT.json`
	- Updated `\webfiles\js\noaarpts.js` to default to plain text rather than HTML if the option is not visible
		You will need to upload this file to your web site

---

## [4.4.0 \[b4083\] - 2025-03-09][13]

### New

- NOAA Reports can now be created as HTML
	- Two sample templates are included for annual and monthly reports: `Reports/SampleHtmlTemplateYear.htm`, and `SampleHtmlTemplateMonth.htm`
	- The reports are generated from the "in-use" templates: `Reports/HtmlTemplateYear.htm`, and `HtmlTemplateMonth.htm`
	- If you enable HTML reports and do not create custom "in-use" templates, the sample templates will be copied to "in-use" templates
	- You can edit the "in-use" templates to alter the localisation, adjust formatting etc
	- A new web tag `<#Option_noaaFormat>` which returns `"text"` or `"html"`
	- Changes to the default web site files to accommodate this:
		- `noaareports.htm`
		- `js/noaarpts.js`

- Adds 24-hour snowfall accumulation totals
	- The selected laser sensor accumulation is included in automated diary entries
	- The accumulators reset at the defined snow recording hour
	- The current values can be retrieved with new web tags `<#SnowAccum24h[1-4]>`
	- Added to Display Settings and Extra Sensors dashboard pages
- Add Snow Season
	- Define start month in Station Settings | Common Options
	- New web tags `<#SnowAccumSeason[1-4]>`

- Adds laser sensors to Display Settings, Locale Strings, and Extra Sensors dashboard pages
- Adds laser depth calculation to the Extra Sensor settings. Use this with simple laser distance sensors to allow Cumulus to calculate a depth value. Note Ecowitt already provide this ability with their LDS01 sensors.
- New version of MigrateData3to4 to now finds custom daily files correctly
- Add File Ignore time to JSON station advanced settings
- You can now embed web tags in both Standard Alarms and User Defined Alarm email messages
- Custom MySQL Minutes queries are now processed during catch-up
- New web tag for Vapour Pressure deficit `<#VapourPressDeficit>`
	- Takes a parameter of `sensor=N` to calculate the VPD for outdoor (=0, default if omitted), or any extra temp/humidity sensor (=1-8)
	- Returns the VPD in user pressure units
	- The returned units can be changed using the standard `unit=` parameter

- EXPERIMENTAL
	- Adds ability to the Ecowitt local HTTP API station to read historic data from the SD card
	- Currently only supported by the GW3000 and WS6210

### Changed

- Add NOAA report format (options.noaaFormat) to websitedataT.json
- Davis WLL checks for missed wind gusts in multicasts, now uses the "current" 2-minute gust value, and "back dates" it one minute in the recent wind data
- The latitude and longitude strings now use localised compass point directions (set in Locale strings)
- Switched from NRec.Logging.File to NLog for FTP logging
- FTP logging now creates separate log files for realtime and interval FTP activities
- Web tag `<#CPUtemp>` now returns `"-"` if no value present, or whatever is specified by `nv=`
- Log file editors now scroll the data horizontally and vertically with a fixed header and fixed first two columns
- Change of name of the Ecowitt "TCP Local API" station to "Binary Local API (Legacy)" to reflect the status of the protocol

### Fixed

- Fix writing of the first Custom MySQL Minutes interval value to Cumulus.ini
- Ecowitt HTTP Local API station not mapping extra temperature to outdoor temperature correctly
- The web tag parser now accepts empty parameter values. eg. `nv=""`
- Web camera not appearing in Ecowitt Extra Sensor settings page
- Improve Ecowitt API Current data date/time detection - now defaults to query time if no data time found
- Fix "Regenerate all missing reports" not creating current year/month reports
- Ecowitt camera URLs not working when the station is configured as an Extra Station
- Web tag `<#CPUtemp>` now supports options `rc`, `dp`, `tc`, `unit`
- 9am values not always rolling over correctly during "catch-up"
- Fix Monthly Log/Extra Monthly log viewers for 9am meteo day users
- Davis station: Fix for the 00:00 (or 09:00) rainfall being counted on both days during catch-up
- User Alarms not accepting "equals" type
- Fix Station Pressure calibration settings being read from the Pressure settings in Cumulus.ini
- Web tags `<#snowdepth>` and `<#snow24hr>` now accept the dp= and tc= web tag parameters
- Changes to how MQTT connects and reconnects to the server

### Package Updates

- Sixlabors.ImageSharp

---

## [4.3.3 \[b4070\] - 2025-01-01][12]

### Fixed

- JSON Station null reference Exception
- Error rewriting Cumulus.ini on some Windows installations
- Trend values on rollover (rates, rain in last hour etc) now include the last minute before rollover

---

## [4.3.2 \[b4067\] - 2024-12-18][11]

### New

- Web tags now have the optional null value parameter `nv=xxxx`
	- This overrides the default string returned when the value is null or not available
	- The default for most web tags is a dashed value like "--"
	- Example, if extra temp sensor #4 is missing `<#ExtraTemp4>` outputs "-" by default, but `<#ExtraTemp4 nv=null>` outputs "null", `<#ExtraTemp4 nv=0>` outputs "0"

### Changed

- Improvements to graph data creation when there are null values present. Affects Solar, UV, Indoor Temp/Hum, Extra Sensors
- HTTP Files now correctly allows the custom entry `<ecowittcameraurl>`, other URLs can now contain web tags
- Rain week was added to the Realtime file in v4.3.0 but not to the Realtime MySQL table. This version adds it to MySQL as well
	- You can use the 'Update Realtime' button on the MySQL Settings page to amend your existing realtime table.
	- Or there is a SQL script included to update existing Realtime MySQL tables with the new column: `/MXutils/v4.3.2-AlterMySqlTables.sql`
- AI2 switching to default dashboard now opens the dashboard in the same tab

### Fixed

- Fix non-present indoor humidity values causing the dashboard gauges to fail
- Indoor temperature in Select-a-period graphs show 10x value in comma decimal locales
- Snow graphs now show all days from the first diary entry to present
- Weather Diary database migration process updated
	- Databases migrated by v4.3.0 and v4.3.1 are now scanned for issues, and fixes automatically applied
- Fix some errors parsing log file entries, affects load recent data, and graph files
- Fix Unknown sensor errors in Ecowitt TCP API sensor info
- Ecowitt historic catch-up average wind speed was being mishandled by MX = a lower value than reality

---

## [4.3.1 \[b4064\] - 2024-12-09][10]

### Changed

- Add weekly rain (rweek) to websitedataT.json

### Fixed

- AWEKAS uploads fix to avoid frequent rate limiting messages
- Ability to edit sunshine hours to two decimal places in the log and day file editors
- Fix recent Solar graph data bad format if solar or UV sensor data is null
- Add check for CustomHttpXXX URLs to begin with http
- Davis WLL change to avoid potential extension of 10 minute gust values when broadcasts are working
- Bluesky variable timed posts not firing if no timed posts are defined
- Snow graphs now show all days
- Fix Rain Week calculation
- Fix for LoadRecent failing if indoor sensors are absent
- Fix for Tempest stations not reading historic data

---

## [4.3.0 \[b4063\] - 2024-12-04][9]

### New

- Adds Rain Week to the dashboard
	- There is also a new web tag `<#rweek>`
	- Configure the start-of-week day in *Station Settings > Rainfall*
- Added displaying snowfall data on the dashboard and default web site
	- Enable display of snow data on the dashboard, default web site, and graphs in `Display Options`
	- New web tag `<#Option_showSnow>`
	- You will need to re-upload the default web site files for this:<br>
		`webfiles\historic.htm`<br>
		`webfiles\js\historiccharts.js`
- New web tags for 9am High/Low temperatures<br>
	`<#temp9amTH>`,`<#Ttemp9amTH>`<br>
	`<#temp9amTL>`,`<#Ttemp9amTL>`<br>
	`<#temp9amRangeT>`<br>
	`<#temp9amYH>`,`<#Ttemp9amYH>`<br>
	`<#temp9amYL>`,`<#Ttemp9amYL>`<br>
	`<#temp9amRangeY>`
- New web tags for dawn and dusk<br>
	`<#IsDawn>`, `<#IsDusk>`
- New web tags for user defined wind speeds<br>
	`<#WindAvgCust m=NN>`, `<#WindGustCust m=NN>`
	- Where m=NN defines the period NN minutes to average the wind speed, or measure the peak gust speed
- Added some validation to the fields in the log editors
- The dashboard and default web site can now display Chill Hours charts
- Initial support for the new Ecowitt WH54 LDS01 Laser Distance sensors, just sensor info/battery decoding for now as that is all that is documented
- The JSON Station type can now be used to input Extra Sensor data.
	- This supports all the JSON Station input feed types: file watcher, HTTP POST, and MQTT
- Adds calibration for Station pressure (and so also for Altimeter pressure)
	- Note: If you use the option for Cumulus to calculate sea level pressure, then this new station pressure calibration is the one that will applied to the SLP as well
- Adds Bluesky posting to the Third Party uploads list
	- The content to be posted at fixed intervals is contained in the `web/Bluesky.txt` file, you can include all the usual web tags
	- A sample file is included in the web folder for you to edit `web/BlueskySample.txt`
	- Timed posts default to using the same Interval tempate file `web/Bluesky.txt`, but you can override this so posts at different time can have independent content
	- In the template file(s), you may use the following features:
		- Include web links using the syntax: `https:\\my.site.com\page|Text for link|`
		- Include hashtags using the normal `#MyTagName`
		- Include mentions using the normal `@identifier`
		- Attach images (max 4) to a post using the syntax: `image:path_to_file|Alternative text|`
			- The path_to_file can be either a local filesystem path, or a http url
			- Image formats supported: JPEG and PNG - it is best to post jpg images as Bluesky converts other formats to jpg and may alter them in the process
		- Cumulus will convert these to active links, tags, and mentions when posting the message
	- After editing the `web/Bluesky.txt` file, you must load it back into Cumulus by viewing the `Third party uploads` page where it will display the contents
- Adds Bluesky posting from Alarms and User Alarms
	- Each alarm can have a different template file, but they all default to `web/BlueskyAlarm.txt`
	- A sample file is included in the web folder for you to edit `web/BlueskyAlarmSample.txt`
	- You can include the same features as the regular template above
	- In addition you can include the text `|IncludeAlarmMessage|` and this will include at the point the message that would be sent via email. These messages are editable
		in the *Settings > Locale Strings* page
	- **Note**: You must enable Bluesky and enter your Bluesky credentials in the Third Party Uploads settings, but you need not configure any Interval or Timed posts.
- Adds support for the new Ecowitt Laser Distance Sensors to Ecowitt HTTP API and HTTP Station (Ecowitt) stations
	- Adds new web tags `<#LaserDist1> - <#LaserDist4>` and `<#LaserDepth1> - <#LaserDepth4>`
- The upload.php script has been updated, it will now create the upload destination folder if it does not exist.

### Changed

- The extra sensors and the extra sensors log file now records null value values for absent readings. This will void logging spurious zero values at start-up
- AirLinks and the AirLink log file now records null value values for absent readings. This will void logging spurious zero values at start-up
- Indoor temperature and humidity now record null values
- Solar Rad and UV-I now record null values
- Removed NOT NULL requirements from the MySQL table definitions for Realtime, Monthly, and Dayfile
- Efficiency improvements to all the "recent data" web tags
- The Weather Diary has been revamped with revised fields to make it more useful
	- The existing Weather Diary database data is migrated to the new format on first run of v4.3.0
	- The Editor page gains a new "Export All" button to export your diary to CSV format
	- The Editor page gains a new "Upload File" button to re-import your exported CSV files
	- The Editor page now also has a Time field which defaults to the configured snow recording time, but you may override it
	- There is a new option to automatically create a snow depth record on your snow recording hour. This requires the connection of an Ecowitt WH54/LDS-01 sensor to your station
	- A new web tags `<#snow24hr>`, `<#snowcomment>`, and `<#Option_showSnow>`
	- The web tag `<#snowfalling>` has been deprecated (it will return an empty string until it is removed)
	- A new daily graph data file `alldailysnowdata.json`
- Chill Hours now allows you to define a base temperature, where chill hours are only counted if the temperature is < threshold AND > base
	- The base temperature defaults to -99 (°C or °F) to mimic the current behaviour where chill hours are counted if the temperature is just < threshold
	- Some cold stratification of seeds in the UK for instance only counts chill hours when it is between 1°C and 10°C
- APRS/CWOP now sends the full "Ecowitt/Ambient/Tempest" station types
- Revised US EPA PM2.5 AQI index to match February 2024 update
- JSON station type now accepts laser distance measurements
- Adds weekly rainfall to the end of the realtime.txt file
- AWEKAS uploads to now increase the interval up to 10 minutes in the event of being rate limited
- Dashboard Select-a-Period chart now defaults to a range of one month
- Accessibility improvements to the Dashboard main menu
- User Alarms:
	- You can now use multiple web tags and arithmetic operators in the data field
	- You now have the option of data Equals value type alarms as well as Above and Below
- Changed Custom Alarms to User defined alarms in the dashboard menu
- Reverts the change in v4.2.0 where External Programs sets the working directory to the location of the executable/script rather than the Cumulus MX home directory

### Fixed

- Fix error editing extra log file data when MySQL updates enabled
- Lightning Time showing a 1900 date when no lightning has been detected
- Suppress Tempest station TaskCancellation message to the console on shutdown
- Ecowitt WH51 channels 9-16 decoding in HTTP API fixed(?) Still all undocumented by Ecowitt, sigh!
- Improvements to Ecowitt latest firmware checking
- Error message output processing historic Ecowitt AQI Combo PM10 data
- SQLite exception loading duplicate dayfile entries
- Fix for Davis WLL gust checking attributing gusts from the last minutes of the previous day to the current day
- Fix low battery warning for old model Ecowitt WH40 sensors that do not send the battery status when using the Ecowitt HTTP Local API
- Alarms: removes checks for File.Exists(Action) and traps FileNotFound exceptions instead
- Fix for new installs registering the year-to-date rainfall as todays rainfall
- Fix for alarm sounds not playing on main dashboard after the initial page load

### Package Updates

- MySqlConnector
- SSH.NET
- Sixlabors.ImageSharp
- NReco.Logging.File
- ServiceStack.Text
- Lots of System/Microsoft packages updated from v8.0 to v9.0

---

## [4.2.1 \[b4043\] - 2024-10-19][8]

### New

- The web tag `<#DayFileQuery>` has been extended to allow "on this day" type queries.
	- Please read the separate documention (`/MXutils/QueryDayFile.md`) for more details
- The web tag `<#DayFileQuery>` has been extended to add the optional parameter dateOnly=y
- Please read the separate documention (`/MXutils/QueryDayFile.md`) for more details
	- The `Daily Data Query` page on the dashboard has also been extended to support "on this day" queries
- Ecowitt TCP API station now supports the LowBatteryList web tag
- Adds Brotli compression support to PHP uploads
	- Enabled via *Internet Settings > Web/Upload Site > Advanced Settings*
	- Using this option also requires PHP support for Brotli compression on your web server. Check this available before enabling this option
	- Also requires the latest version of `upload.php` to be uploaded to your web server
- Two new web tags for wind speeds. These allow you to extract the average and gust speeds for custom intervals. If for example you have 10 minutes defined as your average and gust speed intervals in Cumulus,
but you also want to see the two minute values then you can use these new tags
	- `<#WindAvgCust m=N>` - returns the average windspeed for the last N minutes
	- `<#WindGustCust m=N>` - returns the maximum gust value for the last N minutes
	- **Note:** *You should not use values for m greater than around 20 minutes due to the limited storage time of 'live' wind values. This is station update rate dependent*

### Changed

- The AQI web tag now returns a decimal value when using the Canada AQHI calculation<br>
	To return to the previous behaviour of using integer values, set your Air Quality decimal places to zero in *Station Settings > General Settings > Units > Advanced Options*
- The web tag `<#CO2_pm10_24_aqih>` has been corrected to `<#CO2_pm10_24h_aqi>`<br>
	If you use this tag in any of your files please amend your files to match the corrected tag name
- Clean-up of the AI2 pages for Interval and Daily Data viewers

### Fixed

- Interval data viewer not working over month ends for extra sensor values
- Ecowitt TCP API Station, incorrect interpretation of Ecowitt WH34 sensor low battery state
- Ecowitt TCP API Station, false detection of WS90 when a WH34 sensor was detected
- Web tag `<#ErrorLight>` is now functional again. It is triggered if Latest Error has any text, and cleared when you clear the latest error list from the interface
- Fix web tag `<#NewBuildNumber>` showing the latest build number as "0000"
- Error when logging enabled at start-up with SFTP uploads
- Windy pressure uploads failing
- Fix Ecowitt WS69 battery state decode in TCP API station

### Package Updates

- SQLite
- MailKit
- System.Diagnostics.PerformanceCounter
- System.ServiceProcess.ServiceController

---

## [4.2.0 \[b4039\] - 2024-10-01][7]

### New

- New station type: Ecowitt Local HTTP API
	- Ecowitt Local HTTP API is an alternative the local TCP API used by the gateways and some stations
	- Currently it is slightly less capable than the TCP API, but does provide all the sensor values
	- Allows direct support of Ecowitt stations that do not support the TCP API and currently have to use the Custom HTTP Server mode
- Exposes the UseDataLogger setting in *Station Settings > Options > Advanced*
- Implements a new data viewer where you can select and view historic data from the monthly logs for a given period, for a set of data values. See: *Data logs > Interval Data Viewer*
- Implements a new data viewer where you can select and view historic daily data from the day file for a given period, for a set of data values. See: *Data logs > Daily Data Viewer*
- New web tag `<#LowBatteryList>` which returns the list of sensors/transmitters that have low batteries
	- The format is a comma separated list of sensor/transmitter IDs and battery states
	- Eg. "wh80-&lt;state&gt;,wh41ch1-&lt;state&gt;,wh41ch2-&lt;state&gt;"
	- Where `<state>` is "LOW" or "0" or "1" depending on what the sensor sends
- New web tag `<#MonthRainfall>` which returns the rainfall total for the current month by default
	- Takes optional parameters `y=YYYY` and `m=MM` (both must be specified) to return the total rainfall for specified month in the specified year
	- Eg. `<#MonthRainfall y=2018 m=10>`
- Support for Ecowitt WS90 piezo IsRaining status to trigger MX IsRaining.
	- Currently only supported with a WS90/WS85 connected to a GW2000 (Sept. 2024). This value is being added to more stations as they get firmware updates.
- Two new web tags `<#NewRecordAlarm>` and `<#NewRecordAlarmMessage>`
	- NewRecordAlarm somewhat replicates the existing #newrecord web tag but is also controlled by the alarm being enable/disabled
	- NewRecordAlarmMessage displays the last new record alarm text message
- Old MD5 hash files are now deleted on startup
- New data viewer where you can query daily data in all sorts of flexible ways. See *Records > Daily Data Query*
- New web tag `<#DayFileQuery>` which allows flexible querying of the day file.
	- Please read the separate documention (`/MXutils/QueryDayFile.md`) for more details
- Added a script `/MXutils/linux/Fix_FineOffset_USB.sh` to fix Fine Offset USB stations

### Changed

- Davis WLL/Davis Cloud stations now use the WL.com subscription level to determine if they use WL.com as a logger
- The Station Settings screen now does a two-stage selection: First the manufacturer, then the station model. This shortens the long and list to select from.
- AI2 dashboard now shows some Davis WLL hardware information
- External Programs now sets the working directory to the location of the executable/script rather than the Cumulus MX home directory
- Latest AI2 updates applied
- Updates.txt is now `CHANGELOG.md`

### Fixed

- Davis Cloud stations in endless loop at startup if there is no historic data to process or access is denied
- Davis Cloud stations no longer continuously try to fetch history data if there is no Pro subscription
- WMR928 Station now correctly converts indoor temperatures to the user defined units
- Not logging PHP upload failures to the warning log
- Soil moisture units now follow the source
	- Example if you have a main station Davis with sensors 1 & 2 then their units will be cb; and you have Ecowitt extra sensors 3 & 4 then their units will be %
	- This does mean a change to the Units JSON and the graph scripts for the default web site. A re-upload of `/js/cumuluscharts.js` and `/js/selectachart.js` will be required
- Fix Davis Cloud Station continually attempting to download history data on error
- Fix a lurking problem with the `today.ini` and `yesterday.ini` files that has been there from day 0. Times are now stored as a full date/time
- Fix crash in Ecowitt getting station firmware version in some circumstances

### Package Updates

- SQLite: Reverted to v2.1.8 pending fix from author
- MQTTnet
- FluentFTP
- ServiceStack.Text
- SixLabors.ImageSharp

---

## [4.1.3 \[b4028\] - 2024-08-20][6]

### New

- New web tag `<#stationId>` which returns the internal station number used by CMX to determine the station type
- For Davis WLL and WeatherLink Cloud stations you can now specify the station identifier using the stations UUID instead of the numeric Id. The UUID is simpler to find
	as it forms part of the URL of every web page related to your station on weatherlink.com

### Changed

No changes

### Fixed

- The Cumulus MX version comparison with latest online at startup and daily
- Fix CMX version check when no betas are available on GitHub repo
- Davis Cloud Station can now accurately determine the current conditions update rate
- Fix Davis WLL (and others) creating erroneous wind speed spike warnings
- Alternative Interface 2 - Davis reception stats display incorrectly
- Davis Cloud Station (VP2) now correctly displays the Davis ET values when "Cumulus calculates ET" is not enabled
	- Note: If "Cumulus calculates ET" is not enabled the last hours ET every day will be accumulated in the first hour of the following day
- Davis WLL, and Davis Cloud stations, fixed a problem where the rollover would not be performed if historic data was not available and MX was stopped before the rollover and restarted after
- Improved Ctrl-C shutdown of Cumulus MX for Davis VP2 stations when they are failing to connect with the station
- Fix Ecowitt firmware check when running test firmware

### Package Updates

- SixLabors.ImageSharp
- FluentFTP
- MailKit
- NReco.Logging.File
- ServiceStack.Text
- SSH.Net
- SQLite

---

## [4.1.2 \[b4027\] - 2024-07-23][5]

### New

- Adds wind run to the dashboard "now" page
- Adds support for the format parameter to the `<#ProgramUpTime>` and `<#SystemUpTime>` web tags
	- The format syntax is different from date/time web tags as these two tags use a elapsed time.
	- For Custom format specifiers see: [Custom TimeSpan formats](https://learn.microsoft.com/en-us/dotnet/standard/base-types/custom-timespan-format-strings)
	- For Standard format specifiers see: [Standard TimeSpan formats](https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-timespan-format-strings)
	- The default output is generated using the format string `"{0:%d} days {0:%h} hours"`
	- You can customise this like this example: `<#SystemUpTime format="{0:%d}d {0:%h}h {0:%m}m">`  >> "12d 9h 46m"
- New web tag `<#AnnualRainfall>`
	- Defaults to the current year if no year is specified, so is equivalent to the preferred web tag `<#ryear>`
	- Accepts a tag parameter of `y=nnnn`, which will return the total rainfall for the specified year. Eg. `<#AnnualRainfall y=2021>`

### Changed

- Daily backup now runs asynchronously to prevent it stopping MX continue to run

### Fixed

- Davis VP2 connection type being decoded from Cumulus.ini incorrectly
- Add missing knots input to JSON station
- Solar W/m2 should use superscript in dashboard
- Cumulus Calculates SLP giving a spike on start-up with the following stations: Ecowitt Local API, Davis Cloud Station, Ecowitt Cloud Station, HTTP Ambient, HTTP Ecowitt
- Add missing wind run units and extra space in humidity % in ai2 dashboard
- Remove UV/Solar missing data messages from Davis Cloud (VP2)
- A new version of ***MigrateData3to4*** (1.0.3) to fix issues migrating the day file
- Negative 0.0 appearing when no rainfall has occurred
- Davis Cloud Station wind processing changed, instead of MX trying to calculate an average wind speed, MX now uses the wind speed data from Davis directly.<br>
	The data granularity from the cloud is not enough for the average to be calculated.

---

## [4.1.1 \[b4025\] - 2024-06-19][4]

### New

No new features

### Changed

No changes

### Fixed

- Davis VP2/Vue raincounter reset problems
- Another raincounter reset issue that has been lurking
- Wizard made Ecowitt API key and secret mandatory
- Fix for FTP overwrite performing delete + create of remote file

---

## [4.1.0 \[b4024\] - 2024-06-05][3]

### New

- HTTP (Ecowitt) station now accepts the data via a simple GET url as well as POST
- Cumulus now calculates the AQi for Ecowitt PM and CO₂ sensors
	- New web tags:

	`<#AirQualityIdx[1-4]>`, `<#AirQualityAvgIdx[1-4]>`<br>
	`<#CO2_pm2p5_aqi>`, `<#CO2_pm2p5_24h_aqi>`<br>
	`<#CO2_pm10_aqi>`, `<#CO2_pm10_24_aqi>`

- Add new pressure units option of kilopascal (kPa)
- New station type added: JSON Data Input, marked as "experimental" for now, but testing so far has been successful
	- Accepts data in a JSON format defined in `MXutils/WeatherStationInput.jsonc`
	- Input mechanism is via:
		- Named file
		- HTTP POST to `http://[CMX_IP_Address]:8998/station/json`
		- MQTT using a named topic
- Locale Strings now has settings for the default record date/time text

### Changed

- Removed option for WOW catch-up, it isn't supported by WOW
- Moved the log file header info files to the `MXutils/fileheaders` folder

### Fixed

- Temperature Sum graph data when Sum0 is the only selected range
- Fix `<#NewBuildAvailable>` and `<#NewBuildNumber>` web tags
- Fix for Davis VP2 consoles losing todays rainfall on a full power cycle
- Exception when enabling real-time FTP whilst running and FTP logging is enabled
- Davis WLL now fires a single "sensor contact lost" warning message + contact restored
- Fix for multiple realtime FTP log-ins being attempted in parallel
- Alarm actions errored if the action parameter field is empty

### Package Updates

- MQTTnet
- MailKit
- BouncyCastle

---

## [4.0.1 \[b4023\] - 2024-05-16][2]

### New

- There is now a 32 Windows specific version of executable - `CumulusMX32.exe`
	- The same applies to `MigrateData3to4` and `CreateMissing`

### Changed

- Removed the experimental Gmail OATH2 authentication method
- Third party uploads now have retries and the timeout increased to 30 seconds


### Fixed

- Fixed Spike handling for outdoor temperature
- Fixed David Cloud (VP2) station sometimes not decoding dew point, adds indoor temp/hum decode
- The -install option now works on 32 bit Windows

---

## [4.0.0 \[b4022\] - 2024-05-11][1]

Initial release of Cumulus MX which now runs under Microsoft .NET 8.0 and removes the requirement for the Mono runtime environment on Linux.

### New

- Moon Image now supports transparent shadows
- The -install/-unistall command line switches now support both Windows and Linux
	- Under Linux run<br>
	`sudo dotnet CumulusMX.dll -install -user <username> [-port <port-number>] [-lang <lang-code>] [-servicename <service-name>]`
	- Windows install-as-a-service now self-elevates and requests UAC
- Implements encryption of the credentials in the cumulus.ini file
	- This requires a new file in the root folder called `UniqueId.txt`
	- You **must** copy this `UniqueId.txt` file when you copy the `cumulus.ini` file to new installs, otherwise your sensitive information will not decrypt and you will have to enter it again
- Experimental Gmail OATH 2.0 authentication
- New web tag for the average temperature of the previous 24 hours from now: `<#TempAvg24Hrs>`
- Cumulus backups are now zipped
- Add Enable option to Extra Web Files so you can now save entries but not have them active
- Ecowitt - added firmware update check on start-up and once a day at 13:00
	- New Firmware Alarm to support this
	- New web tag `<#FirmwareAlarm>`
- Adds new web tags for temperature means<br>
	`<#ByMonthTempAvg mon=[1-12]>`<br>
    Mean for requested month over the entire history. Omit the `mon` parameter for the current month<br>
	`<#MonthTempAvg m=[1-12] y=[YYYY]>`<br>
    Mean for the requested specific month. Omit the parameters for the current month<br>
	`<#YearTempAvg y=[YYYY]>`<br>
    Mean for the requested year. Omit the y parameter for the current year
- Add "MX calculates Sea Level Pressure"
	- Applies to HTTP Ecowitt, HTTP Ambient, GW1000, Ecowitt Cloud, FO, Davis Cloud WLC stations
	- When enabled, the pressure calibration is applied to the raw station pressure
	- Check your station pressure (Absolute) calibration!
- Adds true Altimeter Pressure calculation to GW1000, Ecowitt HTTP, Ecowitt Cloud
	- Check your station pressure (Absolute) calibration!
- Added localisation of records web tag date/time formats

### Changed

- Now **requires** Microsoft .Net 8.0 rather than mono to run under Linux and MacOS
- All data files are now written/read as invariant - dayfile, monthly log files, extra log files, AirLink, and custom log files
	- NOTE: Custom log files may require the user to alter their configuration to use comma separators and add the `rc=y` parameter to numeric web tags
- Monthly log files now renamed to `[yyyyMM]log.txt` to remove localised month name - and now sortable in the file system!
- Added `MigrateData3to4` utility.
	Basic workflow:
		- Clean install v4
		- Copy v3 Cumulus.ini to root
		- Copy v3 `/data` and `/Reports` folders to v4 install
		- Rename the `/data` folder to `/datav3`
		- Run `MigrateData3to4`
		- Done!
- Removed previously deprecated web tags
	`CO2-24h, CO2-pm2p5, CO2-pm2p5-24h, CO2-pm10, CO2-temp, CO2-hum`
- Loading dayfile now continues on error and reports total errors - only the first 20 errors are logged
- You now only set the Ecowitt MAC/IMEI address in one place for the various station types
	- In Local API settings for GW1000 type
	- In Cloud Access API for Cloud and HTTP station types

### Fixed

- Problems when using a 9am rollover in the records editors for values from the monthly log files
- Select-a-Period charts not respecting the interval dates: Air Quality, CO₂, Soil Moisture, Leaf Wetness
- Calibration Limits not changing when the user changes units - eg initial install
- Potential fix for corruption at the end of all data log files when shutting down
- Error that the username is not set when sending email to a server that requires no authentication
- Improvement to GW1000 API reconnects
- Improved web socket initial connection to send data immediately on dashboard/now/gauges connection
- Fix for soil moisture conversion from percentage to cb in Weather Cloud uploads
- Reload dayfile can now only be run as a single instance
- Improvements to Davis WLL wind handling when:
	- Transitioning from catch-up to live running
	- No broadcasts are received
- Davis WLL improved recovery from loss of broadcast messages
- Spike/limit improvements


[1]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4022
[2]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4023
[3]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4024
[4]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4025
[5]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4027
[6]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4028
[7]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4039
[8]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4043
[9]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4063
[10]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4064
[11]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4067
[12]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4070
[13]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4083
[14]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4084
[15]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4085
[16]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4086
[17]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4087
[18]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4088
[19]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4102
[20]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4103
[21]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4104
[22]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4105
[23]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4120
[24]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4121
[25]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4122
[26]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4127
[27]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4128
[28]: https://github.com/cumulusmx/CumulusMX/releases/tag/b4129
[29]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5001
[30]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5002
[31]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5006
[32]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5008
[33]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5010
[34]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5011
[35]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5012
[36]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5016
[37]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5026
[38]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5027
[39]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5029
[40]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5031
[41]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5032
[42]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5033
[43]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5034
[44]: https://github.com/cumulusmx/CumulusMX/releases/tag/b5035
