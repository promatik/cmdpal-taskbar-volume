# Draws every image of the package into TaskbarVolumeExtension/Assets, replacing what is there.
# The drawing is defined once, below, so change it here rather than editing the PNG files.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase

$assets = Join-Path $PSScriptRoot '..\TaskbarVolumeExtension\Assets'
New-Item -ItemType Directory -Force $assets | Out-Null
Get-ChildItem $assets -Filter *.png | Remove-Item

function New-Color([string]$hex) { [System.Windows.Media.ColorConverter]::ConvertFromString($hex) }

$white = [System.Windows.Media.Brushes]::White
$apps = [System.Windows.Media.SolidColorBrush]::new((New-Color '#5B45E0'))
$background = [System.Windows.Media.LinearGradientBrush]::new((New-Color '#2F9BFF'), (New-Color '#6A35DC'), 45)

function Add-Line($context, [string]$path, [double]$width, $fill) {
    $pen = [System.Windows.Media.Pen]::new($white, $width)
    $pen.StartLineCap = $pen.EndLineCap = $pen.LineJoin = 'Round'
    $context.DrawGeometry($fill, $pen, [System.Windows.Media.Geometry]::Parse($path))
}

# A speaker above a taskbar, on a 256 x 256 grid. The taskbar would blur at small sizes, so those
# get a larger speaker instead.
function Add-Icon($context, [bool]$small) {
    $context.DrawRoundedRectangle($background, $null, [System.Windows.Rect]::new(8, 8, 240, 240), 56, 56)
    if ($small) {
        Add-Line $context 'M 58,106 L 84,106 L 124,70 L 124,186 L 84,150 L 58,150 Z' 16 $white
        Add-Line $context 'M 164,92 A 48,48 0 0 1 164,164' 20 $null
        return
    }
    Add-Line $context 'M 74,92 L 92,92 L 120,66 L 120,144 L 92,118 L 74,118 Z' 12 $white
    Add-Line $context 'M 146,84 A 28,28 0 0 1 146,126' 13 $null
    Add-Line $context 'M 168,64 A 56,56 0 0 1 168,146' 13 $null
    $context.DrawRoundedRectangle($white, $null, [System.Windows.Rect]::new(44, 178, 168, 34), 12, 12)
    foreach ($x in 56, 80, 104) {
        $context.DrawRoundedRectangle($apps, $null, [System.Windows.Rect]::new($x, 187, 16, 16), 4, 4)
    }
}

# Writes a transparent image with the icon in the middle, at the given fraction of the height.
function Save-Image([string]$name, [int]$width, [int]$height, [double]$fraction) {
    $size = $height * $fraction
    $visual = [System.Windows.Media.DrawingVisual]::new()
    $context = $visual.RenderOpen()
    $context.PushTransform([System.Windows.Media.TranslateTransform]::new(($width - $size) / 2, ($height - $size) / 2))
    $context.PushTransform([System.Windows.Media.ScaleTransform]::new($size / 256, $size / 256))
    Add-Icon $context ($size -le 32)
    $context.Close()

    $bitmap = [System.Windows.Media.Imaging.RenderTargetBitmap]::new($width, $height, 96, 96, [System.Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [System.Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $file = [IO.File]::Create((Join-Path $assets "$name.png"))
    try { $encoder.Save($file) } finally { $file.Dispose() }
}

# Shown by Command Palette, which reads the file directly and does not pick a scale.
Save-Image 'Icon' 256 256 1

foreach ($scale in 100, 200, 400) {
    $factor = $scale / 100
    Save-Image "Square44x44Logo.scale-$scale" (44 * $factor) (44 * $factor) 1
    Save-Image "StoreLogo.scale-$scale" (50 * $factor) (50 * $factor) 1
    Save-Image "SmallTile.scale-$scale" (71 * $factor) (71 * $factor) 0.66
    Save-Image "Square150x150Logo.scale-$scale" (150 * $factor) (150 * $factor) 0.5
    Save-Image "LargeTile.scale-$scale" (310 * $factor) (310 * $factor) 0.5
    Save-Image "Wide310x150Logo.scale-$scale" (310 * $factor) (150 * $factor) 0.5
    Save-Image "SplashScreen.scale-$scale" (620 * $factor) (300 * $factor) 0.5
}

# Taskbar, Start and search, without a plate behind the icon in either theme.
foreach ($size in 16, 24, 32, 48, 256) {
    foreach ($form in '', '_altform-unplated', '_altform-lightunplated') {
        Save-Image "Square44x44Logo.targetsize-$size$form" $size $size 1
    }
}

"$((Get-ChildItem $assets -Filter *.png).Count) images written to $((Resolve-Path $assets).Path)"
