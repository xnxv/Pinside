param(
    [Parameter(Mandatory)] [string]$WixBin,
    [switch]$SkipPublish
)
$ErrorActionPreference = 'Stop'
$WixBin = (Resolve-Path $WixBin).Path
Push-Location "$PSScriptRoot/.."
try {
    if (!$SkipPublish) {
        dotnet publish PinSide.csproj -c Release -r win-x64 --self-contained true -o dist/payload `
            -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=false `
            -p:EnableCompressionInSingleFile=true
        if ($LASTEXITCODE) { throw 'Publish failed' }
    }
    $assets = Get-Content obj/project.assets.json -Raw | ConvertFrom-Json
    $packages = $assets.packageFolders.PSObject.Properties.Name
    $paths = @($assets.libraries.PSObject.Properties.Name)
    foreach ($dependency in $assets.project.frameworks.PSObject.Properties.Value.downloadDependencies) {
        $paths += $dependency.name + '/' + $dependency.version.TrimStart('[').Split(',')[0]
    }
    $notices = foreach ($path in $paths) {
        if ($path -notmatch '^(Microsoft.Web.WebView2|Microsoft.(NETCore|WindowsDesktop).App.Runtime.win-x64)/') { continue }
        $folder = $packages | ForEach-Object { Join-Path $_ $path } |
            Where-Object { Test-Path $_ } | Select-Object -First 1
        if (!$folder) { throw "Missing package $path" }
        $path
        Get-ChildItem $folder -File | Where-Object Name -Match '^(license|notice|third-party-notices)(\.txt)?$' |
            ForEach-Object { Get-Content $_.FullName -Raw }
    }
    $notices | Set-Content dist/ThirdPartyNotices.txt -Encoding utf8
    & "$WixBin/candle.exe" -nologo -arch x64 -out dist/Pinside.wixobj installer/Pinside.wxs
    if ($LASTEXITCODE) { throw 'WiX compilation failed' }
    & "$WixBin/light.exe" -nologo -sval -out dist/Pinside-Setup-x64.msi dist/Pinside.wixobj
    if ($LASTEXITCODE) { throw 'WiX linking failed' }
} finally {
    Pop-Location
}
