Add-Type -AssemblyName System.Drawing
$img=[Drawing.Bitmap]::new(2048,3072)
$g=[Drawing.Graphics]::FromImage($img)
$g.TextRenderingHint=[Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$g.Clear([Drawing.Color]::Transparent)
$fmt=[Drawing.StringFormat]::new()
$fmt.Alignment=[Drawing.StringAlignment]::Center
$chalk=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(243,237,218,180))
$red=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(234,248,122,82))
function MarkWall([int]$wall,[float]$x,[float]$y,[string]$text,[float]$size,[float]$angle,[bool]$blood=$false){
 $font=[Drawing.Font]::new("DFKai-SB",$size,[Drawing.FontStyle]::Regular,[Drawing.GraphicsUnit]::Pixel)
 $g.ResetTransform();$g.TranslateTransform(1024+235*$x,768*$wall+768-230*$y);$g.RotateTransform($angle)
 $g.DrawString($text,$font,$(if($blood){$red}else{$chalk}),0,0,$fmt)
 $font.Dispose()
}
MarkWall 0 0 2.87 "第  17  次    ／    醒來" 65 -3 $true
MarkWall 0 -2.98 1.38 "我來過這裡" 56 -5
MarkWall 0 -2.98 1.07 "字跡是我的。" 39 -6
MarkWall 0 2.8 2.35 "聽見了嗎？" 63 4
MarkWall 0 2.8 1.92 "牆裡有風。" 55 4 $true
MarkWall 0 2.8 1.53 "↑" 100 3
MarkWall 0 0 .52 "兩根針都停了，門才記起我。" 37 1
MarkWall 1 -1.15 2.69 "記憶保存程序   /   失敗" 59 2 $true
MarkWall 1 -.18 2.12 "收音機用我的聲音說話" 67 -2
MarkWall 1 .47 1.59 "可我從來沒錄過那段話。" 50 -1
MarkWall 1 2.89 1.14 "不要相信它" 53 -6 $true
MarkWall 2 .15 2.78 "她把相片放回書桌" 67 -4
MarkWall 2 .15 2.18 "每醒一次，位置就變一次。" 56 1
MarkWall 2 .11 1.32 "時間在左       位置在右" 54 3 $true
MarkWall 2 .1 1.01 "我把記憶撕成兩半，怕自己忘記。" 38 3
MarkWall 3 0 2.72 "那團火，也曾經是我。" 59 4 $true
MarkWall 3 0 1.98 "它追著我跑了十六次。" 55 -3
MarkWall 3 0 1.42 "這次，別回頭。" 68 -5
MarkWall 3 -2.88 1.82 "∞" 180 10
$img.Save((Join-Path $PSScriptRoot '../../Assets/RoomInfinity/Resources/Writing.png'),[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose();$img.Dispose()
