# VirusTotal Context Menu - Right click on a file to scan it.

### Modifications in this fork
This is a fork of [Genbox/VirusTotalContextMenu](https://github.com/Genbox/VirusTotalContextMenu) with two changes:

* **Configurable browser opening mode:** Added a prompt during registration allowing users to choose between:
  * **Confirmation popup (`Yes`):** Shows a summary window with detection counts and last scan date before asking whether to open the report in the browser.
  * **Direct opening (`No`):** Opens detailed scan results immediately in the default browser.
  <br><img src="https://i.ibb.co/ynGqrSN6/Browser-Opening-Mode.png" alt="Browser opening mode selector" width="391">
  
* **Updated icon:** Replaced the original icon (which appeared pixelated in the context menu) with the current official VirusTotal logo so it stays sharp and properly scaled.
  <br><img src="https://i.ibb.co/SDGCPwfy/Context-menu.png" alt="Context menu preview" width="299">

---

### Features
* Based on VirusTotalNet (https://github.com/Genbox/VirusTotalNet) to get reports and scanning the files.

### How to use
1. Download the latest release from https://github.com/Genbox/VirusTotalContextMenu/releases
2. Unpack the ZIP file to where you want the application. It is portable.
3. Get an API key from VirusTotal.com and put it inside appsettings.json
4. Register the context menu handler by right-clicking the VirusTotalContextMenu.exe file and select "Run as Administrator"
5. Now you can right-click any file an select "VT Scan" to scan it using VirusTotal

### Notes
* You can use VirusTotalContextMenu.exe "--register" and "--unregister" command line arguments as well.
* VirusTotal limits the number of requests to 4 per minute.
* VirusTotal also limits the file size to 32 MB.
* It sends your file to VirusTotal if they don't already have it.
