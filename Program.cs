using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

sealed class PinSide : Window
{
    const string Home = "https://www.pinterest.com/";
    const string Login = Home + "login/";
    readonly StackPanel loginHelp = new() { Visibility = Visibility.Collapsed, Margin = new Thickness(12, 4, 12, 10) };
    static readonly string Data = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PinSide");
    readonly WebView2 web = new();
    readonly DockPanel bar = new() { Margin = new Thickness(6, 5, 6, 5) };
    readonly TextBlock notice = new() { Margin = new Thickness(12), TextWrapping = TextWrapping.Wrap };
    readonly Button theme, pin, back, scroll;
    bool dark = File.Exists(Path.Combine(Data, "dark"));
    bool ready;

    [STAThread]
    static void Main() => new Application().Run(new PinSide());

    PinSide()
    {
        Title = "Pinside  ·  Pinterest";
        Width = 540;
        Height = Math.Min(850, SystemParameters.WorkArea.Height);
        MinWidth = 380;
        MinHeight = 350;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        var layout = new DockPanel();
        Content = layout;
        DockPanel.SetDock(bar, Dock.Top);
        layout.Children.Add(bar);
        DockPanel.SetDock(loginHelp, Dock.Top);
        layout.Children.Add(loginHelp);
        loginHelp.Children.Add(new TextBlock {
            Text = "Google sign-in stays in your browser. To sign in here, use Pinterest’s QR code or your Pinterest email and password.",
            TextWrapping = TextWrapping.Wrap
        });
        var actions = new WrapPanel();
        loginHelp.Children.Add(actions);
        void AddChoice(string label, Action action)
        {
            var button = new Button { Content = label, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 8, 6, 0) };
            button.Click += (_, _) => {
                loginHelp.Visibility = Visibility.Collapsed;
                action();
            };
            actions.Children.Add(button);
        }
        AddChoice("QR or email", () => web.CoreWebView2.Navigate(Login));
        AddChoice("Use browser", () => LaunchBrowser(new Uri(Login)));
        AddChoice("Dismiss", () => { });
        DockPanel.SetDock(notice, Dock.Top);
        layout.Children.Add(notice);
        layout.Children.Add(web);
        back = Tool("\uE72B", "Back", () => { if (web.CanGoBack) web.GoBack(); });
        UpdateBack();
        Tool("\uE80F", "Pinterest home", () => web.Source = new Uri(Home));
        Tool("\uE72C", "Reload", () => { if (ready) web.Reload(); });
        scroll = Tool("\uE768", "Start auto-scroll", () => {
            if (ready) web.CoreWebView2.PostWebMessageAsString("toggle-scroll");
        });
        Tool("\uE974", "Dock right and stay on top", () => DockSide(true), Dock.Right);
        Tool("\uE973", "Dock left and stay on top", () => DockSide(false), Dock.Right);
        pin = Tool("\uE718", "Always on top", () => SetPinned(!Topmost), Dock.Right);
        theme = Tool("", "Switch light or dark mode", ToggleTheme, Dock.Right);
        bar.Children.Add(new Border());
        Paint();
        ShowNotice("Opening Pinterest…");
        Loaded += async (_, _) => await StartBrowser();
        Closed += (_, _) => web.Dispose();
    }

    Button Tool(string icon, string label, Action action, Dock side = Dock.Left)
    {
        var button = new Button {
            Content = icon, ToolTip = label, Width = 38, Height = 34,
            BorderThickness = new Thickness(0), Background = Brushes.Transparent,
            FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 16
        };
        System.Windows.Automation.AutomationProperties.SetName(button, label);
        button.Click += (_, _) => action();
        DockPanel.SetDock(button, side);
        bar.Children.Add(button);
        return button;
    }

    void UpdateBack()
    {
        back.IsHitTestVisible = web.CanGoBack;
        back.Focusable = web.CanGoBack;
        back.Opacity = web.CanGoBack ? 1 : .35;
    }

    void ShowScrolling(bool active)
    {
        scroll.Content = active ? "\uE769" : "\uE768";
        string label = active ? "Pause auto-scroll" : "Start auto-scroll";
        scroll.ToolTip = label;
        System.Windows.Automation.AutomationProperties.SetName(scroll, label);
    }

    void SetPinned(bool enabled)
    {
        Topmost = enabled;
        pin.Content = enabled ? "\uE77A" : "\uE718";
        pin.ToolTip = enabled ? "Turn off always on top" : "Always on top";
        Paint();
    }

    void DockSide(bool right)
    {
        WindowState = WindowState.Normal;
        var area = SystemParameters.WorkArea;
        Width = Math.Clamp(area.Width * .32, 400, 600);
        Height = area.Height;
        Left = right ? area.Right - Width : area.Left;
        Top = area.Top;
        SetPinned(true);
    }

    void Paint()
    {
        Background = dark ? new SolidColorBrush(Color.FromRgb(29, 29, 32)) : Brushes.White;
        Foreground = dark ? Brushes.WhiteSmoke : Brushes.Black;
        foreach (var item in bar.Children)
            if (item is Button button) button.Foreground = Foreground;
        if (Topmost) pin.Foreground = dark ? Brushes.LightPink : Brushes.Crimson;
        theme.Content = dark ? "\uE706" : "\uE708";
        web.DefaultBackgroundColor = dark ? System.Drawing.Color.FromArgb(29,29,32) : System.Drawing.Color.White;
    }

    async void ToggleTheme()
    {
        dark = !dark;
        Paint();
        try {
            string marker = Path.Combine(Data, "dark");
            if (dark) File.WriteAllText(marker, "1");
            else File.Delete(marker);
        } catch (IOException) { ShowNotice("Couldn’t save the theme preference."); }
        if (ready) await ApplyTheme();
    }

    async Task ApplyTheme()
    {
        var core = web.CoreWebView2;
        core.Profile.PreferredColorScheme = dark ? CoreWebView2PreferredColorScheme.Dark
                                                 : CoreWebView2PreferredColorScheme.Light;
        try {
            await core.CallDevToolsProtocolMethodAsync("Emulation.setAutoDarkModeOverride",
                dark ? "{\"enabled\":true}" : "{\"enabled\":false}");
        } catch (Exception) {
            ShowNotice("Page colors follow Pinterest’s own theme on this runtime.");
        }
    }

    void ShowNotice(string message)
    {
        notice.Text = message;
        notice.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    bool OpenExternal(string address)
    {
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri)) return true;
        // Pinterest owns the OAuth callback. A detached popup cannot return
        // its result to WebView2, and Google disallows embedded OAuth.
        if (uri.IdnHost == "accounts.google.com") {
            loginHelp.Visibility = Visibility.Visible;
            return true;
        }
        if (uri.Scheme != "https" && uri.Scheme != "http") return true;
        if (uri.Scheme == "https" && (uri.Host == "pinterest.com" ||
            uri.Host.EndsWith(".pinterest.com", StringComparison.OrdinalIgnoreCase))) return false;
        LaunchBrowser(uri);
        return true;
    }

    static void LaunchBrowser(Uri uri)
    {
        try { Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception) { MessageBox.Show("Couldn’t open the default browser."); }
    }

    async Task StartBrowser()
    {
        try {
            Directory.CreateDirectory(Data);
            var environment = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Data, "Browser"));
            await web.EnsureCoreWebView2Async(environment);
            var core = web.CoreWebView2;
            await core.AddScriptToExecuteOnDocumentCreatedAsync("""
                if (window === window.top && location.hostname.endsWith('.pinterest.com')) {
                    let frame = 0;
                    let previousTime, remainder, container, startPath;

                    function feedContainer() {
                        const pin = document.querySelector('[data-test-id="pin"]');
                        for (let el = pin?.parentElement; el && el !== document.body; el = el.parentElement) {
                            if (el.scrollHeight > el.clientHeight && /auto|scroll/.test(getComputedStyle(el).overflowY))
                                return el;
                        }
                        return document.scrollingElement;
                    }

                    function pauseScroll() {
                        cancelAnimationFrame(frame);
                        frame = 0;
                        window.chrome.webview.postMessage('scroll-paused');
                    }

                    function advance(time) {
                        if (location.pathname !== startPath) return pauseScroll();
                        if (!container?.isConnected) container = feedContainer();
                        // Keep fractional pixels between frames, even on high-refresh displays.
                        remainder += Math.min(100, time - previousTime) * 32 / 1000;
                        previousTime = time;
                        const pixels = Math.floor(remainder);
                        if (pixels && container) {
                            container.scrollBy({top: pixels, behavior: 'instant'});
                            remainder -= pixels;
                        }
                        frame = requestAnimationFrame(advance);
                    }

                    window.chrome.webview.addEventListener('message', event => {
                        if (event.data !== 'toggle-scroll') return;
                        if (frame) return pauseScroll();
                        container = feedContainer();
                        startPath = location.pathname;
                        previousTime = performance.now();
                        remainder = 0;
                        frame = requestAnimationFrame(advance);
                        window.chrome.webview.postMessage('scroll-active');
                    });

                    document.addEventListener('click', event => {
                        if (!frame || !(event.target instanceof Element)) return;
                        const target = event.target;
                        if (target.closest('button, [role="button"], [data-test-id*="save" i]')) return;
                        if (target.closest('a[href*="/pin/"], [data-test-id="pinrep-image"], [data-test-id="pin"] img'))
                            pauseScroll();
                    }, true);
                    window.addEventListener('pagehide', pauseScroll);

                    document.addEventListener('DOMContentLoaded', () => {
                        const style = document.createElement('style');
                        style.textContent = `
                            [data-test-id="header-profile"] img,
                            [data-test-id="pin"] img {
                                color-scheme: only light !important;
                            }
                        `;
                        document.head.append(style);

                        // A Home grid mounted in the sliver beside a drawer can keep
                        // its tiny layout even after Pinterest stretches it back out.
                        let pending;
                        function stretched() {
                            if (location.pathname !== '/') return false;
                            const image = document.querySelector('[data-test-id="pin"] img');
                            if (!image || !image.offsetWidth) return false;
                            const width = image.getBoundingClientRect().width;
                            return width > 105 && width > image.offsetWidth * 1.65;
                        }
                        function checkLayout() {
                            clearTimeout(pending);
                            pending = setTimeout(() => {
                                if (stretched()) location.reload();
                            }, 450);
                        }
                        // CSS transforms change the painted size without triggering
                        // ResizeObserver. Check once after panel transitions settle.
                        document.addEventListener('transitionend', checkLayout, true);
                        document.addEventListener('click', checkLayout, true);
                        window.addEventListener('resize', checkLayout);
                        new MutationObserver(checkLayout).observe(document.body, {
                            childList: true, subtree: true
                        });
                    }, {once: true});
                }
                """);
            core.HistoryChanged += (_, _) => UpdateBack();
            core.WebMessageReceived += (_, e) => {
                if (e.WebMessageAsJson == "\"scroll-active\"") ShowScrolling(true);
                if (e.WebMessageAsJson == "\"scroll-paused\"") ShowScrolling(false);
            };
            core.ContentLoading += (_, _) => ShowScrolling(false);
            core.NavigationStarting += (_, e) => e.Cancel = OpenExternal(e.Uri);
            core.NewWindowRequested += (_, e) => {
                e.Handled = true;
                if (string.IsNullOrEmpty(e.Uri) || e.Uri == "about:blank") {
                    loginHelp.Visibility = Visibility.Visible;
                    return;
                }
                if (!OpenExternal(e.Uri)) core.Navigate(e.Uri);
            };
            core.NavigationCompleted += (_, e) => {
                if (e.IsSuccess) ShowNotice("");
                else if (e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled)
                    ShowNotice("Pinterest couldn’t load. Check your connection and click Reload. " + e.WebErrorStatus);
            };
            ready = true;
            await ApplyTheme();
            core.Navigate(Home);
        } catch (Exception error) {
            ShowNotice("Couldn’t start Pinterest. Restart PinSide. " + error.Message);
        }
    }
}
