// UWP entry point. Only the packaged desktop companion owns global hotkeys.
#include <windows.h>
#include <winrt/Windows.Foundation.h>
#include <winrt/Windows.Foundation.Collections.h>
#include <winrt/Windows.ApplicationModel.h>
#include <winrt/Windows.ApplicationModel.Activation.h>
#include <winrt/Windows.System.UserProfile.h>
#include <winrt/Windows.Storage.h>
#include <winrt/Windows.UI.Core.h>
#include <winrt/Windows.UI.ViewManagement.h>
#include <winrt/Windows.UI.Xaml.h>
#include <winrt/Windows.UI.Xaml.Controls.h>
#include <winrt/Windows.UI.Xaml.Controls.Primitives.h>
#include <winrt/Windows.UI.Xaml.Markup.h>
#include <winrt/Windows.UI.Xaml.Navigation.h>
#include <winrt/Windows.UI.Xaml.Interop.h>
#include <string_view>

using namespace winrt;
using namespace Windows::ApplicationModel;
using namespace Windows::UI::Xaml;
using namespace Windows::UI::Xaml::Controls;

struct App : ApplicationT<App>
{
    bool chinese = false;
    bool launching = false;
    TextBlock status{ nullptr };
    StackPanel choices{ nullptr };

    struct Option { wchar_t const* group; wchar_t const* zh; wchar_t const* en; };
    static constexpr Option styles[] = {
        { L"WindowsDefault", L"Windows 默认", L"Windows default" },
        { L"Windows10", L"Windows 10 · Metro（左上角）", L"Windows 10 style · Top left" },
        { L"Windows11", L"Windows 11（Win11 原生 / Win10 模拟）", L"Windows 11 · Native on Windows 11" },
        { L"ModernFlyouts", L"ModernFlyouts（自定义布局）", L"ModernFlyouts · Custom layout" },
        { L"None", L"无", L"None" }
    };

    void Refresh()
    {
        auto values = Windows::Storage::ApplicationData::Current().LocalSettings().Values();
        auto read = [&](hstring key, hstring fallback) {
            return values.HasKey(key) ? unbox_value_or<hstring>(values.Lookup(key), fallback) : fallback;
        };
        auto selected = read(L"FlyoutStyle", L"");
        if (selected.empty())
        {
            selected = read(L"DefaultFlyout", L"ModernFlyouts");
            if (selected == L"ModernFlyouts" && read(L"UseClassicLayout", L"True") == L"True")
                selected = L"Windows10";
        }
        unsigned i = 0;
        for (auto const& style : styles)
            choices.Children().GetAt(i++).as<RadioButton>().IsChecked(selected == style.group);
    }

    fire_and_forget Launch(hstring group)
    {
        auto lifetime = get_strong();
        if (launching) co_return;
        launching = true;
        choices.IsHitTestVisible(false);
        try
        {
            co_await FullTrustProcessLauncher::LaunchFullTrustProcessForCurrentAppAsync(group);
            status.Text(group == L"Exit"
                ? (chinese ? L"已发送退出请求。选择样式可重新启动浮层。" : L"Exit requested. Choose a style to start again.")
                : (chinese ? L"按音量键或媒体键查看浮层。" : L"Press a volume or media key to see the flyout."));
        }
        catch (hresult_error const& e)
        {
            status.Text(e.message());
            Refresh();
        }
        choices.IsHitTestVisible(true);
        launching = false;
    }

    // Start-menu activation opens the original full settings window. The optional
    // quick view is retained for explicit /quick activations only.
    fire_and_forget OpenSettings()
    {
        auto lifetime = get_strong();
        if (launching) co_return;
        launching = true;
        try
        {
            co_await FullTrustProcessLauncher::LaunchFullTrustProcessForCurrentAppAsync(L"Settings");
            Application::Current().Exit();
        }
        catch (hresult_error const& error)
        {
            launching = false;
            auto window = Window::Current();
            TextBlock message;
            message.Margin({ 24, 24, 24, 24 });
            message.TextWrapping(TextWrapping::Wrap);
            message.Text(hstring(L"ModernFlyouts · ") + error.message());
            window.Content(message);
            window.Activate();
        }
    }

    void OnLaunched(Activation::LaunchActivatedEventArgs const& args)
    {
        if (args.PrelaunchActivated()) return;
        if (args.Arguments() != L"/quick")
        {
            OpenSettings();
            return;
        }
        auto window = Window::Current();
        try
        {
            ShowManager(window);
        }
        catch (hresult_error const& error)
        {
            // Keep a diagnostic visible even if the manager's markup or settings fail.
            TextBlock message;
            message.Margin({ 24, 24, 24, 24 });
            message.TextWrapping(TextWrapping::Wrap);
            wchar_t code[16]{};
            swprintf_s(code, L"0x%08X", static_cast<unsigned>(error.code().value));
            message.Text(hstring(L"ModernFlyouts · ") + code + L"\n" + error.message());
            window.Content(message);
            window.Activate();
        }
    }

    void ShowManager(Window const& window)
    {
        if (!window.Content())
        {
            using namespace Windows::UI::ViewManagement;
            ApplicationView::PreferredLaunchViewSize({ 500, 590 });
            ApplicationView::PreferredLaunchWindowingMode(ApplicationViewWindowingMode::PreferredLaunchViewSize);
            auto language = Windows::System::UserProfile::GlobalizationPreferences::Languages().GetAt(0);
            chinese = std::wstring_view(language).substr(0, 2) == L"zh";
            auto root = Markup::XamlReader::Load(LR"(
                <ScrollViewer xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                              xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                              Background="{ThemeResource ApplicationPageBackgroundThemeBrush}">
                    <StackPanel MaxWidth="600" Padding="28,24,28,24">
                        <StackPanel Orientation="Horizontal" Spacing="14">
                            <Image Width="48" Height="48" Source="ms-appx:///Images/Square44x44Logo.png" />
                            <StackPanel>
                                <TextBlock FontSize="22" FontWeight="SemiBold" Text="ModernFlyouts" />
                                <TextBlock x:Name="Build" FontSize="13" Opacity="0.72" />
                            </StackPanel>
                        </StackPanel>
                        <TextBlock x:Name="Heading" Margin="0,28,0,12" FontSize="18" FontWeight="SemiBold"/>
                        <Border Background="{ThemeResource SystemControlBackgroundBaseLowBrush}"
                                CornerRadius="10" Padding="16,8">
                            <StackPanel x:Name="Choices" />
                        </Border>
                        <TextBlock x:Name="Status" TextWrapping="Wrap" Margin="0,18,0,18" Opacity="0.78"/>
                        <StackPanel Orientation="Horizontal" Spacing="10">
                            <Button x:Name="Settings" Style="{ThemeResource AccentButtonStyle}" />
                            <Button x:Name="Exit" />
                        </StackPanel>
                    </StackPanel>
                </ScrollViewer>)").as<FrameworkElement>();
            auto version = Package::Current().Id().Version();
            root.FindName(L"Build").as<TextBlock>().Text(to_hstring(version.Major) + L"." +
                to_hstring(version.Minor) + L".0-beta." + to_hstring(version.Build));
            root.FindName(L"Heading").as<TextBlock>().Text(chinese ? L"默认浮出控件" : L"Default flyout");
            status = root.FindName(L"Status").as<TextBlock>();
            choices = root.FindName(L"Choices").as<StackPanel>();
            for (auto const& style : styles)
            {
                RadioButton radio;
                radio.GroupName(L"Style");
                radio.MinHeight(44);
                radio.Content(box_value(hstring(chinese ? style.zh : style.en)));
                radio.Click([this, group = style.group](auto const&, auto const&) { Launch(group); });
                choices.Children().Append(radio);
            }
            for (auto const& name : { L"Settings", L"Exit" })
            {
                auto button = root.FindName(name).as<Button>();
                bool settings = std::wstring_view(name) == L"Settings";
                button.Content(box_value(hstring(settings ? (chinese ? L"详细设置" : L"Settings")
                                                        : (chinese ? L"退出浮层" : L"Exit flyout"))));
                button.Click([this, name](auto const&, auto const&) { Launch(name); });
            }
            window.Content(root);
            window.Activated([this](auto const&, auto const& e) {
                if (!launching && e.WindowActivationState() != Windows::UI::Core::CoreWindowActivationState::Deactivated)
                    Refresh();
            });
        }
        Refresh();
        window.Activate();
        Launch(L"Start");
    }
};

int __stdcall wWinMain(HINSTANCE, HINSTANCE, PWSTR, int)
{
    // UWP starts in an MTA. XAML creates its own UI apartment and calls the
    // initialization callback there. A desktop STA here fails with RPC_E_WRONG_THREAD.
    try
    {
        init_apartment(apartment_type::multi_threaded);
        Application::Start([](auto const&) { make<App>(); });
        return 0;
    }
    catch (hresult_error const& error)
    {
        return error.code().value;
    }
}
