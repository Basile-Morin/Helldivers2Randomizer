$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$sourcePath = Join-Path $PSScriptRoot 'images.png'
$iconPath = Join-Path $PSScriptRoot 'images.ico'
$source = $bitmap = $graphics = $png = $stream = $writer = $null

try {
    $source = [System.Drawing.Image]::FromFile($sourcePath)
    $bitmap = New-Object System.Drawing.Bitmap 256, 256, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.Clear([System.Drawing.Color]::Transparent)
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality

    # Center the image without stretching it.
    $scale = [Math]::Min(256.0 / $source.Width, 256.0 / $source.Height)
    $width = [int][Math]::Round($source.Width * $scale)
    $height = [int][Math]::Round($source.Height * $scale)
    $x = [int][Math]::Floor((256 - $width) / 2)
    $y = [int][Math]::Floor((256 - $height) / 2)
    $graphics.DrawImage($source, $x, $y, $width, $height)

    $png = [System.IO.MemoryStream]::new()
    $bitmap.Save($png, [System.Drawing.Imaging.ImageFormat]::Png)

    # Write an ICO header followed by the embedded PNG.
    $stream = [System.IO.File]::Create($iconPath)
    $writer = [System.IO.BinaryWriter]::new($stream, [System.Text.Encoding]::UTF8, $true)
    $writer.Write([UInt16]0)       # reserved
    $writer.Write([UInt16]1)       # icon type
    $writer.Write([UInt16]1)       # image count
    $writer.Write([Byte]0)         # width 256
    $writer.Write([Byte]0)         # height 256
    $writer.Write([Byte]0)         # palette
    $writer.Write([Byte]0)         # reserved
    $writer.Write([UInt16]1)       # color planes
    $writer.Write([UInt16]32)      # bits per pixel
    $writer.Write([UInt32]$png.Length)
    $writer.Write([UInt32]22)      # image data offset
    $writer.Write($png.ToArray())
}
finally {
    foreach ($resource in $writer, $stream, $png, $graphics, $bitmap, $source) {
        if ($resource) { $resource.Dispose() }
    }
}
