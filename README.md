<div align="center">
  <img src="assets/pinside.png" width="108" alt="Pinside’s smiling red cat">
  <h1>Pinside</h1>
  <p>A little Pinterest window that sits beside your work.</p>
  <p><a href="https://github.com/xnxv/Pinside/releases/latest/download/Pinside-Setup-x64.msi"><img alt="Download Pinside for Windows x64" src="https://img.shields.io/badge/Download_for_Windows-x64-E60023?style=for-the-badge"></a></p>
  <p><a href="https://github.com/xnxv/Pinside/releases/latest">Release notes</a> · <a href="#getting-started">Getting started</a> · <a href="#uninstall">Uninstall</a></p>
</div>

Keep a mood board next to your canvas, browse your home feed, or let ideas drift by while you draw. Pinside opens Pinterest in a compact Windows app with a few extra controls above the page.

## Getting started

1. [Download Pinside-Setup-x64.msi](https://github.com/xnxv/Pinside/releases/latest/download/Pinside-Setup-x64.msi) and double-click it.
2. Choose **Install**, then **Finish**. Open the red cat from your desktop or Start menu.
3. Sign in with your Pinterest email and password, or use **Continue with QR code**.

**Usually sign in with Google?** Sign in to the Pinterest mobile app with Google first. Connect your phone and PC to the same Wi-Fi, select **QR or email** in Pinside, and scan Pinterest’s QR code with your phone camera. Confirm on your phone. [Pinterest’s login guide](https://help.pinterest.com/en/article/log-in-and-out-of-pinterest)

Google sign-in in a separate browser only signs you in there. Pinside cannot receive that session. **Use browser** opens a fresh Pinterest login page in your default browser.

Built for 64-bit Windows 10 and 11. The installer includes .NET. If your PC needs it, Microsoft provides the [WebView2 Evergreen Runtime](https://developer.microsoft.com/microsoft-edge/webview2/). This release is unsigned, so Windows may show an unknown-publisher prompt.

## Meet the toolbar

- **Play / Pause** scrolls the feed slowly. Open a pin to pause, or tap **Save** to keep scrolling.
- **Sun / Moon** switches between light and dark. Pinside remembers your choice.
- **Pin** keeps your window above other apps.
- **Left / Right** docks Pinside against the edge of your main display and turns on always-on-top. Tap the pin to turn it off.
- **Back, Home and Reload** take you back, return to the feed, or refresh the page.

## Uninstall

Close Pinside. Open **Windows Settings → Apps → Installed apps** (or **Apps & features**), find **Pinside**, and choose **Uninstall**.

Your Pinterest boards stay on Pinterest. The local browser session and theme are kept in `%LOCALAPPDATA%\PinSide` for reinstalls. To clear them, sign out before uninstalling or remove that folder after closing the app.

## Build from source

On Windows x64 with the .NET 10 SDK and WebView2 installed, run `dotnet run --project PinSide.csproj`. To build the MSI, use PowerShell 7 and the [WiX 3.14.1 binaries](https://github.com/wixtoolset/wix3/releases/tag/wix3141rtm).

```powershell
./installer/build.ps1 -WixBin C:\Tools\wix
```

The installer lands in `dist/Pinside-Setup-x64.msi`.

<hr>
<p align="center"><sub>Pinside is an independent project by <a href="https://github.com/xnxv">xnxv</a>. Pinterest is a trademark of its owner. Pinside uses the Pinterest website and has no affiliation with Pinterest.</sub></p>
