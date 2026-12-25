$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Force obj | Out-Null
$image=[Drawing.Image]::FromFile("$PWD\icon.png")
$sizes=16,24,32,48,64,128,256
$writer=[IO.BinaryWriter]::new([IO.File]::Create("$PWD\obj\SuperZip.ico"))
$writer.Write([uint16]0)
$writer.Write([uint16]1)
$writer.Write([uint16]$sizes.Count)
$data=[IO.MemoryStream]::new()
foreach($size in $sizes){
    $bmp=[Drawing.Bitmap]::new($image,$size,$size)
    $offset=$data.Length
    $png=[IO.MemoryStream]::new()
    $bmp.Save($png,[Drawing.Imaging.ImageFormat]::Png)
    $png.WriteTo($data)
    $writer.Write([uint32](($size % 256)*257))
    $writer.Write([uint16]1)
    $writer.Write([uint16]32)
    $writer.Write([uint32]$png.Length)
    $writer.Write([uint32](6+16*$sizes.Count+$offset))
    $bmp.Dispose()
    $png.Dispose()
}
$writer.Write($data.ToArray())
$writer.Dispose()
$image.Dispose()
$data.Dispose()
